// OsuStars.cs - estimation des etoiles (nomod) : strains aim + vitesse facon osu!, puis calibration sur osu!.db
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public class StarResult { public double Aim, Speed, Stars; }

    public static class StarCalc
    {
        // coefficients de calibration (remplaces par sr-calibration.txt s'il existe)
        public static double P = 1.1, K = 1.0, B = 0.0, Q = 0.0, AimW = 1.0, SpeedW = 1.0;
        static bool loaded = false;
        public static List<double[]> Map = new List<double[]>(); // [estimation brute, etoiles reelles medianes]
        public static double Correct(double raw)
        {
            if (Map.Count < 2) return raw;
            if (raw <= Map[0][0]) return Map[0][1] + (raw - Map[0][0]);
            for (int i = 1; i < Map.Count; i++)
                if (raw <= Map[i][0]) { double t = (raw - Map[i - 1][0]) / (Map[i][0] - Map[i - 1][0]); return Map[i - 1][1] + t * (Map[i][1] - Map[i - 1][1]); }
            var l = Map[Map.Count - 1]; var l2 = Map[Map.Count - 2];
            return l[1] + (raw - l[0]) * Math.Max(1, (l[1] - l2[1]) / (l[0] - l2[0]));
        }

        public static void LoadCalibration(string dir)
        {
            if (loaded) return; loaded = true;
            string f = Path.Combine(dir, "sr-calibration.txt");
            if (!File.Exists(f)) return;
            foreach (var line in File.ReadAllLines(f))
            {
                if (line.StartsWith("MAP=")) { foreach (var pr in line.Substring(4).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) { var ab = pr.Split(':'); Map.Add(new[] { double.Parse(ab[0], CultureInfo.InvariantCulture), double.Parse(ab[1], CultureInfo.InvariantCulture) }); } continue; }
                var kv = line.Split('='); if (kv.Length != 2) continue;
                double v = double.Parse(kv[1].Trim(), CultureInfo.InvariantCulture);
                switch (kv[0].Trim()) { case "P": P = v; break; case "K": K = v; break; case "B": B = v; break; case "Q": Q = v; break; case "MAP": break; case "AimW": AimW = v; break; case "SpeedW": SpeedW = v; break; }
            }
        }

        public static StarResult Compute(Beatmap bm)
        {
            var objs = bm.Objects.Where(o => !o.IsSpinner).ToList();
            var res = new StarResult();
            if (objs.Count < 2) return res;
            double scale = 52.0 / bm.Radius; // normalisation comme osu! (rayon 52)
            int n = objs.Count;
            var strainTime = new double[n]; var jump = new double[n]; var travel = new double[n]; var angle = new double[n];
            for (int i = 1; i < n; i++)
            {
                var a = objs[i - 1]; var b = objs[i];
                strainTime[i] = Math.Max(25, b.Time - a.Time);
                jump[i] = (b.Pos - a.EndPos).Len * scale;
                travel[i] = a.IsSlider && a.Path != null ? Math.Min(SliderPath.PathLength(a.Path) * scale * Math.Min(a.Slides, 2), 600) : 0;
                angle[i] = double.NaN;
                if (i >= 2)
                {
                    var p0 = objs[i - 2].EndPos; var p1 = a.Pos; var p2 = b.Pos;
                    var u = p0 - p1; var v = p2 - a.EndPos;
                    if (u.Len > 1 && v.Len > 1) angle[i] = Math.Acos(Math.Max(-1, Math.Min(1, Vec.Dot(u, v) / (u.Len * v.Len))));
                }
            }
            // ---- aim ----
            var aimVals = new double[n]; var speedVals = new double[n];
            for (int i = 1; i < n; i++)
            {
                double prevST = i >= 2 ? strainTime[i - 1] : strainTime[i];
                double travelTime = objs[i - 1].IsSlider ? Math.Max(25, objs[i - 1].EndTime - objs[i - 1].Time) : 0;
                double currVel = jump[i] / strainTime[i];
                if (travel[i] > 0) currVel = Math.Max(currVel, (jump[i] + travel[i]) / (strainTime[i]));
                double prevVel = i >= 2 ? jump[i - 1] / prevST : 0;
                double aim = currVel;
                if (i >= 2 && !double.IsNaN(angle[i]) && Math.Max(strainTime[i], prevST) < 1.25 * Math.Min(strainTime[i], prevST))
                {
                    double ang = angle[i];
                    double minVel = Math.Min(currVel, prevVel);
                    double wide = Math.Pow(Math.Sin(1.5 * (Math.Min(5 * Math.PI / 6, Math.Max(Math.PI / 6, ang)) - Math.PI / 6)), 2);
                    double acute = Math.Pow(Math.Sin(1.5 * (Math.Min(5 * Math.PI / 6, Math.Max(Math.PI / 6, Math.PI - ang)) - Math.PI / 6)), 2);
                    // l'acute ne compte que si les notes sont rapides et espacees (> diametre)
                    double rhythmFactor = Math.Min(1, Math.Max(0, (300 - strainTime[i]) / 100.0));
                    double spacingFactor = Math.Min(1, Math.Max(0, (jump[i] - 50) / 50.0)) * Math.Min(1, Math.Max(0, (jump[i - 1] - 50) / 50.0));
                    aim += acute * minVel * 1.95 * rhythmFactor * spacingFactor + wide * minVel * 1.5 * 0.5;
                }
                if (i >= 2) aim += Math.Abs(currVel - prevVel) * 0.3 * Math.Min(1, jump[i] / 100);
                aimVals[i] = aim;
                // ---- vitesse ----
                double st = strainTime[i];
                double speedBonus = st < 75 ? 1 + 0.75 * Math.Pow((75 - st) / 40.0, 2) : 1;
                double dist = Math.Min(125, jump[i] + travel[i]);
                double distBonus = Math.Pow(dist / 125.0, 3.95);
                speedVals[i] = (speedBonus + speedBonus * distBonus) * 1000.0 / st;
            }
            res.Aim = Math.Sqrt(DifficultyValue(objs, aimVals, 0.15, 25.18)) * 0.0675;
            res.Speed = Math.Sqrt(DifficultyValue(objs, speedVals, 0.3, 1.375)) * 0.0675;
            double a3 = Math.Pow(Math.Max(0, res.Aim * AimW), P), s3 = Math.Pow(Math.Max(0, res.Speed * SpeedW), P);
            double pm = Math.Pow(a3 + s3, 1 / P);
            res.Stars = Math.Max(0, Correct(K * pm + Q * pm * pm + B));
            return res;
        }

        static double DifficultyValue(List<HitObject> objs, double[] vals, double decayBase, double mult)
        {
            const double section = 400;
            var peaks = new List<double>();
            double strain = 0, curSectionEnd = Math.Ceiling(objs[0].Time / section) * section, peak = 0;
            for (int i = 1; i < objs.Count; i++)
            {
                double t = objs[i].Time, prevT = objs[i - 1].Time;
                while (t > curSectionEnd)
                {
                    peaks.Add(peak);
                    // la strain decroit jusqu'au debut de la nouvelle section
                    peak = strain * Math.Pow(decayBase, (curSectionEnd - prevT) / 1000.0);
                    curSectionEnd += section;
                }
                strain *= Math.Pow(decayBase, (t - prevT) / 1000.0);
                strain += vals[i] * mult;
                peak = Math.Max(peak, strain);
            }
            peaks.Add(peak);
            var sorted = peaks.Where(p => p > 0).OrderByDescending(p => p).ToList();
            // reduction des 10 pics les plus hauts (comme osu!) pour limiter l'effet d'une seule difficulte isolee
            for (int i = 0; i < Math.Min(10, sorted.Count); i++)
            {
                double scaleR = Math.Log10(1 + 9 * Math.Min(1, i / 10.0)); // 0..1
                sorted[i] *= 0.75 + 0.25 * scaleR;
            }
            sorted = sorted.OrderByDescending(p => p).ToList();
            double total = 0, w = 1;
            foreach (var p in sorted) { total += p * w; w *= 0.9; }
            return total;
        }

        // ------- calibration sur la bibliotheque -------
        public static string Calibrate(string songsDir, string dbPath, string outDir, int limit)
        {
            var db = OsuDb.Read(dbPath).Where(e => e.Mode == 0 && !double.IsNaN(e.Stars) && e.Stars > 0.5 && e.Stars < 13).ToList();
            var rnd = new Random(42);
            if (limit > 0 && db.Count > limit) db = db.OrderBy(x => rnd.Next()).Take(limit).ToList();
            var aim = new List<double>(); var spd = new List<double>(); var truth = new List<double>(); var names = new List<string>();
            foreach (var e in db)
            {
                string f = Path.Combine(songsDir, e.Folder, e.OsuFile);
                if (!File.Exists(f)) continue;
                try
                {
                    var bm = OsuParser.Parse(f);
                    if (bm.Mode != 0 || bm.Objects.Count < 30) continue;
                    var r = Compute(bm);
                    if (r.Aim <= 0) continue;
                    aim.Add(r.Aim); spd.Add(r.Speed); truth.Add(e.Stars); names.Add(e.Artist + " - " + e.Title + " [" + e.Version + "]");
                }
                catch { }
            }
            // recherche de P, AimW (SpeedW=1) ; K,B par moindres carres
            double bestErr = double.MaxValue, bP = 1, bA = 1, bK = 1, bB = 0, bQ = 0;
            int m = aim.Count;
            for (double p = 1.0; p <= 6.01; p += 0.25)
                for (double aw = 0.6; aw <= 1.61; aw += 0.05)
                {
                    var x = new double[m];
                    for (int i = 0; i < m; i++) x[i] = Math.Pow(Math.Pow(aim[i] * aw, p) + Math.Pow(spd[i], p), 1 / p);
                    // moindres carres sur [1, x, x^2]
                    double s0 = m, s1 = 0, s2 = 0, s3 = 0, s4 = 0, t0 = 0, t1 = 0, t2 = 0;
                    for (int i = 0; i < m; i++) { double xi = x[i], x2 = xi * xi; s1 += xi; s2 += x2; s3 += x2 * xi; s4 += x2 * x2; t0 += truth[i]; t1 += truth[i] * xi; t2 += truth[i] * x2; }
                    var A = new double[,] { { s0, s1, s2 }, { s1, s2, s3 }, { s2, s3, s4 } }; var y = new[] { t0, t1, t2 };
                    var sol = Solve3(A, y); if (sol == null) continue;
                    double err = 0; for (int i = 0; i < m; i++) err += Math.Abs(sol[0] + sol[1] * x[i] + sol[2] * x[i] * x[i] - truth[i]);
                    err /= m;
                    if (err < bestErr) { bestErr = err; bP = p; bA = aw; bB = sol[0]; bK = sol[1]; bQ = sol[2]; }
                }
            P = bP; AimW = bA; SpeedW = 1; K = bK; B = bB; Q = bQ;            var ci = CultureInfo.InvariantCulture;
            Map.Clear();
            var raws = Enumerable.Range(0, m).Select(i => new { r = Est(aim[i], spd[i]), t = truth[i] }).OrderBy(z => z.r).ToList();
            int per = Math.Max(30, m / 60);
            for (int s = 0; s < raws.Count; s += per)
            {
                var chunk = raws.Skip(s).Take(per).ToList(); if (chunk.Count < 10) break;
                var ts = chunk.Select(z => z.t).OrderBy(v => v).ToList();
                Map.Add(new[] { chunk.Select(z => z.r).OrderBy(v => v).ElementAt(chunk.Count / 2), ts[ts.Count / 2] });
            }
            for (int i = 1; i < Map.Count; i++) if (Map[i][1] < Map[i - 1][1]) Map[i][1] = Map[i - 1][1]; // monotone
            string mapLine = "MAP=" + string.Join(";", Map.Select(v => v[0].ToString("0.###", ci) + ":" + v[1].ToString("0.###", ci)).ToArray());
            File.WriteAllText(Path.Combine(outDir, "sr-calibration.txt"), string.Format(ci, "P={0}\r\nAimW={1}\r\nSpeedW=1\r\nK={2}\r\nB={3}\r\nQ={4}\r\n", bP, bA, bK, bB, bQ) + mapLine + "\r\n");
            // erreurs par tranche d'etoiles
            var sb = new StringBuilder();
            sb.AppendLine(string.Format(ci, "maps utilisees : {0} ; erreur absolue moyenne : {1:0.000} etoile ; P={2:0.00} AimW={3:0.00} K={4:0.000} Q={6:0.0000} B={5:0.000}", aim.Count, bestErr, bP, bA, bK, bB, bQ));
            var errs = new List<double>();
            for (int band = 1; band <= 11; band++)
            {
                var idx = Enumerable.Range(0, aim.Count).Where(i => Correct(Est(aim[i], spd[i])) >= band && Correct(Est(aim[i], spd[i])) < band + 1).ToList();
                if (idx.Count == 0) continue;
                var e2 = idx.Select(i => Correct(Est(aim[i], spd[i])) - truth[i]).ToList();
                sb.AppendLine(string.Format(ci, "  estime {0}-{1}* : {2} maps, biais {3:+0.00;-0.00}, erreur moy {4:0.00}, 90% a moins de {5:0.00}", band, band + 1, idx.Count, e2.Average(), e2.Average(v => Math.Abs(v)), e2.Select(v => Math.Abs(v)).OrderBy(v => v).ElementAt((int)(e2.Count * 0.9))));
            }
            return sb.ToString();
        }

        static double Est(double a, double s) { double pm = Math.Pow(Math.Pow(a * AimW, P) + Math.Pow(s * SpeedW, P), 1 / P); return Math.Max(0, K * pm + Q * pm * pm + B); }

        static double[] Solve3(double[,] A, double[] y)
        {
            int n = 3; var M = new double[n, n + 1];
            for (int i = 0; i < n; i++) { for (int j = 0; j < n; j++) M[i, j] = A[i, j]; M[i, n] = y[i]; }
            for (int c = 0; c < n; c++)
            {
                int piv = c; for (int r = c + 1; r < n; r++) if (Math.Abs(M[r, c]) > Math.Abs(M[piv, c])) piv = r;
                if (Math.Abs(M[piv, c]) < 1e-12) return null;
                for (int j = 0; j <= n; j++) { double t = M[c, j]; M[c, j] = M[piv, j]; M[piv, j] = t; }
                for (int r = 0; r < n; r++) { if (r == c) continue; double f = M[r, c] / M[c, c]; for (int j = 0; j <= n; j++) M[r, j] -= f * M[c, j]; }
            }
            return new[] { M[0, 3] / M[0, 0], M[1, 3] / M[1, 1], M[2, 3] / M[2, 2] };
        }
    }
}

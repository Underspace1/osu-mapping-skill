// OsuProfile.cs - extrait le "style" d'une ou plusieurs maps (une map envoyee, un mappeur) en reglages pour le generateur
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public static class Profiler
    {
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;
        static string N(double v, string f) { return double.IsNaN(v) ? "null" : v.ToString(f, ci); }
        static string Q(string s) { return "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""; }

        // mappeur reel d'une diff : "X's Insane" -> X, sinon le createur du set
        public static string MapperOf(string creator, string version)
        {
            if (version != null)
            {
                int k = version.IndexOf("'s ", StringComparison.Ordinal);
                if (k < 0) k = version.IndexOf("' ", StringComparison.Ordinal) > 0 && version.Contains("s' ") ? version.IndexOf("s' ", StringComparison.Ordinal) + 1 : -1;
                if (k > 0 && k < 30) return version.Substring(0, k).Trim();
            }
            return creator;
        }

        public static string Build(string[] files, string label, string jsonOut, string mdOut)
        {
            var agg = new Aggregate(); agg.ForceTier = "profil";
            var stars = new List<double>(); var bpms = new List<double>(); var styles = new List<string>(); var used = new List<string>();
            var kickShare = new List<double>(); var nps = new List<double>(); var longest = new List<double>();
            double rSum = 0; int rN = 0;
            foreach (var f in files)
            {
                Beatmap bm;
                try { bm = OsuParser.Parse(f); } catch { continue; }
                if (bm.Mode != 0 || bm.Objects.Count < 30) continue;
                var st = Analyzer.Analyze(bm, agg);
                var sr = StarCalc.Compute(bm);
                stars.Add(sr.Stars); bpms.Add(st.Bpm); styles.Add(st.Style); nps.Add(st.Nps); longest.Add(st.LongestStream);
                kickShare.Add(st.Sliders > 0 ? (double)st.Kick / st.Sliders : 0);
                rSum += bm.Radius; rN++;
                used.Add(string.Format(ci, "{0} - {1} [{2}] ({3:0.00}*)", bm.Meta("Artist"), bm.Meta("Title"), bm.Meta("Version"), sr.Stars));
            }
            if (rN == 0) return "aucune map osu!standard exploitable";
            var T = agg.Get("profil");
            double r = rSum / rN;
            Func<List<double>, double> med = l => Analyzer.Median(l);
            Func<List<double>, double, double> pct = (l, p) => Analyzer.Pct(l, p);

            // ---- jumps ----
            double jumpPx = med(T.JumpPx);
            double at = Math.Max(1, T.Angles.Sum());
            double back = T.Angles[0] / at, tri = T.Angles[1] / at, sq = T.Angles[2] / at, wide = T.Angles[3] / at, lin = T.Angles[4] / at;
            double revisit2 = T.RevisitChecks[2] > 0 ? (double)T.Revisits[2] / T.RevisitChecks[2] : 0;
            var shapeW = new List<KeyValuePair<string, double>> {
                new KeyValuePair<string,double>(revisit2 > 0.08 ? "backforth" : "sharp", back),
                new KeyValuePair<string,double>("triangle", tri), new KeyValuePair<string,double>("square", sq),
                new KeyValuePair<string,double>("wide", wide), new KeyValuePair<string,double>("linear", lin) };
            var shapeList = new List<string>();
            foreach (var kv in shapeW.OrderByDescending(k => k.Value)) { int c = (int)Math.Round(kv.Value * 10); for (int i = 0; i < c; i++) shapeList.Add(kv.Key); }
            if (shapeList.Count == 0) shapeList.Add("triangle");
            // entrelacer pour alterner les formes
            var inter = new List<string>(); var groups = shapeList.GroupBy(s => s).Select(g => new Queue<string>(g)).ToList();
            while (groups.Any(g => g.Count > 0)) foreach (var g in groups) if (g.Count > 0) inter.Add(g.Dequeue());
            double ratio90 = pct(T.SpacingRatio, 0.9), ratio25 = pct(T.SpacingRatio, 0.25), ratio75 = pct(T.SpacingRatio, 0.75);
            double accent = double.IsNaN(ratio90) ? 1.15 : Math.Max(1.0, Math.Min(1.5, 1 + (ratio90 - 1) * 0.6));
            double jitter = double.IsNaN(ratio75) ? 0.06 : Math.Max(0.03, Math.Min(0.25, (ratio75 - ratio25) / 2));
            double rotSame = T.RotSame + T.RotFlip > 0 ? (double)T.RotSame / (T.RotSame + T.RotFlip) : 0.6;

            // ---- streams ----
            double streamPx = med(T.StreamDistR) * r;
            var shapeMap = new Dictionary<string, string> { { "courbe", "curved" }, { "lineaire", "linear" }, { "zigzag", "zigzag" }, { "empile", "stacked" } };
            double sTot = Math.Max(1, T.StreamShape.Values.Sum());
            var sList = new List<string>();
            foreach (var kv in T.StreamShape.OrderByDescending(k => k.Value)) { int c = (int)Math.Round(kv.Value / sTot * 10); for (int i = 0; i < c; i++) sList.Add(shapeMap[kv.Key]); }
            if (sList.Count == 0) sList.Add("curved");
            var sInter = new List<string>(); var sg = sList.GroupBy(s => s).Select(g => new Queue<string>(g)).ToList();
            while (sg.Any(g => g.Count > 0)) foreach (var g in sg) if (g.Count > 0) sInter.Add(g.Dequeue());

            // ---- sliders ----
            double cTot = Math.Max(1, T.Curve.Values.Sum());
            Func<string, double> cs = k => T.Curve.ContainsKey(k) ? T.Curve[k] / cTot : 0;
            var slList = new List<string>();
            for (int i = 0; i < (int)Math.Round(cs("P") * 10); i++) slList.Add("curve");
            for (int i = 0; i < (int)Math.Round(cs("L") * 10); i++) slList.Add("line");
            for (int i = 0; i < (int)Math.Round((cs("B") + cs("C")) * 10); i++) slList.Add("s");
            if (slList.Count == 0) slList.Add("mixed");
            double sm = med(T.Sm), sliderVel = med(T.SliderSV);
            double sv = sm > 0 && !double.IsNaN(sliderVel) ? Math.Round(Math.Max(0.5, Math.Min(2.5, sliderVel / sm)), 2) : 1;
            double sliderShare = med(T.SliderShare), combo = med(T.Combo);
            string nc = combo <= 3.6 ? "half" : combo <= 5.5 ? "pattern" : "measure";
            double kick = kickShare.Count > 0 ? kickShare.Average() : 0;
            string refSliders = sliderShare < 0.2 ? "short-to-circles" : "keep";

            // ---- JSON ----
            var j = new StringBuilder();
            j.AppendLine("{");
            j.AppendLine("  \"label\": " + Q(label) + ",");
            j.AppendLine("  \"maps\": " + rN + ",");
            j.AppendLine("  \"stars\": { \"median\": " + N(med(stars), "0.00") + ", \"min\": " + N(stars.Min(), "0.00") + ", \"max\": " + N(stars.Max(), "0.00") + " },");
            j.AppendLine("  \"bpm\": " + N(med(bpms), "0") + ",");
            j.AppendLine("  \"difficulty\": { \"HP\": " + N(med(T.Hp), "0.#") + ", \"CS\": " + N(med(T.Cs), "0.#") + ", \"OD\": " + N(med(T.Od), "0.#") + ", \"AR\": " + N(med(T.Ar), "0.#") + ", \"SM\": " + N(sm, "0.##") + " },");
            j.AppendLine("  \"defaults\": {");
            var d = new List<string>();
            if (!double.IsNaN(jumpPx)) { d.Add("\"jumpSpacing\": " + N(jumpPx, "0")); d.Add("\"jumpShape\": " + Q(string.Join(",", inter.ToArray()))); d.Add("\"shapeEvery\": 4"); d.Add("\"accent\": " + N(accent, "0.00")); d.Add("\"jitter\": " + N(jitter, "0.00")); }
            if (!double.IsNaN(streamPx)) { d.Add("\"streamSpacing\": " + N(streamPx, "0")); d.Add("\"burstSpacing\": " + N(Math.Max(10, streamPx * 0.85), "0")); d.Add("\"streamShape\": " + Q(string.Join(",", sInter.ToArray()))); }
            d.Add("\"sliderShape\": " + Q(string.Join(",", slList.ToArray())));
            d.Add("\"sv\": " + N(sv, "0.##"));
            d.Add("\"nc\": " + Q(nc));
            d.Add("\"refSliders\": " + Q(refSliders));
            j.AppendLine("    " + string.Join(",\n    ", d.ToArray()));
            j.AppendLine("  },");
            j.AppendLine("  \"measures\": {");
            j.AppendLine("    \"objetsParSeconde\": " + N(med(nps), "0.00") + ", \"partSliders\": " + N(sliderShare, "0.00") + ", \"partKickSliders\": " + N(kick, "0.00") + ", \"comboMoyen\": " + N(combo, "0.0") + ",");
            j.AppendLine("    \"jumpPx_p25_p75_p90\": [" + N(pct(T.JumpPx, 0.25), "0") + ", " + N(pct(T.JumpPx, 0.75), "0") + ", " + N(pct(T.JumpPx, 0.9), "0") + "],");
            j.AppendLine("    \"angles_aller-retour_triangle_carre_large_lineaire\": [" + N(back, "0.00") + ", " + N(tri, "0.00") + ", " + N(sq, "0.00") + ", " + N(wide, "0.00") + ", " + N(lin, "0.00") + "], \"rotationMemeSens\": " + N(rotSame, "0.00") + ",");
            j.AppendLine("    \"streamLongueur_p50_p90\": [" + N(med(T.StreamLen), "0") + ", " + N(pct(T.StreamLen, 0.9), "0") + "], \"plusLongStreamMedian\": " + N(med(longest), "0") + ",");
            j.AppendLine("    \"rythme\": " + Q(string.Join(", ", T.Snap.OrderByDescending(k => k.Value).Take(5).Select(k => k.Key + " " + (100.0 * k.Value / Math.Max(1, T.Snap.Values.Sum())).ToString("0", ci) + "%").ToArray())) + ",");
            j.AppendLine("    \"cellules\": " + Q(string.Join(" ", T.Cells.OrderByDescending(k => k.Value).Take(10).Select(k => k.Key).ToArray())) + ",");
            j.AppendLine("    \"mesuresTypes\": [" + string.Join(", ", T.Bars.OrderByDescending(k => k.Value).Take(8).Select(k => Q(k.Key)).ToArray()) + "],");
            j.AppendLine("    \"styles\": " + Q(string.Join(", ", styles.GroupBy(s => s).OrderByDescending(g => g.Count()).Select(g => g.Key + " " + g.Count()).ToArray())));
            j.AppendLine("  },");
            j.AppendLine("  \"sources\": [" + string.Join(", ", used.Take(40).Select(Q).ToArray()) + "]");
            j.AppendLine("}");
            if (!string.IsNullOrEmpty(jsonOut)) { Directory.CreateDirectory(Path.GetDirectoryName(jsonOut)); File.WriteAllText(jsonOut, j.ToString(), new UTF8Encoding(false)); }

            // ---- resume lisible ----
            var m = new StringBuilder();
            m.AppendLine(string.Format(ci, "### {0} — {1} diff(s), {2:0.0}* median ({3:0.0}–{4:0.0}), BPM median {5:0}", label, rN, med(stars), stars.Min(), stars.Max(), med(bpms)));
            m.AppendLine(string.Format(ci, "- Reglages : AR {0:0.#}, OD {1:0.#}, CS {2:0.#}, HP {3:0.#}, SM {4:0.##} ; {5:0.0} objets/s ; styles : {6}", med(T.Ar), med(T.Od), med(T.Cs), med(T.Hp), sm, med(nps), string.Join(", ", styles.GroupBy(s => s).OrderByDescending(g => g.Count()).Select(g => g.Key + " " + g.Count()).ToArray())));
            if (!double.IsNaN(jumpPx)) m.AppendLine(string.Format(ci, "- Jumps 1/2 : {0:0} px (p75 {1:0}, p90 {2:0}) ; angles : aller-retour {3:P0}, triangle {4:P0}, carre {5:P0}, large {6:P0}, lineaire {7:P0} ; rotation meme sens {8:P0} ; accent x{9:0.00}", jumpPx, pct(T.JumpPx, 0.75), pct(T.JumpPx, 0.9), back, tri, sq, wide, lin, rotSame, accent));
            if (!double.IsNaN(streamPx)) m.AppendLine(string.Format(ci, "- Streams : espacement {0:0} px ; longueur p90 {1:0} notes ; formes {2}", streamPx, pct(T.StreamLen, 0.9), string.Join(", ", T.StreamShape.OrderByDescending(k => k.Value).Select(k => k.Key + " " + (100.0 * k.Value / sTot).ToString("0", ci) + "%").ToArray())));
            m.AppendLine(string.Format(ci, "- Sliders : {0:P0} des objets, kick sliders {1:P0} des sliders, courbes P/L/B {2:P0}/{3:P0}/{4:P0}, vitesse x{5:0.##} ; combo moyen {6:0.0} -> nc \"{7}\"", sliderShare, kick, cs("P"), cs("L"), cs("B"), sv, combo, nc));
            m.AppendLine("- Rythme : " + string.Join(", ", T.Snap.OrderByDescending(k => k.Value).Take(4).Select(k => k.Key + " " + (100.0 * k.Value / Math.Max(1, T.Snap.Values.Sum())).ToString("0", ci) + "%").ToArray()) + " ; cellules favorites : " + string.Join(" ", T.Cells.OrderByDescending(k => k.Value).Take(6).Select(k => "`" + k.Key + "`").ToArray()));
            if (!string.IsNullOrEmpty(mdOut)) File.AppendAllText(mdOut, m.ToString() + "\r\n", new UTF8Encoding(false));
            return m.ToString() + (!string.IsNullOrEmpty(jsonOut) ? "profil : " + jsonOut : "");
        }
    }
}

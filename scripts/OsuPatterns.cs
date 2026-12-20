// OsuPatterns.cs - analyse GEOMETRIQUE des sauts de la bibliotheque : formes qui se referment (aller-retour, triangle,
// carre, etoile), orientation, taille, deplacement entre repetitions, position a l'ecran, lien avec les new combos.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public static class PatternStudy
    {
        static CultureInfo ci = CultureInfo.InvariantCulture;

        class Acc
        {
            public int Maps, Notes, JumpNotes;
            public int Center, Edge; public double DistCenter;
            public int[] Heat = new int[12];             // 4 x 3
            public Dictionary<string, int> Inst = new Dictionary<string, int>();      // instances par forme
            public Dictionary<string, int> InstNotes = new Dictionary<string, int>(); // notes couvertes
            public Dictionary<string, List<double>> Size = new Dictionary<string, List<double>>();
            public Dictionary<string, List<double>> Move = new Dictionary<string, List<double>>(); // deplacement par cycle (px)
            public Dictionary<string, List<double>> Rot = new Dictionary<string, List<double>>();  // rotation par cycle (deg)
            public Dictionary<string, List<int>> Len = new Dictionary<string, List<int>>();
            public int BfH, BfV, BfD;                    // aller-retour : horizontal / vertical / diagonal
            public int TriUp, TriDown, TriSide; public List<double> TriReg = new List<double>();
            public int SqAxis, SqDiag;
            public int NcAtStart, InstWithNc; public List<int> ComboLen = new List<int>();
            public List<double> DistBeat1 = new List<double>(), DistBeat3 = new List<double>(), DistOther = new List<double>(), DistOff = new List<double>();
            public int LinearRuns; public List<int> LinearLen = new List<int>();
            public Dictionary<string, List<string>> Examples = new Dictionary<string, List<string>>();
        }

        static void Add<T>(Dictionary<string, List<T>> d, string k, T v) { List<T> l; if (!d.TryGetValue(k, out l)) d[k] = l = new List<T>(); l.Add(v); }
        static void Inc(Dictionary<string, int> d, string k, int v) { int x; d.TryGetValue(k, out x); d[k] = x + v; }
        static double Med(List<double> l) { if (l == null || l.Count == 0) return double.NaN; var s = l.OrderBy(v => v).ToList(); return s[s.Count / 2]; }
        static double Q(List<double> l, double q) { if (l == null || l.Count == 0) return double.NaN; var s = l.OrderBy(v => v).ToList(); return s[Math.Min(s.Count - 1, (int)(q * s.Count))]; }
        static double AngDeg(Vec v) { return Math.Atan2(v.Y, v.X) * 180 / Math.PI; }
        static double AngBetween(Vec a, Vec b) { double d = (Math.Atan2(b.Y, b.X) - Math.Atan2(a.Y, a.X)) * 180 / Math.PI; while (d > 180) d -= 360; while (d < -180) d += 360; return d; }

        // Analyse une map : renvoie false si elle n'a pas assez de sauts
        static void One(Beatmap bm, Acc a, string label)
        {
            double r = bm.Radius;
            var objs = bm.Objects.Where(o => !o.IsSpinner).ToList();
            if (objs.Count < 100) return;
            a.Maps++; a.Notes += objs.Count;
            // chaines de sauts : ecart (fin de l'objet precedent -> tete) entre 0.4 et 1.1 temps, distance >= 2.2 r
            var chain = new List<int>();
            Action flush = null;
            flush = () =>
            {
                if (chain.Count >= 4) Chain(bm, objs, chain, a, label);
                chain = new List<int>();
            };
            for (int i = 1; i < objs.Count; i++)
            {
                var p = objs[i - 1]; var o = objs[i];
                double bl = bm.RedAt(o.Time).BeatLength; if (bl <= 0) continue;
                double gap = (o.Time - p.EndTime) / bl;
                double d = (o.Pos - p.EndPos).Len;
                bool jump = gap >= 0.4 && gap <= 1.1 && d >= 2.2 * r && !p.IsSlider; // sauts entre clics (pas de sortie de slider)
                if (jump) { if (chain.Count == 0) chain.Add(i - 1); chain.Add(i); }
                else flush();
            }
            flush();
        }

        static void Chain(Beatmap bm, List<HitObject> objs, List<int> idx, Acc a, string label)
        {
            double r = bm.Radius; double tol = 0.9 * r;
            var P = idx.Select(i => objs[i].Pos).ToList();
            int n = P.Count; a.JumpNotes += n;
            foreach (var p in P)
            {
                if (p.X >= 128 && p.X <= 384 && p.Y >= 96 && p.Y <= 288) a.Center++;
                if (p.X < 48 || p.X > 464 || p.Y < 48 || p.Y > 336) a.Edge++;
                a.DistCenter += (p - new Vec(256, 192)).Len;
                int hx = Math.Max(0, Math.Min(3, (int)(p.X / 128))), hy = Math.Max(0, Math.Min(2, (int)(p.Y / 128)));
                a.Heat[hy * 4 + hx]++;
            }
            // emphase : distance d'arrivee selon la position dans la mesure
            for (int j = 1; j < n; j++)
            {
                var o = objs[idx[j]]; var red = bm.RedAt(o.Time); double beat = (o.Time - red.Time) / red.BeatLength; double inM = ((beat % red.Meter) + red.Meter) % red.Meter;
                double d = (P[j] - P[j - 1]).Len;
                if (Math.Abs(inM - Math.Round(inM)) > 0.1) a.DistOff.Add(d);
                else if ((int)Math.Round(inM) % red.Meter == 0) a.DistBeat1.Add(d);
                else if ((int)Math.Round(inM) == 2) a.DistBeat3.Add(d);
                else a.DistOther.Add(d);
            }
            // periode de retour de chaque note : plus petit k (2..5) tel que P[j] ~ P[j-k] (fixe) ; sinon k avec deplacement modere (mouvant)
            var lab = new string[n];
            for (int j = 0; j < n; j++)
            {
                lab[j] = "libre";
                for (int k = 2; k <= 5; k++)
                {
                    if (j - k < 0) break;
                    double d = (P[j] - P[j - k]).Len;
                    // les cotes du cycle doivent etre des sauts (pas des notes proches)
                    bool sides = true; for (int q = j - k + 1; q <= j; q++) if ((P[q] - P[q - 1]).Len < 2.2 * r) { sides = false; break; }
                    if (!sides) continue;
                    if (d < tol) { lab[j] = "k" + k; break; }
                    double side = (P[j] - P[j - 1]).Len;
                    if (d < Math.Min(2.5 * r, 0.6 * side)) { lab[j] = "k" + k + "m"; break; }
                }
            }
            // instances : suites de notes avec la meme etiquette (fixe et mouvant d'un meme k regroupes)
            int s = 0;
            while (s < n)
            {
                string key = lab[s] == "libre" ? "libre" : lab[s].Substring(0, 2);
                int e = s; while (e + 1 < n && (lab[e + 1] == "libre" ? "libre" : lab[e + 1].Substring(0, 2)) == key) e++;
                if (key != "libre")
                {
                    int k = int.Parse(key.Substring(1));
                    int st = Math.Max(0, s - k); // l'instance commence k notes avant la 1re note qui revient
                    int cnt = e - st + 1;
                    string name = k == 2 ? "aller-retour" : k == 3 ? "triangle" : k == 4 ? "carre" : "etoile/5";
                    bool moving = Enumerable.Range(s, e - s + 1).Count(q => lab[q].EndsWith("m")) * 2 > (e - s + 1);
                    string full = name + (moving ? " mouvant" : " fixe");
                    Inc(a.Inst, full, 1); Inc(a.InstNotes, full, cnt); Add(a.Len, full, cnt);
                    var sides = new List<double>(); for (int q = st + 1; q <= st + k && q < n; q++) sides.Add((P[q] - P[q - 1]).Len);
                    Add(a.Size, full, sides.Average());
                    for (int q = s; q <= e; q++) Add(a.Move, full, (P[q] - P[q - k]).Len);
                    if (k >= 3 && st + 2 * k - 1 < n)
                    {
                        // rotation entre deux cycles : angle du 1er cote du cycle suivant vs celui du cycle courant
                        Add(a.Rot, full, Math.Abs(AngBetween(P[st + 1] - P[st], P[st + k + 1] - P[st + k])));
                    }
                    if (k == 2)
                    {
                        double ang = Math.Abs(AngDeg(P[st + 1] - P[st])); if (ang > 90) ang = 180 - ang;
                        if (ang < 25) a.BfH++; else if (ang > 65) a.BfV++; else a.BfD++;
                    }
                    if (k == 3 && st + 2 < n)
                    {
                        var t0 = P[st]; var t1 = P[st + 1]; var t2 = P[st + 2];
                        var sd = new[] { (t1 - t0).Len, (t2 - t1).Len, (t0 - t2).Len };
                        a.TriReg.Add(sd.Min() / sd.Max());
                        var cen = new Vec((t0.X + t1.X + t2.X) / 3, (t0.Y + t1.Y + t2.Y) / 3);
                        // sommet le plus eloigne du centre de gravite en vertical : pointe en haut ou en bas
                        var top = new[] { t0, t1, t2 }.OrderBy(v => v.Y).ToArray();
                        double upGap = top[1].Y - top[0].Y, downGap = top[2].Y - top[1].Y;
                        if (upGap > 1.5 * downGap) a.TriUp++; else if (downGap > 1.5 * upGap) a.TriDown++; else a.TriSide++;
                    }
                    if (k == 4 && st + 1 < n)
                    {
                        double ang = Math.Abs(AngDeg(P[st + 1] - P[st])) % 90; if (ang > 45) ang = 90 - ang;
                        if (ang < 20) a.SqAxis++; else a.SqDiag++;
                    }
                    // new combo au debut de l'instance ?
                    bool ncStart = objs[idx[st]].NewCombo;
                    bool ncInside = false; for (int q = st; q <= e; q++) if (objs[idx[q]].NewCombo) { ncInside = true; break; }
                    if (ncStart) a.NcAtStart++; if (ncInside) a.InstWithNc++;
                    List<string> ex; if (!a.Examples.TryGetValue(full, out ex)) a.Examples[full] = ex = new List<string>();
                    if (ex.Count < 400 && cnt >= k * 2 + 1) ex.Add(string.Format(ci, "{0}|{1:0}|{2}", label, objs[idx[st]].Time, cnt));
                }
                s = e + 1;
            }
            // chaines lineaires : >= 3 sauts d'affilee qui continuent tout droit (virage < 30 deg)
            int run = 0;
            for (int j = 2; j < n; j++)
            {
                double turn = Math.Abs(AngBetween(P[j - 1] - P[j - 2], P[j] - P[j - 1]));
                if (turn < 30) run++; else { if (run >= 2) { a.LinearRuns++; a.LinearLen.Add(run + 2); } run = 0; }
            }
            if (run >= 2) { a.LinearRuns++; a.LinearLen.Add(run + 2); }
            // longueur de combo dans les chaines de sauts
            int cl = 0; for (int j = 0; j < n; j++) { if (objs[idx[j]].NewCombo && cl > 0) { a.ComboLen.Add(cl); cl = 0; } cl++; }
        }

        // Analyse de fichiers precis (ex. une map generee, pour la comparer a la bibliotheque) : etoiles estimees
        public static string RunFiles(string[] files, string outMd)
        {
            var list = files.Select(f => new KeyValuePair<string, double>(f, StarCalc.Compute(OsuParser.Parse(f)).Stars)).ToList();
            return Core(list, outMd, new Random(1));
        }

        public static string Run(string songs, string osuDb, string outMd, int limit, int seed)
        {
            var entries = OsuDb.Read(osuDb).Where(e => e.Mode == 0 && !double.IsNaN(e.Stars) && e.Stars >= 3.5).ToList();
            var rnd = new Random(seed);
            entries = entries.OrderBy(e => rnd.Next()).ToList();
            if (limit > 0) entries = entries.Take(limit).ToList();
            var list = entries.Select(e => new KeyValuePair<string, double>(Path.Combine(songs, e.Folder, e.OsuFile), e.Stars)).ToList();
            return Core(list, outMd, rnd);
        }

        static string Core(List<KeyValuePair<string, double>> list, string outMd, Random rnd)
        {
            var tiers = new[] { new[] { 3.5, 4.5 }, new[] { 4.5, 5.5 }, new[] { 5.5, 6.5 }, new[] { 6.5, 7.5 }, new[] { 7.5, 99 } };
            var acc = tiers.Select(t => new Acc()).ToArray();
            int done = 0;
            foreach (var e in list)
            {
                string f = e.Key;
                if (!File.Exists(f)) continue;
                Beatmap bm; try { bm = OsuParser.Parse(f); } catch { continue; }
                if (bm.Mode != 0) continue;
                int ti = Array.FindIndex(tiers, t => e.Value >= t[0] && e.Value < t[1]); if (ti < 0) continue;
                try { One(bm, acc[ti], f.Replace("|", "/")); } catch { }
                done++;
            }
            var sb = new StringBuilder();
            sb.AppendLine("# Patterns de sauts mesures dans la bibliotheque");
            sb.AppendLine();
            sb.AppendLine(string.Format(ci, "{0} diffs osu!standard analysees (tirage aleatoire, etoiles osu! >= 3.5). Chaine de sauts = clics successifs a 1/2..1/1 temps d'ecart et >= 2.2 rayons de distance (hors sorties de slider). Forme = la note revient pres (< 0.9 r) de celle k notes avant : k=2 aller-retour, 3 triangle, 4 carre, 5 etoile ; \"mouvant\" = elle revient a moins de 2.5 r / 60 % du cote (la forme se deplace ou tourne).", done));
            sb.AppendLine();
            string[] names = { "3.5-4.5*", "4.5-5.5*", "5.5-6.5*", "6.5-7.5*", "7.5*+" };
            sb.AppendLine("## Position des sauts a l'ecran");
            sb.AppendLine("| tier | maps | notes de saut | zone centrale (128-384 x 96-288) | a moins de 48 px d'un bord | distance moy. au centre |");
            sb.AppendLine("|---|---|---|---|---|---|");
            for (int t = 0; t < tiers.Length; t++) { var a = acc[t]; if (a.JumpNotes == 0) continue; sb.AppendLine(string.Format(ci, "| {0} | {1} | {2} | {3:0}% | {4:0}% | {5:0} px |", names[t], a.Maps, a.JumpNotes, 100.0 * a.Center / a.JumpNotes, 100.0 * a.Edge / a.JumpNotes, a.DistCenter / a.JumpNotes)); }
            sb.AppendLine();
            sb.AppendLine("Carte de chaleur (tous tiers, % des notes de saut ; 4 colonnes x 3 lignes de 128 px) :");
            var heat = new int[12]; foreach (var a in acc) for (int i = 0; i < 12; i++) heat[i] += a.Heat[i]; double hs = heat.Sum();
            sb.AppendLine("```"); for (int y = 0; y < 3; y++) sb.AppendLine(string.Join("  ", Enumerable.Range(0, 4).Select(x => string.Format(ci, "{0,5:0.0}%", 100 * heat[y * 4 + x] / hs)).ToArray())); sb.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine("## Formes : part des notes de saut couvertes, taille, deplacement");
            var forms = new[] { "aller-retour fixe", "aller-retour mouvant", "triangle fixe", "triangle mouvant", "carre fixe", "carre mouvant", "etoile/5 fixe", "etoile/5 mouvant" };
            sb.AppendLine("| tier | " + string.Join(" | ", forms) + " | aucune forme |");
            sb.AppendLine("|---|" + string.Join("", forms.Select(x => "---|").ToArray()) + "---|");
            for (int t = 0; t < tiers.Length; t++)
            {
                var a = acc[t]; if (a.JumpNotes == 0) continue;
                int covered = forms.Sum(x => { int v; a.InstNotes.TryGetValue(x, out v); return v; });
                sb.AppendLine("| " + names[t] + " | " + string.Join(" | ", forms.Select(x => { int v; a.InstNotes.TryGetValue(x, out v); return string.Format(ci, "{0:0.0}%", 100.0 * v / a.JumpNotes); }).ToArray()) + string.Format(ci, " | {0:0}% |", 100.0 * Math.Max(0, a.JumpNotes - covered) / a.JumpNotes));
            }
            sb.AppendLine();
            sb.AppendLine("Detail par forme (tous tiers confondus) : instances, notes par instance (mediane / p90), taille du cote (mediane, p25-p75), deplacement d'une note par rapport a la meme note du cycle precedent, rotation entre deux cycles.");
            sb.AppendLine("| forme | instances | notes (med / p90) | cote px (med, p25-p75) | deplacement px (med) | rotation deg (med) |");
            sb.AppendLine("|---|---|---|---|---|---|");
            foreach (var x in forms)
            {
                int inst = acc.Sum(a => { int v; a.Inst.TryGetValue(x, out v); return v; }); if (inst == 0) continue;
                var len = acc.SelectMany(a => { List<int> l; return a.Len.TryGetValue(x, out l) ? l : new List<int>(); }).Select(v => (double)v).ToList();
                var size = acc.SelectMany(a => { List<double> l; return a.Size.TryGetValue(x, out l) ? l : new List<double>(); }).ToList();
                var mv = acc.SelectMany(a => { List<double> l; return a.Move.TryGetValue(x, out l) ? l : new List<double>(); }).ToList();
                var rot = acc.SelectMany(a => { List<double> l; return a.Rot.TryGetValue(x, out l) ? l : new List<double>(); }).ToList();
                sb.AppendLine(string.Format(ci, "| {0} | {1} | {2:0} / {3:0} | {4:0} ({5:0}-{6:0}) | {7:0} | {8} |", x, inst, Med(len), Q(len, 0.9), Med(size), Q(size, 0.25), Q(size, 0.75), Med(mv), rot.Count > 0 ? Med(rot).ToString("0", ci) : "-"));
            }
            sb.AppendLine();
            int bh = acc.Sum(a => a.BfH), bv = acc.Sum(a => a.BfV), bd = acc.Sum(a => a.BfD); double bt = Math.Max(1, bh + bv + bd);
            sb.AppendLine(string.Format(ci, "Aller-retours : gauche-droite (horizontal, < 25 deg) {0:0}% ; haut-bas (vertical) {1:0}% ; diagonale {2:0}%.", 100 * bh / bt, 100 * bv / bt, 100 * bd / bt));
            int tu = acc.Sum(a => a.TriUp), td = acc.Sum(a => a.TriDown), tsd = acc.Sum(a => a.TriSide); double tt = Math.Max(1, tu + td + tsd);
            var reg = acc.SelectMany(a => a.TriReg).ToList();
            sb.AppendLine(string.Format(ci, "Triangles : pointe en haut {0:0}% ; pointe en bas {1:0}% ; couches/penches {2:0}% ; regularite (plus petit cote / plus grand) mediane {3:0.00}.", 100 * tu / tt, 100 * td / tt, 100 * tsd / tt, Med(reg)));
            int sqa = acc.Sum(a => a.SqAxis), sqd = acc.Sum(a => a.SqDiag); double sqt = Math.Max(1, sqa + sqd);
            sb.AppendLine(string.Format(ci, "Carres : cotes alignes sur les axes {0:0}% ; en losange (45 deg) {1:0}%.", 100 * sqa / sqt, 100 * sqd / sqt));
            int instAll = acc.Sum(a => a.Inst.Values.Sum());
            sb.AppendLine(string.Format(ci, "New combos : {0:0}% des formes commencent par un new combo ; {1:0}% en contiennent au moins un. Longueur de combo mediane dans les chaines de sauts : {2:0} notes.", 100.0 * acc.Sum(a => a.NcAtStart) / Math.Max(1, instAll), 100.0 * acc.Sum(a => a.InstWithNc) / Math.Max(1, instAll), Med(acc.SelectMany(a => a.ComboLen).Select(v => (double)v).ToList())));
            sb.AppendLine(string.Format(ci, "Sauts lineaires (>= 3 sauts d'affilee qui continuent tout droit, virage < 30 deg) : {0} chaines, longueur mediane {1:0} notes, p90 {2:0}.", acc.Sum(a => a.LinearRuns), Med(acc.SelectMany(a => a.LinearLen).Select(v => (double)v).ToList()), Q(acc.SelectMany(a => a.LinearLen).Select(v => (double)v).ToList(), 0.9)));
            sb.AppendLine();
            sb.AppendLine("## Emphase : distance d'arrivee selon le temps");
            sb.AppendLine("| tier | sur le temps 1 | temps 3 | temps 2 et 4 | contretemps (1/2) |");
            sb.AppendLine("|---|---|---|---|---|");
            for (int t = 0; t < tiers.Length; t++) { var a = acc[t]; if (a.DistBeat1.Count == 0) continue; sb.AppendLine(string.Format(ci, "| {0} | {1:0} px | {2:0} px | {3:0} px | {4:0} px |", names[t], Med(a.DistBeat1), Med(a.DistBeat3), Med(a.DistOther), Med(a.DistOff))); }
            sb.AppendLine();
            sb.AppendLine("## Exemples (fichier | ms | notes) a regarder avec preview");
            foreach (var x in forms)
            {
                var ex = acc.SelectMany(a => { List<string> l; return a.Examples.TryGetValue(x, out l) ? l : new List<string>(); }).ToList(); if (ex.Count == 0) continue;
                var pick = ex.OrderBy(v => rnd.Next()).Take(4).ToList();
                sb.AppendLine("- " + x + " :"); foreach (var p in pick) sb.AppendLine("  - " + p);
            }
            File.WriteAllText(outMd, sb.ToString(), new UTF8Encoding(false));
            return sb.ToString();
        }
    }
}

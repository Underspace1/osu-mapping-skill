// OsuJumpStyle.cs - lit la "grammaire" des sauts d'une map (y compris les sauts en 1/4, que "patterns" ignore)
// et en tire des consignes concretes pour s'en inspirer : quelles formes, quel espacement, quelle place a l'ecran,
// ou sont les NC, ce qu'il ne faut pas casser pour que ca reste lisible.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public static class JumpStyle
    {
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;

        class Mv { public int I, Measure; public double Gap, D, Turn, Side; public Vec V, To; public bool Nc, Jump, AfterSlider; public string Cls = ""; }

        static double Ang(Vec a, Vec b)
        {
            double c = Vec.Dot(a, b) / Math.Max(1e-9, a.Len * b.Len);
            return Math.Acos(Math.Max(-1, Math.Min(1, c))) * 180 / Math.PI;   // 0 = tout droit, 180 = demi-tour
        }
        static double Med(IEnumerable<double> xs) { var l = xs.OrderBy(x => x).ToList(); return l.Count == 0 ? 0 : l[l.Count / 2]; }
        static string OrDefault(string s) { return string.IsNullOrEmpty(s) ? "(proche de la moyenne)" : s; }
        static string P(int a, int b) { return b == 0 ? "0%" : (100.0 * a / b).ToString("0", ci) + "%"; }

        public static string Run(string path)
        {
            var bm = OsuParser.ParseLines(File.ReadAllLines(path), path);
            var objs = bm.Objects.Where(o => !o.IsSpinner).ToList();
            double r = bm.Radius, beat, t0, meas;
            var mv = Moves(bm, objs, out beat, out t0, out meas);
            return Report(bm, objs, mv, r, beat, t0, meas);
        }

        static List<Mv> Moves(Beatmap bm, List<HitObject> objs, out double beat, out double t0, out double meas)
        {
            double r = bm.Radius;
            var red = bm.Timing.FirstOrDefault(t => t.Uninherited);
            beat = red != null ? red.BeatLength : 500; t0 = red != null ? red.Time : 0; meas = beat * (red != null ? red.Meter : 4);
            var mv = new List<Mv>();
            for (int i = 1; i < objs.Count; i++)
            {
                var p = objs[i - 1]; var h = objs[i];
                var m = new Mv { I = i, To = h.Pos, V = h.Pos - p.EndPos, Gap = (h.Time - p.EndTime) / beat, Nc = h.NewCombo, AfterSlider = p.IsSlider };
                m.D = m.V.Len; m.Measure = (int)Math.Floor((h.Time - t0 + 2) / meas);
                m.Jump = m.D >= 2.2 * r && m.Gap >= 0.15 && m.Gap <= 1.05;
                mv.Add(m);
            }
            // virages entre deux sauts consecutifs
            for (int j = 1; j < mv.Count; j++)
            {
                var a = mv[j - 1]; var b = mv[j];
                if (!a.Jump || !b.Jump) continue;
                b.Turn = Ang(a.V, b.V); b.Side = Math.Sign(Vec.Cross(a.V, b.V));
            }
            // classes : alternance de sens du virage = va-et-vient ; meme sens = rotation (triangle, carre, etoile)
            for (int j = 2; j < mv.Count; j++)
            {
                var a = mv[j - 1]; var b = mv[j];
                if (!b.Jump || !a.Jump || b.Turn == 0) continue;
                if (b.Turn < 30) { b.Cls = "lineaire"; continue; }
                bool alt = a.Turn > 0 && a.Side != 0 && b.Side != 0 && a.Side != b.Side;
                bool same = a.Turn > 0 && a.Side == b.Side;
                if (b.Turn >= 150) b.Cls = "aller-retour";
                else if (alt) b.Cls = b.Turn >= 95 ? "zigzag" : "vague";
                else if (same) b.Cls = b.Turn >= 140 ? "etoile" : b.Turn >= 100 ? "triangle" : b.Turn >= 70 ? "carre" : "courbe";
                else b.Cls = "autre";
                // echelle : le saut est parallele a celui d'il y a 2 sauts (meme direction) -> lignes paralleles qui glissent
                if (j >= 3 && mv[j - 2].Jump && (b.Cls == "aller-retour" || b.Cls == "zigzag"))
                {
                    var c = mv[j - 2];
                    if (Ang(c.V, b.V) < 25 && b.D / Math.Max(1, c.D) > 0.8 && b.D / Math.Max(1, c.D) < 1.25)
                    {
                        double drift = (b.To - c.To).Len;
                        if (drift > 0.9 * r) b.Cls += drift > 2.5 * r ? " glissant" : " fixe-mouvant"; else b.Cls += " fixe";
                    }
                }
            }
            return mv;
        }

        // ---------- vocabulaire mesure sur la bibliotheque ----------
        public class Feat
        {
            public string Mapper, File; public double Stars; public int Jumps, Notes;
            public Dictionary<string, int> Cls = new Dictionary<string, int>();
            public int Glide, Fixed, Cross, Edge, LinChains, LinNotes, Q;
            public double D14, D12, Combo;
            public int StreamNotes, Bursts, Streams, Deaths, Spaced, Stacked, Cut, SLin, SCurve, SZig;
            public double StreamSp; public int Triples;
            public Dictionary<string, string> Example = new Dictionary<string, string>();
        }

        public static Feat Measure(string path, double stars)
        {
            var bm = OsuParser.ParseLines(File.ReadAllLines(path), path);
            if (bm.Mode != 0) return null;
            var objs = bm.Objects.Where(o => !o.IsSpinner).ToList();
            if (objs.Count < 100) return null;
            double r = bm.Radius, beat, t0, meas;
            var mv = Moves(bm, objs, out beat, out t0, out meas);
            var f = new Feat { File = path, Stars = stars, Notes = objs.Count };
            string ver = bm.Meta("Version"); int ap = ver.IndexOf("'s ");
            f.Mapper = ap > 0 ? ver.Substring(0, ap) : bm.Meta("Creator");
            var jumps = mv.Where(m => m.Jump).ToList(); f.Jumps = jumps.Count;
            foreach (var m in jumps.Where(m => m.Cls != ""))
            {
                string k = m.Cls.Split(' ')[0]; int c; f.Cls[k] = f.Cls.TryGetValue(k, out c) ? c + 1 : 1;
                if (!f.Example.ContainsKey(k)) f.Example[k] = path + " | " + (int)objs[m.I].Time;
            }
            f.Glide = jumps.Count(m => m.Cls.EndsWith("glissant")); f.Fixed = jumps.Count(m => m.Cls.EndsWith(" fixe"));
            f.Cross = jumps.Count(m => m.D >= 340); f.Q = jumps.Count(m => m.Gap < 0.37);
            if (f.Cross > 0) f.Example["cross-screen"] = path + " | " + (int)objs[jumps.First(m => m.D >= 340).I].Time;
            if (f.Glide > 0) f.Example["echelle"] = path + " | " + (int)objs[jumps.First(m => m.Cls.EndsWith("glissant")).I].Time;
            f.Edge = jumps.Count(m => m.To.X < 48 || m.To.X > 464 || m.To.Y < 48 || m.To.Y > 336);
            f.D14 = Med(jumps.Where(m => m.Gap < 0.37).Select(m => m.D)); f.D12 = Med(jumps.Where(m => m.Gap >= 0.37 && m.Gap < 0.75).Select(m => m.D));
            // chaines lineaires : >= 3 sauts d'affilee, virage < 30 deg
            int run = 0;
            for (int j = 0; j < mv.Count; j++)
            {
                if (mv[j].Jump && mv[j].Cls == "lineaire") run++;
                else { if (run >= 2) { f.LinChains++; f.LinNotes += run + 2; if (!f.Example.ContainsKey("lineaire-chaine")) f.Example["lineaire-chaine"] = path + " | " + (int)objs[mv[j - 1].I].Time; } run = 0; }
            }
            var combo = new List<double>(); int cl = 0;
            foreach (var o in objs) { if (o.NewCombo && cl > 0) { combo.Add(cl); cl = 0; } cl++; }
            f.Combo = Med(combo);
            // streams : >= 3 cercles a <= 0.3 temps d'ecart, chaque pas < 2.2 rayons (sinon ce sont des speed jumps)
            int i0 = 0;
            while (i0 < objs.Count)
            {
                int i1 = i0;
                while (i1 + 1 < objs.Count && objs[i1 + 1].IsCircle && objs[i1].IsCircle && (objs[i1 + 1].Time - objs[i1].Time) / beat <= 0.3 && (objs[i1 + 1].Pos - objs[i1].Pos).Len < 2.2 * r) i1++;
                int len = i1 - i0 + 1;
                if (len >= 3)
                {
                    var sp = new List<double>(); var turns = new List<double>(); var sides = new List<int>();
                    for (int k = i0 + 1; k <= i1; k++) sp.Add((objs[k].Pos - objs[k - 1].Pos).Len);
                    for (int k = i0 + 2; k <= i1; k++)
                    {
                        Vec a = objs[k - 1].Pos - objs[k - 2].Pos, b = objs[k].Pos - objs[k - 1].Pos;
                        if (a.Len > 3 && b.Len > 3) { turns.Add(Ang(a, b)); sides.Add(Math.Sign(Vec.Cross(a, b))); }
                    }
                    double msp = Med(sp); f.StreamNotes += len; f.StreamSp += msp * len;
                    string kind = len == 3 ? "triple" : len <= 8 ? "burst" : len < 32 ? "stream" : "deathstream";
                    if (len == 3) f.Triples++; else if (len <= 8) f.Bursts++; else if (len < 32) f.Streams++; else f.Deaths++;
                    if (msp < 0.25 * r) { f.Stacked++; kind = "stream-empile"; }
                    else if (msp >= 2 * r * 0.95) { f.Spaced++; kind = "stream-espace"; }
                    if (sp.Max() > 2.5 * Math.Max(4, msp) && len >= 6) { f.Cut++; if (!f.Example.ContainsKey("stream-coupe")) f.Example["stream-coupe"] = path + " | " + (int)objs[i0].Time; }
                    if (turns.Count > 0 && msp >= 0.25 * r)
                    {
                        double mt = Med(turns); int flips = 0; for (int k = 1; k < sides.Count; k++) if (sides[k] != sides[k - 1] && sides[k] != 0) flips++;
                        if (mt < 12) f.SLin++; else if (flips > sides.Count / 2) f.SZig++; else f.SCurve++;
                    }
                    if (!f.Example.ContainsKey(kind)) f.Example[kind] = path + " | " + (int)objs[i0].Time;
                }
                i0 = i1 + 1;
            }
            if (f.StreamNotes > 0) f.StreamSp /= f.StreamNotes;
            return f;
        }

        public static string Library(string songs, string osuDb, string outMd, int limit)
        {
            var entries = OsuDb.Read(osuDb).Where(e => e.Mode == 0 && !double.IsNaN(e.Stars) && e.Stars >= 4.5).ToList();
            var rnd = new Random(11); entries = entries.OrderBy(e => rnd.Next()).Take(limit > 0 ? limit : 3000).ToList();
            var feats = new List<Feat>();
            foreach (var e in entries)
            {
                try { var p = Path.Combine(songs, e.Folder, e.OsuFile); if (!File.Exists(p)) continue; var f = Measure(p, e.Stars); if (f != null && f.Jumps + f.StreamNotes > 50) feats.Add(f); } catch { }
            }
            var classes = new[] { "aller-retour", "zigzag", "lineaire", "triangle", "carre", "etoile", "courbe", "vague" };
            var sb = new StringBuilder();
            sb.AppendLine("# Vocabulaire des patterns mesure sur la bibliotheque");
            sb.AppendLine(string.Format(ci, "{0} diffs osu!standard >= 4.5* (tirage aleatoire). Saut = >= 2.2 rayons a 1/4..1/1 ; stream = >= 3 cercles a <= 1/4 et < 2.2 rayons par pas. Formes = virage entre deux sauts (voir jumpstyle).", feats.Count));
            sb.AppendLine();
            sb.AppendLine("## Sauts par niveau (part des sauts classes)");
            sb.AppendLine("| tier | diffs | sauts/diff | 1/4 (speed jumps) | " + string.Join(" | ", classes) + " | echelles /100 sauts | chaines lineaires /diff | cross-screen (>=340px) | pres des bords | 1/4 med px | 1/2 med px | combo med |");
            sb.AppendLine("|" + string.Concat(Enumerable.Repeat("---|", 12 + classes.Length)));
            var tiers = new[] { 4.5, 5.5, 6.5, 7.5, 8.5, 99 };
            for (int ti = 0; ti + 1 < tiers.Length; ti++)
            {
                var g = feats.Where(x => x.Stars >= tiers[ti] && x.Stars < tiers[ti + 1]).ToList(); if (g.Count == 0) continue;
                int J = g.Sum(x => x.Jumps), JC = g.Sum(x => x.Cls.Values.Sum());
                sb.AppendLine(string.Format(ci, "| {0}-{1}* | {2} | {3:0} | {4} | {5} | {6:0.0} | {7:0.0} | {8} | {9} | {10:0} | {11:0} | {12:0.0} |",
                    tiers[ti], tiers[ti + 1] > 50 ? "+" : tiers[ti + 1].ToString(ci), g.Count, (double)J / g.Count, P(g.Sum(x => x.Q), J),
                    string.Join(" | ", classes.Select(c => P(g.Sum(x => { int v; return x.Cls.TryGetValue(c, out v) ? v : 0; }), JC))),
                    100.0 * g.Sum(x => x.Glide + x.Fixed) / Math.Max(1, J), (double)g.Sum(x => x.LinChains) / g.Count, P(g.Sum(x => x.Cross), J), P(g.Sum(x => x.Edge), J),
                    Med(g.Where(x => x.D14 > 0).Select(x => x.D14)), Med(g.Where(x => x.D12 > 0).Select(x => x.D12)), Med(g.Select(x => x.Combo))));
            }
            sb.AppendLine();
            sb.AppendLine("## Streams par niveau");
            sb.AppendLine("| tier | notes de stream /diff | triples | bursts 4-8 | streams 9-31 | deathstreams 32+ | espaces (sans chevauchement) | empiles | coupes | lineaires | courbes | zigzag | espacement moyen px |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            for (int ti = 0; ti + 1 < tiers.Length; ti++)
            {
                var g = feats.Where(x => x.Stars >= tiers[ti] && x.Stars < tiers[ti + 1]).ToList(); if (g.Count == 0) continue;
                int runs = g.Sum(x => x.Triples + x.Bursts + x.Streams + x.Deaths), shp = g.Sum(x => x.SLin + x.SCurve + x.SZig);
                sb.AppendLine(string.Format(ci, "| {0}-{1}* | {2:0} | {3:0.0} | {4:0.0} | {5:0.0} | {6:0.00} | {7} | {8} | {9} | {10} | {11} | {12} | {13:0} |",
                    tiers[ti], tiers[ti + 1] > 50 ? "+" : tiers[ti + 1].ToString(ci), (double)g.Sum(x => x.StreamNotes) / g.Count,
                    (double)g.Sum(x => x.Triples) / g.Count, (double)g.Sum(x => x.Bursts) / g.Count, (double)g.Sum(x => x.Streams) / g.Count, (double)g.Sum(x => x.Deaths) / g.Count,
                    P(g.Sum(x => x.Spaced), runs), P(g.Sum(x => x.Stacked), runs), P(g.Sum(x => x.Cut), runs), P(g.Sum(x => x.SLin), shp), P(g.Sum(x => x.SCurve), shp), P(g.Sum(x => x.SZig), shp),
                    g.Sum(x => x.StreamSp * x.StreamNotes) / Math.Max(1, g.Sum(x => x.StreamNotes))));
            }
            // voix des mappeurs : forme dominante de chacun (>= 6 diffs >= 6*)
            sb.AppendLine();
            sb.AppendLine("## Voix des mappeurs (>= 6 diffs a 6* et plus) : ce qui les distingue de la moyenne");
            var hi = feats.Where(x => x.Stars >= 6).ToList();
            var avg = new Dictionary<string, double>();
            int JH = Math.Max(1, hi.Sum(x => x.Cls.Values.Sum()));
            foreach (var c in classes) avg[c] = (double)hi.Sum(x => { int v; return x.Cls.TryGetValue(c, out v) ? v : 0; }) / JH;
            sb.AppendLine("| mappeur | diffs | etoiles med | signature (formes nettement au-dessus de la moyenne) | 1/4 | echelles /100 | cross-screen | streams /diff | combo |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
            foreach (var g in hi.GroupBy(x => x.Mapper).Where(g => g.Count() >= 6).OrderByDescending(g => g.Count()).Take(45))
            {
                var l = g.ToList(); int J = Math.Max(1, l.Sum(x => x.Jumps)), JC = Math.Max(1, l.Sum(x => x.Cls.Values.Sum()));
                var sig = classes.Select(c => new { c, v = (double)l.Sum(x => { int v; return x.Cls.TryGetValue(c, out v) ? v : 0; }) / JC })
                    .Where(z => z.v > avg[z.c] * 1.3 && z.v > 0.05).OrderByDescending(z => z.v / Math.Max(0.01, avg[z.c])).Select(z => z.c + " " + (100 * z.v).ToString("0", ci) + "%");
                sb.AppendLine(string.Format(ci, "| {0} | {1} | {2:0.0} | {3} | {4} | {5:0.0} | {6} | {7:0} | {8:0} |", g.Key.Replace("|", "/"), l.Count, Med(l.Select(x => x.Stars)),
                    OrDefault(string.Join(", ", sig)), P(l.Sum(x => x.Q), J), 100.0 * l.Sum(x => x.Glide + x.Fixed) / J, P(l.Sum(x => x.Cross), J),
                    (double)l.Sum(x => x.StreamNotes) / l.Count, Med(l.Select(x => x.Combo))));
            }
            // exemples a regarder avec preview
            sb.AppendLine();
            sb.AppendLine("## Exemples par terme (fichier | ms) a ouvrir avec preview -Measures 0.5");
            var terms = new[] { "aller-retour", "zigzag", "lineaire", "lineaire-chaine", "cross-screen", "echelle", "triangle", "carre", "etoile", "courbe", "triple", "burst", "stream", "deathstream", "stream-espace", "stream-empile", "stream-coupe" };
            foreach (var t in terms)
            {
                var ex = feats.Where(x => x.Stars >= 6 && x.Example.ContainsKey(t)).OrderBy(x => rnd.Next()).Take(3).Select(x => x.Example[t]).ToList();
                if (ex.Count > 0) sb.AppendLine("- " + t + " : " + string.Join(" ; ", ex.Select(x => x.Replace(songs, "Songs"))));
            }
            File.WriteAllText(outMd, sb.ToString(), new UTF8Encoding(false));
            return sb.ToString();
        }

        static string Report(Beatmap bm, List<HitObject> objs, List<Mv> mv, double r, double beat, double t0, double meas)
        {
            var jumps = mv.Where(m => m.Jump).ToList();
            var sb = new StringBuilder();
            sb.AppendLine("# Grammaire des sauts : " + bm.Meta("Artist") + " - " + bm.Meta("Title") + " [" + bm.Meta("Version") + "] par " + bm.Meta("Creator"));
            sb.AppendLine(string.Format(ci, "CS{0} (rayon {1:0} px) | BPM {2:0.#} | {3} objets | sauts (>= 2.2 rayons, 1/4 a 1/1) : {4}", bm.CS, r, 60000 / beat, objs.Count, jumps.Count));
            if (jumps.Count == 0) { sb.AppendLine("Aucun saut : map de streams/sliders."); return sb.ToString(); }
            int q = jumps.Count(m => m.Gap < 0.37), h2 = jumps.Count(m => m.Gap >= 0.37 && m.Gap < 0.75), w1 = jumps.Count - q - h2;
            sb.AppendLine(string.Format(ci, "Rythme des sauts : 1/4 {0} | 1/2 {1} | 3/4-1/1 {2}  -> {3}", P(q, jumps.Count), P(h2, jumps.Count), P(w1, jumps.Count),
                q > jumps.Count / 2 ? "sauts RAPIDES (speed jumps) : chaque note en 1/4 est un saut" : "sauts classiques sur les 1/2 et les temps"));
            sb.AppendLine(string.Format(ci, "Espacement : 1/4 mediane {0:0} px | 1/2 mediane {1:0} px | p90 {2:0} px | max {3:0} px",
                Med(jumps.Where(m => m.Gap < 0.37).Select(m => m.D)), Med(jumps.Where(m => m.Gap >= 0.37 && m.Gap < 0.75).Select(m => m.D)),
                jumps.Select(m => m.D).OrderBy(x => x).ElementAt((int)(jumps.Count * 0.9)), jumps.Max(m => m.D)));
            var cls = jumps.Where(m => m.Cls != "").GroupBy(m => m.Cls.Split(' ')[0]).OrderByDescending(g => g.Count()).ToList();
            int nc = jumps.Count(m => m.Cls != "");
            sb.AppendLine("Formes (virage entre deux sauts ; va-et-vient = le sens du virage alterne) : " + string.Join(" | ", cls.Select(g => g.Key + " " + P(g.Count(), nc))));
            var glide = jumps.Count(m => m.Cls.EndsWith("glissant")); var fixe = jumps.Count(m => m.Cls.EndsWith(" fixe")); var fm = jumps.Count(m => m.Cls.EndsWith("fixe-mouvant"));
            sb.AppendLine(string.Format(ci, "Aller-retours/zigzags paralleles (meme vecteur 2 sauts plus tard) : {0} fixes, {1} qui bougent un peu, {2} qui glissent (echelle de lignes paralleles)", fixe, fm, glide));
            sb.AppendLine(string.Format(ci, "Virage median {0:0} deg ; sauts tout droit (< 30 deg) {1}", Med(jumps.Where(m => m.Turn > 0).Select(m => m.Turn)), P(jumps.Count(m => m.Turn > 0 && m.Turn < 30), jumps.Count(m => m.Turn > 0))));
            // combos
            var combo = new List<int>(); int cl = 0;
            foreach (var o in objs) { if (o.NewCombo && cl > 0) { combo.Add(cl); cl = 0; } cl++; }
            if (cl > 0) combo.Add(cl);
            int ncOnJump = jumps.Count(m => m.Nc);
            sb.AppendLine(string.Format(ci, "NC : combo median {0} objets ; {1} des sauts arrivent sur un NC ; NC sur un aller-retour : {2}",
                Med(combo.Select(c => (double)c)), P(ncOnJump, jumps.Count), P(jumps.Count(m => m.Nc && m.Cls.StartsWith("aller-retour")), Math.Max(1, jumps.Count(m => m.Cls.StartsWith("aller-retour"))))));
            int kicks = objs.Count(o => o.IsSlider && o.Slides == 1 && (o.EndTime - o.Time) <= 0.51 * beat);
            sb.AppendLine(string.Format(ci, "Sliders : {0} dont {1} kick sliders (<= 1/2 temps) ; sauts qui partent d'un bout de slider : {2}", objs.Count(o => o.IsSlider), kicks, P(jumps.Count(m => m.AfterSlider), jumps.Count)));
            // ecran
            var pts = jumps.Select(m => m.To).ToList();
            int edge = pts.Count(p => p.X < 48 || p.X > 464 || p.Y < 48 || p.Y > 336);
            sb.AppendLine(string.Format(ci, "Ecran : {0} des notes de saut a moins de 48 px d'un bord ; carte (4 x 3) :", P(edge, pts.Count)));
            for (int row = 0; row < 3; row++)
            {
                var line = new StringBuilder("   ");
                for (int col = 0; col < 4; col++) line.Append(P(pts.Count(p => Math.Min(3, (int)(p.X / 128)) == col && Math.Min(2, (int)(p.Y / 128)) == row), pts.Count).PadLeft(6));
                sb.AppendLine(line.ToString());
            }
            // phrases de 4 mesures
            sb.AppendLine();
            sb.AppendLine("Par phrase (4 mesures) : sauts, espacement debut -> fin de phrase, forme dominante, combo median");
            foreach (var g in jumps.GroupBy(m => m.Measure / 4).OrderBy(g => g.Key))
            {
                var l = g.ToList(); if (l.Count < 4) continue;
                int third = Math.Max(1, l.Count / 3);
                var dom = l.Where(m => m.Cls != "").GroupBy(m => m.Cls).OrderByDescending(x => x.Count()).Take(2).Select(x => x.Key + " " + P(x.Count(), l.Count(m => m.Cls != "")));
                sb.AppendLine(string.Format(ci, "  m{0:000}-m{1:000} : {2,3} sauts | {3:0} -> {4:0} px | {5}", g.Key * 4, g.Key * 4 + 3, l.Count,
                    Med(l.Take(third).Select(m => m.D)), Med(l.Skip(l.Count - third).Select(m => m.D)), string.Join(", ", dom)));
            }
            // consignes
            sb.AppendLine();
            sb.AppendLine("## Consignes tirees de cette map (a recopier dans le brief)");
            var top = cls.Count > 0 ? cls[0].Key : "";
            if (q > jumps.Count / 2) sb.AppendLine("- Les sauts sont en 1/4 : ils se lisent par PAIRES (deux notes = un trait). Ne jamais changer la longueur d'un saut sans changer celle de son partenaire.");
            if (top == "aller-retour" || top == "zigzag") sb.AppendLine("- Forme de base : va-et-vient. Chaque saut repart presque a l'oppose du precedent (virage median " + Med(jumps.Where(m => m.Turn > 0).Select(m => m.Turn)).ToString("0", ci) + " deg) ; les traits sont paralleles et se decalent un peu a chaque paire (lignes qui glissent), ce qui rend la lecture evidente.");
            if (glide + fm > jumps.Count / 6) sb.AppendLine("- Les lignes avancent comme une echelle : meme vecteur toutes les 2 notes, la paire suivante glisse a cote. Garder ce parallelisme.");
            if (edge > pts.Count / 3) sb.AppendLine("- Les sauts utilisent tout l'ecran (" + P(edge, pts.Count) + " pres des bords) : les grandes paires traversent l'ecran, mais toujours dans la continuite de la precedente.");
            sb.AppendLine("- Combos courts (" + Med(combo.Select(c => (double)c)).ToString("0", ci) + " objets) : le NC marque le debut de chaque trait/paire, pas un changement de direction aleatoire.");
            if (kicks > objs.Count(o => o.IsSlider) / 2) sb.AppendLine("- Les kick sliders servent de respiration en fin de mesure : ils restent courts et rapides.");
            sb.AppendLine("- Pour changer la difficulte sans casser la lisibilite : transformer des PHRASES ENTIERES (echelle uniforme autour du centre, miroir, CS), jamais combo par combo ni saut par saut.");
            sb.AppendLine("- Pour innover : reprendre ces formes (va-et-vient paralleles, echelles, rotations) sur d'autres passages ou d'autres orientations, avec le meme espacement et la meme regularite.");
            return sb.ToString();
        }
    }
}

// OsuCompose.cs - recomposition LISIBLE de sections d'une map existante avec le vocabulaire des sauts,
// et greffe d'une portion d'une autre diff (meme son, meme calage).
//
// "pattern": "lines" : les notes d'une section sont rangees en TRAITS (lignes droites, notes regulierement espacees,
// un trait = un temps ou n notes), un NC par trait. Les traits sont paralleles et se suivent selon "link" :
//   snake     -> le trait suivant repart en sens inverse une rangee plus loin (serpentin, transitions courtes)
//   return    -> le trait suivant repart du meme cote (long saut de retour = alternance rapide / long jump)
//   alternate -> serpentin et retour en alternance
//   cross     -> le trait suivant part du cote oppose de l'ecran (cross-screen a chaque trait)
// "notes": 2 et un grand "spacing" = aller-retours lineaires cross-screen.
// Les sliders gardent leur forme, tournee pour que leur fin continue le trait.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OsuMapping
{
    public static class Compose
    {
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;
        const double W = 512, H = 384;
        static Vec F(Vec v, bool fx, bool fy) { return new Vec(fx ? -v.X : v.X, fy ? -v.Y : v.Y); }
        static double AngOf(Vec v) { return Math.Atan2(v.Y, v.X); }

        // distance du point c au bord du rectangle [m, W-m] x [m, H-m] en suivant la direction unitaire u
        static double ToEdge(Vec c, Vec u, double m)
        {
            double tx = Math.Abs(u.X) < 1e-9 ? 1e9 : (u.X > 0 ? (W - m - c.X) / u.X : (m - c.X) / u.X);
            double ty = Math.Abs(u.Y) < 1e-9 ? 1e9 : (u.Y > 0 ? (H - m - c.Y) / u.Y : (m - c.Y) / u.Y);
            return Math.Max(0, Math.Min(tx, ty));
        }

        public static void Apply(Beatmap bm, List<HitObject> objs, Vec[] pos, bool[,] flips, double[] rot, int[] nc, IList sections, double r)
        {
            var red = bm.Timing.FirstOrDefault(tp => tp.Uninherited);
            double redT = red != null ? red.Time : 0;
            foreach (var so in sections)
            {
                var s = (IDictionary<string, object>)so;
                string pat = J.S(s, "pattern", "lines");
                if (pat == "keep") continue;
                double t0 = J.D(s, "startMs", 0), t1 = J.D(s, "endMs", 1e9);
                double sp = J.D(s, "spacing", 150), rowStep = J.D(s, "rowStep", 100), maxLen = J.D(s, "length", 460);
                int maxN = (int)J.D(s, "notes", 4);
                string link = J.S(s, "link", "alternate");
                double ang = J.D(s, "angle", 0) * Math.PI / 180, tilt = J.D(s, "tilt", 0) * Math.PI / 180;
                bool ncLines = J.B(s, "nc", true), beatLines = J.B(s, "beatLines", true);
                double m = r + 4;
                var idx = Enumerable.Range(0, objs.Count).Where(i => !objs[i].IsSpinner && objs[i].Time >= t0 - 1 && objs[i].Time < t1).ToList();
                if (idx.Count < 2) continue;
                // decoupe en traits
                var lines = new List<List<int>>();
                foreach (int i in idx)
                {
                    var h = objs[i]; bool brk = lines.Count == 0;
                    if (!brk)
                    {
                        var cur = lines[lines.Count - 1]; var p = objs[cur[cur.Count - 1]];
                        double gap = (h.Time - p.EndTime) / h.BeatLength;
                        double ph = (h.Time - redT) / h.BeatLength; bool onBeat = Math.Abs(ph - Math.Round(ph)) < 0.04;
                        // longueur minimale du trait (cordes des sliders + pas minimal) : au-dela de ~380 px il ne tient pas a l'ecran
                        double est = cur.Sum(i2 => objs[i2].IsSlider && objs[i2].Slides % 2 == 1 ? (objs[i2].EndPos - objs[i2].Pos).Len : 0) + cur.Count * Math.Max(2.2 * r, Math.Min(sp, 2.2 * r * 1.3)) + (h.IsSlider && h.Slides % 2 == 1 ? (h.EndPos - h.Pos).Len : 0);
                        if (gap > 0.3 || cur.Count >= maxN || (beatLines && onBeat && cur.Count >= 2) || est > (pat == "cross" ? 250 : 380)) brk = true;
                    }
                    if (brk) lines.Add(new List<int>());
                    lines[lines.Count - 1].Add(i);
                }
                // etat : rangee (le long de la perpendiculaire), sens du trait
                double rowPos = J.D(s, "rowStart", 0); int rowDir = 1, side = 1;
                double turn = J.D(s, "turn", 0) * Math.PI / 180;   // rotation progressive des traits (eventail, pas une grille)
                // "cross" : traits rayonnants. Chaque trait part du bord (anneau elliptique), file vers le centre en notes rapides,
                // puis un long saut DANS LA MEME LIGNE l'emmene au bord oppose ; l'axe tourne de "rotate" degres a chaque trait.
                double phi = J.D(s, "phase", 200) * Math.PI / 180, rotStep = J.D(s, "rotate", 30) * Math.PI / 180, ring = J.D(s, "ring", 0.9);
                for (int li = 0; li < lines.Count; li++)
                {
                    var L = lines[li];
                    if (pat == "cross")
                    {
                        Vec cen = new Vec(W / 2, H / 2);
                        Vec anchor = cen + new Vec((W / 2 - m) * ring * Math.Cos(phi), (H / 2 - m) * ring * Math.Sin(phi));
                        // trait le long du bord (tangente de l'anneau, dans le sens de la rotation) : les notes rapides restent au bord,
                        // le saut suivant traverse l'ecran (comme Carbone) ; rien ne s'entasse au centre
                        Vec uu = new Vec(-(W / 2 - m) * Math.Sin(phi), (H / 2 - m) * Math.Cos(phi)).Norm() * (rotStep >= 0 ? 1 : -1);
                        var extC = new double[L.Count];
                        for (int k = 0; k < L.Count; k++)
                        {
                            var h = objs[L[k]]; if (!h.IsSlider) continue;
                            bool fx = flips[L[k], 0], fy = flips[L[k], 1]; Vec e0 = F(h.EndPos - h.Pos, fx, fy);
                            if (h.Slides % 2 == 1 && e0.Len > 4) { rot[L[k]] = AngOf(uu) - AngOf(e0); extC[k] = e0.Len; }
                            else { Vec far = new Vec(0, 0); if (h.Path != null) foreach (var q in h.Path) { var v = F(q - h.Pos, fx, fy); if (v.Len > far.Len) far = v; } if (far.Len > 4) rot[L[k]] = AngOf(uu * -1) - AngOf(far); }
                        }
                        double gapsC = Math.Max(1, L.Count - 1), spc = sp;
                        double availC = ToEdge(anchor, uu, m) + ToEdge(anchor, uu * -1, m);
                        if (extC.Sum() + gapsC * spc > availC) spc = Math.Max(2.2 * r, (availC - extC.Sum()) / gapsC);
                        if (extC.Sum() + gapsC * spc > availC + 1)
                        {
                            // trop long pour longer ce bord (coin, sliders longs) : le trait part vers le centre a la place
                            uu = (cen - anchor).Norm();
                            for (int k = 0; k < L.Count; k++) { var h = objs[L[k]]; if (!h.IsSlider) continue; Vec e0 = F(h.EndPos - h.Pos, flips[L[k], 0], flips[L[k], 1]); if (h.Slides % 2 == 1 && e0.Len > 4) rot[L[k]] = AngOf(uu) - AngOf(e0); }
                            spc = Math.Max(2.2 * r, Math.Min(sp, ((anchor - cen).Len * 1.6 - extC.Sum()) / gapsC));
                        }
                        Vec pc = anchor - uu * ((extC.Sum() + (L.Count - 1) * spc) / 2);   // trait centre sur le point d'ancrage
                        for (int k = 0; k < L.Count; k++) { pos[L[k]] = pc; if (ncLines) nc[L[k]] = k == 0 ? 1 : -1; pc = pc + uu * (extC[k] + spc); }
                        double mnX = 1e9, mnY = 1e9, mxX = -1e9, mxY = -1e9;
                        foreach (int i in L) { var h = objs[i]; var pts = new List<Vec> { pos[i] }; if (h.IsSlider && h.Path != null) foreach (var q in h.Path) pts.Add(pos[i] + F(q - h.Pos, flips[i, 0], flips[i, 1]).Rot(rot[i])); foreach (var q in pts) { mnX = Math.Min(mnX, q.X); mxX = Math.Max(mxX, q.X); mnY = Math.Min(mnY, q.Y); mxY = Math.Max(mxY, q.Y); } }
                        double ssx = mnX < m ? m - mnX : (mxX > W - m ? W - m - mxX : 0), ssy = mnY < m ? m - mnY : (mxY > H - m ? H - m - mxY : 0);
                        if (ssx != 0 || ssy != 0) foreach (int i in L) pos[i] = pos[i] + new Vec(ssx, ssy);
                        phi += Math.PI + rotStep;
                        continue;
                    }
                    // eventail qui va et vient (onde triangulaire de +-turnMax), jamais une rotation qui s'accumule
                    double turnMax = J.D(s, "turnMax", 30) * Math.PI / 180, tw = li * turn;
                    if (turnMax > 0 && Math.Abs(turn) > 1e-9) { double per = 4 * turnMax, x = ((tw % per) + per) % per; tw = x < 2 * turnMax ? x - turnMax : 3 * turnMax - x; }
                    double a = ang + tw + (li % 2 == 0 ? tilt : -tilt);
                    Vec u0 = new Vec(Math.Cos(a), Math.Sin(a)), n = new Vec(-u0.Y, u0.X);
                    Vec u = u0 * side;
                    double rowMax = Math.Max(0, Math.Min(Math.Abs(n.X) < 1e-9 ? 1e9 : (W / 2) / Math.Abs(n.X), Math.Abs(n.Y) < 1e-9 ? 1e9 : (H / 2) / Math.Abs(n.Y)) - m - 10);
                    if (link == "cross")
                    {
                        // cross : un trait en haut, un en bas (ou gauche/droite), et chaque cote derive de rowStep tous les 2 traits
                        // -> deux traits du meme cote visibles ensemble ne se superposent jamais
                        double rowMin = J.D(s, "rowMin", 60), span = Math.Max(0, rowMax - rowMin), b = 0;
                        if (span > 0) { double per = 2 * span, x = (((li / 2) * rowStep % per) + per) % per; b = x < span ? x : per - x; }
                        rowPos = (li % 2 == 0 ? -1 : 1) * (rowMin + b);
                    }
                    rowPos = Math.Max(-rowMax, Math.Min(rowMax, rowPos));
                    // "slide" : le centre du trait glisse le long du trait d'une ligne a l'autre (dans +-slideMax),
                    // pour que deux traits de la meme rangee ne tombent pas l'un sur l'autre
                    double slide = J.D(s, "slide", 0), slideMax = J.D(s, "slideMax", 120), sw = li * slide;
                    if (slide != 0 && slideMax > 0) { double per = 2 * slideMax; sw = (((sw % per) + per) % per) - slideMax; }   // dents de scie : jamais deux fois au meme endroit a 2 traits d'ecart
                    Vec C0 = new Vec(W / 2, H / 2) + n * rowPos + u0 * sw;
                    // longueurs : sliders orientes le long du trait (2e essai a l'horizontale si le trait ne tient pas)
                    var ext = new double[L.Count];
                    int gaps = L.Count - 1; double chords = 0, avail = 0;
                    for (int attempt = 0; attempt < 2; attempt++)
                    {
                    if (attempt == 1) { u = new Vec(u.X >= 0 ? 1 : -1, 0); C0 = new Vec(W / 2, C0.Y); }
                    for (int k = 0; k < L.Count; k++) { ext[k] = 0; rot[L[k]] = 0; }
                    for (int k = 0; k < L.Count; k++)
                    {
                        var h = objs[L[k]];
                        if (!h.IsSlider) continue;
                        bool fx = flips[L[k], 0], fy = flips[L[k], 1];
                        Vec e0 = F(h.EndPos - h.Pos, fx, fy);
                        if (h.Slides % 2 == 1 && e0.Len > 4) { rot[L[k]] = AngOf(u) - AngOf(e0); ext[k] = e0.Len; }
                        else
                        {
                            // slider a retour : corps tourne vers l'arriere, la note suivante part de la tete
                            Vec far = new Vec(0, 0); if (h.Path != null) foreach (var q in h.Path) { var v = F(q - h.Pos, fx, fy); if (v.Len > far.Len) far = v; }
                            if (far.Len > 4) rot[L[k]] = AngOf(u * -1) - AngOf(far);
                        }
                    }
                    chords = ext.Sum();
                    avail = Math.Min(maxLen, ToEdge(C0, u, m) + ToEdge(C0, u * -1, m));
                    if (chords + gaps * 2.2 * r <= avail) break;
                    }
                    double spl = sp;
                    if (gaps > 0 && chords + gaps * sp > avail) spl = Math.Max(2.2 * r, (avail - chords) / gaps);
                    double total = chords + gaps * spl;
                    Vec start = C0 - u * (total / 2);
                    Vec p0 = start;
                    for (int k = 0; k < L.Count; k++)
                    {
                        pos[L[k]] = p0;
                        if (ncLines) nc[L[k]] = k == 0 ? 1 : -1;
                        p0 = p0 + u * (ext[k] + spl);
                    }
                    // tout le trait (corps de sliders compris) dans l'ecran
                    double minX = 1e9, minY = 1e9, maxX = -1e9, maxY = -1e9;
                    foreach (int i in L)
                    {
                        var h = objs[i]; var pts = new List<Vec> { pos[i] };
                        if (h.IsSlider && h.Path != null) foreach (var q in h.Path) pts.Add(pos[i] + F(q - h.Pos, flips[i, 0], flips[i, 1]).Rot(rot[i]));
                        foreach (var q in pts) { minX = Math.Min(minX, q.X); maxX = Math.Max(maxX, q.X); minY = Math.Min(minY, q.Y); maxY = Math.Max(maxY, q.Y); }
                    }
                    double sx = minX < m ? m - minX : (maxX > W - m ? W - m - maxX : 0), sy = minY < m ? m - minY : (maxY > H - m ? H - m - maxY : 0);
                    if (sx != 0 || sy != 0) foreach (int i in L) pos[i] = pos[i] + new Vec(sx, sy);
                    // trait suivant
                    string lk = link == "alternate" ? (li % 2 == 0 ? "return" : "snake") : link;
                    if (lk == "snake") side = -side;
                    if (lk == "cross") { side = -side; rowPos = -rowPos + rowStep * rowDir; }
                    else rowPos += rowStep * rowDir;
                    if (Math.Abs(rowPos) > rowMax) { rowDir = -rowDir; rowPos += 2 * rowStep * rowDir; }
                }
            }
        }

        // ---------- greffe : remplace [s, e) de la base par la meme portion d'une autre diff (meme calage) ----------
        class Tp { public double T, Bl; public bool Red; public string[] P; }
        static List<Tp> Timing(string[] L)
        {
            var r = new List<Tp>(); bool inT = false;
            foreach (var raw in L)
            {
                var l = raw.Trim();
                if (l.StartsWith("[")) { inT = l == "[TimingPoints]"; continue; }
                if (!inT || l.Length == 0) continue;
                var p = l.Split(','); if (p.Length < 2) continue;
                var tp = new Tp { T = Num.D(p[0]), Bl = Num.D(p[1]), P = p };
                tp.Red = p.Length > 6 ? p[6].Trim() == "1" : tp.Bl > 0;
                r.Add(tp);
            }
            return r.Select((x, i) => new { x, i }).OrderBy(z => z.x.T).ThenBy(z => z.x.Red ? 0 : 1).ThenBy(z => z.i).Select(z => z.x).ToList();
        }
        static Tp ActiveAt(List<Tp> tl, double t) { Tp a = null; foreach (var x in tl) { if (x.T > t + 1) break; a = x; } return a; }
        static double Mult(Tp x) { return x == null || x.Red ? 1.0 : Math.Max(0.1, Math.Min(10, -100.0 / x.Bl)); }
        static double SM(string[] L) { foreach (var l in L) if (l.StartsWith("SliderMultiplier:")) return Num.D(l.Substring(17).Trim()); return 1.4; }

        public static string[] Splice(string[] B, string[] S, double s, double e)
        {
            double smB = SM(B), smS = SM(S);
            var tb = Timing(B); var ts = Timing(S);
            var outTp = new List<Tp>();
            foreach (var x in tb) if (x.Red || x.T < s || x.T >= e) outTp.Add(x);
            // SV de la source converti pour donner la meme vitesse en px/temps avec le SM de la base
            Func<Tp, double, Tp> green = (src, t) =>
            {
                var p = (string[])src.P.Clone(); double mult = Mult(src) * smS / smB;
                p[0] = t.ToString("0.###", ci); p[1] = (-100.0 / Math.Max(0.1, Math.Min(10, mult))).ToString("0.############", ci); if (p.Length > 6) p[6] = "0";
                return new Tp { T = t, Bl = Num.D(p[1]), Red = false, P = p };
            };
            var a0 = ActiveAt(ts, s); if (a0 != null) outTp.Add(green(a0, s));
            foreach (var x in ts) if (!x.Red && x.T > s && x.T < e) outTp.Add(green(x, x.T));
            if (!tb.Any(x => !x.Red && Math.Abs(x.T - e) < 1))
            {
                var be = ActiveAt(tb, e);
                if (be != null) { var p = (string[])be.P.Clone(); p[0] = e.ToString("0.###", ci); p[1] = (-100.0 / Mult(be)).ToString("0.############", ci); if (p.Length > 6) p[6] = "0"; outTp.Add(new Tp { T = e, Red = false, P = p }); }
            }
            outTp = outTp.Select((x, i) => new { x, i }).OrderBy(z => z.x.T).ThenBy(z => z.x.Red ? 0 : 1).ThenBy(z => z.i).Select(z => z.x).ToList();
            var hoB = Objects(B); var hoS = Objects(S);
            var ho = hoB.Where(l => { double t = Num.D(l.Split(',')[2]); return t < s || t >= e; })
                .Concat(hoS.Where(l => { double t = Num.D(l.Split(',')[2]); return t >= s && t < e; }))
                .OrderBy(l => Num.D(l.Split(',')[2])).ToList();
            var res = new List<string>(); string sec = "";
            foreach (var raw in B)
            {
                var l = raw.Trim();
                if (l.StartsWith("[") && l.EndsWith("]"))
                {
                    sec = l; res.Add(raw);
                    if (sec == "[TimingPoints]") res.AddRange(outTp.Select(x => string.Join(",", x.P)));
                    if (sec == "[HitObjects]") res.AddRange(ho);
                    continue;
                }
                if ((sec == "[TimingPoints]" || sec == "[HitObjects]") && l.Length > 0) continue;
                res.Add(raw);
            }
            return res.ToArray();
        }
        static List<string> Objects(string[] L)
        {
            var r = new List<string>(); bool inH = false;
            foreach (var raw in L) { var l = raw.Trim(); if (l.StartsWith("[")) { inH = l == "[HitObjects]"; continue; } if (inH && l.Length > 0 && !l.StartsWith("//")) r.Add(l); }
            return r;
        }
    }
}

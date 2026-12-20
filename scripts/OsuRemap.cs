// OsuRemap.cs - modifie une diff EXISTANTE au lieu de regenerer le placement.
// Le placement du mappeur est garde : chaque saut garde sa direction, seule sa longueur change (facteur k) ;
// streams/bursts (ecarts < ~3/8 de temps), stacks et forme des sliders sont gardes tels quels.
// Quand un objet sortirait de l'ecran, la suite du pattern est retournee en miroir (gauche-droite ou haut-bas),
// comme le font les mappeurs, plutot qu'ecrasee contre le bord. Timing, hitsounds, combos, kiai : inchanges.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace OsuMapping
{
    public class RemapResult { public double Stars, Scale, MedianJump, MedianCombo; public int Objects; public string[] Lines; }

    public static class Remap
    {
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;
        const double W = 512, H = 384;

        static bool In(Vec p, double m) { return p.X >= -m && p.X <= W + m && p.Y >= -m && p.Y <= H + m; }
        static Vec T(Vec v, bool fx, bool fy) { return new Vec(fx ? -v.X : v.X, fy ? -v.Y : v.Y); }

        // Un ecart est-il un saut a agrandir ? 1/2 a 2 temps (> 8 px) ; avec qMin > 0, aussi les 1/4 espaces d'au moins qMin px
        // (« speed jumps » : sur une map comme PENGUINS, ce sont eux les sauts, pas des streams).
        // options du mode uniforme (posees par Run pour chaque cible)
        public static bool Uniform, MirX, MirY;
        public static System.Collections.IList Sections;   // sections recomposees (OsuCompose), posees par Run

        static bool IsJump(double gap, double len, double qMin)
        {
            if (gap >= 0.37 && gap <= 2.1 && len > 8) return true;
            return qMin > 0 && gap >= 0.2 && gap < 0.37 && len >= qMin;
        }

        public static RemapResult Apply(string[] src, double k, bool kicks, IDictionary<string, object> diff, string version, string creator, string tags, string bgName)
        { return Apply(src, k, kicks, diff, version, creator, tags, bgName, 0, 0); }

        // Transforme les lignes d'une .osu. k = facteur des sauts ; kicks = sliders courts (<= 1/2 temps) -> 2 cercles.
        // comboLen > 0 : le saut qui mene a chaque nouveau combo devient un long jump d'au moins comboLen px (direction du mappeur,
        // miroir si l'ecran l'impose) ; a l'interieur des combos, les sauts restent rapides (facteur k) -> alternance long / rapide.
        public static RemapResult Apply(string[] src, double k, bool kicks, IDictionary<string, object> diff, string version, string creator, string tags, string bgName, double qMin, double comboLen)
        {
            var bm = OsuParser.ParseLines(src, null);
            var objs = bm.Objects;
            int n = objs.Count;
            var pos = new Vec[n]; var flips = new bool[n, 2];
            var jumps = new List<double>(); var longs = new List<double>();
            // groupes = combos (new combo), coupes aussi aux spinners et aux pauses >= 2 temps
            var groups = new List<List<int>>();
            for (int i = 0; i < n; i++)
            {
                var h = objs[i];
                bool cut = i == 0 || h.NewCombo || h.IsSpinner || objs[i - 1].IsSpinner || (h.Time - objs[i - 1].EndTime) > 2.1 * Math.Max(1, h.BeatLength);
                if (cut) groups.Add(new List<int>());
                groups[groups.Count - 1].Add(i);
            }
            bool gfx = false, gfy = false; Vec prevEnd = new Vec(256, 192); bool havePrev = false;
            if (Uniform)
            {
                // mode uniforme : toute la map est agrandie/reduite autour du centre de l'ecran (et miroir eventuel).
                // Les lignes, paralleles, aller-retours et formes du mappeur restent exactement les memes, seulement plus grands/petits.
                // Si s > 1 fait sortir une mesure de l'ecran, cette mesure seule est un peu moins agrandie.
                var C = new Vec(256, 192);
                var red0 = bm.Timing.FirstOrDefault(tp => tp.Uninherited);
                double meas = red0 != null ? red0.BeatLength * red0.Meter : 2000, mt0 = red0 != null ? red0.Time : 0;
                var byMeasure = new Dictionary<int, double>();
                for (int i = 0; i < n; i++)
                {
                    if (objs[i].IsSpinner) continue;
                    int m = (int)Math.Floor((objs[i].Time - mt0 + 2) / meas);
                    double sm = k;
                    var pts = new List<Vec> { objs[i].Pos };
                    if (objs[i].IsSlider && objs[i].Path != null) pts.AddRange(objs[i].Path);
                    foreach (var q in pts)
                    {
                        // tete agrandie + forme du slider gardee : la tete doit laisser la place au corps
                        Vec off = q - objs[i].Pos, d = objs[i].Pos - C;
                        if (Math.Abs(d.X) > 1e-6) { double lim = d.X > 0 ? (W - C.X - off.X) / d.X : (0 - C.X - off.X) / d.X; if (lim > 0) sm = Math.Min(sm, lim); }
                        if (Math.Abs(d.Y) > 1e-6) { double lim = d.Y > 0 ? (H - C.Y - off.Y) / d.Y : (0 - C.Y - off.Y) / d.Y; if (lim > 0) sm = Math.Min(sm, lim); }
                    }
                    double cur; byMeasure[m] = byMeasure.TryGetValue(m, out cur) ? Math.Min(cur, sm) : sm;
                }
                for (int i = 0; i < n; i++)
                {
                    flips[i, 0] = MirX; flips[i, 1] = MirY;
                    if (objs[i].IsSpinner) { pos[i] = objs[i].Pos; continue; }
                    int m = (int)Math.Floor((objs[i].Time - mt0 + 2) / meas);
                    double sm = Math.Max(Math.Min(1.0, k), byMeasure[m]);
                    Vec d = objs[i].Pos - C;
                    pos[i] = C + T(d * sm, MirX, MirY);
                    if (i > 0 && !objs[i - 1].IsSpinner)
                    {
                        double gap = (objs[i].Time - objs[i - 1].EndTime) / Math.Max(1, objs[i].BeatLength);
                        Vec pe = pos[i - 1] + T(objs[i - 1].EndPos - objs[i - 1].Pos, MirX, MirY);
                        if (gap >= 0.37 && gap <= 2.1) jumps.Add((pos[i] - pe).Len);
                        if (objs[i].NewCombo && gap >= 0.2 && gap <= 2.1) longs.Add((pos[i] - pe).Len);
                    }
                }
                // un slider dont le corps sortirait (tete rapprochee du centre, forme gardee) : on decale ce slider seul
                for (int i = 0; i < n; i++)
                {
                    var h = objs[i]; if (!h.IsSlider || h.Path == null) continue;
                    double mnX = pos[i].X, mxX = pos[i].X, mnY = pos[i].Y, mxY = pos[i].Y;
                    foreach (var q in h.Path) { var v = pos[i] + T(q - h.Pos, MirX, MirY); mnX = Math.Min(mnX, v.X); mxX = Math.Max(mxX, v.X); mnY = Math.Min(mnY, v.Y); mxY = Math.Max(mxY, v.Y); }
                    double sx = mnX < 0 ? -mnX : (mxX > W ? W - mxX : 0), sy = mnY < 0 ? -mnY : (mxY > H ? H - mxY : 0);
                    if (sx != 0 || sy != 0) pos[i] = pos[i] + new Vec(sx, sy);
                }
                groups.Clear();
            }
            foreach (var g in groups)
            {
                int first = g[0];
                if (objs[first].IsSpinner) { foreach (int i in g) { pos[i] = objs[i].Pos; flips[i, 0] = false; flips[i, 1] = false; } prevEnd = objs[first].Pos; havePrev = false; continue; }
                // forme du groupe en coordonnees relatives : sauts x k, streams/stacks inchanges
                double gk = k; Vec[] rel = null; Vec[] relEnd = null;
                Vec tr = havePrev ? objs[first].Pos - objs[first - 1].EndPos : new Vec(0, 0);
                double trGap = first > 0 ? (objs[first].Time - objs[first - 1].EndTime) / Math.Max(1, objs[first].BeatLength) : 0;
                double trS = IsJump(trGap, tr.Len, qMin) ? k : 1.0;
                // long jump entre combos (pas sur les stacks voulus < 30 px ni apres une pause)
                if (comboLen > 0 && havePrev && trGap >= 0.2 && trGap <= 2.1 && tr.Len >= 30) trS = Math.Max(trS, comboLen / tr.Len);
                Vec bestStart = new Vec(0, 0); bool bfx = gfx, bfy = gfy; double bestCost = double.MaxValue;
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    rel = new Vec[g.Count]; relEnd = new Vec[g.Count];
                    rel[0] = new Vec(0, 0); relEnd[0] = objs[first].EndPos - objs[first].Pos;
                    for (int j = 1; j < g.Count; j++)
                    {
                        var h = objs[g[j]]; var p = objs[g[j - 1]];
                        double gap = (h.Time - p.EndTime) / Math.Max(1, h.BeatLength);
                        Vec v = h.Pos - p.EndPos;
                        double s = IsJump(gap, v.Len, qMin) ? gk : 1.0;
                        rel[j] = relEnd[j - 1] + v * s; relEnd[j] = rel[j] + (h.EndPos - h.Pos);
                    }
                    // on essaie les 4 orientations du groupe entier ; on garde celle qui demande le moins de decalage
                    bestCost = double.MaxValue;
                    foreach (var f in new[] { new[] { gfx, gfy }, new[] { !gfx, gfy }, new[] { gfx, !gfy }, new[] { !gfx, !gfy } })
                    {
                        double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
                        for (int j = 0; j < g.Count; j++)
                        {
                            var h = objs[g[j]];
                            var pts = new List<Vec> { rel[j] };
                            if (h.IsSlider && h.Path != null) foreach (var q in h.Path) pts.Add(rel[j] + (q - h.Pos));
                            foreach (var q0 in pts) { var q = T(q0, f[0], f[1]); minX = Math.Min(minX, q.X); maxX = Math.Max(maxX, q.X); minY = Math.Min(minY, q.Y); maxY = Math.Max(maxY, q.Y); }
                        }
                        if (maxX - minX > W || maxY - minY > H) continue;
                        Vec want = havePrev ? prevEnd + T(tr, f[0], f[1]) * trS : objs[first].Pos;
                        // decalage minimal pour que tout le groupe tienne dans l'ecran
                        double sx, sy;
                        if (want.X + minX < 0) sx = -(want.X + minX); else if (want.X + maxX > W) sx = W - (want.X + maxX); else sx = 0;
                        if (want.Y + minY < 0) sy = -(want.Y + minY); else if (want.Y + maxY > H) sy = H - (want.Y + maxY); else sy = 0;
                        double cost = Math.Sqrt(sx * sx + sy * sy) + ((f[0] != gfx) ? 15 : 0) + ((f[1] != gfy) ? 15 : 0);
                        if (cost < bestCost) { bestCost = cost; bestStart = new Vec(want.X + sx, want.Y + sy); bfx = f[0]; bfy = f[1]; }
                    }
                    if (bestCost < double.MaxValue) break;
                    gk = 1 + (gk - 1) * 0.7;   // groupe trop grand pour l'ecran : on l'agrandit moins
                    if (Math.Abs(gk - 1) < 0.02) gk = 1;
                }
                if (bestCost == double.MaxValue) { bestStart = objs[first].Pos; bfx = false; bfy = false; for (int j = 0; j < g.Count; j++) rel[j] = objs[g[j]].Pos - objs[first].Pos; }
                gfx = bfx; gfy = bfy;
                for (int j = 0; j < g.Count; j++)
                {
                    int i = g[j]; pos[i] = bestStart + T(rel[j], gfx, gfy); flips[i, 0] = gfx; flips[i, 1] = gfy;
                    Vec pe = j > 0 ? pos[g[j - 1]] + T(objs[g[j - 1]].EndPos - objs[g[j - 1]].Pos, gfx, gfy) : (havePrev ? prevEnd : pos[i]);
                    double gap = i > 0 ? (objs[i].Time - objs[i - 1].EndTime) / Math.Max(1, objs[i].BeatLength) : 0;
                    if ((j > 0 || havePrev) && gap >= 0.37 && gap <= 2.1) jumps.Add((pos[i] - pe).Len);
                    if (j == 0 && havePrev && gap >= 0.2 && gap <= 2.1) longs.Add((pos[i] - pe).Len);
                }
                int last = g[g.Count - 1];
                prevEnd = pos[last] + T(objs[last].EndPos - objs[last].Pos, gfx, gfy); havePrev = true;
            }

            var rot = new double[n]; var ncSet = new int[n];
            if (Sections != null && Sections.Count > 0) Compose.Apply(bm, objs, pos, flips, rot, ncSet, Sections, bm.Radius);
            // ---- reecriture du fichier ----
            var outL = new List<string>(); string section = ""; int oi = 0;
            var hitLines = new List<string>();
            foreach (var raw in src)
            {
                string line = raw.TrimEnd();
                string tr = line.Trim();
                if (tr.StartsWith("[") && tr.EndsWith("]")) { section = tr.Substring(1, tr.Length - 2); outL.Add(line); continue; }
                if (section == "HitObjects") { if (tr.Length > 0 && !tr.StartsWith("//")) hitLines.Add(tr); continue; }
                if (section == "Metadata")
                {
                    if (tr.StartsWith("Version:") && version != null) { outL.Add("Version:" + version); continue; }
                    if (tr.StartsWith("Creator:") && creator != null) { outL.Add("Creator:" + creator); continue; }
                    if (tr.StartsWith("Tags:") && tags != null) { outL.Add("Tags:" + tr.Substring(5) + " " + tags); continue; }
                    if (tr.StartsWith("BeatmapID:")) { outL.Add("BeatmapID:0"); continue; }
                    if (tr.StartsWith("BeatmapSetID:")) { outL.Add("BeatmapSetID:-1"); continue; }
                }
                if (section == "Difficulty" && diff != null)
                {
                    int c = tr.IndexOf(':');
                    if (c > 0)
                    {
                        string key = tr.Substring(0, c), alias = key == "HPDrainRate" ? "HP" : key == "CircleSize" ? "CS" : key == "OverallDifficulty" ? "OD" : key == "ApproachRate" ? "AR" : null;
                        if (alias != null && J.Get(diff, alias) != null) { outL.Add(key + ":" + J.D(diff, alias, 5).ToString("0.#", ci)); continue; }
                    }
                }
                if (section == "Events" && bgName != null && tr.StartsWith("0,0,\"")) { var p = tr.Split(','); p[2] = "\"" + bgName + "\""; outL.Add(string.Join(",", p)); continue; }
                if (section == "Events" && (tr.StartsWith("Video") || tr.StartsWith("1,"))) continue;   // video absente du .osz
                outL.Add(line);
            }
            // les lignes d'objets dans l'ordre du temps (comme le parseur)
            var ordered = hitLines.Select((l, idx) => new { l, idx, t = Num.D(l.Split(',')[2]) }).OrderBy(a => a.t).ThenBy(a => a.idx).Select(a => a.l).ToList();
            int hoAt = outL.FindIndex(l => l.Trim() == "[HitObjects]");
            var newObj = new List<string>();
            for (oi = 0; oi < ordered.Count && oi < n; oi++)
            {
                var h = objs[oi]; var p = ordered[oi].Split(',');
                if (h.IsSpinner) { newObj.Add(ordered[oi]); continue; }
                Vec np = pos[oi]; bool ffx = flips[oi, 0], ffy = flips[oi, 1];
                p[0] = ((int)Math.Round(np.X)).ToString(ci); p[1] = ((int)Math.Round(np.Y)).ToString(ci);
                int typ = h.Type; if (ncSet[oi] == 1) typ |= 4; else if (ncSet[oi] == -1) typ &= ~4; p[3] = typ.ToString(ci);
                double ro = rot[oi];
                if (h.IsSlider && p.Length >= 8)
                {
                    bool shortKick = kicks && h.Slides == 1 && (h.EndTime - h.Time) <= 0.51 * h.BeatLength && (h.EndTime - h.Time) >= 0.2 * h.BeatLength;
                    if (shortKick)
                    {
                        // slider court -> cercle sur la tete + cercle sur la fin (meme placement que le slider)
                        int type = (typ & ~2) | 1;
                        newObj.Add(string.Format(ci, "{0},{1},{2},{3},{4},0:0:0:0:", p[0], p[1], p[2], type, h.HitSound));
                        Vec e = np + T(h.EndPos - h.Pos, ffx, ffy).Rot(ro);
                        newObj.Add(string.Format(ci, "{0},{1},{2},1,0,0:0:0:0:", (int)Math.Round(e.X), (int)Math.Round(e.Y), (int)Math.Round(h.EndTime)));
                        continue;
                    }
                    var cp = p[5].Split('|'); var sb = new StringBuilder(cp[0]);
                    for (int j = 1; j < cp.Length; j++)
                    {
                        var xy = cp[j].Split(':'); if (xy.Length != 2) { sb.Append("|" + cp[j]); continue; }
                        Vec q = np + T(new Vec(Num.D(xy[0]), Num.D(xy[1])) - h.Pos, ffx, ffy).Rot(ro);
                        sb.Append("|" + ((int)Math.Round(q.X)).ToString(ci) + ":" + ((int)Math.Round(q.Y)).ToString(ci));
                    }
                    p[5] = sb.ToString();
                }
                newObj.Add(string.Join(",", p));
            }
            outL.InsertRange(hoAt + 1, newObj);
            var res = new RemapResult();
            res.Lines = outL.ToArray(); res.Scale = k;
            var chk = OsuParser.ParseLines(res.Lines, null);
            res.Stars = StarCalc.Compute(chk).Stars; res.Objects = chk.Objects.Count;
            jumps.Sort(); res.MedianJump = jumps.Count > 0 ? jumps[jumps.Count / 2] : 0;
            longs.Sort(); res.MedianCombo = longs.Count > 0 ? longs[longs.Count / 2] : 0;
            return res;
        }

        static Vec NewEnd(HitObject h, Vec np, bool fx, bool fy) { return np + T(h.EndPos - h.Pos, fx, fy); }

        static bool Fits(HitObject h, Vec np, bool fx, bool fy)
        {
            if (!In(np, 0)) return false;
            if (h.IsSlider && h.Path != null)
                foreach (var q in h.Path) if (!In(np + T(q - h.Pos, fx, fy), 8)) return false;
            return true;
        }

        // spec : { outputDir, osz, background, creator, tags, targets:[{stars,name,source,difficulty:{CS,AR,OD,HP},minScale,maxScale,kicks}] }
        public static string Run(string json, string defaultDir)
        {
            var js = new JavaScriptSerializer(); js.MaxJsonLength = int.MaxValue;
            var spec = js.Deserialize<Dictionary<string, object>>(json);
            var log = new StringBuilder();
            string dir = J.S(spec, "outputDir", defaultDir); Directory.CreateDirectory(dir);
            string bg = J.S(spec, "background", null); string bgName = bg != null ? Path.GetFileName(bg) : null;
            string creator = J.S(spec, "creator", "Claude"), tags = J.S(spec, "tags", "");
            var written = new List<string>(); var srcDirs = new List<string>(); string audio = null;
            foreach (var to in (System.Collections.ArrayList)spec["targets"])
            {
                var t = (IDictionary<string, object>)to;
                string source = J.S(t, "source", null); double target = J.D(t, "stars", 5);
                string name = J.S(t, "name", target.ToString("0.0", ci) + "*");
                var src = File.ReadAllLines(source);
                // greffes : "splice": [{ "from": "<.osu meme son, meme calage>", "startMs": s, "endMs": e }]
                if (t.ContainsKey("splice"))
                    foreach (var so in (System.Collections.ArrayList)t["splice"])
                    { var sd = (IDictionary<string, object>)so; src = Compose.Splice(src, File.ReadAllLines(J.S(sd, "from", null)), J.D(sd, "startMs", 0), J.D(sd, "endMs", 0)); }
                Sections = t.ContainsKey("sections") ? (System.Collections.ArrayList)t["sections"] : null;
                var diff = J.O(t, "difficulty"); bool kicks = J.B(t, "kicks", false);
                string srcVer = OsuParser.ParseLines(src, null).Meta("Version");
                string tg = (tags + " source:" + srcVer.Replace(' ', '_')).Trim();
                double lo = J.D(t, "minScale", 0.6), hi = J.D(t, "maxScale", 1.6);
                double qMin = J.D(t, "quarterJumps", J.D(spec, "quarterJumps", 0));   // px ; 0 = 1/4 jamais agrandis
                double offset = J.D(t, "starOffset", J.D(spec, "starOffset", 0));   // ecart connu estimateur -> osu! sur la source (osu! = estime + offset)
                double comboLen = J.D(t, "comboJump", J.D(spec, "comboJump", 0));   // px ; 0 = pas de long jumps forces entre combos
                target -= offset;
                // "mode": "uniform" -> echelle unique autour du centre (garde lignes et paralleles) ; "mirror": "x" | "y" | "xy"
                Uniform = J.S(t, "mode", J.S(spec, "mode", "combos")) == "uniform";
                string mir = J.S(t, "mirror", ""); MirX = mir.Contains("x"); MirY = mir.Contains("y");
                RemapResult best = null;
                for (double kk = lo; kk <= hi + 1e-9; kk += 0.02)
                {
                    var r = Apply(src, kk, kicks, diff, name, creator, tg, bgName, qMin, comboLen);
                    if (best == null || Math.Abs(r.Stars - target) < Math.Abs(best.Stars - target)) best = r;
                }
                var bmOut = OsuParser.ParseLines(best.Lines, null);
                string file = Path.Combine(dir, Sanitize(bmOut.Meta("Artist") + " - " + bmOut.Meta("Title") + " (" + creator + ") [" + name + "].osu"));
                File.WriteAllLines(file, best.Lines, new UTF8Encoding(false));
                written.Add(file); log.AppendLine(Review.Check(bmOut).Summary());
                if (!srcDirs.Contains(Path.GetDirectoryName(source))) srcDirs.Add(Path.GetDirectoryName(source));
                string a; if (audio == null && bmOut.General.TryGetValue("AudioFilename", out a)) audio = a;
                string note = Math.Abs(best.Stars - target) > 0.25 ? (best.Stars < target ? "  (plafond : la diff source ne monte pas plus haut sans casser son placement)" : "  (plancher)") : "";
                log.AppendLine(string.Format(ci, "[{0}] cible {1:0.00}* -> {2:0.00}*{12} | source [{3}] | sauts x{4:0.00} (mediane {5:0} px, entre combos {13:0} px){6} | CS{7} AR{8} OD{9} | {10} objets{11}",
                    name, target + offset, best.Stars + offset, srcVer, best.Scale, best.MedianJump, kicks ? " + kick sliders en cercles" : "", bmOut.CS, bmOut.AR, bmOut.OD, best.Objects, note,
                    offset != 0 ? string.Format(ci, " (estime {0:0.00} + {1:0.00})", best.Stars, offset) : "", best.MedianCombo));
            }
            string oszName = J.S(spec, "osz", null);
            if (!string.IsNullOrEmpty(oszName))
            {
                string osz = Path.Combine(dir, Sanitize(oszName.EndsWith(".osz") ? oszName : oszName + ".osz"));
                if (File.Exists(osz)) File.Delete(osz);
                var added = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var zip = ZipFile.Open(osz, ZipArchiveMode.Create))
                {
                    foreach (var w in written) { zip.CreateEntryFromFile(w, Path.GetFileName(w)); added.Add(Path.GetFileName(w)); }
                    if (audio != null) foreach (var d in srcDirs) { var ap = Path.Combine(d, audio); if (File.Exists(ap) && added.Add(audio)) zip.CreateEntryFromFile(ap, audio); }
                    if (bg != null && File.Exists(bg) && added.Add(bgName)) zip.CreateEntryFromFile(bg, bgName);
                    // hitsounds personnalises des diffs sources (normal-/soft-/drum-*.wav|ogg)
                    foreach (var d in srcDirs)
                        foreach (var f in Directory.GetFiles(d))
                        {
                            string fn = Path.GetFileName(f).ToLower(), ext = Path.GetExtension(fn);
                            if ((ext == ".wav" || ext == ".ogg") && (fn.StartsWith("normal-") || fn.StartsWith("soft-") || fn.StartsWith("drum-")) && added.Add(Path.GetFileName(f)))
                                zip.CreateEntryFromFile(f, Path.GetFileName(f));
                        }
                }
                log.AppendLine("osz : " + osz);
            }
            return log.ToString();
        }

        static string Sanitize(string s) { foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); return s; }
    }
}

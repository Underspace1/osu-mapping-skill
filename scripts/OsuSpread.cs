// OsuSpread.cs - genere un mapset de plusieurs difficultes visant des etoiles precises (ex. 2 a 10)
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace OsuMapping
{
    public static class Spread
    {
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;
        // reglages de base par etoiles (medianes de la bibliotheque), interpoles
        static readonly double[][] Table = {
            //        stars  AR    OD   HP   CS   SM
            new[] {   1.5,  3.5,  2.5, 2.5, 3.2, 0.9 },
            new[] {   2.0,  4.5,  4.0, 3.5, 3.5, 1.0 },
            new[] {   3.0,  6.5,  5.5, 4.0, 3.8, 1.3 },
            new[] {   4.0,  8.0,  7.0, 5.0, 4.0, 1.5 },
            new[] {   5.0,  8.8,  8.0, 5.0, 4.0, 1.7 },
            new[] {   6.0,  9.3,  8.7, 5.0, 4.0, 1.8 },
            new[] {   7.0,  9.6,  9.0, 5.0, 4.0, 1.9 },
            new[] {   8.0,  9.8,  9.3, 5.5, 4.0, 2.0 },
            new[] {   9.0, 10.0,  9.6, 5.5, 4.0, 2.1 },
            new[] {  10.0, 10.0, 10.0, 6.0, 4.2, 2.2 } };

        static double[] Settings(double stars)
        {
            if (stars <= Table[0][0]) return Table[0];
            for (int i = 1; i < Table.Length; i++)
                if (stars <= Table[i][0]) { double t = (stars - Table[i - 1][0]) / (Table[i][0] - Table[i - 1][0]); return Table[i].Select((v, k) => Table[i - 1][k] + t * (v - Table[i - 1][k])).ToArray(); }
            return Table[Table.Length - 1];
        }

        public static string DefaultName(double s)
        {
            if (s < 2.0) return "Easy"; if (s < 2.7) return "Normal"; if (s < 4.0) return "Hard"; if (s < 5.3) return "Insane"; if (s < 6.5) return "Expert"; return "Expert+";
        }

        static Dictionary<string, object> Clone(object o, JavaScriptSerializer js) { return (Dictionary<string, object>)js.DeserializeObject(js.Serialize(o)); }

        public static string Run(string spreadJson, string outDir)
        {
            var js = new JavaScriptSerializer(); js.MaxJsonLength = int.MaxValue;
            var spec = (IDictionary<string, object>)js.DeserializeObject(spreadJson);
            var log = new StringBuilder();
            // cibles : liste explicite ou plage
            var targets = new List<IDictionary<string, object>>();
            var tl = J.A(spec, "targets");
            if (tl != null) foreach (IDictionary<string, object> t in tl) targets.Add(t);
            else
            {
                var range = J.A(spec, "range"); int count = (int)J.D(spec, "count", 5);
                double a = Convert.ToDouble(range[0], ci), b = Convert.ToDouble(range[1], ci);
                for (int i = 0; i < count; i++) { var t = new Dictionary<string, object>(); t["stars"] = count == 1 ? a : a + (b - a) * i / (count - 1); targets.Add(t); }
            }
            string dir = J.S(spec, "outputDir", outDir);
            Directory.CreateDirectory(dir);
            double tol = J.D(spec, "tolerance", 0.12);
            var written = new List<string>(); string refForOsz = null; var audioFiles = new List<string>();
            // diffs du meme son (meme audio) avec leurs etoiles, pour choisir une reference adaptee a chaque cible
            var cands = new List<KeyValuePair<string, double>>();
            string mainRef = J.S(spec, "reference", null);
            if (J.B(spec, "autoReference", true) && !string.IsNullOrEmpty(mainRef))
            {
                var mb = OsuParser.Parse(mainRef); string au; mb.General.TryGetValue("AudioFilename", out au);
                foreach (var f in Directory.GetFiles(Path.GetDirectoryName(mainRef), "*.osu"))
                {
                    try { var b = OsuParser.Parse(f); string a2; b.General.TryGetValue("AudioFilename", out a2); if (b.Mode != 0 || a2 != au || b.Objects.Count < 30) continue; cands.Add(new KeyValuePair<string, double>(f, StarCalc.Compute(b).Stars)); } catch { }
                }
                cands = cands.OrderBy(k => k.Value).ToList();
                log.AppendLine("diffs de reference disponibles : " + string.Join(", ", cands.Select(k => Path.GetFileNameWithoutExtension(k.Key).Split('[').Last().TrimEnd(']') + " " + k.Value.ToString("0.0", ci) + "*").ToArray()));
            }
            var usedNames = new HashSet<string>();

            foreach (var t in targets)
            {
                double target = J.D(t, "stars", 5);
                var st = Settings(target);
                var plan = Clone(spec, js);
                plan.Remove("targets"); plan.Remove("range"); plan.Remove("count"); plan.Remove("outputDir"); plan.Remove("tolerance");
                if (J.Get(t, "reference") != null) plan["reference"] = t["reference"];
                else if (cands.Count > 0)
                {
                    // la plus facile des diffs au moins aussi dures que la cible (marge 0.3*), sinon la plus dure
                    var pick = cands.FirstOrDefault(k => k.Value >= target - 0.3);
                    plan["reference"] = pick.Key ?? cands.Last().Key;
                }
                if (J.Get(t, "style") != null) plan["style"] = t["style"];
                // Atelier V3: preserve the target song, vary gestures per difficulty.
                foreach (var key in new[] { "sections", "patterning", "seed" })
                    if (J.Get(t, key) != null) plan[key] = J.Get(t, key);
                // difficulte : table < plan global < cible
                var diff = new Dictionary<string, object> { { "AR", Math.Round(st[1], 1) }, { "OD", Math.Round(st[2], 1) }, { "HP", Math.Round(st[3], 1) }, { "CS", Math.Round(st[4], 1) }, { "SM", Math.Round(st[5], 2) } };
                bool styleGivesDiff = J.Get(plan, "style") != null && J.B(spec, "useStyleDifficulty", false);
                if (!styleGivesDiff) plan["difficulty"] = J.Merge(diff, J.Merge(J.O(plan, "difficulty"), J.O(t, "difficulty")));
                else plan["difficulty"] = J.Merge(J.O(plan, "difficulty"), J.O(t, "difficulty"));
                // valeurs par defaut selon le niveau
                var defs = J.Merge(J.O(plan, "defaults"), null);
                bool lowDs = target < J.D(spec, "dsBelow", 4.5);
                if (lowDs && J.Get(defs, "ds") == null) { defs["ds"] = 1.0; }
                if (!lowDs) defs.Remove("ds");
                if (J.Get(defs, "nc") == null) defs["nc"] = target < 4 ? "measure" : "half";
                // rythme : filtre de la reference selon le niveau (sauf si la section le precise)
                var levels = new[] { "all", "halfs", "beats", "halfmeasures" };
                string filter = target < 2.6 ? "beats" : target < 4.3 ? "halfs" : "all";
                if (J.Get(t, "referenceFilter") != null) filter = J.S(t, "referenceFilter", filter);
                bool filterFixed = J.Get(defs, "referenceFilter") != null || J.Get(t, "referenceFilter") != null;
                if (J.Get(defs, "referenceFilter") == null) defs["referenceFilter"] = filter;   // filtre impose par la cible : il doit aussi arriver au generateur
                if (J.Get(t, "defaults") != null) defs = J.Merge(defs, J.O(t, "defaults"));
                plan["defaults"] = defs;
                // nom
                var meta = J.Merge(J.O(plan, "metadata"), null);
                string name = J.S(t, "name", DefaultName(target));
                if (usedNames.Contains(name)) name = name + " " + target.ToString("0.0", ci);
                usedNames.Add(name);
                meta["Version"] = name; plan["metadata"] = meta;
                plan["osz"] = false;
                plan["libraryStars"] = target;   // placement par l'exemple : mesures de la bibliotheque de ce niveau

                // ---- reglage automatique de l'espacement pour atteindre l'etoile visee ----
                Func<double, double> eval = s =>
                {
                    plan["spacingScale"] = s; plan["_noWrite"] = true;
                    var g = new Generator(); g.Generate(js.Serialize(plan), dir);
                    return StarCalc.Compute(g.Last).Stars;
                };
                double minS = J.D(spec, "minScale", 0.6), maxS = J.D(spec, "maxScale", 2.2);
                double best = 1, bestStars = double.NaN; string note = "";
                int lvl = Array.IndexOf(levels, J.S((IDictionary<string, object>)plan["defaults"], "referenceFilter", "all")); if (lvl < 0) lvl = 0;
                var seen = new Dictionary<int, double[]>();
                for (int guard = 0; guard < 6; guard++)
                {
                    if (!filterFixed) ((Dictionary<string, object>)plan["defaults"])["referenceFilter"] = levels[lvl];
                    double sLo = eval(minS), sHi = eval(maxS);
                    seen[lvl] = new[] { sLo, sHi };
                    int next = -1;
                    if (target < sLo - tol && !filterFixed && lvl < levels.Length - 1) next = lvl + 1;      // trop dur meme serre : on allege le rythme
                    else if (target > sHi + tol && !filterFixed && lvl > 0) next = lvl - 1;                 // trop facile meme ecarte : on densifie
                    if (next >= 0 && seen.ContainsKey(next))
                    {
                        // la cible tombe entre deux paliers : on garde le palier dont l'extreme est le plus proche
                        double errHere = target < sLo ? sLo - target : target - sHi;
                        var o = seen[next]; double errNext = target < o[0] ? o[0] - target : target - o[1];
                        if (errNext < errHere) { lvl = next; if (!filterFixed) ((Dictionary<string, object>)plan["defaults"])["referenceFilter"] = levels[lvl]; sLo = o[0]; sHi = o[1]; }
                        next = -1;
                    }
                    if (next >= 0) { lvl = next; continue; }
                    double lo = minS, hi = maxS, peakS = maxS;
                    // Les etoiles ne montent pas toujours avec l'espacement : au-dela de ~300 px les sauts touchent les bords
                    // et sont raccourcis. Avant de conclure a un plafond, on echantillonne les espacements intermediaires.
                    if (target > sHi)
                    {
                        double prevS = minS, prevV = sLo; peakS = maxS;
                        for (int q = 1; q < 8; q++)
                        {
                            double sc = minS + (maxS - minS) * q / 8.0, v = eval(sc);
                            if (v > sHi) { sHi = v; peakS = sc; }
                            if (v >= target) { lo = prevS; hi = sc; sHi = v; break; }
                            prevS = sc; prevV = v;
                        }
                    }
                    if (target <= sLo) { best = minS; bestStars = sLo; note = " (plancher avec ce rythme : " + sLo.ToString("0.00", ci) + "*)"; }
                    else if (target >= sHi) { best = peakS; bestStars = sHi; note = " (plafond avec ce rythme : " + sHi.ToString("0.00", ci) + "* -> plus de streams/densite ou un BPM plus haut)"; }
                    else
                    {
                        // balayage (la courbe etoiles/espacement n'est pas toujours monotone : bords d'ecran, choix des exemples)
                        double bestErr = double.MaxValue;
                        for (int q = 0; q <= 8; q++)
                        {
                            double sc = minS + (maxS - minS) * q / 8.0, sm = eval(sc);
                            if (Math.Abs(sm - target) < bestErr) { bestErr = Math.Abs(sm - target); best = sc; bestStars = sm; }
                        }
                        double step = (maxS - minS) / 16.0;
                        for (int it = 0; it < 4 && bestErr > tol / 2; it++)
                        {
                            foreach (var sc in new[] { best - step, best + step })
                            {
                                if (sc < minS || sc > maxS) continue; double sm = eval(sc);
                                if (Math.Abs(sm - target) < bestErr) { bestErr = Math.Abs(sm - target); best = sc; bestStars = sm; }
                            }
                            step /= 2;
                        }
                    }
                    break;
                }
                string usedFilter = J.S((IDictionary<string, object>)plan["defaults"], "referenceFilter", "all");                plan["spacingScale"] = best; plan.Remove("_noWrite");
                var gen = new Generator();
                plan["output"] = Path.Combine(dir, "__tmp.osu");
                gen.Generate(js.Serialize(plan), dir);
                // nom de fichier final standard
                var bmf = gen.Last;
                string final = Path.Combine(dir, Sanitize(bmf.Metadata["Artist"] + " - " + bmf.Metadata["Title"] + " (" + bmf.Metadata["Creator"] + ") [" + name + "].osu"));
                if (File.Exists(final)) File.Delete(final);
                File.Move(gen.LastPath, final);
                written.Add(final);
                if (refForOsz == null && J.Get(plan, "reference") != null) refForOsz = J.S(plan, "reference", null);
                string a1; if (bmf.General.TryGetValue("AudioFilename", out a1) && !audioFiles.Contains(a1)) audioFiles.Add(a1);
                var chk = OsuParser.Parse(final); log.AppendLine(Review.Check(chk).Summary()); var sr = StarCalc.Compute(chk); var stt = Analyzer.Analyze(chk, null);
                log.AppendLine(string.Format(ci, "[{0}] cible {1:0.00}* -> {2:0.00}* (ref {12}, rythme {13}, espacement x{3:0.00}) | AR{4} OD{5} CS{6} | {7} objets, {8:0.0} obj/s | jumps {9:0} px | streams max {10}{11}",
                    name, target, sr.Stars, best, chk.AR, chk.OD, chk.CS, chk.Objects.Count, stt.Nps, double.IsNaN(stt.JumpDistR) ? 0 : stt.JumpDistR * chk.Radius, stt.LongestStream, note, Path.GetFileNameWithoutExtension(J.S(plan, "reference", "")).Split('[').Last().TrimEnd(']'), usedFilter));
            }
            // ---- .osz unique avec toutes les diffs ----
            string oszName = J.S(spec, "osz", null);
            if (!string.IsNullOrEmpty(oszName) && oszName != "False" && oszName != "false")
            {
                if (oszName == "True" || oszName == "true") oszName = Path.GetFileNameWithoutExtension(written[0]).Split('[')[0].Trim() + ".osz";
                string osz = Path.Combine(dir, Sanitize(oszName.EndsWith(".osz") ? oszName : oszName + ".osz"));
                if (File.Exists(osz)) File.Delete(osz);
                string srcDir = refForOsz != null ? Path.GetDirectoryName(refForOsz) : J.S(spec, "audioDir", dir);
                using (var zip = ZipFile.Open(osz, ZipArchiveMode.Create))
                {
                    foreach (var w in written) zip.CreateEntryFromFile(w, Path.GetFileName(w));
                    foreach (var a in audioFiles) { var ap = Path.Combine(srcDir, a); if (File.Exists(ap)) zip.CreateEntryFromFile(ap, a); else log.AppendLine("ATTENTION audio introuvable : " + ap); }
                    string bgSpec = J.S(spec, "background", null);
                    if (!string.IsNullOrEmpty(bgSpec) && File.Exists(bgSpec)) zip.CreateEntryFromFile(bgSpec, Path.GetFileName(bgSpec));
                    var bm0 = OsuParser.Parse(written[0]);
                    foreach (var e in bm0.EventsRaw) { var p = e.Split(','); if (p.Length < 3) continue; string bg = p[2].Trim('"'); string bp = Path.Combine(srcDir, bg); if (File.Exists(bp) && (bgSpec == null || Path.GetFileName(bgSpec) != bg)) zip.CreateEntryFromFile(bp, bg); }
                }
                log.AppendLine("osz : " + osz);
            }
            return log.ToString();
        }

        static string Sanitize(string s) { foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); return s; }
    }
}

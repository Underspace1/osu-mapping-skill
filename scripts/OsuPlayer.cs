// OsuPlayer.cs - profil du JOUEUR a partir de toute sa bibliotheque (lecture seule) :
// ce qu'il a, ce qu'il joue vraiment (maps jouees, recentes, notes obtenues), ses collections, ses mappeurs preferes,
// les patterns qu'il recherche par rapport a sa bibliotheque, ses propres maps s'il en a fait,
// et des recommandations pour mapper POUR LUI. Sortie : <workspace>\profil-joueur.md + profil-joueur.json.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace OsuMapping
{
    public static class Player
    {
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;

        static string Str(BinaryReader br)
        {
            byte b = br.ReadByte(); if (b == 0) return "";
            int len = 0, shift = 0;
            while (true) { byte x = br.ReadByte(); len |= (x & 0x7f) << shift; if ((x & 0x80) == 0) break; shift += 7; }
            return Encoding.UTF8.GetString(br.ReadBytes(len));
        }

        // collection.db : nom -> liste de md5
        public static Dictionary<string, List<string>> Collections(string path)
        {
            var d = new Dictionary<string, List<string>>();
            if (!File.Exists(path)) return d;
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var br = new BinaryReader(fs))
            {
                br.ReadInt32(); int n = br.ReadInt32();
                for (int i = 0; i < n; i++)
                {
                    string name = Str(br); int m = br.ReadInt32(); var l = new List<string>();
                    for (int k = 0; k < m; k++) l.Add(Str(br));
                    d[name == "" ? "(sans nom)" : name] = l;
                }
            }
            return d;
        }

        static double Q(IEnumerable<double> xs, double p) { var l = xs.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToList(); return l.Count == 0 ? double.NaN : l[Math.Min(l.Count - 1, (int)(p * l.Count))]; }
        static string F1(double v) { return double.IsNaN(v) ? "-" : v.ToString("0.0", ci); }
        static string F0(double v) { return double.IsNaN(v) ? "-" : v.ToString("0", ci); }
        static string Pc(double v) { return double.IsNaN(v) ? "-" : (100 * v).ToString("0", ci) + "%"; }
        static string OrNone(string s) { return string.IsNullOrEmpty(s) ? "aucune" : s; }
        static string Grade(byte g) { return g == 0 ? "SS+" : g == 1 ? "S+" : g == 2 ? "SS" : g == 3 ? "S" : g == 4 ? "A" : g == 5 ? "B" : g == 6 ? "C" : g == 7 ? "D" : g == 8 ? "F" : "-"; }
        static string MapperOf(DbEntry e) { int ap = e.Version.IndexOf("'s "); return ap > 0 ? e.Version.Substring(0, ap) : e.Creator; }

        // une rangee de mesures de patterns pour un groupe de diffs
        class Row
        {
            public string Name; public int N, Measured;
            public double Q14, AR, ZZ, LIN, TRI, SQ, STAR, Ladders, Cross, Edge, StreamPerDiff, DeathPerDiff, SpacedRuns, Combo, D14, D12, LinChains;
            public double SMed, S25, S75, S90, BpmMed, LenMed, ARMed, CSMed, ODMed;
        }

        static Row Measure(string name, List<DbEntry> g, string songs, int cap, Random rnd, Dictionary<string, JumpStyle.Feat> cache)
        {
            var r = new Row { Name = name, N = g.Count };
            r.SMed = Q(g.Select(e => e.Stars), 0.5); r.S25 = Q(g.Select(e => e.Stars), 0.25); r.S75 = Q(g.Select(e => e.Stars), 0.75); r.S90 = Q(g.Select(e => e.Stars), 0.9);
            r.BpmMed = Q(g.Where(e => e.Bpm > 0).Select(e => e.Bpm), 0.5); r.LenMed = Q(g.Select(e => (double)e.DrainSec), 0.5);
            r.ARMed = Q(g.Select(e => e.AR), 0.5); r.CSMed = Q(g.Select(e => e.CS), 0.5); r.ODMed = Q(g.Select(e => e.OD), 0.5);
            var feats = new List<JumpStyle.Feat>();
            foreach (var e in g.OrderBy(x => rnd.Next()).Take(cap))
            {
                JumpStyle.Feat f;
                if (!cache.TryGetValue(e.Key, out f))
                {
                    f = null;
                    try { var p = Path.Combine(songs, e.Folder, e.OsuFile); if (File.Exists(p)) f = JumpStyle.Measure(p, e.Stars); } catch { }
                    cache[e.Key] = f;
                }
                if (f != null) feats.Add(f);
            }
            r.Measured = feats.Count; if (feats.Count == 0) return r;
            double J = Math.Max(1, feats.Sum(f => f.Jumps)), JC = Math.Max(1, feats.Sum(f => f.Cls.Values.Sum()));
            Func<string, double> cls = c => feats.Sum(f => { int v; return f.Cls.TryGetValue(c, out v) ? v : 0; }) / JC;
            r.Q14 = feats.Sum(f => f.Q) / J; r.AR = cls("aller-retour"); r.ZZ = cls("zigzag"); r.LIN = cls("lineaire"); r.TRI = cls("triangle"); r.SQ = cls("carre"); r.STAR = cls("etoile");
            r.Ladders = 100.0 * feats.Sum(f => f.Glide + f.Fixed) / J; r.Cross = feats.Sum(f => f.Cross) / J; r.Edge = feats.Sum(f => f.Edge) / J;
            r.StreamPerDiff = (double)feats.Sum(f => f.StreamNotes) / feats.Count; r.DeathPerDiff = (double)feats.Sum(f => f.Deaths) / feats.Count;
            int runs = feats.Sum(f => f.Triples + f.Bursts + f.Streams + f.Deaths); r.SpacedRuns = runs == 0 ? double.NaN : (double)feats.Sum(f => f.Spaced) / runs;
            r.Combo = Q(feats.Select(f => f.Combo), 0.5); r.D14 = Q(feats.Where(f => f.D14 > 0).Select(f => f.D14), 0.5); r.D12 = Q(feats.Where(f => f.D12 > 0).Select(f => f.D12), 0.5);
            r.LinChains = (double)feats.Sum(f => f.LinChains) / feats.Count;
            return r;
        }

        public static string Run(string songs, string osuDb, string collectionDb, string outDir, string playerName, int cap)
        {
            var all = OsuDb.Read(osuDb).Where(e => e.Mode == 0 && !double.IsNaN(e.Stars)).ToList();
            var byMd5 = new Dictionary<string, DbEntry>(); foreach (var e in all) if (!string.IsNullOrEmpty(e.Md5)) byMd5[e.Md5] = e;
            var cols = Collections(collectionDb);
            // collections perso (choisies par le joueur) vs packs telecharges (osu!collector "o!c - ...", tres gros) : seules les perso disent ses gouts
            Func<string, bool> isPack = n => n.StartsWith("o!c", StringComparison.OrdinalIgnoreCase) || cols[n].Count > 1500;
            var inCol = new HashSet<string>(cols.Where(kv => !isPack(kv.Key)).SelectMany(kv => kv.Value));
            var played = all.Where(e => !e.Unplayed || e.GradeStd < 9 || e.LastPlayed > DateTime.MinValue).ToList();
            var recentLimit = all.Where(e => e.LastPlayed > DateTime.MinValue).Select(e => e.LastPlayed).DefaultIfEmpty(DateTime.Now).Max().AddDays(-90);
            var recent = all.Where(e => e.LastPlayed >= recentLimit && e.LastPlayed > DateTime.MinValue).ToList();
            var colMaps = all.Where(e => inCol.Contains(e.Md5)).ToList();
            var good = all.Where(e => e.GradeStd <= 4).ToList();               // SS+, S+, SS, S, A : reussies
            var okA = all.Where(e => e.GradeStd == 4).ToList();
            var low = all.Where(e => e.GradeStd >= 5 && e.GradeStd <= 8).ToList();
            var own = string.IsNullOrEmpty(playerName) ? new List<DbEntry>() : all.Where(e => string.Equals(e.Creator, playerName, StringComparison.OrdinalIgnoreCase) || string.Equals(MapperOf(e), playerName, StringComparison.OrdinalIgnoreCase)).ToList();
            var rnd = new Random(5); var cache = new Dictionary<string, JumpStyle.Feat>();
            var rows = new List<Row> {
                Measure("bibliotheque", all, songs, cap, rnd, cache), Measure("jouees", played, songs, cap, rnd, cache), Measure("jouees ces 90 j", recent, songs, cap, rnd, cache),
                Measure("collections perso", colMaps, songs, cap, rnd, cache), Measure("notes A ou mieux", good, songs, cap, rnd, cache), Measure("dont notes A", okA, songs, cap, rnd, cache), Measure("notes B a D/F", low, songs, cap, rnd, cache) };
            if (own.Count > 0) rows.Add(Measure("tes propres maps", own, songs, cap, rnd, cache));
            var lib = rows[0];
            // le "gout" du joueur = moyenne des maps jouees recemment et des collections (sinon toutes les jouees)
            var taste = rows.First(x => x.Name == (rows[2].N >= 30 ? "jouees ces 90 j" : rows[1].N >= 30 ? "jouees" : "bibliotheque"));
            var tasteCol = rows[3].N >= 3 ? rows[3] : null;

            var sb = new StringBuilder();
            sb.AppendLine("# Profil du joueur" + (string.IsNullOrEmpty(playerName) ? "" : " : " + playerName));
            sb.AppendLine(string.Format(ci, "Genere le {0:yyyy-MM-dd} a partir de osu!.db et collection.db (lecture seule). {1} diffs osu!standard, {2} jouees, {3} jouees ces 90 derniers jours, {4} dans des collections.",
                DateTime.Now, all.Count, played.Count, recent.Count, colMaps.Count));
            sb.AppendLine(string.Format(ci, "Mesures de patterns : jusqu'a {0} diffs tirees au hasard par groupe.", cap));
            if (cols.Count > 0)
            {
                sb.AppendLine("Collections perso (comptent comme gouts) : " + OrNone(string.Join(", ", cols.Where(c => !isPack(c.Key)).OrderByDescending(c => c.Value.Count).Take(12).Select(c => c.Key + " (" + c.Value.Count + ")"))));
                sb.AppendLine("Packs telecharges (ignores pour les gouts) : " + OrNone(string.Join(", ", cols.Where(c => isPack(c.Key)).OrderByDescending(c => c.Value.Count).Take(8).Select(c => c.Key + " (" + c.Value.Count + ")"))));
            }
            sb.AppendLine();
            sb.AppendLine("## Niveau et reglages");
            sb.AppendLine("| groupe | diffs | etoiles p25 / med / p75 / p90 | BPM med | duree med (s) | AR med | CS med | OD med |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|");
            foreach (var r in rows) sb.AppendLine(string.Format(ci, "| {0} | {1} | {2} / {3} / {4} / {5} | {6} | {7} | {8} | {9} | {10} |", r.Name, r.N, F1(r.S25), F1(r.SMed), F1(r.S75), F1(r.S90), F0(r.BpmMed), F0(r.LenMed), F1(r.ARMed), F1(r.CSMed), F1(r.ODMed)));
            var gradeCounts = all.Where(e => e.GradeStd < 9).GroupBy(e => Grade(e.GradeStd)).OrderBy(g => g.Key).Select(g => g.Key + " " + g.Count());
            sb.AppendLine("Notes obtenues : " + string.Join(", ", gradeCounts));
            sb.AppendLine();
            sb.AppendLine("## Patterns : ce que tu joues par rapport a ta bibliotheque");
            sb.AppendLine("| groupe | mesurees | speed jumps 1/4 | aller-retour | zigzag | lineaire | triangle | carre | etoile | echelles /100 | cross-screen | pres des bords | notes de stream /diff | deathstreams /diff | streams espaces | 1/4 px | 1/2 px | combo |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (var r in rows) sb.AppendLine(string.Format(ci, "| {0} | {1} | {2} | {3} | {4} | {5} | {6} | {7} | {8} | {9} | {10} | {11} | {12} | {13} | {14} | {15} | {16} | {17} |",
                r.Name, r.Measured, Pc(r.Q14), Pc(r.AR), Pc(r.ZZ), Pc(r.LIN), Pc(r.TRI), Pc(r.SQ), Pc(r.STAR), F1(r.Ladders), Pc(r.Cross), Pc(r.Edge), F0(r.StreamPerDiff), F1(r.DeathPerDiff), Pc(r.SpacedRuns), F0(r.D14), F0(r.D12), F0(r.Combo)));
            // signature : ce qui ressort nettement (+25 %) dans les maps jouees / collections par rapport a la bibliotheque
            var sig = new List<string>(); var avoid = new List<string>();
            Action<string, Func<Row, double>> cmp = (lbl, sel) =>
            {
                double a = sel(lib), b = sel(taste); if (double.IsNaN(a) || double.IsNaN(b) || a <= 1e-6) return;
                double ratio = b / a; if (ratio >= 1.25) sig.Add(lbl + " x" + ratio.ToString("0.0", ci)); else if (ratio <= 0.75) avoid.Add(lbl + " x" + ratio.ToString("0.0", ci));
            };
            cmp("speed jumps 1/4", r => r.Q14); cmp("aller-retours", r => r.AR); cmp("zigzags", r => r.ZZ); cmp("lineaires", r => r.LIN); cmp("triangles", r => r.TRI); cmp("carres", r => r.SQ);
            cmp("etoiles", r => r.STAR); cmp("echelles", r => r.Ladders); cmp("cross-screen", r => r.Cross); cmp("streams", r => r.StreamPerDiff); cmp("deathstreams", r => r.DeathPerDiff); cmp("streams espaces", r => r.SpacedRuns);
            sb.AppendLine();
            sb.AppendLine("Signature (groupe \"" + taste.Name + "\" compare a la bibliotheque) : " + (sig.Count > 0 ? string.Join(", ", sig) : "proche de la bibliotheque"));
            sb.AppendLine("Moins present dans ce que tu joues : " + (avoid.Count > 0 ? string.Join(", ", avoid) : "rien de net"));
            // mappeurs preferes
            sb.AppendLine();
            sb.AppendLine("## Mappeurs que tu joues le plus");
            var mapperScore = new Dictionary<string, double>();
            foreach (var e in played) { string m = MapperOf(e); double w = 1 + (e.LastPlayed >= recentLimit ? 1 : 0) + (inCol.Contains(e.Md5) ? 1 : 0) + (e.GradeStd <= 4 ? 0.5 : 0); double v; mapperScore[m] = (mapperScore.TryGetValue(m, out v) ? v : 0) + w; }
            foreach (var e in colMaps.Where(x => x.Unplayed && x.GradeStd == 9)) { string m = MapperOf(e); double v; mapperScore[m] = (mapperScore.TryGetValue(m, out v) ? v : 0) + 1; }
            var topMappers = mapperScore.OrderByDescending(kv => kv.Value).Take(15).ToList();
            sb.AppendLine("| mappeur | score (jouees + recentes + collections + bonnes notes) | diffs jouees | etoiles med | signature mesuree |");
            sb.AppendLine("|---|---|---|---|---|");
            foreach (var kv in topMappers)
            {
                var ds = played.Concat(colMaps).Where(e => MapperOf(e) == kv.Key).GroupBy(e => e.Key).Select(g => g.First()).ToList();
                var fs = ds.Select(e => { JumpStyle.Feat f; return cache.TryGetValue(e.Key, out f) ? f : null; }).Where(f => f != null).ToList();
                if (fs.Count < 3) foreach (var e in ds.Take(8)) { if (cache.ContainsKey(e.Key)) continue; try { var p = Path.Combine(songs, e.Folder, e.OsuFile); var f = File.Exists(p) ? JumpStyle.Measure(p, e.Stars) : null; cache[e.Key] = f; if (f != null) fs.Add(f); } catch { } }
                string s = "-";
                if (fs.Count > 0)
                {
                    double JC = Math.Max(1, fs.Sum(f => f.Cls.Values.Sum())), J = Math.Max(1, fs.Sum(f => f.Jumps));
                    var parts = new[] { "aller-retour", "zigzag", "lineaire", "triangle", "carre", "etoile" }.Select(c => new { c, v = fs.Sum(f => { int v; return f.Cls.TryGetValue(c, out v) ? v : 0; }) / JC }).OrderByDescending(z => z.v).Take(3).Select(z => z.c + " " + Pc(z.v)).ToList();
                    parts.Add("1/4 " + Pc(fs.Sum(f => f.Q) / J)); parts.Add("cross " + Pc(fs.Sum(f => f.Cross) / J)); parts.Add("streams " + F0((double)fs.Sum(f => f.StreamNotes) / fs.Count) + "/diff");
                    s = string.Join(", ", parts);
                }
                sb.AppendLine(string.Format(ci, "| {0} | {1:0} | {2} | {3} | {4} |", kv.Key.Replace("|", "/"), kv.Value, played.Count(e => MapperOf(e) == kv.Key), F1(Q(ds.Select(e => e.Stars), 0.5)), s));
            }
            if (own.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine(string.Format(ci, "## Tes propres maps ({0} diffs dont tu es le createur)", own.Count));
                foreach (var e in own.OrderByDescending(x => x.Stars).Take(15)) sb.AppendLine(string.Format(ci, "- {0} - {1} [{2}] {3:0.00}*", e.Artist, e.Title, e.Version, e.Stars));
                sb.AppendLine("Leur ligne \"tes propres maps\" dans les tableaux ci-dessus decrit ton style de mappeur : a reprendre quand on mappe pour toi.");
            }
            // recommandations
            var comfort = rows[4].N >= 8 ? rows[4] : taste;
            sb.AppendLine();
            sb.AppendLine("## Pour mapper pour ce joueur (consignes pour Claude)");
            sb.AppendLine(string.Format(ci, "- Zone de confort (maps reussies en {0}) : {1}-{2}* (mediane {3}*). Ce qu'il joue en ce moment : mediane {4}*, jusqu'a {5}* (p90). Une diff \"pour lui\" vise sa mediane recente ; une diff \"defi\" vise le p90.",
                comfort.Name, F1(comfort.S25), F1(comfort.S75), F1(comfort.SMed), F1(taste.SMed), F1(taste.S90)));
            sb.AppendLine(string.Format(ci, "- Reglages habituels de ce qu'il joue : AR {0}, CS {1}, OD {2}, BPM median {3}, duree mediane {4} s.", F1(taste.ARMed), F1(taste.CSMed), F1(taste.ODMed), F0(taste.BpmMed), F0(taste.LenMed)));
            if (sig.Count > 0) sb.AppendLine("- A privilegier (ce qu'il recherche plus que la moyenne de sa bibliotheque) : " + string.Join(", ", sig) + ".");
            if (avoid.Count > 0) sb.AppendLine("- A doser (il en joue moins que la moyenne) : " + string.Join(", ", avoid) + ".");
            if (topMappers.Count > 0) sb.AppendLine("- Voix de mappeurs a proposer en premier dans les questions : " + string.Join(", ", topMappers.Take(6).Select(kv => kv.Key)) + ".");
            if (tasteCol != null) sb.AppendLine(string.Format(ci, "- Ses collections perso (maps qu'il a choisi de garder) : speed jumps {0}, cross-screen {1}, streams {2}/diff, etoiles med {3}*.", Pc(tasteCol.Q14), Pc(tasteCol.Cross), F0(tasteCol.StreamPerDiff), F1(tasteCol.SMed)));
            if (rows[4].Measured > 0 && rows[6].Measured > 0)
                sb.AppendLine(string.Format(ci, "- Reussite selon le style : maps notees A ou mieux = speed jumps {0}, streams {1}/diff, cross-screen {2} ; maps notees B a D = speed jumps {3}, streams {4}/diff, cross-screen {5}. Ce qui domine dans les mauvaises notes est probablement son point faible.",
                    Pc(rows[4].Q14), F0(rows[4].StreamPerDiff), Pc(rows[4].Cross), Pc(rows[6].Q14), F0(rows[6].StreamPerDiff), Pc(rows[6].Cross)));
            sb.AppendLine("- Ces chiffres sont des tendances : ils orientent les choix par defaut et les questions, ils ne remplacent pas ce que le joueur demande.");

            Directory.CreateDirectory(outDir);
            File.WriteAllText(Path.Combine(outDir, "profil-joueur.md"), sb.ToString(), new UTF8Encoding(false));
            var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            var json = new Dictionary<string, object> {
                { "generated", DateTime.Now.ToString("s", ci) }, { "player", playerName ?? "" }, { "rows", rows },
                { "signature", sig }, { "less", avoid }, { "topMappers", topMappers.Select(kv => kv.Key).ToList() },
                { "comfortStars", new[] { comfort.S25, comfort.SMed, comfort.S75 } }, { "currentStars", new[] { taste.SMed, taste.S90 } } };
            File.WriteAllText(Path.Combine(outDir, "profil-joueur.json"), js.Serialize(json).Replace("NaN", "null"), new UTF8Encoding(false));
            return sb.ToString();
        }
    }
}

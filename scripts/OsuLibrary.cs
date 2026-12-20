// OsuLibrary.cs - apprentissage PAR L'EXEMPLE : index de toutes les mesures de la bibliotheque (grille rythmique exacte +
// geometrie choisie par le mappeur pour ce rythme), puis reconstitution d'une mesure de meme rythme dans une map generee.
// Chaque objet est code par son deplacement depuis la FIN de l'objet precedent : distance + virage relatif a la direction
// d'arrivee (independant de la position a l'ecran), et pour les sliders leur forme dans le repere de leur direction d'arrivee.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsuMapping
{
    public class LibEntry { public double Stars, Bpm, Radius, Ppb; public string Raw, Map, Key, Pos; }

    public class LibObj
    {
        public int Cell, Slides, Span; public char Kind; public double Dist, Turn, Len, SvRatio = 1; public bool Nc; public char Ct = 'L'; public List<Vec> Cps = new List<Vec>();
    }

    public static class Library
    {
        static CultureInfo ci = CultureInfo.InvariantCulture;
        // grille : 12 cases par temps (1/4, 1/3, 1/6, 1/12), 48 par mesure 4/4
        public const int CPB = 12, G = 48, H = 24;
        static Dictionary<string, List<LibEntry>> full, half; static Dictionary<string, LibEntry> byPos;
        static string loadedPath; public static string DefaultPath = "";

        static double Ang(Vec v) { return Math.Atan2(v.Y, v.X); }
        static double Wrap(double a) { while (a > Math.PI) a -= 2 * Math.PI; while (a < -Math.PI) a += 2 * Math.PI; return a; }

        // ---------------- construction de l'index ----------------
        public static string Build(string songs, string osuDb, string outPath, int limit, int seed)
        {
            var entries = OsuDb.Read(osuDb).Where(e => e.Mode == 0 && !double.IsNaN(e.Stars) && e.Stars >= 1).ToList();
            var rnd = new Random(seed); entries = entries.OrderBy(e => rnd.Next()).ToList();
            if (limit > 0) entries = entries.Take(limit).ToList();
            var lines = new System.Collections.Concurrent.ConcurrentBag<string>();
            int maps = 0;
            Parallel.ForEach(entries, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, e =>
            {
                string f = Path.Combine(songs, e.Folder, e.OsuFile);
                if (!File.Exists(f)) return;
                Beatmap bm; try { bm = OsuParser.Parse(f); } catch { return; }
                if (bm.Mode != 0 || bm.Objects.Count < 50) return;
                try { foreach (var l in MapLines(bm, e.Stars, e.Folder + "/" + e.OsuFile)) lines.Add(l); System.Threading.Interlocked.Increment(ref maps); } catch { }
            });
            using (var w = new StreamWriter(outPath, false, new UTF8Encoding(false)))
                foreach (var l in lines) w.WriteLine(l);
            full = null; loadedPath = null;
            return string.Format(ci, "index : {0} maps, {1} mesures -> {2}", maps, lines.Count, outPath);
        }

        // decoupe une map en mesures (4/4, objets sur la grille 1/4) -> lignes d'index
        static IEnumerable<string> MapLines(Beatmap bm, double stars, string label)
        {
            var objs = bm.Objects;
            double dir = 0; Vec prevEnd = new Vec(256, 192); bool hasPrev = false;
            var groups = new Dictionary<string, List<int>>(); var order = new List<string>();
            var enc = new string[objs.Count]; var cellOf = new int[objs.Count]; var spanOf = new int[objs.Count]; var bad = new HashSet<string>();
            var keyOf = new string[objs.Count];
            var svs = objs.Where(o => o.IsSlider).Select(o => o.SvMult).OrderBy(v => v).ToList(); double medSv = svs.Count > 0 ? svs[svs.Count / 2] : 1;
            for (int i = 0; i < objs.Count; i++)
            {
                var h = objs[i];
                var red = bm.RedAt(h.Time); if (red == null || red.BeatLength <= 0) { hasPrev = false; continue; }
                double bl = red.BeatLength; double beat = (h.Time - red.Time) / bl;
                long q = (long)Math.Round(beat * CPB); int mi = (int)Math.Floor(q / ((double)CPB * red.Meter)); int cell = (int)(q - (long)mi * CPB * red.Meter); double cf = cell + (beat * CPB - q);
                string gk = red.Time.ToString("0", ci) + ":" + mi;
                if (!groups.ContainsKey(gk)) { groups[gk] = new List<int>(); order.Add(gk); }
                groups[gk].Add(i); keyOf[i] = gk;
                if (red.Meter != 4 || Math.Abs(cf - cell) * bl / CPB > 4 || cell > G - 1 || h.IsSpinner) bad.Add(gk);
                cellOf[i] = cell;
                if (h.IsSpinner) { hasPrev = false; prevEnd = new Vec(256, 192); continue; }
                // deplacement depuis la fin de l'objet precedent
                var mv = h.Pos - prevEnd; double dist = mv.Len; double mvAng = dist > 2 ? Ang(mv) : dir;
                double turn = hasPrev && dist > 2 ? Wrap(mvAng - dir) : 0;
                var sb = new StringBuilder();
                sb.Append(cell).Append('|').Append(h.IsSlider ? 'o' : 'c').Append('|').Append(dist.ToString("0.#", ci)).Append('|').Append((turn * 180 / Math.PI).ToString("0", ci))
                  .Append('|').Append(h.NewCombo ? 1 : 0);
                if (h.IsSlider && h.Path != null && h.Path.Count >= 2)
                {
                    int span = (int)Math.Round((h.EndTime - h.Time) / bl * CPB); spanOf[i] = Math.Max(1, span);
                    sb.Append('|').Append(h.Slides).Append('|').Append(h.Length.ToString("0.#", ci)).Append('|').Append(h.CurveType).Append('|');
                    // points de controle dans le repere (x = direction d'arrivee)
                    double baseA = mvAng;
                    sb.Append(string.Join(",", h.ControlPoints.Select(c => { var rel = (c - h.Pos).Rot(-baseA); return rel.X.ToString("0", ci) + ":" + rel.Y.ToString("0", ci); }).ToArray()));
                    sb.Append('|').Append((h.SvMult / medSv).ToString("0.##", ci));
                    var p = h.Path; Vec tEnd = p[p.Count - 1] - p[Math.Max(0, p.Count - 3)];
                    if (h.Slides % 2 == 1) dir = tEnd.Len > 0.1 ? Ang(tEnd) : mvAng; else { var t0 = p[0] - p[Math.Min(p.Count - 1, 2)]; dir = t0.Len > 0.1 ? Ang(t0) : mvAng; }
                    prevEnd = h.EndPos;
                }
                else { spanOf[i] = 0; dir = mvAng; prevEnd = h.Pos; }
                enc[i] = sb.ToString(); hasPrev = true;
            }
            var ppbAt = new Func<double, double>(t => bm.SliderMultiplier * 100 * bm.SvAt(t));
            var carry = 0; string prevGroup = null;
            foreach (var gk in order)
            {
                var idx = groups[gk];
                if (bad.Contains(gk) || idx.Any(k => enc[k] == null)) { carry = 0; prevGroup = gk; continue; }
                var grid = Enumerable.Repeat('.', G).ToArray();
                for (int c = 0; c < Math.Min(G, carry); c++) grid[c] = '-';
                int nextCarry = 0;
                foreach (var k in idx)
                {
                    var h = objs[k]; int c0 = cellOf[k];
                    grid[c0] = h.IsSlider ? (h.Slides > 1 ? 'r' : 'o') : 'x';
                    for (int c = 1; c <= spanOf[k]; c++) { if (c0 + c < G) grid[c0 + c] = '-'; else nextCarry = Math.Max(nextCarry, c0 + c - (G - 1)); }
                }
                carry = nextCarry; prevGroup = gk;
                var h0 = objs[idx[0]]; var red = bm.RedAt(h0.Time);
                yield return new string(grid) + "\t" + stars.ToString("0.00", ci) + "\t" + (60000 / red.BeatLength).ToString("0.#", ci) + "\t" + bm.Radius.ToString("0.#", ci) + "\t" + ppbAt(h0.Time).ToString("0.#", ci) + "\t" + label.Replace("\t", " ") + "\t" + gk + "\t" + string.Join(";", idx.Select(k => enc[k]).ToArray());
            }
        }

        // ---------------- chargement / recherche ----------------
        public static bool Load(string path)
        {
            if (full != null && loadedPath == path) return true;
            if (!File.Exists(path)) return false;
            full = new Dictionary<string, List<LibEntry>>(); half = new Dictionary<string, List<LibEntry>>(); byPos = new Dictionary<string, LibEntry>();
            foreach (var line in File.ReadLines(path))
            {
                var p = line.Split('\t'); if (p.Length < 8 || p[0].Length != G) continue;
                var e = new LibEntry { Stars = double.Parse(p[1], ci), Bpm = double.Parse(p[2], ci), Radius = double.Parse(p[3], ci), Ppb = double.Parse(p[4], ci), Map = p[5], Pos = p[6], Raw = p[7], Key = p[0] };
                byPos[e.Map + "|" + e.Pos] = e;
                List<LibEntry> l; if (!full.TryGetValue(p[0], out l)) full[p[0]] = l = new List<LibEntry>(); l.Add(e);
                // demi-mesures (repli quand la mesure entiere n'existe pas)
                var objs = p[7].Split(';');
                for (int hh = 0; hh < 2; hh++)
                {
                    string hk = p[0].Substring(hh * H, H);
                    var sel = objs.Where(o => { int c = int.Parse(o.Substring(0, o.IndexOf('|'))); return hh == 0 ? c < H : c >= H; }).ToArray();
                    if (sel.Length == 0) continue;
                    if (hh == 1) sel = sel.Select(o => { int bar = o.IndexOf('|'); return (int.Parse(o.Substring(0, bar)) - H).ToString(ci) + o.Substring(bar); }).ToArray();
                    var he = new LibEntry { Stars = e.Stars, Bpm = e.Bpm, Radius = e.Radius, Ppb = e.Ppb, Map = e.Map, Raw = string.Join(";", sel) };
                    if (!half.TryGetValue(hk, out l)) half[hk] = l = new List<LibEntry>(); l.Add(he);
                }
            }
            loadedPath = path; return true;
        }

        public static string Exclude = null;
        public static List<LibEntry> Find(string key, bool isHalf, double stars, double bpm, int max, Random rng)
        {
            var dict = isHalf ? half : full; List<LibEntry> l;
            if (dict == null || !dict.TryGetValue(key, out l)) return new List<LibEntry>();
            foreach (var win in new[] { 0.6, 1.2, 2.5 })
            {
                var c = l.Where(e => (Exclude == null || !e.Map.StartsWith(Exclude)) && Math.Abs(e.Stars - stars) <= win && e.Bpm / bpm > 0.75 && e.Bpm / bpm < 1.33).ToList();
                if (c.Count >= 6 || win == 2.5) return c.OrderBy(x => rng.Next()).Take(max).ToList();
            }
            return new List<LibEntry>();
        }

        // ---------------- statistiques des bursts (runs de cercles a 1/4) ----------------
        public static string BurstStats(string path, double minStars, double maxStars)
        {
            var lenCount = new Dictionary<int, int>(); var ratio = new List<double>(); var entry = new List<double>(); var exitT = new List<double>(); var curve = new List<double>(); var startCell = new Dictionary<int, int>();
            int lines = 0;
            foreach (var line in File.ReadLines(path))
            {
                var p = line.Split('\t'); if (p.Length < 8) continue;
                double st = double.Parse(p[1], ci); if (st < minStars || st >= maxStars) continue;
                if (++lines > 400000) break;
                List<LibObj> o; try { o = Parse(p[7]); } catch { continue; }
                // runs : cercles consecutifs a 3 cases (1/4) d'ecart
                int i = 0;
                while (i < o.Count)
                {
                    int j = i; while (j + 1 < o.Count && o[j].Kind == 'c' && o[j + 1].Kind == 'c' && o[j + 1].Cell - o[j].Cell == 3) j++;
                    int n = j - i + 1;
                    if (n >= 2 && n <= 8)
                    {
                        int c; lenCount.TryGetValue(n, out c); lenCount[n] = c + 1;
                        int sc; startCell.TryGetValue(o[i].Cell % 12, out sc); startCell[o[i].Cell % 12] = sc + 1;
                        if (n >= 3)
                        {
                            var inner = new List<double>(); for (int k = i + 1; k <= j; k++) inner.Add(o[k].Dist);
                            double bsp = inner.OrderBy(v => v).ElementAt(inner.Count / 2);
                            // saut d'entree (vers la 1re note du burst) si l'ecart precedent est >= 1/2 temps
                            if (i > 0 && o[i].Cell - o[i - 1].Cell >= 6 && o[i].Dist > 1 && bsp > 0.5) { ratio.Add(bsp / o[i].Dist); entry.Add(Math.Abs(o[i + 1].Turn) * 180 / Math.PI); }
                            if (j + 1 < o.Count && o[j + 1].Cell - o[j].Cell >= 6) exitT.Add(Math.Abs(o[j + 1].Turn) * 180 / Math.PI);
                            double tsum = 0; for (int k = i + 2; k <= j; k++) tsum += Math.Abs(o[k].Turn) * 180 / Math.PI; if (n >= 3) curve.Add(tsum / Math.Max(1, n - 2));
                        }
                    }
                    i = j + 1;
                }
            }
            Func<List<double>, double, double> Q = (l, q) => l.Count == 0 ? double.NaN : l.OrderBy(v => v).ElementAt(Math.Min(l.Count - 1, (int)(q * l.Count)));
            var sb = new StringBuilder();
            sb.AppendLine(string.Format(ci, "Bursts {0:0.#}-{1:0.#}* ({2} mesures lues)", minStars, maxStars, lines));
            sb.AppendLine("  longueur (notes) : " + string.Join(", ", lenCount.OrderBy(k => k.Key).Select(k => k.Key + ":" + k.Value).ToArray()));
            int tot = startCell.Values.Sum(); sb.AppendLine("  depart dans le temps (0 = sur le temps, 3 = 1/4 apres, 6 = contretemps, 9 = 3/4) : " + string.Join(", ", startCell.OrderBy(k => k.Key).Where(k => k.Key % 3 == 0).Select(k => k.Key + ":" + (100.0 * k.Value / Math.Max(1, tot)).ToString("0", ci) + "%").ToArray()));
            sb.AppendLine(string.Format(ci, "  espacement interne / saut d'entree : mediane {0:0.00} (p25 {1:0.00}, p75 {2:0.00})", Q(ratio, 0.5), Q(ratio, 0.25), Q(ratio, 0.75)));
            sb.AppendLine(string.Format(ci, "  virage a la 2e note du burst (0 = continue tout droit le saut d'entree) : mediane {0:0} deg (p25 {1:0}, p75 {2:0})", Q(entry, 0.5), Q(entry, 0.25), Q(entry, 0.75)));
            sb.AppendLine(string.Format(ci, "  courbure interne par note : mediane {0:0} deg (p75 {1:0})", Q(curve, 0.5), Q(curve, 0.75)));
            sb.AppendLine(string.Format(ci, "  virage du saut de sortie : mediane {0:0} deg (p25 {1:0}, p75 {2:0})", Q(exitT, 0.5), Q(exitT, 0.25), Q(exitT, 0.75)));
            return sb.ToString();
        }

        // mesure suivante de la meme map source (pour enchainer des phrases entieres)
        public static LibEntry Next(LibEntry e)
        {
            if (byPos == null || e == null || e.Pos == null) return null; int c = e.Pos.IndexOf(':'); if (c < 0) return null;
            int mi; if (!int.TryParse(e.Pos.Substring(c + 1), out mi)) return null;
            LibEntry n; return byPos.TryGetValue(e.Map + "|" + e.Pos.Substring(0, c + 1) + (mi + 1).ToString(ci), out n) ? n : null;
        }

        public static int Count(string key, bool isHalf) { var d = isHalf ? half : full; List<LibEntry> l; return d != null && d.TryGetValue(key, out l) ? l.Count : 0; }

        public static List<LibObj> Parse(string raw)
        {
            var res = new List<LibObj>();
            foreach (var o in raw.Split(';'))
            {
                var f = o.Split('|');
                var lo = new LibObj { Cell = int.Parse(f[0], ci), Kind = f[1][0], Dist = double.Parse(f[2], ci), Turn = double.Parse(f[3], ci) * Math.PI / 180, Nc = f[4] == "1" };
                if (lo.Kind == 'o' && f.Length >= 9)
                {
                    lo.Slides = int.Parse(f[5], ci); lo.Len = double.Parse(f[6], ci); lo.Ct = f[7][0]; if (f.Length >= 10) lo.SvRatio = double.Parse(f[9], ci);
                    if (f[8].Length > 0) foreach (var c in f[8].Split(',')) { var xy = c.Split(':'); lo.Cps.Add(new Vec(double.Parse(xy[0], ci), double.Parse(xy[1], ci))); }
                }
                res.Add(lo);
            }
            return res;
        }
    }
}

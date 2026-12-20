// OsuInspect.cs - lecture "musicale" d'une map existante : timing, kiai, pauses, grille rythmique par mesure
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public static class Inspector
    {
        public static string ListFolder(string folder)
        {
            var sb = new StringBuilder();
            var ci = CultureInfo.InvariantCulture;
            foreach (var f in Directory.GetFiles(folder, "*.osu"))
            {
                try
                {
                    var bm = OsuParser.Parse(f);
                    if (bm.Objects.Count == 0) continue;
                    double len = (bm.Objects.Last().EndTime - bm.Objects[0].Time) / 1000;
                    sb.AppendLine(string.Format(ci, "[{0}] mode {1} | {2} objets | BPM {3:0.#} | AR{4} OD{5} CS{6} | {7:0}s (1er objet a {10:0}s) | {8:0.00} obj/s | {9}",
                        bm.Meta("Version"), bm.Mode, bm.Objects.Count, bm.MainBpm(), bm.AR, bm.OD, bm.CS, len, bm.Objects.Count / Math.Max(1, len), Path.GetFileName(f), bm.Objects[0].Time / 1000));
                }
                catch (Exception e) { sb.AppendLine("erreur " + Path.GetFileName(f) + " : " + e.Message); }
            }
            return sb.ToString();
        }

        public static string Inspect(string path, int div)
        {
            var bm = OsuParser.Parse(path);
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            var reds = bm.Timing.Where(t => t.Uninherited).ToList();
            sb.AppendLine("Fichier : " + path);
            string audio; bm.General.TryGetValue("AudioFilename", out audio);
            sb.AppendLine(string.Format(ci, "{0} - {1} [{2}] par {3} | audio {4} | AR{5} OD{6} CS{7} HP{8} SM{9}", bm.Meta("Artist"), bm.Meta("Title"), bm.Meta("Version"), bm.Meta("Creator"), audio, bm.AR, bm.OD, bm.CS, bm.HP, bm.SliderMultiplier));
            sb.AppendLine("Points rouges (timing) :");
            foreach (var r in reds) sb.AppendLine(string.Format(ci, "  {0} ms  BPM {1:0.###}  {2}/4", Math.Round(r.Time), r.Bpm, r.Meter));
            // kiai
            bool k = false; double ks = 0; var kiais = new List<double[]>();
            foreach (var t in bm.Timing) { bool on = (t.Effects & 1) != 0; if (on && !k) { ks = t.Time; k = true; } else if (!on && k) { kiais.Add(new[] { ks, t.Time }); k = false; } }
            if (k) kiais.Add(new[] { ks, bm.Objects.Last().EndTime });
            sb.AppendLine("Kiai : " + (kiais.Count == 0 ? "aucun" : string.Join(", ", kiais.Select(a => Math.Round(a[0]) + "-" + Math.Round(a[1])).ToArray())));
            var breaks = bm.EventsRaw.Where(e => e.Trim().StartsWith("2,") || e.Trim().StartsWith("Break,")).Select(e => e.Trim()).ToList();
            sb.AppendLine("Pauses : " + (breaks.Count == 0 ? "aucune" : string.Join(" ; ", breaks.ToArray())));
            string pv; bm.General.TryGetValue("PreviewTime", out pv);
            sb.AppendLine("PreviewTime : " + pv + " | premier objet " + Math.Round(bm.Objects[0].Time) + " ms | dernier " + Math.Round(bm.Objects.Last().EndTime) + " ms");
            sb.AppendLine();
            sb.AppendLine("Legende grille (" + div + " cases par temps) : x cercle, o tete de slider, r slider 1 aller-retour, z slider multi-retours, - corps de slider, s spinner, MAJUSCULE = new combo, 3 = objet hors grille (1/3, 1/6...), . vide");
            sb.AppendLine("mesure | debut ms | K=kiai | grille | nb objets | distance moyenne entre notes (px)");

            // decoupage en mesures segment par segment (index global = celui du champ "measure" du generateur)
            int gIdx = -1;
            for (int ri = 0; ri < reds.Count; ri++)
            {
                var r = reds[ri];
                double segEnd = ri + 1 < reds.Count ? reds[ri + 1].Time : bm.Objects.Last().EndTime + 1;
                double ml = r.BeatLength * r.Meter;
                int ticks = r.Meter * div;
                int mIdx = 0;
                for (double ms = r.Time; ms < segEnd - 1; ms += ml, mIdx++)
                {
                    gIdx++;
                    if (ms + ml < bm.Objects[0].Time - 1) continue;
                    var cells = Enumerable.Repeat('.', ticks).ToArray();
                    int count = 0; double dist = 0; int dn = 0; Vec? prevEnd = null;
                    foreach (var o in bm.Objects)
                    {
                        if (o.EndTime < ms - 1 || o.Time >= ms + ml - 1) { if (o.Time < ms) prevEnd = o.EndPos; continue; }
                        // corps de slider qui deborde depuis la mesure precedente
                        if (o.Time < ms - 1)
                        {
                            for (int t = 0; t < ticks; t++) { double tt = ms + t * r.BeatLength / div; if (tt <= o.EndTime + 2 && cells[t] == '.') cells[t] = '-'; }
                            prevEnd = o.EndPos; continue;
                        }
                        count++;
                        if (prevEnd.HasValue) { dist += (o.Pos - prevEnd.Value).Len; dn++; }
                        prevEnd = o.EndPos;
                        double pos = (o.Time - ms) / (r.BeatLength / div);
                        int tick = (int)Math.Round(pos);
                        if (tick >= ticks) continue;
                        bool onGrid = Math.Abs(pos - tick) < 0.2;
                        char ch = o.IsSpinner ? 's' : o.IsSlider ? (o.Slides == 1 ? 'o' : o.Slides == 2 ? 'r' : 'z') : 'x';
                        if (!onGrid) ch = '3';
                        if (o.NewCombo && ch != '3') ch = char.ToUpper(ch);
                        cells[tick] = ch;
                        if (o.IsSlider || o.IsSpinner)
                            for (int t = tick + 1; t < ticks; t++) { double tt = ms + t * r.BeatLength / div; if (tt <= o.EndTime + 2) { if (cells[t] == '.') cells[t] = '-'; } else break; }
                    }
                    bool kiai = kiais.Any(a => ms + 1 >= a[0] && ms < a[1] - 1);
                    var grid = new StringBuilder();
                    for (int t = 0; t < ticks; t++) { if (t > 0 && t % div == 0) grid.Append('|'); grid.Append(cells[t]); }
                    sb.AppendLine(string.Format(ci, "m{0:000} | {2,7} | {3} | {4} | {5,2} | {6:0}", gIdx, "", Math.Round(ms), kiai ? "K" : " ", grid, count, dn > 0 ? dist / dn : 0));
                }
            }
            return sb.ToString();
        }
    }
}

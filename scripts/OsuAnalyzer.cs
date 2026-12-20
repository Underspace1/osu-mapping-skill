// OsuAnalyzer.cs - mesure des patterns d'une map osu!standard (streams, jumps, sliders, rythme, stamina)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public class Gap
    {
        public int Index;            // objet courant (i), l'ecart va de i-1 a i
        public double Ms, Beats;     // temps entre fin de i-1 et debut de i
        public string Snap;          // "1/4", "1/2", ...
        public double Dist, DistR, DS, Vel; // distance px, en rayons, distance-snap editeur, px/ms
    }

    public class MapStats
    {
        public string File, Artist, Title, Creator, Version;
        public double CS, AR, OD, HP, SM, Bpm, MinBpm, MaxBpm, DrainSec;
        public int Objects, Circles, Sliders, Spinners;
        public double Nps, PeakNps;
        public Dictionary<string, double> SnapShare = new Dictionary<string, double>();
        public int StreamNotes, Bursts, ShortStreams, Streams, LongStreams, DeathStreams, LongestStream;
        public double StreamDistR = double.NaN, StreamDS = double.NaN, StreamSpacedShare, StreamStackedShare;
        public int StreamLinear, StreamCurved, StreamZigzag, StreamStacked, StreamSpaced;
        public int JumpGaps, HalfGaps; public double JumpShare, JumpDistR = double.NaN, JumpDS = double.NaN, JumpVel = double.NaN, MaxJump;
        public int CrossScreen, LongestJumpChain;
        public int[] JumpAngles = new int[5];
        public double SliderShare, SliderBeatsMedian = double.NaN; public int Kick, Buzz, Repeat, SvChanges;
        public int CurveL, CurveB, CurveP;
        public double AvgCombo, NcDownbeat, StreamNotePct, JumpNotePct, TechSnapPct;
        public string Style;
    }

    public static class Snaps
    {
        public static readonly double[] Values = { 1.0 / 8, 1.0 / 6, 1.0 / 4, 1.0 / 3, 1.0 / 2, 2.0 / 3, 3.0 / 4, 1, 1.5, 2 };
        public static readonly string[] Names = { "1/8", "1/6", "1/4", "1/3", "1/2", "2/3", "3/4", "1/1", "3/2", "2/1" };
        public static string Classify(double beats)
        {
            if (beats > 2.2) return ">2";
            for (int i = 0; i < Values.Length; i++)
                if (Math.Abs(beats - Values[i]) <= Math.Max(0.02, Values[i] * 0.08)) return Names[i];
            return "autre";
        }
    }

    public static class Analyzer
    {
        public static double Median(List<double> l) { if (l.Count == 0) return double.NaN; var s = l.OrderBy(x => x).ToList(); return s[s.Count / 2]; }
        public static double Pct(List<double> l, double p) { if (l.Count == 0) return double.NaN; var s = l.OrderBy(x => x).ToList(); return s[Math.Min(s.Count - 1, (int)(p * s.Count))]; }

        public static List<Gap> Gaps(Beatmap bm)
        {
            var res = new List<Gap>();
            double r = bm.Radius;
            for (int i = 1; i < bm.Objects.Count; i++)
            {
                var a = bm.Objects[i - 1]; var b = bm.Objects[i];
                if (a.IsSpinner || b.IsSpinner) continue;
                var g = new Gap(); g.Index = i;
                g.Ms = b.Time - a.EndTime;
                if (g.Ms <= 0.5) continue;
                g.Beats = g.Ms / b.BeatLength;
                g.Snap = Snaps.Classify(g.Beats);
                g.Dist = (b.Pos - a.EndPos).Len;
                g.DistR = g.Dist / r;
                g.DS = g.Dist / (g.Beats * bm.SliderMultiplier * 100 * b.SvMult);
                g.Vel = g.Dist / g.Ms;
                res.Add(g);
            }
            return res;
        }

        // angle au sommet (0 = aller-retour, 180 = ligne droite)
        static double VertexAngle(Vec a, Vec b, Vec c)
        {
            var u = a - b; var v = c - b;
            if (u.Len < 1 || v.Len < 1) return double.NaN;
            double cos = Vec.Dot(u, v) / (u.Len * v.Len);
            return Math.Acos(Math.Max(-1, Math.Min(1, cos))) * 180 / Math.PI;
        }

        public static MapStats Analyze(Beatmap bm, Aggregate agg)
        {
            var st = new MapStats();
            st.File = bm.FilePath; st.Artist = bm.Meta("Artist"); st.Title = bm.Meta("Title"); st.Creator = bm.Meta("Creator"); st.Version = bm.Meta("Version");
            st.CS = bm.CS; st.AR = bm.AR; st.OD = bm.OD; st.HP = bm.HP; st.SM = bm.SliderMultiplier;
            var objs = bm.Objects;
            st.Objects = objs.Count; st.Circles = objs.Count(o => o.IsCircle); st.Sliders = objs.Count(o => o.IsSlider); st.Spinners = objs.Count(o => o.IsSpinner);
            st.Bpm = bm.MainBpm();
            var reds = bm.Timing.Where(t => t.Uninherited && t.Time <= objs[objs.Count - 1].Time).Select(t => t.Bpm).ToList();
            st.MinBpm = reds.Count > 0 ? reds.Min() : st.Bpm; st.MaxBpm = reds.Count > 0 ? reds.Max() : st.Bpm;
            double first = objs[0].Time, last = objs[objs.Count - 1].EndTime;
            st.DrainSec = (last - first) / 1000.0;
            st.Nps = st.DrainSec > 0 ? st.Objects / st.DrainSec : 0;
            // pic de densite sur 5 s
            int jx = 0; int peak = 0;
            for (int i = 0; i < objs.Count; i++) { while (objs[i].Time - objs[jx].Time > 5000) jx++; peak = Math.Max(peak, i - jx + 1); }
            st.PeakNps = peak / 5.0;

            var gaps = Gaps(bm);
            double r = bm.Radius;
            foreach (var n in Snaps.Names) st.SnapShare[n] = 0;
            st.SnapShare["autre"] = 0; st.SnapShare[">2"] = 0;
            foreach (var g in gaps) st.SnapShare[g.Snap] += 1;
            if (gaps.Count > 0) foreach (var k in st.SnapShare.Keys.ToList()) st.SnapShare[k] /= gaps.Count;
            st.TechSnapPct = st.SnapShare["1/3"] + st.SnapShare["1/6"] + st.SnapShare["2/3"];

            string tier = agg != null && agg.ForceTier != null ? agg.ForceTier : Aggregate.TierOf(bm.AR);
            var T = agg != null ? agg.Get(tier) : null;
            if (T != null) { T.Maps++; T.Bpm.Add(st.Bpm); T.Nps.Add(st.Nps); foreach (var g in gaps) T.Snap[g.Snap] = (T.Snap.ContainsKey(g.Snap) ? T.Snap[g.Snap] : 0) + 1; }

            // ---- STREAMS : suites d'ecarts 1/4 ----
            var gapByIndex = new Dictionary<int, Gap>(); foreach (var g in gaps) gapByIndex[g.Index] = g;
            var streamDist = new List<double>(); var streamDS = new List<double>();
            int streamGapCount = 0, spacedGaps = 0, stackedGaps = 0;
            var inStream = new bool[objs.Count];
            int iRun = 1;
            while (iRun < objs.Count)
            {
                Gap g0; if (!gapByIndex.TryGetValue(iRun, out g0) || g0.Snap != "1/4") { iRun++; continue; }
                int start = iRun - 1, end = iRun;
                while (end + 1 < objs.Count) { Gap gn; if (gapByIndex.TryGetValue(end + 1, out gn) && gn.Snap == "1/4" && objs[end].IsCircle) end++; else break; }
                int notes = end - start + 1;
                if (notes >= 3)
                {
                    if (notes <= 5) st.Bursts++; else if (notes <= 8) st.ShortStreams++; else if (notes <= 16) st.Streams++; else if (notes <= 32) st.LongStreams++; else st.DeathStreams++;
                    st.LongestStream = Math.Max(st.LongestStream, notes);
                    st.StreamNotes += notes;
                    for (int k = start; k <= end; k++) inStream[k] = true;
                    if (T != null) T.StreamLen.Add(notes);
                    var dl = new List<double>(); var turns = new List<double>();
                    for (int k = start + 1; k <= end; k++)
                    {
                        var g = gapByIndex[k]; dl.Add(g.DistR); streamDist.Add(g.DistR); streamDS.Add(g.DS); streamGapCount++;
                        if (g.DistR > 2.0) spacedGaps++; if (g.Dist < 6) stackedGaps++;
                        if (k >= start + 2)
                        {
                            var v1 = objs[k - 1].Pos - objs[k - 2].EndPos; var v2 = objs[k].Pos - objs[k - 1].EndPos;
                            if (v1.Len > 3 && v2.Len > 3) turns.Add(Math.Atan2(Vec.Cross(v1, v2), Vec.Dot(v1, v2)) * 180 / Math.PI);
                        }
                    }
                    if (notes >= 6)
                    {
                        double md = dl.Average();
                        string shape;
                        if (md < 0.25) shape = "empile";
                        else
                        {
                            double absTurn = turns.Count > 0 ? turns.Average(x => Math.Abs(x)) : 0;
                            int signFlips = 0; for (int q = 1; q < turns.Count; q++) if (Math.Sign(turns[q]) != Math.Sign(turns[q - 1]) && Math.Abs(turns[q]) > 20) signFlips++;
                            if (turns.Count > 2 && signFlips >= turns.Count * 0.5 && absTurn > 35) shape = "zigzag";
                            else if (absTurn < 12) shape = "lineaire";
                            else shape = "courbe";
                        }
                        if (shape == "empile") st.StreamStacked++; else if (shape == "zigzag") st.StreamZigzag++; else if (shape == "lineaire") st.StreamLinear++; else st.StreamCurved++;
                        if (md > 2.0) st.StreamSpaced++;
                        if (T != null)
                        {
                            T.StreamShape[shape] = (T.StreamShape.ContainsKey(shape) ? T.StreamShape[shape] : 0) + 1;
                            T.StreamDistR.Add(md);
                            T.StreamDS.Add(streamDS.Skip(streamDS.Count - dl.Count).Average());
                            T.StreamVel.Add(dl.Average() * r / (bm.Objects[end].BeatLength / 4));
                            T.StreamBpm.Add(60000 / objs[end].BeatLength);
                        }
                    }
                }
                iRun = end + 1;
            }
            if (streamDist.Count > 0) { st.StreamDistR = Median(streamDist); st.StreamDS = Median(streamDS); }
            st.StreamSpacedShare = streamGapCount > 0 ? (double)spacedGaps / streamGapCount : 0;
            st.StreamStackedShare = streamGapCount > 0 ? (double)stackedGaps / streamGapCount : 0;
            st.StreamNotePct = objs.Count > 0 ? (double)st.StreamNotes / objs.Count : 0;

            // ---- JUMPS : ecarts 1/2 (et 1/1, 1/3) entre cercles, espacement > 2.4 r ----
            var jumpDist = new List<double>(); var jumpDS = new List<double>(); var jumpVel = new List<double>();
            int chain = 0; var isJumpObj = new bool[objs.Count];
            for (int gi = 0; gi < gaps.Count; gi++)
            {
                var g = gaps[gi];
                bool half = g.Snap == "1/2";
                if (g.Snap == "1/2") st.HalfGaps++;
                bool isJump = half && g.DistR > 2.4 && !inStream[g.Index];
                if (isJump)
                {
                    st.JumpGaps++; jumpDist.Add(g.DistR); jumpDS.Add(g.DS); jumpVel.Add(g.Vel);
                    st.MaxJump = Math.Max(st.MaxJump, g.Dist); if (g.Dist > 300) st.CrossScreen++;
                    isJumpObj[g.Index] = true; isJumpObj[g.Index - 1] = true;
                    if (T != null)
                    {
                        for (int lag = 2; lag <= 4; lag++)
                        {
                            if (chain + 1 < lag) break;
                            T.RevisitChecks[lag]++;
                            if ((objs[g.Index].Pos - objs[g.Index - lag].EndPos).Len < 0.5 * r) T.Revisits[lag]++;
                        }
                        if (chain >= 2)
                        {
                            var p0 = objs[g.Index - 3].EndPos; var p1 = objs[g.Index - 2]; var p2 = objs[g.Index - 1]; var p3 = objs[g.Index].Pos;
                            double t1 = Vec.Cross(p1.Pos - p0, p2.Pos - p1.EndPos), t2 = Vec.Cross(p2.Pos - p1.EndPos, p3 - p2.EndPos);
                            if (Math.Abs(t1) > 1 && Math.Abs(t2) > 1) { if (Math.Sign(t1) == Math.Sign(t2)) T.RotSame++; else T.RotFlip++; }
                        }
                    }
                    chain++; st.LongestJumpChain = Math.Max(st.LongestJumpChain, chain + 1);
                    if (T != null && g.Snap == "1/2") { T.JumpDistR.Add(g.DistR); T.JumpDS.Add(g.DS); T.JumpVel.Add(g.Vel); T.JumpBpm.Add(60000 / objs[g.Index].BeatLength); T.JumpPx.Add(g.Dist); }
                    // angle au sommet si l'ecart precedent etait aussi un jump contigu
                    if (gi > 0 && gaps[gi - 1].Index == g.Index - 1 && isJumpObjPrev(gaps[gi - 1], inStream))
                    {
                        var A = objs[g.Index - 2].EndPos; var B = objs[g.Index - 1]; var C = objs[g.Index].Pos;
                        if (B.IsCircle)
                        {
                            double ang = VertexAngle(A, B.Pos, C);
                            if (!double.IsNaN(ang))
                            {
                                int bin = ang < 40 ? 0 : ang < 75 ? 1 : ang < 105 ? 2 : ang < 150 ? 3 : 4;
                                st.JumpAngles[bin]++; if (T != null) { T.Angles[bin]++; T.AngleList.Add(ang); }
                                // ratio d'espacement consecutif (accentuation)
                                if (T != null) T.SpacingRatio.Add(g.Dist / Math.Max(1, gaps[gi - 1].Dist));
                            }
                        }
                    }
                }
                else chain = 0;
            }
            if (jumpDist.Count > 0) { st.JumpDistR = Median(jumpDist); st.JumpDS = Median(jumpDS); st.JumpVel = Median(jumpVel); }
            st.JumpShare = st.HalfGaps > 0 ? (double)jumpDist.Count / Math.Max(1, gaps.Count) : 0;
            st.JumpNotePct = objs.Count > 0 ? (double)isJumpObj.Count(x => x) / objs.Count : 0;
            if (T != null && st.LongestJumpChain > 0) T.JumpChain.Add(st.LongestJumpChain);

            // ---- SLIDERS ----
            var sb = new List<double>();
            for (int i = 0; i < objs.Count; i++)
            {
                var o = objs[i]; if (!o.IsSlider) continue;
                double spanBeats = o.SpanDuration / o.BeatLength;
                sb.Add(spanBeats);
                if (o.CurveType == 'L') st.CurveL++; else if (o.CurveType == 'P') st.CurveP++; else st.CurveB++;
                if (o.Slides > 1) st.Repeat++;
                if (o.Slides >= 4 && spanBeats <= 0.26) st.Buzz++;
                else if (spanBeats <= 0.27 && o.Slides == 1 && i + 1 < objs.Count && gapByIndex.ContainsKey(i + 1) && gapByIndex[i + 1].DistR > 2.0) st.Kick++;
                if (T != null)
                {
                    T.SliderBeats.Add(spanBeats); T.SliderSlides.Add(o.Slides);
                    T.Curve[o.CurveType.ToString()] = (T.Curve.ContainsKey(o.CurveType.ToString()) ? T.Curve[o.CurveType.ToString()] : 0) + 1;
                    T.SliderSV.Add(o.SvMult * bm.SliderMultiplier);
                    if (o.ControlPoints.Count > 0) T.SliderCps.Add(o.ControlPoints.Count);
                    // slider -> objet suivant
                    Gap ng; if (gapByIndex.TryGetValue(i + 1, out ng) && (ng.Snap == "1/2" || ng.Snap == "1/4")) T.SliderExitDistR.Add(ng.DistR);
                }
            }
            st.SliderShare = objs.Count > 0 ? (double)st.Sliders / objs.Count : 0;
            if (sb.Count > 0) st.SliderBeatsMedian = Median(sb);
            double prevSv = -1; foreach (var tp in bm.Timing.Where(t => !t.Uninherited)) { if (prevSv >= 0 && Math.Abs(tp.SvMultiplier - prevSv) > 0.01) st.SvChanges++; prevSv = tp.SvMultiplier; }
            if (T != null) T.SvChanges.Add(st.SvChanges);

            // ---- COMBOS ----
            var combos = new List<double>(); int cur = 0, ncTotal = 0, ncDown = 0;
            for (int i = 0; i < objs.Count; i++)
            {
                var o = objs[i];
                if (i == 0 || o.NewCombo)
                {
                    if (i > 0) combos.Add(cur); cur = 0;
                    if (i > 0 && !o.IsSpinner)
                    {
                        ncTotal++;
                        var red = bm.RedAt(o.Time);
                        if (red != null) { double beat = (o.Time - red.Time) / red.BeatLength; double inMeasure = beat - Math.Floor(beat / red.Meter) * red.Meter; if (inMeasure < 0.05 || inMeasure > red.Meter - 0.05) ncDown++; }
                    }
                }
                cur++;
            }
            combos.Add(cur);
            st.AvgCombo = combos.Average(); st.NcDownbeat = ncTotal > 0 ? (double)ncDown / ncTotal : 0;
            if (T != null) { T.Combo.Add(st.AvgCombo); T.NcDown.Add(st.NcDownbeat); T.SliderShare.Add(st.SliderShare); T.Ar.Add(bm.AR); T.Cs.Add(bm.CS); T.Od.Add(bm.OD); T.Hp.Add(bm.HP); T.Sm.Add(bm.SliderMultiplier); }

            // ---- CELLULES RYTHMIQUES (grille 1/4, par temps et par mesure) ----
            if (T != null && st.SnapShare["1/3"] + st.SnapShare["1/6"] < 0.05) RhythmCells(bm, T);

            // ---- STYLE ----
            if (st.TechSnapPct > 0.12 || st.SvChanges > 40 && st.SliderShare > 0.45) st.Style = "tech";
            else if (st.StreamNotePct > 0.45) st.Style = "stream";
            else if (st.JumpNotePct > 0.40 && st.StreamNotePct < 0.25 && st.JumpDistR > 3.0) st.Style = "jump";
            else if (st.StreamNotePct > 0.25 && st.JumpNotePct > 0.25 && st.JumpDistR > 3.0) st.Style = "hybride";
            else if (st.SliderShare > 0.55) st.Style = "slider/flow";
            else st.Style = "standard";
            if (T != null) T.Styles[st.Style] = (T.Styles.ContainsKey(st.Style) ? T.Styles[st.Style] : 0) + 1;
            return st;
        }

        static bool isJumpObjPrev(Gap g, bool[] inStream)
        {
            return g.Snap == "1/2" && g.DistR > 2.4 && !inStream[g.Index];
        }

        static void RhythmCells(Beatmap bm, TierAgg T)
        {
            var reds = bm.Timing.Where(t => t.Uninherited).ToList();
            if (reds.Count != 1) return; // BPM constant uniquement, pour une grille propre
            var red = reds[0];
            double q = red.BeatLength / 4;
            // slot -> 'x' cercle, 's' tete de slider, '-' corps/rep de slider
            var slots = new Dictionary<long, char>();
            foreach (var o in bm.Objects)
            {
                if (o.IsSpinner) continue;
                long s = (long)Math.Round((o.Time - red.Time) / q);
                if (Math.Abs((o.Time - red.Time) / q - s) > 0.15) continue;
                slots[s] = o.IsSlider ? 's' : 'x';
                if (o.IsSlider)
                {
                    long e = (long)Math.Round((o.EndTime - red.Time) / q);
                    for (long k = s + 1; k <= e; k++) if (!slots.ContainsKey(k)) slots[k] = '-';
                }
            }
            if (slots.Count == 0) return;
            long minS = slots.Keys.Min(), maxS = slots.Keys.Max();
            long beatStart = (long)Math.Floor(minS / 4.0) * 4;
            for (long b = beatStart; b <= maxS; b += 4)
            {
                var c = new char[4]; int filled = 0;
                for (int k = 0; k < 4; k++) { char ch; c[k] = slots.TryGetValue(b + k, out ch) ? ch : '.'; if (c[k] != '.') filled++; }
                if (filled == 0) continue;
                string cell = new string(c);
                T.Cells[cell] = (T.Cells.ContainsKey(cell) ? T.Cells[cell] : 0) + 1;
            }
            int meter = red.Meter;
            for (long m = (long)Math.Floor(minS / (4.0 * meter)) * 4 * meter; m <= maxS; m += 4 * meter)
            {
                var c = new char[4 * meter]; int filled = 0;
                for (int k = 0; k < c.Length; k++) { char ch; c[k] = slots.TryGetValue(m + k, out ch) ? ch : '.'; if (c[k] != '.') filled++; }
                if (filled < 2 || meter != 4) continue;
                string bar = new string(c, 0, 4) + "|" + new string(c, 4, 4) + "|" + new string(c, 8, 4) + "|" + new string(c, 12, 4);
                T.Bars[bar] = (T.Bars.ContainsKey(bar) ? T.Bars[bar] : 0) + 1;
            }
        }
    }

    public class TierAgg
    {
        public string Name; public int Maps;
        public List<double> Bpm = new List<double>(), Nps = new List<double>(), Ar = new List<double>(), Cs = new List<double>(), Od = new List<double>(), Hp = new List<double>(), Sm = new List<double>();
        public Dictionary<string, int> Snap = new Dictionary<string, int>();
        public List<double> StreamLen = new List<double>(), StreamDistR = new List<double>(), StreamDS = new List<double>(), StreamVel = new List<double>(), StreamBpm = new List<double>();
        public Dictionary<string, int> StreamShape = new Dictionary<string, int>();
        public List<double> JumpDistR = new List<double>(), JumpDS = new List<double>(), JumpVel = new List<double>(), JumpBpm = new List<double>(), JumpPx = new List<double>(), JumpChain = new List<double>(), AngleList = new List<double>(), SpacingRatio = new List<double>();
        public int[] Angles = new int[5]; public int[] Revisits = new int[5]; public int[] RevisitChecks = new int[5]; public int RotSame, RotFlip;
        public List<double> SliderBeats = new List<double>(), SliderSlides = new List<double>(), SliderSV = new List<double>(), SliderCps = new List<double>(), SliderExitDistR = new List<double>(), SvChanges = new List<double>(), SliderShare = new List<double>();
        public Dictionary<string, int> Curve = new Dictionary<string, int>();
        public List<double> Combo = new List<double>(), NcDown = new List<double>();
        public Dictionary<string, int> Cells = new Dictionary<string, int>(), Bars = new Dictionary<string, int>(), Styles = new Dictionary<string, int>();
    }

    public class Aggregate
    {
        public Dictionary<string, TierAgg> Tiers = new Dictionary<string, TierAgg>(); public string ForceTier;
        public static readonly string[] Order = { "A: AR<8 (Normal/Hard)", "B: AR 8-8.9 (Hard/Insane)", "C: AR 9-9.4 (Insane)", "D: AR 9.5-9.9 (Extra)", "E: AR10+ (Extreme)" };
        public static string TierOf(double ar)
        {
            if (ar < 8) return Order[0]; if (ar < 9) return Order[1]; if (ar < 9.5) return Order[2]; if (ar < 10) return Order[3]; return Order[4];
        }
        public TierAgg Get(string n) { TierAgg t; if (!Tiers.TryGetValue(n, out t)) { t = new TierAgg(); t.Name = n; Tiers[n] = t; } return t; }

        static string Q(List<double> l, string fmt)
        {
            if (l.Count == 0) return "-";
            return Analyzer.Pct(l, 0.1).ToString(fmt, CultureInfo.InvariantCulture) + " / " + Analyzer.Pct(l, 0.25).ToString(fmt, CultureInfo.InvariantCulture) + " / **" +
                   Analyzer.Median(l).ToString(fmt, CultureInfo.InvariantCulture) + "** / " + Analyzer.Pct(l, 0.75).ToString(fmt, CultureInfo.InvariantCulture) + " / " + Analyzer.Pct(l, 0.9).ToString(fmt, CultureInfo.InvariantCulture);
        }
        static string Share(Dictionary<string, int> d, int top)
        {
            double tot = d.Values.Sum(); if (tot == 0) return "-";
            return string.Join(", ", d.OrderByDescending(kv => kv.Value).Take(top).Select(kv => "`" + kv.Key + "` " + (100.0 * kv.Value / tot).ToString("0.0", CultureInfo.InvariantCulture) + "%").ToArray());
        }

        public string Report()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Les quantiles sont donnes sous la forme p10 / p25 / **mediane** / p75 / p90.");
            sb.AppendLine("r = rayon du cercle (54.4 - 4.48*CS). DS = distance snap editeur (distance / (beats * SliderMultiplier * 100 * SV)).");
            sb.AppendLine();
            foreach (var name in Order)
            {
                TierAgg t; if (!Tiers.TryGetValue(name, out t) || t.Maps == 0) continue;
                sb.AppendLine("## " + name + " - " + t.Maps + " difficultes");
                sb.AppendLine();
                sb.AppendLine("| Mesure | Valeur |"); sb.AppendLine("|---|---|");
                sb.AppendLine("| BPM principal | " + Q(t.Bpm, "0") + " |");
                sb.AppendLine("| Objets / seconde | " + Q(t.Nps, "0.00") + " |");
                sb.AppendLine("| CS / OD / HP (medianes) | " + Analyzer.Median(t.Cs).ToString("0.#", CultureInfo.InvariantCulture) + " / " + Analyzer.Median(t.Od).ToString("0.#", CultureInfo.InvariantCulture) + " / " + Analyzer.Median(t.Hp).ToString("0.#", CultureInfo.InvariantCulture) + " |");
                sb.AppendLine("| SliderMultiplier | " + Q(t.Sm, "0.00") + " |");
                sb.AppendLine("| Part de sliders | " + Q(t.SliderShare, "0.00") + " |");
                sb.AppendLine("| Longueur de combo moyenne | " + Q(t.Combo, "0.0") + " |");
                sb.AppendLine("| % de NC sur le 1er temps de la mesure | " + Q(t.NcDown, "0.00") + " |");
                sb.AppendLine("| Styles detectes | " + Share(t.Styles, 6) + " |");
                sb.AppendLine("| Repartition des ecarts rythmiques | " + Share(t.Snap, 9) + " |");
                sb.AppendLine("| **Jumps 1/2** distance (px) | " + Q(t.JumpPx, "0") + " |");
                sb.AppendLine("| Jumps 1/2 distance (en rayons r) | " + Q(t.JumpDistR, "0.0") + " |");
                sb.AppendLine("| Jumps 1/2 DS | " + Q(t.JumpDS, "0.00") + " |");
                sb.AppendLine("| Jumps vitesse (px/ms) | " + Q(t.JumpVel, "0.00") + " |");
                sb.AppendLine("| BPM des jumps 1/2 | " + Q(t.JumpBpm, "0") + " |");
                sb.AppendLine("| Plus longue chaine de jumps / map | " + Q(t.JumpChain, "0") + " |");
                double at = t.Angles.Sum();
                if (at > 0) sb.AppendLine("| Angles de jump (sommet) | <40 aller-retour " + P(t.Angles[0], at) + ", 40-75 triangle " + P(t.Angles[1], at) + ", 75-105 carre " + P(t.Angles[2], at) + ", 105-150 large " + P(t.Angles[3], at) + ", >150 lineaire " + P(t.Angles[4], at) + " |");
                if (t.RevisitChecks[2] > 0) sb.AppendLine("| Jumps qui reviennent sur une note precedente (<0.5r) | 2 notes avant (aller-retour) " + P(t.Revisits[2], t.RevisitChecks[2]) + ", 3 avant (triangle ferme) " + P(t.Revisits[3], t.RevisitChecks[3]) + ", 4 avant (carre ferme) " + P(t.Revisits[4], t.RevisitChecks[4]) + " |");
                if (t.RotSame + t.RotFlip > 0) sb.AppendLine("| Sens de rotation des jumps | meme sens (rotation : triangles/carres/etoiles) " + P(t.RotSame, t.RotSame + t.RotFlip) + ", alterne (zigzag) " + P(t.RotFlip, t.RotSame + t.RotFlip) + " |");
                sb.AppendLine("| Ratio d'espacement jump n / n-1 | " + Q(t.SpacingRatio, "0.00") + " |");
                sb.AppendLine("| **Streams** longueur (notes, >=3) | " + Q(t.StreamLen, "0") + " |");
                sb.AppendLine("| Streams >=6 notes : espacement (r) | " + Q(t.StreamDistR, "0.00") + " |");
                sb.AppendLine("| Streams >=6 : DS | " + Q(t.StreamDS, "0.00") + " |");
                sb.AppendLine("| Streams >=6 : vitesse (px/ms) | " + Q(t.StreamVel, "0.00") + " |");
                sb.AppendLine("| Streams >=6 : BPM | " + Q(t.StreamBpm, "0") + " |");
                sb.AppendLine("| Forme des streams >=6 | " + Share(t.StreamShape, 4) + " |");
                sb.AppendLine("| **Sliders** duree d'un passage (temps) | " + Q(t.SliderBeats, "0.00") + " |");
                sb.AppendLine("| Sliders : nb de passages (slides) | " + Q(t.SliderSlides, "0") + " |");
                sb.AppendLine("| Sliders : vitesse effective (SM*SV) | " + Q(t.SliderSV, "0.00") + " |");
                sb.AppendLine("| Sliders : nb de points de controle | " + Q(t.SliderCps, "0") + " |");
                sb.AppendLine("| Sliders : type de courbe | " + Share(t.Curve, 4) + " |");
                sb.AppendLine("| Distance (r) fin de slider -> note suivante (1/2 ou 1/4) | " + Q(t.SliderExitDistR, "0.0") + " |");
                sb.AppendLine("| Changements de SV par map | " + Q(t.SvChanges, "0") + " |");
                sb.AppendLine();
                sb.AppendLine("**Cellules rythmiques par temps (grille 1/4, x=cercle, s=tete de slider, -=corps de slider)** : " + Share(t.Cells, 16));
                sb.AppendLine();
                sb.AppendLine("**Mesures 4/4 les plus frequentes** :");
                sb.AppendLine();
                double bt = t.Bars.Values.Sum();
                foreach (var kv in t.Bars.OrderByDescending(kv => kv.Value).Take(20)) sb.AppendLine("- `" + kv.Key + "` " + (100.0 * kv.Value / bt).ToString("0.00", CultureInfo.InvariantCulture) + "%");
                sb.AppendLine();
            }
            return sb.ToString();
        }
        static string P(int v, double tot) { return (100.0 * v / tot).ToString("0", CultureInfo.InvariantCulture) + "%"; }
    }

    public static class Batch
    {
        public static string Run(string[] files, string csvOut, string reportOut)
        {
            var agg = new Aggregate();
            var csv = new StringBuilder();
            csv.AppendLine("File;Artist;Title;Creator;Version;Style;Bpm;AR;CS;OD;Objects;Nps;PeakNps;SliderShare;StreamNotePct;LongestStream;Bursts;Streams;LongStreams;DeathStreams;StreamDistR;StreamDS;StreamLinear;StreamCurved;StreamZigzag;StreamStacked;StreamSpaced;JumpNotePct;JumpDistR;JumpDS;JumpVel;MaxJump;CrossScreen;LongestJumpChain;AngBack;AngTri;AngSq;AngWide;AngLin;Kick;Buzz;Repeat;SvChanges;AvgCombo;NcDownbeat;TechSnapPct;Snap14;Snap12;Snap11");
            int ok = 0, skipped = 0, errors = 0;
            Func<double, string> f = v => double.IsNaN(v) ? "" : v.ToString("0.###", CultureInfo.InvariantCulture);
            foreach (var path in files)
            {
                try
                {
                    var bm = OsuParser.Parse(path);
                    if (bm.Mode != 0 || bm.Objects.Count < 50 || bm.Timing.Count(t => t.Uninherited) == 0) { skipped++; continue; }
                    var s = Analyzer.Analyze(bm, agg);
                    ok++;
                    Func<string, string> c = x => (x ?? "").Replace(";", ",");
                    csv.AppendLine(string.Join(";", new string[] {
                        c(Path.GetFileName(Path.GetDirectoryName(path)) + "\\" + Path.GetFileName(path)), c(s.Artist), c(s.Title), c(s.Creator), c(s.Version), s.Style, f(s.Bpm), f(s.AR), f(s.CS), f(s.OD), s.Objects.ToString(), f(s.Nps), f(s.PeakNps), f(s.SliderShare), f(s.StreamNotePct), s.LongestStream.ToString(), s.Bursts.ToString(), s.Streams.ToString(), s.LongStreams.ToString(), s.DeathStreams.ToString(), f(s.StreamDistR), f(s.StreamDS), s.StreamLinear.ToString(), s.StreamCurved.ToString(), s.StreamZigzag.ToString(), s.StreamStacked.ToString(), s.StreamSpaced.ToString(), f(s.JumpNotePct), f(s.JumpDistR), f(s.JumpDS), f(s.JumpVel), f(s.MaxJump), s.CrossScreen.ToString(), s.LongestJumpChain.ToString(), s.JumpAngles[0].ToString(), s.JumpAngles[1].ToString(), s.JumpAngles[2].ToString(), s.JumpAngles[3].ToString(), s.JumpAngles[4].ToString(), s.Kick.ToString(), s.Buzz.ToString(), s.Repeat.ToString(), s.SvChanges.ToString(), f(s.AvgCombo), f(s.NcDownbeat), f(s.TechSnapPct), f(s.SnapShare["1/4"]), f(s.SnapShare["1/2"]), f(s.SnapShare["1/1"]) }));
                }
                catch (Exception) { errors++; }
            }
            if (csvOut != null) File.WriteAllText(csvOut, csv.ToString(), new UTF8Encoding(true));
            if (reportOut != null) File.WriteAllText(reportOut, agg.Report(), new UTF8Encoding(false));
            return "analysees=" + ok + " ignorees(non-std/courtes)=" + skipped + " erreurs=" + errors;
        }
    }
}

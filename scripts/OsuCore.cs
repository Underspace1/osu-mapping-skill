// OsuCore.cs - parseur .osu, trajectoires de sliders, ecriture .osu
// C# 5 (compatible Add-Type de Windows PowerShell 5.1). Aucune dependance.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OsuMapping
{
    public struct Vec
    {
        public double X, Y;
        public Vec(double x, double y) { X = x; Y = y; }
        public static Vec operator +(Vec a, Vec b) { return new Vec(a.X + b.X, a.Y + b.Y); }
        public static Vec operator -(Vec a, Vec b) { return new Vec(a.X - b.X, a.Y - b.Y); }
        public static Vec operator *(Vec a, double k) { return new Vec(a.X * k, a.Y * k); }
        public double Len { get { return Math.Sqrt(X * X + Y * Y); } }
        public Vec Norm() { double l = Len; return l < 1e-9 ? new Vec(0, 0) : new Vec(X / l, Y / l); }
        public static double Dot(Vec a, Vec b) { return a.X * b.X + a.Y * b.Y; }
        public static double Cross(Vec a, Vec b) { return a.X * b.Y - a.Y * b.X; }
        public Vec Rot(double rad) { double c = Math.Cos(rad), s = Math.Sin(rad); return new Vec(X * c - Y * s, X * s + Y * c); }
        public override string ToString() { return string.Format(CultureInfo.InvariantCulture, "({0:0.#},{1:0.#})", X, Y); }
    }

    public class TimingPoint
    {
        public double Time, BeatLength;
        public int Meter = 4, SampleSet = 0, SampleIndex = 0, Volume = 100, Effects = 0;
        public bool Uninherited = true;
        public double Bpm { get { return 60000.0 / BeatLength; } }
        public double SvMultiplier { get { return Uninherited ? 1.0 : Math.Max(0.1, Math.Min(10.0, -100.0 / BeatLength)); } }
    }

    public class HitObject
    {
        public double X, Y, Time;
        public int Type, HitSound;
        public string Extras = "";
        public bool IsCircle { get { return (Type & 1) != 0; } }
        public bool IsSlider { get { return (Type & 2) != 0; } }
        public bool IsSpinner { get { return (Type & 8) != 0; } }
        public bool NewCombo { get { return (Type & 4) != 0; } }
        public char CurveType = 'B';
        public List<Vec> ControlPoints = new List<Vec>(); // sans le point de depart
        public int Slides = 1;
        public double Length;
        public double EndTime;
        public Vec EndPos;
        public double BeatLength = 500, SvMult = 1.0;
        public List<Vec> Path; // trajectoire echantillonnee
        public Vec Pos { get { return new Vec(X, Y); } }
        public double SpanDuration { get { return Slides > 0 ? (EndTime - Time) / Slides : 0; } }
    }

    public class Beatmap
    {
        public string FilePath = "";
        public Dictionary<string, string> General = new Dictionary<string, string>();
        public Dictionary<string, string> Metadata = new Dictionary<string, string>();
        public Dictionary<string, string> Difficulty = new Dictionary<string, string>();
        public List<string> EventsRaw = new List<string>();
        public List<TimingPoint> Timing = new List<TimingPoint>();
        public List<HitObject> Objects = new List<HitObject>();
        public int Mode;
        public double HP = 5, CS = 4, OD = 5, AR = 5, SliderMultiplier = 1.4, SliderTickRate = 1;

        public string Meta(string k) { string v; return Metadata.TryGetValue(k, out v) ? v : ""; }
        public double Radius { get { return 54.4 - 4.48 * CS; } }

        public TimingPoint RedAt(double t)
        {
            TimingPoint best = null;
            foreach (var tp in Timing) { if (!tp.Uninherited) continue; if (best == null) best = tp; if (tp.Time <= t + 0.001) best = tp; else break; }
            return best;
        }
        public double SvAt(double t)
        {
            // le dernier point (rouge ou vert) avant t ; un point rouge remet le SV a 1
            double sv = 1.0; TimingPoint red = null;
            foreach (var tp in Timing)
            {
                if (tp.Time > t + 0.001) break;
                if (tp.Uninherited) { red = tp; sv = 1.0; } else sv = tp.SvMultiplier;
            }
            return sv;
        }
        public double MainBpm()
        {
            var reds = Timing.Where(t => t.Uninherited).ToList();
            if (reds.Count == 0) return 0;
            double end = Objects.Count > 0 ? Objects[Objects.Count - 1].Time : reds[reds.Count - 1].Time;
            var dur = new Dictionary<double, double>();
            for (int i = 0; i < reds.Count; i++)
            {
                double s = reds[i].Time, e = i + 1 < reds.Count ? reds[i + 1].Time : end;
                double bpm = Math.Round(reds[i].Bpm, 1);
                double d = Math.Max(0, e - s);
                if (!dur.ContainsKey(bpm)) dur[bpm] = 0; dur[bpm] += d;
            }
            return dur.OrderByDescending(kv => kv.Value).First().Key;
        }
    }

    public static class Num
    {
        public static double D(string s) { double v; return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; }
        public static int I(string s) { double v; return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? (int)v : 0; }
        public static string F(double v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
        public static string F(double v, string fmt) { return v.ToString(fmt, CultureInfo.InvariantCulture); }
    }

    public static class SliderPath
    {
        static List<Vec> Bezier(List<Vec> pts)
        {
            var res = new List<Vec>();
            if (pts.Count == 1) { res.Add(pts[0]); return res; }
            double approx = 0; for (int i = 1; i < pts.Count; i++) approx += (pts[i] - pts[i - 1]).Len;
            int steps = Math.Max(8, Math.Min(400, (int)(approx / 2)));
            var tmp = new Vec[pts.Count];
            for (int s = 0; s <= steps; s++)
            {
                double t = (double)s / steps;
                for (int i = 0; i < pts.Count; i++) tmp[i] = pts[i];
                for (int k = pts.Count - 1; k > 0; k--)
                    for (int i = 0; i < k; i++) tmp[i] = tmp[i] * (1 - t) + tmp[i + 1] * t;
                res.Add(tmp[0]);
            }
            return res;
        }

        static List<Vec> Arc(Vec a, Vec b, Vec c)
        {
            double d = 2 * (a.X * (b.Y - c.Y) + b.X * (c.Y - a.Y) + c.X * (a.Y - b.Y));
            if (Math.Abs(d) < 1e-3) return null;
            double aSq = a.X * a.X + a.Y * a.Y, bSq = b.X * b.X + b.Y * b.Y, cSq = c.X * c.X + c.Y * c.Y;
            var center = new Vec((aSq * (b.Y - c.Y) + bSq * (c.Y - a.Y) + cSq * (a.Y - b.Y)) / d,
                                 (aSq * (c.X - b.X) + bSq * (a.X - c.X) + cSq * (b.X - a.X)) / d);
            double r = (a - center).Len;
            if (r > 10000) return null;
            double ta = Math.Atan2(a.Y - center.Y, a.X - center.X);
            double tb = Math.Atan2(b.Y - center.Y, b.X - center.X);
            double tc = Math.Atan2(c.Y - center.Y, c.X - center.X);
            Func<double, double> m = x => { x %= 2 * Math.PI; return x < 0 ? x + 2 * Math.PI : x; };
            double dEnd = m(tc - ta), dMid = m(tb - ta);
            double span = dMid < dEnd ? dEnd : -(2 * Math.PI - dEnd);
            int steps = Math.Max(8, (int)(Math.Abs(span) * r / 2));
            var res = new List<Vec>();
            for (int i = 0; i <= steps; i++)
            {
                double t = ta + span * i / steps;
                res.Add(new Vec(center.X + r * Math.Cos(t), center.Y + r * Math.Sin(t)));
            }
            return res;
        }

        public static List<Vec> RawPath(char type, Vec start, List<Vec> cps)
        {
            var all = new List<Vec> { start }; all.AddRange(cps);
            if (type == 'L')
            {
                return new List<Vec>(all);
            }
            if (type == 'P' && all.Count == 3)
            {
                var arc = Arc(all[0], all[1], all[2]);
                if (arc != null) return arc;
            }
            // Bezier (et Catmull approxime en Bezier) : segments separes par les points doubles (ancres rouges)
            var res = new List<Vec>();
            var seg = new List<Vec>();
            for (int i = 0; i < all.Count; i++)
            {
                seg.Add(all[i]);
                bool split = i + 1 < all.Count && (all[i + 1] - all[i]).Len < 0.01;
                if (split || i == all.Count - 1)
                {
                    if (seg.Count >= 1) { var b = Bezier(seg); if (res.Count > 0 && b.Count > 0) b.RemoveAt(0); res.AddRange(b); }
                    seg = new List<Vec>();
                    if (split) i++; // le point double commence le segment suivant
                    if (split) seg.Add(all[i]);
                }
            }
            return res;
        }

        public static double PathLength(List<Vec> p)
        {
            double l = 0; for (int i = 1; i < p.Count; i++) l += (p[i] - p[i - 1]).Len; return l;
        }

        public static List<Vec> Truncate(List<Vec> raw, double length)
        {
            var res = new List<Vec>();
            if (raw.Count == 0) return res;
            res.Add(raw[0]);
            double acc = 0;
            for (int i = 1; i < raw.Count; i++)
            {
                double seg = (raw[i] - raw[i - 1]).Len;
                if (acc + seg >= length)
                {
                    double t = seg < 1e-9 ? 0 : (length - acc) / seg;
                    res.Add(raw[i - 1] + (raw[i] - raw[i - 1]) * t);
                    return res;
                }
                acc += seg; res.Add(raw[i]);
            }
            // trajectoire trop courte : prolongement lineaire dans la derniere direction
            if (raw.Count >= 2 && length > acc)
            {
                var dir = (raw[raw.Count - 1] - raw[raw.Count - 2]).Norm();
                res.Add(raw[raw.Count - 1] + dir * (length - acc));
            }
            return res;
        }

        public static Vec PointAt(List<Vec> path, double dist)
        {
            double acc = 0;
            for (int i = 1; i < path.Count; i++)
            {
                double seg = (path[i] - path[i - 1]).Len;
                if (acc + seg >= dist) { double t = seg < 1e-9 ? 0 : (dist - acc) / seg; return path[i - 1] + (path[i] - path[i - 1]) * t; }
                acc += seg;
            }
            return path[path.Count - 1];
        }
    }

    public static class OsuParser
    {
        public static Beatmap Parse(string path) { return ParseLines(File.ReadAllLines(path), path); }

        public static Beatmap ParseLines(string[] lines, string path)
        {
            var bm = new Beatmap(); bm.FilePath = path ?? "";
            string section = "";
            bool hasAR = false;
            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("//")) continue;
                if (line.StartsWith("[") && line.EndsWith("]")) { section = line.Substring(1, line.Length - 2); continue; }
                if (section == "General" || section == "Metadata" || section == "Difficulty")
                {
                    int c = line.IndexOf(':'); if (c < 0) continue;
                    string k = line.Substring(0, c).Trim(), v = line.Substring(c + 1).Trim();
                    if (section == "General") bm.General[k] = v;
                    else if (section == "Metadata") bm.Metadata[k] = v;
                    else
                    {
                        bm.Difficulty[k] = v;
                        switch (k)
                        {
                            case "HPDrainRate": bm.HP = Num.D(v); break;
                            case "CircleSize": bm.CS = Num.D(v); break;
                            case "OverallDifficulty": bm.OD = Num.D(v); break;
                            case "ApproachRate": bm.AR = Num.D(v); hasAR = true; break;
                            case "SliderMultiplier": bm.SliderMultiplier = Num.D(v); break;
                            case "SliderTickRate": bm.SliderTickRate = Num.D(v); break;
                        }
                    }
                }
                else if (section == "Events") bm.EventsRaw.Add(rawLine);
                else if (section == "TimingPoints")
                {
                    var p = line.Split(',');
                    if (p.Length < 2) continue;
                    var tp = new TimingPoint();
                    tp.Time = Num.D(p[0]); tp.BeatLength = Num.D(p[1]);
                    if (p.Length > 2) tp.Meter = Math.Max(1, Num.I(p[2]));
                    if (p.Length > 3) tp.SampleSet = Num.I(p[3]);
                    if (p.Length > 4) tp.SampleIndex = Num.I(p[4]);
                    if (p.Length > 5) tp.Volume = Num.I(p[5]);
                    tp.Uninherited = p.Length > 6 ? Num.I(p[6]) == 1 : tp.BeatLength > 0;
                    if (p.Length > 7) tp.Effects = Num.I(p[7]);
                    if (tp.Uninherited && tp.BeatLength <= 0) continue;
                    bm.Timing.Add(tp);
                }
                else if (section == "HitObjects")
                {
                    var p = line.Split(',');
                    if (p.Length < 4) continue;
                    var h = new HitObject();
                    h.X = Num.D(p[0]); h.Y = Num.D(p[1]); h.Time = Num.D(p[2]); h.Type = Num.I(p[3]);
                    if (p.Length > 4) h.HitSound = Num.I(p[4]);
                    h.EndTime = h.Time; h.EndPos = h.Pos;
                    if (h.IsSlider && p.Length >= 8)
                    {
                        var cp = p[5].Split('|');
                        h.CurveType = cp[0].Length > 0 ? cp[0][0] : 'B';
                        for (int i = 1; i < cp.Length; i++)
                        {
                            var xy = cp[i].Split(':');
                            if (xy.Length == 2) h.ControlPoints.Add(new Vec(Num.D(xy[0]), Num.D(xy[1])));
                        }
                        h.Slides = Math.Max(1, Num.I(p[6]));
                        h.Length = Num.D(p[7]);
                        h.Extras = string.Join(",", p.Skip(8).ToArray());
                    }
                    else if (h.IsSpinner && p.Length >= 6) { h.EndTime = Num.D(p[5]); h.Extras = string.Join(",", p.Skip(6).ToArray()); }
                    else h.Extras = string.Join(",", p.Skip(5).ToArray());
                    bm.Objects.Add(h);
                }
            }
            string mode; bm.Mode = bm.General.TryGetValue("Mode", out mode) ? Num.I(mode) : 0;
            if (!hasAR) bm.AR = bm.OD;
            // tri stable : a temps egal, le point rouge avant le vert (sinon le SV d'un vert pose sur un rouge est perdu)
            var ordTp = bm.Timing.Select((tp, ix) => new { tp, ix }).OrderBy(x => x.tp.Time).ThenBy(x => x.tp.Uninherited ? 0 : 1).ThenBy(x => x.ix).Select(x => x.tp).ToList();
            bm.Timing.Clear(); bm.Timing.AddRange(ordTp);
            bm.Objects.Sort((a, b) => a.Time.CompareTo(b.Time));
            ComputeSliders(bm);
            return bm;
        }

        public static void ComputeSliders(Beatmap bm)
        {
            foreach (var h in bm.Objects)
            {
                var red = bm.RedAt(h.Time);
                h.BeatLength = red != null ? red.BeatLength : 500;
                h.SvMult = bm.SvAt(h.Time);
                if (!h.IsSlider) { if (h.EndTime < h.Time) h.EndTime = h.Time; if (!h.IsSpinner) h.EndPos = h.Pos; continue; }
                if (h.Length <= 0 || h.ControlPoints.Count == 0) { h.EndTime = h.Time; continue; }
                var raw = SliderPath.RawPath(h.CurveType, h.Pos, h.ControlPoints);
                h.Path = SliderPath.Truncate(raw, h.Length);
                double pxPerBeat = bm.SliderMultiplier * 100 * h.SvMult;
                double span = h.Length / pxPerBeat * h.BeatLength;
                h.EndTime = h.Time + span * h.Slides;
                h.EndPos = (h.Slides % 2 == 1) ? h.Path[h.Path.Count - 1] : h.Pos;
            }
        }
    }

    public static class OsuWriter
    {
        public static string Write(Beatmap bm)
        {
            var sb = new StringBuilder();
            var ci = CultureInfo.InvariantCulture;
            sb.Append("osu file format v14\r\n\r\n[General]\r\n");
            foreach (var kv in bm.General) sb.Append(kv.Key + ": " + kv.Value + "\r\n");
            sb.Append("\r\n[Editor]\r\nDistanceSpacing: 1\r\nBeatDivisor: 4\r\nGridSize: 8\r\nTimelineZoom: 1.5\r\n");
            sb.Append("\r\n[Metadata]\r\n");
            foreach (var kv in bm.Metadata) sb.Append(kv.Key + ":" + kv.Value + "\r\n");
            sb.Append("\r\n[Difficulty]\r\n");
            sb.Append("HPDrainRate:" + Num.F(bm.HP) + "\r\nCircleSize:" + Num.F(bm.CS) + "\r\nOverallDifficulty:" + Num.F(bm.OD) +
                      "\r\nApproachRate:" + Num.F(bm.AR) + "\r\nSliderMultiplier:" + Num.F(bm.SliderMultiplier) + "\r\nSliderTickRate:" + Num.F(bm.SliderTickRate) + "\r\n");
            sb.Append("\r\n[Events]\r\n//Background and Video events\r\n");
            foreach (var e in bm.EventsRaw) if (!e.StartsWith("//")) sb.Append(e + "\r\n");
            sb.Append("//Break Periods\r\n//Storyboard Layer 0 (Background)\r\n//Storyboard Layer 1 (Fail)\r\n//Storyboard Layer 2 (Pass)\r\n//Storyboard Layer 3 (Foreground)\r\n//Storyboard Layer 4 (Overlay)\r\n//Storyboard Sound Samples\r\n");
            sb.Append("\r\n[TimingPoints]\r\n");
            foreach (var tp in bm.Timing)
                sb.Append(string.Format(ci, "{0},{1},{2},{3},{4},{5},{6},{7}\r\n", Math.Round(tp.Time), tp.BeatLength.ToString("R", ci), tp.Meter, tp.SampleSet, tp.SampleIndex, tp.Volume, tp.Uninherited ? 1 : 0, tp.Effects));
            sb.Append("\r\n\r\n[HitObjects]\r\n");
            foreach (var h in bm.Objects)
            {
                int x = (int)Math.Round(h.X), y = (int)Math.Round(h.Y), t = (int)Math.Round(h.Time);
                if (h.IsSlider)
                {
                    var pts = string.Join("|", h.ControlPoints.Select(v => ((int)Math.Round(v.X)).ToString(ci) + ":" + ((int)Math.Round(v.Y)).ToString(ci)).ToArray());
                    string extras = string.IsNullOrEmpty(h.Extras) ? "0:0|0:0,0:0:0:0:" : h.Extras;
                    if (extras == "0:0|0:0,0:0:0:0:")
                    {
                        var hs = new List<string>(); var ss = new List<string>();
                        for (int i = 0; i <= h.Slides; i++) { hs.Add("0"); ss.Add("0:0"); }
                        extras = string.Join("|", hs.ToArray()) + "," + string.Join("|", ss.ToArray()) + ",0:0:0:0:";
                    }
                    sb.Append(string.Format(ci, "{0},{1},{2},{3},{4},{5}|{6},{7},{8},{9}\r\n", x, y, t, h.Type, h.HitSound, h.CurveType, pts, h.Slides, Num.F(h.Length, "0.##"), extras));
                }
                else if (h.IsSpinner)
                    sb.Append(string.Format(ci, "256,192,{0},{1},{2},{3},0:0:0:0:\r\n", t, h.Type, h.HitSound, (int)Math.Round(h.EndTime)));
                else
                    sb.Append(string.Format(ci, "{0},{1},{2},{3},{4},0:0:0:0:\r\n", x, y, t, h.Type, h.HitSound));
            }
            return sb.ToString();
        }
    }
}

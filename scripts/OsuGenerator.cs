// OsuGenerator.cs - transforme un plan JSON (sections, rythmes, patterns) en fichier .osu jouable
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
    static class J
    {
        public static object Get(IDictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) ? v : null; }
        public static double D(IDictionary<string, object> d, string k, double def) { var v = Get(d, k); if (v == null) return def; try { return Convert.ToDouble(v, CultureInfo.InvariantCulture); } catch { return def; } }
        public static string S(IDictionary<string, object> d, string k, string def) { var v = Get(d, k); return v == null ? def : Convert.ToString(v, CultureInfo.InvariantCulture); }
        public static bool B(IDictionary<string, object> d, string k, bool def) { var v = Get(d, k); if (v == null) return def; if (v is bool) return (bool)v; return S(d, k, "").ToLower() == "true"; }
        public static IDictionary<string, object> O(IDictionary<string, object> d, string k) { return Get(d, k) as IDictionary<string, object>; }
        public static List<object> A(IDictionary<string, object> d, string k) { var v = Get(d, k); if (v is object[]) return ((object[])v).ToList(); if (v is ArrayList) return ((ArrayList)v).Cast<object>().ToList(); return null; }
        public static Dictionary<string, object> Merge(IDictionary<string, object> a, IDictionary<string, object> b)
        {
            var r = new Dictionary<string, object>();
            if (a != null) foreach (var kv in a) r[kv.Key] = kv.Value;
            if (b != null) foreach (var kv in b) r[kv.Key] = kv.Value;
            return r;
        }
    }

    public class Planned
    {
        public double Time, Duration; public int Slides = 1; public char Kind; // c circle, o slider, s spinner
        public bool ForceNc; public double BeatLength; public double BeatInMeasure; public int Meter = 4;
        public int Section; public int RunIndex = -1, RunLen = 0; public double GapBeats = 99;
        public double RefLength = -1; public HitObject RefObj;
    }

    public class Generator
    {
        Random rng;
        Beatmap reference;
        List<TimingPoint> reds = new List<TimingPoint>();
        public List<string> Log = new List<string>(); public Beatmap Last; public string LastPath;
        const double MinX = 8, MaxX = 504, MinY = 8, MaxY = 376;

        // etat du curseur geometrique
        Vec pos = new Vec(256, 192); double heading = 0; int turnSign = 1; int sectionJumpIndex = 0;
        int runCounter = 0; List<Vec> recent = new List<Vec>(); double radius = 36; int clashSkip = 1; double clashDist = 1.3;

        static bool Inside(Vec p) { return p.X >= MinX && p.X <= MaxX && p.Y >= MinY && p.Y <= MaxY; }
        double Rand(double a, double b) { return a + rng.NextDouble() * (b - a); }
        static double Rad(double deg) { return deg * Math.PI / 180; }

        public double MeasureStart(double m)
        {
            // meme decoupage que "inspect" : chaque point rouge redemarre les mesures
            int idx = 0; int target = (int)Math.Floor(m); double frac = m - target;
            for (int i = 0; i < reds.Count; i++)
            {
                var r = reds[i]; double ml = r.BeatLength * r.Meter;
                double segEnd = i + 1 < reds.Count ? reds[i + 1].Time : double.MaxValue;
                for (double ms = r.Time; ms < segEnd - 1; ms += ml)
                {
                    if (idx == target) return ms + frac * ml;
                    idx++;
                }
            }
            return reds[0].Time + m * reds[0].BeatLength * reds[0].Meter;
        }        TimingPoint RedAt(double t) { TimingPoint b = reds[0]; foreach (var r in reds) if (r.Time <= t + 1) b = r; return b; }

        public string Generate(string specJson, string specDir)
        {
            var js = new JavaScriptSerializer(); js.MaxJsonLength = int.MaxValue;
            var spec = (IDictionary<string, object>)js.DeserializeObject(specJson);
            rng = new Random((int)J.D(spec, "seed", 1));
            var bm = new Beatmap();
            string refPath = J.S(spec, "reference", null);
            if (!string.IsNullOrEmpty(refPath)) { reference = OsuParser.Parse(refPath); Log.Add("reference : " + Path.GetFileName(refPath) + " (" + reference.Objects.Count + " objets)"); }

            // ---- timing ----
            var timing = J.A(spec, "timing");
            if (timing != null)
            {
                foreach (IDictionary<string, object> t in timing)
                {
                    var tp = new TimingPoint(); tp.Time = J.D(t, "time", 0); tp.BeatLength = 60000.0 / J.D(t, "bpm", 120); tp.Meter = (int)J.D(t, "meter", 4); tp.Uninherited = true; tp.SampleSet = 2; tp.Volume = 70;
                    reds.Add(tp);
                }
            }
            else if (reference != null) reds = reference.Timing.Where(t => t.Uninherited).Select(t => new TimingPoint { Time = t.Time, BeatLength = t.BeatLength, Meter = t.Meter, SampleSet = t.SampleSet, SampleIndex = t.SampleIndex, Volume = t.Volume, Uninherited = true }).ToList();
            if (reds.Count == 0) throw new Exception("Pas de timing : donner 'timing' ou 'reference'.");

            // ---- style (profil d'une map ou d'un mappeur) : sert de base, le plan reste prioritaire ----
            IDictionary<string, object> style = null;
            string stylePath = J.S(spec, "style", null);
            if (!string.IsNullOrEmpty(stylePath)) { style = (IDictionary<string, object>)js.DeserializeObject(File.ReadAllText(stylePath)); Log.Add("style : " + J.S(style, "label", stylePath)); }
            // ---- difficulte / meta ----
            var diff = J.Merge(style != null ? J.O(style, "difficulty") : null, J.O(spec, "difficulty"));
            bm.HP = J.D(diff, "HP", 5); bm.CS = J.D(diff, "CS", 4); bm.OD = J.D(diff, "OD", 8); bm.AR = J.D(diff, "AR", 9);
            bm.SliderMultiplier = J.D(diff, "SM", 1.6); bm.SliderTickRate = J.D(diff, "tickRate", 1);
            var meta = J.O(spec, "metadata");
            Func<string, string, string> M = (k, def) => { var v = J.S(meta, k, null); if (v != null) return v; if (reference != null && reference.Meta(k) != "") return reference.Meta(k); return def; };
            bm.Metadata["Title"] = M("Title", "Untitled"); bm.Metadata["TitleUnicode"] = M("TitleUnicode", bm.Metadata["Title"]);
            bm.Metadata["Artist"] = M("Artist", "Unknown"); bm.Metadata["ArtistUnicode"] = M("ArtistUnicode", bm.Metadata["Artist"]);
            bm.Metadata["Creator"] = J.S(meta, "Creator", "Claude"); bm.Metadata["Version"] = J.S(meta, "Version", "Generated");
            bm.Metadata["Source"] = M("Source", ""); bm.Metadata["Tags"] = J.S(meta, "Tags", "generated osu-mapping-skill");
            bm.Metadata["BeatmapID"] = "0"; bm.Metadata["BeatmapSetID"] = "-1";
            string audio = J.S(spec, "audio", null);
            if (audio == null && reference != null) { string a; reference.General.TryGetValue("AudioFilename", out a); audio = a; }
            bm.General["AudioFilename"] = audio ?? "audio.mp3";
            bm.General["AudioLeadIn"] = "0";
            string prev = "-1"; if (reference != null) reference.General.TryGetValue("PreviewTime", out prev);
            bm.General["PreviewTime"] = J.S(spec, "previewTime", prev ?? "-1");
            bm.General["Countdown"] = "0"; bm.General["SampleSet"] = J.S(spec, "sampleSet", "Soft");
            bm.General["StackLeniency"] = J.S(spec, "stackLeniency", "0.7"); bm.General["Mode"] = "0";
            bm.General["LetterboxInBreaks"] = "0"; bm.General["WidescreenStoryboard"] = "0";
            string bgPath = J.S(spec, "background", null);
            if (!string.IsNullOrEmpty(bgPath) && File.Exists(bgPath)) bm.EventsRaw.Add("0,0,\"" + Path.GetFileName(bgPath) + "\",0,0");
            else if (reference != null) foreach (var e in reference.EventsRaw) if (e.Trim().StartsWith("0,0,")) { bm.EventsRaw.Add(e.Trim()); break; }

            // ---- sections -> objets planifies ----
            var defaults = J.Merge(style != null ? J.O(style, "defaults") : null, J.O(spec, "defaults"));
            double spacingScale = J.D(spec, "spacingScale", 1.0);
            var sections = J.A(spec, "sections");
            var secParams = new List<Dictionary<string, object>>();
            var planned = new List<Planned>();
            var greens = new List<TimingPoint>();
            for (int si = 0; si < sections.Count; si++)
            {
                var sec = J.Merge(defaults, (IDictionary<string, object>)sections[si]);
                if (Math.Abs(spacingScale - 1) > 1e-6)
                {
                    double rr0 = 54.4 - 4.48 * bm.CS;
                    if (J.Get(sec, "ds") != null) { sec["ds"] = J.D(sec, "ds", 1) * spacingScale; if (J.Get(sec, "dsEnd") != null) sec["dsEnd"] = J.D(sec, "dsEnd", 1) * spacingScale; }
                    else
                    {
                        double js0 = J.D(sec, "jumpSpacing", 4 * rr0);
                        sec["jumpSpacingEnd"] = Math.Min(400, J.D(sec, "jumpSpacingEnd", js0) * spacingScale);
                        sec["jumpSpacing"] = Math.Min(400, js0 * spacingScale);
                        double ss0 = J.D(sec, "streamSpacing", 2 * rr0 * 0.55);
                        double sScale = Math.Sqrt(spacingScale); // les streams suivent plus doucement
                        if (J.Get(sec, "streamSpacingEnd") != null) sec["streamSpacingEnd"] = J.D(sec, "streamSpacingEnd", ss0) * sScale;
                        if (J.Get(sec, "burstSpacing") != null) sec["burstSpacing"] = J.D(sec, "burstSpacing", ss0) * sScale;
                        sec["streamSpacing"] = ss0 * sScale;
                    }
                }
                secParams.Add(sec);
                double start = J.Get(sec, "startMs") != null ? J.D(sec, "startMs", 0) : MeasureStart(J.D(sec, "measure", 0));
                double end;
                if (J.Get(sec, "endMs") != null) end = J.D(sec, "endMs", 0);
                else if (J.Get(sec, "measures") != null) end = MeasureStart(MeasureIndexAt(start) + J.D(sec, "measures", 4));
                else if (si + 1 < sections.Count) { var nx = (IDictionary<string, object>)sections[si + 1]; end = J.Get(nx, "startMs") != null ? J.D(nx, "startMs", 0) : MeasureStart(J.D(nx, "measure", 0)); }
                else end = start + 8 * reds[0].BeatLength * 4;
                sec["_start"] = start; sec["_end"] = end;

                var red = RedAt(start);
                var g = new TimingPoint(); g.Time = start; double sv = J.D(sec, "sv", 1.0); g.BeatLength = -100.0 / sv; g.Meter = red.Meter; g.Uninherited = false;
                g.SampleSet = (int)J.D(sec, "sampleSet", 0); g.Volume = (int)J.D(sec, "volume", 70); g.Effects = J.B(sec, "kiai", false) ? 1 : 0;
                if (J.S(sec, "kiai", "") == "reference" && reference != null)
                {
                    // kiai recopie de la reference : un point vert a chaque bascule de kiai dans la section
                    bool on0 = false; foreach (var rt in reference.Timing) { if (rt.Time > start + 1) break; on0 = (rt.Effects & 1) != 0; }
                    g.Effects = on0 ? 1 : 0; bool cur = on0;
                    foreach (var rt in reference.Timing)
                    {
                        if (rt.Time <= start + 1 || rt.Time >= end - 1) continue;
                        bool on = (rt.Effects & 1) != 0; if (on == cur) continue; cur = on;
                        var k2 = new TimingPoint(); k2.Time = rt.Time; k2.BeatLength = g.BeatLength; k2.Meter = g.Meter; k2.Uninherited = false; k2.SampleSet = g.SampleSet; k2.Volume = g.Volume; k2.Effects = on ? 1 : 0;
                        greens.Add(k2);
                    }
                }
                greens.Add(g);
                sec["_green"] = g;

                string rhythmMode = J.S(sec, "rhythm", "");
                if (rhythmMode == "reference")
                {
                    if (reference == null) throw new Exception("rhythm=reference sans 'reference'");
                    string thin = J.S(sec, "referenceFilter", "all"); // all | no-streams | halfs
                    foreach (var o in reference.Objects)
                    {
                        if (o.Time < start - 1 || o.Time >= end - 1) continue;
                        var rr = RedAt(o.Time); double bpos = (o.Time - rr.Time) / rr.BeatLength;
                        double frac = bpos - Math.Floor(bpos + 1e-3);
                        if ((thin == "halfs" || thin == "no-streams") && !(frac < 0.03 || Math.Abs(frac - 0.5) < 0.03 || frac > 0.97)) continue;
                        if (thin == "beats" && !(frac < 0.03 || frac > 0.97)) continue;
                        if (thin == "halfmeasures") { if (!(frac < 0.03 || frac > 0.97)) continue; int bi = (int)Math.Floor(bpos + 0.5); if (bi % 2 != 0) continue; }
                        var p = new Planned(); p.Time = o.Time; p.Section = si; p.RefObj = o;
                        p.Kind = o.IsSpinner ? 's' : o.IsSlider ? 'o' : 'c';
                        p.Duration = o.EndTime - o.Time; p.Slides = o.Slides; p.RefLength = o.Length;
                        string refSl = J.S(sec, "refSliders", "keep");
                        if (p.Kind == 'o' && (refSl == "circles" || refSl == "short-to-circles" && p.Duration / rr.BeatLength <= 0.55)) { p.Kind = 'c'; p.Duration = 0; p.Slides = 1; }
                        planned.Add(p);
                    }
                }
                else
                {
                    var rh = new List<string>();
                    var arr = J.A(sec, "rhythm");
                    if (arr != null) foreach (var x in arr) rh.Add(Convert.ToString(x)); else if (rhythmMode != "") rh.Add(rhythmMode); else rh.Add("x.x.x.x.x.x.x.x.");
                    string full = string.Join("", rh.ToArray()).Replace("|", "").Replace(" ", "");
                    int div = (int)J.D(sec, "divisor", 4);
                    // on deroule la grille, en la repetant, de start a end
                    int tick = 0;
                    while (true)
                    {
                        double t = TickTime(start, tick, div);
                        if (t >= end - 1) break;
                        char ch = full[tick % full.Length];
                        char lc = char.ToLower(ch);
                        if (lc == 'x' || lc == 'o' || lc == 'r' || lc == 'z' || lc == 's')
                        {
                            int len = 0; while (full[(tick + len + 1) % full.Length] == '-' && len < 4 * div * 4) len++;
                            var p = new Planned(); p.Time = t; p.Section = si; p.ForceNc = char.IsUpper(ch);
                            if (lc == 'x' || len == 0) { p.Kind = 'c'; }
                            else
                            {
                                double tEnd = TickTime(start, tick + len, div);
                                p.Duration = tEnd - t;
                                if (lc == 's') p.Kind = 's';
                                else
                                {
                                    p.Kind = 'o';
                                    p.Slides = lc == 'r' ? 2 : lc == 'z' ? Math.Max(2, len) : 1;
                                    if (lc == 'o') { int rep = (int)J.D(sec, "sliderSlides", 1); if (rep > 1 && len % rep == 0) p.Slides = rep; }
                                }
                            }
                            planned.Add(p);
                        }
                        tick++;
                    }
                }
            }
            // fin de section : si la suivante ne commence pas juste apres, on remet un point vert neutre (kiai coupe)
            for (int si = 0; si < secParams.Count; si++)
            {
                double e = (double)secParams[si]["_end"];
                bool contiguous = si + 1 < secParams.Count && Math.Abs((double)secParams[si + 1]["_start"] - e) < 2;
                if (!contiguous)
                {
                    var g0 = (TimingPoint)secParams[si]["_green"];
                    var off = new TimingPoint(); off.Time = e; off.BeatLength = -100; off.Meter = g0.Meter; off.Uninherited = false; off.SampleSet = g0.SampleSet; off.Volume = g0.Volume; off.Effects = 0;
                    greens.Add(off);
                }
            }
            planned = planned.OrderBy(p => p.Time).ToList();
            // dedoublonnage + pas de chevauchement (un objet ne peut pas commencer avant la fin du precedent)
            var clean = new List<Planned>();
            foreach (var p in planned)
            {
                if (clean.Count > 0) { var q = clean[clean.Count - 1]; if (p.Time < q.Time + q.Duration - 2) { Log.Add("objet ignore (chevauchement) a " + Math.Round(p.Time) + " ms"); continue; } }
                clean.Add(p);
            }
            planned = clean;
            foreach (var p in planned)
            {
                var r = RedAt(p.Time); p.BeatLength = r.BeatLength; p.Meter = r.Meter;
                double b = (p.Time - r.Time) / r.BeatLength; p.BeatInMeasure = b - Math.Floor(b / r.Meter + 1e-6) * r.Meter;
                if (Math.Abs(p.BeatInMeasure - r.Meter) < 0.01) p.BeatInMeasure = 0;
            }
            for (int i = 1; i < planned.Count; i++) planned[i].GapBeats = (planned[i].Time - planned[i - 1].Time - planned[i - 1].Duration) / planned[i].BeatLength;
            // runs 1/4 (bursts/streams)
            int run = 0;
            for (int i = 0; i < planned.Count; i++)
            {
                bool cont = i > 0 && planned[i].GapBeats <= 0.27 && planned[i - 1].Kind == 'c' &&
                    (planned[i].Section == planned[i - 1].Section ||
                     (J.B(spec, "continueRuns", false) && planned[i].GapBeats > 0 &&
                      planned[i].Kind != 's' && !J.B(secParams[planned[i].Section], "cutEntry", false)));
                if (!cont) { // fermer le run precedent
                    run = 0;
                }
                if (cont) { if (run == 0) { planned[i - 1].RunIndex = 0; run = 1; } planned[i].RunIndex = run; run++; }
            }
            // longueur des runs
            for (int i = 0; i < planned.Count; i++)
            {
                if (planned[i].RunIndex == 0) { int j = i; while (j + 1 < planned.Count && planned[j + 1].RunIndex == planned[j].RunIndex + 1) j++; for (int k = i; k <= j; k++) planned[k].RunLen = j - i + 1; }
            }

            // ---- placement ----
            bm.Timing.AddRange(reds); bm.Timing.AddRange(greens); bm.Timing.Sort((a, b) => a.Time != b.Time ? a.Time.CompareTo(b.Time) : (b.Uninherited ? 1 : 0) - (a.Uninherited ? 1 : 0));
            int lastSection = -1; double lastNcTime = -1e9; int sinceNc = 0;
            pos = new Vec(Rand(150, 360), Rand(120, 260)); heading = Rad(Rand(0, 360)); radius = bm.Radius;
            // ---- apprentissage par l'exemple : mesures de meme rythme dans la bibliotheque ----
            libMode = J.S(spec, "patterning", "library") == "library" && Library.Load(J.S(spec, "libraryPath", Library.DefaultPath));
            if (libMode)
            {
                libStars = J.D(spec, "libraryStars", StarsFromAr(bm.AR)); libScale = J.D(spec, "spacingScale", 1.0); libSm = bm.SliderMultiplier;
                Library.Exclude = reference != null ? Path.GetFileName(Path.GetDirectoryName(reference.FilePath)) + "/" : null;
                BuildLibGroups(planned);
                Log.Add(string.Format(CultureInfo.InvariantCulture, "placement par l'exemple : bibliotheque de mesures, niveau vise {0:0.0}*", libStars));
            }
            for (int i = 0; i < planned.Count; i++)
            {
                var p = planned[i]; var sec = secParams[p.Section];
                if (p.Section != lastSection) { if (J.Get(sec, "seed") != null && J.Get((IDictionary<string, object>)sections[p.Section], "seed") != null) rng = new Random((int)J.D(sec, "seed", 1)); sectionJumpIndex = 0; turnSign = rng.Next(2) == 0 ? 1 : -1; }
                double svHere = J.D(sec, "sv", 1.0);
                var h = new HitObject(); h.Time = Math.Round(p.Time); h.EndTime = h.Time;
                bool nc = p.ForceNc || i == 0 || p.Section != lastSection && J.B(sec, "ncOnSection", true);
                string ncMode = J.S(sec, "nc", "measure");
                double since = p.Time - lastNcTime;
                if (ncMode == "measure" && p.BeatInMeasure < 0.01 && since > p.BeatLength * 0.6) nc = true;
                if (ncMode == "measure" && since >= p.BeatLength * p.Meter * 1.0 - 1 && p.BeatInMeasure < 0.01) nc = true;
                if (ncMode == "half" && (p.BeatInMeasure < 0.01 || Math.Abs(p.BeatInMeasure - 2) < 0.01) && since > p.BeatLength) nc = true;
                if (ncMode == "pattern" && ((p.BeatInMeasure < 0.01 && since > p.BeatLength) || p.RunIndex == 0 && p.RunLen >= 6)) nc = true;
                if (ncMode == "reference" && p.RefObj != null && p.RefObj.NewCombo) nc = true;
                if (sinceNc >= (int)J.D(sec, "maxCombo", 16) && p.BeatInMeasure % 1 < 0.01) nc = true;
                if (p.Kind == 's') nc = true;
                if (nc) { lastNcTime = p.Time; sinceNc = 0; }
                sinceNc++;
                lastSection = p.Section;

                if (p.Kind == 's')
                {
                    h.Type = 8 | 4; h.X = 256; h.Y = 192; h.EndTime = Math.Round(p.Time + p.Duration);
                    pos = new Vec(256, 192); bm.Objects.Add(h); continue;
                }
                if (libMode && J.S(sec, "patterning", "library") == "library" && libGroupOf.ContainsKey(i) && !libDone.Contains(libGroupOf[i])) { libDone.Add(libGroupOf[i]); PlaceLibGroup(libGroupOf[i], planned, secParams, bm); }
                Vec start;
                if (libHead.ContainsKey(i)) { start = libHead[i]; if ((start - pos).Len > 2) heading = Math.Atan2(start.Y - pos.Y, start.X - pos.X); pos = start; if (ncMode == "library") { nc = libNc[i] || i == 0; if (nc) { lastNcTime = p.Time; sinceNc = 1; } } }
                else start = PlaceNext(p, sec, i == 0, bm);
                if (MotifStarted) { MotifStarted = false; if (ncMode == "motif" && since > p.BeatLength * 0.4) { nc = true; lastNcTime = p.Time; sinceNc = 1; } }
                LastWasSlider = p.Kind == 'o';
                recent.Add(start); if (recent.Count > 10) recent.RemoveAt(0);
                h.X = Math.Round(start.X); h.Y = Math.Round(start.Y);
                h.Type = (p.Kind == 'o' ? 2 : 1) | (nc ? 4 : 0);
                h.HitSound = HitSoundFor(p, sec);
                if (p.Kind == 'o')
                {
                    double svObj = svHere * (libSvRatio.ContainsKey(i) ? libSvRatio[i] : 1.0);
                    if (Math.Abs(svObj - svHere) > 0.01) { extraSv.Add(new[] { h.Time, svObj }); extraSv.Add(new[] { Math.Round(p.Time + p.Duration) + 1, svHere }); }
                    double pxPerBeat = bm.SliderMultiplier * 100 * svObj;
                    double length = (p.Duration / p.Slides) / p.BeatLength * pxPerBeat; // la duree prime : la longueur suit notre SV
                    double maxPx = J.D(sec, "maxSliderPx", 300);
                    if (length > maxPx && J.B(sec, "splitLongSliders", true))
                    {
                        int k = (int)Math.Ceiling(length / maxPx);
                        Log.Add("slider long (" + Math.Round(length) + " px) a " + Math.Round(p.Time) + " ms -> " + (p.Slides * k) + " passages");
                        p.Slides *= k; length /= k;
                    }
                    if (libSlider.ContainsKey(i)) { var ls = libSlider[i]; h.Length = Math.Max(1, Math.Round(length, 2)); h.CurveType = ls.Ct; h.ControlPoints = LibCps(ls, h.Pos, length); }
                    else BuildSlider(h, length, sec, p);
                    h.Slides = p.Slides;
                    // position / cap de sortie
                    var path = SliderPath.Truncate(SliderPath.RawPath(h.CurveType, h.Pos, h.ControlPoints), h.Length);
                    var tail = path[path.Count - 1];
                    if (p.Slides % 2 == 1) { heading = Math.Atan2(tail.Y - path[Math.Max(0, path.Count - 3)].Y, tail.X - path[Math.Max(0, path.Count - 3)].X); pos = tail; }
                    else { var a2 = path.Count > 2 ? path[2] : tail; heading = Math.Atan2(h.Y - a2.Y, h.X - a2.X); pos = h.Pos; }
                    if (p.Slides % 2 == 1) { recent.Add(tail); if (recent.Count > 10) recent.RemoveAt(0); }
                }
                bm.Objects.Add(h);
            }
            // vitesses propres des sliders (style tech) : points verts ajoutes au debut / retablis a la fin
            if (extraSv.Count > 0)
            {
                var ci2 = CultureInfo.InvariantCulture;
                foreach (var ev in extraSv.OrderBy(v => v[0]))
                {
                    double tm = ev[0], sv = ev[1];
                    var same = bm.Timing.FirstOrDefault(tp => !tp.Uninherited && Math.Abs(tp.Time - tm) < 1);
                    if (same != null) { same.BeatLength = -100.0 / sv; continue; }
                    TimingPoint act = null; foreach (var tp in bm.Timing) { if (tp.Time <= tm + 1) act = tp; else break; }
                    var g = new TimingPoint { Time = tm, BeatLength = -100.0 / sv, Meter = act != null ? act.Meter : 4, SampleSet = act != null ? act.SampleSet : 0, SampleIndex = act != null ? act.SampleIndex : 0, Volume = act != null ? act.Volume : 70, Uninherited = false, Effects = act != null ? act.Effects : 0 };
                    bm.Timing.Add(g); bm.Timing.Sort((x, y) => x.Time != y.Time ? x.Time.CompareTo(y.Time) : (y.Uninherited ? 1 : 0) - (x.Uninherited ? 1 : 0));
                }
            }
            OsuParser.ComputeSliders(bm);
            AddBreaks(bm);
            if (libMode) Log.Add(string.Format(CultureInfo.InvariantCulture, "mesures placees depuis la bibliotheque : {0} entieres ({3} enchainees depuis la meme map source), {1} par demi-mesures, {2} en placement de repli", LibMeasures, LibHalves, LibMissed, LibContinued));

            Last = bm;
            if (J.B(spec, "_noWrite", false)) return "";
            // V5: bounded geometry search, without writing intermediate maps.
            var review = Review.Check(bm);
            int attempts = Math.Max(1, Math.Min(12, (int)J.D(spec, "qualityTrials", 1)));
            int initialSeed = (int)J.D(spec, "seed", 1), chosen = initialSeed;
            if (attempts > 1 && review.Cost > 0) {
                double oldStars=StarCalc.Compute(bm).Stars;
                var baseline=bm;
                spec["_noWrite"]=true;
                for(int trial=1;trial<attempts && review.Cost>0;trial++){
                    spec["seed"]=initialSeed+trial;
                    var alt=new Generator();alt.Generate(js.Serialize(spec),specDir);
                    if(!Review.SameRhythm(baseline,alt.Last))continue;
                    var candidate=Review.Check(alt.Last);
                    if(candidate.Errors>review.Errors || candidate.Cost>=review.Cost)continue;
                    if(Math.Abs(StarCalc.Compute(alt.Last).Stars-oldStars)>J.D(spec,"qualityStarTolerance",.12))continue;
                    review=candidate;bm=alt.Last;chosen=initialSeed+trial;
                }
                spec.Remove("_noWrite");spec["seed"]=chosen;Last=bm;
            }
            Log.Add("V5 seed retenu : "+chosen);
            if(review.Errors>0 && J.B(spec,"strictReview",false))throw new Exception(review.Summary());
            // ---- ecriture ----
            string outPath = J.S(spec, "output", null);
            if (string.IsNullOrEmpty(outPath)) outPath = Path.Combine(specDir, Sanitize(bm.Metadata["Artist"] + " - " + bm.Metadata["Title"] + " (" + bm.Metadata["Creator"] + ") [" + bm.Metadata["Version"] + "].osu"));
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            string text = OsuWriter.Write(bm);
            File.WriteAllText(outPath, text, new UTF8Encoding(false)); LastPath = outPath;
            Log.Add("ecrit : " + outPath);
            if (J.B(spec, "osz", false))
            {
                string osz = Path.ChangeExtension(outPath, ".osz");
                if (File.Exists(osz)) File.Delete(osz);
                using (var zip = ZipFile.Open(osz, ZipArchiveMode.Create))
                {
                    zip.CreateEntryFromFile(outPath, Path.GetFileName(outPath));
                    string srcDir = reference != null ? Path.GetDirectoryName(reference.FilePath) : J.S(spec, "audioDir", specDir);
                    string ap = Path.Combine(srcDir, bm.General["AudioFilename"]);
                    if (File.Exists(ap)) zip.CreateEntryFromFile(ap, bm.General["AudioFilename"]); else Log.Add("ATTENTION audio introuvable : " + ap);
                    string bgSpec = J.S(spec, "background", null);
                    if (!string.IsNullOrEmpty(bgSpec) && File.Exists(bgSpec)) zip.CreateEntryFromFile(bgSpec, Path.GetFileName(bgSpec));
                    else foreach (var e in bm.EventsRaw)
                    {
                        var parts = e.Split(','); if (parts.Length < 3) continue;
                        string bg = parts[2].Trim('"'); string bp = Path.Combine(srcDir, bg);
                        if (File.Exists(bp)) zip.CreateEntryFromFile(bp, bg);
                    }
                }
                Log.Add("osz : " + osz);
            }
            var check = OsuParser.ParseLines(text.Split(new[] { "\r\n" }, StringSplitOptions.None), outPath);
            Log.Add(Report.Summary(check)); Log.Add(Review.Check(check).Summary());
            return string.Join("\r\n", Log.ToArray());
        }

        int MeasureIndexAt(double t)
        {
            for (int m = 0; m < 100000; m++) if (MeasureStart(m) > t + 1) return m - 1;
            return 0;
        }
        double TickTime(double start, int tick, int div)
        {
            var r = RedAt(start); return start + tick * r.BeatLength / div;
        }

        int HitSoundFor(Planned p, Dictionary<string, object> sec)
        {
            string hs = J.S(sec, "hitsounds", "auto");
            if (hs == "none") return 0;
            if (hs == "reference" && p.RefObj != null) return p.RefObj.HitSound;
            int s = 0;
            double b = p.BeatInMeasure;
            if (p.Meter == 4 && (Math.Abs(b - 1) < 0.01 || Math.Abs(b - 3) < 0.01)) s |= 8; // clap sur 2 et 4
            if (J.B(sec, "kiai", false) && b < 0.01 && Math.Abs(((p.Time - (double)sec["_start"]) / (p.BeatLength * p.Meter)) % 2) < 0.01) s |= 4; // finish toutes les 2 mesures en kiai
            if (b < 0.01 && Math.Abs(p.Time - (double)sec["_start"]) < 2) s |= 4;
            return s;
        }

        // ------------------------------------------------------------------
        Vec PlaceNext(Planned p, Dictionary<string, object> sec, bool first, Beatmap bm)
        {
            if (first) return pos;
            double beats = p.GapBeats;
            double sv = J.D(sec, "sv", 1.0);
            double pxPerBeat = bm.SliderMultiplier * 100 * sv;
            double r = bm.Radius;
            double step, turnDeg;
            double secProgress = Math.Max(0, Math.Min(1, (p.Time - (double)sec["_start"]) / Math.Max(1, (double)sec["_end"] - (double)sec["_start"])));
            double ds = J.D(sec, "ds", 0);
            bool isRun = p.RunIndex > 0;

            if (ds > 0)
            {
                double dsEnd = J.D(sec, "dsEnd", ds); double dsHere = ds + (dsEnd - ds) * secProgress;
                step = dsHere * pxPerBeat * Math.Min(beats, 2);
                turnDeg = isRun ? turnSign * J.D(sec, "streamTurn", 12) : turnSign * Rand(J.D(sec, "flowMin", 20), J.D(sec, "flowMax", 70));
                if (!isRun)
                {
                    // attraction vers le centre (Normal/Hard : ~25 % de notes pres des bords dans la bibliotheque)
                    var toC = new Vec(256, 192) - pos; double dc = toC.Len;
                    if (dc > 120) { double want = Math.Atan2(toC.Y, toC.X); double diff = Math.Atan2(Math.Sin(want - (heading + Rad(turnDeg))), Math.Cos(want - (heading + Rad(turnDeg)))) * 180 / Math.PI; turnDeg += Math.Max(-60, Math.Min(60, diff * Math.Min(1, (dc - 120) / 100))); }
                }
                if (rng.NextDouble() < 0.2) turnSign = -turnSign;
            }
            else if (isRun)
            {
                clashSkip = 3; clashDist = 1.0;
                bool burst = p.RunLen <= 5;
                double sp = J.D(sec, "streamSpacing", 2.0 * r * 0.55), spEnd = J.D(sec, "streamSpacingEnd", sp);
                double runProg = p.RunLen > 2 ? (double)(p.RunIndex - 1) / (p.RunLen - 2) : 0;
                step = burst ? J.D(sec, "burstSpacing", sp) : sp + (spEnd - sp) * runProg;
                if (p.RunIndex == 1) runCounter++;
                var shapeList = (burst ? J.S(sec, "burstShape", "curved") : J.S(sec, "streamShape", "curved")).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToArray();
                string shape = shapeList[runCounter % shapeList.Length];
                double turn = J.D(sec, "streamTurn", 14);
                int k = p.RunIndex;
                switch (shape)
                {
                    case "linear": turnDeg = 0; break;
                    case "stacked": step = 0; turnDeg = 0; break;
                    case "circle": turnDeg = turnSign * 360.0 / J.D(sec, "streamCircleNotes", 16); break;
                    case "zigzag": { double z = J.D(sec, "zigzagAngle", 100); turnDeg = k == 1 ? turnSign * z / 2 : (k % 2 == 0 ? -1 : 1) * turnSign * z; break; }
                    case "square": turnDeg = (k % (int)J.D(sec, "streamSide", 4) == 0) ? turnSign * 90 : 0; break;
                    case "triangle": turnDeg = (k % (int)J.D(sec, "streamSide", 4) == 0) ? turnSign * 120 : 0; break;
                    case "cut": turnDeg = (k % (int)J.D(sec, "streamSide", 6) == 0) ? (rng.Next(2) == 0 ? 1 : -1) * Rand(70, 140) : 0; break;
                    case "wave": if (k % (int)J.D(sec, "waveLen", 6) == 0) turnSign = -turnSign; turnDeg = turnSign * turn; break;
                    default: if (k % (int)J.D(sec, "waveLen", 10) == 0) turnSign = -turnSign; turnDeg = turnSign * turn; break; // curved
                }
                if (k == 1 && !burst) turnDeg += J.D(sec, "streamEntryTurn", 0) * turnSign;
                // attraction vers le centre pres des bords : evite les streams qui longent la bordure
                double edge = Math.Min(Math.Min(pos.X - MinX, MaxX - pos.X), Math.Min(pos.Y - MinY, MaxY - pos.Y));
                double pullZone = J.D(sec, "edgePull", 70);
                if (pullZone > 0 && edge < pullZone && shape != "linear" && shape != "stacked")
                {
                    var toC = new Vec(256, 192) - pos; double want = Math.Atan2(toC.Y, toC.X);
                    double diff = Math.Atan2(Math.Sin(want - heading), Math.Cos(want - heading)) * 180 / Math.PI;
                    double strength = 1 - edge / pullZone;
                    turnDeg += Math.Max(-25, Math.Min(25, diff * 0.35 * strength));
                }
            }
            else
            {
                if (UseMotifs(sec)) { var mp = TryMotif(p, sec, beats, secProgress, r); if (mp.HasValue) return mp.Value; }                // jump / note isolee
                clashSkip = 1; clashDist = J.B(sec, "allowOverlap", false) ? 0 : 1.3;
                double js = J.D(sec, "jumpSpacing", 4 * r), jsEnd = J.D(sec, "jumpSpacingEnd", js);
                step = js + (jsEnd - js) * secProgress;
                if (beats >= 0.9) step *= J.D(sec, "slowGapFactor", 1.1);
                else if (beats < 0.45) step = Math.Min(step, J.D(sec, "streamSpacing", 2 * r * 0.6) * 1.4); // 1/3, triplets
                double acc = J.D(sec, "accent", 1.15);
                string accentOn = J.S(sec, "accentOn", "1");
                int beatNum = (int)Math.Floor(p.BeatInMeasure + 0.01) + 1;
                if (Math.Abs(p.BeatInMeasure - Math.Round(p.BeatInMeasure)) < 0.01 && accentOn.Split(',').Contains(beatNum.ToString())) step *= acc;
                step *= Rand(1 - J.D(sec, "jitter", 0.06), 1 + J.D(sec, "jitter", 0.06));
                string shapes = J.S(sec, "jumpShape", "triangle");
                var list = shapes.Split(',').Select(s => s.Trim()).ToArray();
                int every = (int)J.D(sec, "shapeEvery", 8);
                string shape = list[(sectionJumpIndex / Math.Max(1, every)) % list.Length];
                double drift = J.D(sec, "drift", 12);
                int n = sectionJumpIndex;
                switch (shape)
                {
                    case "linear": turnDeg = Rand(-12, 12); break;
                    case "backforth": turnDeg = 180 - turnSign * drift; break;
                    case "square": turnDeg = turnSign * 90 + (n % 4 == 0 ? turnSign * drift : 0); break;
                    case "triangle": turnDeg = turnSign * 120 + (n % 3 == 0 ? turnSign * drift : 0); break;
                    case "star": turnDeg = turnSign * 144 + (n % 5 == 0 ? turnSign * drift : 0); break;
                    case "zigzag": turnDeg = (n % 2 == 0 ? 1 : -1) * turnSign * Rand(110, 150); break;
                    case "wide": if (n % 4 == 0 && rng.NextDouble() < 0.5) turnSign = -turnSign; turnDeg = turnSign * Rand(25, 70); break;
                    case "flow": if (n % 6 == 0 && rng.NextDouble() < 0.5) turnSign = -turnSign; turnDeg = turnSign * Rand(15, 50); break;
                    case "sharp": turnDeg = (rng.Next(2) == 0 ? 1 : -1) * Rand(140, 175); break;
                    default: turnDeg = (rng.Next(2) == 0 ? 1 : -1) * Rand(40, 170); break; // random
                }
                int shapeLen = shape == "triangle" ? 3 : shape == "square" ? 4 : shape == "star" ? 5 : shape == "backforth" ? (int)J.D(sec, "backforthLen", 4) : 0;
                if (shapeLen > 0 && n > 0 && n % shapeLen == 0 && recent.Count >= shapeLen)
                {
                    // forme bouclee : saut de transition vers l'exterieur de la forme
                    var pts = recent.Skip(recent.Count - shapeLen).ToList();
                    var cen = new Vec(pts.Average(v => v.X), pts.Average(v => v.Y));
                    var outv = pos - cen; if (outv.Len < 1) outv = new Vec(256, 192) - pos;
                    heading = Math.Atan2(outv.Y, outv.X); turnDeg = Rand(-35, 35); step *= J.D(sec, "transitionFactor", 1.1);
                    turnSign = rng.Next(2) == 0 ? 1 : -1;
                }
                sectionJumpIndex++;
                if (beats >= 1.9) turnDeg = Rand(-60, 60); // apres une pause : on repart librement
                {
                    // attraction vers le centre au-dela de ~130 px : la bibliotheque n'a que ~30 % de notes de saut pres des bords
                    var toC = new Vec(256, 192) - pos; double dc = toC.Len;
                    if (dc > 130) { double want = Math.Atan2(toC.Y, toC.X); double diff = Math.Atan2(Math.Sin(want - (heading + Rad(turnDeg))), Math.Cos(want - (heading + Rad(turnDeg)))) * 180 / Math.PI; turnDeg += Math.Max(-50, Math.Min(50, diff * Math.Min(1, (dc - 130) / 120))); }
                }
            }
            return Move(step, turnDeg);
        }

        // ---------------- motifs ----------------
        // Mesures de la bibliotheque (commande patterns, 1497 diffs) : ~60 % des notes de saut appartiennent a une forme qui se
        // referme (aller-retour, triangle, carre, etoile) de 3 a 7 notes ; la forme suivante est decalee (~80 px) ou tournee
        // (30-50 deg) ; aller-retours 1/3 gauche-droite, 1/3 haut-bas, 1/3 diagonale ; triangles irreguliers (petit cote / grand
        // cote ~0.7) ; saut sur le temps 1 ~5-8 % plus grand. Guides : changer d'axe/de sens environ tous les 4 temps, formes
        // miroir (triangles symetriques), un cote plus long sur le temps fort.
        int freeLeft; List<Vec> motif, prevMotif; string prevShape = ""; int motifIdx, motifCounter, motifSection = -1, rotDir = 1, motifsSinceFlip; double motifGap; public bool MotifStarted; public bool LastWasSlider;
        static readonly string[] MotifShapes = { "backforth", "leftright", "updown", "triangle", "square", "squarex", "star", "pentagon", "zigzag", "linear", "sharp" };

        bool UseMotifs(Dictionary<string, object> sec)
        {
            if (J.S(sec, "patterning", "motifs") != "motifs") return false;
            var list = J.S(sec, "jumpShape", "triangle").Split(',').Select(s => s.Trim()).ToArray();
            return list.Any(s => MotifShapes.Contains(s));
        }

        Vec? TryMotif(Planned p, Dictionary<string, object> sec, double beats, double secProgress, double r)
        {
            double js = J.D(sec, "jumpSpacing", 4 * r), jsEnd = J.D(sec, "jumpSpacingEnd", js);
            double d = js + (jsEnd - js) * secProgress;
            bool onBeat1 = Math.Abs(p.BeatInMeasure) < 0.01;
            bool slowGap = beats >= 0.9;
            bool needNew = motif == null || motifIdx >= motif.Count || Math.Abs(beats - motifGap) > 0.1 || LastWasSlider || motifSection != p.Section
                           || (onBeat1 && motifIdx >= 3) || beats >= 1.9;
            if (needNew && freeLeft > 0) { freeLeft--; motif = null; return null; }
            if (needNew && rng.NextDouble() < J.D(sec, "motifFree", 0.3)) { freeLeft = Math.Max(1, (int)Rand(2, 5)); motif = null; motifSection = p.Section; return null; }
            if (needNew)
            {
                double dm = slowGap ? d * J.D(sec, "slowGapFactor", 1.1) : (beats < 0.45 ? Math.Min(d, J.D(sec, "streamSpacing", 2 * r * 0.6) * 1.4) : d);
                double trans = dm;
                string accOn = J.S(sec, "accentOn", "1"); int bn = (int)Math.Floor(p.BeatInMeasure + 0.01) + 1;
                if (Math.Abs(p.BeatInMeasure - Math.Round(p.BeatInMeasure)) < 0.01 && accOn.Split(',').Contains(bn.ToString())) trans *= J.D(sec, "accent", 1.15);
                if (!BuildMotif(sec, dm, beats >= 1.9 || motifSection != p.Section ? -1 : trans, r)) { motif = null; return null; }
                motifGap = beats; motifSection = p.Section; MotifStarted = true;
            }
            var pt = motif[motifIdx++];
            heading = Math.Atan2(pt.Y - pos.Y, pt.X - pos.X); pos = pt; sectionJumpIndex++;
            return pt;
        }

        bool BuildMotif(Dictionary<string, object> sec, double d, double trans, double r)
        {
            var list = J.S(sec, "jumpShape", "triangle").Split(',').Select(s => s.Trim()).Where(s => s.Length > 0).ToArray();
            int every = Math.Max(1, (int)J.D(sec, "motifsPerShape", 1));
            string shape = list[(motifCounter / every) % list.Length]; motifCounter++;
            if (!MotifShapes.Contains(shape)) return false;     // flow / wide / random : placement libre
            if (shape == "sharp") shape = "backforth";
            if (shape == "backforth") { double u = rng.NextDouble(); shape = u < 0.34 ? "leftright" : u < 0.67 ? "updown" : "diag"; }
            // changer de sens de rotation toutes les ~2 formes (~4 temps)
            if (++motifsSinceFlip >= (int)J.D(sec, "flipEvery", 2)) { rotDir = -rotDir; motifsSinceFlip = 0; }
            int defLen = shape == "triangle" ? 4 : shape == "square" || shape == "squarex" ? 5 : shape == "star" || shape == "pentagon" ? 6 : shape == "linear" ? 3 : 4;
            int L = (int)J.D(sec, "motifLength", defLen); if (L < 2) L = 2;
            double moveProb = J.D(sec, "motifMove", 0.45), mirrorProb = J.D(sec, "motifMirror", 0.3), irreg = J.D(sec, "motifIrregular", 0.15);
            double margin = r + 4, minX = margin, maxX = 512 - margin, minY = margin, maxY = 384 - margin;
            double cx0 = J.D(sec, "motifCenterX", 256), cy0 = J.D(sec, "motifCenterY", 192), spreadX = J.D(sec, "motifSpreadX", 125), spreadY = J.D(sec, "motifSpreadY", 95);
            for (int shrink = 0; shrink < 6; shrink++)
            {
                double dd = d * Math.Pow(0.9, shrink);
                List<Vec> best = null; double bestScore = double.MaxValue;
                var cands = new List<List<Vec>>();
                // forme miroir de la precedente (meme forme) : symetrie horizontale ou verticale autour du centre de l'ecran
                if (prevMotif != null && prevShape == shape && rng.NextDouble() < mirrorProb)
                {
                    cands.Add(prevMotif.Select(v => new Vec(512 - v.X, v.Y)).ToList());
                    cands.Add(prevMotif.Select(v => new Vec(v.X, 384 - v.Y)).ToList());
                }
                for (int tryN = 0; tryN < 350; tryN++)
                {
                    var C = new Vec(cx0 + Rand(-spreadX, spreadX), cy0 + Rand(-spreadY, spreadY));
                    var pts = MotifPoints(shape, C, Rand(0, 2 * Math.PI), dd, L, rng.NextDouble() < moveProb, irreg);
                    if (pts != null) cands.Add(pts);
                }
                foreach (var pts in cands)
                {
                    if (pts.Any(v => v.X < minX || v.X > maxX || v.Y < minY || v.Y > maxY)) continue;
                    double sc = 0;
                    if (trans > 0) sc += 2.0 * Math.Abs((pts[0] - pos).Len - trans) / trans;
                    else sc += (pts[0] - pos).Len < 2.5 * r ? 2 : 0;
                    var cen = new Vec(pts.Average(v => v.X), pts.Average(v => v.Y));
                    sc += (cen - new Vec(256, 192)).Len / 400;
                    foreach (var v in pts) for (int i = 0; i < recent.Count; i++) { double dv = (recent[i] - v).Len; if (dv < 2.0 * r) sc += 3; }
                    if (recent.Count >= 2 && (pts[0] - recent[recent.Count - 2]).Len < 1.5 * r) sc += 2;
                    // notes non consecutives du motif qui se chevauchent sans etre un retour voulu (meme sommet)
                    for (int i = 0; i < pts.Count; i++) for (int k = i + 2; k < pts.Count; k++) { double dv = (pts[i] - pts[k]).Len; if (dv > 0.5 * r && dv < 2.0 * r) sc += 3; }
                    if (sc < bestScore) { bestScore = sc; best = pts; }
                }
                if (best != null && bestScore < 4) { motif = best; prevMotif = best; prevShape = shape; motifIdx = 0; return true; }
            }
            return false;
        }

        List<Vec> MotifPoints(string shape, Vec C, double th, double d, int L, bool moving, double irreg)
        {
            var pts = new List<Vec>();
            var u = new Vec(Math.Cos(th), Math.Sin(th)); var nrm = new Vec(-u.Y, u.X);
            if (shape == "leftright" || shape == "updown" || shape == "diag")
            {
                double ang = shape == "leftright" ? Rand(-0.25, 0.25) : shape == "updown" ? Math.PI / 2 + Rand(-0.25, 0.25) : (rng.Next(2) == 0 ? 1 : -1) * Math.PI / 4 + Rand(-0.2, 0.2);
                var a = new Vec(Math.Cos(ang), Math.Sin(ang)); var n2 = new Vec(-a.Y, a.X) * (rng.Next(2) == 0 ? 1 : -1);
                double step = moving ? d * Rand(0.3, 0.45) : 0;   // aller-retour "echelle" quand il se deplace
                int pairs = (L + 1) / 2;
                for (int j = 0; j < L; j++) { double side = j % 2 == 0 ? -0.5 : 0.5; pts.Add(C + a * (side * d) + n2 * (step * (j / 2 - (pairs - 1) / 2.0))); }
                return pts;
            }
            if (shape == "linear")
            {
                var start = C - u * ((L - 1) * d / 2);
                for (int j = 0; j < L; j++) pts.Add(start + u * (j * d));
                return pts;
            }
            if (shape == "zigzag")
            {
                double phi = Rad(Rand(45, 65)); double a = d * Math.Cos(phi), b = d * Math.Sin(phi) / 2;
                var start = C - u * ((L - 1) * a / 2);
                for (int j = 0; j < L; j++) pts.Add(start + u * (j * a) + nrm * (j % 2 == 0 ? -b : b));
                return pts;
            }
            int nV; int[] order; double R;
            switch (shape)
            {
                case "triangle": nV = 3; order = new[] { 0, 1, 2 }; R = d / (2 * Math.Sin(Math.PI / 3)); break;
                case "square": nV = 4; order = new[] { 0, 1, 2, 3 }; R = d / (2 * Math.Sin(Math.PI / 4)); break;
                case "squarex": nV = 4; order = new[] { 0, 2, 1, 3 }; R = d / ((2 + Math.Sqrt(2)) / 2); break;
                case "star": nV = 5; order = new[] { 0, 2, 4, 1, 3 }; R = d / (2 * Math.Sin(2 * Math.PI / 5)); break;
                case "pentagon": nV = 5; order = new[] { 0, 1, 2, 3, 4 }; R = d / (2 * Math.Sin(Math.PI / 5)); break;
                default: return null;
            }
            int dir = rotDir;
            // sommets legerement irreguliers (les vrais triangles ne sont pas equilateraux)
            var verts = Enumerable.Range(0, nV).Select(k =>
            {
                double a = th + dir * 2 * Math.PI * k / nV + Rand(-irreg, irreg) * 0.6;
                return C + new Vec(Math.Cos(a), Math.Sin(a)) * (R * (1 + Rand(-irreg, irreg)));
            }).ToList();
            // forme qui se deplace : soit rotation (30-50 deg par tour), soit translation (~0.35 d par tour)
            bool rotate = rng.Next(2) == 0; double rotStep = dir * Rad(Rand(30, 50)); var shift = nrm * (d * Rand(0.3, 0.45));
            for (int j = 0; j < L; j++)
            {
                int cyc = j / order.Length; var v = verts[order[j % order.Length]];
                if (moving && cyc > 0) v = rotate ? C + (v - C).Rot(rotStep * cyc) : v + shift * cyc;
                pts.Add(v);
            }
            return pts;
        }
        // ---------------- apprentissage par l'exemple (bibliotheque de mesures) ----------------
        class LibSl { public LibObj O; public double Ang; public int Mirror; public char Ct; }
        bool libMode; double libStars, libScale, libSm;
        Dictionary<int, int> libGroupOf = new Dictionary<int, int>(); List<List<int>> libGroups = new List<List<int>>(); List<string> libKeys = new List<string>();
        Dictionary<int, int> libCell = new Dictionary<int, int>(); HashSet<int> libDone = new HashSet<int>();
        Dictionary<int, Vec> libHead = new Dictionary<int, Vec>(); Dictionary<int, bool> libNc = new Dictionary<int, bool>(); Dictionary<int, LibSl> libSlider = new Dictionary<int, LibSl>();
        public int LibMeasures, LibHalves, LibMissed;

        static double StarsFromAr(double ar)
        {
            double[] a = { 4, 5, 7, 8, 9, 9.5, 10, 10.5 }, s = { 1.5, 2.2, 3.4, 4.2, 5.2, 6.2, 7.4, 8.5 };
            if (ar <= a[0]) return s[0]; for (int i = 1; i < a.Length; i++) if (ar <= a[i]) return s[i - 1] + (s[i] - s[i - 1]) * (ar - a[i - 1]) / (a[i] - a[i - 1]); return s[s.Length - 1];
        }

        void BuildLibGroups(List<Planned> planned)
        {
            var gIndex = new Dictionary<string, int>(); var bad = new HashSet<int>(); var spans = new Dictionary<int, int>();
            for (int i = 0; i < planned.Count; i++)
            {
                var p = planned[i]; var red = RedAt(p.Time); double bl = red.BeatLength; double beat = (p.Time - red.Time) / bl;
                long q = (long)Math.Round(beat * Library.CPB); int mi = (int)Math.Floor(q / ((double)Library.CPB * red.Meter)); int cell = (int)(q - (long)mi * Library.CPB * red.Meter); double cf = cell + (beat * Library.CPB - q);
                string gk = red.Time.ToString("0", CultureInfo.InvariantCulture) + ":" + mi;
                int g; if (!gIndex.TryGetValue(gk, out g)) { g = libGroups.Count; gIndex[gk] = g; libGroups.Add(new List<int>()); libKeys.Add(null); }
                libGroups[g].Add(i); libGroupOf[i] = g; libCell[i] = cell;
                if (p.Kind == 's' || red.Meter != 4 || Math.Abs(cf - cell) * bl / Library.CPB > 4 || cell > Library.G - 1) bad.Add(g);
                spans[i] = p.Kind == 'o' ? Math.Max(1, (int)Math.Round(p.Duration / bl * Library.CPB)) : 0;
            }
            int carry = 0;
            for (int g = 0; g < libGroups.Count; g++)
            {
                var grid = Enumerable.Repeat('.', Library.G).ToArray(); for (int c = 0; c < Math.Min(Library.G, carry); c++) grid[c] = '-';
                int next = 0;
                foreach (var i in libGroups[g])
                {
                    int c0 = libCell[i]; if (c0 < 0 || c0 > Library.G - 1) continue;
                    grid[c0] = planned[i].Kind == 'o' ? (planned[i].Slides > 1 ? 'r' : 'o') : 'x';
                    for (int c = 1; c <= spans[i]; c++) { if (c0 + c < Library.G) grid[c0 + c] = '-'; else next = Math.Max(next, c0 + c - (Library.G - 1)); }
                }
                carry = next;
                libKeys[g] = bad.Contains(g) ? null : new string(grid);
            }
        }

        void PlaceLibGroup(int g, List<Planned> planned, List<Dictionary<string, object>> secParams, Beatmap bm)
        {
            string key = libKeys[g]; if (key == null) { LibMissed++; if (LibMissed <= 12) Log.Add("  repli : mesure hors grille / spinner"); return; }
            var idx = libGroups[g]; var P = pos; double D = heading; var rec = new List<Vec>(recent);
            if (TryLib(idx, key, false, planned, secParams, ref P, ref D, rec)) { LibMeasures++; return; }
            var a = idx.Where(i => libCell[i] < Library.H).ToList(); var b = idx.Where(i => libCell[i] >= Library.H).ToList();
            bool okA = a.Count == 0 || TryLib(a, key.Substring(0, Library.H), true, planned, secParams, ref P, ref D, rec);
            bool okB = okA && (b.Count == 0 || TryLib(b, key.Substring(Library.H, Library.H), true, planned, secParams, ref P, ref D, rec));
            if (okA && okB) LibHalves++; else { LibMissed++; if (LibMissed <= 12) Log.Add("  repli : " + key + " (bibliotheque : " + Library.Count(key, false) + " mesures, " + Library.Count(key.Substring(0, Library.H), true) + "/" + Library.Count(key.Substring(Library.H, Library.H), true) + " demi-mesures)"); }
        }

        // etat de continuite : mesure source precedente (pour enchainer la suivante de la meme map), miroir, niveau d'espacement
        LibEntry libLastEntry; int libLastMirror = 1; double libLevel; int libLevelSection = -1;
        Dictionary<int, double> libSvRatio = new Dictionary<int, double>();
        public int LibContinued; List<double[]> extraSv = new List<double[]>();

        static double SliderLen(Planned p, Dictionary<string, object> sec, double ppb, out int slides)
        {
            double length = (p.Duration / p.Slides) / p.BeatLength * ppb; slides = p.Slides;
            double maxPx = J.D(sec, "maxSliderPx", 300); if (length > maxPx && J.B(sec, "splitLongSliders", true)) { int kk = (int)Math.Ceiling(length / maxPx); slides *= kk; length /= kk; }
            return length;
        }

        bool TryLib(List<int> idx, string key, bool isHalf, List<Planned> planned, List<Dictionary<string, object>> secParams, ref Vec P0, ref double D0, List<Vec> rec)
        {
            double bpm = 60000 / planned[idx[0]].BeatLength;
            int section = planned[idx[0]].Section;
            if (section != libLevelSection) { libLevel = 0; libLastEntry = null; libLevelSection = section; }
            var cands = Library.Find(key, isHalf, libStars, bpm, 70, rng);
            // la mesure suivante de la meme map source passe en premier : on enchaine une vraie phrase
            LibEntry cont = null;
            if (!isHalf && libLastEntry != null) { var nx = Library.Next(libLastEntry); if (nx != null && nx.Key == key && Math.Abs(nx.Stars - libStars) <= 2.0) { cont = nx; cands.Insert(0, nx); } }
            if (cands.Count == 0) return false;
            var secA = secParams[section];
            bool useSv = J.B(secA, "libSv", false);
            double r = radius; double bestSc = double.MaxValue; List<Vec> bestHeads = null; List<LibSl> bestSl = null; List<bool> bestNc = null; List<double> bestSv = null;
            Vec bestP = P0; double bestD = D0; LibEntry bestEntry = null; int bestM = 1; double bestLevel = 0;
            var rots = new[] { 0, 20, -20, 45, -45, 90, -90, 135, -135, 180 };
            foreach (var cand in cands)
            {
                List<LibObj> objs; try { objs = Library.Parse(cand.Raw); } catch { continue; }
                if (objs.Count != idx.Count) continue;
                bool kindsOk = true; for (int k = 0; k < objs.Count; k++) if ((objs[k].Kind == 'o') != (planned[idx[k]].Kind == 'o')) kindsOk = false;
                if (!kindsOk) continue;
                bool isCont = cand == cont;
                // niveau d'espacement de l'exemple (sauts 1/2 - 1/1 entre cercles) -> remise a l'echelle du niveau de la section (+-30 %)
                double fLevel = 1.0;
                {
                    var jd = new List<double>();
                    for (int k = 1; k < objs.Count; k++) { var pp = planned[idx[k - 1]]; var pk = planned[idx[k]]; double gb = (pk.Time - pp.Time - pp.Duration) / pk.BeatLength; if (pp.Kind == 'c' && gb >= 0.45 && gb <= 1.1 && objs[k].Dist > 1) jd.Add(objs[k].Dist); }
                    if (jd.Count > 0 && libLevel > 1)
                    {
                        var sjd = jd.OrderBy(v => v).ToList(); var p0 = planned[idx[0]]; var sec0 = secParams[p0.Section];
                        double ppb0 = libSm * 100 * J.D(sec0, "sv", 1.0); double s0 = libScale * (libStars < 4.5 && cand.Ppb > 1 ? ppb0 / cand.Ppb : 1.0);
                        double candLvl = sjd[sjd.Count / 2] * s0; if (candLvl > 1) fLevel = Math.Max(0.7, Math.Min(1.3, libLevel / candLvl));
                    }
                }
                foreach (int m in new[] { 1, -1 })
                    foreach (int rotDeg in rots)
                    {
                        if (isCont && (m != libLastMirror || rotDeg != 0)) continue;   // une suite se joue telle quelle
                        var P = P0; double D = D0 + rotDeg * Math.PI / 180; var heads = new List<Vec>(); var sls = new List<LibSl>(); var paths = new List<List<Vec>>(); var svr = new List<double>(); bool ok = true;
                        var jumpD = new List<double>();
                        for (int k = 0; k < objs.Count && ok; k++)
                        {
                            var o = objs[k]; var p = planned[idx[k]]; var sec = secParams[p.Section];
                            double ppb = libSm * 100 * J.D(sec, "sv", 1.0);
                            double s = libScale * (libStars < 4.5 && cand.Ppb > 1 ? ppb / cand.Ppb : 1.0);
                            // la remise a niveau touche les sauts, pas les bursts / streams (ecarts < 1/2 temps)
                            double gbk = 1; if (k > 0) { var pq = planned[idx[k - 1]]; gbk = (p.Time - pq.Time - pq.Duration) / p.BeatLength; }
                            double dist = o.Dist * s * (gbk >= 0.45 ? fLevel : 1.0);
                            double ang = (o.Dist > 2) ? D + m * o.Turn : D;
                            var head = P + new Vec(Math.Cos(ang), Math.Sin(ang)) * dist;
                            if (head.X < 0 || head.X > 512 || head.Y < 0 || head.Y > 384) { ok = false; break; }
                            if (k > 0) { var pp = planned[idx[k - 1]]; double gb = (p.Time - pp.Time - pp.Duration) / p.BeatLength; if (pp.Kind == 'c' && gb >= 0.45 && gb <= 1.1) jumpD.Add(dist); }
                            heads.Add(head);
                            if (p.Kind == 'o')
                            {
                                double ratio = useSv ? Math.Max(0.5, Math.Min(2.0, o.SvRatio)) : 1.0;
                                int slides; double length = SliderLen(p, sec, ppb * ratio, out slides);
                                var sl = new LibSl { O = o, Ang = ang, Mirror = m, Ct = o.Ct };
                                var cps = LibCps(sl, head, length); if (cps.Count == 0) cps.Add(head + new Vec(Math.Cos(ang), Math.Sin(ang)) * length);
                                var path = SliderPath.Truncate(SliderPath.RawPath(sl.Ct, head, cps), length);
                                if (path.Any(v => v.X < -4 || v.X > 516 || v.Y < -4 || v.Y > 388)) { ok = false; break; }
                                var tail = path[path.Count - 1];
                                if (slides % 2 == 1) { var tt = tail - path[Math.Max(0, path.Count - 3)]; D = tt.Len > 0.1 ? Math.Atan2(tt.Y, tt.X) : ang; P = tail; }
                                else { var tt = path[0] - path[Math.Min(path.Count - 1, 2)]; D = tt.Len > 0.1 ? Math.Atan2(tt.Y, tt.X) : ang; P = head; }
                                sls.Add(sl); paths.Add(path); svr.Add(ratio);
                            }
                            else { sls.Add(null); paths.Add(null); svr.Add(1); P = head; if (dist > 2) D = ang; }
                        }
                        if (!ok) continue;
                        double sc = Math.Abs(cand.Stars - libStars) * 0.5 + Math.Abs(rotDeg) / 180.0 + rng.NextDouble() * 0.3;
                        if (isCont) sc -= 4;   // continuite de phrase
                        var all = new List<Vec>(rec);
                        for (int k = 0; k < heads.Count; k++)
                        {
                            for (int q = 0; q < all.Count - 1; q++) { double d = (all[q] - heads[k]).Len; if (d > 0.3 * r && d < 1.0 * r) sc += 9; else if (d >= 1.0 * r && d < 1.5 * r) sc += 3; else if (d <= 0.3 * r) sc += 1.2; }
                            all.Add(heads[k]);
                        }
                        double mc = heads.Average(v => (v - new Vec(256, 192)).Len); if (mc > 165) sc += (mc - 165) / 60;
                        // continuite du niveau d'espacement dans la section (pas de saut qui s'arrete puis reprend)
                        double lvl = 0;
                        if (jumpD.Count > 0) { var sj = jumpD.OrderBy(v => v).ToList(); lvl = sj[sj.Count / 2]; if (libLevel > 1 && lvl > 1) sc += 4 * Math.Abs(Math.Log(lvl / libLevel)); }
                        // corps de slider qui passe sur une autre note
                        for (int k = 0; k < paths.Count; k++)
                        {
                            var path = paths[k]; if (path == null) continue;
                            for (int q = 0; q < heads.Count; q++)
                            {
                                if (q == k || q == k + 1) continue;
                                for (int z = 2; z < path.Count; z += 3) if ((path[z] - heads[q]).Len < 0.9 * r) { sc += 3; break; }
                            }
                            for (int q = Math.Max(0, rec.Count - 4); q < rec.Count - 1; q++)
                                for (int z = 2; z < path.Count; z += 3) if ((path[z] - rec[q]).Len < 0.9 * r) { sc += 2; break; }
                        }
                        int stackPairs = 0;
                        // jonction avec la mesure precedente
                        if (idx[0] > 0)
                        {
                            var pPrev = planned[idx[0] - 1]; var pFirst = planned[idx[0]];
                            double gb0 = (pFirst.Time - pPrev.Time - pPrev.Duration) / pFirst.BeatLength; double d0 = (heads[0] - P0).Len;
                            if (pPrev.Kind == 'c' && gb0 >= 0.45 && gb0 <= 2.1) { if (d0 < 0.3 * r) { sc += 3; stackPairs++; } else if (d0 < 1.6 * r) sc += 4; }
                        }
                        for (int k = 1; k < heads.Count; k++)
                        {
                            var pa = planned[idx[k - 1]]; var pb = planned[idx[k]];
                            double gapBeats = (pb.Time - pa.Time - pa.Duration) / pb.BeatLength; double dd = (heads[k] - heads[k - 1]).Len;
                            if (gapBeats >= 0.45 && dd < 0.3 * r && pa.Kind == 'c') { sc += 3; stackPairs++; }
                            if (gapBeats >= 0.45 && pa.Kind == 'c' && dd > 0.3 * r && dd < 1.6 * r) sc += 4;
                        }
                        if (stackPairs > 1) continue;
                        int revisits = 0;
                        for (int k = 2; k < heads.Count; k++) for (int q = 0; q < k - 1; q++) if ((heads[k] - heads[q]).Len < 0.3 * r) { revisits++; break; }
                        if (revisits > 2) continue;
                        // Hard et en dessous (Ranking Criteria) : aucun empilement d'objets a 1/2 temps ou moins
                        if (libStars < 4.5 && (stackPairs > 0 || revisits > 0)) continue;
                        string pref = J.S(secA, "libPrefer", "");
                        if (pref.Length > 0)
                        {
                            var targets = new List<double>();
                            foreach (var s0 in pref.Split(',').Select(x => x.Trim()))
                            {
                                if (s0 == "linear") targets.Add(0); else if (s0 == "triangle") { targets.Add(120); targets.Add(-120); } else if (s0 == "backforth") { targets.Add(180); targets.Add(-180); }
                                else if (s0 == "square") { targets.Add(90); targets.Add(-90); } else if (s0 == "flow") { targets.Add(40); targets.Add(-40); }
                            }
                            if (pref.Contains("tech"))
                            {
                                // style tech : sliders a vitesse propre ou a forme complexe, changements de direction brusques
                                int techPts = 0;
                                foreach (var o in objs)
                                {
                                    if (o.Kind == 'o' && (Math.Abs(o.SvRatio - 1) > 0.1 || o.Cps.Count >= 3 || o.Slides >= 3)) techPts++;
                                    if (o.Kind == 'c' && Math.Abs(o.Turn) > 2.6 && o.Dist > 1.5 * r) techPts++;
                                }
                                sc -= 1.2 * Math.Min(4, techPts);
                            }
                            if (targets.Count > 0)
                            {
                                double acc = 0; int n = 0;
                                for (int k = 1; k < objs.Count; k++) if (objs[k].Kind == 'c' && objs[k].Dist > 2.2 * r) { double tdeg = objs[k].Turn * 180 / Math.PI; acc += targets.Min(tg => Math.Abs(tdeg - tg)) / 60.0; n++; }
                                if (n > 0) sc += 1.5 * acc / n;
                            }
                        }
                        if (sc < bestSc) { bestSc = sc; bestHeads = heads; bestSl = sls; bestNc = objs.Select(x => x.Nc).ToList(); bestSv = svr; bestP = P; bestD = D; bestEntry = isHalf ? null : cand; bestM = m; bestLevel = lvl; }
                    }
            }
            if (bestHeads == null) return false;
            for (int k = 0; k < idx.Count; k++) { libHead[idx[k]] = bestHeads[k]; libNc[idx[k]] = bestNc[k]; if (bestSl[k] != null) { libSlider[idx[k]] = bestSl[k]; if (Math.Abs(bestSv[k] - 1) > 0.02) libSvRatio[idx[k]] = bestSv[k]; } rec.Add(bestHeads[k]); }
            if (bestEntry != null && bestEntry == cont) LibContinued++;
            libLastEntry = bestEntry; libLastMirror = bestM;
            if (bestLevel > 1) libLevel = libLevel > 1 ? 0.6 * libLevel + 0.4 * bestLevel : bestLevel;
            P0 = bestP; D0 = bestD;
            return true;
        }
        static List<Vec> LibCps(LibSl sl, Vec head, double length)
        {
            double sc = sl.O.Len > 1 ? length / sl.O.Len : 1;
            return sl.O.Cps.Select(c => { var v = new Vec(c.X * sc, c.Y * sc * sl.Mirror).Rot(sl.Ang); return new Vec(Math.Round(head.X + v.X), Math.Round(head.Y + v.Y)); }).ToList();
        }

        bool NoClash(Vec c)
        {
            if (clashDist <= 0) return true;
            for (int i = 0; i < recent.Count - clashSkip; i++) if ((recent[i] - c).Len < clashDist * radius) return false;
            return true;
        }

        Vec Move(double step, double turnDeg)
        {
            if (step < 0.5) return pos;
            var tries = new List<double>();
            double h0 = heading + Rad(turnDeg), hm = heading - Rad(turnDeg);
            tries.Add(h0); tries.Add(hm);
            for (int k = 1; k <= 18; k++) { tries.Add(h0 + Rad(10 * k)); tries.Add(h0 - Rad(10 * k)); }
            // 1) dans le terrain et sans chevauchement involontaire  2) dans le terrain  3) repli vers le centre
            double bestScore = -1; double bestH = 0; Vec best = pos; bool any = false;
            foreach (var hh in tries)
            {
                var cand = pos + new Vec(Math.Cos(hh), Math.Sin(hh)) * step;
                if (!Inside(cand)) continue;
                if (NoClash(cand))
                {
                    if (hh == hm && turnDeg != 0) turnSign = -turnSign;
                    heading = hh; pos = cand; return cand;
                }
                // repli : la direction la plus eloignee des notes recentes
                double md = double.MaxValue;
                for (int i = 0; i < recent.Count - clashSkip; i++) md = Math.Min(md, (recent[i] - cand).Len);
                if (md > bestScore) { bestScore = md; bestH = hh; best = cand; any = true; }
            }
            if (any) { heading = bestH; pos = best; return best; }
            var toC = new Vec(256, 192) - pos; double hc = Math.Atan2(toC.Y, toC.X);
            var c2 = pos + new Vec(Math.Cos(hc), Math.Sin(hc)) * Math.Min(step, toC.Len + 150);
            c2 = new Vec(Math.Max(MinX, Math.Min(MaxX, c2.X)), Math.Max(MinY, Math.Min(MaxY, c2.Y)));
            heading = hc; pos = c2; return c2;
        }
        void BuildSlider(HitObject h, double length, Dictionary<string, object> sec, Planned p)
        {
            string shape = J.S(sec, "sliderShape", "mixed");
            if (shape.Contains(",")) { var opts0 = shape.Split(',').Select(s => s.Trim()).ToArray(); shape = opts0[rng.Next(opts0.Length)]; }
            if (shape == "mixed") { var opts = new[] { "curve", "line", "s", "curve" }; shape = opts[rng.Next(opts.Length)]; }
            double bend = J.D(sec, "sliderBend", 0.22);
            double turnMax = J.D(sec, "sliderTurn", 45);
            h.Length = Math.Max(1, Math.Round(length, 2));
            for (int attempt = 0; attempt < 36; attempt++)
            {
                double dir = heading + Rad((attempt == 0 ? Rand(-turnMax, turnMax) : attempt * 10 * (attempt % 2 == 0 ? 1 : -1)));
                var d = new Vec(Math.Cos(dir), Math.Sin(dir)); var nrm = new Vec(-d.Y, d.X) * (rng.Next(2) == 0 ? 1 : -1);
                var a = h.Pos; double L = h.Length;
                var cps = new List<Vec>(); char ct;
                if (shape == "line" || L < 30) { ct = 'L'; cps.Add(a + d * L); }
                else if (shape == "s") { ct = 'B'; cps.Add(a + d * (L * 0.33) + nrm * (L * bend)); cps.Add(a + d * (L * 0.66) - nrm * (L * bend)); cps.Add(a + d * L); }
                else { ct = 'P'; cps.Add(a + d * (L * 0.5) + nrm * (L * bend)); cps.Add(a + d * L * 1.0); }
                cps = cps.Select(v => new Vec(Math.Round(v.X), Math.Round(v.Y))).ToList();
                var path = SliderPath.Truncate(SliderPath.RawPath(ct, a, cps), L);
                bool ok = path.All(v => v.X >= -10 && v.X <= 522 && v.Y >= -10 && v.Y <= 394);
                if (ok || attempt == 35) { h.CurveType = ct; h.ControlPoints = cps; return; }
            }
        }

        void AddBreaks(Beatmap bm)
        {
            double preempt = bm.AR < 5 ? 1200 + 600 * (5 - bm.AR) / 5 : 1200 - 750 * (bm.AR - 5) / 5;
            for (int i = 1; i < bm.Objects.Count; i++)
            {
                double s = bm.Objects[i - 1].EndTime + 200, e = bm.Objects[i].Time - preempt;
                if (bm.Objects[i].Time - bm.Objects[i - 1].EndTime >= 5000 && e - s >= 650)
                    bm.EventsRaw.Add("2," + Math.Round(s) + "," + Math.Round(e));
            }
        }

        static string Sanitize(string s) { foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); return s; }
    }

    public static class Report
    {
        public static string Summary(Beatmap bm)
        {
            var st = Analyzer.Analyze(bm, null);
            double r = bm.Radius;
            int oob = bm.Objects.Count(o => o.X < 0 || o.X > 512 || o.Y < 0 || o.Y > 384);
            int sliderOob = bm.Objects.Count(o => o.IsSlider && o.Path != null && o.Path.Any(v => v.X < -16 || v.X > 528 || v.Y < -16 || v.Y > 400));
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.AppendLine("=== CONTROLE ===");
            sb.AppendLine(string.Format(ci, "{0} - {1} [{2}]  BPM {3:0.#}  CS{4} AR{5} OD{6} HP{7} SM{8}", st.Artist, st.Title, st.Version, st.Bpm, st.CS, st.AR, st.OD, st.HP, st.SM));
            var sr = StarCalc.Compute(bm);
            sb.AppendLine(string.Format(ci, "etoiles estimees : {0:0.00}* (aim {1:0.00}, vitesse {2:0.00}) - precision typique +-0.1 a 2*, +-0.2 a 5*, +-0.4 a 9*", sr.Stars, sr.Aim, sr.Speed));
            sb.AppendLine(string.Format(ci, "objets {0} (cercles {1}, sliders {2}, spinners {3})  duree {4:0}s  objets/s {5:0.00} (pic 5s {6:0.0})", st.Objects, st.Circles, st.Sliders, st.Spinners, st.DrainSec, st.Nps, st.PeakNps));
            sb.AppendLine(string.Format(ci, "style detecte : {0}  combo moyen {1:0.0}  NC sur temps fort {2:P0}", st.Style, st.AvgCombo, st.NcDownbeat));
            sb.AppendLine(string.Format(ci, "streams : bursts(3-5) {0}, 6-8 {1}, 9-16 {2}, 17-32 {3}, >32 {4} ; plus long {5} ; espacement median {6:0.00}r ({7:0}px) ; formes lin/courbe/zigzag/empile {8}/{9}/{10}/{11}",
                st.Bursts, st.ShortStreams, st.Streams, st.LongStreams, st.DeathStreams, st.LongestStream, double.IsNaN(st.StreamDistR) ? 0 : st.StreamDistR, double.IsNaN(st.StreamDistR) ? 0 : st.StreamDistR * r, st.StreamLinear, st.StreamCurved, st.StreamZigzag, st.StreamStacked));
            sb.AppendLine(string.Format(ci, "jumps 1/2 : {0} ecarts ; distance mediane {1:0.0}r ({2:0}px) ; max {3:0}px ; cross-screen {4} ; plus longue chaine {5} ; angles <40/40-75/75-105/105-150/>150 = {6}",
                st.JumpGaps, double.IsNaN(st.JumpDistR) ? 0 : st.JumpDistR, double.IsNaN(st.JumpDistR) ? 0 : st.JumpDistR * r, st.MaxJump, st.CrossScreen, st.LongestJumpChain, string.Join("/", st.JumpAngles.Select(x => x.ToString()).ToArray())));
            sb.AppendLine(string.Format(ci, "sliders : kick {0}, buzz {1}, reverse {2} ; courbes L/B/P {3}/{4}/{5}", st.Kick, st.Buzz, st.Repeat, st.CurveL, st.CurveB, st.CurveP));
            sb.AppendLine("rythme : " + string.Join(", ", st.SnapShare.Where(kv => kv.Value > 0.005).OrderByDescending(kv => kv.Value).Select(kv => kv.Key + " " + kv.Value.ToString("P0", ci)).ToArray()));
            sb.AppendLine("hors terrain : cercles " + oob + ", sliders " + sliderOob + (sliderOob > 0 ? " -> ms : " + string.Join(", ", bm.Objects.Where(o => o.IsSlider && o.Path != null && o.Path.Any(v => v.X < -16 || v.X > 528 || v.Y < -16 || v.Y > 400)).Take(12).Select(o => Math.Round(o.Time).ToString()).ToArray()) : ""));
            double preempt = bm.AR < 5 ? 1200 + 600 * (5 - bm.AR) / 5 : 1200 - 750 * (bm.AR - 5) / 5;
            int clashes = 0; var clashTimes = new List<string>();
            var objs = bm.Objects.Where(o => !o.IsSpinner).ToList();
            for (int i = 0; i < objs.Count; i++)
                for (int j = i + 2; j < objs.Count && objs[j].Time - objs[i].EndTime < preempt; j++)
                {
                    if ((objs[j].Pos - objs[i].Pos).Len < r * 0.9 || (objs[j].Pos - objs[i].EndPos).Len < r * 0.9)
                    { clashes++; if (clashTimes.Count < 12) clashTimes.Add(Math.Round(objs[j].Time).ToString()); }
                }
            sb.AppendLine("chevauchements involontaires (notes non consecutives visibles en meme temps a moins de 0.9r) : " + clashes + (clashes > 0 ? " -> ms : " + string.Join(", ", clashTimes.ToArray()) : ""));
            int breaks = bm.EventsRaw.Count(e => e.Trim().StartsWith("2,") || e.Trim().StartsWith("Break,"));
            sb.AppendLine("pauses (breaks) : " + breaks);
            return sb.ToString();
        }
    }
}

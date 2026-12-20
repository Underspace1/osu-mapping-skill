using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace AudioTools
{
    // ---------- Media Foundation : décodage MP3 -> PCM 16 bits ----------
    [ComImport, Guid("2cd2d921-c447-44a7-a13c-4adabfc247e3"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMFAttributes
    {
        void GetItem(); void GetItemType(); void CompareItem(); void Compare();
        [PreserveSig] int GetUINT32([In] ref Guid key, out int value);
        void GetUINT64(); void GetDouble(); void GetGUID(); void GetStringLength(); void GetString();
        void GetAllocatedString(); void GetBlobSize(); void GetBlob(); void GetAllocatedBlob(); void GetUnknown();
        void SetItem(); void DeleteItem(); void DeleteAllItems();
        [PreserveSig] int SetUINT32([In] ref Guid key, int value);
        void SetUINT64(); void SetDouble();
        [PreserveSig] int SetGUID([In] ref Guid key, [In] ref Guid value);
        void SetString(); void SetBlob(); void SetUnknown(); void LockStore(); void UnlockStore();
        void GetCount(); void GetItemByIndex(); void CopyAllItems();
    }

    [ComImport, Guid("44ae0fa8-ea31-4109-8d2e-4cae4997c555"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMFMediaType
    {
        void GetItem(); void GetItemType(); void CompareItem(); void Compare();
        [PreserveSig] int GetUINT32([In] ref Guid key, out int value);
        void GetUINT64(); void GetDouble(); void GetGUID(); void GetStringLength(); void GetString();
        void GetAllocatedString(); void GetBlobSize(); void GetBlob(); void GetAllocatedBlob(); void GetUnknown();
        void SetItem(); void DeleteItem(); void DeleteAllItems();
        [PreserveSig] int SetUINT32([In] ref Guid key, int value);
        void SetUINT64(); void SetDouble();
        [PreserveSig] int SetGUID([In] ref Guid key, [In] ref Guid value);
        void SetString(); void SetBlob(); void SetUnknown(); void LockStore(); void UnlockStore();
        void GetCount(); void GetItemByIndex(); void CopyAllItems();
    }

    [ComImport, Guid("045FA593-8799-42b8-BC8D-8968C6453507"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMFMediaBuffer
    {
        [PreserveSig] int Lock(out IntPtr buf, out int maxLen, out int curLen);
        [PreserveSig] int Unlock();
        [PreserveSig] int GetCurrentLength(out int len);
    }

    [ComImport, Guid("c40a00f2-b93a-4d80-ae8c-5a1c634f58e4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMFSample
    {
        void GetItem(); void GetItemType(); void CompareItem(); void Compare();
        void GetUINT32(); void GetUINT64(); void GetDouble(); void GetGUID(); void GetStringLength(); void GetString();
        void GetAllocatedString(); void GetBlobSize(); void GetBlob(); void GetAllocatedBlob(); void GetUnknown();
        void SetItem(); void DeleteItem(); void DeleteAllItems();
        void SetUINT32(); void SetUINT64(); void SetDouble(); void SetGUID();
        void SetString(); void SetBlob(); void SetUnknown(); void LockStore(); void UnlockStore();
        void GetCount(); void GetItemByIndex(); void CopyAllItems();
        void GetSampleFlags(); void SetSampleFlags(); void GetSampleTime(); void SetSampleTime();
        void GetSampleDuration(); void SetSampleDuration(); void GetBufferCount(); void GetBufferByIndex();
        [PreserveSig] int ConvertToContiguousBuffer(out IMFMediaBuffer buffer);
    }

    [ComImport, Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMFSourceReader
    {
        void GetStreamSelection();
        [PreserveSig] int SetStreamSelection(int stream, bool selected);
        void GetNativeMediaType();
        [PreserveSig] int GetCurrentMediaType(int stream, out IMFMediaType type);
        [PreserveSig] int SetCurrentMediaType(int stream, IntPtr reserved, IMFMediaType type);
        void SetCurrentPosition();
        [PreserveSig] int ReadSample(int stream, int flags, out int actualStream, out int streamFlags, out long timestamp, out IMFSample sample);
    }

    public static class Decoder
    {
        [DllImport("mfplat.dll")] static extern int MFStartup(int version, int flags);
        [DllImport("mfplat.dll")] static extern int MFCreateMediaType(out IMFMediaType type);
        [DllImport("mfreadwrite.dll")] static extern int MFCreateSourceReaderFromURL([MarshalAs(UnmanagedType.LPWStr)] string url, IntPtr attrs, out IMFSourceReader reader);

        static readonly Guid MF_MT_MAJOR_TYPE = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
        static readonly Guid MF_MT_SUBTYPE = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
        static readonly Guid MFMediaType_Audio = new Guid("73647561-0000-0010-8000-00AA00389B71");
        static readonly Guid MFAudioFormat_PCM = new Guid("00000001-0000-0010-8000-00AA00389B71");
        static readonly Guid MF_MT_AUDIO_NUM_CHANNELS = new Guid("37e48bf5-645e-4c5b-89de-ada9e29b696a");
        static readonly Guid MF_MT_AUDIO_SAMPLES_PER_SECOND = new Guid("5faeeae7-0290-4c31-9e8a-c534f68d9dba");
        static readonly Guid MF_MT_AUDIO_BITS_PER_SAMPLE = new Guid("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");

        static void Check(int hr, string what) { if (hr < 0) throw new Exception(what + " hr=0x" + hr.ToString("X8")); }

        // Renvoie un signal mono en float, et la fréquence d'échantillonnage.
        public static float[] DecodeMono(string path, out int sampleRate)
        {
            Check(MFStartup(0x00020070, 0), "MFStartup");
            IMFSourceReader reader;
            Check(MFCreateSourceReaderFromURL(path, IntPtr.Zero, out reader), "SourceReader");
            const int FIRST_AUDIO = unchecked((int)0xFFFFFFFD);
            const int ALL = unchecked((int)0xFFFFFFFE);
            reader.SetStreamSelection(ALL, false);
            reader.SetStreamSelection(FIRST_AUDIO, true);
            IMFMediaType mt; Check(MFCreateMediaType(out mt), "MediaType");
            Guid k1 = MF_MT_MAJOR_TYPE, v1 = MFMediaType_Audio, k2 = MF_MT_SUBTYPE, v2 = MFAudioFormat_PCM, k3 = MF_MT_AUDIO_BITS_PER_SAMPLE;
            mt.SetGUID(ref k1, ref v1); mt.SetGUID(ref k2, ref v2); mt.SetUINT32(ref k3, 16);
            Check(reader.SetCurrentMediaType(FIRST_AUDIO, IntPtr.Zero, mt), "SetCurrentMediaType");
            IMFMediaType cur; Check(reader.GetCurrentMediaType(FIRST_AUDIO, out cur), "GetCurrentMediaType");
            Guid kc = MF_MT_AUDIO_NUM_CHANNELS, ks = MF_MT_AUDIO_SAMPLES_PER_SECOND;
            int ch, sr; cur.GetUINT32(ref kc, out ch); cur.GetUINT32(ref ks, out sr);
            sampleRate = sr;
            var outList = new List<float>(sr * 300);
            while (true)
            {
                int actual, flags; long ts; IMFSample sample;
                Check(reader.ReadSample(FIRST_AUDIO, 0, out actual, out flags, out ts, out sample), "ReadSample");
                if (sample != null)
                {
                    IMFMediaBuffer buf; sample.ConvertToContiguousBuffer(out buf);
                    IntPtr p; int max, len; buf.Lock(out p, out max, out len);
                    var bytes = new byte[len]; Marshal.Copy(p, bytes, 0, len); buf.Unlock();
                    int frames = len / (2 * ch);
                    for (int i = 0; i < frames; i++)
                    {
                        int s = 0; for (int c = 0; c < ch; c++) s += BitConverter.ToInt16(bytes, (i * ch + c) * 2);
                        outList.Add(s / (32768f * ch));
                    }
                    Marshal.ReleaseComObject(buf); Marshal.ReleaseComObject(sample);
                }
                if ((flags & 2) != 0) break; // END_OF_STREAM
            }
            return outList.ToArray();
        }
    }

    // ---------- Analyse : BPM, offset, structure ----------
    public static class Analyzer
    {
        static void Fft(double[] re, double[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1; for (; (j & bit) != 0; bit >>= 1) j ^= bit; j ^= bit;
                if (i < j) { double t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -2 * Math.PI / len; double wr = Math.Cos(ang), wi = Math.Sin(ang);
                for (int i = 0; i < n; i += len)
                {
                    double cr = 1, ci = 0;
                    for (int k = 0; k < len / 2; k++)
                    {
                        int a = i + k, b = i + k + len / 2;
                        double xr = re[b] * cr - im[b] * ci, xi = re[b] * ci + im[b] * cr;
                        re[b] = re[a] - xr; im[b] = im[a] - xi; re[a] += xr; im[a] += xi;
                        double t = cr * wr - ci * wi; ci = cr * wi + ci * wr; cr = t;
                    }
                }
            }
        }

        // Enveloppes d'attaque par bande (flux spectral), hop en secondes.
        public class Env { public double hop; public double[] all, low, mid, high, rms; }

        public static Env Envelopes(float[] x, int sr)
        {
            int N = 1024, hop = 256; int frames = (x.Length - N) / hop;
            var e = new Env { hop = (double)hop / sr, all = new double[frames], low = new double[frames], mid = new double[frames], high = new double[frames], rms = new double[frames] };
            var win = new double[N]; for (int i = 0; i < N; i++) win[i] = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / N);
            var prev = new double[N / 2];
            double binHz = (double)sr / N;
            int lowMax = (int)(150 / binHz), midMax = (int)(2500 / binHz);
            var re = new double[N]; var im = new double[N];
            for (int f = 0; f < frames; f++)
            {
                double ss = 0;
                for (int i = 0; i < N; i++) { double v = x[f * hop + i]; ss += v * v; re[i] = v * win[i]; im[i] = 0; }
                e.rms[f] = Math.Sqrt(ss / N);
                Fft(re, im);
                double a = 0, l = 0, m = 0, h = 0;
                for (int k = 1; k < N / 2; k++)
                {
                    double mag = Math.Log(1 + 100 * Math.Sqrt(re[k] * re[k] + im[k] * im[k]));
                    double d = mag - prev[k]; prev[k] = mag;
                    if (d > 0) { a += d; if (k <= lowMax) l += d; else if (k <= midMax) m += d; else h += d; }
                }
                e.all[f] = a; e.low[f] = l; e.mid[f] = m; e.high[f] = h;
            }
            return e;
        }

        static double At(double[] env, double hop, double t)
        {
            double p = t / hop; int i = (int)p; if (i < 0 || i + 1 >= env.Length) return 0;
            // max sur un petit voisinage (±1 trame) pour tolérer l'imprécision
            double best = 0; for (int j = Math.Max(0, i - 1); j <= Math.Min(env.Length - 1, i + 2); j++) best = Math.Max(best, env[j]);
            return best;
        }

        static double[] Normalize(double[] v)
        {
            // soustrait une moyenne glissante (~0.5 s) pour garder les pics
            int w = 40; var o = new double[v.Length]; double s = 0;
            for (int i = 0; i < v.Length; i++)
            {
                s += v[i]; if (i >= w) s -= v[i - w];
                double mean = s / Math.Min(i + 1, w); o[i] = Math.Max(0, v[i] - mean);
            }
            return o;
        }

        public static string Run(string path, double bpmMin, double bpmMax)
        {
            int sr; var x = Decoder.DecodeMono(path, out sr);
            var sb = new StringBuilder();
            double dur = (double)x.Length / sr;
            sb.AppendLine(string.Format("Audio : {0:F1} s, {1} Hz", dur, sr));
            var e = Envelopes(x, sr);
            var on = Normalize(e.all); var lo = Normalize(e.low); var hi = Normalize(e.high); var mi = Normalize(e.mid);

            // BPM : score de peigne (moyenne de l'enveloppe aux temps) maximisé sur la phase
            Func<double, double, double> comb = (bpm, ph0) =>
            {
                double beat = 60.0 / bpm, s = 0; int n = 0;
                for (double t = ph0; t < dur - 0.1; t += beat) { s += At(on, e.hop, t) + 0.5 * At(on, e.hop, t + beat / 2); n++; }
                return s / Math.Max(1, n);
            };
            Func<double, double[]> bestPhase = bpm =>
            {
                double beat = 60.0 / bpm, best = -1, bp = 0;
                for (double ph = 0; ph < beat; ph += 0.002) { double s = comb(bpm, ph); if (s > best) { best = s; bp = ph; } }
                return new[] { best, bp };
            };
            var cands = new List<double[]>();
            for (double bpm = bpmMin; bpm <= bpmMax; bpm += 0.5) { var r = bestPhase(bpm); cands.Add(new[] { bpm, r[0], r[1] }); }
            var top = cands.OrderByDescending(c => c[1]).Take(5).ToList();
            sb.AppendLine("Candidats BPM (pas 0.5) : " + string.Join(", ", top.Select(c => string.Format("{0:F1} ({1:F3})", c[0], c[1]))));
            double bestBpm = top[0][0], bestScore = -1, bestPh = 0;
            for (double bpm = top[0][0] - 0.6; bpm <= top[0][0] + 0.6; bpm += 0.02)
            {
                var r = bestPhase(bpm); if (r[0] > bestScore) { bestScore = r[0]; bestBpm = bpm; bestPh = r[1]; }
            }
            // Arrondi : beaucoup de morceaux sont à BPM entier
            double rounded = Math.Round(bestBpm);
            var rr = bestPhase(rounded);
            sb.AppendLine(string.Format("BPM fin : {0:F2} (score {1:F4}) ; BPM entier {2} (score {3:F4})", bestBpm, bestScore, rounded, rr[0]));
            if (rr[0] >= bestScore * 0.985) { bestBpm = rounded; bestPh = rr[1]; }
            double beatS = 60.0 / bestBpm;

            // Phase affinée sur la grosse caisse (bande basse), à la ms
            double bestK = -1, kph = bestPh;
            for (double ph = bestPh - 0.03; ph <= bestPh + 0.03; ph += 0.0005)
            {
                double s = 0; for (double t = ph; t < dur - 0.1; t += beatS) s += At(lo, e.hop, t) + At(on, e.hop, t);
                if (s > bestK) { bestK = s; kph = ph; }
            }
            // compensation : le pic de flux arrive ~ une demi-fenêtre après l'attaque
            double latency = FluxDelay;
            double phase = kph - latency; while (phase < 0) phase += beatS;
            sb.AppendLine(string.Format("Temps : {0:F2} BPM, phase {1:F1} ms (beat = {2:F2} ms)", bestBpm, phase * 1000, beatS * 1000));

            // Temps fort : le downbeat (1 parmi 4) qui donne les plus grosses ruptures d'énergie aux frontières de 4/8 mesures
            int nBeats = (int)((dur - phase) / beatS);
            var beatEnergy = new double[nBeats];
            for (int b = 0; b < nBeats; b++)
            {
                double t0 = phase + b * beatS; int f0 = (int)(t0 / e.hop), f1 = (int)((t0 + beatS) / e.hop); double s = 0; int n = 0;
                for (int f = f0; f < f1 && f < e.rms.Length; f++) { s += e.rms[f]; n++; } beatEnergy[b] = n > 0 ? s / n : 0;
            }
            double bestD = -1; int down = 0;
            for (int d = 0; d < 4; d++)
            {
                double s = 0;
                for (int b = d + 4; b + 4 < nBeats; b += 4)
                {
                    double before = (beatEnergy[b - 1] + beatEnergy[b - 2]) / 2, after = (beatEnergy[b] + beatEnergy[b + 1]) / 2;
                    s += Math.Abs(after - before) + 0.5 * At(lo, e.hop, phase + b * beatS);
                }
                if (s > bestD) { bestD = s; down = d; }
            }
            double offset = phase + down * beatS; while (offset - 4 * beatS >= 0) offset -= 4 * beatS;
            sb.AppendLine(string.Format("Offset (1er temps fort) : {0:F0} ms", offset * 1000));

            // Tableau par mesure
            sb.AppendLine();
            sb.AppendLine("mes   ms      rms   kick  snare  hat | grille 1/4 (onsets forts : X fort, x moyen, . faible)");
            double gMax = on.Max() * 0.35;
            int measures = (int)((dur - offset) / (4 * beatS));
            double rmsMax = e.rms.Max();
            for (int m = 0; m < measures; m++)
            {
                double t0 = offset + m * 4 * beatS;
                int f0 = (int)(t0 / e.hop), f1 = (int)((t0 + 4 * beatS) / e.hop);
                double r = 0; int n = 0; for (int f = f0; f < f1 && f < e.rms.Length; f++) { r += e.rms[f]; n++; } r = n > 0 ? r / n / rmsMax : 0;
                double k = 0, sn = 0, hh = 0;
                var grid = new StringBuilder();
                for (int q = 0; q < 16; q++)
                {
                    double t = t0 + q * beatS / 4 + latency;
                    double v = At(on, e.hop, t);
                    if (q % 4 == 0) k += At(lo, e.hop, t);
                    if (q % 8 == 4) sn += At(mi, e.hop, t);
                    if (q % 2 == 1) hh += At(hi, e.hop, t);
                    grid.Append(v > gMax ? 'X' : v > gMax * 0.45 ? 'x' : '.');
                    if (q % 4 == 3 && q < 15) grid.Append('|');
                }
                sb.AppendLine(string.Format("m{0:D3} {1,7:F0} {2,5:F2} {3,6:F1} {4,6:F1} {5,5:F1} | {6}", m, t0 * 1000, r, k / 4, sn / 2, hh / 8, grid));
            }
            return sb.ToString();
        }

        // ---------- Alignement d'une map trouvée en ligne sur l'audio de l'utilisateur ----------
        // Décalage (s) entre le temps d'un événement et la trame où son flux spectral culmine (mesuré sur des maps classées).
        // Mesure (dec. 2026) sur 13 maps classees calees sur leur propre mp3 : mediane +41 ms, dispersion ~ +-20 ms
        // (delai d'encodeur mp3, offsets des mappeurs). En dessous de SameTimingMs, on considere que la map est deja calee.
        public static double FluxDelay = 0.041;
        public static double SameTimingMs = 25;
        // Decalage impose (ms) apres verification humaine / structurelle ; NaN = automatique
        public static double ForcedShift = double.NaN;
        public static List<double[]> LastRows;
        // Regle de decision calibree (dec. 2026) sur 16 maps de la bibliotheque calees sur leur propre audio (verite = 0) :
        //   meilleur score d'attaques seul : 15/16 ; hitsounds : 2/16 (inutilisables) ; marche d'energie au kiai : 11/16 seule,
        //   mais elle resout le seul cas ou deux candidats sont a moins de 1 % -> regle ci-dessous : 16/16.
        public static double AlignDecision(List<double[]> rows, int nKiai, int nHs)
        {
            double top = rows.Max(r => r[2]);
            var close = rows.Where(r => r[2] >= top - 0.01).ToList();
            if (close.Count > 1 && nKiai >= 2) return close.OrderByDescending(r => r[3]).First()[1];
            return rows.OrderByDescending(r => r[2]).First()[1];
        }

        // Debuts de kiai (ms) d'un .osu
        static List<double> KiaiStarts(string[] lines)
        {
            var res = new List<double>(); bool inTp = false, prev = false;
            foreach (var raw in lines)
            {
                var l = raw.Trim();
                if (l.StartsWith("[")) { inTp = l == "[TimingPoints]"; continue; }
                if (!inTp || l.Length == 0) continue;
                var p = l.Split(','); if (p.Length < 8) continue;
                int fx; if (!int.TryParse(p[7], out fx)) continue;
                bool k = (fx & 1) != 0;
                if (k && !prev) res.Add(double.Parse(p[0], ci));
                prev = k;
            }
            return res;
        }

        static System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;

        // Renvoie les temps (ms) des cercles / têtes de sliders d'un .osu
        static List<double> ObjectTimes(string[] lines)
        {
            var res = new List<double>(); bool inHo = false;
            foreach (var raw in lines)
            {
                var l = raw.Trim();
                if (l.StartsWith("[")) { inHo = l == "[HitObjects]"; continue; }
                if (!inHo || l.Length == 0) continue;
                var p = l.Split(','); if (p.Length < 4) continue;
                int type; if (!int.TryParse(p[3], out type)) continue;
                if ((type & 1) != 0 || (type & 2) != 0) res.Add(double.Parse(p[2], ci));
            }
            return res;
        }

        // Temps des objets portant un hitsound donne (2 whistle, 4 finish, 8 clap)
        static List<double> HitsoundTimes(string[] lines, int mask)
        {
            var res = new List<double>(); bool inHo = false;
            foreach (var raw in lines)
            {
                var l = raw.Trim();
                if (l.StartsWith("[")) { inHo = l == "[HitObjects]"; continue; }
                if (!inHo || l.Length == 0) continue;
                var p = l.Split(','); if (p.Length < 5) continue;
                int type, hs; if (!int.TryParse(p[3], out type) || !int.TryParse(p[4], out hs)) continue;
                if (((type & 1) != 0 || (type & 2) != 0) && (hs & mask) != 0) res.Add(double.Parse(p[2], ci));
            }
            return res;
        }

        public static string Align(string audioPath, string osuPath, string outPath, string audioName, double window)
        { return AlignSet(audioPath, new[] { osuPath }, new[] { outPath }, audioName, window); }

        public static string AlignSet(string audioPath, string[] osuPaths, string outDir, string audioName, double window)
        { return AlignSet(audioPath, osuPaths, osuPaths.Select(p => Path.Combine(outDir, Path.GetFileName(p))).ToArray(), audioName, window); }

        // Calage conjoint de plusieurs diffs du MEME set (meme fichier audio -> meme transformation)
        public static string AlignSet(string audioPath, string[] osuPaths, string[] outPaths, string audioName, double window)
        {
            var sb = new StringBuilder();
            int sr; var x = Decoder.DecodeMono(audioPath, out sr);
            double dur = (double)x.Length / sr;
            var e = Envelopes(x, sr); var on = Normalize(e.all);
            var allLines = osuPaths.Select(p => File.ReadAllLines(p)).ToList();
            var lines = allLines[0];
            var times = allLines.SelectMany(ls => ObjectTimes(ls)).OrderBy(v => v).ToList();
            if (osuPaths.Length > 1) sb.AppendLine("Calage conjoint de " + osuPaths.Length + " diffs : " + string.Join(", ", osuPaths.Select(p => Path.GetFileName(p)).ToArray()));
            if (times.Count < 20) return "Trop peu d'objets dans la map pour aligner.";
            // BPM de la map (1er point rouge)
            double refBpm = 0;
            { bool inTp = false; foreach (var raw in lines) { var l = raw.Trim(); if (l.StartsWith("[")) { inTp = l == "[TimingPoints]"; continue; } if (!inTp || l.Length == 0) continue; var p = l.Split(','); double bl; if (p.Length > 1 && double.TryParse(p[1], System.Globalization.NumberStyles.Float, ci, out bl) && bl > 0) { refBpm = 60000 / bl; break; } } }
            // Transformation t -> t*k + s : k = rapport de tempo (version plus lente/rapide), s = decalage (ms)
            Func<IList<double>, double, double, double> score = (ts, k, s) =>
            {
                double sum = 0; int n = 0;
                foreach (var t in ts) { double tt = (t * k + s) / 1000.0 + FluxDelay; if (tt < 0 || tt > dur) continue; sum += At(on, e.hop, tt); n++; }
                return n > 0 ? sum / n : 0;
            };
            var sub = times.Where((t, i) => i % 2 == 0).ToList();
            double bestK = 1, bestS = 0, bestV = -1;
            var kList = new List<double> { 1.0 }; for (double k = 0.95; k <= 1.0501; k += 0.0005) kList.Add(k);
            foreach (var k in kList) for (double s = -window; s <= window; s += 5) { double v = score(sub, k, s); if (v > bestV) { bestV = v; bestK = k; bestS = s; } }
            if (bestK != 1.0)
            {   // affinage du tempo
                double k0 = bestK, s0 = bestS;
                for (double k = k0 - 0.0006; k <= k0 + 0.0006; k += 0.00002) for (double s = s0 - 40; s <= s0 + 40; s += 2) { double v = score(times, k, s); if (v > bestV) { bestV = v; bestK = k; bestS = s; } }
            }
            // un tempo a moins de 0.03 % de 1 = meme vitesse (derive < 50 ms sur 3 min)
            if (Math.Abs(bestK - 1) < 0.0003) bestK = 1;
            double K = bestK;
            var scores = new List<KeyValuePair<double, double>>();
            for (double s = -window; s <= window; s += 1) scores.Add(new KeyValuePair<double, double>(s, score(times, K, s)));
            var ordered = scores.OrderByDescending(q => q.Value).ToList();
            double best = ordered[0].Key;
            var vals = scores.Select(q => q.Value).OrderBy(v => v).ToList();
            double median = vals[vals.Count / 2];
            double conf = median > 0 ? ordered[0].Value / median : 0;
            sb.AppendLine(string.Format(ci, "Audio {0:F1} s | map : {1} objets, {2:0.##} BPM, dernier objet a {3:F1} s", dur, times.Count, refBpm, times.Last() / 1000));
            if (K != 1) sb.AppendLine(string.Format(ci, "Tempo : la version de ce fichier va a x{0:0.0000} de celle de la map -> {1:0.##} BPM ici au lieu de {2:0.##} (map etiree en consequence)", 1 / K, refBpm / K, refBpm));
            else sb.AppendLine("Tempo : identique a la map.");
            var others = new List<KeyValuePair<double, double>>();
            foreach (var q in ordered) { if (others.Count >= 3) break; if (Math.Abs(q.Key - best) < 40 || others.Any(o => Math.Abs(o.Key - q.Key) < 40)) continue; others.Add(q); }
            // Departage des decalages a un nombre entier de temps du meilleur (musique reguliere : pics presque egaux).
            // Chaque critere est calcule pour b = -3..+3 temps ; la regle de decision est calibree sur des maps classees
            // calees sur leur propre audio (verite connue, voir AlignDecision).
            {
                double beatMs = refBpm > 0 ? 60000 / refBpm * K : 345;
                var kiais = allLines.SelectMany(ls => KiaiStarts(ls)).Distinct().ToList();
                var claps = allLines.SelectMany(ls => HitsoundTimes(ls, 8)).ToList(); var fins = allLines.SelectMany(ls => HitsoundTimes(ls, 4)).ToList();
                var mi = Normalize(e.mid); var hi = Normalize(e.high);
                Func<double[], double, double, double> meanRaw = (env, t0, t1) => { int i0 = Math.Max(0, (int)(t0 / e.hop)), i1 = Math.Min(env.Length - 1, (int)(t1 / e.hop)); double s = 0; int n = 0; for (int i = i0; i <= i1; i++) { s += env[i]; n++; } return n > 0 ? s / n : 0; };
                Func<double[], double, double> stepAt = (env, s) =>
                {
                    if (kiais.Count == 0) return 0; double acc = 0; int n = 0; double w = beatMs / 1000.0;
                    foreach (var kt in kiais) { double t0 = (kt * K + s) / 1000.0; if (t0 - w < 0 || t0 + w > dur) continue; acc += Math.Log((meanRaw(env, t0, t0 + w) + 1e-9) / (meanRaw(env, t0 - w, t0) + 1e-9)); n++; }
                    return n > 0 ? acc / n : 0;
                };
                Func<double[], IList<double>, double, double> bandAt = (env, ts, s) => ts.Count == 0 ? 0 : ts.Average(t => At(env, e.hop, (t * K + s) / 1000.0 + FluxDelay));
                Func<double, double> hsScore = s =>
                {
                    double v = 0;
                    if (claps.Count >= 20) v += bandAt(mi, claps, s) / Math.Max(1e-9, bandAt(mi, times, s));
                    if (fins.Count >= 8) v += bandAt(hi, fins, s) / Math.Max(1e-9, bandAt(hi, times, s));
                    return v;
                };
                var rows = new List<double[]>(); // b, s, attaques, marche rms, marche basses, hitsounds
                for (int b = -3; b <= 3; b++)
                {
                    double s2 = best + b * beatMs; if (s2 < -window - 1 || s2 > window + 1) continue;
                    // affinage local (+-15 ms) pour comparer chaque candidat a son propre pic
                    double bs = s2, bv = -1; for (double q = s2 - 15; q <= s2 + 15; q += 1) { double v = score(times, K, q); if (v > bv) { bv = v; bs = q; } }
                    rows.Add(new[] { b, bs, bv / ordered[0].Value, stepAt(e.rms, bs), stepAt(e.low, bs), hsScore(bs) });
                }
                LastRows = rows;
                sb.AppendLine(string.Format(ci, "Candidats a un nombre entier de temps ({0} kiai, {1} claps, {2} finishes) :", kiais.Count, claps.Count, fins.Count));
                foreach (var r in rows) sb.AppendLine(string.Format(ci, "   {0,2:+0;-0;0} temps : {1,6:+0;-0;0} ms | attaques {2:F3} | marche d'energie au kiai {3:+0.00;-0.00} | basses {4:+0.00;-0.00} | hitsounds {5:F3}", r[0], r[1], r[2], r[3], r[4], r[5]));
                double pickS = AlignDecision(rows, kiais.Count, claps.Count + fins.Count);
                if (Math.Abs(pickS - best) > 1) sb.AppendLine(string.Format(ci, "-> retenu : {0:+0;-0;0} ms", pickS));
                best = pickS;
                var att = rows.Select(r => r[2]).OrderByDescending(v => v).ToList();
                if (att.Count > 1 && att[0] - att[1] < 0.015) sb.AppendLine("ATTENTION : deux candidats a moins de 1.5 % -> temps fort incertain a +-1 temps : croiser avec un autre set (kiai aux memes ms) et faire verifier en jeu.");
            }
            sb.AppendLine(string.Format(ci, "Decalage optimal : {0:+0;-0;0} ms (score {1:F2}, {2:F1}x la mediane){3}", best, ordered[0].Value, conf,
                others.Count > 0 ? " | autres pics : " + string.Join(", ", others.Select(o => string.Format(ci, "{0:+0;-0;0} ms ({1:F2})", o.Key, o.Value)).ToArray()) : ""));
            if (!double.IsNaN(ForcedShift)) { sb.AppendLine(string.Format(ci, "Decalage impose (-Shift) : {0:+0;-0;0} ms (automatique : {1:+0;-0;0} ms)", ForcedShift, best)); best = ForcedShift; }
            {
                // repere pour comparer des maps de mappeurs differents : position des temps forts et des kiai apres calage
                double r0 = double.NaN; bool inTp = false;
                foreach (var raw in lines) { var l = raw.Trim(); if (l.StartsWith("[")) { inTp = l == "[TimingPoints]"; continue; } if (!inTp || l.Length == 0) continue; var p = l.Split(','); double bl; if (p.Length > 1 && double.TryParse(p[1], System.Globalization.NumberStyles.Float, ci, out bl) && bl > 0) { r0 = double.Parse(p[0], ci) * K + best; break; } }
                double measMs = refBpm > 0 ? 4 * 60000 / refBpm * K : 0;
                if (!double.IsNaN(r0) && measMs > 0)
                {
                    double ph = ((r0 % measMs) + measMs) % measMs;
                    var ks = allLines.SelectMany(ls => KiaiStarts(ls)).Distinct().OrderBy(v => v).Select(v => (v * K + best).ToString("0", ci)).ToArray();
                    sb.AppendLine(string.Format(ci, "Apres calage : temps forts de la map a {0:F0} ms (modulo une mesure de {1:F0} ms){2}", ph, measMs, ks.Length > 0 ? " ; debuts de kiai : " + string.Join(", ", ks) + " ms" : " ; pas de kiai"));
                }
            }
            int third = times.Count / 3;
            Func<IList<double>, double> localBest = ts => { double b = best, bv = -1; for (double s = best - 80; s <= best + 80; s += 1) { double v = score(ts, K, s); if (v > bv) { bv = v; b = s; } } return b; };
            double dStart = localBest(times.Take(third).ToList()), dEnd = localBest(times.Skip(2 * third).ToList());
            sb.AppendLine(string.Format(ci, "Decalage local : debut {0:+0;-0;0} ms, fin {1:+0;-0;0} ms", dStart, dEnd));
            bool ok = true;
            if (conf < 1.6) { ok = false; sb.AppendLine("ATTENTION : alignement peu net -> ce n'est probablement pas le meme montage (ou le rythme de la map ne suit pas les attaques). Comparer avec 'audio'."); }
            if (Math.Abs(dEnd - dStart) > 25) { ok = false; sb.AppendLine(string.Format(ci, "ATTENTION : derive de {0:F0} ms entre le debut et la fin malgre l'etirement -> montage different (coupes, tempo variable). Ne pas utiliser cette map telle quelle.", dEnd - dStart)); }
            double lastT = times.Last() * K + best;
            if (lastT / 1000 > dur + 1) { sb.AppendLine("ATTENTION : la map depasse la fin de l'audio -> version plus longue que ce fichier."); }
            else if (lastT / 1000 < dur - 30) sb.AppendLine(string.Format(ci, "Note : la map s'arrete {0:F0} s avant la fin de l'audio (cut / TV size ?).", dur - lastT / 1000));

            int sh = (int)Math.Round(best);
            if (K == 1 && Math.Abs(best) <= SameTimingMs)
            {
                sh = 0;
                sb.AppendLine(string.Format(ci, "-> ecart de {0:F0} ms, dans la marge de mesure (+-{1:F0} ms) : meme calage que la map, timing garde tel quel.", best, SameTimingMs));
            }
            else sb.AppendLine(string.Format(ci, "-> copie {0}decalee de {1:+0;-0;0} ms. Precision ~ +-20 ms : faire verifier l'offset dans l'editeur.", K != 1 ? "etiree et " : "", sh));
            Func<double, double> T = tv => tv * K + sh;
            Func<string, string> Ti = str => ((int)Math.Round(T(double.Parse(str, ci)))).ToString(ci);
            for (int fi = 0; fi < osuPaths.Length; fi++)
            {
                lines = allLines[fi]; string outPath = outPaths[fi];
                if (string.IsNullOrEmpty(outPath)) continue;
                var outL = new List<string>(); string sec = "";
                foreach (var raw in lines)
                {
                    var l = raw; var t = raw.Trim();
                    if (t.StartsWith("[")) { sec = t; outL.Add(l); continue; }
                    if (sec == "[General]" && t.StartsWith("AudioFilename:") && audioName != null) l = "AudioFilename: " + audioName;
                    else if (sec == "[General]" && t.StartsWith("PreviewTime:")) { int pv; if (int.TryParse(t.Substring(12).Trim(), out pv) && pv >= 0) l = "PreviewTime: " + (int)Math.Round(T(pv)); }
                    else if (sec == "[Events]" && t.StartsWith("2,") || sec == "[Events]" && t.StartsWith("Break,")) { var p = t.Split(','); if (p.Length >= 3) { p[1] = Ti(p[1]); p[2] = Ti(p[2]); l = string.Join(",", p); } }
                    else if (sec == "[Events]" && (t.StartsWith("0,0,") || t.StartsWith("Video") || t.StartsWith("1,"))) continue; // fond/video absents
                    else if (sec == "[TimingPoints]" && t.Length > 0) { var p = t.Split(','); double tv; if (double.TryParse(p[0], System.Globalization.NumberStyles.Float, ci, out tv)) { p[0] = T(tv).ToString("0.###", ci); double blv; if (p.Length > 1 && double.TryParse(p[1], System.Globalization.NumberStyles.Float, ci, out blv) && blv > 0) p[1] = (blv * K).ToString("R", ci); l = string.Join(",", p); } }
                    else if (sec == "[HitObjects]" && t.Length > 0)
                    {
                        var p = t.Split(','); int type;
                        if (p.Length >= 4 && int.TryParse(p[3], out type))
                        {
                            p[2] = Ti(p[2]);
                            if ((type & 8) != 0 && p.Length > 5) p[5] = Ti(p[5]);
                            if ((type & 128) != 0 && p.Length > 5) { var q = p[5].Split(':'); q[0] = Ti(q[0]); p[5] = string.Join(":", q); }
                            l = string.Join(",", p);
                        }
                    }
                    else if (sec == "[Editor]" && t.StartsWith("Bookmarks:")) continue;
                    outL.Add(l);
                }
                File.WriteAllLines(outPath, outL.ToArray(), new UTF8Encoding(false));
                sb.AppendLine((ok ? "Copie alignee : " : "Copie alignee (A VERIFIER, voir les avertissements) : ") + outPath);
            }
            return sb.ToString();
        }
    }
}

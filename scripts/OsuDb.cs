// OsuDb.cs - lecture (seule) de osu!.db : etoiles (nomod) calculees par osu! pour chaque difficulte
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace OsuMapping
{
    public class DbEntry
    {
        public string Artist, Title, Creator, Version, OsuFile, Folder, Md5;
        public double Stars = double.NaN; // osu!standard nomod
        public byte Mode; public int DrainSec; public double AR, CS, HP, OD;
        public string Key { get { return (Folder + "\\" + OsuFile).ToLowerInvariant(); } }
    }

    public static class OsuDb
    {
        static string Str(BinaryReader br)
        {
            byte b = br.ReadByte();
            if (b == 0) return "";
            int len = 0, shift = 0;
            while (true) { byte x = br.ReadByte(); len |= (x & 0x7f) << shift; if ((x & 0x80) == 0) break; shift += 7; }
            return Encoding.UTF8.GetString(br.ReadBytes(len));
        }

        static double StarList(BinaryReader br, bool keep)
        {
            int n = br.ReadInt32(); double nomod = double.NaN;
            for (int i = 0; i < n; i++)
            {
                br.ReadByte(); int mods = br.ReadInt32();
                byte t = br.ReadByte(); double v = t == 0x0d ? br.ReadDouble() : br.ReadSingle();
                if (mods == 0) nomod = v;
            }
            return nomod;
        }

        public static List<DbEntry> Read(string path)
        {
            var res = new List<DbEntry>();
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var br = new BinaryReader(fs))
            {
                int version = br.ReadInt32(); br.ReadInt32(); br.ReadBoolean(); br.ReadInt64(); Str(br);
                int count = br.ReadInt32();
                for (int k = 0; k < count; k++)
                {
                    if (version < 20191106) br.ReadInt32();
                    var e = new DbEntry();
                    e.Artist = Str(br); Str(br); e.Title = Str(br); Str(br); e.Creator = Str(br); e.Version = Str(br);
                    Str(br); e.Md5 = Str(br); e.OsuFile = Str(br);
                    br.ReadByte(); br.ReadInt16(); br.ReadInt16(); br.ReadInt16(); br.ReadInt64();
                    if (version < 20140609) { e.AR = br.ReadByte(); e.CS = br.ReadByte(); e.HP = br.ReadByte(); e.OD = br.ReadByte(); }
                    else { e.AR = br.ReadSingle(); e.CS = br.ReadSingle(); e.HP = br.ReadSingle(); e.OD = br.ReadSingle(); }
                    br.ReadDouble();
                    if (version >= 20140609)
                    {
                        e.Stars = StarList(br, true); StarList(br, false); StarList(br, false); StarList(br, false);
                    }
                    e.DrainSec = br.ReadInt32(); br.ReadInt32(); br.ReadInt32();
                    int tp = br.ReadInt32(); br.ReadBytes(tp * 17);
                    br.ReadInt32(); br.ReadInt32(); br.ReadInt32();
                    br.ReadBytes(4); br.ReadInt16(); br.ReadSingle(); e.Mode = br.ReadByte();
                    Str(br); Str(br); br.ReadInt16(); Str(br); br.ReadBoolean(); br.ReadInt64(); br.ReadBoolean();
                    e.Folder = Str(br); br.ReadInt64();
                    br.ReadBoolean(); br.ReadBoolean(); br.ReadBoolean(); br.ReadBoolean(); br.ReadBoolean();
                    if (version < 20140609) br.ReadInt16();
                    br.ReadInt32(); br.ReadByte();
                    res.Add(e);
                }
            }
            return res;
        }

        public static Dictionary<string, DbEntry> ByKey(string path)
        {
            var d = new Dictionary<string, DbEntry>();
            foreach (var e in Read(path)) d[e.Key] = e;
            return d;
        }
    }
}

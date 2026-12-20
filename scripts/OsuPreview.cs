// OsuPreview.cs - dessine les patterns d'une map en PNG (panneaux successifs de N mesures)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;

namespace OsuMapping
{
    public static class Preview
    {
        public static string Render(string osuPath, double fromMs, double toMs, double measuresPerPanel, string pngOut)
        {
            var bm = OsuParser.Parse(osuPath);
            var red = bm.RedAt(fromMs) ?? bm.Timing.First(t => t.Uninherited);
            double panelMs = red.BeatLength * red.Meter * measuresPerPanel;
            if (toMs <= fromMs) toMs = fromMs + panelMs * 6;
            int panels = Math.Max(1, (int)Math.Ceiling((toMs - fromMs) / panelMs));
            panels = Math.Min(panels, 12);
            int cols = Math.Min(3, panels), rows = (int)Math.Ceiling(panels / (double)cols);
            const double S = 0.9; int pw = (int)(512 * S) + 40, ph = (int)(384 * S) + 60;
            using (var bmp = new Bitmap(cols * pw, rows * ph))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.FromArgb(24, 24, 30));
                var font = new Font("Segoe UI", 8f); var big = new Font("Segoe UI", 9f, FontStyle.Bold);
                float rad = (float)(bm.Radius * S);
                for (int p = 0; p < panels; p++)
                {
                    double t0 = fromMs + p * panelMs, t1 = t0 + panelMs;
                    int ox = (p % cols) * pw + 20, oy = (p / cols) * ph + 40;
                    g.DrawRectangle(Pens.DimGray, ox, oy, (float)(512 * S), (float)(384 * S));
                    g.DrawString(string.Format(CultureInfo.InvariantCulture, "{0:0} - {1:0} ms", t0, t1), big, Brushes.White, ox, oy - 30);
                    var objs = bm.Objects.Where(o => o.Time >= t0 - 1 && o.Time < t1 - 1 && !o.IsSpinner).ToList();
                    Func<Vec, PointF> P = v => new PointF((float)(ox + v.X * S), (float)(oy + v.Y * S));
                    // liaisons de mouvement : couleur selon l'ecart (rouge 1/4, jaune 1/2, gris >=1)
                    for (int i = 1; i < objs.Count; i++)
                    {
                        double beats = (objs[i].Time - objs[i - 1].EndTime) / objs[i].BeatLength;
                        Color c = beats <= 0.27 ? Color.FromArgb(200, 255, 90, 90) : beats <= 0.55 ? Color.FromArgb(200, 255, 210, 80) : Color.FromArgb(120, 160, 160, 160);
                        using (var pen = new Pen(c, 1.5f)) g.DrawLine(pen, P(objs[i - 1].EndPos), P(objs[i].Pos));
                    }
                    int combo = 0; int idx = 0;
                    foreach (var o in objs)
                    {
                        if (o.NewCombo || idx == 0) combo = 0; combo++; idx++;
                        float alpha = 90 + 165f * idx / Math.Max(1, objs.Count);
                        if (o.IsSlider && o.Path != null && o.Path.Count > 1)
                        {
                            using (var body = new Pen(Color.FromArgb((int)(alpha * 0.5), 120, 170, 255), rad * 2) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                                g.DrawLines(body, o.Path.Select(P).ToArray());
                            var e = P(o.Path[o.Path.Count - 1]);
                            g.DrawEllipse(Pens.LightSkyBlue, e.X - rad * 0.5f, e.Y - rad * 0.5f, rad, rad);
                            if (o.Slides > 1) g.DrawString("x" + o.Slides, font, Brushes.LightSkyBlue, e.X + rad * 0.5f, e.Y);
                        }
                        var c = P(o.Pos);
                        using (var fill = new SolidBrush(Color.FromArgb((int)alpha, o.NewCombo ? 255 : 230, o.NewCombo ? 140 : 230, o.NewCombo ? 200 : 240)))
                            g.FillEllipse(fill, c.X - rad, c.Y - rad, rad * 2, rad * 2);
                        g.DrawEllipse(Pens.White, c.X - rad, c.Y - rad, rad * 2, rad * 2);
                        g.DrawString(combo.ToString(), font, Brushes.Black, c.X - 5, c.Y - 6);
                    }
                    g.DrawString(objs.Count + " objets  (rouge=1/4, jaune=1/2, gris=1/1+, rose=new combo)", font, Brushes.Gray, ox, oy - 14);
                }
                bmp.Save(pngOut, ImageFormat.Png);
            }
            return "image : " + pngOut + " (" + panels + " panneaux de " + measuresPerPanel + " mesure(s))";
        }
    }
}

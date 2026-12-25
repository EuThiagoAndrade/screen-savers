// Base de desenho: matemática de animação e um "lápis" (G) sobre o DrawingContext do WPF.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace WisThiago
{
    /// <summary>Funções de tempo. Toda cena é função pura do tempo, então tudo passa por aqui.</summary>
    static class M
    {
        public static double Cl(double v, double a, double b) { return v < a ? a : (v > b ? b : v); }
        public static double Cl(double v) { return Cl(v, 0, 1); }
        public static double L(double a, double b, double w) { return a + (b - a) * w; }
        public static double S(double w) { w = Cl(w); return w * w * (3 - 2 * w); }
        /// <summary>Vai de 0 a 1, suave, entre t0 e t1.</summary>
        public static double S(double t, double t0, double t1) { return S((t - t0) / Math.Max(1e-6, t1 - t0)); }
        /// <summary>Vai de 0 a 1, linear, entre t0 e t1.</summary>
        public static double P(double t, double t0, double t1) { return Cl((t - t0) / Math.Max(1e-6, t1 - t0)); }
        /// <summary>Sobe em t0, fica em 1, desce em t1.</summary>
        public static double In(double t, double t0, double t1, double fade = 0.35)
        {
            return Math.Min(S(t, t0, t0 + fade), 1 - S(t, t1 - fade, t1));
        }
        /// <summary>Quadros-chave suaves: t0,v0, t1,v1, ...</summary>
        public static double K(double t, params double[] k)
        {
            if (t <= k[0]) return k[1];
            for (int i = 2; i < k.Length; i += 2)
                if (t < k[i]) return L(k[i - 1], k[i + 1], S(t, k[i - 2], k[i]));
            return k[k.Length - 1];
        }
        public static double KL(double t, params double[] k)
        {
            if (t <= k[0]) return k[1];
            for (int i = 2; i < k.Length; i += 2)
                if (t < k[i]) return L(k[i - 1], k[i + 1], P(t, k[i - 2], k[i]));
            return k[k.Length - 1];
        }
        public static double Back(double w) { w = Cl(w); double c = 1.9; double p = w - 1; return 1 + (c + 1) * p * p * p + c * p * p; }
        /// <summary>Aparece com um pulinho em t0.</summary>
        public static double Pop(double t, double t0, double d = 0.45) { return t < t0 ? 0 : Back((t - t0) / d); }
        /// <summary>Aparece em t0 e some em t1, com pulinho.</summary>
        public static double Pop2(double t, double t0, double t1) { return Pop(t, t0) * (1 - S(t, t1 - 0.25, t1)); }
        public static double Bounce(double w)
        {
            w = Cl(w);
            if (w < 1 / 2.75) return 7.5625 * w * w;
            if (w < 2 / 2.75) { w -= 1.5 / 2.75; return 7.5625 * w * w + .75; }
            if (w < 2.5 / 2.75) { w -= 2.25 / 2.75; return 7.5625 * w * w + .9375; }
            w -= 2.625 / 2.75; return 7.5625 * w * w + .984375;
        }
        /// <summary>Tremida que se apaga sozinha a partir de t0.</summary>
        public static double Wob(double t, double t0, double freq = 14, double damp = 4) { return t < t0 ? 0 : Math.Sin((t - t0) * freq) * Math.Exp(-(t - t0) * damp); }
        /// <summary>Pulo parabólico entre t0 e t1 (0..1..0).</summary>
        public static double Hop(double t, double t0, double t1) { if (t <= t0 || t >= t1) return 0; double w = (t - t0) / (t1 - t0); return 4 * w * (1 - w); }
        public static double R(int seed)
        {
            uint h = (uint)seed * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; h *= 3266489917u; h ^= h >> 16;
            return (h & 0xFFFFFF) / (double)0x1000000;
        }
        public static double R(int seed, double a, double b) { return a + (b - a) * R(seed); }
        public static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        public static uint Mix(uint a, uint b, double w)
        {
            w = Cl(w);
            uint r = (uint)L((a >> 16) & 255, (b >> 16) & 255, w), g = (uint)L((a >> 8) & 255, (b >> 8) & 255, w), bl = (uint)L(a & 255, b & 255, w);
            return (r << 16) | (g << 8) | bl;
        }
    }

    struct Pop : IDisposable
    {
        DrawingContext dc; int n;
        public Pop(DrawingContext d, int k) { dc = d; n = k; }
        public void Dispose() { for (int i = 0; i < n; i++) dc.Pop(); }
    }

    sealed class G
    {
        public const uint N = 0xFFFFFFFF;          // "sem cor"
        public const uint INK = 0x2E1F42;          // o contorno roxo-escuro dos bonequinhos
        public DrawingContext dc;
        public double mr = 1, mg = 1, mb = 1;      // luz ambiente (multiplica as cores)
        public bool Raw;                           // true = cor luminosa, ignora a luz ambiente

        readonly Dictionary<uint, SolidColorBrush> brushes = new Dictionary<uint, SolidColorBrush>();
        readonly Dictionary<ulong, Pen> pens = new Dictionary<ulong, Pen>();
        readonly Dictionary<string, Geometry> paths = new Dictionary<string, Geometry>();
        readonly Dictionary<string, Geometry> texts = new Dictionary<string, Geometry>();
        readonly Dictionary<string, Brush> grads = new Dictionary<string, Brush>();

        public void Ambient(double r, double g, double b) { mr = r; mg = g; mb = b; }

        public Color C(uint c, double a = 1)
        {
            double r = (c >> 16) & 255, g = (c >> 8) & 255, b = c & 255;
            if (!Raw) { r *= mr; g *= mg; b *= mb; }
            return Color.FromArgb((byte)(M.Cl(a) * 255), (byte)M.Cl(r, 0, 255), (byte)M.Cl(g, 0, 255), (byte)M.Cl(b, 0, 255));
        }
        static uint Key(Color c) { return ((uint)c.A << 24) | ((uint)c.R << 16) | ((uint)c.G << 8) | c.B; }

        public Brush B(uint c, double a = 1)
        {
            if (c == N || a <= 0.003) return null;
            Color k = C(c, a); uint key = Key(k);
            SolidColorBrush b;
            if (!brushes.TryGetValue(key, out b))
            {
                if (brushes.Count > 6000) brushes.Clear();
                b = new SolidColorBrush(k); b.Freeze(); brushes[key] = b;
            }
            return b;
        }
        public Pen Pn(uint c, double w, double a = 1)
        {
            if (c == N || w <= 0 || a <= 0.003) return null;
            Color k = C(c, a); ulong key = ((ulong)Key(k) << 32) | (ulong)(uint)(w * 1000);
            Pen p;
            if (!pens.TryGetValue(key, out p))
            {
                if (pens.Count > 6000) pens.Clear();
                p = new Pen(B(c, a), w); p.StartLineCap = p.EndLineCap = PenLineCap.Round; p.LineJoin = PenLineJoin.Round; p.Freeze(); pens[key] = p;
            }
            return p;
        }

        // --- transformações -------------------------------------------------
        public Pop At(double x, double y, double rot = 0, double sx = 1, double sy = double.NaN)
        {
            if (double.IsNaN(sy)) sy = sx;
            Matrix m = Matrix.Identity;
            if (sx != 1 || sy != 1) m.Scale(sx == 0 ? 1e-4 : sx, sy == 0 ? 1e-4 : sy);
            if (rot != 0) m.Rotate(rot);
            m.Translate(x, y);
            MatrixTransform tr = new MatrixTransform(m); tr.Freeze();
            dc.PushTransform(tr); return new Pop(dc, 1);
        }
        public Pop Fade(double a) { dc.PushOpacity(M.Cl(a)); return new Pop(dc, 1); }
        public Pop Clip(string path) { dc.PushClip(Geo(path)); return new Pop(dc, 1); }

        // --- formas ---------------------------------------------------------
        public Geometry Geo(string d)
        {
            Geometry g;
            if (!paths.TryGetValue(d, out g)) { g = Geometry.Parse(d); g.Freeze(); paths[d] = g; }
            return g;
        }
        public void Path(string d, uint fill, uint stroke = N, double w = 0, double a = 1)
        {
            dc.DrawGeometry(B(fill, a), Pn(stroke, w, a), Geo(d));
        }
        public void PathB(string d, Brush fill) { dc.DrawGeometry(fill, null, Geo(d)); }
        public void Ell(double x, double y, double rx, double ry, uint fill, uint stroke = N, double w = 0, double a = 1)
        {
            dc.DrawEllipse(B(fill, a), Pn(stroke, w, a), new Point(x, y), Math.Abs(rx), Math.Abs(ry));
        }
        public void Dot(double x, double y, double r, uint fill, double a = 1) { Ell(x, y, r, r, fill, N, 0, a); }
        public void Rect(double x, double y, double w, double h, uint fill, uint stroke = N, double sw = 0, double r = 0, double a = 1)
        {
            if (w <= 0 || h <= 0) return;
            dc.DrawRoundedRectangle(B(fill, a), Pn(stroke, sw, a), new Rect(x, y, w, h), r, r);
        }
        public void Line(double x0, double y0, double x1, double y1, uint c, double w, double a = 1)
        {
            Pen p = Pn(c, w, a); if (p != null) dc.DrawLine(p, new Point(x0, y0), new Point(x1, y1));
        }
        public void Quad(double x0, double y0, double cx, double cy, double x1, double y1, uint c, double w, double a = 1)
        {
            Pen p = Pn(c, w, a); if (p == null) return;
            StreamGeometry s = new StreamGeometry();
            using (StreamGeometryContext k = s.Open()) { k.BeginFigure(new Point(x0, y0), false, false); k.QuadraticBezierTo(new Point(cx, cy), new Point(x1, y1), true, true); }
            s.Freeze(); dc.DrawGeometry(null, p, s);
        }
        /// <summary>Polígono; com smooth vira curva passando pelos pontos.</summary>
        public void Poly(double[] p, bool closed, bool smooth, uint fill, uint stroke = N, double w = 0, double a = 1)
        {
            int n = p.Length / 2; if (n < 2) return;
            StreamGeometry s = new StreamGeometry(); s.FillRule = FillRule.Nonzero;
            using (StreamGeometryContext k = s.Open())
            {
                k.BeginFigure(new Point(p[0], p[1]), closed || fill != N, closed);
                int seg = closed ? n : n - 1;
                for (int i = 0; i < seg; i++)
                {
                    int i1 = i, i2 = (i + 1) % n, i0 = closed ? (i - 1 + n) % n : Math.Max(0, i - 1), i3 = closed ? (i + 2) % n : Math.Min(n - 1, i + 2);
                    Point b = new Point(p[i2 * 2], p[i2 * 2 + 1]);
                    if (!smooth) k.LineTo(b, true, true);
                    else
                    {
                        Point c1 = new Point(p[i1 * 2] + (p[i2 * 2] - p[i0 * 2]) / 6, p[i1 * 2 + 1] + (p[i2 * 2 + 1] - p[i0 * 2 + 1]) / 6);
                        Point c2 = new Point(p[i2 * 2] - (p[i3 * 2] - p[i1 * 2]) / 6, p[i2 * 2 + 1] - (p[i3 * 2 + 1] - p[i1 * 2 + 1]) / 6);
                        k.BezierTo(c1, c2, b, true, true);
                    }
                }
            }
            s.Freeze(); dc.DrawGeometry(B(fill, a), Pn(stroke, w, a), s);
        }
        /// <summary>União de círculos com contorno único: copas, moitas, nuvens. x,y,r repetidos.</summary>
        public void Puffs(double[] c, uint fill, uint stroke, double w, double a = 1)
        {
            if (stroke != N) for (int i = 0; i < c.Length; i += 3) Ell(c[i], c[i + 1], c[i + 2] + w, c[i + 2] + w, stroke, N, 0, a);
            for (int i = 0; i < c.Length; i += 3) Ell(c[i], c[i + 1], c[i + 2], c[i + 2], fill, N, 0, a);
        }
        /// <summary>Brilho radial macio (luz de lanterna, lua, estrela).</summary>
        public void Glow(double x, double y, double r, uint c, double a)
        {
            if (a <= 0.004) return;
            bool raw = Raw; Raw = true;
            int qa = (int)(M.Cl(a) * 100);
            string key = "g" + c + "_" + qa;
            Brush b;
            if (!grads.TryGetValue(key, out b))
            {
                RadialGradientBrush rb = new RadialGradientBrush();
                rb.GradientStops.Add(new GradientStop(C(c, qa / 100.0), 0));
                rb.GradientStops.Add(new GradientStop(C(c, qa / 100.0 * 0.45), 0.35));
                rb.GradientStops.Add(new GradientStop(C(c, qa / 100.0 * 0.12), 0.7));
                rb.GradientStops.Add(new GradientStop(C(c, 0), 1));
                rb.Freeze(); b = rb; if (grads.Count > 1500) grads.Clear(); grads[key] = b;
            }
            Raw = raw;
            dc.DrawEllipse(b, null, new Point(x, y), r, r);
        }
        public LinearGradientBrush VGrad(params object[] stops)   // cor, posição, cor, posição...
        {
            LinearGradientBrush l = new LinearGradientBrush(); l.StartPoint = new Point(0, 0); l.EndPoint = new Point(0, 1);
            for (int i = 0; i < stops.Length; i += 2) l.GradientStops.Add(new GradientStop((Color)stops[i], Convert.ToDouble(stops[i + 1], CultureInfo.InvariantCulture)));
            l.Freeze(); return l;
        }

        // --- desenhos recorrentes --------------------------------------------
        const string HEART = "M0,9 C-4,5 -12,-1 -12,-7 C-12,-12 -8,-14 -5,-14 C-2,-14 0,-12 0,-9 C0,-12 2,-14 5,-14 C8,-14 12,-12 12,-7 C12,-1 4,5 0,9Z";
        public void Heart(double x, double y, double s, uint c = 0xF2607D, double rot = 0, double a = 1, bool ink = true)
        {
            if (s <= 0.01 || a <= 0.01) return;
            using (At(x, y, rot, s)) { Path(HEART, c, ink ? INK : N, ink ? 2.2 : 0, a); if (ink) Quad(-8, -7, -8, -11, -4.5, -11, 0xFFFFFF, 1.6, a * .75); }
        }
        public void Star(double x, double y, double r, uint c, uint stroke = N, double w = 0, double rot = 0, double a = 1)
        {
            using (At(x, y, rot, r / 10)) Path("M0,-10 C1.4,-6.5 2.2,-4 3,-3.6 C5,-3 8,-3.2 9.6,-3 C7.5,-1 5.2,.8 4.9,1.7 C4.7,3 5.6,6 5.9,8.1 C3.6,7 1.2,5.3 0,5.3 C-1.2,5.3 -3.6,7 -5.9,8.1 C-5.6,6 -4.7,3 -4.9,1.7 C-5.2,.8 -7.5,-1 -9.6,-3 C-8,-3.2 -5,-3 -3,-3.6 C-2.2,-4 -1.4,-6.5 0,-10Z", c, stroke, w * 10 / r, a);
        }
        public void Spark(double x, double y, double r, uint c, double a = 1)
        {
            if (r <= 0.05 || a <= 0.01) return;
            using (At(x, y, 0, r / 10)) Path("M0,-10 C.8,-2.5 2.5,-.8 10,0 C2.5,.8 .8,2.5 0,10 C-.8,2.5 -2.5,.8 -10,0 C-2.5,-.8 -.8,-2.5 0,-10Z", c, N, 0, a);
        }
        public void Flower(double x, double y, double s, double rot = 0, uint petal = 0xF892AC, uint core = 0xFFE25A, double ink = 2.4)
        {
            if (s <= 0.01) return;
            using (At(x, y, rot, s))
            {
                for (int i = 0; i < 5; i++) using (At(0, 0, i * 72)) Path("M0,-2 C-6,-5 -6.5,-14 0,-15 C6.5,-14 6,-5 0,-2Z", petal, INK, ink);
                Ell(0, 0, 3.6, 3.6, core, INK, ink * .85);
            }
        }

        // --- texto ----------------------------------------------------------
        static readonly Typeface hand = new Typeface(new FontFamily("Segoe Print, Ink Free, Comic Sans MS"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
        static readonly Typeface handLight = new Typeface(new FontFamily("Segoe Print, Ink Free, Comic Sans MS"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        static readonly Typeface script = new Typeface(new FontFamily("Segoe Script, Segoe Print, Gabriola"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
        /// <summary>Texto centrado em (x,y). font: 0 mão, 1 mão leve, 2 cursiva.</summary>
        public void Txt(string s, double x, double y, double size, uint fill, uint halo = N, double hw = 0, double a = 1, int font = 0, double rot = 0, double maxW = 0)
        {
            if (string.IsNullOrEmpty(s) || a <= 0.01) return;
            string key = font + "|" + size.ToString("0.0", CultureInfo.InvariantCulture) + "|" + maxW + "|" + s;
            Geometry g;
            if (!texts.TryGetValue(key, out g))
            {
#pragma warning disable 618
                FormattedText ft = new FormattedText(s, CultureInfo.GetCultureInfo("pt-BR"), FlowDirection.LeftToRight, font == 2 ? script : (font == 1 ? handLight : hand), size, Brushes.Black);
#pragma warning restore 618
                ft.TextAlignment = TextAlignment.Center;
                if (maxW > 0) { ft.MaxTextWidth = maxW; ft.LineHeight = size * 1.45; }
                g = ft.BuildGeometry(new Point(maxW > 0 ? -maxW / 2 : 0, -ft.Height / 2)); g.Freeze();
                if (texts.Count > 300) texts.Clear(); texts[key] = g;
            }
            using (At(x, y, rot))
            {
                if (halo != N && hw > 0) dc.DrawGeometry(null, Pn(halo, hw * 1.25, a * .5), g);
                if (halo != N && hw > 0) dc.DrawGeometry(null, Pn(halo, hw * .7, a * .9), g);
                dc.DrawGeometry(B(fill, a), null, g);
            }
        }
    }
}

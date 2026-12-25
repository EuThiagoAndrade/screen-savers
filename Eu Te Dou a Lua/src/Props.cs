// Objetos e coadjuvantes. Tudo é desenhado em código, nenhum arquivo de imagem.
using System;
using System.Windows;
using System.Windows.Media;

namespace WisThiago
{
    static class Pr
    {
        const uint INK = G.INK; const uint N = G.N;
        const uint WOOD = 0xC08C68, WOODS = 0x8A614F, LEAF = 0x6CC078, LEAFS = 0x4DA067;

        // ------------------------------------------------------------ lembranças
        public static void Ladder(G g, double x, double y, double len, double rot, double flowers, uint wood = WOOD)
        {
            using (g.At(x, y, rot))
            {
                g.Line(-17, 0, -14, -len, INK, 11); g.Line(17, 0, 14, -len, INK, 11); g.Line(-17, 0, -14, -len, wood, 5.6); g.Line(17, 0, 14, -len, wood, 5.6);
                for (double k = 20; k < len - 6; k += 30) { g.Line(-16, -k, 16, -k, INK, 9.6); g.Line(-15, -k, 15, -k, 0xD9A67E, 4.4); }
                if (flowers > 0) for (double k = 8; k < len * flowers; k += 24)
                    {
                        double a = Math.Sin(k * .045) * 17, b = Math.Sin((k + 24) * .045) * 17; g.Quad(a, -k, (a + b) / 2 + 7, -k - 12, b, -k - 24, LEAFS, 4);
                        int i = (int)(k / 24); g.Ell(a + (i % 2 == 0 ? 10 : -10), -k - 6, 7, 4.6, LEAF, INK, 1.8); if (i % 2 == 0) g.Flower(a, -k - 12, .62, i * 25, i % 4 == 0 ? 0xF892ACu : 0xFFFFFFu);
                    }
            }
        }
        public static void Hammock(G g, double sway)
        {
            g.Line(-214, 216, -214, 104, INK, 15); g.Line(-214, 215, -214, 106, WOOD, 8.5); g.Ell(-214, 102, 9, 6, 0xD9A67E, INK, 2.8);
            double my = 196 + Math.Abs(sway) * -4, mx = -316 + sway * 9;
            g.Quad(-424, 108, -404, 128, -392, 138, INK, 4); g.Quad(-214, 112, -230, 128, -240, 138, INK, 4);
            g.Path("M-392,136 C-370,210 -262,210 -240,136 C-262,186 -370,186 -392,136Z", 0xF2607D, INK, 3.2);
            g.Quad(-392, 137, mx, my + 22, -240, 137, 0xFFD3DB, 3); g.Quad(-392, 137, mx, my + 34, -240, 137, 0xFBDC72, 4);
            for (int i = 0; i < 9; i++) { double u = .14 + i * .09, x = M.L(-392, -240, u), y = 136 + Math.Sin(u * Math.PI) * 56; g.Line(x, y, x + 1, y + 8, 0xFFF1D6, 2.6); }
        }
        public static void Sunflower(G g, double x, double y, double s, double grow = 1)
        {
            using (g.At(x, y, 0, s))
            {
                if (grow > .02) using (g.At(0, -38, Math.Sin(grow * 4) * 2, 1, grow))
                    {
                        g.Quad(0, 0, -8, -40, 0, -86, INK, 10); g.Quad(0, 0, -8, -40, 0, -86, LEAFS, 5);
                        using (g.At(-3, -34, -30)) g.Ell(-13, 0, 14, 7, LEAF, INK, 2.6); using (g.At(-2, -48, 28)) g.Ell(13, 0, 14, 7, LEAF, INK, 2.6);
                        using (g.At(0, -94, 0, 1, 1)) { for (int i = 0; i < 12; i++) using (g.At(0, 0, i * 30)) g.Path("M0,-10 C-8,-16 -6,-30 0,-34 C6,-30 8,-16 0,-10Z", 0xFFD04F, INK, 2.4); g.Ell(0, 0, 15, 15, 0x8A5A44, INK, 2.8); g.Dot(-5, -2, 2, INK); g.Dot(5, -2, 2, INK); g.Quad(-5, 4, 0, 9, 5, 4, INK, 2); }
                    }
                g.Path("M-27,-38 L27,-38 C26,-18 14,0 0,12 C-14,0 -26,-18 -27,-38Z", 0xEF6F86, INK, 3.2); g.Path("M-27,-38 L-14,-38 C-14,-20 -8,-4 0,12 C-14,0 -26,-18 -27,-38Z", 0xC94E6C, N, 0, .7);
                g.Rect(-31, -46, 62, 12, 0xFFF6E6, INK, 3, 5); g.Star(4, -18, 9, 0xFFE27A, INK, 1.8);
            }
        }
        public static void Seed(G g, double x, double y, double s, double rot, double a = 1)
        {
            if (a < .02) return; using (g.At(x, y, rot, s)) { g.Line(0, 0, 0, 34, 0xE9F4EE, 2.4, a); for (int i = -3; i <= 3; i++) g.Quad(0, 0, i * 5, -10, i * 9, -20 + Math.Abs(i) * 3, 0xFFFFFF, 2.2, a); g.Ell(0, 38, 3, 6, 0xA5755A, N, 0, a); }
        }
        public static void Dandelion(G g, double x, double y, double h, double r, double rot, double puff = 1, int skip = 0)
        {
            using (g.At(x, y, rot))
            {
                g.Quad(0, 0, h * .06, -h * .5, 0, -h, INK, 4.4 + r * .07); g.Quad(0, 0, h * .06, -h * .5, 0, -h, 0x79BE6C, 2 + r * .05);
                if (puff > .02) using (g.At(0, -h, 0, puff))
                    {
                        g.Ell(0, 0, r, r, 0xFFFFFF, N, 0, .42); int n = r > 40 ? 26 : 13;
                        for (int i = skip; i < n; i++) { double a = i * Math.PI * 2 / n; g.Line(0, 0, Math.Cos(a) * r * .82, Math.Sin(a) * r * .82, 0xF4FBFF, Math.Max(1.3, r * .022)); for (int k = -1; k <= 1; k++) g.Line(Math.Cos(a) * r * .82, Math.Sin(a) * r * .82, Math.Cos(a + k * .13) * r, Math.Sin(a + k * .13) * r, 0xFFFFFF, Math.Max(1.2, r * .018)); }
                        g.Ell(0, 0, r * .16, r * .16, 0xC79A6E, INK, Math.Max(1.4, r * .03));
                    }
            }
        }
        public static void Lantern(G g, double x, double y, double s, bool lit, double rot = 0)
        {
            using (g.At(x, y, rot, s))
            {
                g.Quad(-9, 6, 0, -14, 9, 6, INK, 3.4); g.Path("M-10,6 L10,6 L15,16 L-15,16Z", 0x8A614F, INK, 3); bool r = g.Raw; if (lit) g.Raw = true;
                g.Path("M-13,16 L13,16 L16,46 L-16,46Z", lit ? 0xFFE08Au : 0xD6E6EEu, INK, 3); g.Raw = r; if (lit) { bool q = g.Raw; g.Raw = true; g.Path("M0,22 C7,30 7,40 0,42 C-7,40 -7,30 0,22Z", 0xFF9F4A); g.Raw = q; }
                g.Line(-5, 17, -6, 45, INK, 2); g.Line(5, 17, 6, 45, INK, 2); g.Rect(-19, 46, 38, 8, 0x8A614F, INK, 3, 3);
            }
        }
        public static void LampPost(G g, double x, double y, bool lit)
        {
            g.Line(x, y, x, y - 142, INK, 12); g.Line(x, y - 2, x, y - 142, WOODS, 6); g.Quad(x, y - 136, x + 6, y - 156, x + 28, y - 148, INK, 5); Lantern(g, x + 28, y - 140, .82, lit);
        }

        // ------------------------------------------------------------ balões, estrela, corações
        public static void HeartBalloon(G g, double x, double y, double s, double rot)
        {
            using (g.At(x, y, rot, s)) { g.Path("M0,28 C-10,18 -32,4 -32,-14 C-32,-28 -22,-34 -14,-34 C-6,-34 0,-28 0,-22 C0,-28 6,-34 14,-34 C22,-34 32,-28 32,-14 C32,4 10,18 0,28Z", 0xF2607D, INK, 3); g.Path("M-4,34 L0,27 L4,34Z", 0xF2607D, INK, 2.2); g.Quad(-22, -14, -23, -25, -13, -26, 0xFFFFFF, 4, .8); }
        }
        public static readonly uint[] BC = { 0x60CBE0, 0xF27C93, 0xFBDC72, 0x8ED37F, 0xB593EA, 0xFF9F5A };
        public static void Balloon(G g, double x, double y, double s, uint c, double hx, double hy)
        {
            g.Quad(hx, hy, (x + hx) / 2 + 6, (y + hy) / 2 + 12, x, y + 30 * s, INK, 1.7);
            using (g.At(x, y, 0, s)) { g.Path("M-4,34 L0,27 L4,34Z", c, INK, 2.2); g.Ell(0, 0, 23, 28, c, INK, 3); g.Quad(-13, -5, -12, -17, -4, -19, 0xFFFFFF, 4, .8); }
        }
        public static void StarPet(G g, double x, double y, double r, double T, Eye eye, double glow, Mouth mouth = Mouth.Smile, double rot = 0)
        {
            if (r < .5) return;
            g.Glow(x, y, r * (4.4 + Math.Sin(T * 3) * .3), 0xFFE07A, .62 * glow); bool raw = g.Raw; g.Raw = glow > .5;
            using (g.At(x, y, rot + Math.Sin(T * 1.7) * 5, r / 20))
            {
                g.Star(0, 0, 25, 0xFFE07A, 0x9C6A2C, 2.8); g.Ell(-9, 3, 2.6, 1.8, 0xF49C8E); g.Ell(9, 3, 2.6, 1.8, 0xF49C8E);
                for (int i = -1; i <= 1; i += 2) { if (eye == Eye.Happy) g.Quad(i * 5 - 2.6, 1, i * 5, -4, i * 5 + 2.6, 1, 0x5A3A3E, 1.7); else if (eye == Eye.Closed) g.Quad(i * 5 - 2.6, -1, i * 5, 3, i * 5 + 2.6, -1, 0x5A3A3E, 1.7); else { g.Ell(i * 5, -1, eye == Eye.Wide ? 2.9 : 1.9, eye == Eye.Wide ? 3.7 : 2.7, 0x5A3A3E); g.Dot(i * 5 + .8, -2, .8, 0xFFFFFF); } }
                if (mouth == Mouth.Oh) g.Ell(0, 6, 1.9, 2.3, 0x7A3048); else if (mouth == Mouth.Sad) g.Quad(-3, 7, 0, 3.5, 3, 7, 0x5A3A3E, 1.6); else g.Quad(-3, 4.4, 0, 8.4, 3, 4.4, 0x5A3A3E, 1.6);
            }
            g.Raw = raw;
        }
        /// <summary>Corações subindo a partir do instante t=0.</summary>
        public static void Hearts(G g, double x, double y, double t, int n = 6, int seed = 1, double spread = 60)
        {
            if (t < 0) return;
            for (int i = 0; i < n; i++)
            {
                double t0 = i * .28 + M.R(seed + i) * .2, u = (t - t0) / M.R(seed + i + 9, 1.9, 2.9); if (u <= 0 || u >= 1) continue;
                g.Heart(x + M.R(seed * 3 + i, -spread, spread) * (.4 + u * .6) + Math.Sin(u * 7 + i) * 9, y - u * 150, M.R(seed + i + 5, .7, 1.45) * M.Back(Math.Min(1, u * 5)), i % 3 == 0 ? 0xFF9DB2u : 0xF2607Du, Math.Sin(u * 6 + i) * 14, 1 - M.S(u, .65, 1));
            }
        }
        public static void Poof(G g, double x, double y, double t, double size = 1, uint c = 0xFFFFFF)
        {
            if (t < 0 || t > 1) return; for (int i = 0; i < 9; i++) { double a = i * .698, d = 58 * size * (1 - (1 - t) * (1 - t)); g.Ell(x + Math.Cos(a) * d, y + Math.Sin(a) * d * .7, 22 * size * (1 - t * .5), 20 * size * (1 - t * .5), c, N, 0, .85 * (1 - t)); }
        }
        public static void Sparkle(G g, double x, double y, double t, double size = 1, uint c = 0xFFE58A)
        {
            if (t < 0 || t > 1) return; for (int i = 0; i < 8; i++) { double a = i * .785 + .3, d = (26 + 56 * (1 - (1 - t) * (1 - t))) * size; g.Spark(x + Math.Cos(a) * d, y + Math.Sin(a) * d, 11 * size * (1 - t), c, 1); }
        }
        public static void Dizzy(G g, double x, double y, double T) { for (int i = 0; i < 4; i++) { double a = T * 5 + i * 1.57; g.Star(x + Math.Cos(a) * 36, y + Math.Sin(a) * 10, 8, 0xFFE07A, INK, 1.8, a * 40); } }

        // ------------------------------------------------------------ balão de pensamento com desenho
        public static void Bubble(G g, double x, double y, double s, string icon, double T, int side = 1)
        {
            if (s < .02) return;
            using (g.At(x, y, 0, s))
            {
                bool raw = g.Raw; g.Raw = true;
                g.Path(side > 0 ? "M-30,24 L-44,52 L-8,34Z" : "M30,24 L44,52 L8,34Z", 0xFFFFFF, INK, 3.2); g.Ell(0, 0, 62, 42, 0xFFFFFF, INK, 3.2); g.Path(side > 0 ? "M-29,20 L-39,44 L-6,32Z" : "M29,20 L39,44 L6,32Z", 0xFFFFFF);
                Icon(g, icon, T); g.Raw = raw;
            }
        }
        static void Icon(G g, string k, double T)
        {
            string[] p = k.Split('+'); double w = 40, x = -(p.Length - 1) * w / 2;
            foreach (string s in p)
            {
                using (g.At(x, 0, 0, p.Length > 2 ? .8 : 1)) switch (s)
                    {
                        case "coracao": g.Heart(0, 3, 1.7 + Math.Sin(T * 6) * .1); break;
                        case "lua": using (g.At(2, 0, -25, 21)) g.Path("M.639,-.769 A1,1 0 1 0 .639,.769 A.8,.8 0 1 1 .639,-.769Z", 0xFFE07A, INK, .13); break;
                        case "wis": g.Path("M-14,14 C-15,0 -14,-14 -8,-20 C0,-20 12,0 14,14 C4,8 -6,8 -14,14Z", 0xFBDC72, INK, 2.8); g.Flower(3, -4, .5); break;
                        case "escada": Ladder(g, 0, 22, 46, 8, 0); break;
                        case "balao": Balloon(g, 0, -8, .75, 0xF27C93, 0, 28); break;
                        case "peixe": Fish(g, 0, 0, .7, 0, 0x60CBE0); break;
                        case "foguete": Rocket(g, 0, 20, .22, 14, false, 0); break;
                        case "estrela": g.Star(0, 1, 20, 0xFFE07A, INK, 2.8); break;
                        case "flor": g.Flower(0, 0, 1.25); break;
                        case "lampada": g.Ell(0, -5, 13, 14, 0xFFE98A, INK, 2.8); g.Rect(-6, 9, 12, 9, 0xB9BFCC, INK, 2.4, 2); for (int i = 0; i < 5; i++) { double a = Math.PI + i * Math.PI / 4; g.Line(Math.Cos(a) * 20, -5 + Math.Sin(a) * 20, Math.Cos(a) * 26, -5 + Math.Sin(a) * 26, 0xF2B94A, 3); } break;
                        case "sopa": g.Path("M-20,-2 L20,-2 C19,14 9,18 0,18 C-9,18 -19,14 -20,-2Z", 0xF27C93, INK, 2.8); g.Ell(0, -2, 20, 5, 0xFFC36B, INK, 2.4); for (int i = -1; i <= 1; i++) g.Quad(i * 9, -10, i * 9 + 5 * Math.Sin(T * 4 + i), -17, i * 9, -24, 0xB9BFCC, 2.8); break;
                        case "la": Yarn(g, 0, 2, .62, T * 20); break;
                        case "nota": g.Ell(-7, 12, 7, 5, INK); g.Line(-1, 11, -1, -16, INK, 3.2); g.Quad(-1, -16, 10, -13, 10, -2, INK, 3.6); break;
                        case "casa": g.Path("M-16,16 C-16,-2 -8,-18 2,-24 C10,-26 14,-20 10,-16 C10,-4 16,6 16,16 C6,20 -6,20 -16,16Z", 0x60CBE0, INK, 2.8); g.Path("M-6,18 L-6,6 C-6,0 4,0 4,6 L4,18Z", WOOD, INK, 2.2); break;
                        default: g.Txt(s, 0, 0, s.Length > 2 ? 26 : 40, INK); break;
                    }
                x += w;
            }
        }

        // ------------------------------------------------------------ bichos
        public static void Snail(G g, double x, double y, double rot, double s, double T, bool flag, double cup = 0)
        {
            using (g.At(x, y, rot, s))
            {
                double st = 1 + Math.Sin(T * 2.4) * .05; using (g.At(0, 0, 0, st, 1))
                {
                    g.Path("M-44,0 C-34,-10 -10,-12 12,-12 C22,-14 24,-34 36,-36 C50,-36 52,-20 44,-10 C38,-2 30,0 20,0Z", 0xF6D9A8, INK, 3.4);
                    g.Quad(34, -34, 30, -46, 32, -54, INK, 3.2); g.Quad(42, -34, 46, -46, 50, -52, INK, 3.2); g.Ell(32, -56, 4.4, 4.8, 0xFFFFFF, INK, 2.2); g.Ell(50, -54, 4.4, 4.8, 0xFFFFFF, INK, 2.2); g.Dot(33, -56, 2, INK); g.Dot(51, -54, 2, INK);
                    g.Quad(38, -17, 42, -13, 46, -18, INK, 2.4); g.Ell(34, -21, 3.4, 2.6, 0xF6A79D, N, 0, .9);
                }
                g.Ell(-8, -30, 26, 25, 0xF08A6A, INK, 3.4); g.Quad(-26, -30, -26, -47, -8, -47, 0xC95F4E, 4); g.Quad(-8, -47, 8, -45, 7, -30, 0xC95F4E, 4); g.Quad(7, -30, 5, -18, -7, -19, 0xC95F4E, 4); g.Quad(-7, -19, -16, -21, -15, -30, 0xC95F4E, 4); g.Quad(-15, -30, -13, -37, -7, -34, 0xC95F4E, 4);
                if (flag) { g.Line(-14, -52, -14, -112, INK, 4); g.Path("M-14,-112 C0,-120 12,-104 28,-112 L28,-84 C12,-76 0,-92 -14,-84Z", 0xF2607D, INK, 2.8); g.Heart(7, -96, .7, 0xFFFFFF, 0, 1, false); }
                if (cup > 0) using (g.At(62, -22, 0, cup)) { g.Path("M-10,-8 L10,-8 C10,4 6,8 0,8 C-6,8 -10,4 -10,-8Z", 0xFFFFFF, INK, 2.6); g.Quad(10, -6, 18, -4, 9, 3, INK, 2.6); g.Quad(-3, -14, -6 + 3 * Math.Sin(T * 3), -20, -2, -26, 0xFFFFFF, 2.6, .8); }
            }
        }
        public static void Bird(G g, double x, double y, double s, int dir, double flap, uint c = 0xF27C93)
        {
            using (g.At(x, y, 0, s * dir, s))
            {
                g.Path("M-22,2 L-40,-4 L-38,10Z", c, INK, 3); g.Ell(0, 0, 24, 18, c, INK, 3.2); g.Ell(4, 6, 14, 9, 0xFFFFFF, N, 0, .55); g.Path("M22,-4 L38,0 L22,6Z", 0xFFB84F, INK, 2.6); g.Ell(11, -5, 3, 3.6, INK); g.Dot(12, -6.4, 1.1, 0xFFFFFF);
                using (g.At(-4, -4, 0, 1, Math.Cos(flap))) g.Path("M-10,2 C-20,-14 -22,-28 -14,-36 C0,-30 10,-14 10,2Z", M.Mix(c, 0xFFFFFF, .25), INK, 3);
            }
        }
        public static void Fish(G g, double x, double y, double s, double rot, uint c)
        {
            using (g.At(x, y, rot, s)) { g.Path("M-20,0 L-38,-13 C-34,-4 -34,4 -38,13Z", c, INK, 3); g.Path("M-24,0 C-14,-17 12,-18 28,0 C12,18 -14,17 -24,0Z", c, INK, 3); g.Ell(14, -4, 3, 3.6, INK); g.Quad(4, -10, 0, 0, 4, 10, M.Mix(c, 0xFFFFFF, .5), 3); }
        }
        public static void Whale(G g, double x, double y, double s, int dir, double T, double spout, bool happy, double rot = 0)
        {
            using (g.At(x, y, rot, s * dir, s))
            {
                double tl = Math.Sin(T * 1.6) * 7;
                using (g.At(-214, -40, tl)) g.Path("M20,24 C-10,10 -40,-10 -46,-44 C-26,-46 -8,-38 2,-24 C6,-42 20,-56 40,-58 C42,-30 40,0 34,26Z", 0x5D7FD0, INK, 4);
                const string B = "M-222,-20 C-170,10 -150,-70 -60,-104 C30,-136 170,-122 210,-40 C234,14 210,70 130,84 C20,102 -120,90 -180,34 C-204,12 -214,0 -222,-20Z";
                g.Path(B, 0x7FA3EA); using (g.Clip(B)) { g.Path("M240,-6 C160,30 40,34 -80,24 C-140,18 -180,20 -220,40 L-200,130 L240,130Z", 0xEAF1FF); for (int i = 0; i < 6; i++) g.Quad(190 - i * 38, 26, 170 - i * 38, 60, 176 - i * 40, 100, 0xBFCFF4, 4); g.Ell(-20, -96, 70, 16, 0xA9C4F7, N, 0, .8); }
                g.Path(B, N, INK, 4); double fl = Math.Sin(T * 1.3) * 10; using (g.At(30, 44, 20 + fl)) g.Path("M-14,-8 C-30,20 -40,50 -30,66 C0,58 22,26 24,-6Z", 0x5D7FD0, INK, 3.6);
                if (happy) g.Quad(132, -26, 144, -42, 156, -26, INK, 5); else { double p = M.Mod(T, 4.1); g.Ell(144, -30, 7, p < .15 ? 1.5 : 10, INK); if (p >= .15) g.Dot(147, -34, 2.6, 0xFFFFFF); }
                g.Ell(122, -4, 13, 8, 0xF6A79D, N, 0, .8); g.Quad(160, 4, 186, 16, 204, -8, INK, 4.4);
                if (spout > .02) { using (g.At(60, -116, 0, spout)) { g.Quad(0, 0, -4, -40, -26, -58, 0xD8F2FF, 9); g.Quad(0, 0, 4, -40, 26, -58, 0xD8F2FF, 9); g.Quad(-26, -58, -44, -60, -46, -40, 0xD8F2FF, 8); g.Quad(26, -58, 44, -60, 46, -40, 0xD8F2FF, 8); } }
            }
        }
        public static void Penguin(G g, double x, double y, double s, int dir, double ph, bool bow)
        {
            using (g.At(x, y, Math.Sin(ph) * 8, s * dir, s))
            {
                g.Ell(-12, -1, 11, 5, 0xFFB84F, INK, 2.8); g.Ell(12, -1, 11, 5, 0xFFB84F, INK, 2.8); using (g.At(0, 0, bow ? 24 : 0))
                {
                    g.Path("M-30,-20 C-34,-70 -24,-98 0,-98 C24,-98 34,-70 30,-20 C24,2 -24,2 -30,-20Z", 0x4A5178, INK, 3.4); g.Path("M-19,-18 C-22,-50 -18,-70 -10,-80 C-4,-86 0,-78 2,-76 C6,-80 12,-84 16,-78 C22,-66 24,-44 20,-18 C14,-4 -14,-4 -19,-18Z", 0xFFFFFF); g.Path("M4,-66 L22,-60 L4,-54Z", 0xFFB84F, INK, 2.6); g.Dot(-5, -68, 3.2, INK); g.Dot(12, -69, 3.2, INK);
                    g.Quad(-29, -58, -42, -40, -36, -26, INK, 7); g.Quad(29, -58, 42, -40, 36, -26, INK, 7); g.Path("M-12,-44 L0,-39 L12,-44 L12,-33 L0,-38 L-12,-33Z", 0xF2607D, INK, 2.2);
                }
            }
        }
        public static void Ufo(G g, double x, double y, double s, double T, double beam)
        {
            using (g.At(x, y, Math.Sin(T * 2) * 4, s))
            {
                if (beam > .01) { bool r = g.Raw; g.Raw = true; g.Path("M-46,18 L46,18 L120,430 L-120,430Z", 0xD8FFB8, N, 0, .3 * beam); g.Path("M-26,18 L26,18 L70,430 L-70,430Z", 0xF3FFE0, N, 0, .3 * beam); g.Raw = r; }
                g.Path("M-44,-14 C-44,-66 44,-66 44,-14Z", 0xCFF3FA, INK, 3.4, .95); g.Ell(0, -26, 15, 17, 0x9BE08A, INK, 2.8); g.Ell(-6, -28, 4, 6, INK); g.Ell(6, -28, 4, 6, INK); g.Quad(-4, -17, 0, -14, 4, -17, INK, 2); g.Line(0, -43, 0, -52, INK, 2.6); g.Dot(0, -54, 3.6, 0xF2607D);
                g.Ell(0, 2, 98, 24, 0xB593EA, INK, 3.8); g.Ell(0, -6, 74, 13, 0xD3BCF7); for (int i = -2; i <= 2; i++) { bool on = Math.Sin(T * 9 + i * 1.6) > 0; bool r = g.Raw; g.Raw = on; g.Ell(i * 34, 6 - Math.Abs(i) * 2, 7, 6, on ? 0xFFF08Au : 0x8F70C9u, INK, 2.4); g.Raw = r; }
            }
        }
        public static void Boat(G g, double x, double y, double s, double T, uint sail1 = 0xFBDC72, uint sail2 = 0x60CBE0)
        {
            using (g.At(x, y, Math.Sin(T * .9) * 3, s))
            {
                g.Line(26, -30, 26, -232, INK, 9); g.Line(26, -30, 26, -230, WOOD, 4); g.Path("M34,-226 C90,-190 116,-120 118,-60 L34,-54Z", sail1, INK, 3.6); g.Path("M18,-206 C-6,-170 -18,-120 -20,-72 L18,-64Z", sail2, INK, 3.6); g.Heart(66, -104, 1.8, 0xF2607D);
            }
        }
        public static void BoatHull(G g, double x, double y, double s, double T)
        {
            using (g.At(x, y, Math.Sin(T * .9) * 3, s)) { g.Path("M-150,-44 C-60,-30 80,-30 160,-48 C150,-4 120,28 80,32 L-80,32 C-120,26 -144,-4 -150,-44Z", 0xC98F62, INK, 4); g.Path("M-147,-28 C-60,-14 80,-14 156,-32 L152,-20 C80,-2 -60,-2 -143,-14Z", 0xFFF6E6, INK, 2.8); }
        }
        public static void Sheep(G g, double x, double y, double s, int dir, double ph)
        {
            using (g.At(x, y, 0, s * dir, s)) { for (int i = 0; i < 4; i++) g.Line(-22 + i * 15, -20, -22 + i * 15 + Math.Sin(ph + i * 1.7) * 6, 0, INK, 6); g.Puffs(new double[] { -26, -40, 20, -6, -50, 23, 18, -44, 21, 0, -30, 22, -20, -28, 17, 20, -28, 17 }, 0xFFFFFF, INK, 3); g.Ell(38, -46, 14, 16, 0x4A4152, INK, 2.6); g.Ell(24, -54, 9, 5, 0x4A4152, INK, 2); g.Dot(42, -50, 2.6, 0xFFFFFF); g.Puffs(new double[] { 34, -62, 8, 44, -62, 7 }, 0xFFFFFF, INK, 2); }
        }

        // ------------------------------------------------------------ objetos
        public static void Rocket(G g, double x, double y, double s, double rot, bool fire, double T, bool nose = true)
        {
            using (g.At(x, y, rot, s))
            {
                if (fire) { bool r = g.Raw; g.Raw = true; double f = 1 + Math.Sin(T * 40) * .18; using (g.At(0, 0, 0, 1, f)) { g.Path("M-22,0 C-34,40 -14,60 0,96 C14,60 34,40 22,0Z", 0xFF9F4A); g.Path("M-12,0 C-18,24 -8,40 0,60 C8,40 18,24 12,0Z", 0xFFF08A); } g.Raw = r; }
                g.Path("M-36,-30 C-66,-10 -70,14 -66,28 L-30,6Z", 0xF2607D, INK, 3.6); g.Path("M36,-30 C66,-10 70,14 66,28 L30,6Z", 0xF2607D, INK, 3.6);
                g.Path("M-34,4 C-46,-60 -44,-120 -30,-160 L30,-160 C44,-120 46,-60 34,4Z", 0xFFF6E6, INK, 3.8); g.Path("M-34,4 C-46,-60 -44,-120 -30,-160 L-16,-160 C-28,-120 -30,-60 -20,4Z", 0xE3D2C6, N, 0, .8);
                if (nose) { g.Path("M-31,-160 C-24,-196 -8,-218 0,-226 C8,-218 24,-196 31,-160Z", 0xEF6F86, INK, 3.8); }
                g.Ell(0, -112, 20, 20, 0x8A614F, INK, 3.4); g.Ell(0, -112, 13, 13, 0xBDEBF5, INK, 2.4); g.Rect(-38, -62, 76, 16, 0x60CBE0, INK, 3, 4); g.Rect(-36, -34, 72, 12, 0xFBDC72, INK, 3, 4); g.Rect(-20, 0, 40, 11, 0x7C859C, INK, 3, 3);
            }
        }
        /// <summary>Fogo de artifício. Formas: 0 bola, 1 coração, 2 estrela.</summary>
        public static void Burst(G g, double x, double y, double t, double size, uint c, int shape = 0, int seed = 0)
        {
            if (t < 0 || t > 2) return; bool raw = g.Raw; g.Raw = true; double e = 1 - Math.Pow(1 - M.Cl(t / .8), 3), a = 1 - M.S(t, .9, 2), fall = Math.Max(0, t - .7) * 26; int n = shape == 1 ? 34 : 40;
            if (t < .5) g.Glow(x, y, size * 1.8, c, .5 * (1 - t * 2));
            for (int i = 0; i < n; i++)
            {
                double an = i * Math.PI * 2 / n, px, py; if (shape == 1) { double sn = Math.Sin(an); px = 16 * sn * sn * sn / 16; py = -(13 * Math.Cos(an) - 5 * Math.Cos(2 * an) - 2 * Math.Cos(3 * an) - Math.Cos(4 * an)) / 16; } else { double k = shape == 2 ? (i % 4 == 0 ? 1 : (i % 4 == 2 ? .5 : .74)) : (i % 2 == 0 ? M.R(seed + i, .9, 1.05) : M.R(seed + i, .45, .65)); px = Math.Cos(an) * k; py = Math.Sin(an) * k; }
                double fl = .6 + .4 * Math.Sin(t * 22 + i * 2.1); for (int k = 0; k < 5; k++) { double q = e * (1 - k * .075); g.Dot(x + px * size * q, y + py * size * q + fall, (6.4 - k * 1.1) * (.6 + .4 * a), k == 0 ? M.Mix(c, 0xFFFFFF, .5) : c, a * fl * (1 - k * .18)); }
            }
            g.Raw = raw;
        }
        public static void Slingshot(G g, double x, double y, bool front, double px, double py)
        {
            if (!front) { g.Line(x - 6, y - 176, px, py, INK, 9); g.Line(x - 6, y - 176, px, py, 0xF2607D, 4.6); }
            if (!front) { g.Quad(x, y - 90, x - 26, y - 120, x - 10, y - 182, INK, 22); g.Quad(x, y - 90, x - 26, y - 120, x - 10, y - 181, WOODS, 14); }
            else { g.Line(x, y, x, y - 92, INK, 27); g.Line(x, y - 2, x, y - 92, WOOD, 18.5); g.Quad(x, y - 90, x + 44, y - 116, x + 40, y - 176, INK, 24); g.Quad(x, y - 90, x + 44, y - 116, x + 40, y - 175, WOOD, 15.5); g.Line(x + 38, y - 168, px, py, INK, 9); g.Line(x + 38, y - 168, px, py, 0xF2607D, 4.6); }
        }
        public static void PaperPlane(G g, double x, double y, double s, double rot, int dir = 1)
        {
            using (g.At(x, y, rot, s * dir, s)) { g.Path("M-26,-14 L34,0 L-26,12 L-14,0Z", 0xFFFFFF, INK, 2.8); g.Path("M-14,0 L34,0 L-18,16Z", 0xDCE6F4, INK, 2.6); g.Heart(-6, -3, .32, 0xF2607D, 0, 1, false); }
        }
        public static void Kite(G g, double x, double y, double rot, double T, double hx, double hy)
        {
            g.Quad(hx, hy, (hx + x) / 2 + 30, (hy + y) / 2 + 60, x, y, INK, 1.7);
            using (g.At(x, y, rot)) { double px = 0, py = 52; for (int i = 0; i < 5; i++) { double nx = Math.Sin(T * 4 + i) * 12, ny = py + 22; g.Line(px, py, nx, ny, INK, 2); g.Path("M" + (int)(nx - 9) + "," + (int)(ny - 5) + " L" + (int)(nx + 9) + "," + (int)(ny + 5) + " L" + (int)(nx + 9) + "," + (int)(ny - 5) + " L" + (int)(nx - 9) + "," + (int)(ny + 5) + "Z", BC[i % 5], INK, 2); px = nx; py = ny; } g.Path("M0,-56 L38,-8 L0,52 L-38,-8Z", 0xFBDC72, INK, 3.4); g.Path("M0,-56 L38,-8 L0,-8Z M0,52 L-38,-8 L0,-8Z", 0x60CBE0, INK, 2.6); g.Heart(0, -2, 1.1); }
        }
        public static void Cup(G g, double x, double y, double s, double T, double steam = 1)
        {
            using (g.At(x, y, 0, s)) { g.Path("M-13,-14 L13,-14 C13,4 9,10 0,10 C-9,10 -13,4 -13,-14Z", 0xFFFFFF, INK, 2.8); g.Quad(13, -10, 24, -8, 11, 3, INK, 2.8); g.Ell(0, -14, 13, 3.6, 0x7A4B3A, INK, 2.4); g.Heart(0, -3, .5, 0xF2607D, 0, 1, false); for (int i = 0; i < 3; i++) { double u = M.Mod(T * .45 + i / 3.0, 1); g.Heart(Math.Sin(u * 6 + i) * 6, -22 - u * 44, .55 * Math.Sin(u * 3.14) * steam, 0xFFFFFF, 0, .8, false); } }
        }
        public static void WateringCan(G g, double x, double y, double rot, double pour, double T)
        {
            using (g.At(x, y, rot)) { g.Quad(-16, -18, -38, -14, -18, 8, INK, 5); g.Path("M16,4 L46,-16 L50,-10 L18,14Z", 0x60CBE0, INK, 3); g.Path("M-18,-16 L18,-16 L20,16 L-20,16Z", 0x60CBE0, INK, 3.2); g.Heart(0, 1, .8, 0xFFFFFF, 0, 1, false); }
            if (pour > 0) for (int i = 0; i < 9; i++) { double u = M.Mod(T * 1.7 + i / 9.0, 1); double a = rot * Math.PI / 180; double sx = x + Math.Cos(a) * 48 + Math.Sin(a) * 13, sy = y + Math.Sin(a) * 48 - Math.Cos(a) * 13; g.Ell(sx + u * 16 + (i % 3) * 5, sy + u * u * 70, 2.4, 4.2, 0x8FDDF0, N, 0, pour); }
        }
        public static void Umbrella(G g, double x, double y, double open, double rot)
        {
            using (g.At(x, y, rot)) { g.Line(0, 0, 0, -96, INK, 5); g.Quad(0, 0, 2, 14, 12, 8, INK, 5); using (g.At(0, -92, 0, open, 1)) { g.Path("M-96,4 C-90,-64 90,-64 96,4 C82,-8 66,-8 52,4 C38,-8 14,-8 0,4 C-14,-8 -38,-8 -52,4 C-66,-8 -82,-8 -96,4Z", 0xF27C93, INK, 3.6); g.Path("M0,4 C-14,-8 -38,-8 -52,4 C-46,-30 -20,-46 0,-47 C20,-46 46,-30 52,4 C38,-8 14,-8 0,4Z", 0xFFF6E6, INK, 2.8); } g.Line(0, -138, 0, -148, INK, 5); }
        }
        public static void RainCloud(G g, double x, double y, double s, double T, double rain, bool angry)
        {
            using (g.At(x, y, 0, s))
            {
                if (rain > 0) for (int i = 0; i < 16; i++) { double u = M.Mod(T * 1.5 + M.R(i), 1); g.Line(-58 + i * 7.6, 18 + u * 150, -60 + i * 7.6, 30 + u * 150, 0x7FC4EA, 3, rain * (1 - u * .6)); }
                g.Puffs(new double[] { -44, 0, 26, -14, -18, 32, 24, -14, 30, 52, 2, 22, 6, 6, 28, -22, 8, 22 }, 0xC9D3EA, INK, 3); g.Dot(-12, 0, 3.6, INK); g.Dot(18, 0, 3.6, INK); if (angry) { g.Line(-20, -10, -8, -6, INK, 3); g.Line(26, -10, 14, -6, INK, 3); g.Quad(-4, 12, 3, 6, 10, 12, INK, 3); } else g.Quad(-4, 8, 3, 15, 10, 8, INK, 3);
            }
        }
        public static void Boot(G g, double x, double y, double s, double rot) { using (g.At(x, y, rot, s)) { g.Path("M-14,-34 L10,-34 L10,-4 C24,-2 32,4 32,14 L-14,14Z", 0x8A614F, INK, 3.2); g.Rect(-17, 12, 52, 7, 0x4A4152, INK, 2.6, 2); g.Rect(-17, -40, 30, 9, 0xC98F62, INK, 2.8, 3); } }
        public static void Gift(G g, double x, double y, double s, uint c, uint r, double lid)
        {
            using (g.At(x, y, 0, s)) { g.Rect(-32, -46, 64, 46, c, INK, 3.4, 4); g.Rect(-7, -46, 14, 46, r, INK, 2.4); using (g.At(-36, -46, -lid * 70)) { g.Rect(0, -14, 72, 15, M.Mix(c, 0xFFFFFF, .2), INK, 3.4, 4); g.Rect(29, -14, 14, 15, r, INK, 2.4); g.Path("M36,-15 C16,-38 6,-24 36,-15 C66,-24 56,-38 36,-15Z", r, INK, 2.8); } }
        }
        public static void Cake(G g, double x, double y, double s, double T, bool lit, int candles = 3, double lw = 1)
        {
            using (g.At(x, y, 0, s))
            {
                g.Ell(0, 2, 78, 11, 0xFFFFFF, INK, 3 * lw); g.Path("M-60,-46 L60,-46 L60,-2 C30,8 -30,8 -60,-2Z", 0xF7B6C6, INK, 3.4 * lw); g.Path("M-60,-46 C-60,-30 -46,-24 -40,-34 C-34,-22 -20,-22 -14,-34 C-8,-20 10,-20 14,-34 C20,-22 34,-22 40,-34 C46,-24 60,-30 60,-46 C30,-36 -30,-36 -60,-46Z", 0xFFF6E6, INK, 2.8 * lw); g.Ell(0, -46, 60, 11, 0xFFF6E6, INK, 3.2 * lw);
                for (int i = 0; i < 5; i++) g.Heart(-44 + i * 22, -10, .42, 0xF2607D, 0, 1, false); for (int i = 0; i < candles; i++) { double cx = (i - (candles - 1) / 2.0) * 26; g.Rect(cx - 4, -76, 8, 28, BC[i % 3], INK, 2.4, 2); if (lit) { bool r = g.Raw; g.Glow(cx, -86, 34, 0xFFC95E, .6); g.Raw = true; g.Path("M" + (int)cx + ",-98 C" + (int)(cx + 7) + ",-88 " + (int)(cx + 6) + ",-79 " + (int)cx + ",-78 C" + (int)(cx - 6) + ",-79 " + (int)(cx - 7) + ",-88 " + (int)cx + ",-98Z", 0xFFB84F); g.Raw = r; } }
            }
        }
        public static void Easel(G g, double x, double y, double p, bool turned)
        {
            g.Line(x - 34, y, x - 8, y - 176, INK, 9); g.Line(x + 34, y, x + 8, y - 176, INK, 9); g.Line(x - 34, y, x - 8, y - 176, WOOD, 4.4); g.Line(x + 34, y, x + 8, y - 176, WOOD, 4.4); g.Rect(x - 56, y - 168, 112, 116, turned ? 0xFFFDF6u : 0xEBD9C4u, INK, 3.6, 3); g.Line(x - 60, y - 50, x + 60, y - 50, INK, 9); g.Line(x - 58, y - 50, x + 58, y - 50, WOOD, 4);
            if (turned && p > 0) using (g.At(x, y - 104))
                { // obra-prima
                    g.Ell(0, 8, 19, 16, 0xFCE3D6, INK, 3); g.Path("M-22,0 L-6,-44 L20,-2Z", 0xFBDC72, INK, 3); g.Line(-8, 26, -14, 44, 0xFBDC72, 8); g.Line(8, 26, 14, 44, 0xFBDC72, 8); g.Dot(-7, 7, 2.6, INK); g.Dot(6, 9, 3.6, INK); g.Quad(-8, 15, 2, 24, 12, 12, INK, 2.6); g.Quad(-19, 10, -32, 18, -26, 34, 0x6E5A50, 5); g.Quad(19, 10, 34, 14, 30, 34, 0x6E5A50, 5); g.Heart(36, -36, .8); g.Heart(-36, -28, .6); g.Flower(2, -22, .4);
                }
        }
        public static void Gramophone(G g, double x, double y, double T)
        {
            using (g.At(x, y)) { g.Quad(4, -34, 0, -62, 20, -72, INK, 9); g.Quad(4, -34, 0, -62, 20, -72, 0xE9BC58, 4.6); using (g.At(24, -76, Math.Sin(T * 6) * 2)) { g.Path("M-8,8 C6,-8 8,-34 30,-48 C48,-30 48,0 30,18 C16,10 2,14 -8,8Z", 0xFBDC72, INK, 3.2); g.Ell(34, -15, 9, 32, 0xE9BC58, INK, 3); } g.Rect(-34, -30, 68, 30, WOOD, INK, 3.4, 4); g.Ell(-4, -32, 27, 6, 0x4A4152, INK, 2.8); g.Heart(0, -14, .7, 0xFFF6E6, 0, 1, false); }
        }
        public static void Notes(G g, double x, double y, double T, double a) { for (int i = 0; i < 4; i++) { double u = M.Mod(T * .32 + i / 4.0, 1), px = x + u * 90 + Math.Sin(u * 8 + i) * 12, py = y - u * 130, al = a * Math.Sin(u * 3.14); using (g.At(px, py, Math.Sin(u * 6) * 14, .7)) { g.Ell(-7, 12, 7, 5, INK, 0xFFFFFF, 1.6, al); g.Line(-1, 11, -1, -16, INK, 3.2, al); g.Quad(-1, -16, 10, -13, 10, -2, INK, 3.6, al); } } }
        public static void Yarn(G g, double x, double y, double s, double rot) { using (g.At(x, y, rot, s)) { g.Ell(0, 0, 30, 30, 0xFBDC72, INK, 3.4); g.Quad(-26, -10, 0, -26, 24, -14, 0x60CBE0, 5); g.Quad(-29, 4, 0, -12, 28, 4, 0x60CBE0, 5); g.Quad(-22, 18, 0, 4, 25, 14, 0x60CBE0, 5); g.Quad(-8, -28, 16, 0, -4, 28, 0xE9BC58, 3); } }
        public static void ScarfStrip(G g, double[] pts, double w)      // cachecol listrado ao longo de uma curva
        {
            int n = pts.Length / 2; if (n < 2) return; g.Poly(pts, false, true, N, INK, w + 6);
            for (int i = 0; i < n - 1; i++) g.Line(pts[i * 2], pts[i * 2 + 1], pts[i * 2 + 2], pts[i * 2 + 3], (i / 2) % 2 == 0 ? 0xFBDC72u : 0x60CBE0u, w);
        }
        public static void Bonfire(G g, double x, double y, double s, double T)
        {
            g.Glow(x, y - 30, 230 * s + Math.Sin(T * 9) * 6, 0xFF9F4A, .55); using (g.At(x, y, 0, s)) { bool r = g.Raw; g.Raw = true; for (int k = 0; k < 3; k++) { double w = 1 - k * .28, sw = Math.Sin(T * (7 + k * 2) + k) * 7; g.Poly(new double[] { -34 * w, -8, -30 * w, -44 * w, -12 * w + sw, -66 * w, sw * 1.4, -112 * w, 14 * w + sw, -64 * w, 31 * w, -42 * w, 34 * w, -8, 0, 2 }, true, true, k == 0 ? 0xF2683Cu : (k == 1 ? 0xFFA94Fu : 0xFFF08Au)); } for (int i = 0; i < 7; i++) { double u = M.Mod(T * .6 + M.R(i), 1); g.Dot(M.R(i, -30, 30) + Math.Sin(u * 9 + i) * 10, -70 - u * 130, 2.6 * (1 - u), 0xFFC95E, 1 - u); } g.Raw = r; g.Line(-44, 4, 36, -14, INK, 17); g.Line(-44, 4, 36, -14, WOODS, 10); g.Line(44, 4, -36, -14, INK, 17); g.Line(44, 4, -36, -14, WOOD, 10); }
        }
        public static void Sleigh(G g, double x, double y, double s, double T)
        {
            using (g.At(x, y, -7, s)) { for (int i = 0; i < 4; i++) { double rx = 90 + i * 62, ry = Math.Sin(T * 5 + i) * 6 - i * 3; g.Quad(20, -8, rx - 20, ry + 14, rx, ry, INK, 2); using (g.At(rx, ry)) { double p = T * 9 + i; g.Line(-14, 6, -18 + Math.Sin(p) * 9, 26, INK, 5); g.Line(10, 6, 14 - Math.Sin(p) * 9, 26, INK, 5); g.Ell(0, 0, 20, 11, 0x9A6B55, INK, 2.8); g.Ell(22, -16, 10, 8, 0x9A6B55, INK, 2.6); g.Quad(18, -22, 12, -36, 4, -38, INK, 2.6); g.Quad(22, -23, 24, -38, 32, -42, INK, 2.6); g.Dot(31, -15, 3.6, i == 3 ? 0xFF4D5Eu : INK); if (i == 3) g.Glow(31, -15, 20, 0xFF4D5E, .8); } }
                g.Path("M-60,-34 C-50,-20 -30,-14 0,-16 L34,-34 C40,-10 30,14 6,16 L-40,14 C-58,8 -64,-10 -60,-34Z", 0xE4485E, INK, 3.4); g.Quad(-58, 28, 10, 36, 46, 12, INK, 4); g.Ell(-34, -30, 20, 22, 0xC98F62, INK, 3); g.Ell(2, -32, 15, 17, 0xE4485E, INK, 3); g.Ell(4, -52, 10, 10, 0xFCE3D6, INK, 2.6); g.Path("M-6,-54 C-4,-74 -14,-80 -20,-72 C-12,-72 14,-70 14,-56Z", 0xE4485E, INK, 2.6); g.Path("M-4,-50 C0,-34 14,-34 14,-50Z", 0xFFFFFF, INK, 2.2); }
        }
        public static void Rainbow(G g, double x, double y, double r, double p, double a)
        {
            uint[] c = { 0xF27C93, 0xFFB26B, 0xFBE27A, 0x9ADB8B, 0x7FCDEB, 0xB79BEB }; int n = 40; for (int k = 0; k < 6; k++) { double rr = r - k * 15; for (int i = 0; i < (int)(n * p); i++) { double a0 = Math.PI + i * Math.PI / n, a1 = Math.PI + (i + 1) * Math.PI / n; g.Line(x + Math.Cos(a0) * rr, y + Math.Sin(a0) * rr, x + Math.Cos(a1) * rr, y + Math.Sin(a1) * rr, c[k], 16, a); } }
        }
        /// <summary>Constelação: liga pontos na ordem, com progresso p.</summary>
        public static void Constel(G g, double[] pts, double x, double y, double s, double p, double T, double a = 1)
        {
            bool raw = g.Raw; g.Raw = true; int n = pts.Length / 3; double d = p * n;
            for (int i = 0; i < n && i < d; i++) { double px = x + pts[i * 3] * s, py = y + pts[i * 3 + 1] * s; if (i > 0 && pts[i * 3 + 2] > 0) { double u = M.Cl(d - i), qx = x + pts[i * 3 - 3] * s, qy = y + pts[i * 3 - 2] * s; g.Line(qx, qy, M.L(qx, px, u), M.L(qy, py, u), 0xCFE0FF, 2, .7 * a); } }
            for (int i = 0; i < n && i < d; i++) { double px = x + pts[i * 3] * s, py = y + pts[i * 3 + 1] * s, tw = .75 + .25 * Math.Sin(T * 3 + i); g.Glow(px, py, 26, 0xFFF0B8, .7 * a); g.Spark(px, py, 13 * tw, 0xFFF6D8, a); }
            g.Raw = raw;
        }
        // W, coração, T  (x, y, liga-com-o-anterior)
        public static readonly double[] WT = { -190, -50, 0, -165, 45, 1, -135, -15, 1, -105, 45, 1, -80, -50, 1, 0, 50, 0, -45, 5, 1, -42, -32, 1, -20, -42, 1, 0, -20, 1, 20, -42, 1, 42, -32, 1, 45, 5, 1, 0, 50, 1, 85, -48, 0, 135, -48, 1, 185, -48, 1, 135, -48, 1, 135, 48, 1 };
    }
}

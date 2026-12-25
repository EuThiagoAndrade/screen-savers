// O mundo: céu, mar de nuvens, a Lua (que é personagem) e a ilhota, que guarda a lembrança de cada noite.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace WisThiago
{
    enum Deco { None, Natal, AnoNovo, SaoJoao, Carnaval, Pascoa, Halloween, Amor, Niver }

    sealed class Moon
    {
        public double x = 250, y = -322, r = 112, rot = -35, look, lookY, alpha = 1, blush = .5, glow = 1, chill, sq = 1;
        public Eye eye = Eye.Closed; public Mouth mouth = Mouth.Smile; public double scarf; public bool auto = true;
        public Moon At(double nx, double ny) { x = nx; y = ny; return this; }
    }

    sealed class Cap { public double t0, t1; public string s; public bool big; }

    /// <summary>Um quadro: a cena preenche isto e o palco desenha em camadas.</summary>
    sealed class Frame
    {
        public G g; public World w; public double t, T, W; public int seed, night, cycle; public Deco deco;
        public double cx, cy, zoom = 1, tod = 1, dark, isleX, isleY, snail = double.NaN, wind;
        public bool hideSun, isle = true, showStarPet = true, showBalloon = true, sea = true; public int legs;
        public Moon moon = new Moon();
        public readonly List<Action<G>> back = new List<Action<G>>(), mid = new List<Action<G>>(), main = new List<Action<G>>(), front = new List<Action<G>>(), over = new List<Action<G>>();
        public readonly List<Cap> caps = new List<Cap>();
        public void Back(Action<G> a) { back.Add(a); }     // atrás da ilha
        public void Mid(Action<G> a) { mid.Add(a); }       // sobre a ilha, atrás dos bonecos
        public void Main(Action<G> a) { main.Add(a); }     // bonecos
        public void Front(Action<G> a) { front.Add(a); }   // na frente de tudo
        public void Over(Action<G> a) { over.Add(a); }     // coordenadas de tela
        public void Cap(double t0, double t1, string s) { caps.Add(new Cap { t0 = t0, t1 = t1, s = s }); }
        public bool Has(int n) { return legs >= n; }
        public Pup Wis() { return new Pup(true, T) { x = -70, y = World.GY }; }
        public Pup Thi() { return new Pup(false, T) { x = 60, y = World.GY }; }
        /// <summary>Câmera por quadros-chave: tempo, x, y, zoom...</summary>
        public void Cam(params double[] k)
        {
            int n = k.Length / 4; double[] a = new double[n * 2], b = new double[n * 2], c = new double[n * 2];
            for (int i = 0; i < n; i++) { a[i * 2] = b[i * 2] = c[i * 2] = k[i * 4]; a[i * 2 + 1] = k[i * 4 + 1]; b[i * 2 + 1] = k[i * 4 + 2]; c[i * 2 + 1] = k[i * 4 + 3]; }
            cx = M.K(t, a); cy = M.K(t, b); zoom = M.K(t, c);
        }
    }

    sealed class World
    {
        public const double GY = 238;     // chão onde os dois pisam
        const uint INK = G.INK; const uint N = G.N;

        // 0 manhã, 1 dia, 2 entardecer, 3 noite
        static readonly uint[] skyT = { 0x86CBEA, 0x55B9E8, 0x4F4C96, 0x0E1238 }, skyM = { 0xC6E9EF, 0xA3E0F2, 0xE9838F, 0x232B6B }, skyB = { 0xFFE4CC, 0xE9FAF6, 0xFFCB92, 0x565AA6 };
        static readonly uint[] clA = { 0xFFF8F2, 0xFFFFFF, 0xFFD3B0, 0x7C87C8 }, clB = { 0xF6CFC6, 0xBCE4F1, 0xB0668F, 0x2C3275 };
        static readonly double[] aR = { 1, 1, 1, .66 }, aG = { .955, 1, .85, .65 }, aB = { .93, 1, .82, .88 };
        static uint P4(uint[] a, double tod) { tod = M.Mod(tod, 4); int i = (int)tod; return M.Mix(a[i], a[(i + 1) % 4], tod - i); }
        static double P4(double[] a, double tod) { tod = M.Mod(tod, 4); int i = (int)tod; return M.L(a[i], a[(i + 1) % 4], tod - i); }
        public static double Night(double tod) { tod = M.Mod(tod, 4); return tod < 2 ? 0 : (tod < 3 ? M.S(tod - 2) : 1 - M.S((tod - 3) * 1.6)); }

        public static void AmbientFor(G g, double tod, double dark, double lift)
        {
            double k = 1 - dark;
            g.Ambient(M.L(P4(aR, tod), 1, lift) * k, M.L(P4(aG, tod), 1, lift) * k, M.L(P4(aB, tod), 1, lift) * (1 - dark * .8));
        }

        // ------------------------------------------------------------------ nuvens
        readonly Geometry[] band = new Geometry[5]; readonly Geometry[] puff = new Geometry[6];
        const double TILE = 1500;
        public World()
        {
            for (int b = 0; b < band.Length; b++)
            {
                GeometryGroup gg = new GeometryGroup(); gg.FillRule = FillRule.Nonzero; double x = 0; int i = 0;
                List<double[]> cs = new List<double[]>();
                while (x < TILE - 30) { double r = M.R(b * 97 + i * 3, 48, 104); cs.Add(new[] { x, M.R(b * 97 + i * 3 + 1, -14, 26), r }); x += r * M.R(b * 97 + i * 3 + 2, .75, 1.15); i++; }
                foreach (double[] c in cs) for (int k = -1; k <= 1; k++) { double px = c[0] + k * TILE; if (px + c[2] < -60 || px - c[2] > TILE + 60) continue; gg.Children.Add(new EllipseGeometry(new Point(px, c[1]), c[2], c[2] * .82)); }
                gg.Children.Add(new RectangleGeometry(new Rect(-4, 20, TILE + 8, 420))); gg.Freeze(); band[b] = new CombinedGeometry(GeometryCombineMode.Intersect, gg, new RectangleGeometry(new Rect(-1, -160, TILE + 2, 600))).GetOutlinedPathGeometry(); band[b].Freeze();
            }
            for (int p = 0; p < puff.Length; p++)
            {
                GeometryGroup gg = new GeometryGroup(); gg.FillRule = FillRule.Nonzero; int n = 5 + p % 3;
                for (int i = 0; i < n; i++) { double u = (i + .5) / n * 2 - 1, r = (1 - u * u * .72) * M.R(p * 31 + i, 48, 66); gg.Children.Add(new EllipseGeometry(new Point(u * 130, -r * .55), r, r * .92)); }
                gg.Children.Add(new RectangleGeometry(new Rect(-138, -34, 276, 34), 17, 17)); gg.Freeze();
                puff[p] = gg.GetOutlinedPathGeometry(); puff[p].Freeze();
            }
        }
        LinearGradientBrush CloudBrush(double tod, double depth, double a, double dark)
        {
            uint far = P4(skyM, tod); uint t = M.Mix(P4(clA, tod), far, depth), b = M.Mix(P4(clB, tod), far, depth * .8);
            if (dark > 0) { t = M.Mix(t, 0x0A0C26, dark); b = M.Mix(b, 0x0A0C26, dark); }
            LinearGradientBrush l = new LinearGradientBrush(Rgb(t, a), Rgb(b, a), 90); l.GradientStops[1].Offset = .62; l.Freeze(); return l;
        }
        public static Color Rgb(uint c, double a = 1) { return Color.FromArgb((byte)(M.Cl(a) * 255), (byte)(c >> 16), (byte)(c >> 8), (byte)c); }
        public void Puff(G g, int i, double x, double y, double s, double tod, double depth, double a, double dark = 0)
        {
            using (g.At(x, y, 0, s)) g.dc.DrawGeometry(CloudBrush(tod, depth, a, dark), null, puff[((i % 6) + 6) % 6]);
        }
        void Band(G g, Frame f, int b, double y, double par, double speed, double depth, double sy, double vis)
        {
            double off = M.Mod(f.cx * par + f.T * speed + b * 420, TILE); double yy = y - f.cy * par + Math.Sin(f.T * .35 + b) * 5;
            Brush br = CloudBrush(f.tod, depth, 1, f.dark * .8);
            for (double x = -vis / 2 - off; x < vis / 2; x += TILE) using (g.At(x, yy, 0, 1, sy)) g.dc.DrawGeometry(br, null, band[b]);
        }
        /// <summary>Cortina de nuvens que troca as cenas. c: 0 aberta, 1 tela toda coberta.</summary>
        public void Wipe(G g, double c, int dir, double W, double tod, double T)
        {
            if (c <= 0) return;
            Brush b1 = CloudBrush(tod, .12, 1, 0), b2 = CloudBrush(tod, 0, 1, 0);
            for (int layer = 0; layer < 2; layer++)
            {
                double w = M.S(layer == 0 ? c * 1.12 : c * 1.12 - .12); double edge = W / 2 + 260 - w * (W + 520);
                using (g.At(0, 0, 0, dir, 1))
                {
                    g.dc.DrawRectangle(layer == 0 ? b1 : b2, null, new Rect(edge, -560, W + 700, 1120));
                    for (int i = 0; i < 9; i++) { double r = M.R(i + layer * 20, 110, 190); g.dc.DrawEllipse(layer == 0 ? b1 : b2, null, new Point(edge + M.R(i * 7 + layer, -40, 40), -540 + i * 135), r, r); }
                }
            }
        }

        // ------------------------------------------------------------------ céu
        public void Sky(G g, Frame f, double vis, double visH)
        {
            Color t = Rgb(M.Mix(P4(skyT, f.tod), 0x04051A, f.dark)), m = Rgb(M.Mix(P4(skyM, f.tod), 0x0A0E30, f.dark)), b = Rgb(M.Mix(P4(skyB, f.tod), 0x141A48, f.dark));
            g.dc.DrawRectangle(g.VGrad(t, 0, m, .55, b, .92), null, new Rect(-vis / 2 - 5, -visH / 2 - 5, vis + 10, visH + 10));
            double nt = Night(f.tod); g.Raw = true;
            if (nt > .01)
            {
                for (int i = 0; i < 190; i++)
                {
                    double x = M.Mod(M.R(i * 3) * 2700 - f.cx * .12, 2700) - 1350, y = M.R(i * 3 + 1) * 1150 - 640 - f.cy * .22; if (Math.Abs(x) > vis / 2 + 10) continue;
                    double tw = .55 + .45 * Math.Sin(f.T * M.R(i, .6, 2.2) + i), r = M.R(i * 3 + 2); double a = nt * tw * M.Cl(1 - (y + 60) / 560) * (1 - f.dark * .45);
                    if (r > .93) g.Spark(x, y, 7 + tw * 4, 0xFFF3C4, a); else g.Dot(x, y, .8 + r * 1.5, r > .6 ? 0xFFE9BFu : 0xE7ECFFu, a);
                }
                double sh = M.Mod(f.T, 23); if (sh < .9) { int k = (int)(f.T / 23); double sx = M.R(k * 11, -600, 500), sy = M.R(k * 11 + 1, -480, -250), w = sh / .9; for (int i = 0; i < 9; i++) g.Dot(sx - (w * 380 - i * 13), sy + (w * 380 - i * 13) * .42, 3 - i * .3, 0xFFF6D8, nt * Math.Sin(w * Math.PI) * (1 - i / 9.0)); }
            }
            // sol
            double d = M.Mod(f.tod + .5, 4) - .5;
            if (d < 2.75 && !f.hideSun)
            {
                double sx = M.KL(d, -.5, -900, 0, -690, 1, -520, 2, 610, 2.7, 700), sy = M.KL(d, -.5, 520, 0, 60, 1, -400, 2, 170, 2.7, 560);
                sx -= f.cx * .15; sy -= f.cy * .3; uint sc = d > 1.4 ? M.Mix(0xFFE27A, 0xFFB56B, d - 1.4) : 0xFFE88F;
                g.Glow(sx, sy, 330, sc, .5); g.Dot(sx, sy, 62, sc); g.Dot(sx, sy, 52, M.Mix(sc, 0xFFFFFF, .35)); sunX = sx; sunY = sy;
            }
            g.Raw = false;
            // ilhotas das voltas anteriores da história
            for (int i = 0; i < Math.Min(f.cycle, 6); i++)
            {
                double x = new[] { -720.0, 700, -300, 820, -860, 60 }[i] - f.cx * .3, y = new[] { -60.0, 30, 60, -170, -230, -10 }[i] - f.cy * .3 + Math.Sin(f.T * .4 + i * 2) * 5, s = new[] { .2, .17, .13, .13, .12, .1 }[i];
                MiniIsle(g, x, y, s, f.tod, i);
            }
            for (int i = 0; i < 7; i++)
            {
                double sp = M.R(i + 40, 3, 9), x = M.Mod(M.R(i + 50) * 2900 + f.T * sp + f.wind * 300 - f.cx * .3, 2900) - 1450, y = M.R(i + 60, -430, -40) - f.cy * .35;
                if (Math.Abs(x) < vis / 2 + 220) Puff(g, i, x, y, M.R(i + 70, .4, .85), f.tod, .35, .75, f.dark * .8);
            }
        }
        public double sunX, sunY;
        public void MiniIsle(G g, double x, double y, double s, double tod, int i, double haze = 1)
        {
            uint far = P4(skyM, tod); using (g.At(x, y, 0, s))
            {
                g.Raw = true; uint e = M.Mix(0x7A5B52, far, .45 * haze), gr = M.Mix(0x5FAE7A, far, .4 * haze);
                g.Path("M-600,0 C-400,120 -260,330 -40,360 C200,330 420,140 600,0Z", e); g.Ell(0, 0, 610, 74, gr);
                g.Path("M120,10 C130,-160 210,-330 330,-360 C420,-380 440,-280 370,-290 C400,-180 420,-80 430,10Z", M.Mix(0xF2C95F, far, .35 * haze)); g.Puffs(new double[] { -300, -190, 130, -390, -120, 90, -210, -110, 95 }, gr, N, 0); g.Rect(-322, -60, 44, 70, e);
                double nt = Night(tod); if (nt > .1) { g.Glow(270, -90, 260, 0xFFD36B, .75 * nt); g.Dot(270, -90, 34, 0xFFE9A0, nt); g.Glow(-300, -190, 200, 0xFFD36B, .4 * nt * (.7 + .3 * Math.Sin(i + sunX * .01))); }
                g.Raw = false;
            }
        }

        // ------------------------------------------------------------------ Lua
        public void DrawMoon(G g, Moon m, double T, double tod)
        {
            double nt = Night(tod), a = m.alpha * M.L(.42, 1, nt); if (a < .01) return;
            bool raw = g.Raw; g.Raw = true;
            double sx = m.x + (m.chill > 0 ? Math.Sin(T * 38) * 3.5 * m.chill : 0), sy = m.y + Math.Sin(T * .6) * 4;
            g.Glow(sx, sy, m.r * 3.1, 0xFFF0B8, .42 * nt * m.alpha * m.glow);
            uint c1 = M.Mix(0xFFF0B4, 0xCFE0FF, m.chill * .7), c2 = M.Mix(0xF3CE7C, 0x9FB6EE, m.chill * .7), ln = M.Mix(0x9C6A3C, 0x5B6BA8, m.chill * .7);
            if (nt < .5) ln = M.Mix(0xE9C98A, ln, nt * 2);
            using (g.Fade(a)) using (g.At(sx, sy, m.rot, m.r, m.r * m.sq))
            {
                const string C = "M.639,-.769 A1,1 0 1 0 .639,.769 A.8,.8 0 1 1 .639,-.769Z";
                g.Path(C, c1);
                g.Path("M.639,.769 A1,1 0 0 1 -1,0 A1,1 0 0 1 -.6,-.8 C-.98,-.3 -.92,.35 -.5,.68 C-.15,.94 .3,.93 .639,.769Z", c2, N, 0, .75);
                g.Ell(-.2, -.86, .06, .05, c2, N, 0, .8); g.Ell(-.33, .66, .075, .06, ln, N, 0, .16); g.Ell(-.03, -.83, .035, .03, c2, N, 0, .8); g.Ell(.12, .87, .045, .035, ln, N, 0, .16);
                g.Path(C, N, ln, .034);
                if (m.scarf > 0) Scarf(g, m.scarf, T);
                using (g.At(-.68, 0, -m.rot * .72, 1, 1 / m.sq))
                {
                    double lx = m.look * .05, ly = m.lookY * .04; uint k = 0x5A3A3E;
                    g.Ell(-.185 + lx, .115 + ly, .07, .05, 0xF49C8E, N, 0, .35 + m.blush * .5); g.Ell(.185 + lx, .115 + ly, .07, .05, 0xF49C8E, N, 0, .35 + m.blush * .5);
                    double bl = 1; if (m.eye == Eye.Open || m.eye == Eye.Look) { double p = M.Mod(T, 4.3); bl = p < .16 ? Math.Abs(p - .08) / .08 : 1; }
                    for (int i = -1; i <= 1; i += 2)
                    {
                        double ex = i * .115 + lx, ey = -.02 + ly;
                        if (m.eye == Eye.Happy) g.Quad(ex - .055, ey + .02, ex, ey - .075, ex + .055, ey + .02, k, .032);
                        else if (m.eye == Eye.Closed) { g.Quad(ex - .055, ey - .01, ex, ey + .055, ex + .055, ey - .01, k, .03); }
                        else if (m.eye == Eye.Wide) { g.Ell(ex, ey, .075, .09, 0xFFFFFF, k, .024); g.Ell(ex + lx * .6, ey + ly * .8, .032, .038, k); }
                        else { g.Ell(ex, ey, .038, Math.Max(.008, .062 * bl), k); if (bl > .6) g.Dot(ex + .012, ey - .022, .013, 0xFFFFFF); }
                    }
                    double mx = lx, my = .125 + ly;
                    switch (m.mouth)
                    {
                        case Mouth.Open: g.Path("M-.085,.09 C-.03,.105 .03,.105 .085,.09 C.08,.17 .04,.215 0,.215 C-.04,.215 -.08,.17 -.085,.09Z", 0x7A3048, k, .024); break;
                        case Mouth.Oh: g.Ell(mx, my + .02, .038, .05, 0x7A3048, k, .022); break;
                        case Mouth.Sad: g.Quad(mx - .06, my + .04, mx, my - .03, mx + .06, my + .04, k, .028); break;
                        case Mouth.Flat: g.Line(mx - .045, my + .01, mx + .045, my + .01, k, .028); break;
                        case Mouth.Smirk: g.Quad(mx - .05, my + .02, mx + .02, my + .05, mx + .075, my - .03, k, .028); break;
                        default: g.Quad(mx - .06, my - .01, mx, my + .065, mx + .06, my - .01, k, .028); break;
                    }
                    if (m.chill > .4) { g.Ell(0, .07, .034, .028, 0xF0808A, N, 0, .85); }
                }
            }
            g.Raw = raw;
        }
        static void Scarf(G g, double w, double T)
        {
            uint y = 0xFBDC72, b = 0x60CBE0;
            using (g.At(-.03, .72, 14))      // cruza a parte de baixo do crescente
            {
                g.Path("M-.15,-.32 L.13,-.32 L.17,.32 L-.19,.32Z", y, INK, .03, w);
                for (int i = 0; i < 3; i++) g.Path("M" + F(-.155 - i * .01) + "," + F(-.22 + i * .2) + " L" + F(.135 + i * .01) + "," + F(-.22 + i * .2) + " L" + F(.142 + i * .01) + "," + F(-.12 + i * .2) + " L" + F(-.16 - i * .01) + "," + F(-.12 + i * .2) + "Z", b, N, 0, w);
                g.Path("M-.15,-.32 L.13,-.32 L.17,.32 L-.19,.32Z", N, INK, .03, w);
                if (w > .5) using (g.At(-.04, .27, 6 + Math.Sin(T * 1.3) * 5))
                    {
                        double h = (w - .5) * 2; using (g.At(0, 0, 0, 1, h))
                        {
                            for (int i = 0; i < 5; i++) g.Rect(-.1, i * .12, .2, .125, i % 2 == 0 ? b : y);
                            g.Rect(-.1, 0, .2, .6, N, INK, .03, .02); for (int i = 0; i < 5; i++) g.Line(-.08 + i * .04, .61, -.08 + i * .04, .69, i % 2 == 0 ? y : b, .025);
                        }
                    }
            }
        }
        static string F(double v) { return v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture); }

        // ------------------------------------------------------------------ mar de nuvens
        public void SeaBack(G g, Frame f, double vis) { Band(g, f, 0, 330, .35, 5, .55, .8, vis); Band(g, f, 1, 392, .55, 8, .32, .9, vis); }
        public void SeaFront(G g, Frame f, double vis) { Band(g, f, 2, 468, .85, 14, .12, 1, vis); Band(g, f, 3, 540, 1.1, 22, 0, 1.1, vis); }

        // ------------------------------------------------------------------ ilha (camada em cache)
        public void Isle(G g, int preset, int legs, Deco deco)
        {
            bool lit = preset >= 2; bool snow = deco == Deco.Natal;
            uint soil = 0x9A6B55, soilS = 0x7B5247, soilD = 0x653F3E, gr = snow ? 0xF4FAFFu : 0x7CCB7Bu, grS = snow ? 0xC9DDF0u : 0x57AE6Eu, grH = snow ? 0xFFFFFFu : 0x9FE08Eu;
            // cais, atrás da borda
            for (int i = 0; i < 2; i++) { double px = -690 - i * 92; g.Line(px, 236, px + 6, 318 + i * 8, INK, 15); g.Line(px, 236, px + 6, 317 + i * 8, 0x8A614F, 9.5); }
            // terra
            const string UND = "M-650,216 C-646,262 -604,292 -552,326 C-520,348 -506,396 -466,400 C-430,403 -420,372 -380,390 C-332,416 -318,482 -262,494 C-214,504 -198,450 -150,474 C-96,500 -72,586 0,596 C66,604 82,518 140,498 C190,482 212,518 262,486 C312,456 318,402 372,397 C420,394 440,418 478,386 C520,350 612,300 652,216Z";
            g.Path(UND, soil);
            using (g.Clip(UND))
            {
                g.Path("M-700,240 C-560,330 -300,330 0,336 C300,330 560,320 700,230 L700,300 C520,360 300,372 0,380 C-300,374 -560,372 -700,290Z", soilS, N, 0, .55);
                g.Path("M120,300 C200,420 120,520 0,640 L700,640 L700,200 C560,300 320,290 120,300Z", soilD, N, 0, .35);
                double[] rk = { -430, 340, 30, 20, -300, 420, 34, 24, -120, 380, 40, 26, 60, 450, 36, 25, 210, 400, 44, 28, 360, 350, 30, 19, -20, 530, 24, 18, 470, 320, 26, 16, -210, 330, 22, 14, 130, 340, 18, 12, -520, 300, 22, 13 };
                for (int i = 0; i < rk.Length; i += 4) { g.Ell(rk[i], rk[i + 1], rk[i + 2], rk[i + 3], 0xB79C93, INK, 2.4, .9); g.Quad(rk[i] - rk[i + 2] * .5, rk[i + 1] - rk[i + 3] * .3, rk[i], rk[i + 1] - rk[i + 3] * .8, rk[i] + rk[i + 2] * .5, rk[i + 1] - rk[i + 3] * .35, 0xDCC8BF, 3); }
            }
            g.Path(UND, N, INK, 3.4);
            double[] rt = { -400, 392, -392, 440, -408, 470, 150, 496, 158, 540, 146, 566, 392, 396, 404, 436, 392, 462, -150, 474, -160, 512, -148, 540 };
            for (int i = 0; i < rt.Length; i += 6) g.Quad(rt[i], rt[i + 1], rt[i + 2], rt[i + 3], rt[i + 4], rt[i + 5], INK, 4.2);
            // grama
            const string TOP = "M-650,214 C-640,178 -420,160 -180,156 C60,150 330,152 480,166 C600,176 655,194 652,216 C648,248 520,270 330,280 C120,292 -150,292 -360,280 C-540,270 -650,250 -650,214Z";
            string lip = "M-650,214 C-652,244 -634,262 -606,268 C-598,284 -574,286 -560,274 C-540,298 -506,296 -492,280 C-470,306 -430,302 -416,284 C-392,312 -346,308 -330,290 C-300,318 -256,314 -238,294 C-206,320 -160,316 -142,296 C-110,322 -62,318 -44,297 C-10,322 38,318 56,296 C90,320 136,314 154,293 C186,316 232,310 250,289 C280,312 322,304 340,284 C368,304 410,296 424,278 C450,296 490,288 502,270 C528,284 562,274 572,256 C600,262 642,246 652,216Z";
            g.Path(lip, grS, INK, 3.4); g.Path(TOP, gr);
            using (g.Clip(TOP))
            {
                g.Path("M-650,214 C-560,250 -300,262 0,264 C300,262 560,250 652,216 L652,300 L-650,300Z", grH, N, 0, .5);
                if (!snow) g.Path("M352,204 C330,232 250,236 170,246 C90,256 20,268 -10,300 L90,300 C120,274 200,262 280,252 C360,242 430,236 446,204Z", 0xEBD9A8, N, 0, .9);
                else { g.Ell(-120, 232, 150, 16, 0xE3EEF9, N, 0, .8); g.Ell(330, 246, 170, 15, 0xE3EEF9, N, 0, .8); }
            }
            for (int i = 0; i < 46 && !snow; i++) { double x = M.R(i + 200, -610, 610), y = M.R(i + 300, 178, 268); if (Math.Abs(x) / 650 > .9 && Math.Abs(y - 214) > 20) continue; if (x > 60 && x < 420 && y > 205) continue; g.Quad(x, y, x - 3, y - 7, x - 7, y - 9, grS, 2.6); g.Quad(x + 2, y, x + 3, y - 9, x + 4, y - 13, grS, 2.6); g.Quad(x + 4, y, x + 8, y - 6, x + 11, y - 8, grS, 2.6); }
            for (int i = 0; i < 11 && !snow; i++) { double x = M.R(i + 400, -590, 590), y = M.R(i + 500, 182, 200); if (x > 230 || (x < -330 && x > -540)) continue; g.Flower(x, y, .36, i * 20, i % 3 == 0 ? 0xFFFFFFu : (i % 3 == 1 ? 0xF9A8BCu : 0xC9B2F2u)); }
            // tábuas do cais
            g.Path("M-624,214 L-812,218 L-820,238 L-612,240Z", 0xC08C68, INK, 3.2);
            for (int i = 0; i < 6; i++) g.Line(-642 - i * 30, 215, -636 - i * 31, 239, soilS, 2.6);
            g.Path("M-820,238 L-612,240 L-612,250 L-819,248Z", 0x8A614F, INK, 2.8);
            Tree(g, legs, deco, lit, snow);
            House(g, legs, deco, lit, snow);
            // correio-coração
            g.Line(262, 214, 262, 172, INK, 9); g.Line(262, 213, 262, 172, 0x9A6B55, 4.4); g.Heart(262, 160, 1.75, 0xEF6F86); if (snow) g.Path("M242,146 C246,134 256,136 262,142 C268,136 278,134 282,146 C272,142 252,142 242,146Z", 0xFFFFFF, INK, 2);
            // --- lembranças de cada noite ---
            if (legs >= 2) Pr.Ladder(g, 640, 236, 290, -20, 1);
            if (legs >= 5) Pr.Hammock(g, 0);
            if (legs >= 6) Pr.Sunflower(g, 196, 214, 1);
            if (legs >= 7) { double[] dd = { -590, 214, 62, -562, 222, 46, -534, 206, 74, 586, 224, 58, 560, 214, 44, 96, 186, 40 }; for (int i = 0; i < dd.Length; i += 3) Pr.Dandelion(g, dd[i], dd[i + 1], dd[i + 2], 13 + i % 4, (i % 2 == 0 ? 4 : -5)); }
            if (legs >= 8) Pr.LampPost(g, -628, 226, lit);
            Decor(g, deco, lit);
        }

        void Tree(G g, int legs, Deco deco, bool lit, bool snow)
        {
            using (g.At(-452, 206))
            {
                g.Ell(6, 4, 86, 14, 0x1B1440, N, 0, .16);
                g.Path("M-34,6 C-22,-30 -26,-80 -30,-130 L-58,-176 L-40,-184 L-12,-146 C-8,-170 -6,-190 -4,-206 L18,-204 C16,-180 16,-160 18,-142 C50,-160 84,-172 120,-196 L130,-180 C96,-158 56,-130 38,-104 C32,-60 34,-24 52,6 C36,2 28,8 18,12 C6,4 -8,6 -14,12 C-20,4 -28,4 -34,6Z", 0xA5755A, INK, 3.4);
                g.Path("M-34,6 C-22,-30 -26,-80 -30,-130 L-20,-130 C-14,-80 -14,-30 -14,12 C-20,4 -28,4 -34,6Z", 0x7F5648, N, 0, .8);
                g.Quad(10, -90, 14, -60, 12, -30, 0x7F5648, 2.6); g.Quad(24, -70, 22, -50, 26, -34, 0x7F5648, 2.2);
                uint c = snow ? 0x4E9F78u : 0x6CC078u, cs = snow ? 0x3B8068u : 0x4DA067u, ch = snow ? 0xFFFFFFu : 0x98DC8Au;
                double[] p = { -120, -228, 58, -70, -290, 66, 0, -322, 70, 72, -286, 64, 122, -230, 56, -60, -210, 56, 20, -220, 66, 78, -206, 46 };
                g.Puffs(p, c, INK, 3.4);
                using (g.Clip("M-190,-400 L190,-400 L190,-150 L-190,-150Z")) { g.Puffs(new double[] { -112, -212, 40, -52, -196, 42, 26, -196, 46, 84, -194, 34, 124, -214, 34 }, cs, N, 0, .75); if (!snow) g.Puffs(new double[] { -78, -312, 34, -8, -346, 38, 62, -312, 30, -124, -250, 24, 120, -252, 22 }, ch, N, 0, .7); }
                if (snow) { double[] cp = { -120, -228, 58, -70, -290, 66, 72, -286, 64, 122, -230, 56, 0, -322, 70 }; for (int i = 0; i < cp.Length; i += 3) using (g.At(cp[i], cp[i + 1], cp[i] * .16, cp[i + 2] / 70)) g.Path("M-52,-46 C-34,-76 34,-76 52,-46 C44,-34 34,-44 24,-34 C14,-24 6,-40 -6,-32 C-18,-24 -26,-42 -36,-36 C-44,-32 -50,-38 -52,-46Z", 0xFFFFFF); }
                double[] hs = { -98, -240, -40, -268, 12, -296, 66, -250, 104, -214, -10, -214, 40, -340, -70, -322 };
                if (deco != Deco.Natal) for (int i = 0; i < hs.Length; i += 2) g.Heart(hs[i], hs[i + 1], .85, i % 4 == 0 ? 0xF2607Du : 0xFF8FA3u, M.R(i, -14, 14));
                if (legs >= 1) { using (g.At(6, -62, -3)) { g.Heart(0, 0, 2.05, 0xE8C39A, 0, 1, false); g.Heart(0, 0, 1.75, 0xF6DDB8, 0, 1, false); g.Txt("W+T", 0, -7, 13, 0x6B3F3A); } }
            }
        }

        void House(G g, int legs, Deco deco, bool lit, bool snow)
        {
            uint win = lit ? 0xFFE08Au : 0xBDEBF5u;
            using (g.At(440, 206))
            {
                g.Ell(0, 6, 172, 20, 0x1B1440, N, 0, .16);
                // chaminé torta
                g.Path("M96,-196 L150,-222 L150,-262 L176,-262 L176,-206 L108,-166Z", 0x9AA3B8, INK, 3.4); g.Path("M142,-276 L184,-276 L180,-260 L146,-260Z", 0x7C859C, INK, 3.2);
                const string H = "M-150,0 C-146,-66 -118,-156 -82,-236 C-56,-298 -22,-352 42,-380 C96,-402 150,-372 147,-326 C146,-294 112,-280 92,-294 C82,-302 84,-316 95,-320 C74,-310 76,-264 90,-212 C108,-140 148,-70 150,0 C96,24 -96,24 -150,0Z";
                g.Path(H, 0x60CBE0);
                using (g.Clip(H))
                {
                    g.Path("M-200,60 L-200,-420 L20,-420 C-6,-300 18,-210 -2,-120 C-14,-60 2,-10 0,60Z", 0xFBDC72);
                    g.Path("M-160,20 C-156,-66 -118,-156 -82,-236 C-60,-290 -30,-340 10,-366 C-40,-280 -70,-180 -84,-120 C-96,-60 -104,-10 -104,30Z", 0xE9BC58, N, 0, .8);
                    g.Path("M150,20 C150,-70 108,-140 90,-212 C78,-260 76,-300 90,-320 C62,-310 54,-262 68,-200 C84,-130 112,-60 112,26Z", 0x3F9FCF, N, 0, .8);
                    g.Quad(40, -352, 90, -372, 122, -346, 0x9BE3F2, 9, .9);
                }
                for (int i = 0; i < 12; i++) { double y = -350 + i * 31; double sx = 8 * Math.Sin(i * .62) + (i < 2 ? 8 : 2); g.Line(sx - 9, y, sx + 9, y + 3, INK, 2.6); }
                g.Path(H, N, INK, 3.8); g.Quad(92, -294, 84, -312, 100, -326, INK, 3.2);
                // barra da casa
                g.Path("M-164,-8 C-166,-36 -150,-46 -128,-40 C-60,-22 60,-22 128,-40 C150,-46 166,-36 164,-8 C162,14 150,18 132,20 C50,34 -50,34 -132,20 C-150,18 -162,14 -164,-8Z", 0xFFF6E6, INK, 3.6);
                g.Path("M-160,-2 C-100,18 100,18 160,-2 C160,12 150,18 132,20 C50,34 -50,34 -132,20 C-150,18 -160,12 -160,-2Z", 0xE8D5C4, N, 0, .8);
                // porta
                g.Path("M-82,24 L-82,-68 C-82,-116 -4,-116 -4,-68 L-4,28 C-30,31 -56,29 -82,24Z", 0x8A614F, INK, 3.6);
                g.Path("M-73,22 L-73,-66 C-73,-104 -13,-104 -13,-66 L-13,26 C-34,28 -54,26 -73,22Z", 0xC98F62, INK, 2.4);
                g.Line(-53, 24, -53, -88, 0x9A6B4C, 2.4); g.Line(-33, 26, -33, -88, 0x9A6B4C, 2.4);
                g.Raw = lit; g.Heart(-43, -56, 1.15, win); g.Raw = false; g.Ell(-22, -16, 4, 4, 0xFBDC72, INK, 2.2);
                g.Path("M-96,26 C-80,20 -8,22 8,28 C10,38 -4,42 -44,42 C-84,42 -100,36 -96,26Z", 0xCBC3D2, INK, 3);
                // janela redonda com jardineira
                g.Ell(66, -112, 34, 34, 0x8A614F, INK, 3.4); g.Raw = lit; g.Ell(66, -112, 25, 25, win, INK, 2.4); g.Raw = false; g.Line(66, -137, 66, -87, INK, 3.4); g.Line(41, -112, 91, -112, INK, 3.4);
                if (!lit) g.Quad(50, -122, 54, -130, 62, -132, 0xFFFFFF, 3.4, .9);
                g.Path("M28,-78 L104,-78 L98,-58 L34,-58Z", 0xC98F62, INK, 3); g.Flower(42, -84, .62, 0); g.Flower(66, -88, .68, 20, 0xFFFFFF); g.Flower(90, -84, .62, 40);
                // janelinha do sótão
                g.Ell(-30, -212, 19, 19, 0x8A614F, INK, 3); g.Raw = lit; g.Ell(-30, -212, 12.5, 12.5, win, INK, 2.2); g.Raw = false; g.Line(-30, -224, -30, -200, INK, 2.6);
                g.Flower(-86, -170, 1.25, 12); g.Flower(-28, -298, 1.05, -8); g.Flower(-112, -78, 1.15, 30);
                if (snow)
                {
                    g.Path("M-24,-344 C-4,-366 20,-374 42,-380 C96,-402 150,-372 147,-326 C140,-346 128,-352 116,-342 C104,-356 88,-358 74,-344 C58,-358 40,-352 28,-338 C14,-346 -6,-338 -24,-344Z", 0xFFFFFF, INK, 2.8);
                    g.Path("M-166,-14 C-168,-40 -150,-50 -128,-44 C-60,-26 60,-26 128,-44 C150,-50 168,-40 166,-14 C146,-22 130,-8 112,-18 C80,-4 50,-14 20,-6 C-10,-16 -60,-2 -90,-12 C-120,-4 -146,-22 -166,-14Z", 0xFFFFFF, INK, 2.4);
                    g.Path("M140,-276 C142,-290 184,-290 186,-276Z", 0xFFFFFF, INK, 2.6);
                }
            }
        }

        void Decor(G g, Deco d, bool lit)
        {
            if (d == Deco.SaoJoao || d == Deco.Carnaval || d == Deco.Niver || d == Deco.AnoNovo)
            {
                uint[] c = { 0xF2607D, 0xFBDC72, 0x60CBE0, 0x8ED37F, 0xB593EA, 0xFF9F5A };
                for (int k = 0; k < 2; k++)
                {
                    double x0 = k == 0 ? -330 : -330, y0 = k == 0 ? 0 : -64, x1 = k == 0 ? 330 : 352, y1 = k == 0 ? -14 : -84, sag = 74;
                    g.Quad(x0, y0, (x0 + x1) / 2, (y0 + y1) / 2 + sag * 2, x1, y1, INK, 2.4);
                    for (int i = 1; i < 14; i++) { double u = i / 14.0, x = M.L(x0, x1, u), y = (1 - u) * (1 - u) * y0 + 2 * u * (1 - u) * ((y0 + y1) / 2 + sag * 2) + u * u * y1; using (g.At(x, y, M.L(12, -12, u))) g.Path(d == Deco.SaoJoao ? "M-13,0 L13,0 L13,30 L0,20 L-13,30Z" : "M-13,0 L13,0 L0,28Z", c[(i + k * 2) % 6], INK, 2.4); }
                }
            }
            if (d == Deco.Halloween) for (int i = 0; i < 3; i++) using (g.At(new[] { -250.0, 330, -560 }[i], new[] { 206.0, 246, 236 }[i], 0, new[] { .9, 1.1, .7 }[i]))
                    { g.Ell(-14, -18, 18, 20, 0xF08A3C, INK, 3); g.Ell(14, -18, 18, 20, 0xF08A3C, INK, 3); g.Ell(0, -18, 17, 22, 0xF99B4A, INK, 3); g.Line(0, -40, 4, -50, 0x4F8A4B, 6); uint e = lit ? 0xFFE98Au : INK; g.Path("M-14,-22 L-8,-30 L-3,-22Z M3,-22 L8,-30 L14,-22Z", e); g.Heart(0, -11, .7, e, 0, 1, false); }
            if (d == Deco.Pascoa) for (int i = 0; i < 9; i++) using (g.At(M.R(i + 900, -340, 300), M.R(i + 910, 184, 262), M.R(i, -20, 20), .9)) { uint[] c = { 0xF9A8BC, 0xFBDC72, 0x8FDDF0, 0xC9B2F2 }; g.Path("M0,-22 C10,-22 14,-6 14,2 C14,12 8,16 0,16 C-8,16 -14,12 -14,2 C-14,-6 -10,-22 0,-22Z", c[i % 4], INK, 2.6); g.Poly(new double[] { -12, -2, -6, 3, 0, -2, 6, 3, 12, -2 }, false, false, N, 0xFFFFFF, 3); }
        }

        // ------------------------------------------------------------------ partes vivas da ilha
        public static double[] Bough = { -326, 24 };   // galho da Estrelinha
        public void Live(G g, Frame f)
        {
            double T = f.T, nt = Night(f.tod);
            for (int i = 0; i < 5; i++) { double u = M.Mod(T * .16 + i / 5.0, 1); g.Ell(604 + Math.Sin(u * 5 + i) * 10 + u * 34 + f.wind * u * 120, -78 - u * 130, 8 + u * 20, 7 + u * 17, 0xFFFFFF, N, 0, .5 * Math.Sin(u * Math.PI)); }
            if (nt > .02) { g.Glow(506, 94, 120, 0xFFD36B, .55 * nt); g.Glow(397, 150, 80, 0xFFD36B, .4 * nt); g.Glow(410, -6, 60, 0xFFD36B, .4 * nt); }
            if (f.Has(3) && f.showBalloon) { double bx = 262 + Math.Sin(T * .8) * 9 + f.wind * 40, by = 20 + Math.Sin(T * 1.1) * 4; g.Quad(262, 148, 262 - Math.Sin(T * .8) * 14, 90, bx, by + 30, INK, 1.8); Pr.HeartBalloon(g, bx, by, 1, Math.Sin(T * .8) * 5); }
            if (f.Has(4) && f.showStarPet) { double sx = Bough[0], sy = Bough[1] + Math.Sin(T * 1.4) * 4; g.Quad(sx, -4, sx + 3, 4, sx, sy - 14, INK, 1.8); Pr.StarPet(g, sx, sy, 17, T, nt > .5 ? Eye.Happy : Eye.Open, .35 + .65 * nt); }
            if (f.Has(7)) for (int i = 0; i < 7; i++) { double u = M.Mod(T * .05 + M.R(i), 1), x = M.L(-600, 500, u) + i * 20, y = 170 - Math.Sin(u * 3.1) * M.R(i + 5, 80, 210) + Math.Sin(T + i) * 8; Pr.Seed(g, x, y, .38, Math.Sin(T + i) * 20, M.In(u, 0, 1, .15) * .85); if (nt > .3) g.Glow(x, y, 16, 0xFFF0B8, .5 * nt * M.In(u, 0, 1, .15)); }
            if (f.Has(8) && nt > .02) g.Glow(-600, 122, 150 + Math.Sin(T * 7) * 3, 0xFFC95E, .62 * nt);
            if (f.deco == Deco.Natal) XmasLights(g, T);
            if (f.deco == Deco.SaoJoao) Pr.Bonfire(g, -150, 206, .8, T);
            if (!double.IsNaN(f.snail)) SnailAt(g, f.snail, T);
        }
        void XmasLights(G g, double T)
        {
            uint[] c = { 0xFF5C6C, 0xFFD94F, 0x57D9F2, 0x7BE07A, 0xFF9AE0 };
            double[] rows = { -590, 0, -318, 0, 64, -570, -46, -334, -50, 56, -526, -96, -378, -98, 40 };
            for (int r = 0; r < rows.Length; r += 5) for (int i = 0; i <= 8; i++)
                { double u = i / 8.0, x = M.L(rows[r], rows[r + 2], u), y = M.L(rows[r + 1], rows[r + 3], u) + Math.Sin(u * Math.PI) * rows[r + 4] * .6; bool on = Math.Sin(T * 2.4 + i * 1.9 + r) > -.35; uint k = c[(i + r) % 5]; if (on) g.Glow(x, y, 24, k, .8); bool raw = g.Raw; g.Raw = on; g.Ell(x, y, 5.6, 7, on ? k : M.Mix(k, 0x2B2440, .5), INK, 1.8); g.Raw = raw; }
            double[] hs = { 300, 128, 350, 158, 410, 172, 470, 172, 530, 158, 582, 126 };
            for (int i = 0; i < hs.Length; i += 2) { bool on = Math.Sin(T * 2 + i) > -.3; uint k = c[(i / 2) % 5]; if (on) g.Glow(hs[i], hs[i + 1] + 14, 22, k, .8); bool raw = g.Raw; g.Raw = on; g.Ell(hs[i], hs[i + 1] + 14, 5.6, 7, on ? k : M.Mix(k, 0x2B2440, .5), INK, 1.8); g.Raw = raw; }
            g.Glow(-452, -192, 90, 0xFFE07A, .7); bool rw = g.Raw; g.Raw = true; g.Star(-452, -194, 30, 0xFFE07A, 0xA86B2A, 3, Math.Sin(T) * 6); g.Raw = rw;
        }
        /// <summary>O caracol atravessa a ilha e sobe na casa ao longo das dez noites.</summary>
        public static void SnailAt(G g, double p, double T)
        {
            double[] x = { -592, 236, 282, 300, 330, 372, 420, 470 }, y = { 246, 252, 226, 190, 74, -40, -122, -172 }, a = { 0, 0, -30, -82, -70, -64, -46, -20 }, k = { 0, .50, .56, .6, .7, .82, .92, 1 };
            p = M.Cl(p); for (int i = 1; i < k.Length; i++) if (p <= k[i]) { double u = M.P(p, k[i - 1], k[i]); Pr.Snail(g, M.L(x[i - 1], x[i], u), M.L(y[i - 1], y[i], u), M.L(a[i - 1], a[i], u), .5, T, false); return; }
        }
        // ------------------------------------------------------------------ clima
        public void Weather(G g, Frame f, double W)
        {
            if (f.deco == Deco.Natal) { g.Raw = true; for (int i = 0; i < 110; i++) { double sp = M.R(i, 34, 80), y = M.Mod(M.R(i + 1000) * 1140 + f.T * sp, 1140) - 570, x = M.Mod(M.R(i + 2000) * (W + 80) + Math.Sin(f.T * .7 + i) * 26 + f.wind * 200, W + 80) - W / 2 - 40; g.Dot(x, y, M.R(i + 3000, 1.6, 5), 0xFFFFFF, M.R(i + 4000, .5, .95)); } g.Raw = false; }
            if (f.deco == Deco.Carnaval || f.deco == Deco.Amor)
            {
                uint[] c = { 0xF2607D, 0xFBDC72, 0x60CBE0, 0x8ED37F, 0xB593EA };
                for (int i = 0; i < 46; i++) { double y = M.Mod(M.R(i + 1000) * 1140 + f.T * M.R(i, 30, 64), 1140) - 570, x = M.R(i + 2000) * W - W / 2 + Math.Sin(f.T * .8 + i) * 30, r = f.T * M.R(i, 30, 120) + i * 40; if (f.deco == Deco.Amor) { using (g.At(x, y, r, M.R(i, .6, 1.2), M.R(i, .6, 1.2) * (.4 + .6 * Math.Abs(Math.Sin(f.T + i))))) g.Path("M0,-10 C9,-8 9,6 0,10 C-9,6 -9,-8 0,-10Z", i % 3 == 0 ? 0xFFC4D2u : 0xF792ABu, N, 0, .85); } else using (g.At(x, y, r)) g.Rect(-5, -3, 10, 6, c[i % 5]); }
            }
        }
    }
}

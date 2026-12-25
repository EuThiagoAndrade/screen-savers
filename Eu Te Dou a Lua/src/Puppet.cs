// As marionetes da Wis e do Thiago, redesenhadas em vetor a partir de "wis e thiago.jpeg".
// Unidades locais: o boneco tem ~250 de altura, pés em (0,0), olhando para a direita.
using System;
using System.Windows;
using System.Windows.Media;

namespace WisThiago
{
    enum Eye { Open, Happy, Closed, Wide, Dizzy, Look }
    enum Mouth { Smile, Open, Oh, Flat, Sad, Smirk }

    sealed class Pup
    {
        public static bool Xmas;                 // gorrinho de Natal: pompom e barra de pelo

        public bool wis;
        public double x, y, s = 0.94;
        public int dir = 1;                      // 1 direita, -1 esquerda
        public double rot, sq = 1;               // giro do corpo inteiro (graus), achatamento
        public double hip, lean, headRot, look, lookY, hatRot, hatLift, hatScale = 1, braid;
        public double hLx = -38, hLy = -42, hRx = 38, hRy = -42;   // mãos
        public double fLx = -11, fLy = -3, fRx = 11, fRy = -3;     // pés
        public double toe;                       // 0 pés abertos, 1 pés para a frente
        public double shadow = 1, groundY = double.NaN, alpha = 1;
        public Eye eye = Eye.Open; public Mouth mouth = Mouth.Smile;
        public bool back, noHat, legsFront, soot, armsUp, old, glasses;
        public double hatFlower;                 // florzinha que nasce no chapéu do Thiago
        public double T;                         // relógio, para piscar e respirar

        public Pup(bool w, double t) { wis = w; T = t; }
        Pup Clone() { return (Pup)MemberwiseClone(); }

        // ------------------------------------------------------------------ poses
        /// <summary>Mistura a pose definida em "f" com a atual, peso w.</summary>
        public Pup Do(double w, Action<Pup> f)
        {
            if (w <= 0.001) return this;
            Pup b = Clone(); f(b);
            rot = M.L(rot, b.rot, w); sq = M.L(sq, b.sq, w); hip = M.L(hip, b.hip, w); lean = M.L(lean, b.lean, w);
            headRot = M.L(headRot, b.headRot, w); look = M.L(look, b.look, w); lookY = M.L(lookY, b.lookY, w);
            hatRot = M.L(hatRot, b.hatRot, w); hatLift = M.L(hatLift, b.hatLift, w); braid = M.L(braid, b.braid, w);
            hLx = M.L(hLx, b.hLx, w); hLy = M.L(hLy, b.hLy, w); hRx = M.L(hRx, b.hRx, w); hRy = M.L(hRy, b.hRy, w);
            fLx = M.L(fLx, b.fLx, w); fLy = M.L(fLy, b.fLy, w); fRx = M.L(fRx, b.fRx, w); fRy = M.L(fRy, b.fRy, w);
            toe = M.L(toe, b.toe, w); x = M.L(x, b.x, w); y = M.L(y, b.y, w); s = M.L(s, b.s, w); shadow = M.L(shadow, b.shadow, w);
            if (w > 0.5) { eye = b.eye; mouth = b.mouth; back = b.back; noHat = b.noHat; legsFront = b.legsFront; soot = b.soot; dir = b.dir; armsUp = b.armsUp; glasses = b.glasses; }
            return this;
        }
        /// <summary>Aplica a pose entre t0 e t1.</summary>
        public Pup Do(double t, double t0, double t1, Action<Pup> f, double fade = 0.3) { return Do(M.In(t, t0, t1, fade), f); }

        /// <summary>Caminha pelos quadros-chave (tempo,x). Pernas, braços e direção saem da velocidade.</summary>
        public Pup Go(double t, params double[] k)
        {
            x = M.K(t, k);
            double v = (M.K(t + .05, k) - M.K(t - .05, k)) / .1, sp = Math.Abs(v);
            for (int i = 2; i < k.Length; i += 2)
            {
                if (t < k[i - 2] - .001 && i > 2) break;
                if (Math.Abs(k[i + 1] - k[i - 1]) > 1) dir = k[i + 1] > k[i - 1] ? 1 : -1;
            }
            Walk(M.Cl(sp / 45), x / (sp > 190 ? 17 : 13), M.Cl((sp - 170) / 120));
            return this;
        }
        /// <summary>Ciclo de passos. w intensidade, ph fase, run 0 anda 1 corre.</summary>
        public Pup Walk(double w, double ph, double run)
        {
            if (w <= 0) return this;
            ph *= dir;
            double a = Math.Sin(ph), b = Math.Cos(ph), st = M.L(17, 25, run), up = M.L(8, 17, run);
            fLx = M.L(fLx, a * st, w); fLy = M.L(fLy, -3 - Math.Max(0, b) * up, w);
            fRx = M.L(fRx, -a * st, w); fRy = M.L(fRy, -3 - Math.Max(0, -b) * up, w);
            hLx = M.L(hLx, -26 - a * 16 - run * 6, w); hLy = M.L(hLy, -46 - run * 16 - Math.Abs(a) * 5, w);
            hRx = M.L(hRx, 26 + a * 16 + run * 6, w); hRy = M.L(hRy, -46 - run * 16 - Math.Abs(a) * 5, w);
            hip -= Math.Abs(b) * 3.5 * w; toe = M.L(toe, 1, w); lean += (3 + 9 * run) * w;
            headRot += Math.Sin(ph * 2) * 1.6 * w - run * 4 * w; look = M.L(look, .8, w); hatRot -= (2 + 6 * run + Math.Sin(ph * 2 - 1) * 2.5) * w; braid -= (6 + run * 28 + Math.Sin(ph * 2) * 5) * w;
            return this;
        }
        public Pup Wave() { hRx = 56 + Math.Sin(T * 11) * 7; hRy = -106 - Math.Cos(T * 11) * 3; headRot += Math.Sin(T * 5) * 3; mouth = Mouth.Open; return this; }
        public Pup Up() { hLx = -64; hLy = -134 + Math.Sin(T * 13) * 3; hRx = 64; hRy = -134 - Math.Sin(T * 13) * 3; return this; }
        public Pup Cheer() { Up(); eye = Eye.Happy; mouth = Mouth.Open; return this; }
        public Pup Sit() { hip = 33; fLx = -13; fLy = 9; fRx = 30; fRy = 7; toe = .55; legsFront = true; hLx = -36; hLy = -37; hRx = 36; hRy = -38; return this; }
        public Pup Dangle() { Sit(); fLx = 6 + Math.Sin(T * 2.2) * 5; fLy = 27; toe = 1; fRx = 30 + Math.Sin(T * 2.2 + 1.7) * 5; fRy = 25; shadow = 0; return this; }
        public Pup SitBack() { Sit(); back = true; legsFront = false; fLx = -40; fLy = -2; fRx = 40; fRy = -2; toe = 0; hLx = -34; hLy = -34; hRx = 34; hRy = -34; return this; }
        public Pup Laugh() { eye = Eye.Happy; mouth = Mouth.Open; headRot += Math.Sin(T * 15) * 2.6; hip += Math.Abs(Math.Sin(T * 15)) * 1.6; return this; }
        public Pup Think() { hRx = 20; hRy = -88; hLx = 6; hLy = -58; mouth = Mouth.Flat; headRot = -5; lookY = -1; return this; }
        public Pup Hold(double hx = 20, double hy = -62) { hLx = hx - 12; hLy = hy + 2; hRx = hx + 6; hRy = hy; return this; }
        public Pup Hug() { hRx = 46; hRy = -64; hLx = 34; hLy = -52; headRot = 8; lean = 4; x -= 10 * dir; eye = Eye.Happy; look = 1; return this; }
        public Pup Lie() { rot = -84 * dir; eye = Eye.Closed; hRx = 22; hRy = -60; hLx = 10; hLy = -58; shadow = 0; return this; }
        public Pup Fly() { hLx = -52; hLy = -98 + Math.Sin(T * 17) * 9; hRx = 52; hRy = -98 - Math.Sin(T * 17) * 9; fLx = -20 + Math.Sin(T * 14) * 8; fLy = 2; fRx = 20 + Math.Cos(T * 14) * 8; fRy = 2; mouth = Mouth.Oh; eye = Eye.Wide; shadow = 0; return this; }
        public Pup Cover() { hLx = -50; hLy = -116; hRx = 50; hRy = -116; armsUp = true; eye = Eye.Closed; mouth = Mouth.Flat; return this; }

        /// <summary>Gira em torno da barriga (cambalhota) em vez de em torno dos pés.</summary>
        public Pup Spin(double deg) { double h = 100 * s, a = deg * Math.PI / 180; rot = deg; x -= h * Math.Sin(a); y += -h + h * Math.Cos(a); return this; }
        /// <summary>Converte um ponto local (pés em 0,0) para o mundo.</summary>
        public Point W(double lx, double ly)
        {
            Matrix m = Matrix.Identity; m.Scale(dir * s / sq, s * sq); m.Rotate(rot); m.Translate(x, y); return m.Transform(new Point(lx, ly));
        }
        Point Upper(double lx, double ly) { Matrix m = Matrix.Identity; m.Translate(0, 38); m.Rotate(lean); m.Translate(0, -38 + hip); return m.Transform(new Point(lx, ly)); }
        public Point HandR { get { Point p = Upper(hRx, hRy); return W(p.X, p.Y); } }
        public Point HandL { get { Point p = Upper(hLx, hLy); return W(p.X, p.Y); } }
        public Point Head { get { Point p = Upper(0, -118); return W(p.X, p.Y); } }
        public Point Top { get { Point p = Upper(0, -262); return W(p.X, p.Y); } }

        // ------------------------------------------------------------------ desenho
        const uint YEL = 0xFBDC72, YELs = 0xE9BC58, YELh = 0xFFEFA6, BLU = 0x60CBE0, BLUs = 0x3F9FCF, BLUh = 0x9BE3F2;
        const uint SKIN = 0xFCE3D6, SKINs = 0xF6CBBB, BLUSH = 0xF6A79D, HAIR = 0x6E5A50, HAIRs = 0x57463F;
        const uint INK = G.INK;

        public void Draw(G g)
        {
            if (alpha <= 0.01) return;
            if (alpha < 0.99) { using (g.Fade(alpha)) Draw2(g); } else Draw2(g);
        }
        void Draw2(G g)
        {
            double gy = double.IsNaN(groundY) ? y : groundY;
            if (shadow > 0.01)
            {
                double h = M.Cl((gy - y) / 260); bool r = g.Raw; g.Raw = true;
                g.Ell(x + (legsFront ? 10 * dir : 0), gy + 1, 43 * s * (1 - h * .6), 8.5 * s * (1 - h * .6), 0x1B1440, G.N, 0, .24 * shadow * (1 - h * .7)); g.Raw = r;
            }
            using (g.At(x, y, rot, dir * s / sq, s * sq))
            {
                if (!legsFront) Legs(g);
                using (g.At(0, hip - 38, lean)) using (g.At(0, 38))
                {
                    if (back) { Arms(g); Dress(g); HeadBack(g); }
                    else
                    {
                        Dress(g);
                        if (!armsUp) Arms(g);
                        HeadFront(g);
                        if (armsUp) Arms(g);
                    }
                }
                if (legsFront) Legs(g);
            }
        }

        static void Noodle(G g, double x0, double y0, double x1, double y1, double len, double side, double w)
        {
            double dx = x1 - x0, dy = y1 - y0, d = Math.Sqrt(dx * dx + dy * dy); if (d < .01) d = .01;
            double b = d < len ? Math.Sqrt(len * len - d * d) * .55 : 0; b = Math.Max(b, 4);
            double nx = -dy / d * side, ny = dx / d * side;
            g.Quad(x0, y0, (x0 + x1) / 2 + nx * b, (y0 + y1) / 2 + ny * b, x1, y1, INK, w);
        }
        void Legs(G g)
        {
            double hy = -38 + hip;
            Noodle(g, -10, hy, fLx, fLy - 1, 34, legsFront ? 1 : -1, 7);
            Noodle(g, 10, hy, fRx, fRy - 1, 34, -1, 7);
            g.Line(fLx, fLy, fLx + M.L(-9, 10, toe), fLy + 1.2 - toe * .8, INK, 7.6);
            g.Line(fRx, fRy, fRx + M.L(9, 10, toe), fRy + 1.2 - toe * .8, INK, 7.6);
        }
        void Arms(G g)
        {
            Noodle(g, -14, -80, hLx, hLy, 50, 1, 6.4);
            Noodle(g, 14, -80, hRx, hRy, 50, -1, 6.4);
            g.Ell(hLx, hLy, 4.6, 4.9, INK); g.Ell(hRx, hRy, 4.6, 4.9, INK);
            if (hRy < -92) { double a = Math.Atan2(hRy + 80, hRx - 14); for (int i = -1; i <= 1; i++) g.Line(hRx, hRy, hRx + Math.Cos(a + i * .55) * 9, hRy + Math.Sin(a + i * .55) * 9, INK, 3.6); }
            if (hLy < -92) { double a = Math.Atan2(hLy + 80, hLx + 14); for (int i = -1; i <= 1; i++) g.Line(hLx, hLy, hLx + Math.Cos(a + i * .55) * 9, hLy + Math.Sin(a + i * .55) * 9, INK, 3.6); }
        }
        const string DRESS = "M-13,-86 L13,-86 C17,-70 24,-50 28,-38 C10,-30 -10,-30 -28,-38 C-24,-50 -17,-70 -13,-86Z";
        void Dress(G g)
        {
            uint c = wis ? YEL : BLU, sh = wis ? YELs : BLUs, hi = wis ? YELh : BLUh;
            g.Path(DRESS, c);
            g.Path("M-13,-86 L-6,-86 C-9,-70 -15,-50 -18,-34 C-22,-35 -26,-37 -28,-38 C-24,-50 -17,-70 -13,-86Z", sh);
            g.Path("M10,-82 L13,-82 C16,-68 21,-52 24,-41 L20,-39 C17,-52 13,-68 10,-82Z", hi, G.N, 0, .8);
            g.Path(DRESS, G.N, INK, 3.1);
        }
        void Braid(G g, double bx, double by, double side)
        {
            double a = 90 + side * -9 + braid * .9 + Math.Sin(T * 1.7 + side) * 2; double px = bx, py = by;
            double[] r = { 7.6, 7, 6.4 }; double[] cx = new double[3], cy = new double[3];
            for (int i = 0; i < 3; i++)
            {
                cx[i] = px; cy[i] = py; double an = a * Math.PI / 180; px += Math.Cos(an) * r[i] * 1.55; py += Math.Sin(an) * r[i] * 1.55; a += side * -5 + braid * .25;
            }
            using (g.At(px, py, a - 90)) g.Path("M-4,-5 L4,-5 L9,12 C3,16 -3,16 -9,12Z", old ? 0xE8E4EAu : HAIR, INK, 2.8);
            for (int i = 2; i >= 0; i--) { g.Ell(cx[i], cy[i], r[i], r[i] * .95, old ? 0xF4F1F5u : HAIR, INK, 2.8); g.Quad(cx[i] - 3, cy[i] - 2.5, cx[i], cy[i] - 4.5, cx[i] + 3, cy[i] - 2.5, old ? 0xD5CFDAu : 0x8E7768u, 1.4); }
        }
        void Ear(G g, double side, double shift)
        {
            using (g.At(side * 40 + shift, -118, 0, side, 1))
            {
                g.Path("M-2,-10 C6,-18 13,-22 16,-20 C19,-14 15,4 2,12Z", SKIN, INK, 3);
                g.Path("M2,-6 C6,-11 10,-14 12,-13 C13,-8 10,2 3,6Z", SKINs);
            }
        }
        void HeadFront(G g)
        {
            using (g.At(0, -86, headRot)) using (g.At(0, 86))
            {
                double fx = look * 5, fy = lookY * 4;
                Ear(g, -1, -fx * .25 + 1); Ear(g, 1, -fx * .25 - 1);
                if (wis) { Braid(g, -45, -101, -1); Braid(g, 44, -101, 1); }
                g.Ell(0, -118, 42, 33, SKIN);
                g.Path("M-40,-110 C-36,-92 -18,-85 0,-85 C14,-85 28,-90 36,-100 C24,-93 12,-91 0,-91 C-18,-91 -32,-97 -40,-110Z", SKINs, G.N, 0, .7);
                g.Ell(0, -118, 42, 33, G.N, INK, 3.2);
                Face(g, fx, fy);
                if (noHat || hatLift > 1) HairTop(g);
                if (!noHat) using (g.At(0, -140 - hatLift, hatRot, hatScale)) using (g.At(0, 140)) Hat(g);
            }
        }
        void HairTop(G g)
        {
            uint h = old ? 0xF1EDF3u : HAIR;
            g.Path("M-42,-126 C-44,-160 -16,-162 0,-161 C18,-162 44,-158 42,-126 C30,-142 10,-146 -4,-146 C-20,-146 -34,-140 -42,-126Z", h, INK, 3);
            if (!wis) { g.Quad(-4, -160, -2, -172, 8, -172, INK, 3); g.Quad(4, -160, 8, -168, 16, -166, INK, 3); }
        }
        void Face(G g, double fx, double fy)
        {
            if (soot) { g.Puffs(new double[] { fx - 20, -118, 14, fx - 4, -112, 15, fx + 14, -120, 15, fx + 24, -110, 9, fx - 8, -128, 10 }, 0x5A5063, G.N, 0, 1); }
            g.Ell(-27 + fx * 1.1, -108 + fy, 6.4, 5, BLUSH, G.N, 0, .85); g.Ell(27 + fx * .7, -108 + fy, 6.4, 5, BLUSH, G.N, 0, .85);
            double ey = -121 + fy, el = -18 + fx, er = 18 + fx * .85;
            double ph = M.Mod(T + (wis ? 1.3 : 0), 3.7); double bl = ph < .14 ? Math.Abs(ph - .07) / .07 : 1;
            uint dark = soot ? 0xFFFFFFu : INK;
            for (int i = 0; i < 2; i++)
            {
                double ex = i == 0 ? el : er; double sd = i == 0 ? -1 : 1;
                switch (eye)
                {
                    case Eye.Happy: g.Quad(ex - 6, ey + 3, ex, ey - 7, ex + 6, ey + 3, dark, 3); break;
                    case Eye.Closed: g.Quad(ex - 6, ey - 1, ex, ey + 7, ex + 6, ey - 1, dark, 2.8); break;
                    case Eye.Wide: g.Ell(ex, ey - 1, 7.4, 8.8, 0xFFFFFF, INK, 2.4); g.Ell(ex + look, ey - 1 + lookY * 2, 3.2, 3.8, INK); break;
                    case Eye.Dizzy: g.Line(ex - 5, ey - 5, ex + 5, ey + 5, dark, 2.8); g.Line(ex + 5, ey - 5, ex - 5, ey + 5, dark, 2.8); break;
                    default:
                        if (soot) g.Ell(ex, ey, 7, 8 * bl + .6, 0xFFFFFF);
                        g.Ell(ex, ey, 4.1, Math.Max(.9, 6.6 * bl), INK); if (bl > .6) g.Dot(ex + 1.3, ey - 2.4, 1.3, 0xFFFFFF, .85); break;
                }
                if (wis && eye != Eye.Dizzy)
                {
                    double ly = eye == Eye.Closed ? ey + 2 : ey - 4;
                    g.Line(ex + sd * 4.5, ly, ex + sd * 8.5, ly - 2.6, INK, 1.7); g.Line(ex + sd * 4.8, ly + 2.8, ex + sd * 9, ly + 1.6, INK, 1.6);
                }
            }
            if (old || glasses) { for (int i = 0; i < 2; i++) g.Ell(i == 0 ? el : er, ey, 10.5, 10, old ? 0xFFFFFFu : 0x2B2440u, INK, 2.2, old ? .35 : .95); g.Line(el + 10, ey - 1, er - 10, ey - 1, INK, 2.2); }
            double mx = fx * 1.05, my = -105 + fy;
            switch (mouth)
            {
                case Mouth.Smile: g.Quad(mx - 7, my - 1, mx, my + 8, mx + 7, my - 1, dark, 2.8); break;
                case Mouth.Smirk: g.Quad(mx - 6, my + 1, mx + 2, my + 5, mx + 8, my - 3, dark, 2.8); break;
                case Mouth.Flat: g.Line(mx - 5, my + 2, mx + 5, my + 2, dark, 2.8); break;
                case Mouth.Sad: g.Quad(mx - 7, my + 5, mx, my - 3, mx + 7, my + 5, dark, 2.8); break;
                case Mouth.Oh: g.Ell(mx, my + 2, 4.4, 5.4, 0x7A3048, INK, 2.4); break;
                case Mouth.Open:
                    using (g.At(mx, my))
                    {
                        g.Path("M-11.5,-4.5 C-5,-2.5 5,-2.5 11.5,-4.5 C11,5 6,10.5 0,10.5 C-6,10.5 -11,5 -11.5,-4.5Z", 0x55243F, INK, 2.6);
                        g.Path("M-6.5,6 C-3,2.5 3,2.5 6.5,6 C4,9 2,9.6 0,9.6 C-2,9.6 -4,9 -6.5,6Z", 0xF27E82);
                    }
                    break;
            }
        }

        const string HATT = "M43,-134 C40,-150 30,-180 19,-204 C12,-220 5,-233 -4,-241 C-12,-248 -24,-251 -33,-248 C-45,-244 -50,-231 -46,-221 C-43,-212 -32,-210 -27,-216 C-28,-203 -31,-190 -34,-179 C-38,-163 -42,-148 -44,-134 C-28,-153 26,-153 43,-134Z";
        const string HATW = "M-47,-130 C-48,-160 -48,-195 -46,-222 C-44,-238 -38,-246 -30,-244 C-20,-241 -12,-232 -6,-222 C8,-200 24,-175 34,-158 C38,-151 41,-146 43,-138 C20,-157 -22,-157 -47,-130Z";
        /// <summary>Só o chapéu, nas coordenadas do boneco (dá para fazê-lo voar sozinho).</summary>
        public void Hat(G g)
        {
            if (wis)
            {
                g.Path("M-45,-127 C-36,-146 -14,-152 -4,-151 C-12,-138 -26,-127 -44,-122Z", old ? 0xF4F1F5u : HAIR, INK, 2.8);
                g.Path("M-4,-151 C6,-153 28,-153 42,-140 L41,-134 C24,-133 6,-140 -4,-151Z", old ? 0xF4F1F5u : HAIR, INK, 2.8);
                g.Path(HATW, YEL);
                g.Path("M-47,-130 C-48,-160 -48,-195 -46,-222 C-44,-238 -38,-246 -30,-244 C-40,-236 -38,-200 -37,-180 C-36,-165 -37,-150 -38,-139 C-42,-136 -45,-133 -47,-130Z", YELs);
                g.Path("M-12,-226 C2,-206 20,-176 32,-155 C26,-160 14,-176 6,-190 C-2,-204 -10,-216 -12,-226Z", YELh, G.N, 0, .9);
                g.Path(HATW, G.N, INK, 3.2);
                g.Flower(-5, -217, .92, 8); g.Flower(23, -176, .92, -14); g.Flower(-45, -163, .95, 20);
            }
            else
            {
                g.Path(HATT, BLU);
                g.Path("M-44,-134 C-42,-148 -38,-163 -34,-179 C-31,-190 -28,-203 -27,-216 C-20,-205 -22,-180 -26,-165 C-29,-154 -31,-148 -32,-143 C-37,-141 -41,-138 -44,-134Z", BLUs);
                g.Path("M-2,-236 C10,-226 20,-196 28,-178 C33,-166 36,-154 38,-144 C32,-152 28,-166 22,-180 C14,-198 6,-222 -2,-236Z", BLUh, G.N, 0, .9);
                g.Path(HATT, G.N, INK, 3.2);
                g.Quad(-27, -216, -24, -226, -33, -228, INK, 2.8);
                if (hatFlower > 0) { g.Quad(-20, -247, -22, -260, -18, -262 - 14 * hatFlower, 0x4F9A5B, 3.4 * hatFlower); g.Flower(-18, -266 - 14 * hatFlower, 1.25 * hatFlower, Math.Sin(T * 2) * 12); }
            }
            if (Xmas)
            {
                if (wis) { g.Puffs(new double[] { -46, -132, 7, -36, -140, 7, -24, -146, 7.4, -11, -150, 7.4, 3, -151, 7.4, 17, -149, 7.4, 30, -145, 7, 41, -138, 6.6 }, 0xFFFFFF, INK, 2.6); g.Ell(-36, -246, 9, 9, 0xFFFFFF, INK, 2.8); }
                else { g.Puffs(new double[] { -43, -136, 7, -32, -143, 7.2, -20, -147, 7.4, -7, -149, 7.4, 6, -149, 7.4, 19, -147, 7.4, 31, -143, 7.2, 42, -136, 7 }, 0xFFFFFF, INK, 2.6); g.Ell(-42, -224, 9, 9, 0xFFFFFF, INK, 2.8); }
            }
        }
        void HeadBack(G g)
        {
            using (g.At(0, -86, headRot)) using (g.At(0, 86))
            {
                Ear(g, -1, 0); Ear(g, 1, 0);
                uint h = old ? 0xF1EDF3u : HAIR;
                g.Ell(0, -118, 42, 33, h, INK, 3.2);
                if (wis) { g.Path("M-34,-104 C-24,-86 -8,-82 0,-88 C8,-82 24,-86 34,-104Z", h, INK, 2.6); Braid(g, -40, -97, -1); Braid(g, 40, -97, 1); }
                using (g.At(0, -140, hatRot)) using (g.At(0, 140))
                {
                    if (wis)
                    {
                        const string H = "M-46,-128 C-48,-160 -48,-195 -46,-222 C-44,-238 -38,-246 -30,-244 C-20,-241 -12,-232 -6,-222 C8,-200 24,-175 34,-158 C40,-150 43,-140 44,-128 C24,-106 -24,-106 -46,-128Z";
                        g.Path(H, YEL); g.Path("M-46,-128 C-48,-160 -48,-195 -46,-222 C-44,-238 -38,-246 -30,-244 C-38,-220 -34,-160 -18,-113 C-30,-116 -40,-121 -46,-128Z", YELs); g.Path(H, G.N, INK, 3.2);
                        g.Flower(18, -172, .95, 10); if (Xmas) g.Ell(-36, -246, 9, 9, 0xFFFFFF, INK, 2.8);
                    }
                    else
                    {
                        const string H = "M44,-128 C42,-150 30,-180 19,-204 C12,-220 5,-233 -4,-241 C-12,-248 -24,-251 -33,-248 C-45,-244 -50,-231 -46,-221 C-43,-212 -32,-210 -27,-216 C-28,-203 -31,-190 -34,-179 C-38,-163 -43,-148 -45,-128 C-24,-106 24,-106 44,-128Z";
                        g.Path(H, BLU); g.Path("M-45,-128 C-43,-148 -38,-163 -34,-179 C-31,-190 -28,-203 -27,-216 C-18,-190 -20,-140 -14,-112 C-28,-114 -38,-120 -45,-128Z", BLUs); g.Path(H, G.N, INK, 3.2);
                        g.Quad(-27, -216, -24, -226, -33, -228, INK, 2.8); if (Xmas) g.Ell(-42, -224, 9, 9, 0xFFFFFF, INK, 2.8);
                    }
                }
            }
        }
    }
}

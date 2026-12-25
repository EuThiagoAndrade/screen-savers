// A vida entre uma noite e outra: cenas curtas, sorteadas, com um imprevisto cada.
using System;
using System.Windows;
using System.Windows.Media;

namespace WisThiago
{
    static partial class Scenes
    {
        static void Cafe(Frame f)
        {
            double t = f.t; f.Cam(0, 0, 0, 1.05, 8, 0, 50, 1.45, 15, 0, 50, 1.45, 18, 60, 10, 1.15, 38, 40, 30, 1.25);
            Pup w = Put(f.Wis(), -50, 1), h = f.Thi(); h.Go(t, 1.4, 340, 7, 50); h.Do(1, p => { p.hLx = -34; p.hLy = -66; p.hRx = 34; p.hRy = -66; }); w.Do(1 - M.S(t, 9.8, 10.2), p => { p.eye = Eye.Closed; p.headRot = Math.Sin(t * 1.3) * 9; p.lookY = .5; }); w.Do(t, 7.6, 40, p => { p.hRx = 34; p.hRy = -66; });
            w.Do(t, 9.4, 12, p => { p.hRx = 12; p.hRy = -92; }); h.Do(t, 11.6, 13.8, p => { p.hLx = 10; p.hLy = -92; }); w.Do(t, 12, 17, p => { p.eye = Eye.Happy; p.headRot = 5; }); h.Do(t, 13.8, 17, p => p.eye = Eye.Happy);
            w.Do(t, 18, 21, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.look = 1; p.lookY = -.8; }); h.Do(t, 19.2, 24, p => { p.eye = Eye.Wide; p.mouth = Mouth.Flat; p.lookY = .8; }); w.Do(t, 21.4, 27.6, p => p.Laugh()); h.Do(t, 24.4, 27.6, p => p.Laugh()); w.Do(t, 28, 40, p => p.eye = Eye.Happy); h.Do(t, 31, 40, p => p.eye = Eye.Happy);
            f.Main(g =>
            {
                w.Draw(g); h.Draw(g); bool given = t > 7.8; Point a = given ? w.HandR : h.HandR, b = h.HandL; Pr.Cup(g, a.X + 6, a.Y - 4, 1, t); Pr.Cup(g, b.X - 6, b.Y - 4, 1, t + 1, t > 19 && t < 29 ? 0 : 1);
                double u = M.P(t, 17, 19); if (t > 17 && t < 19) Pr.Fish(g, M.L(860, b.X - 6, u), M.L(470, b.Y - 26, u) - Math.Sin(u * 3.14) * 520, 1, -60 + u * 170 + 180, 0xFF9F5A); if (t >= 19 && t < 28.6) Pr.Fish(g, b.X - 6 + Math.Sin(t * 9) * 2, b.Y - 30, .85, 90 + Math.Sin(t * 12) * 9, 0xFF9F5A);
                if (t > 19 && t < 19.8) for (int i = 0; i < 9; i++) { double q = (t - 19) / .8; g.Ell(b.X + (i - 4) * 14 * q, b.Y - 30 - M.R(i, 40, 90) * Math.Sin(q * 3.14), 4, 5, 0x7A4B3A); } double v = M.P(t, 28.6, 30.8); if (v > 0 && v < 1) Pr.Fish(g, M.L(b.X, -900, v), M.L(b.Y - 30, 480, v) - Math.Sin(v * 3.14) * 420, 1, -120 - v * 110, 0xFF9F5A); if (t > 32) Pr.Hearts(g, 0, 20, t - 32, 6, 9);
            });
            f.Cap(2.4, 7.4, "Bom dia, em voz baixa."); f.Cap(9.4, 15.6, "Café, duas conversas e nenhuma pressa."); f.Cap(20.6, 27, "E um peixe. O peixe não estava na receita.");
        }

        static void Regador(Frame f)
        {
            double t = f.t; f.Cam(0, -40, 20, 1.15, 10, -30, 20, 1.2, 14, 10, 10, 1.4, 36, 30, 10, 1.4); Pup w = f.Wis(), h = Put(f.Thi(), 84, -1); double box = 92; w.Go(t, 0, -260, 1.6, -250, 8.2, -250, 11, -10); if (t < 8.2) w.dir = 1; double hop = M.P(t, 11.2, 11.8), off = M.P(t, 22.4, 23);
            if (hop > 0) { w.groundY = GY - (hop >= 1 && off <= 0 ? box : 0); w.y = GY - box * hop - Math.Sin(hop * 3.14) * 40; w.dir = 1; if (off > 0) { w.x = M.L(-10, -58, off); w.y = GY - box * (1 - off) - Math.Sin(off * 3.14) * 30; w.groundY = GY; } }
            w.Do(t, 0, 21, p => { p.hRx = 46; p.hRy = -84; p.look = 1; }); w.Do(t, 12, 17.4, p => { p.hRx = 48; p.hRy = -138; p.lookY = .4; }); w.Do(t, 18, 22, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; }); w.Do(t, 23.6, 29, p => p.Laugh()); w.Do(t, 30, 40, p => { p.eye = Eye.Happy; p.look = 1; });
            h.Do(1 - M.S(t, 23, 23.6), p => p.Sit()); if (t < 19.6) { h.eye = Eye.Closed; h.headRot = 7 + Math.Sin(t * 1.2) * 4; } h.Do(t, 19.6, 23, p => { p.eye = Eye.Wide; p.lookY = -1.4; }); h.Do(t, 24, 29, p => { p.lookY = -1; p.mouth = Mouth.Open; p.hRx = 44; p.hRy = -128; }); h.Do(t, 29.6, 40, p => { p.eye = Eye.Happy; p.mouth = Mouth.Smirk; p.hLx = -28; p.hLy = -54; p.hRx = 28; p.hRy = -54; }); h.hatFlower = M.Pop(t, 17.4, 1.6);
            f.Main(g =>
            {
                for (int i = 0; i < 3; i++) { double k = M.S(t, 3 + i, 7 + i), x = -196 + i * 26, y = GY - 4 + (i % 2) * 8; g.Quad(x, y, x + 4, y - 20 * k, x, y - 44 * k - 6, 0x4DA067, 4.6); g.Flower(x, y - 50 * k - 6, (.5 + .7 * k), i * 20, new uint[] { 0xF892AC, 0xFFFFFF, 0xC9B2F2 }[i]); }
                if (t > 8) { double k = M.Pop(t, 8.4, .4); using (g.At(-10, GY + 6, 0, k)) { g.Rect(-46, -box - 4, 92, box, 0xC08C68, INK, 3.4, 4); g.Line(-44, -box + 26, 44, -box + 26, 0x8A614F, 2.6); g.Line(-44, -box + 56, 44, -box + 56, 0x8A614F, 2.6); } }
                h.Draw(g); w.Draw(g); if (t < 21.8) { Point c = w.HandR; bool pour = (t > 2.4 && t < 7.8) || (t > 12.4 && t < 17.2); double tl = Math.Max(M.In(t, 2, 8, .4), M.In(t, 12.1, 17.4, .3)) * 24; Pr.WateringCan(g, c.X + 14, c.Y + 12, tl, pour ? 1 : 0, t); }
                if (t < 19.6) for (int i = 0; i < 3; i++) { double u = M.Mod(t * .4 + i / 3.0, 1); g.Txt("z", h.Head.X - 40 - u * 30, h.Head.Y - 40 - u * 60, 18 + u * 14, 0xFFFFFF, INK, 5, Math.Sin(u * 3.14)); } Pr.Sparkle(g, h.Top.X, h.Top.Y - 20, (t - 18.2) * .8, 1.2);
                if (t > 25) { double u = M.S(t, 25, 28); Point c = h.Top; bool sit = u >= 1; Pr.Bird(g, M.L(700, c.X + 34, u), M.L(-420, c.Y - 62, u), .62, -1, sit ? 1.3 : t * 20, 0xFFD04F); } Pr.Hearts(g, 20, 0, t - 30, 6, 2);
            });
            f.Cap(2.4, 8, "A Wis regou o canteiro."); f.Cap(12.4, 17.4, "E um pouco do Thiago."); f.Cap(20.6, 27, "Pegou.");
        }

        static void FlyHat(G g, Pup who, double x, double y, double rot, double s) { using (g.At(x, y, rot, s)) using (g.At(0, 190)) who.Hat(g); }
        static void ChapeuFujao(Frame f)
        {
            double t = f.t; f.wind = M.In(t, 4, 17, 1); f.Cam(0, 0, 0, 1.05, 6, 0, 30, 1.35, 21, 0, 30, 1.35, 24, -20, 0, 1.2, 40, -30, -10, 1.25);
            Pup w = Put(f.Wis(), -86, 1), h = Put(f.Thi(), 50, 1); double sway = f.wind; w.lean += 5 * sway; h.lean += 6 * sway; w.braid += -40 * sway - Math.Sin(t * 9) * 8 * sway; w.hatRot += Math.Sin(t * 8) * 2 * sway; h.hatRot += Math.Sin(t * 9) * 4 * sway;
            double[] at = { 6.4, 9.8, 13 }, sc = { 1, .72, .5 }; int lost = t < at[0] ? 0 : (t < at[1] ? 1 : (t < at[2] ? 2 : 3)); h.hatScale = lost == 0 ? 1 : (lost == 1 ? .72 : (lost == 2 ? .5 : .32)); if (lost > 0) { double k = M.Pop(t, at[lost - 1], .35); h.hatLift = 1.5; h.hatScale *= .5 + .5 * k; }
            w.Do(t, 4.6, 17, p => { p.hLx = -52; p.hLy = -146; p.eye = Eye.Open; p.look = .9; }); for (int i = 0; i < 3; i++) { double a = at[i]; h.Do(t, a, a + 1.6, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.look = 1; p.lookY = -.6; p.hRx = 56; p.hRy = -122; }); h.Do(t, a + 1.7, a + 3, p => { p.mouth = Mouth.Smirk; }); w.Do(t, a + .8, a + 2.2, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; }); }
            h.Do(t, 17, 22, p => { p.hRx = 14; p.hRy = -150; p.eye = Eye.Happy; }); w.Do(t, 17.6, 22.4, p => p.Laugh()); double[] back = { 24.6, 25.8, 27 };
            w.Do(t, 24.4, 28.6, p => { p.eye = Eye.Wide; p.mouth = Mouth.Flat; p.lookY = -1; }); h.Do(t, 24, 28, p => { p.dir = -1; p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.look = 1; }); if (t > 28) { h.dir = -1; h.Do(t, 28.4, 40, p => p.Laugh()); w.Do(t, 29.4, 40, p => { p.eye = Eye.Happy; p.mouth = Mouth.Smile; p.headRot = Math.Sin(t * 1.6) * 3; }); }
            f.Main(g =>
            {
                for (int i = 0; i < 16; i++) { double u = M.Mod(t * .7 + M.R(i), 1), y = M.R(i + 7, -260, 200); g.Line(-1000 + u * 2000, y, -1000 + u * 2000 + 90, y - 6, 0xFFFFFF, 3, .5 * sway * Math.Sin(u * 3.14)); }
                w.Draw(g); h.Draw(g);
                for (int i = 0; i < 3; i++)
                {
                    double u = M.P(t, at[i], at[i] + 2); if (u > 0 && u < 1) { Point c = h.Head; FlyHat(g, h, c.X + u * u * 1200, c.Y - 70 - Math.Sin(u * 3) * 170, u * 420, .94 * sc[i]); }
                    double v = M.P(t, back[i] - 1.6, back[i]); if (v > 0) { Point c = w.Top; double lift = i * 40; double tx = c.X + 8 + i * 5, ty = c.Y + 6 - i * 62; double sway2 = v >= 1 ? Math.Sin(t * 1.9 + i * .4) * (2 + i * 2) + M.Wob(t, back[i], 12, 3) * 9 : 0; FlyHat(g, h, M.L(-1100, tx, v) + sway2 * i, v >= 1 ? ty : M.L(-300, ty, v) - Math.Sin(v * 3.14) * 120, v < 1 ? v * 720 : sway2, .94 * new[] { .8, .66, .5 }[i]); }
                }
                Pr.Hearts(g, -10, -120, t - 32, 6, 3);
            });
            f.Cap(3.4, 8.4, "Venta bastante na ilhota."); f.Cap(14.6, 21, "O Thiago é um homem prevenido."); f.Cap(28.4, 36.6, "O vento devolveu tudo. Só errou a cabeça.");
        }

        static void Aviaozinho(Frame f)
        {
            double t = f.t; f.Cam(0, 0, 0, 1.05, 14, -40, 0, 1.1, 17, -150, 20, 1.35, 29, -150, 20, 1.35, 33, 0, 10, 1.25, 42, 0, 10, 1.25);
            Pup w = Put(f.Wis(), -230, -1), h = Put(f.Thi(), 170, 1); h.Do(t, 1, 7.2, p => { p.Sit(); p.hLx = 6; p.hLy = -50; p.hRx = 24 + Math.Sin(t * 13) * 5; p.hRy = -56 + Math.Cos(t * 17) * 3; p.lookY = 1; }); h.Do(t, 7.4, 8.4, p => { p.hRx = -30; p.hRy = -120; p.lean = -8; }, .2); h.Do(t, 8.4, 11, p => { p.hRx = 66; p.hRy = -110; p.lookY = -.6; p.look = 1; p.mouth = Mouth.Open; }); h.Do(t, 11, 16, p => { p.hRx = 26; p.hRy = -56; p.hLx = -26; p.hLy = -56; p.mouth = Mouth.Smirk; });
            w.Do(t, 1, 15.6, p => { p.hip = 4; p.lookY = .9; p.look = .6; p.hRx = 36; p.hRy = -50; p.lean = 6; }); w.Do(t, 15.8, 17.4, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.y -= M.Hop(t, 15.8, 16.3) * 36; }); w.groundY = GY; w.Do(t, 17.4, 29, p => { p.dir = 1; p.Hold(20, -70); p.lookY = .7; }); w.Do(t, 21, 29, p => { p.eye = Eye.Happy; });
            if (t > 29) { w.Go(t, 29.2, -230, 32.4, -50); h.Go(t, 29.8, 170, 32.4, 46); w.Do(t, 29.2, 32.4, p => { p.Cheer(); }); w.Do(t, 32.6, 50, p => p.Hug()); h.Do(t, 32.6, 50, p => p.Hug()); }
            double fl = M.P(t, 8.2, 10.8), bk = M.P(t, 13.4, 15.8);
            f.Main(g =>
            {
                w.Draw(g); h.Draw(g); if (t < 7.2) { using (g.At(h.HandL.X + 18, h.HandL.Y + 4, -10)) g.Rect(-18, -13, 36, 26, 0xFFFFFF, INK, 2.6, 2); } else if (t < 8.2) Pr.PaperPlane(g, h.HandR.X, h.HandR.Y, 1, -18);
                else if (fl < 1) Pr.PaperPlane(g, M.L(230, 1500, fl), M.L(90, -300, fl) + Math.Sin(fl * 9) * 60, 1, -14 + Math.Cos(fl * 9) * 16); if (bk > 0 && bk < 1) Pr.PaperPlane(g, M.L(-1300, -262, bk), M.L(-280, 66, bk) + Math.Sin(bk * 9) * 50, 1, 12 + Math.Cos(bk * 9) * 16); if (t > 15.8 && t < 17.4) Pr.PaperPlane(g, -262 - (t - 15.8) * 10, M.L(66, GY - 8, M.Bounce((t - 15.8) / 1.1)), 1, 40); Pr.Sparkle(g, -250, 60, t - 15.8, .8);
                if (t > 17.6 && t < 29) { Point c = w.HandR; using (g.At(c.X + 2, c.Y - 10, 4)) { g.Rect(-20, -16, 40, 30, 0xFFFFFF, INK, 2.6, 2); g.Heart(0, 0, .7, 0xF2607D, 0, 1, false); } } Pr.Hearts(g, 0, 20, t - 33, 12, 5);
            });
            f.Over(g => { double k = M.Pop2(t, 18.6, 29); if (k < .02) return; string s = Store.notes[f.seed % Store.notes.Length]; using (g.At(330 * Math.Min(1, f.W / 1920), -190, -2.4, k)) { g.Rect(-352, -152, 716, 316, 0x10102A, N, 0, 8, .25); g.Rect(-360, -160, 720, 316, 0xFFFDF4, INK, 4, 8); for (int i = 0; i < 6; i++) g.Line(-330, -96 + i * 42, 330, -96 + i * 42, 0xCFE4F2, 2); g.Line(-290, -154, -290, 150, 0xF6B8C4, 2); g.Txt(s, 20, -22, s.Length > 70 ? 30 : 38, 0x3A2A52, N, 0, 1, 0, 0, 580); g.Txt("Thiago", 236, 112, 28, 0x3A2A52, N, 0, 1, 2); g.Heart(322, -126, 1.5); } });
            f.Cap(2.4, 7.6, "O Thiago escreveu um bilhete."); f.Cap(10.4, 15.4, "O correio da ilhota é meio indireto.");
        }

        static void Baleia(Frame f)
        {
            double t = f.t; f.Cam(0, 0, 0, 1.05, 7, 0, -20, 1, 15, 0, -20, 1, 19, 0, 30, 1.35, 36, 0, 30, 1.35); Pup w = Put(f.Wis(), -56, 1), h = Put(f.Thi(), 50, 1); double u = M.P(t, 7.4, 13.6); double wx = M.L(1250, -1250, u), wy = 640 - Math.Sin(u * Math.PI) * 940, rot = -Math.Cos(u * Math.PI) * -38;
            w.Do(t, 1, 6.6, p => { p.Sit(); }); h.Do(t, 1, 6.8, p => p.Sit()); w.Do(t, 7.4, 13.8, p => { p.look = M.L(1, -1, u) * 1; p.lookY = -1.5; p.headRot = -10 * M.L(1, -1, u); p.eye = Eye.Wide; p.mouth = Mouth.Open; p.hRx = 56; p.hRy = -112 + Math.Sin(t * 11) * 6; }); h.Do(t, 7.4, 13.8, p => { p.look = M.L(1, -1, u); p.lookY = -1.5; p.headRot = -10 * M.L(1, -1, u); p.eye = Eye.Wide; p.mouth = Mouth.Open; p.hRx = 56; p.hRy = -112 + Math.Cos(t * 11) * 6; });
            bool wet = t > 14.4 && t < 27; w.Do(t, 14.4, 19.6, p => { p.eye = Eye.Closed; p.mouth = Mouth.Flat; p.hatRot = -8; }); h.Do(t, 14.4, 19.6, p => { p.eye = Eye.Closed; p.mouth = Mouth.Flat; p.hatRot = -8; });  w.Do(t, 21.4, 28, p => { p.look = 1; p.mouth = Mouth.Smirk; }); w.Do(t, 28, 40, p => p.Laugh()); h.Do(t, 29, 40, p => p.Laugh()); if (t > 19.8) { h.dir = -1; h.x = M.K(t, 19.8, 50, 21, 38); h.Do(t, 20, 41, p => { p.hRx = 44; p.hRy = -100; p.look = .4; }); }
            f.Front(g => { if (u > 0 && u < 1) Pr.Whale(g, wx, wy, 1.15, -1, t, u > .3 && u < .7 ? 1 : 0, true, rot); for (int k = 0; k < 2; k++) { double q = t - (k == 0 ? 7.6 : 13.2); if (q > 0 && q < 1.6) for (int i = 0; i < 9; i++) f.w.Puff(g, i, (k == 0 ? 1120 : -1120) + (i - 4) * 80 * q, 470 - Math.Sin(q / 1.6 * 3.14) * M.R(i, 60, 190), .55, f.tod, 0, 1 - q / 1.6); } if (u > .25 && u < .95) Pr.Hearts(g, wx - 40, wy - 170, (t - 9) * 1.4, 8, 5, 60); });
            f.Main(g =>
            {
                w.Draw(g); h.Draw(g); if (t > 13.8 && t < 15.8) for (int i = 0; i < 70; i++) { double q = M.P(t, 13.8 + M.R(i) * .8, 14.7 + M.R(i) * .9); if (q > 0 && q < 1) g.Line(M.R(i + 90, -340, 340), M.L(-560, 240, q), M.R(i + 90, -340, 340) + 2, M.L(-560, 240, q) + 26, 0x8FD3F0, 4); }
                if (wet) for (int i = 0; i < 8; i++) { double q = M.Mod(t * 1.1 + i * .37, 1); Point c = i % 2 == 0 ? w.Head : h.Head; g.Ell(c.X + M.R(i, -40, 40), c.Y + 10 + q * q * 120, 3, 5, 0x8FD3F0, N, 0, 1 - q); } if (t > 20) { Point c = h.HandR; Pr.Umbrella(g, c.X, c.Y + 4, M.Pop(t, 20.6, .5), -4); } Pr.Hearts(g, 0, -40, t - 30, 6, 2);
            });
            f.Cap(2, 7, "Toda semana a baleia passa para dar oi."); f.Cap(16, 20.6, "Ela é muito carinhosa."); f.Cap(22, 29, "O guarda-chuva sempre chega depois.");
        }

        static void Ovni(Frame f)
        {
            double t = f.t; f.tod = 2.62 + t * .006; f.Cam(0, 0, 0, 1.05, 6, 20, -40, 1, 13, 20, -40, 1, 16, 0, 20, 1.25, 20, 0, 20, 1.25, 23, 20, -40, 1, 28, 20, 20, 1.3, 42, 10, 20, 1.3); f.moon.eye = t < 5 ? Eye.Closed : Eye.Wide; f.moon.look = -.8; f.moon.lookY = .8; f.moon.mouth = Mouth.Oh; f.moon.x = 560;
            double ux = M.K(t, 2.4, -1300, 6, 60, 12.6, 60, 14.6, 640, 18.6, -560, 21, 60, 28, 60, 31, 1400), uy = M.K(t, 2.4, -420, 6, -300, 12.6, -300, 14.6, -420, 18.6, -400, 21, -300, 28, -300, 31, -560), us = M.K(t, 12.6, 1, 14.6, .35, 18.6, .35, 21, 1); double beam = Math.Max(M.In(t, 6.6, 12.2, .4), M.In(t, 21.6, 27, .4));
            Pup w = Put(f.Wis(), -86, 1), h = Put(f.Thi(), 60, 1); double up = M.S(t, 8, 11.8), dn = M.S(t, 22, 26); h.y = GY - (t < 17 ? 520 : 452) * up * (1 - dn); h.groundY = GY; h.alpha = t > 11.6 && t < 22 ? 0 : 1; h.s = .94 * (1 - .7 * (t < 17 ? M.S(t, 10.6, 11.8) : 1 - M.S(t, 22, 23.6))); if (t > 8 && t < 11.8) { h.Fly(); h.Spin(Math.Sin(t * 2) * 30 + (t - 8) * 60); } if (t > 22 && t < 26) { h.hLx = -52; h.hLy = -90; h.hRx = 34; h.hRy = -76; h.shadow = 0; h.fLy = h.fRy = 2; }
            h.Do(t, 4, 8, p => { p.look = -.4; p.lookY = -1.4; p.eye = Eye.Wide; p.mouth = Mouth.Oh; }); w.Do(t, 4, 12.6, p => { p.look = 1; p.lookY = -1.2; p.eye = Eye.Wide; p.mouth = Mouth.Oh; }); w.Do(t, 13, 21, p => { p.hLx = 12; p.hLy = -58; p.hRx = -12; p.hRy = -64; p.mouth = Mouth.Flat; p.lookY = -.8; p.look = Math.Sin(t * .9); p.fRy = -3 - Math.Max(0, Math.Sin(t * 9)) * 7; }); h.Do(t, 26.4, 50, p => { p.dir = -1; p.hRx = 44; p.hRy = -76; p.eye = Eye.Happy; }); w.Do(t, 22, 27, p => { p.lookY = -.8; p.look = 1; p.mouth = Mouth.Open; }); w.Do(t, 28, 32, p => p.Laugh()); if (t > 32) { w.x = M.K(t, 32, -86, 34, -46); h.x = M.K(t, 32, 60, 34, 46); w.Do(t, 33.6, 50, p => p.Hug()); h.Do(t, 33.6, 50, p => p.Hug()); }
            f.Back(g => { if (us < .9) Pr.Ufo(g, ux, uy, us, t, 0); });
            f.Main(g =>
            {
                h.Draw(g); w.Draw(g); if (t > 22 && h.alpha > 0) { Point c = h.Top; using (g.At(c.X + 4 * h.dir, c.Y + 88 * h.s, 0, h.s)) { g.Path("M0,0 C-34,-24 -40,14 0,0 C40,14 34,-24 0,0Z", 0xF2607D, INK, 3.2); g.Ell(0, 0, 8, 8, 0xFF9DB2, INK, 2.8); } Point e = h.HandR; if (t < 33.6) { g.Line(e.X, e.Y + 8, e.X, e.Y - 22, 0x9BE08A, 4); g.Flower(e.X, e.Y - 32, 1.05, t * 40, 0x9BE08A, 0xF2607D); } }
                if (us >= .9) Pr.Ufo(g, ux, uy, us, t, beam); Pr.Hearts(g, 0, 10, t - 34, 7, 8);
            });
            f.Cap(8, 12.4, "Levaram o Thiago."); f.Cap(14.6, 20.6, "Ele passou a viagem inteira falando da Wis."); f.Cap(23.6, 31, "Devolveram. Com laço.");
        }

        static void PescarNuvem(Frame f)
        {
            double t = f.t; f.Cam(0, -300, 0, 1.05, 6, -560, 20, 1.25, 30, -560, 0, 1.25, 34, -430, 0, 1.1, 42, -430, 0, 1.1); Pup w = f.Wis(), h = Put(f.Thi(), -752, -1); h.y = 226; h.groundY = 230; h.Do(1, p => { p.Dangle(); p.hRx = 38; p.hRy = -66; p.hLx = 22; p.hLy = -56; }); double pull1 = M.In(t, 6.4, 8.4, .4), pull2 = M.In(t, 13, 15, .4); h.Do(Math.Max(pull1, pull2), p => { p.hRy = -112; p.lean = -10; p.eye = Eye.Wide; p.mouth = Mouth.Open; });
            h.Do(t, 8.8, 12, p => { p.mouth = Mouth.Flat; p.lookY = .4; }); h.Do(t, 17.4, 24.6, p => { p.mouth = Mouth.Sad; p.eye = Eye.Closed; }); w.Go(t, 18.6, 120, 24, -664); w.y = w.x < -630 ? 230 : GY; w.Do(t, 18, 60, p => { p.hRx = 30; p.hRy = -104; }); if (t > 24) { w.dir = -1; w.Do(t, 24, 60, p => { p.eye = Eye.Happy; p.hRx = 44; p.hRy = -98; }); h.dir = -1; h.Do(t, 24.8, 60, p => { p.dir = 1; p.eye = Eye.Happy; p.look = .8; p.mouth = Mouth.Smile; }); }
            double cl = M.S(t, 13.6, 16.4), cx = M.K(t, 13.6, -880, 16.4, -752, 32, -752, 38, -250), cy = M.K(t, 13.6, 470, 16.4, -100, 32, -100, 38, -330); double rain = M.S(t, 17, 17.6) * (1 - M.S(t, 29, 31));
            f.Back(g => { if (t > 29) Pr.Rainbow(g, -420, 330, 560, M.S(t, 29.6, 34), .75); });
            f.Main(g =>
            {
                Point a = h.HandR; double ang = -2.3 + Math.Max(pull1, pull2) * .5; double tx = a.X + Math.Cos(ang) * 150, ty = a.Y + Math.Sin(ang) * 150; bool rod = t < 16.6; if (rod) { g.Quad(a.X + 12, a.Y + 12, a.X + Math.Cos(ang) * 80, a.Y + Math.Sin(ang) * 80, tx, ty, INK, 6.5); g.Quad(a.X + 12, a.Y + 12, a.X + Math.Cos(ang) * 80, a.Y + Math.Sin(ang) * 80, tx, ty, 0xC08C68, 2.8); double ly = 460; double k = M.S(t, 6.6, 7.8) * (1 - M.S(t, 11, 12)); ly = M.L(ly, 200, k); if (t > 13.6) { g.Line(tx, ty, cx, cy, 0xFFFFFF, 1.8); } else g.Line(tx, ty, tx - 4 + Math.Sin(t * 2) * 3, ly, 0xFFFFFF, 1.8); if (k > .02 && t < 12) Pr.Boot(g, tx - 8, ly + 34, 1.1, Math.Sin(t * 5) * 14); }
                h.Draw(g); if (t > 18.6) { w.Draw(g); Point c = w.HandR; Pr.Umbrella(g, c.X, c.Y + 6, M.S(t, 19.4, 20), t > 24 ? -9 : 6); } if (t > 13.6) Pr.RainCloud(g, cx, cy + Math.Sin(t * 1.6) * 5, M.L(.5, 1.05, cl), t, rain * (t > 24.6 ? .8 : 1), t < 26); Pr.Hearts(g, -706, -40, t - 26, 7, 5);
            });
            f.Front(g => { foreach (double k in new[] { 6.9, 13.8 }) if (t > k && t < k + 1) for (int i = 0; i < 5; i++) f.w.Puff(g, i, -880 + (i - 2) * 60 * (t - k), 470 - Math.Sin((t - k) * 3.14) * 60, .4, f.tod, 0, 1 - (t - k)); });
            f.Cap(8, 12.4, "Hoje só está dando bota."); f.Cap(15.6, 20.6, "E nuvem de mau humor."); f.Cap(26, 34, "Guarda-chuva dividido molha metade de cada um. Vale a pena.");
        }

        static void Barquinho(Frame f)
        {
            double t = f.t; f.Cam(0, 0, 0, 1.08, 7, 0, 0, 1.08, 14, 420, 40, 1.15, 34, 420, 40, 1.15, 40, 330, 20, 1.08, 48, 330, 20, 1.08); f.moon.x = 520; Pup w = f.Wis(), h = f.Thi(); w.Go(t, 9.4, -50, 14.6, 480); h.Go(t, 9, 52, 14, 566); if (t < 9) { w.dir = 1; h.dir = 1; } w.Do(1 - M.S(t, 8.4, 9), p => { p.Sit(); }); h.Do(1 - M.S(t, 8, 8.6), p => { p.Sit(); }); h.Do(t, 6.4, 8.6, p => { p.hRx = 58; p.hRy = -100; p.look = 1; }); w.Do(t, 6.8, 8.8, p => { p.look = 1; p.eye = Eye.Wide; });
            w.Do(t, 15.4, 33, p => p.Wave()); h.Do(t, 15, 33.6, p => p.Wave()); w.Do(t, 36, 60, p => { p.headRot = 8; p.look = .9; p.eye = Eye.Open; }); h.Do(t, 36, 60, p => { p.headRot = -6; p.look = .9; }); if (t > 34) { w.x = M.K(t, 34, 480, 36, 492); w.dir = 1; h.dir = 1; }
            double bx = M.K(t, 4, 1700, 15, 880, 27, 860, 42, 1900), by = 372 + Math.Sin(t * 1.1) * 7; Pup a = Put(f.Wis(), 0, -1), b = Put(f.Thi(), 0, -1); a.old = b.old = true; a.s = b.s = .84; a.x = bx - 66; b.x = bx - 2; a.y = b.y = by + 8; a.shadow = b.shadow = 0; a.T = t + 5; b.T = t + 7; a.Do(t, 13, 32, p => p.Wave()); b.Do(t, 14, 33, p => p.Wave()); a.Do(t, 32.4, 60, p => { p.dir = 1; p.eye = Eye.Happy; p.headRot = 7; }); b.Do(t, 33, 60, p => { p.eye = Eye.Happy; p.headRot = 7; });
            f.Mid(g => { Pr.Boat(g, bx + 40, by, .96, t); a.Draw(g); b.Draw(g); Pr.BoatHull(g, bx, by, .96, t); });
            f.Main(g => { w.Draw(g); h.Draw(g); Pr.Hearts(g, bx - 34, by - 210, t - 34, 7, 3); });
            f.Cap(4.6, 10, "De vez em quando passa um barquinho."); f.Cap(16, 22.6, "Os dois lá dentro acenam como quem já conhece a ilha."); f.Cap(24, 30.6, "Usam os mesmos chapéus."); f.Cap(35.4, 45, "A Wis e o Thiago nunca perguntaram nada. Só acenam de volta.");
        }

        static void Danca(Frame f)
        {
            double t = f.t; f.tod += .35; f.Cam(0, 0, 0, 1.05, 6, 10, 20, 1.3, 26, 10, 20, 1.3, 31, 40, -50, 1.05, 42, 40, -50, 1.05); Moon m = f.moon; m.x = 210; m.eye = t > 24 ? Eye.Happy : Eye.Closed; m.mouth = t > 24 ? Mouth.Open : Mouth.Smile; m.rot = -35 + Math.Sin(t * 3.4) * 7 * M.S(t, 23, 26); m.x += Math.Sin(t * 1.7) * 22 * M.S(t, 23, 26); m.alpha = 1;
            Pup w = f.Wis(), h = f.Thi(); double on = M.S(t, 4, 5.4), b = t * 3.4, a = (t - 4) * .9; double spin = t > 14 && t < 18 ? 1 : 0; w.x = -36 - Math.Cos(a) * 44 * on; h.x = 14 + Math.Cos(a) * 44 * on + 24; if (t > 20 && t < 24) { w.x = -34; h.x = 42; } w.dir = w.x < h.x ? 1 : -1; h.dir = -w.dir;
            Action<Pup> st = p => { double q = p.wis ? b : b + 1.4; p.hip += Math.Abs(Math.Sin(q)) * 6; p.lean = Math.Sin(q) * 7; p.headRot = -Math.Sin(q) * 8; p.fLy = -3 - Math.Max(0, Math.Sin(q)) * 14; p.fRy = -3 - Math.Max(0, -Math.Sin(q)) * 14; p.hRx = 44; p.hRy = -84 + Math.Sin(q) * 8; p.hLx = -46; p.hLy = -84 - Math.Sin(q * 2) * 26; p.eye = Eye.Happy; p.mouth = Mouth.Open; p.braid = Math.Sin(q - .6) * 22; p.hatRot = -Math.Sin(q - .5) * 6; };
            w.Do(t, 5, 60, st); h.Do(t, 5, 60, st); if (spin > 0) w.dir = Math.Sin(t * 9) > 0 ? 1 : -1; w.Do(t, 20, 23.6, p => { p.rot = -34 * p.dir; p.eye = Eye.Closed; p.mouth = Mouth.Smile; p.lean = 0; p.hRx = 40; p.hRy = -80; p.hLx = -40; p.hLy = -110; p.fLy = p.fRy = -3; p.headRot = -6; }); h.Do(t, 20, 23.6, p => { p.lean = 13; p.hRx = 48; p.hRy = -52; p.hLx = 30; p.hLy = -56; p.headRot = 8; p.fLy = p.fRy = -3; p.mouth = Mouth.Smile; });
            f.Mid(g => Pr.Gramophone(g, 178, GY - 14, t)); f.Main(g => { h.Draw(g); w.Draw(g); Pr.Notes(g, 214, 96, t, M.S(t, 2, 4)); Pr.Notes(g, -160, 60, t + 1.7, M.S(t, 6, 8) * .8); Pr.Hearts(g, 0, -20, t - 21, 9, 7); for (int i = 0; i < 14; i++) { double q = t * .5 + i * 1.3; double x = Math.Sin(q * .7 + i) * 460, y = 80 + Math.Cos(q + i * 2) * 110, al = (.5 + .5 * Math.Sin(t * 3 + i * 2)) * M.S(t, 6, 10); g.Glow(x, y, 20, 0xE8FF9A, .8 * al); bool r = g.Raw; g.Raw = true; g.Dot(x, y, 2.6, 0xF6FFC9, al); g.Raw = r; } });
            f.Cap(4.6, 10.4, "Nenhum dos dois sabe dançar."); f.Cap(13, 18.6, "Ninguém na ilha reclamou."); f.Cap(28, 37.4, "A Lua pediu bis.");
        }

        static void EscondeEsconde(Frame f)
        {
            double t = f.t; f.Cam(0, -200, 10, 1.15, 11, -240, 10, 1.15, 15, 20, 10, 1.1, 24, 20, 10, 1.1, 30, -330, 20, 1.3, 44, -330, 20, 1.3); Pup w = f.Wis(), h = f.Thi(); bool hid = t > 7.4 && t < 32; w.Go(t, 2, -200, 6.4, -560); w.Do(t, 2, 6.6, p => { p.hRx = 30; p.hRy = -90; p.hLx = 10; p.hLy = -88; p.hip = 3; }); if (t > 6.6) { w.x = M.K(t, 6.6, -560, 7.4, -560, 8.4, -506, 31.4, -506, 32.2, -560, 33.4, -406); w.dir = 1; w.y = hid ? 212 : M.K(t, 32, 212, 33, GY); }
            h.Go(t, 0, -372, 11, -372, 15, 236, 18.6, 236, 21, 70, 24, 70, 29.6, -330); if (t < 11) { h.dir = -1; h.back = false; h.Do(1, p => { p.hRx = 26; p.hRy = -124; p.hLx = 6; p.hLy = -124; p.eye = Eye.Closed; p.armsUp = true; p.lean = 6; }); } h.Do(t, 15.4, 18.4, p => { p.dir = 1; p.lean = 10; p.look = 1; p.hRx = 40; p.hRy = -106; p.mouth = Mouth.Oh; }); h.Do(t, 21.2, 24, p => { p.dir = 1; p.hRx = 48; p.hRy = -88; p.hLx = -48; p.hLy = -88; p.mouth = Mouth.Smirk; p.headRot = 8; }); h.Do(t, 29.8, 32, p => { p.dir = -1; p.eye = Eye.Happy; p.mouth = Mouth.Smirk; p.hRx = 34; p.hRy = -70; });
            w.Do(t, 11, 31, p => { p.hRx = 8; p.hRy = -98; p.eye = M.Mod(t, 5) > 2.6 ? Eye.Happy : Eye.Open; }); if (t > 33) { w.Do(t, 33, 60, p => { p.dir = 1; p.Hug(); }); h.dir = -1; h.Do(t, 33.4, 60, p => { p.Hug(); }); }
            f.Mid(g => { if (hid) { w.shadow = 0; w.Draw(g); using (g.Clip("M-498,-90 L-398,-90 L-392,240 L-520,240Z")) { using (g.At(-452, 206)) { g.Path("M-34,6 C-22,-30 -26,-80 -30,-130 L-58,-176 L-40,-184 L-12,-146 C-8,-170 -6,-190 -4,-206 L18,-204 C16,-180 16,-160 18,-142 C50,-160 84,-172 120,-196 L130,-180 C96,-158 56,-130 38,-104 C32,-60 34,-24 52,6 C36,2 28,8 18,12 C6,4 -8,6 -14,12 C-20,4 -28,4 -34,6Z", 0xA5755A, INK, 3.4); g.Path("M-34,6 C-22,-30 -26,-80 -30,-130 L-20,-130 C-14,-80 -14,-30 -14,12 C-20,4 -28,4 -34,6Z", 0x7F5648, N, 0, .8); g.Heart(6, -62, 1.9, 0xF6DDB8, 0, 1, false); g.Txt("W+T", 6, -69, 13, 0x6B3F3A); } } } });
            f.Main(g => { h.Draw(g); if (!hid) w.Draw(g); for (int i = 0; i < 4; i++) Pr.Bubble(g, -300, -50, M.Pop2(t, 2.6 + i * 1.9, 4.4 + i * 1.9), (i + 1).ToString(), t, 1); Pr.Bubble(g, 170, -40, M.Pop2(t, 21.4, 24), "?", t, -1); Pr.Hearts(g, -368, 10, t - 34, 9, 4); });
            f.Cap(3, 9.4, "Um, dois, três, quatro…"); f.Cap(14, 19.6, "Ele sempre sabe onde ela está."); f.Cap(21, 27.4, "Mas procura mais um pouquinho."); f.Cap(34, 41.6, "Achar é a melhor parte.");
        }

        static void Rede(Frame f)
        {
            double t = f.t; f.Cam(0, -180, 0, 1.15, 6, -300, 40, 1.6, 12, -300, 40, 1.6, 16, -290, 10, 1.3, 42, -290, 10, 1.3); double sw = Math.Sin(t * 1.5) * 5; Pup w = Put(f.Wis(), -352 + sw, 1), h = Put(f.Thi(), -280 + sw, -1); w.y = h.y = 196; foreach (Pup q in new[] { w, h }) { q.Dangle(); q.rot = sw * .5; }
            w.headRot = 11; h.headRot = 11; bool zz = t > 5; if (zz) { w.eye = Eye.Closed; h.eye = Eye.Closed; } else { w.eye = Eye.Happy; } h.Do(t, 27, 30, p => { p.eye = Eye.Open; p.look = -.4; p.dir = 1; p.mouth = Mouth.Flat; }); 
            f.Main(g =>
            {
                w.Draw(g); h.Draw(g); if (zz) for (int i = 0; i < 4; i++) { double u = M.Mod(t * .32 + i / 4.0, 1); g.Txt("z", (i % 2 == 0 ? w : h).Top.X + 20 + u * 36, 40 - u * 90, 18 + u * 20, 0xFFFFFF, INK, 5, Math.Sin(u * 3.14)); }
                for (int i = 0; i < 5; i++) { double t0 = 11.4 + i * 2.7; if (t < t0) continue; double u = (t - t0) / 3.4; double x, y; if (i < 4) { if (u > 1) continue; x = M.L(120, -760, u); y = 232 - Math.Pow(Math.Sin(u * 3.14), 1.0) * 300; } else { double v = M.Cl(u / .62); x = M.L(120, -316 + sw, v); y = v < 1 ? 232 - Math.Sin(v * 3.14 * .92) * 300 - v * 20 : 204; } Pr.Sheep(g, x, y, .8, -1, t * 12); if (i < 4) { double k = M.In(u, .3, .75, .1); g.Txt((i + 1).ToString(), -320, -190, 60, 0xFFFFFF, INK, 13, k); } else if (u > 1) for (int k = 0; k < 2; k++) { double q = M.Mod(t * .3 + k / 2.0, 1); g.Txt("z", x - 34 - q * 20, y - 80 - q * 50, 16 + q * 14, 0xFFFFFF, INK, 5, Math.Sin(q * 3.14)); } }
            });
            f.Cap(3, 9.4, "Reunião importante."); f.Cap(13.6, 20, "Pauta: carneirinhos."); f.Cap(28.6, 38.6, "Aprovada por unanimidade.");
        }

        static void Pipa(Frame f)
        {
            double t = f.t; double up = M.K(t, 8, 0, 12, 150, 14, 150, 18, 330, 26, 330, 31, 0); f.wind = M.In(t, 5, 28, 2); f.Cam(0, 0, 0, 1.05, 8, 0, -20, 1, 18, 0, -90, 1, 26, 0, -90, 1, 32, 0, 20, 1.25, 42, 0, 20, 1.25); Pup w = Put(f.Wis(), -20, 1), h = Put(f.Thi(), 90, -1); double sw = Math.Sin(t * 1.7) * 14 * M.S(up / 80); w.x += sw; w.y = GY - up; w.groundY = h.groundY = GY;
            w.Do(t, 1, 33, p => { p.hRx = 40; p.hRy = -128; p.hLx = 30; p.hLy = -118; p.lookY = -.8; p.look = 1; p.mouth = Mouth.Open; }); w.Do(t, 8.6, 27, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.shadow = 1 - M.S(up / 80); p.fLx = -14 + Math.Sin(t * 5) * 9; p.fRx = 14 + Math.Cos(t * 5) * 9; p.lean = -8; });
            h.Do(t, 3, 9, p => { p.look = .6; p.lookY = -1; }); if (t > 9.6) { h.x = M.K(t, 9.6, 90, 10.6, 4) + sw * .8; h.dir = 1; double lift = Math.Max(0, up - 128); h.y = GY - lift; h.Do(t, 10.4, 31, p => { p.hLx = -16; p.hLy = -176; p.hRx = 16; p.hRy = -176; p.eye = lift > 4 ? Eye.Wide : Eye.Open; p.mouth = lift > 4 ? Mouth.Oh : Mouth.Flat; p.shadow = 1 - M.S(lift / 80); }); if (lift > 2) h.Do(1, p => { p.fLx = -10 + Math.Sin(t * 6) * 6; p.fRx = 8 + Math.Cos(t * 6) * 6; }); }
            if (t > 30.6) { w.x = M.K(t, 30.6, -20, 33, -60) + sw; h.x = M.K(t, 30.6, 4, 33, 52); h.dir = -1; w.dir = 1; } w.Do(t, 33.4, 60, p => p.Laugh()); h.Do(t, 33.4, 60, p => p.Laugh()); bool sn = t > 13 && t < 34; if (sn) f.snail = double.NaN; double kx = 210 + Math.Sin(t * 1.1) * 60, ky = -250 - up * .55 + Math.Cos(t * 1.4) * 30; if (t > 30) { kx = M.K(t, 30, kx, 34, 230); ky = M.K(t, 30, ky, 34, 190); }
            f.Main(g =>
            {
                Point a = w.HandR; Pr.Kite(g, kx, ky, 20 + Math.Sin(t * 2) * 12 + (t > 33 ? 60 : 0), t, a.X, a.Y); h.Draw(g); w.Draw(g); if (sn) { double sx = M.K(t, 13, -150, 16, -40), lift = Math.Max(0, up - 128); double st = lift > 4 ? 1 : 0; Point c = h.W(h.fLx, h.fLy); if (t > 16) g.Quad(sx + 26, GY - 8, (sx + c.X) / 2 + 10, (GY + c.Y) / 2, c.X, c.Y, INK, 3); Pr.Snail(g, sx, GY + 6, st * -8, .62, t, false); if (st > 0) for (int i = 0; i < 3; i++) g.Ell(sx + 38 + i * 9, GY - 58 - M.Mod(t * 40 + i * 13, 26), 2.6, 4.4, 0x8FD3F0); }
                for (int i = 0; i < 12; i++) { double u = M.Mod(t * .6 + M.R(i), 1), y = M.R(i + 3, -400, 180); g.Line(-1000 + u * 2000, y, -910 + u * 2000, y - 6, 0xFFFFFF, 3, .45 * f.wind * Math.Sin(u * 3.14)); } Pr.Poof(g, 0, GY, t - 31, 1.2); Pr.Hearts(g, 0, 10, t - 35, 6, 2);
            });
            f.Cap(3, 7.4, "Dia bom para soltar pipa."); f.Cap(9.4, 14, "Dia bom demais."); f.Cap(19, 26, "Quem segurou as pontas foi o caracol.");
        }

        static void Bolo(Frame f)
        {
            double t = f.t; double grow = M.K(t, 12.6, .5, 14, .9, 16, 1.5, 18, 2.2, 20, 3.1); double cs = t < 12 ? 0 : M.Pop(t, 12, .5) * grow; f.Cam(0, 160, 0, 1.15, 10, 200, 10, 1.25, 13, 60, 20, 1.2, 20, 20, 0, 1.1, 25, 20, -30, 1.3, 42, 20, -30, 1.3); if (t > 8.6 && t < 10.4) f.cx += Math.Sin(t * 70) * 7;
            Pup w = f.Wis(), h = f.Thi(); w.Go(t, 10.6, 390, 13, -170); h.Go(t, 11, 400, 12.6, 220); w.alpha = M.S(t, 10.5, 10.8); h.alpha = M.S(t, 10.9, 11.2); w.soot = h.soot = t < 23; if (t > 13) w.dir = 1; if (t > 12.6) h.dir = -1; w.Do(t, 13, 21.6, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.lookY = -.6; }); h.Do(t, 12.6, 21.6, p => { p.eye = Eye.Wide; p.mouth = Mouth.Flat; p.lookY = -.6; p.hLx = -26; p.hLy = -56; p.hRx = 26; p.hRy = -56; });
            double a = M.P(t, 21.6, 22.6), b = M.P(t, 22, 23); double topY = GY - 46 * cs + 2; if (a > 0) { w.x = M.L(-170, -56, a); w.y = M.L(GY, topY + 6, a) - Math.Sin(a * 3.14) * 130; w.groundY = topY; if (a >= 1) w.Sit(); } if (b > 0) { h.x = M.L(220, 74, b); h.y = M.L(GY, topY + 6, b) - Math.Sin(b * 3.14) * 130; h.groundY = topY; if (b >= 1) h.Sit(); } double eat = Math.Sin(t * 3); w.Do(t, 23.4, 60, p => { p.hRx = 26; p.hRy = -62 - Math.Max(0, eat) * 30; p.eye = Eye.Happy; p.soot = false; }); h.Do(t, 23.8, 60, p => { p.hRx = 26; p.hRy = -62 - Math.Max(0, -eat) * 30; p.eye = Eye.Happy; p.soot = false; });
            f.Main(g =>
            {
                if (t < 10.4) { for (int i = 0; i < 7; i++) { double u = M.Mod(t * .7 + i / 7.0, 1); g.Ell(604 + Math.Sin(u * 6 + i) * 14, -90 - u * 220, 16 + u * 34, 14 + u * 28, M.Mix(0xF7B6C6, 0x6A5F74, M.S(t, 4, 9)), N, 0, .75 * Math.Sin(u * 3.14)); } } Pr.Poof(g, 400, 150, t - 10, 3.6, 0x8A7F96); Pr.Poof(g, 400, 150, t - 10.15, 2.4, 0xF7B6C6);
                if (cs > 0) { double q = M.Wob(t, 20, 9, 2) * .05 + (t < 20 ? Math.Sin(t * 14) * .03 : 0); using (g.At(10, GY + 4, 0, cs * (1 + q), cs * (1 - q))) Pr.Cake(g, 0, 0, 1, t, false, 0, 1 / Math.Max(1, Math.Pow(cs, .75))); } h.Draw(g); w.Draw(g);
                foreach (Pup q in new[] { w, h }) if (t > 24) { Point c = q.HandR; using (g.At(c.X + 4, c.Y - 8, 0, .8)) { g.Path("M-14,6 L14,6 L10,-12 L-10,-12Z", 0xF7B6C6, INK, 2.8); g.Path("M-11,-12 L11,-12 L9,-19 L-9,-19Z", 0xFFF6E6, INK, 2.6); } } Pr.Hearts(g, 10, -110, t - 26, 9, 6);
            });
            f.Cap(3.4, 8.8, "A receita pedia uma colher de fermento."); f.Cap(13.4, 19.6, "O Thiago leu “um balde”."); f.Cap(27, 37.6, "Teve bolo no lanche, no jantar e na quinta-feira.");
        }

        static void PorDoSol(Frame f)
        {
            double t = f.t; f.hideSun = true; f.tod = M.K(t, 0, 1.75, 17, 2.35, 24, 2.3, 30, 2.3, 38, 2.9); f.moon.alpha = M.S(t, 32, 38); f.Cam(0, 0, 0, 1.1, 10, 0, -10, 1.35, 40, 0, -10, 1.35); Pup w = Put(f.Wis(), -72, 1), h = Put(f.Thi(), 74, 1); w.Do(1, p => p.SitBack()); h.Do(1, p => p.SitBack()); double close = M.S(t, 15, 18); w.x += 26 * close; h.x -= 26 * close; w.headRot = 11 * close; h.headRot = -11 * close; double sy = M.K(t, 0, -190, 17, 190, 21.6, 190, 23, 66, 28.4, 66, 31, 260);
            f.Back(g =>
            {
                bool r = g.Raw; g.Raw = true; double x = 4; uint c = M.Mix(0xFFE27A, 0xFF9F6B, M.S(t, 2, 16)); g.Glow(x, sy, 430, 0xFFC27A, .75); g.Dot(x, sy, 92, c); g.Dot(x, sy, 78, M.Mix(c, 0xFFFFFF, .3)); bool peek = t > 21 && t < 31; double ly = sy - 40;
                for (int i = -1; i <= 1; i += 2) { double ex = x + i * 24; if (peek && t < 25.4) { g.Ell(ex, ly, 11, 13, 0xFFFFFF, 0x9C5A3C, 3); g.Dot(ex, ly + 4, 5, 0x5A3A3E); } else if (peek) g.Quad(ex - 9, ly + 4, ex, ly - 10, ex + 9, ly + 4, 0x8A4A3C, 4.4); else g.Quad(ex - 9, ly - 2, ex, ly + 9, ex + 9, ly - 2, 0x9C5A3C, 4); g.Ell(ex + i * 16, ly + 18, 12, 8, 0xF2707A, N, 0, peek ? .75 : .35); } g.Quad(x - 11, ly + 24, x, ly + 36, x + 11, ly + 24, 0x8A4A3C, 4.2); g.Raw = r;
            });
            f.Main(g => { w.Draw(g); h.Draw(g); Pr.Hearts(g, 4, -40, t - 18.6, 9, 4, 40); if (t > 4) { double u = M.P(t, 4, 14); for (int i = 0; i < 5; i++) Pr.Bird(g, 900 - u * 2000 + i * 46, -330 + Math.Abs(i - 2) * 24 + Math.Sin(t * 2 + i) * 6, .3, -1, t * 9 + i, 0x7A5A8A); } });
            f.Cap(4, 10.6, "O sol tem horário para ir embora."); f.Cap(22.6, 31, "Mas sempre volta para espiar.");
        }

        static void Retrato(Frame f)
        {
            double t = f.t; bool turned = t > 17; f.Cam(0, 0, 0, 1.08, 8, 20, 20, 1.3, 16, 20, 20, 1.3, 20, 80, 20, 1.5, 28, 80, 20, 1.5, 32, 20, 20, 1.35, 42, 20, 20, 1.35); Pup w = f.Wis(), h = Put(f.Thi(), 226, -1); w.Go(t, 17.6, -130, 20, 6); w.dir = 1; w.Do(1 - M.S(t, 16.6, 17.2), p => { p.Hold(8, -66); p.headRot = -6; }); w.Do(t, 7, 12.6, p => { p.lookY = -1.3; p.mouth = Mouth.Flat; }); w.Do(t, 20.2, 23.4, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.look = 1; p.lean = 5; }); w.Do(t, 23.6, 30, p => { p.Hold(6, -92); p.eye = Eye.Happy; p.mouth = Mouth.Open; p.look = 1; });
            h.Do(1 - M.S(t, 16, 16.6), p => { p.hRx = 54 + Math.Sin(t * 5) * 8; p.hRy = -92 + Math.Cos(t * 3.7) * 18; p.hLx = -20; p.hLy = -58; p.lean = 4; p.look = 1; p.lookY = Math.Sin(t * 1.4) > .3 ? -.4 : .2; p.mouth = Mouth.Smirk; }); h.Do(t, 17.4, 24, p => { p.hRx = 48; p.hRy = -76; p.hLx = -48; p.hLy = -96; p.mouth = Mouth.Open; p.eye = Eye.Happy; }); if (t > 30) { h.Go(t, 30, 226, 32, 210); h.dir = -1; w.Do(t, 30, 60, p => { p.eye = Eye.Happy; p.look = 1; p.headRot = 6; }); h.Do(t, 30, 60, p => p.eye = Eye.Happy); }
            f.Main(g =>
            {
                w.Draw(g); if (t < 17.4) { Point c = w.HandR; g.Line(c.X, c.Y + 10, c.X, c.Y - 18, 0x4DA067, 4); g.Flower(c.X, c.Y - 28, 1); } Pr.Easel(g, 112, GY + 8, 1, turned); h.Draw(g); Point e = h.HandR; if (t < 16.4) { g.Line(e.X, e.Y, e.X - 26, e.Y - 10, INK, 5); g.Line(e.X - 22, e.Y - 8, e.X - 30, e.Y - 12, 0xF2607D, 7); }
                Pr.Sparkle(g, 112, GY - 100, t - 17, 1.7); if (t > 5.4 && t < 16.4) { double u = M.S(t, 5.4, 7), v = M.S(t, 13, 15); Point c = w.Top; Pr.Bird(g, M.L(M.L(-800, c.X - 4, u), 700, v), M.L(M.L(-380, c.Y + 2, u), -420, v), .8, 1, u >= 1 && v <= 0 ? 1.3 : t * 18, 0x60CBE0); } Pr.Hearts(g, 60, -60, t - 24, 9, 5);
            });
            f.Cap(3, 7, "— Não se mexe."); f.Cap(8, 12.6, "A Wis não se mexeu. Nem com visita."); f.Cap(20.4, 26, "Igualzinha."); f.Cap(29.6, 38.6, "Está até hoje na parede da sala.");
        }
    }
}

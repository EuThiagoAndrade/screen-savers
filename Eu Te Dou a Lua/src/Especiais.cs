// Datas especiais: quando o calendário bate, a ilha faz festa.
using System;
using System.Windows;

namespace WisThiago
{
    static partial class Scenes
    {
        static void Big(Frame f, double t0, double t1, string s, string sub, double y = -372, double size = 70)
        {
            f.Over(g => { double a = M.In(f.t, t0, t1, .9); if (s.Length > 26) size = Math.Min(size, 56); g.Txt(s, 0, y + (1 - M.S(f.t, t0, t0 + 1.2)) * 14, size, 0xFFFFFF, 0x241A45, 15, a, 2); if (sub != null) g.Txt(sub, 0, y + 86, 36, 0xFFF0B8, 0x241A45, 10, M.In(f.t, t0 + 1.2, t1, .9), 0); });
        }

        static void Natal(Frame f)
        {
            double t = f.t; f.deco = Deco.Natal; Pup.Xmas = true; f.moon.x = 600; f.moon.y = -330; f.moon.eye = t < 5 ? Eye.Closed : (t < 14 ? Eye.Open : Eye.Happy); f.moon.look = t < 9 ? -1 : 1;
            f.Cam(0, 0, -30, 1.02, 12, 0, -30, 1.02, 16, -60, 40, 1.5, 44, -60, 40, 1.5, 49, 0, -20, 1.05, 60, 0, -20, 1.05); Pup w = Put(f.Wis(), -120, 1), h = Put(f.Thi(), 10, -1);
            w.Do(t, 3, 11.6, p => { p.lookY = -1.4; p.look = M.K(t, 3, -1, 11, 1); p.mouth = Mouth.Open; }); h.Do(t, 3, 11.6, p => { p.lookY = -1.4; p.look = M.K(t, 3, 1, 11, -1); p.mouth = Mouth.Open; }); h.Do(t, 14, 18.4, p => { p.hRx = 46; p.hRy = -60; p.hLx = 34; p.hLy = -58; p.eye = Eye.Happy; }); w.Do(t, 18, 28.6, p => { p.hRx = 34; p.hRy = -56; p.hLx = 14; p.hLy = -54; p.lookY = .7; p.look = .8; }); w.Do(t, 20.4, 27.6, p => { p.eye = t < 22 ? Eye.Wide : Eye.Happy; p.mouth = Mouth.Open; });
            w.Do(t, 29.4, 32.6, p => { p.hRx = 46; p.hRy = -60; p.hLx = 34; p.hLy = -58; p.eye = Eye.Happy; }); h.Do(t, 32.2, 35.4, p => { p.hRx = 34; p.hRy = -56; p.hLx = 14; p.hLy = -54; p.lookY = .7; p.look = .8; }); double near = M.S(t, 36.6, 38.6); w.x += 22 * near; h.x -= 22 * near; w.Do(t, 38, 70, p => { p.eye = Eye.Happy; p.headRot = 7; p.look = .8; }); h.Do(t, 38, 70, p => { p.eye = Eye.Happy; p.headRot = 7; p.look = .8; });
            double sx = M.K(t, 3, -1300, 14, 1500); f.Back(g => { if (t > 3 && t < 14) { double y = -300 - Math.Sin(M.P(t, 3, 14) * 3.14) * 70; for (int i = 0; i < 16; i++) g.Spark(sx - 70 - i * 26, y + 20 + Math.Sin(i * 1.7 + t * 6) * 12, 10 - i * .5, 0xFFE58A, 1 - i / 16.0); Pr.Sleigh(g, sx, y, .9, t); } });
            f.Main(g =>
            {
                w.Draw(g); h.Draw(g);
                if (t > 13.4 && t < 29) { double k = M.S(t, 17.4, 18.6); Point a = h.HandR, b = w.HandR; double x = M.L(a.X - 4, b.X + 4, k), y = M.L(a.Y + 24, b.Y + 26, k); double open = M.S(t, 20, 20.6); if (t < 27.6) Pr.Gift(g, x, y, M.Pop(t, 13.4, .5) * .78, 0xE4485E, 0xFFE27A, open); if (t > 20) { double u = M.S(t, 20.2, 22.4); double my = y - 44 - u * 86; x += 32 * u; my += 0 + Math.Sin(t * 2) * 3; g.Glow(x, my, 120, 0xFFF0B8, .7 * u); bool r = g.Raw; g.Raw = true; using (g.At(x, my, -35, 26 * u)) { g.Path("M.639,-.769 A1,1 0 1 0 .639,.769 A.8,.8 0 1 1 .639,-.769Z", 0xFFE993, 0x9C6A3C, .09); } g.Raw = r; } }
                if (t > 29 && t < 36.4) { double k = M.S(t, 31.6, 32.8); Point a = w.HandR, b = h.HandR; double x = M.L(a.X + 4, b.X - 4, k), y = M.L(a.Y + 24, b.Y + 26, k); Pr.Gift(g, x, y, M.Pop(t, 29, .5) * .78 * (1 - M.S(t, 36, 36.4)), 0x60CBE0, 0xF27C93, M.S(t, 34.4, 35)); }
                if (t > 35) { double k = M.S(t, 35, 37.4); Point a = w.W(0, -84), b = h.W(0, -84); double mx = (a.X + b.X) / 2, sag = 26 + Math.Sin(t * 1.4) * 2; double[] q = new double[2 * 13]; for (int i = 0; i < 13; i++) { double u = i / 12.0; double x = M.L(a.X - 16, b.X + 16, u), y = M.L(a.Y, b.Y, u) + Math.Sin(u * 3.14) * sag; double gx = h.HandR.X, gy = h.HandR.Y; q[i * 2] = M.L(gx + (i - 6) * 4, x, k); q[i * 2 + 1] = M.L(gy - 30, y, k); } Pr.ScarfStrip(g, q, 14); g.Line(a.X - 14, a.Y + 2, a.X - 18, a.Y + 36 * k + 2, INK, 19); g.Line(a.X - 14, a.Y + 2, a.X - 18, a.Y + 36 * k, 0x60CBE0, 13); g.Line(b.X + 14, b.Y + 2, b.X + 18, b.Y + 36 * k + 2, INK, 19); g.Line(b.X + 14, b.Y + 2, b.X + 18, b.Y + 36 * k, 0xFBDC72, 13); }
                Pr.Hearts(g, -56, 0, t - 23.6, 6, 3); Pr.Hearts(g, -56, -10, t - 39, 14, 5);
            });
            f.Cap(4, 10, "Na noite de Natal, o céu tem trânsito."); f.Cap(21.4, 28, f.Has(10) ? "— Uma Lua de bolso. Para quando a outra estiver ocupada." : "— Não é a Lua. Ainda."); f.Cap(35.6, 43, "O cachecol era para um. Couberam os dois."); Big(f, 47, 59, "Feliz Natal, Wis", "Meu melhor presente é você.");
        }

        static void AnoNovo(Frame f)
        {
            double t = f.t; f.deco = Deco.AnoNovo; Pup.Xmas = false; int year = Now.Month >= 7 ? Now.Year + 1 : Now.Year; f.moon.x = 640; f.moon.eye = t < 9 ? Eye.Open : Eye.Happy; f.moon.look = -.8; f.Cam(0, 0, 0, 1.1, 10, 0, -20, 1, 24, 0, -40, 1, 28, 0, -40, 1, 54, 0, -40, 1); Pup w = Put(f.Wis(), -56, 1), h = Put(f.Thi(), 56, -1); w.Do(t, 2, 9, p => { p.hRx = 40; p.hRy = -100; }); h.Do(t, 2, 9, p => { p.hRx = 40; p.hRy = -100; }); w.Do(t, 9.2, 16, p => { p.Cheer(); p.y -= Math.Abs(Math.Sin(t * 6)) * 26; }); h.Do(t, 9.2, 16, p => { p.Cheer(); p.y -= Math.Abs(Math.Cos(t * 6)) * 26; }); w.groundY = h.groundY = GY;
            if (t > 16) { w.x = M.K(t, 16, -56, 18, -44); h.x = M.K(t, 16, 56, 18, 44); w.Do(t, 17, 32, p => p.Hug()); h.Do(t, 17, 32, p => p.Hug()); w.Do(t, 32.6, 70, p => { p.dir = 1; p.SitBack(); p.headRot = 9; }); h.Do(t, 32.6, 70, p => { p.dir = 1; p.SitBack(); p.headRot = -9; }); }
            f.Back(g => { if (t > 9) for (int i = 0; i < 74; i++) { double t0 = 9 + i * .56; Pr.Burst(g, M.R(i + 3, -800, 800), M.R(i + 60, -450, -170), t - t0, M.R(i + 90, 110, 220), Pr.BC[i % 6], i % 4 == 1 ? 1 : (i % 5 == 4 ? 2 : 0), i * 40); } });
            f.Main(g => { w.Draw(g); h.Draw(g); if (t < 9) { foreach (Pup q in new[] { w, h }) { Point c = q.HandR; using (g.At(c.X, c.Y - 6)) { g.Path("M-8,-22 L8,-22 C8,-6 4,-2 0,-2 C-4,-2 -8,-6 -8,-22Z", 0xFFF3B8, INK, 2.6); g.Line(0, -2, 0, 14, INK, 3); g.Line(-7, 15, 7, 15, INK, 3); } } } Pr.Hearts(g, 0, 10, t - 18, 16, 5); });
            f.Over(g => { for (int i = 0; i < 5; i++) { double t0 = 4 + i; double k = M.P(t, t0, t0 + 1); if (k > 0 && k < 1) g.Txt((5 - i).ToString(), 0, -250, 170, 0xFFFFFF, 0x241A45, 22, 1 - M.S(k, .7, 1), 0); } }); Big(f, 9.2, 30, "Feliz " + year + "!", null, -300, 120); f.Cap(34, 48, "Primeiro plano do ano: continuar.");
        }

        static void Romance(Frame f, bool nosso)
        {
            double t = f.t; f.deco = Deco.Amor; Pup.Xmas = false; f.tod = M.K(t, 0, 2.15, 14, 3); f.moon.x = 470; f.moon.eye = t < 12 ? Eye.Closed : (t < 26 ? Eye.Open : Eye.Happy); f.moon.look = -1; f.moon.lookY = .8; f.moon.blush = 1; f.Cam(0, 0, 0, 1.08, 8, 0, 40, 1.45, 24, 0, 40, 1.45, 30, 0, -40, 1.02, 60, 0, -40, 1.02);
            Pup w = Put(f.Wis(), -76, 1), h = Put(f.Thi(), 78, -1); w.Do(1 - M.S(t, 25, 25.8), p => { p.Sit(); }); h.Do(1 - M.S(t, 25, 25.8), p => { p.Sit(); }); h.Do(t, 7, 14, p => { p.hRx = 60; p.hRy = -72; p.eye = Eye.Happy; p.look = 1; }); w.Do(t, 8.4, 13, p => { p.eye = Eye.Wide; p.mouth = Mouth.Open; p.look = 1; }); w.Do(t, 13.4, 25, p => { p.Hold(16, -74); p.hip = 33; p.eye = Eye.Happy; }); h.Do(t, 15, 25, p => { p.look = 1; p.eye = Eye.Happy; });
            double a = Math.Max(0, t - 26) * .55; if (t > 25.6) { double on = M.S(t, 25.6, 27); w.x = M.L(-76, -44, on) + Math.Sin(a) * 26 * on; h.x = M.L(78, 44, on) + Math.Sin(a) * 26 * on; w.Do(t, 26, 80, p => { p.Hug(); p.rot = Math.Sin(a * 2) * 3; }); h.Do(t, 26, 80, p => { p.Hug(); p.rot = Math.Sin(a * 2) * 3; }); }
            f.Back(g => Pr.Constel(g, Pr.WT, -90, -330, 1.8, M.S(t, 28, 37), t));
            f.Mid(g => { double k = 1 - M.S(t, 25, 25.6); if (k > 0) using (g.Fade(k)) { g.Path("M-190,214 L190,214 L236,276 L-236,276Z", 0xF27C93, INK, 3.2); for (int i = 0; i < 5; i++) { double x = -152 + i * 76; g.Path("M" + (int)x + ",214 L" + (int)(x + 38) + ",214 L" + (int)(x * 1.24 + 47) + ",276 L" + (int)(x * 1.24) + ",276Z", 0xFFF6E6); } g.Path("M-190,214 L190,214 L236,276 L-236,276Z", N, INK, 3.2); } });
            f.Main(g => { w.Draw(g); h.Draw(g); if (t < 25.4) { Pr.Cake(g, 0, GY + 14, .62, t, true, 2); } if (t > 6.6 && t < 25) { Point c = t < 13.4 ? h.HandR : w.HandR; for (int i = -1; i <= 1; i++) using (g.At(c.X, c.Y + 10, i * 22)) { g.Line(0, 0, 0, -36, 0x4DA067, 4); g.Flower(0, -44, .95, i * 20, i == 0 ? 0xF2607Du : 0xF892ACu); } } Pr.Hearts(g, 0, 0, t - 14, 8, 3); if (t > 28) Pr.Hearts(g, 0, 0, M.Mod(t - 28, 7), 10, 5); });
            int n = nosso ? Store.Years(Store.nNos, Now) : 0; f.Cap(3, 9, "Hoje não tem plano para pegar a Lua."); f.Cap(14.6, 23, "Hoje o plano é ficar aqui."); if (nosso) Big(f, 38, 56, n > 0 ? (n == 1 ? "1 ano de nós dois" : n + " anos de nós dois") : "Feliz nosso dia, Wis", "E a Lua ainda está prometida.", 330, 60); else Big(f, 38, 56, "Feliz Dia dos Namorados", "Te amo, Wis.", 330, 60);
        }

        static void Niver(Frame f, bool daWis)
        {
            double t = f.t; f.deco = Deco.Niver; Pup.Xmas = false; f.moon.x = 640; f.tod = M.K(t, 0, 1.9, 40, 2.6); f.snail = double.NaN; f.Cam(0, 0, 0, 1.05, 9, 0, 20, 1.3, 22, 0, 20, 1.3, 28, 0, -30, 1.05, 50, 0, -30, 1.05); Pup star = daWis ? f.Wis() : f.Thi(), giver = daWis ? f.Thi() : f.Wis(); Put(star, -76, 1); giver.Go(t, 1.4, 340, 6.4, 96); star.Do(t, 1, 6, p => { p.hLx = -30; p.hLy = -112; p.hRx = 30; p.hRy = -112; p.armsUp = true; p.eye = Eye.Closed; }); giver.Do(1 - M.S(t, 7, 7.6), p => p.Hold(26, -74)); star.Do(t, 6.6, 10, p => p.Cheer()); star.Do(t, 14, 16.4, p => { p.lean = 11; p.mouth = Mouth.Oh; p.look = 1; p.eye = t < 15.2 ? Eye.Closed : Eye.Open; }); giver.Do(t, 9, 14, p => { p.eye = Eye.Happy; p.mouth = Mouth.Open; }); giver.Do(t, 16.6, 22, p => p.Cheer()); star.Do(t, 17, 22, p => p.Cheer());
            if (t > 23) { star.x = M.K(t, 23, -76, 25, -146); giver.x = M.K(t, 23, 96, 26, -66); giver.dir = -1; star.Do(t, 25.6, 70, p => p.Hug()); giver.Do(t, 26, 70, p => p.Hug()); }
            f.Main(g =>
            {
                if (t > 9) { double px = M.K(t, 9, 560, 13, 330); Pr.Penguin(g, px, GY + 12, .8, -1, t < 13 ? t * 8 : Math.Sin(t * 5) * .8, false); } Pr.Snail(g, M.L(-330, -250, M.S(t, 2, 14)), GY + 14, 0, .7, t, true); star.Draw(g); giver.Draw(g); double k = M.S(t, 6.4, 7.6); Point c = giver.HandR; double cx = M.L(c.X - 6, 12, k), cy = M.L(c.Y + 14, GY + 8, k); Pr.Cake(g, cx, cy, M.L(.7, 1.15, k), t, t < 15.4, 3); if (t > 15.4 && t < 17) for (int i = 0; i < 3; i++) g.Ell(12 + (i - 1) * 30, GY - 90 - (t - 15.4) * 50, 6 + (t - 15.4) * 6, 5 + (t - 15.4) * 5, 0xFFFFFF, N, 0, .6 * (1 - (t - 15.4) / 1.6));
                if (t > 15.6) for (int i = 0; i < 60; i++) { double u = (t - 15.6 - M.R(i) * 1.2) / M.R(i + 5, 3, 6); if (u < 0 || u > 1) continue; using (g.At(M.R(i + 9, -420, 420) + Math.Sin(u * 9 + i) * 24, M.L(-460, 260, u), u * 900 + i * 30)) g.Rect(-6, -3.5, 12, 7, Pr.BC[i % 6]); } for (int i = 0; i < 5; i++) Pr.Balloon(g, -330 + i * 165 + (i > 2 ? 40 : 0), M.K(t, 0, 500, 8 + i, -240 + (i % 2) * 60) + Math.Sin(t + i) * 8, 1.1, Pr.BC[i], -330 + i * 165 + (i > 2 ? 40 : 0) + 6, M.K(t, 0, 640, 8 + i, -90 + (i % 2) * 60)); Pr.Hearts(g, -106, 10, t - 27, 14, 5);
            });
            f.Cap(2.4, 6.4, "— Pode abrir o olho."); f.Cap(11, 15, "— Faz um pedido."); f.Cap(17.6, 23, daWis ? "Ela não contou. Mas ficou olhando para ele." : "Ele não contou. Mas ficou olhando para ela."); Big(f, 27, 46, daWis ? "Feliz aniversário, Wis!" : "Feliz aniversário, Thiago!", daWis ? "O mundo ficou melhor nesse dia." : "Com amor, Wis.");
        }

        static void SaoJoao(Frame f)
        {
            double t = f.t; f.deco = Deco.SaoJoao; Pup.Xmas = false; f.snail = double.NaN; f.moon.x = 640; f.moon.eye = Eye.Happy; f.Cam(0, 0, 0, 1.05, 8, 40, 20, 1.22, 30, 40, 20, 1.22, 34, 20, 0, 1.12, 48, 20, 0, 1.12); Pup w = f.Wis(), h = f.Thi(); double b = t * 4; w.Go(t, 0, -20, 3, -20, 7, 170, 11, -20, 12.4, -20); h.Go(t, 0, 80, 3, 80, 7, 270, 11, 80, 12.4, 80); Action<Pup> st = p => { double q = p.wis ? b : b + .4; p.y -= Math.Abs(Math.Sin(q)) * 14; p.hRx = 46; p.hRy = -96 + Math.Sin(q) * 10; p.hLx = -44; p.hLy = -70; p.eye = Eye.Happy; p.mouth = Mouth.Open; p.headRot = Math.Sin(q) * 6; }; w.groundY = h.groundY = GY; w.Do(t, 2, 14, st); h.Do(t, 2, 14, st);
            h.Do(t, 14.2, 18, p => { p.dir = 1; p.hRx = 58; p.hRy = -124; p.lookY = -1; p.eye = Eye.Wide; p.mouth = Mouth.Open; }); w.Do(t, 15, 18.4, p => { p.Cover(); p.eye = Eye.Wide; }); w.Do(t, 18.8, 23, p => { p.dir = 1; p.Laugh(); }); h.Do(t, 18.8, 23, p => { p.dir = -1; p.Laugh(); }); w.Do(t, 28, 33, p => { p.dir = 1; p.hRx = 52; p.hRy = -118; p.lookY = -1; }); if (t > 33) { w.dir = 1; h.dir = -1; w.Do(t, 33, 70, st); h.Do(t, 33, 70, st); }
            double cx = M.K(t, 13, 1200, 18, 150, 34, 150), cy = -200 + Math.Sin(t * 1.5) * 6; bool sad = t > 19 && t < 30; f.Main(g => { w.Draw(g); h.Draw(g); if (t > 13) { using (g.At(cx, cy + (t > 33 ? -Math.Abs(Math.Sin(b)) * 14 : 0), t > 33 ? Math.Sin(b) * 6 : 0)) { Pr.RainCloud(g, 0, 0, 1.1, t, sad ? .5 : 0, sad); if (t > 31) { using (g.At(6, -34, 6, M.Pop(t, 31, .5))) { g.Ell(0, 0, 44, 9, 0xE9BC58, INK, 3); g.Path("M-22,-2 C-20,-28 20,-28 22,-2Z", 0xF3CE7C, INK, 3); g.Line(-21, -5, 21, -5, 0xE4485E, 5); } } } } Pr.Hearts(g, 40, 10, t - 36, 12, 4); });
            f.Cap(3, 10, "Noite de São João na ilhota."); f.Cap(14.4, 18.2, "— Olha a chuva!"); f.Cap(18.8, 22.6, "— É mentira!"); f.Cap(23.4, 30, "A nuvem, que tinha vindo só pela festa, ficou sentida."); f.Cap(32, 38.4, "Ganhou chapéu e entrou na quadrilha."); Big(f, 38.6, 47, "Viva São João!", null);
        }
    }
}

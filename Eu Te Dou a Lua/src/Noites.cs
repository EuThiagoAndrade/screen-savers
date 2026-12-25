// As dez noites da promessa. Cada plano dá errado e deixa alguma coisa na ilha.
using System;
using System.Windows;

namespace WisThiago
{
    static partial class Scenes
    {
        // ================================================================== Noite 1
        static void Promessa(Frame f)
        {
            double t = f.t; CapNum = 1; f.tod = M.K(t, 0, 2.05, 14, 3); f.legs = t > 68.5 ? 1 : 0;
            f.moon.y = M.K(t, 5, 420, 20, -322); f.moon.x = M.K(t, 5, 330, 20, 250); f.moon.alpha = M.S(t, 5, 12);
            f.moon.eye = t < 45 ? Eye.Closed : (t < 47.5 ? Eye.Open : (t < 55 ? Eye.Look : Eye.Happy)); f.moon.look = -.8; f.moon.lookY = 1; f.moon.mouth = t > 52 ? Mouth.Open : (t > 46 ? Mouth.Smirk : Mouth.Smile);
            f.Cam(0, 0, 0, 1, 17, 0, 0, 1, 22, 20, -60, 1.22, 38, 20, -60, 1.22, 43, 0, 0, 1, 60, 0, 0, 1, 64, -200, 40, 1.35, 76, -200, 40, 1.35);
            Pup w = f.Wis(), h = f.Thi();
            w.Go(t, 0, 150, 15, 150, 19, -40, 59, -40, 64, -160).Do(t, 8, 11.4, p => p.Wave());
            h.Go(t, 0, 250, 15, 250, 19, 66, 60, 66, 65, -270).Do(t, 11.6, 15, p => p.Wave()); if (t < 15) { w.dir = -1; h.dir = -1; }
            w.Do(t, 20, 40, p => p.SitBack(), .5); h.Do(t, 20.4, 36.4, p => p.SitBack(), .5); if (t > 20 && t < 40) { w.dir = 1; h.dir = 1; }
            w.Do(t, 26, 31, p => { p.headRot = 9; }); h.Do(t, 31, 36, p => p.headRot = -8);
            h.Do(t, 37, 42, p => { p.dir = -1; p.Cheer(); }); w.Do(t, 40.2, 44, p => { p.dir = 1; p.eye = Eye.Happy; p.look = 1; });
            // três pulos, cada um mais confiante
            double[] js = { 43.6, 45.4, 47.4 }, jh = { 60, 100, 170 }; for (int i = 0; i < 3; i++) { double k = M.Hop(t, js[i], js[i] + 1.1 + i * .2); if (k > 0) { h.dir = 1; h.groundY = GY; h.y = GY - jh[i] * k; h.Up(); h.lookY = -1; h.mouth = Mouth.Open; h.fLy = -8 - k * 6; h.fRy = -2 - k * 10; } double c = M.In(t, js[i] - .35, js[i], .12); h.Do(c, p => { p.sq = .86; p.lookY = -1; }); }
            h.Do(t, 48.95, 56.5, p => { p.dir = 1; p.Sit(); p.eye = t < 52 ? Eye.Dizzy : Eye.Open; p.mouth = t < 52 ? Mouth.Flat : Mouth.Smile; }, .2);
            w.Do(t, 50, 56, p => { p.dir = 1; p.Laugh(); }); w.Do(t, 66, 76, p => { p.dir = -1; p.eye = Eye.Happy; p.Hold(8, -60); });
            h.Do(t, 65.2, 69, p => { p.dir = -1; p.hRx = 44 + Math.Sin(t * 22) * 4; p.hRy = -92; p.lean = 5; }); h.Do(t, 69.6, 76, p => { p.dir = 1; p.eye = Eye.Happy; });
            f.Main(g => { w.Draw(g); h.Draw(g); if (t > 49 && t < 52) Pr.Dizzy(g, h.Head.X, h.Head.Y - 60, t); });
            f.Main(g => { Pr.Bubble(g, -120, -60, M.Pop2(t, 27, 31.5), "lua+coracao", t, -1); Pr.Bubble(g, 190, -70, M.Pop2(t, 38, 42.6), "lua+wis", t, 1); Pr.Sparkle(g, -446, 144, t - 68.4, 1.4); Pr.Hearts(g, -300, 70, t - 69.5, 8, 5); });
            Card(f, "A promessa");
            f.Cap(7.2, 11.4, "Era uma vez uma ilhota que morava no céu. Nela viviam a Wis…"); f.Cap(11.6, 16, "…e o Thiago.");
            f.Cap(20, 25.4, "Toda noite, os dois paravam tudo para ver a Lua."); f.Cap(26.6, 31, "— Que linda — disse a Wis."); f.Cap(36.8, 42.6, "— Então é sua. Eu vou te dar a Lua de presente!");
            f.Cap(50, 56.4, "Só que a Lua morava um pouquinho mais para cima."); f.Cap(66, 75, "A promessa ficou gravada na árvore, para não ter volta.");
        }

        // ================================================================== Noite 2
        static void Escada(Frame f)
        {
            double t = f.t; CapNum = 2; Moon m = f.moon; bool fell = t > 38.1;
            m.x = M.K(t, 26.8, 300, 27.4, 452, 30.5, 452, 31.2, 306, 32.3, 306, 32.7, -60, 46, -60, 52, 250); m.y = M.K(t, 0, -340, 32.3, -340, 32.5, -400, 32.8, -340);
            m.eye = t < 25.5 ? Eye.Closed : (t < 27 ? Eye.Wide : (t < 38 ? Eye.Open : Eye.Happy)); m.mouth = t < 26 ? Mouth.Smile : (t < 27.6 ? Mouth.Oh : (t < 38 ? Mouth.Smirk : Mouth.Open)); m.look = t < 31.2 ? -1 : (t < 32.6 ? -1 : .8);
            f.Cam(0, 0, 0, 1, 15, 0, 0, 1, 24, 150, -170, 1.25, 36, 120, -170, 1.22, 39, -160, -20, 1.1, 48, -250, 30, 1.35, 56, -250, 30, 1.35, 60, 160, 20, 1.12, 70, 160, 20, 1.12);
            double swing = t < 32.6 ? Math.Sin(t * 2) * .5 : Math.Sin((t - 32.6) * 4.6) * M.K(t, 32.6, 1, 36.4, 8); double fall = t < 36.6 ? 0 : -58 * M.Cl(Math.Pow((t - 36.6) / 1.5, 2.2)); double rot = t < 36.6 ? swing : swing * (1 - M.S(t, 36.6, 37)) + fall;
            const double LX = 150, SEG = 88; uint[] wood = { 0xC08C68, 0xE0B27C, 0xF27C93, 0xC08C68, 0x60CBE0, 0xD9A67E, 0xFBDC72 };
            Pup w = Put(f.Wis(), -110, 1), h = Put(f.Thi(), 88, 1);
            Action<G> ladder = g => { using (g.At(LX, GY + 2, rot)) for (int i = 0; i < 7; i++) { double k = M.Pop(t, 3.4 + i * 1.55, .35); if (k <= 0) continue; using (g.At(Math.Sin(i * 2.4) * 7, -i * SEG, Math.Sin(i * 1.7) * 3.4, 1, k)) { Pr.Ladder(g, 0, 0, SEG + 12, 0, 0, wood[i]); if (i > 0) { g.Line(-20, -4, 20, -9, INK, 9); g.Line(-20, -4, 20, -9, 0xFFF6E6, 4.6); } } } };
            // martela, sobe, tenta, cai na árvore
            if (t < 14.6) { h.look = .8; double hit = Math.Abs(Math.Sin(t * 7)); h.hRx = 46; h.hRy = -70 - hit * 40; h.hLx = 30; h.hLy = -70; h.lean = 4; h.lookY = -.6; }
            double climb = M.K(t, 16, 0, 25.6, 520); double a0 = rot * Math.PI / 180;
            if (t >= 14.6 && t < 38.1)
            {
                h.dir = 1; double up = M.S(t, 14.8, 16); double bx = LX + Math.Sin(a0) * (climb + 6), by = GY - Math.Cos(a0) * climb; h.x = M.L(88, bx, up); h.y = by; h.rot = rot; h.groundY = GY; h.shadow = 1 - M.S(climb / 60);
                if (t > 15.6 && t < 25.6) { h.back = true; double q = climb / 14; h.hLx = -22; h.hLy = -122 + Math.Sin(q) * 18; h.hRx = 22; h.hRy = -122 - Math.Sin(q) * 18; h.fLy = -6 - Math.Max(0, Math.Sin(q)) * 18; h.fRy = -6 - Math.Max(0, -Math.Sin(q)) * 18; }
                h.Do(t, 25.8, 27.4, p => { p.hRx = 74; p.hRy = -112; p.look = 1; p.lookY = -.5; p.mouth = Mouth.Open; }); h.Do(t, 27.6, 30.8, p => { p.look = 1; p.mouth = Mouth.Flat; p.hLx = -30; p.hLy = -58; p.hRx = 30; p.hRy = -58; });
                h.Do(t, 31.2, 32.5, p => { p.hRx = 82; p.hRy = -108; p.lean = 16; p.mouth = Mouth.Open; p.look = 1; }, .15); if (t > 32.6) { h.Fly(); }
            }
            double drop = M.P(t, 45.2, 45.85); if (fell) { h.dir = 1; h.x = M.L(-446, -392, drop); h.y = M.L(-52, GY, drop * drop); h.groundY = GY; h.shadow = t > 45.8 ? 1 : 0; h.rot = 0; if (t < 45.2) { double pk = M.Pop(t, 39.8, .4); h.y += (1 - pk) * 150; h.eye = Eye.Dizzy; if (t > 42) h.eye = Eye.Open; h.lookY = .6; h.look = .9; h.mouth = t > 42 ? Mouth.Open : Mouth.Flat; } }
            h.Do(t, 45.8, 49.5, p => { p.Sit(); p.eye = Eye.Happy; p.mouth = Mouth.Open; }, .15);
            w.Do(t, 4, 14, p => { p.look = 1; p.lookY = -1; }); w.Do(t, 16, 36, p => { p.lookY = -1.3; p.look = .9; p.headRot = -10; }); w.Do(t, 32.8, 38.2, p => { p.Fly(); p.shadow = 1; p.fLy = p.fRy = -3; p.lookY = -1; });
            if (t > 38.4) { w.Go(t, 38.4, -110, 40.6, -296); w.dir = -1; } w.Do(t, 40.8, 43, p => { p.lookY = -1; p.headRot = -8; p.hRx = 44; p.hRy = -96; p.mouth = Mouth.Open; }); w.Do(t, 43.4, 49, p => p.Laugh());
            if (t > 49.5) { h.Go(t, 49.5, -392, 51, -338); h.dir = 1; h.Do(t, 51, 75, p => p.Hug()); w.Do(t, 51, 75, p => p.Hug()); w.x = M.K(t, 49.5, -296, 51, -260); }
            f.Mid(g => { if (t < 47.5) ladder(g); if (t > 47.5 && t < 48.5) Pr.Poof(g, -120, 60, t - 47.5, 2.2); });
            f.Main(g =>
            {
                h.Draw(g); if (t > 38.1 && t < 45.4) { double r0 = g.mr, r1 = g.mg, r2 = g.mb; World.AmbientFor(g, f.tod, 0, 0); g.Puffs(new double[] { -500, -78, 40, -396, -76, 42, -448, -66, 50 }, 0x6CC078, INK, 3.4); g.Puffs(new double[] { -500, -78, 40, -396, -76, 42, -448, -66, 50 }, 0x6CC078, N, 0); g.Heart(-486, -80, .85); g.Heart(-404, -70, .85, 0xFF8FA3); g.Ambient(r0, r1, r2); }
                if (t > 38) for (int i = 0; i < 16; i++) { double u = (t - 38) / M.R(i, 1.6, 3.2); if (u > 1) continue; using (g.At(-446 + M.R(i + 9, -170, 170) * M.S(u * 2), -80 - Math.Sin(u * 3.1) * 70 + u * u * 300, u * 400 + i * 40)) g.Ell(0, 0, 11, 6, 0x6CC078, INK, 2, 1 - M.S(u, .8, 1)); }
                w.Draw(g); if (t > 45.8 && t < 46.8) Pr.Poof(g, -392, GY, (t - 45.8), 1.2); if (t > 46) { Point c = h.Top; using (g.At(c.X + 6, c.Y + 26, 30)) g.Ell(0, 0, 13, 7, 0x6CC078, INK, 2.4); }
                Pr.Hearts(g, -306, 10, t - 51.4, 8, 3); if (t > 3 && t < 14.4) { double k = M.Mod(t, .9); if (k < .4) g.Txt("toc", 196 + k * 30, 130 - k * 60 - Math.Floor((t - 3) / 1.55) * 60, 24, 0xFFF0B8, INK, 7, 1 - k * 2.4); }
            });
            f.Mid(g => { if (t > 58) { Pr.Ladder(g, 640, 236, 290, -20, M.S(t, 60.5, 66)); Pr.Poof(g, 590, 110, t - 58, 2); } });
            Card(f, "A escada");
            f.Cap(8, 13.6, "Plano número um: uma escada. Simples, seguro, infalível."); f.Cap(27.2, 32, "A Lua, que ninguém tinha consultado, achou melhor chegar para lá."); f.Cap(41, 45, "— E aí, pegou?   — Peguei. Folha."); f.Cap(60, 69, "Para chegar na Lua, a escada não serviu. Para as flores, serviu.");
        }

        // ================================================================== Noite 3
        static void Baloes(Frame f)
        {
            double t = f.t; CapNum = 3; Moon m = f.moon; m.x = 400; m.y = M.K(t, 18, -322, 27, -520); m.look = -.9; m.eye = t < 22 ? Eye.Closed : (t < 33 ? Eye.Open : Eye.Happy); m.mouth = t > 33 && t < 56 ? Mouth.Open : (t > 22 ? Mouth.Oh : Mouth.Smile); if (t > 33 && t < 56) m.rot = -35 + Math.Sin(t * 13) * 5;
            f.Cam(0, 0, 0, 1, 15, 0, 0, 1, 27, 130, -330, 1.0, 33, 130, -330, 1.0, 39, 0, -60, .95, 44, 0, 20, 1.2, 50, 0, 20, 1.2, 56, 160, 30, 1.35, 72, 160, 30, 1.35);
            Pup w = Put(f.Wis(), -110, 1), h = f.Thi(); h.Go(t, 1.4, 330, 5, 60); if (t > 5) h.dir = -1; int n = t < 9.6 ? 3 : (t < 12 ? 6 : 10); double gone = t < 31 ? 0 : (t < 32.2 ? 1 : 3);
            double ry = M.K(t, 14.6, 0, 17, 96, 18.6, 104, 27, 560, 33, 580); double fx = 60, fy = GY - ry, frot = Math.Sin(t * 1.8) * 4;
            bool air = t > 14.6 && t < 41; if (t > 33 && t < 41) { double u = (t - 33) / 8; fy = M.L(GY - 580, GY - 150, M.S(u)) - Math.Sin(u * 12) * 60 * (1 - u); fx = 60 + Math.Sin((t - 33) * 2.5) * 330 * (1 - u * .82); frot = Math.Cos((t - 33) * 2.5) * 34; }
            if (air) { h.x = fx; h.y = fy; h.rot = frot; h.groundY = GY; h.shadow = 1 - M.S(ry / 100); h.dir = t < 33 ? 1 : (Math.Cos((t - 33) * 2.5) > 0 ? 1 : -1); }
            h.Do(t, 1, 41, p => { p.hRx = 26; p.hRy = -132; }); h.Do(t, 14.8, 41, p => { p.fLx = -8 + Math.Sin(t * 5) * 6; p.fRx = 8 + Math.Cos(t * 5) * 6; p.fLy = p.fRy = 2; p.mouth = t > 31 ? Mouth.Oh : Mouth.Open; p.eye = t > 31 ? Eye.Wide : Eye.Open; if (t > 17.2) { p.lookY = 1; } }); h.Do(t, 20, 30.6, p => { p.lookY = 0; });
            if (t > 17.6 && t < 41) { h.hLx = -30; h.hLy = -38; }
            w.Do(t, 9, 16, p => { p.eye = Eye.Wide; p.look = 1; p.lookY = -.6; p.mouth = Mouth.Oh; });
            if (t > 16) { w.Go(t, 16, -110, 17.2, 30); double k = M.S(t, 17.2, 18); if (t > 17.2 && t < 41) { double a = frot * Math.PI / 180; w.x = M.L(30, fx - 84 * Math.Cos(a) - Math.Sin(a) * 92, k); w.y = M.L(GY, fy + Math.Cos(a) * 92 - 84 * Math.Sin(a), k); w.rot = frot * k; w.groundY = GY; w.shadow = 1 - k; w.dir = 1; w.hLx = -56; w.hLy = -96 + Math.Sin(t * 8) * 8; w.hRx = 58; w.hRy = -138; w.fLx = -14 + Math.Sin(t * 6) * 8; w.fRx = 14 + Math.Cos(t * 6) * 8; w.fLy = w.fRy = 3; w.eye = t > 31 ? Eye.Wide : Eye.Happy; w.mouth = t > 31 ? Mouth.Oh : Mouth.Open; } }
            if (t >= 41) { w.x = -62; w.y = GY; w.rot = 0; w.dir = 1; h.x = 66; h.y = GY; h.rot = 0; h.dir = -1; w.shadow = h.shadow = 1; w.Do(1 - M.S(t, 51, 51.5), p => { p.Sit(); }); h.Do(1 - M.S(t, 50, 50.5), p => { p.Sit(); }); if (t < 43.4) { w.eye = h.eye = Eye.Dizzy; w.mouth = h.mouth = Mouth.Flat; } else if (t < 50) { w.Laugh(); h.Laugh(); } }
            if (t > 50.6) { h.Go(t, 50.8, 66, 54, 196); h.Do(M.S(t, 50.6, 51) * (1 - M.S(t, 57, 57.5)), p => { p.hRx = 46; p.hRy = -100; }); w.Go(t, 52, -62, 55.4, 86); w.Do(t, 57.6, 80, p => { p.eye = Eye.Happy; p.look = 1; p.headRot = 6; }); h.Do(t, 58, 80, p => { p.dir = -1; p.eye = Eye.Happy; }); }
            f.legs = t > 57 ? 3 : 2;
            f.Main(g =>
            {
                if (t < 41) { Point hd = h.HandR; for (int i = 0; i < n; i++) { int k = i == 0 ? 0 : i; if ((k == 4 && gone >= 1) || ((k == 5 || k == 6) && gone >= 3)) continue; double born = i < 3 ? 0 : (i < 6 ? 9.6 + (i - 3) * .5 : 12 + (i - 6) * .4), sc = M.Pop(t, born, .5); if (sc <= 0) continue; double an = -1.571 + ((i % 5) - 2) * .36 + (i > 4 ? .16 : 0), rr = i < 5 ? 118 : 168; double a = frot * .0175 * .6; double bx = hd.X + Math.Cos(an + a) * rr + Math.Sin(t * 1.6 + i) * 4, by = hd.Y + Math.Sin(an + a) * rr + Math.Cos(t * 1.9 + i) * 3; if (i == 2) { g.Quad(hd.X, hd.Y, (hd.X + bx) / 2 + 5, (hd.Y + by) / 2 + 8, bx, by + 26, INK, 1.7); Pr.HeartBalloon(g, bx, by, .92 * sc, 0); } else Pr.Balloon(g, bx, by, sc * 1.05, Pr.BC[(i + (i > 2 ? 0 : 0)) % 6], hd.X, hd.Y); } }
                h.Draw(g); w.Draw(g);
                if (t > 25 && t < 35) { double bx = M.K(t, 25, 760, 28.6, 66, 32.9, 66, 35, -700), by = M.K(t, 25, -600, 28.6, -668, 32.9, -668, 35, -760); bool sit = t > 28.6 && t < 32.9; Pr.Bird(g, bx, by + (sit ? Math.Abs(Math.Sin(t * 5)) * -3 : 0), 1.1, -1, sit ? 1.2 : t * 18); }
                foreach (double k in new[] { 31.0, 32.2, 32.4 }) if (t > k && t < k + .7) { Pr.Sparkle(g, 60 + (k - 31.6) * 70, -590, (t - k) / .7, 1.4); g.Txt("ploc!", 60 + (k - 31.6) * 90, -640, 34, 0xFFFFFF, INK, 9, 1 - (t - k) / .7); }
                if (t > 33 && t < 41) for (int i = 1; i < 7; i++) { double q = t - i * .07; double u = (q - 33) / 8; if (u < 0) continue; g.Ell(60 + Math.Sin((q - 33) * 2.5) * 330 * (1 - u * .82), M.L(GY - 580, GY - 150, M.S(u)) - Math.Sin(u * 12) * 60 * (1 - u) - 60, 16 - i * 2, 14 - i * 2, 0xFFFFFF, N, 0, .3 - i * .04); }
                Pr.Poof(g, 0, GY, t - 41, 2.4); if (t > 41.2 && t < 43.4) { Pr.Dizzy(g, w.Head.X, w.Head.Y - 70, t); Pr.Dizzy(g, h.Head.X, h.Head.Y - 70, t + 1); }
                if (t > 41 && t < 57) { double bx = t < 50.6 ? 10 + Math.Sin(t) * 8 : h.HandR.X + 14, by = t < 50.6 ? M.K(t, 41, 20, 44, -50) : h.HandR.Y - 118; double hx = t < 50.6 ? 10 : h.HandR.X, hy = t < 50.6 ? by + 116 : h.HandR.Y; g.Quad(hx, hy, bx + 8, by + 70, bx, by + 28, INK, 1.8); Pr.HeartBalloon(g, bx, by, 1, Math.Sin(t * 1.4) * 5); }
                Pr.Sparkle(g, 262, 150, t - 57, 1.2); Pr.Hearts(g, 140, 10, t - 59, 7, 8);
            });
            Card(f, "Os balões");
            f.Cap(6.2, 9.4, "Plano número dois: balões."); f.Cap(10, 14.8, "Se três não levantam um Thiago, dez levantam."); f.Cap(18.4, 24, "A Wis foi junto. Alguém tinha que pensar no pouso."); f.Cap(28, 31.4, "No céu, todo balão parece poleiro."); f.Cap(44, 49.4, "A Lua riu tanto que quase caiu."); f.Cap(59, 71, "Sobrou um balão. Justo o de coração.");
        }

        // ================================================================== Noite 4
        static void Pescaria(Frame f)
        {
            double t = f.t; CapNum = 4; Moon m = f.moon; double pull = t < 11 || t > 23.5 ? 0 : M.S(t, 12, 16) * (.75 + .25 * Math.Sin(t * 5)); double inh = M.In(t, 21, 23.5, .2);
            m.x = -540 - pull * 26; m.y = -300 + pull * 46; m.r = 116 * (1 + inh * .1); m.rot = -35 - pull * 26 + M.Wob(t, 23.5, 16, 2) * 14; m.look = -1; m.lookY = .8; m.eye = t < 10.9 ? Eye.Closed : (t < 21 ? Eye.Wide : (t < 23.6 ? Eye.Closed : (t < 26 ? Eye.Wide : Eye.Open))); m.mouth = t < 10.9 ? Mouth.Smile : (t < 21 ? Mouth.Sad : (t < 26 ? Mouth.Oh : Mouth.Smile)); if (t > 27) { m.look = 1; m.lookY = 1; }
            f.Cam(0, -140, 0, 1, 6, -330, -40, 1.08, 22, -330, -40, 1.08, 25.4, -90, 0, 1.05, 30, 0, 60, 1.5, 44, 0, 60, 1.5, 51, -170, 20, 1.3, 72, -170, 20, 1.3); f.cx += Math.Sin(t * 60) * 7 * M.In(t, 23.5, 24.6, .1);
            Pup w = f.Wis(), h = f.Thi(); h.Go(t, 0, -330, 5, -742); w.Go(t, 0, -230, 5.4, -604); if (t > 5) { h.dir = -1; } if (t > 5.4) w.dir = -1; h.y = h.x < -640 ? 228 : GY;
            h.Do(t, 1, 23.5, p => { p.hRx = 38; p.hRy = -78; p.hLx = 18; p.hLy = -62; }); h.Do(t, 8, 9, p => { p.hRx = 0; p.hRy = -128; p.lean = -8; }, .3); h.Do(t, 11.6, 23.5, p => { p.lean = -16 - pull * 6; p.mouth = Mouth.Flat; p.lookY = -1; p.fLx = -2; p.fRx = 26; p.x += 14 + Math.Sin(t * 5) * 7; });
            w.Do(t, 10.6, 14, p => { p.eye = Eye.Wide; p.lookY = -1; p.mouth = Mouth.Open; }); if (t > 14 && t < 23.5) { w.Go(t, 14, -604, 15, -668); w.dir = -1; w.y = 232; } w.Do(t, 15, 23.5, p => { p.hRx = 44; p.hRy = -64; p.hLx = 36; p.hLy = -56; p.lean = -13 - pull * 5; p.mouth = Mouth.Flat; p.x += Math.Sin(t * 5) * 7; });
            // atchim!
            double r = M.P(t, 23.55, 25.4), re = 1 - (1 - r) * (1 - r); if (t > 23.55) { h.groundY = w.groundY = GY; h.x = M.L(-730, 78, re); w.x = M.L(-668, -76, re); h.y = GY - Math.Sin(re * 3.14) * 150; w.y = GY - Math.Sin(re * 3.14) * 110; if (r < 1) { h.Fly(); w.Fly(); h.shadow = w.shadow = 1; h.y -= Math.Abs(Math.Sin(r * 6.28)) * 40; h.Spin(r * 720); w.Spin(r * 360); } else { h.rot = w.rot = 0; h.dir = -1; w.dir = 1; } }
            h.Do(t, 25.4, 80, p => p.Sit(), .15); w.Do(t, 25.4, 80, p => p.Sit(), .15); if (t > 25.4 && t < 27.4) { h.eye = w.eye = Eye.Dizzy; h.mouth = w.mouth = Mouth.Flat; }
            h.Do(t, 27.6, 50, p => { p.look = 1; p.lookY = 1; }); w.Do(t, 27.6, 50, p => { p.look = 1; p.lookY = 1; }); w.Do(t, 31.5, 45.4, p => { p.Hold(34, -50); p.eye = Eye.Happy; p.headRot = 9; }); h.Do(t, 33, 45, p => { p.headRot = 9; p.mouth = Mouth.Smile; });
            h.Do(t, 46, 53, p => { p.dir = -1; p.look = 1; p.lookY = -1; p.hRx = 56; p.hRy = -104; p.mouth = Mouth.Open; }); w.Do(t, 46, 53, p => { p.dir = -1; p.look = 1; p.lookY = -1; }); if (t > 53) { w.dir = -1; h.dir = -1; w.Do(1, p => { p.eye = Eye.Happy; p.lookY = -.5; }); }
            f.legs = t > 52.6 ? 4 : 3; double rr = m.r;
            // estrelinha
            double sx = 0, sy = 0; bool star = t > 24.6 && t <= 52.6; double u1 = M.P(t, 24.6, 27.2), hop = 0; if (star) { sx = M.K(t, 24.6, -440, 27.2, 4, 31.4, 4, 32, -4); sy = M.L(-330, GY - 18, M.Bounce(u1)); if (t > 31.4) sy = M.K(t, 31.4, GY - 18, 32.1, 172); hop = t > 34 && t < 45 ? M.Hop(M.Mod(t, 1.9), 0, .32) : 0; sy -= hop * 30; if (t > 45.6) { double q = M.S(t, 46, 52.6); sx = M.L(-4, World.Bough[0], q); sy = M.L(172, World.Bough[1], q) - Math.Sin(q * 3.14) * 130; } }
            f.Main(g =>
            {
                if (t < 23.55)
                {
                    Point a = h.HandR; double th = t > 8 && t < 9.4 ? M.K(t, 8, 0, 8.7, -70, 9.2, 12) : 0; double bend = pull * 34, ang = (-128 + (t < 8 ? 0 : -th * .9)) * .01745; double tx = a.X + Math.Cos(ang) * 170, ty = a.Y + Math.Sin(ang) * 170 + bend * .4; tx += bend;
                    g.Quad(a.X + 10, a.Y + 14, a.X + Math.Cos(ang) * 90, a.Y + Math.Sin(ang) * 90, tx, ty, INK, 6.5); g.Quad(a.X + 10, a.Y + 14, a.X + Math.Cos(ang) * 90, a.Y + Math.Sin(ang) * 90, tx, ty, 0xC08C68, 2.8);
                    double hx = m.x + .06 * rr, hy = m.y - .97 * rr; double c = M.S(t, 9, 10.7); double lx = M.L(tx, hx, c), ly = M.L(ty + 60, hy, c) - Math.Sin(c * 3.14) * 90; double sag = (1 - pull) * 70; if (t < 9) { lx = tx - 4 + Math.Sin(t * 3) * 6; ly = ty + 54; sag = 0; } g.Quad(tx, ty, (tx + lx) / 2, (ty + ly) / 2 + sag * M.S(t, 9.6, 10.7), lx, ly, 0xEAF0FF, 1.8); g.Quad(lx, ly, lx + 2, ly + 12, lx - 7, ly + 9, 0xEAF0FF, 2.6); Pr.Sparkle(g, hx, hy, (t - 10.7) * 1.4, 1);
                }
                h.Draw(g); w.Draw(g); if (t > 25.4 && t < 27.4) { Pr.Dizzy(g, h.Head.X, h.Head.Y - 70, t); Pr.Dizzy(g, w.Head.X, w.Head.Y - 70, t + 1); }
                if (star) { Pr.StarPet(g, sx, sy, 21, t, t < 28.6 ? Eye.Closed : (t < 32 ? Eye.Wide : (hop > 0 ? Eye.Wide : Eye.Happy)), .9, t < 32 ? Mouth.Sad : (hop > 0 ? Mouth.Oh : Mouth.Smile), t < 27.2 ? u1 * 700 : 0); if (hop > .1) g.Txt("hic!", sx + 44, sy - 26, 24, 0xFFFFFF, INK, 7); for (int i = 0; i < 8 && (t < 27.2 || t > 46); i++) g.Spark(sx - i * 13 * (t < 40 ? 1 : -.6), sy - i * (t < 40 ? 15 : -7), 9 - i, 0xFFE58A, 1 - i / 8.0); }
                Pr.Poof(g, 0, GY, t - 25.3, 2); Pr.Sparkle(g, World.Bough[0], World.Bough[1], t - 52.6, 1.4); Pr.Bubble(g, 160, -36, M.Pop2(t, 39.6, 44.6), "estrela+casa", t, 1); Pr.Hearts(g, 0, 40, t - 54, 8, 4);
                if (inh > 0) g.Txt("a… a…", m.x + 175, m.y - 60, 40, 0xFFFFFF, INK, 10, inh); if (t > 23.5 && t < 25.2) { double k = M.Pop(t, 23.5, .25); g.Txt("ATCHIM!", m.x + 210, m.y + 20, 84 * k + .1, 0xFFFFFF, INK, 16, 1 - M.S(t, 24.6, 25.2), 0, -6); }
            });
            f.wind = M.In(t, 23.5, 25.5, .3); Card(f, "A pescaria", 130);
            f.Cap(6.4, 10.4, "Plano número três: pescar a Lua. Com jeitinho."); f.Cap(15.4, 20.4, "Com muito jeitinho."); f.Cap(28, 33.6, "Caiu uma estrela. Pequena, assustada e com soluço."); f.Cap(38.6, 44.6, "— A gente pode ficar com ela?"); f.Cap(54, 71, "Ficaram. Agora a árvore tem luz própria.");
        }

        // ================================================================== Noite 5
        static void Estilingue(Frame f)
        {
            double t = f.t; CapNum = 5; Moon m = f.moon; const double L0 = 12.2; double fl = M.P(t, L0, L0 + 1.5);
            m.eye = t < 11 ? Eye.Closed : (t < 14.6 ? Eye.Wide : Eye.Open); m.look = t < 12.4 ? -1 : (t < 14.5 ? M.K(t, 12.4, -1, 13.2, 1) : (t < 24 ? M.K(t, 16, 1, 18, -1) : -1)); m.lookY = .8; m.mouth = t > 11 && t < 14.6 ? Mouth.Oh : Mouth.Smile;
            f.Cam(0, -80, 0, 1.05, 11, -80, 0, 1.05, 13, 60, -20, 1, 17, 40, 40, 1.25, 23, 40, 40, 1.25, 25, -260, 0, 1, 31, -190, 30, 1.15, 44, -260, 30, 1.12, 50, -210, 30, 1.25, 64, -210, 30, 1.25);
            double pl = M.K(t, 4.5, 0, 10.6, 1) * (t < L0 ? 1 : 0), px = -40 - 190 * pl, py = GY - 158 + 104 * pl; if (t > L0) { double q = t - L0; px = -40 + Math.Sin(q * 34) * 60 * Math.Exp(-q * 4); py = GY - 158; }
            Pup w = Put(f.Wis(), -330, 1), h = Put(f.Thi(), 0, 1); h.glasses = t < 34; 
            if (t < L0) { h.x = px + 6; h.y = py + 74 - (1 - pl) * 0; h.rot = -24 * pl; h.groundY = GY; h.Sit(); h.shadow = 0; h.hLx = -40; h.hLy = -70; h.hRx = 40; h.hRy = -72; h.y = M.L(GY + 4, py + 62, M.S(pl * 6)); if (t > 10.8) { h.mouth = Mouth.Open; } }
            else if (t < 25) { h.Fly(); h.eye = Eye.Open; h.x = M.L(-220, 1500, fl); h.y = M.L(150, -760, fl) - Math.Sin(fl * 3.14) * 60; h.rot = 58; h.shadow = 0; h.alpha = fl < 1 ? 1 : 0; }
            else { double b = M.P(t, 25, 26.4); h.Fly(); h.eye = Eye.Open; h.x = M.L(-1300, -560, b); h.y = M.L(-420, GY, b * b); h.rot = 70; h.shadow = 0; h.groundY = GY; if (b >= 1) { double c = M.P(t, 26.4, 27.8); h.x = M.L(-560, -250, 1 - (1 - c) * (1 - c)); h.y = GY - Math.Abs(Math.Sin(c * 6.28)) * 60 * (1 - c); h.shadow = 1; if (c < 1) h.Spin(70 + c * 650); if (c >= 1) { h.rot = 0; h.fLy = h.fRy = -3; h.fLx = -11; h.fRx = 11; h.hLx = -38; h.hLy = -42; h.hRx = 38; h.hRy = -42; h.eye = Eye.Open; h.mouth = Mouth.Open; h.dir = 1; } } }
            w.x = t < L0 ? px - 74 : -300; if (t < L0) { w.y = GY; w.dir = -1; w.Walk(M.In(t, 4.5, 10.6, .3) * .8, t * 6, 0); w.dir = 1; w.Do(M.S(t, 4, 5), p => { p.hRx = 44; p.hRy = -70; p.hLx = 36; p.hLy = -58; p.lean = -12; p.mouth = Mouth.Flat; }); }
            w.Do(t, L0, 14.6, p => { p.Up(); p.mouth = Mouth.Open; p.lookY = -1; }); if (t > 14.4) { w.Go(t, 14.8, -300, 17.4, 40); w.Do(t, 17.4, 20.4, p => { p.hRx = 40; p.hRy = -112; p.look = 1; p.lookY = -.3; }); w.Do(t, 20.6, 25, p => { p.dir = 1; p.hLx = -28; p.hLy = -56; p.hRx = 28; p.hRy = -56; p.mouth = Mouth.Flat; p.fRy = -3 - Math.Max(0, Math.Sin(t * 9)) * 7; }); }
            if (t > 25.4) { w.Go(t, 25.4, 40, 28.6, -140); w.dir = -1; w.Do(t, 25.6, 28, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; }); h.Do(t, 28.6, 34, p => { p.hRx = 48; p.hRy = -76; p.eye = Eye.Happy; p.look = 1; }); w.Do(t, 30, 36.4, p => { p.eye = Eye.Happy; p.look = 1; p.headRot = 6; }); w.Do(t, 32.2, 48, p => p.Hold(18, -62)); h.Do(t, 36.6, 41, p => { p.dir = -1; p.Wave(); }); h.Do(t, 41, 46, p => { p.dir = -1; p.Wave(); }); w.Do(t, 38, 46, p => { p.dir = -1; p.look = 1; }); h.Do(t, 48, 64, p => { p.eye = Eye.Happy; p.look = .8; p.headRot = 5; }); w.Do(t, 48, 64, p => { p.eye = Eye.Happy; p.headRot = 5; }); }
            f.legs = t > 50.6 ? 5 : 4; bool sling = t < 50.6;
            f.Mid(g => { if (sling) Pr.Slingshot(g, -40, GY, false, px, py); });
            f.Main(g =>
            {
                if (t < L0) { w.Draw(g); h.Draw(g); } else { if (t < 25) h.Draw(g); w.Draw(g); if (t >= 25) h.Draw(g); }
                if (sling) { Pr.Slingshot(g, -40, GY, true, px, py); if (t < L0) { using (g.At(px, py, -24 * pl)) g.Path("M-26,-14 C-34,10 -20,26 4,24 C-8,12 -14,0 -12,-14Z", 0x8A614F, INK, 3); } }
                if (t > L0 && fl < 1) for (int i = 1; i < 9; i++) g.Ell(h.x - i * 34, h.y - 60 + i * 20, 17 - i * 1.6, 14 - i * 1.4, 0xFFFFFF, N, 0, .5 - i * .05); Pr.Poof(g, -560, GY, t - 26.4, 1.6); Pr.Poof(g, -250, GY, t - 27.7, 1.2);
                if (t > 27.8 && t < 48) { Point c = t < 32.2 ? h.HandR : w.HandR; using (g.At(c.X, c.Y, t < 32.2 ? 8 : -8)) { g.Line(0, 10, 0, -22, 0x4DA067, 4); g.Flower(0, -32, 1.1, 0, 0xB593EA); } }
                // o pinguim
                if (t > 29 && t < 49.5) { double pxx = M.KL(t, 29, -1200, 30.2, -640, 31, -640, 34.6, -420, 40, -420, 43.4, -790, 49.5, -1300), pyy = t < 30.2 ? M.L(-300, GY, Math.Pow(M.P(t, 29, 30.2), 2)) : GY; if (t > 43.4) pyy = 236 + Math.Sin(t * 2) * 5; bool walk = (t > 31 && t < 34.6) || (t > 40 && t < 43.4); if (t > 43) f.w.Puff(g, 2, pxx, 276 + Math.Sin(t * 2) * 5, .62, f.tod, 0, 1); Pr.Penguin(g, pxx, pyy, .92, t < 40 ? 1 : (t < 43.4 ? -1 : 1), walk ? t * 9 : 0, t > 35.4 && t < 37); Pr.Poof(g, -640, GY, t - 30.2, 1); }
                Pr.Hearts(g, -190, 20, t - 32.4, 7, 6); Pr.Poof(g, -40, 140, t - 50.6, 2); Pr.Poof(g, -316, 160, t - 50.6, 2); Pr.Bubble(g, 40, -40, M.Pop2(t, 21.4, 24.4), "?", t, -1); for (int i = 0; i < 3; i++) Pr.Bubble(g, -120, -40, M.Pop2(t, 8.4 + i * 1.2, 9.6 + i * 1.2), (3 - i).ToString(), t, -1);
            });
            if (t > 52) { double a = M.P(t, 54.2, 55), b = M.P(t, 53.4, 54.2); if (t < 54.2) w.Go(t, 52, -140, 54.2, -220); h.dir = 1; w.dir = -1; h.x = M.L(-250, -352, b); h.y = M.L(GY, 197, b) - Math.Sin(b * 3.14) * 60; if (t > 54.2) { w.x = M.L(-220, -278, a); w.y = M.L(GY, 197, a) - Math.Sin(a * 3.14) * 60; } double sw = Math.Sin(t * 1.6) * 4; if (b >= 1) { h.Dangle(); h.x += sw; h.eye = Eye.Happy; h.headRot = 6; } if (a >= 1) { w.Dangle(); w.x += sw; w.eye = Eye.Happy; w.headRot = 6; } }
            Card(f, "O estilingue");
            f.Cap(4, 8.4, "Plano número quatro: ir voando."); f.Cap(14.8, 19.4, "Passou reto."); f.Cap(28.6, 36, "Errou a Lua, deu a volta no mundo e caiu no mesmo lugar: do lado dela."); f.Cap(38, 43.6, "O pinguim só estava de carona."); f.Cap(52, 63, "E o elástico virou rede.");
        }

        // ================================================================== Noite 6
        static void Foguete(Frame f)
        {
            double t = f.t; CapNum = 6; Moon m = f.moon; const double L0 = 18.4; m.x = 330; m.y = M.K(t, 20, -322, 20.6, -250, 22, -250, 23, -322); m.eye = t < 16 ? Eye.Closed : (t < 24 ? Eye.Wide : (t < 34 ? Eye.Open : Eye.Look)); m.mouth = t < 16 ? Mouth.Smile : (t < 24 ? Mouth.Oh : (t < 33 ? Mouth.Smile : (t < 46 ? Mouth.Sad : Mouth.Smile))); m.look = -.9;
            f.Cam(0, 20, 0, 1.08, 17, 20, 0, 1.08, 22, 0, -50, 1, 30, 0, -50, 1, 44, 0, -40, 1, 52, 110, 40, 1.4, 70, 110, 40, 1.4); f.cx += Math.Sin(t * 70) * 4 * M.In(t, 16.6, 20, .4);
            double q0 = Math.Max(0, t - L0), rx = 130, ry = GY - 4, rrot = 0; bool fly = t > L0 && t < 24.4;
            if (t < L0) { rx += Math.Sin(t * 60) * 3 * M.S(t, 16.4, 17); } else { double u = M.P(t, L0, 24.4); if (t < 20) { ry = GY - 4 - 330 * q0 * q0; } double[] kx = { L0, 130, 20, 130, 21, 330, 22, 120, 23, -330, 24.4, -60 }, ky = { L0, 234, 20, -430, 21, -520, 22, -180, 23, -260, 24.4, -330 }; if (t > 19.4) { rx = M.K(t, kx); ry = M.K(t, 19.4, -96, 20, -400, 21, -470, 22, -200, 23, -260, 24.4, -340); double dx = M.K(t + .04, kx) - rx, dy = M.K(t + .04, 19.4, -96, 20, -400, 21, -470, 22, -200, 23, -260, 24.4, -340) - ry; rrot = Math.Atan2(dx, -dy) * 57.3; } }
            Pup w = Put(f.Wis(), -170, 1), h = f.Thi(); h.Go(t, 0, -40, 10, -40, 12.6, 128); if (t < 10) h.dir = 1; h.Do(t, 2.2, 9.6, p => { double k = Math.Sin(t * 6); p.hRx = 58; p.hRy = -84 + k * 18; p.look = 1; p.lean = 5; }); h.glasses = t < L0 + 1; w.Do(t, 4, 9.6, p => { p.Hold(20, -60); p.look = 1; }); w.Do(t, 13, 14.4, p => p.Wave()); w.Do(t, 16.2, 20.6, p => p.Cover());
            bool soot = t > L0 + .3 && t < 47; if (t > L0) { h.x = 128; h.dir = -1; h.soot = soot; h.Do(t, L0, 25.4, p => { p.eye = Eye.Wide; p.mouth = Mouth.Flat; p.look = .4; p.hRx = 40; p.hRy = -74; p.glasses = false; }, .1); } w.Do(t, 21, 24.6, p => { p.look = 1; p.Laugh(); });
            if (t > 25.4) { h.Go(t, 25.4, 128, 28, 14); w.Go(t, 25.4, -170, 27.6, -88); h.Do(t, 28.2, 45, p => p.SitBack(), .4); w.Do(t, 28.2, 45, p => p.SitBack(), .4); if (t > 28.2) { w.dir = 1; h.dir = 1; } h.Do(t, 32, 45, p => p.headRot = -9); w.Do(t, 32, 45, p => p.headRot = 9); }
            if (t > 45) { h.Do(t, 45.4, 71, p => { p.dir = 1; p.look = 1; p.soot = t < 47; }); w.Do(t, 45.4, 71, p => { p.dir = 1; p.look = 1; }); h.Go(t, 47, 14, 49.4, 92); w.Go(t, 47.4, -88, 50, -14); h.Do(t, 50, 55, p => { p.hip = 5; p.lookY = 1; p.look = 1; p.lean = 6; }); h.Do(t, 56, 71, p => { p.eye = Eye.Happy; p.look = .6; }); w.Do(t, 55, 71, p => { p.eye = Eye.Happy; p.headRot = 6; p.look = 1; }); }
            f.legs = 5;
            f.Back(g => { if (t > 24.4) { uint[] c = { 0xF2607D, 0xFBDC72, 0x60CBE0, 0x8ED37F, 0xB593EA, 0xFF9F5A }; double[] bx = { -60, -380, 260, -200, 480, -520, 80, -40 }, by = { -340, -280, -190, -400, -360, -390, -410, -300 }; for (int i = 0; i < 8; i++) Pr.Burst(g, bx[i], by[i], t - 24.4 - i * .85, 120 + (i % 3) * 30, c[i % 6], i % 3 == 1 ? 1 : (i % 4 == 3 ? 2 : 0), i * 40); Pr.Constel(g, Pr.WT, -130, -300, 1.55, M.S(t, 31, 38), t, 1 - M.S(t, 43, 46)); } });
            f.Mid(g => { if (t > 40.5) { double u = M.S(t, 40.5, 47); double x = 196 + Math.Sin(t * 1.7) * 60 * (1 - u), y = M.L(-640, 214, u); if (t < 47) { using (g.At(x, y - 46, Math.Sin(t * 1.7) * 9)) { for (int i = -1; i <= 1; i++) g.Line(i * 20, 0, i * 46, -86, INK, 1.8); g.Path("M-58,-84 C-52,-146 52,-146 58,-84 C40,-94 24,-94 18,-84 C8,-94 -8,-94 -18,-84 C-24,-94 -40,-94 -58,-84Z", 0xFFF6E6, INK, 3); } } Pr.Sunflower(g, x, y, 1, M.S(t, 50.4, 56)); Pr.Poof(g, 196, 214, t - 47, .9); } });
            f.Main(g =>
            {
                if (t < L0) { h.Draw(g); w.Draw(g); } if (t < 24.4) { if (fly) for (int i = 1; i < 14; i++) { double q = t - i * .06; if (q < 19.4) continue; double ex = M.K(q, L0, 130, 20, 130, 21, 330, 22, 120, 23, -330, 24.4, -60), ey = M.K(q, 19.4, -96, 20, -400, 21, -470, 22, -200, 23, -260, 24.4, -340); g.Ell(ex, ey, 14 + i * 1.6, 13 + i * 1.5, 0xFFFFFF, N, 0, .5 - i * .034); } Pr.Rocket(g, rx, ry, 1.22 * (fly && t > 20 ? .72 : 1), rrot, fly, t); if (t > 16.4 && t < L0) for (int i = 0; i < 8; i++) { double u = M.Mod(t * 1.3 + i * .37, 1); g.Ell(rx + (i - 3.5) * 24 * (.5 + u), GY + 4 - u * 26, 26 * u + 8, 20 * u + 7, 0xF1EDF6, N, 0, .8 * (1 - u) * M.S(t, 16.4, 17.4)); } }
                if (t >= L0) { for (int i = 0; i < 12; i++) { double u = (t - L0 + .4) / M.R(i, 1.8, 3.4); if (u < 0 || u > 1) continue; g.Ell(130 + (i - 5.5) * 46 * M.S(u * 1.4), GY - 16 - u * M.R(i + 3, 10, 90), 50 * (1 - u * .4), 42 * (1 - u * .4), 0xF1EDF6, N, 0, .9 * (1 - u)); } h.Draw(g); w.Draw(g); if (t < 25) { Point c = h.HandR; g.Line(c.X, c.Y, c.X - 16, c.Y - 3, INK, 7); g.Ell(c.X - 20, c.Y - 4, 8, 8, 0xFBDC72, INK, 3); } }
                for (int i = 0; i < 3; i++) Pr.Bubble(g, -100, -46, M.Pop2(t, 14.6 + i * 1.2, 15.8 + i * 1.2), (3 - i).ToString(), t, -1); Pr.Hearts(g, 60, 10, t - 57, 8, 4);
            });
            Card(f, "O foguete");
            f.Cap(4, 9.6, "Plano número cinco: um foguete. O que pode dar errado com um foguete?"); f.Cap(20.6, 25, "O foguete foi. O Thiago ficou."); f.Cap(33, 40.4, "Foi a primeira noite em que ninguém olhou para a Lua."); f.Cap(56, 69, "Do foguete sobrou o bico. Deu um ótimo vaso.");
        }

        // ================================================================== Noite 7
        static void DenteDeLeao(Frame f)
        {
            double t = f.t; CapNum = 7; Moon m = f.moon; double[] kx = { 18, 40, 24, 260, 34, 1420, 42.6, 1450, 43.4, 1450, 47.2, 1450 }, ky = { 18, 0, 22, -150, 34, -560, 42.6, -575, 43.4, -590, 46.8, 0 }; double gx = M.K(t, kx), gy = M.K(t, ky);
            m.x = M.K(t, 18, 250, 33, 1736, 50, 1736, 64, 250); m.y = M.K(t, 18, -322, 33, -560, 50, -560, 64, -322); m.r = M.K(t, 20, 112, 33, 150, 50, 150, 64, 112); m.eye = t < 30 ? Eye.Closed : (t < 43 ? Eye.Open : (t < 48 ? Eye.Wide : Eye.Happy)); m.look = -1; m.lookY = M.K(t, 42, .2, 46, 1); m.mouth = t > 35 && t < 48 ? Mouth.Oh : Mouth.Smile; m.x -= M.In(t, 38, 42.4, .8) * 14;
            double wx = M.K(t, 45, 1450, 48.5, 1450, 61, 900, 66, 900, 74, 1300), wy = M.K(t, 45, 760, 47, 372, 49, 392, 66, 392, 72, 800) + Math.Sin(t * 1.4) * 6;
            f.Cam(0, 20, 0, 1.12, 17, 20, 0, 1.12, 24, 230, -170, 1, 34, 1480, -470, 1.05, 37, 1520, -490, 1.3, 42.4, 1520, -490, 1.3, 46.6, 1440, 40, 1, 50, 1400, 90, 1.12, 60, 760, 60, 1, 67, 330, 0, 1, 84, 60, 0, 1);
            Pup w = Put(f.Wis(), -40, 1), h = Put(f.Thi(), 190, -1); w.Do(t, 1, 8.6, p => { p.hRx = 44; p.hRy = -84; p.look = 1; p.lookY = .8; }); h.Do(t, 7, 14, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.lookY = -1.2; p.headRot = -10; }); w.Do(t, 9.4, 14, p => p.Cheer());
            if (t > 14) { w.Go(t, 14, -40, 15.6, -4); h.Go(t, 14, 190, 16, 84); w.dir = 1; h.dir = -1; } double gr = M.S(t, 5.6, 13); bool held = t > 16.4 && t < 43.4, sky = t > 18 && t < 47; double sway = sky ? Math.Sin(t * 1.4) * 7 : 0;
            if (sky) { double fa = t > 43.4 ? 1 : 0; w.x = gx - 42; h.x = gx + 42; w.y = h.y = GY + gy; w.groundY = h.groundY = GY; w.shadow = h.shadow = t < 21 ? 1 - M.S(t, 18, 21) : 0; w.rot = h.rot = sway * .7; if (t > 43.4) { w.Fly(); h.Fly(); w.y = h.y = M.L(GY - 590, 250, Math.Pow(M.P(t, 43.6, 47), 2)); w.x -= 20; h.x += 20; w.rot = Math.Sin(t * 6) * 14; h.rot = -Math.Sin(t * 6) * 14; } else { Action<Pup> q = p => { p.fLx = -14 + Math.Sin(t * 3) * 7; p.fRx = 12 + Math.Cos(t * 3) * 7; p.fLy = 3; p.fRy = 1; p.eye = Eye.Happy; p.mouth = Mouth.Open; }; w.Do(1, q); h.Do(1, q); } }
            if (held) { w.hRx = 40; w.hRy = -124; w.hLx = -44; w.hLy = -70; h.hRx = 40; h.hRy = -124; h.hLx = -44; h.hLy = -70; }
            h.Do(t, 36, 43.2, p => { p.dir = 1; p.hRx = 92; p.hRy = -116; p.hLx = -40; p.hLy = -124; p.lean = 12; p.look = 1; p.eye = Eye.Wide; p.mouth = Mouth.Flat; }); w.Do(t, 40.8, 43.4, p => { p.eye = Eye.Closed; p.mouth = Mouth.Oh; p.headRot = -12; });
            const double WS = 1.35; if (t >= 47 && t < 61.4) { double b = wy - 116 * WS + 20; w.x = wx + 6; h.x = wx + 92; w.y = h.y = b + 14; w.rot = h.rot = 0; w.dir = -1; h.dir = -1; w.shadow = h.shadow = 0; w.Dangle(); h.Dangle(); w.fLy = h.fLy = 6; w.fRy = h.fRy = 4; if (t < 49) { w.eye = h.eye = Eye.Wide; w.mouth = h.mouth = Mouth.Oh; } else if (t < 53) { w.Laugh(); h.Laugh(); } else { w.headRot = -7; w.eye = Eye.Happy; h.headRot = 6; h.eye = Eye.Happy; } }
            if (t >= 61.4) { double a = M.P(t, 61.4, 62.4), b = M.P(t, 62.2, 63.2); w.shadow = h.shadow = 1; w.groundY = h.groundY = GY; w.rot = h.rot = 0; if (t < 63.4) { w.x = M.L(906, 500, a); w.y = M.L(290, GY, a) - Math.Sin(a * 3.14) * 130; h.x = M.L(992, 590, b); h.y = M.L(290, GY, b) - Math.Sin(b * 3.14) * 130; w.dir = h.dir = -1; w.Do(1 - M.S(a), p => p.Up()); } else { w.Go(t, 67.6, 500, 73, 70); h.Go(t, 67.6, 590, 73.4, 180); if (t < 67.6 || t > 73.4) { w.dir = t < 67.6 ? 1 : -1; h.dir = t < 67.6 ? 1 : -1; } w.Do(t, 63.6, 67.4, p => p.Wave()); h.Do(t, 63.8, 67.4, p => p.Wave()); w.Do(t, 73.6, 90, p => { p.dir = 1; p.Hug(); p.x += 14; }); h.Do(t, 73.8, 90, p => { p.Hug(); p.x -= 14; }); } }
            f.legs = t > 58 ? 7 : 6; f.wind = M.In(t, 17.4, 34, 1.5) * .6;
            f.Mid(g => { if (t > 45 && t < 75) Pr.Whale(g, wx, wy, WS, -1, t, t > 50 && t < 60 ? .8 + .2 * Math.Sin(t * 8) : 0, t > 49); });
            f.Main(g =>
            {
                double dx = sky ? gx : 40, dy = sky ? GY + gy : GY; double puff = t < 42.8 ? 1 : 1 - M.S(t, 42.8, 43.2); if (t < 43.6) using (g.At(dx, dy, sky ? sway * .7 : 0)) Pr.Dandelion(g, 0, sky ? -20 : 0, 318 * gr + 14, 14 + 88 * gr, 0, puff);
                if (t > 42.8 && t < 49) for (int i = 0; i < 26; i++) { double u = t - 42.8, a = i * .2417; Pr.Seed(g, 1450 + Math.Cos(a) * (90 + u * M.R(i, 60, 150)), -650 + Math.Sin(a) * (90 + u * 50) + u * u * 14, .9, Math.Sin(t * 2 + i) * 24, 1 - M.S(u, 4.6, 6)); }
                w.Draw(g); h.Draw(g); if (t < 9) { Point c = w.HandR; double tl = M.In(t, 2.4, 8.4, .4) * 26; Pr.WateringCan(g, c.X + 20, c.Y + 14, tl, t > 2.8 && t < 8.2 ? 1 : 0, t); }
                if (t > 42.6 && t < 44) g.Txt("tchim!", 1360, -560, 46, 0xFFFFFF, INK, 11, 1 - M.S(t, 43.4, 44)); if (t > 50) Pr.Hearts(g, wx - 80, wy - 260, M.Mod(t - 50, 5), 6, 4, 50); Pr.Hearts(g, 120, 10, t - 74.4, 9, 7);
            });
            f.Front(g => { if (t > 46.8 && t < 48.4) for (int i = 0; i < 9; i++) f.w.Puff(g, i, 1450 + (i - 4) * 90 * M.S(t, 46.8, 48), 380 - M.Hop(t, 46.8, 48.4) * (60 + i % 3 * 30), .5, f.tod, 0, 1 - M.S(t, 47.8, 48.4)); });
            Card(f, "O dente-de-leão");
            f.Cap(7, 12, "Dessa vez o plano era da Wis."); f.Cap(25, 31, "E era um plano bom."); f.Cap(37, 42.4, "Faltou um dedo."); f.Cap(50, 58.4, "Quando dá tudo errado, às vezes o céu manda uma baleia."); f.Cap(74, 83, "As sementes que caíram pelo caminho ficaram morando aqui.");
        }

        // ================================================================== Noite 8
        static void SemLua(Frame f)
        {
            double t = f.t; CapNum = 8; f.moon.alpha = 0; f.dark = M.K(t, 0, .78, 41, .78, 56, .2, 88, .2); f.sea = true;
            f.Cam(0, -330, 0, 1.05, 7, -330, 0, 1.05, 11, -120, 10, 1, 20, -560, 40, 1.45, 40, -560, 40, 1.45, 44, -330, 10, 1.25, 48, -120, 20, 1.2, 52, 170, 20, 1.2, 56, 400, 20, 1.2, 60, 0, 0, 1, 63, 0, 0, 1, 67, -560, 40, 1.4, 88, -540, 40, 1.35);
            Pup w = f.Wis(), h = Put(f.Thi(), -752, -1); h.y = 224; h.groundY = 230; h.Dangle(); h.fLx = 22; h.mouth = Mouth.Sad; h.headRot = 10; h.look = .6; h.lookY = 1; h.hLx = -16; h.hLy = -44; h.hRx = 20; h.hRy = -46;
            w.Go(t, 8, 398, 20, -668); w.y = t < 9.4 ? M.K(t, 8, 216, 9.4, GY) : (w.x < -620 ? 230 : GY); w.dir = -1; w.alpha = M.S(t, 7.6, 8.2); w.Do(t, 7, 20.4, p => { p.hRx = 46; p.hRy = -82; }); w.Do(t, 20.6, 41.4, p => { p.Dangle(); p.y = 224; p.fLx = 20; p.look = .9; p.shadow = 0; }, .5); h.Do(t, 21, 27.6, p => { p.dir = 1; p.look = .8; p.lookY = -.2; }); if (t > 21) { h.dir = 1; w.dir = -1; }
            w.Do(t, 29.4, 36, p => { p.hRx = 46; p.hRy = -66; p.headRot = 6; }); h.Do(t, 36, 62, p => { p.mouth = Mouth.Smile; p.headRot = 0; p.lookY = -.3; }); w.Do(t, 36.6, 58, p => { p.dir = 1; p.hRx = 56; p.hRy = -100; p.look = 1; p.mouth = Mouth.Open; }); h.Do(t, 44, 62, p => { p.eye = Eye.Wide; p.mouth = Mouth.Open; });
            bool stand = t > 60; if (stand) { h.legsFront = w.legsFront = false; Pup h2 = Put(f.Thi(), -758, 1), w2 = Put(f.Wis(), -676, -1); h2.y = 230; w2.y = 230; h2.Hug(); w2.Hug(); h = h2; w = w2; }
            if (t > 71) { h.eye = w.eye = Eye.Happy; }
            f.legs = t > 71.6 ? 8 : 7; f.showStarPet = true; double[] at = { 43.6, 47, 50, 51.8, 54.4, 57 }, gx = { World.Bough[0], -316, 196, 262, 600, -560 }, gy = { World.Bough[1], 160, 120, 20, 90, 160 }; double wx = w.HandR.X, wy = w.HandR.Y; double lx = t < 20.8 ? wx - 2 : -712, ly = t < 20.8 ? wy : 184; bool lan = t > 7.8 && t < 71.6;
            f.Mid(g => { if (lan) { g.Glow(lx, ly + 24, 330 + Math.Sin(t * 8) * 5, 0xFFB95E, .55 * M.S(t, 7.8, 9)); } for (int i = 0; i < 6; i++) if (t > at[i]) { g.Glow(gx[i], gy[i], 200, i % 2 == 0 ? 0xFFD36Bu : 0xFF9DB2u, .5 * M.S(t, at[i], at[i] + 1.2)); Pr.Sparkle(g, gx[i], gy[i], (t - at[i]) * .8, 1.7); } });
            f.Main(g =>
            {
                double sr = g.mr, sg = g.mg, sb = g.mb; double dw = Math.Abs(w.x - lx), dh = Math.Abs(h.x - lx), off = t < 20 ? 0 : .7, lw = lan ? M.Cl(1 - dw / 320) : off, lh = lan ? M.Cl(1 - dh / 320) : off;
                g.Ambient(M.L(sr, 1, lh), M.L(sg, .88, lh), M.L(sb, .70, lh)); h.Draw(g); g.Ambient(M.L(sr, 1, lw), M.L(sg, .88, lw), M.L(sb, .70, lw)); w.Draw(g); g.Ambient(1, 1, 1); if (lan) Pr.Lantern(g, lx, ly, .9, true, t < 20.8 ? Math.Sin(t * 5) * 6 : 0); g.Ambient(sr, sg, sb);
                Pr.Sparkle(g, -600, 110, t - 71.6, 1.6); Pr.Hearts(g, -700, 20, t - 62.6, 9, 3);
            });
            Card(f, "A noite sem Lua");
            f.Cap(7, 12.6, "Na oitava noite, a Lua não apareceu."); f.Cap(22.6, 28.4, "— E se eu nunca conseguir te dar a Lua?"); f.Cap(29.4, 35, "— Thiago, toda noite você me dá uma coisa nova."); f.Cap(35.4, 41, "— Você é que não reparou. Olha."); f.Cap(43.4, 47, "Uma estrela com soluço."); f.Cap(47.4, 52.6, "Uma rede, um girassol, um balão…"); f.Cap(53, 58.4, "…e uma escada que dá flor."); f.Cap(63, 70, "Naquela noite, a Lua não fez falta."); f.Cap(73, 86.4, "A lanterna ficou acesa no cais, caso a Lua precisasse achar o caminho.");
        }

        // ================================================================== Noite 9
        static void Cachecol(Frame f)
        {
            double t = f.t; CapNum = 9; Moon m = f.moon; f.legs = 8; m.scarf = M.S(t, 57, 59.4); m.chill = 1 - M.S(t, 58.4, 61.5); double s1 = M.In(t, 12.6, 13.8, .12), s2 = M.In(t, 16, 17.2, .12), sn = Math.Max(s1, s2);
            m.x = M.K(t, 2, -980, 9.5, 150); m.y = M.K(t, 2, 60, 9.5, -250); m.r = 128; m.rot = -35 - sn * 16; m.look = -.6; m.lookY = .9; m.eye = sn > .3 ? Eye.Closed : (t > 60 ? Eye.Happy : (t > 45 ? Eye.Open : Eye.Look)); m.mouth = sn > .3 ? Mouth.Oh : (t < 57 ? Mouth.Sad : Mouth.Open); if (t > 66) { m.mouth = Mouth.Smile; m.eye = Eye.Open; } m.blush = M.S(t, 58, 61);
            f.Cam(0, -60, 0, 1, 17, 0, 0, 1, 25, -50, 60, 1.4, 43, -50, 60, 1.4, 48, 20, -40, 1.05, 70, 20, -40, 1.05, 84, 20, -60, 1); f.cx += Math.Sin(t * 65) * 7 * sn; f.wind = sn;
            Pup w = Put(f.Wis(), -110, 1), h = Put(f.Thi(), 40, 1); w.Do(sn, p => { p.lean = -12; p.eye = Eye.Closed; p.hatRot = -22; p.braid = -50; p.hRx = 30; p.hRy = -100; }); h.Do(sn, p => { p.lean = -12; p.eye = Eye.Closed; p.hatRot = -22; p.hRx = 34; p.hRy = -100; }); w.Do(t, 5, 12.4, p => { p.lookY = -1; p.look = .8; p.mouth = Mouth.Oh; }); h.Do(t, 5, 12.4, p => { p.lookY = -1; p.look = .8; p.mouth = Mouth.Oh; }); h.Do(t, 18, 23.6, p => { p.dir = -1; }); w.Do(t, 18, 23.4, p => { p.hRx = 34; p.hRy = -92; p.mouth = Mouth.Open; });
            double kn = M.S(t, 24.4, 43.4); w.Do(t, 24, 46, p => { p.Sit(); p.hRx = 26 + Math.Sin(t * 16) * 5; p.hRy = -56 + Math.Cos(t * 16) * 4; p.hLx = 6 - Math.Sin(t * 16) * 5; p.hLy = -54 - Math.Cos(t * 16) * 4; p.lookY = 1; p.look = .3; }, .4); h.Do(t, 24, 46, p => { p.dir = -1; p.Sit(); p.x = 96; p.hLx = 16; p.hLy = -54; p.hRx = 46; p.hRy = -54; p.look = .7; p.lookY = .4; if (t > 34) { p.eye = Eye.Closed; p.headRot = 10 + Math.Sin(t * 1.5) * 4; } }, .4);
            w.Do(t, 47, 57, p => { p.lookY = -1; p.look = 1; p.mouth = Mouth.Open; }); h.Do(t, 47, 57, p => { p.dir = 1; p.lookY = -1; p.look = 1; p.mouth = Mouth.Open; }); w.Do(t, 58.4, 62, p => p.Cheer()); h.Do(t, 58.4, 62, p => p.Cheer()); if (t > 62) { w.x = M.K(t, 62, -110, 64, -46); h.x = M.K(t, 62, 40, 64, 34); h.dir = -1; w.Do(t, 63.6, 90, p => { p.Hug(); }); h.Do(t, 63.6, 90, p => { p.Hug(); }); }
            double up = M.S(t, 47, 56.4); f.showStarPet = t < 45.4 || t > 63; double sx = M.K(t, 45.4, World.Bough[0], 47, -60, 56.4, m.x + 10, 59.4, m.x + 60, 63, World.Bough[0]), sy = M.K(t, 45.4, World.Bough[1], 47, 180, 56.4, m.y + 150, 59.4, m.y + 40, 63, World.Bough[1]);
            f.Mid(g => { if (t > 62) { g.Glow(-6, 170, 260, 0xFFF0B8, .5 * M.S(t, 62, 65)); bool r = g.Raw; g.Raw = true; g.Poly(new double[] { m.x - 60, m.y + 120, m.x + 40, m.y + 120, 150, GY + 10, -160, GY + 10 }, true, false, 0xFFF0B8, N, 0, .13 * M.S(t, 62, 65)); g.Raw = r; } });
            f.Main(g =>
            {
                if (t > 24.4 && t < 57.6)
                {   // o cachecol cresce em ziguezague no chão e depois sobe
                    int n = 34; double[] q = new double[n * 2]; double len = kn * 1.0; for (int i = 0; i < n; i++) { double u = i / (n - 1.0) * len; double zx = -96 - 190 * (.5 - .5 * Math.Cos(u * 9.4)), zy = GY - 6 + u * 26 - Math.Abs(Math.Sin(u * 9.4)) * 3; double v = i / (n - 1.0); double ex = M.L(-150, sx, v) + Math.Sin(v * 7 + t * 2) * 26 * (1 - v), ey = M.L(GY + 4, sy, v); double k = M.S(up * 3); q[i * 2] = M.L(zx, ex, k); q[i * 2 + 1] = M.L(zy, ey, k); }
                    if (kn > .02) Pr.ScarfStrip(g, q, 22 * (1 - .0 * up));
                }
                w.Draw(g); h.Draw(g);
                if (t > 24.4 && t < 45) { Point a = w.HandR, b = w.HandL; g.Line(a.X - 4, a.Y + 6, a.X + 12, a.Y - 40, INK, 5); g.Line(b.X + 4, b.Y + 6, b.X - 10, b.Y - 40, INK, 5); g.Line(a.X - 4, a.Y + 6, a.X + 12, a.Y - 40, 0xF27C93, 2.2); g.Line(b.X + 4, b.Y + 6, b.X - 10, b.Y - 40, 0xF27C93, 2.2); Point c = h.HandR, d = h.HandL; double yx = (c.X + d.X) / 2, yy = Math.Min(c.Y, d.Y) - 14; g.Quad(a.X, a.Y - 20, (a.X + yx) / 2, a.Y + 50, yx, yy, 0xFBDC72, 3.4); Pr.Yarn(g, yx, yy - 4, 1.1 - .55 * kn, t * 160); if (t > 35) for (int i = 0; i < 3; i++) { double u = M.Mod(t * .4 + i / 3.0, 1); g.Txt("z", h.Top.X + 24 + u * 34, h.Top.Y + 70 - u * 60, 18 + u * 16, 0xFFFFFF, INK, 5, Math.Sin(u * 3.14)); } }
                if (t >= 45.4 && t <= 63) { Pr.StarPet(g, sx, sy, 21, t, t < 56.4 ? Eye.Wide : Eye.Happy, 1, Mouth.Smile); for (int i = 1; i < 7; i++) g.Spark(sx - i * 9, sy + i * 14, 8 - i, 0xFFE58A, 1 - i / 7.0); } Pr.Sparkle(g, m.x + 30, m.y + 80, (t - 57.4) * .8, 2.4); Pr.Hearts(g, m.x + 90, m.y - 60, t - 60, 8, 12, 80); Pr.Hearts(g, -6, 20, t - 65, 8, 5);
                foreach (double k in new[] { 12.6, 16.0 }) if (t > k && t < k + 1.4) g.Txt("ATCHIM!", m.x + 260, m.y + 30, 70 * M.Pop(t, k, .25) + .1, 0xFFFFFF, INK, 15, 1 - M.S(t, k + .9, k + 1.4), 0, -6);
                Pr.Bubble(g, -190, -66, M.Pop2(t, 19.4, 23.6), "la+lua", t, -1);
            });
            Card(f, "O cachecol");
            f.Cap(5, 11.4, "Ela achou o caminho. Voltou tremendo, pálida e resfriada."); f.Cap(18, 24.4, "Era a chance perfeita de pegar a Lua. Ninguém nem pensou nisso."); f.Cap(28, 35, "A Wis tricotou. O Thiago segurou o novelo, que é a parte difícil."); f.Cap(61, 68, "Foi a primeira vez que alguém deu alguma coisa para a Lua."); f.Cap(70, 82.6, "Ela ficou pensando nisso até de manhã.");
        }

        // ================================================================== Noite 10
        static void ALuaDesce(Frame f)
        {
            double t = f.t; CapNum = 10; Moon m = f.moon; f.legs = 9; m.scarf = 1; f.snail = double.NaN;
            m.x = M.K(t, 9, 250, 18, 90); m.y = M.K(t, 9, -322, 18, -52, 29.5, -52, 45, -1080); m.r = M.K(t, 9, 112, 18, 230); m.eye = t < 8 ? Eye.Closed : (t < 18 ? Eye.Open : (t > 19 && t < 23 ? (M.Mod(t, 2) < 1 ? Eye.Happy : Eye.Open) : (t < 30 ? Eye.Look : Eye.Happy))); m.look = -.8; m.lookY = .2; m.mouth = t > 18 && t < 32 ? Mouth.Open : Mouth.Smile; m.blush = 1; m.glow = M.K(t, 9, 1, 18, .62);
            f.Cam(0, 0, 0, 1.1, 9, 0, 0, 1.1, 17, -40, -10, 1.05, 29, -20, -10, 1.05, 37, 90, -760, 1.02, 39, 100, -1190, 1.9, 45, 100, -1260, 1.9, 51, 60, -500, .44, 68.5, 60, -500, .44, 72, 150, -990, 1.28, 90, 150, -990, 1.28, 97, 110, -1110, .68, 118, 110, -1110, .68);
            Pup w = Put(f.Wis(), -96, 1), h = Put(f.Thi(), 14, 1); w.Do(1 - M.S(t, 9.4, 10.2), p => p.SitBack()); h.Do(1 - M.S(t, 9.8, 10.6), p => p.SitBack()); w.Do(t, 3, 9.4, p => p.headRot = 8); h.Do(t, 3, 9.4, p => p.headRot = -8);
            if (t > 10) { h.Go(t, 11, 14, 14, -290); w.Go(t, 11, -96, 14, -196); if (t > 14) { w.dir = h.dir = 1; } w.Do(t, 12, 18.6, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.lookY = -.4; p.dir = 1; }); h.Do(t, 12, 18.6, p => { p.eye = Eye.Wide; p.mouth = Mouth.Oh; p.lookY = -.4; p.dir = 1; }); h.Do(t, 20.4, 24, p => { p.look = 1; p.eye = Eye.Happy; p.mouth = Mouth.Open; }); w.Do(t, 19.4, 24, p => { p.Cheer(); }); }
            // sobem na Lua
            double bob = Math.Sin(f.T * .6) * 4; double qx = m.x + .344 * m.r, qy = m.y + .56 * m.r + bob; double a = M.P(t, 25, 26.2), b = M.P(t, 26.4, 27.8); double ss = .70;
            if (a > 0) { w.groundY = GY; double ex = qx - 36, ey = qy + 26; w.x = M.L(-196, ex, a); w.y = M.L(GY, ey, a) - Math.Sin(a * 3.14) * 210 * (a < 1 ? 1 : 0); w.s = M.L(.94, ss, a); w.shadow = 1 - a; if (a < 1) w.Up(); else { w.Dangle(); w.fLy = 12; w.fRy = 8; w.dir = 1; } }
            if (b > 0) { h.groundY = GY; double ex = qx + 44, ey = qy + 18; h.x = M.L(-290, ex, b); h.y = M.L(GY, ey, b) - Math.Sin(b * 3.14) * 230 * (b < 1 ? 1 : 0); h.s = M.L(.94, ss, b); h.shadow = 1 - b; if (b < 1) h.Up(); else { h.Dangle(); h.fLy = 12; h.fRy = 10; h.dir = 1; } }
            if (t > 28) { w.Do(t, 28.4, 37, p => { p.eye = Eye.Happy; p.mouth = Mouth.Open; }); h.Do(t, 28.4, 37, p => { p.eye = Eye.Happy; p.mouth = Mouth.Open; }); w.Do(t, 38, 45.6, p => { p.eye = Eye.Wide; p.lookY = -1; p.mouth = Mouth.Oh; p.dir = -1; }); h.Do(t, 38, 45.6, p => { p.dir = -1; p.eye = Eye.Wide; p.lookY = -1; p.mouth = Mouth.Oh; }); w.Do(t, 46, 70, p => { p.lookY = 1.2; p.headRot = 8; p.dir = 1; }); h.Do(t, 46, 70, p => { p.lookY = 1.2; p.headRot = 8; p.dir = 1; });
                h.Do(t, 70.6, 77, p => { p.dir = -1; p.hRx = 44; p.hRy = -80; p.mouth = Mouth.Open; p.look = .8; }); w.Do(t, 71, 77, p => { p.dir = 1; p.look = .9; p.eye = Eye.Happy; }); w.Do(t, 77.6, 85, p => { p.dir = 1; p.look = .9; p.mouth = Mouth.Open; p.hRx = 30; p.hRy = -70; }); h.Do(t, 77, 85, p => { p.dir = -1; p.look = .9; }); w.Do(t, 85.6, 130, p => { p.dir = 1; p.Dangle(); p.hRx = 40; p.hRy = -62; p.headRot = 12; p.lean = 5; p.eye = Eye.Happy; p.fLy = 12; p.fRy = 8; }, .6); h.Do(t, 85.6, 130, p => { p.dir = -1; p.Dangle(); p.hRx = 40; p.hRy = -62; p.headRot = 12; p.lean = 5; p.eye = Eye.Happy; p.fLy = 12; p.fRy = 8; }, .6); }
            f.Back(g => Pr.Constel(g, Pr.WT, 110, -1545, 1.8, M.S(t, 92, 101), f.T));
            f.Main(g =>
            {
                w.Draw(g); h.Draw(g);
                if (t > 29) { double tx = m.x + .07 * m.r, ty = m.y - 1.0 * m.r + bob + 3; double sip = M.In(t, 41.4, 43.4, .3); Pr.Snail(g, tx + 4, ty, -4 - sip * 6, .72, t, true, 1); if (t > 39 && t < 46) Pr.Sparkle(g, tx, ty - 40, (t - 39.4) * .7, 1.3); }
                Pr.Hearts(g, qx, qy - 150, t - 86, 12, 5, 70);
            });
            f.Mid(g => { if (t > 46 && t < 71) { double k = M.In(t, 50, 70.6, 1.2); double[] at = { 54.4, 56.2, 58, 60, 62 }, gx = { 600, 262, World.Bough[0], 196, -316 }, gy = { 80, 10, World.Bough[1], 120, 160 }; g.Glow(0, 120, 900, 0xFFD36B, .22 * k); for (int i = 0; i < 5; i++) if (t > at[i]) { g.Glow(gx[i], gy[i], 240, i % 2 == 0 ? 0xFFD36Bu : 0xFF9DB2u, .65 * k * M.S(t, at[i], at[i] + .8)); Pr.Sparkle(g, gx[i], gy[i], (t - at[i]) * .7, 3); } } });
            f.Over(g => { double k = M.In(t, 103.5, 117, 1); g.Txt("Fim", 0, 345 + (1 - M.S(t, 103.5, 105)) * 14, 92, 0xFFFFFF, 0x1A1440, 15, k, 2); g.Txt("(por hoje)", 0, 436, 34, 0xFFE9A8, 0x1A1440, 9, M.In(t, 106, 117, .8), 1); });
            Card(f, "A Lua desce");
            f.Cap(5, 10, "Na décima noite, o Thiago não tinha plano nenhum."); f.Cap(11.6, 17.4, "Então foi a Lua que veio."); f.Cap(19, 24.6, "Convite de Lua não precisa de legenda."); f.Cap(38.6, 45.4, "O caracol saiu de casa na primeira noite. Chegou antes."); f.Cap(47, 53, "Lá de cima dava para ver a ilha inteira."); f.Cap(53.6, 61, "A escada que caiu. O balão que sobrou. A estrela com soluço."); f.Cap(62, 69, "Tudo o que deu errado tinha virado casa."); f.Cap(71, 76.6, "— Pronto, Wis. Eu te dei a Lua."); f.Cap(77.6, 85, "— É linda. Agora vamos para casa? Deixei a luz acesa.");
        }

        // ================================================================== Epílogo
        static readonly string[] AlbumImg = { "01", "03", "19", "10", "17", "23", "21", "20", "05" };
        static readonly string[] AlbumTxt = { "Nós dois.", "Atrasados para o plano.", "Plano número dois.", "Ela já sabia.", "A do soluço.", "Faltou um dedo.", "A noite sem Lua.", "A vista.", "Casa." };
        static readonly System.Collections.Generic.Dictionary<string, System.Windows.Media.Imaging.BitmapSource> pics = new System.Collections.Generic.Dictionary<string, System.Windows.Media.Imaging.BitmapSource>();
        static System.Windows.Media.Imaging.BitmapSource Pic(string id)
        {
            System.Windows.Media.Imaging.BitmapSource b; if (pics.TryGetValue(id, out b)) return b;
            using (System.IO.Stream s = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(id + ".jpg")) { if (s != null) { System.Windows.Media.Imaging.BitmapImage i = new System.Windows.Media.Imaging.BitmapImage(); i.BeginInit(); i.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad; i.StreamSource = s; i.EndInit(); i.Freeze(); b = i; } }
            pics[id] = b; return b;
        }
        static void Album(Frame f)
        {
            double t = f.t; f.tod = M.K(t, 0, 3, 48, 3, 60, 4); f.legs = 10; f.snail = double.NaN; f.moon.x = 720; f.moon.y = M.K(t, 48, -360, 62, 700); f.moon.eye = t < 6 ? Eye.Open : Eye.Closed; f.Cam(0, 0, 640, 1, 46, 0, 640, 1, 54, 0, 0, 1); f.cy -= 1240 * (1 - M.S(t, 46, 54)); f.moon.y += f.cy * (t < 46 ? 1 : M.S(t, 54, 46));
            double[] px = { -640, -330, 330, 640, -500, -170, 170, 500, 0 }, py = { -210, -250, -240, -200, 150, 110, 120, 160, -60 }, pr = { -7, 4, -4, 6, 5, -5, 4, -6, 0 };
            f.Over(g =>
            {
                double leave = M.S(t, 46, 50); g.Txt("O álbum", 0, -420, 58, 0xFFFFFF, 0x1A1440, 13, M.In(t, 1.6, 45, .8), 2);
                for (int i = 0; i < 9; i++)
                {
                    double t0 = 3 + i * 4.2; if (t < t0) continue; double q = M.S(t, t0, t0 + .9), big = M.In(t, t0 + .1, t0 + (i == 8 ? 7 : 3.9), .6); double x = M.L(px[i], 0, big * .92), y = M.L(py[i], -40, big * .92) - (1 - q) * 800 - leave * (900 + i * 60), s = M.L(i == 8 ? 1.0 : .82, 1.55, big), r = M.L(pr[i], pr[i] * .2, big) + (1 - q) * 24;
                    using (g.At(x, y, r, s)) { g.Rect(-140, -138, 288, 304, 0x10102A, N, 0, 6, .28); g.Rect(-145, -146, 290, 304, 0xFFFDF8, 0xD9CFE2, 1.6, 5); System.Windows.Media.Imaging.BitmapSource b = Pic(AlbumImg[i]); if (b != null) g.dc.DrawImage(b, new Rect(-129, -130, 258, 234)); g.Txt(AlbumTxt[i], 0, 130, 21, 0x3A2A52, N, 0, 1, 0); }
                }
                double d = M.In(t, 66.5, 79, 1); g.Txt("Para a Wis, com amor.", 0, -426, 66, 0xFFFFFF, 0x241A45, 14, d, 2); g.Txt("Thiago", 0, -330, 48, 0xFFF0B8, 0x241A45, 11, M.In(t, 68, 79, 1), 2);
            });
            // de volta à ilha, de manhã: a semente vira outra ilhota no horizonte
            Pup w = Put(f.Wis(), -60, 1), h = Put(f.Thi(), 56, -1); w.Do(t, 48, 64, p => { p.eye = Eye.Closed; }); w.dir = 1; w.Do(t, 57, 66, p => { p.hRx = 54; p.hRy = -112; p.look = .4; p.lookY = -1.3; p.headRot = -8; p.mouth = Mouth.Open; p.eye = Eye.Open; }); h.Do(t, 57.6, 66, p => { p.look = .4; p.lookY = -1.3; p.headRot = -8; p.eye = Eye.Wide; p.mouth = Mouth.Open; }); w.Do(t, 66.6, 90, p => { p.dir = 1; p.Hug(); p.x = -34; }); h.Do(t, 66.6, 90, p => { p.dir = -1; p.Hug(); p.x = 36; });
            f.Back(g => { if (t > 54) { double k = M.Pop(t, 58, 1.4); g.Glow(0, -130, 200, 0xFFF0B8, .6 * M.In(t, 55, 61, 1)); if (k > 0) f.w.MiniIsle(g, 0, -120 + Math.Sin(t * .6) * 5, .27 * k, f.tod, 1, .25); Pr.Sparkle(g, 0, -120, (t - 58) * .7, 2.6); } });
            f.Main(g => { if (t > 45) { w.Draw(g); h.Draw(g); Pr.Hearts(g, 0, 20, t - 67.4, 12, 4); } });
            f.Cap(52, 57.6, "Antes de subir, a Lua deixou uma semente."); f.Cap(58.4, 66, "De manhã havia mais uma ilhota no céu. E os dois começaram tudo de novo.");
        }
    }
}

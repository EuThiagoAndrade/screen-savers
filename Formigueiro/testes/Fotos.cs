// Fotografa a colônia em momentos salvos, sem abrir janela.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Formigueiro
{
    static partial class Simulador
    {
        static Ceu Quando(string s) { DateTime t = DateTime.ParseExact(s, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture); return Ceu.Em(t.AddHours(4), -15.6, -56.1); }
        /// <summary>foto saída.png amostra "data hora" c|s zoom x y [w h] [passos]: c é o corte (x e y em células), s é a superfície (x e z em células).</summary>
        static void Fotografar(string[] a)
        {
            CultureInfo ci = CultureInfo.InvariantCulture; string saida = a[1], amostra = a[2]; Ceu ceu = Quando(a[3]); string onde = a[4]; bool corte = onde == "c" || onde == "r"; float zoom = float.Parse(a[5], ci), x = float.Parse(a[6], ci), y = float.Parse(a[7], ci); int w = a.Length > 8 ? int.Parse(a[8]) : 1920, h = a.Length > 9 ? int.Parse(a[9]) : 1080, passos = a.Length > 10 ? int.Parse(a[10]) : 0; bool eco = a.Length > 11 && a[11] == "eco";
            string pula = Environment.GetEnvironmentVariable("PULA"); Stopwatch s = Stopwatch.StartNew(); Colonia c = Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), amostra); DateTime quando = DateTime.ParseExact(a[3], "yyyy-MM-dd HH:mm", ci); for (int i = 0; i < passos; i++) c.Passo(quando, 1, false); string tempos = "colônia " + s.ElapsedMilliseconds;
            using (Gpu g = new Gpu(IntPtr.Zero, w, h, false)) using (Pintor p = new Pintor(g, w, h, eco)) using (Oficina of = new Oficina(Oficina.Linhas))
            {
                tempos += ", pintor " + s.ElapsedMilliseconds; Cascalho casc = new Cascalho(p); Palco pal = new Palco(p, of, casc, c); if (onde == "r" || onde == "rf") { x += c.rainha.x; y += c.rainha.y; corte = c.rainha.lugar == 0; } if (onde == "p" && c.eco.praga >= 0) { corte = true; Camara m = c.mundo.camaras[c.eco.praga]; x += m.cx; y += m.cy; c.doenca[c.eco.praga] = 1; } if (onde == "a") { x += c.aranha.x; y += c.aranha.z; } if (onde == "v") foreach (Alado v in c.alados) if (v.lugar == 1) { x += v.x; y += v.y; break; } if (Environment.GetEnvironmentVariable("MAIS") != null) Console.WriteLine("  rainha " + c.rainha.lugar + " " + c.rainha.x.ToString(ci) + "," + c.rainha.y.ToString(ci) + "; aranha " + c.aranha.ativa + " " + c.aranha.x.ToString(ci) + "," + c.aranha.z.ToString(ci) + "; alados " + c.alados.Count + "; dia " + c.DiaAgora.ToString("0.0", ci)); Plano q = Cenario(c, pal, corte, zoom, x, y); tempos += ", palco " + s.ElapsedMilliseconds; pal.Preparar(q, true); of.Terminar(); tempos += ", terreno " + s.ElapsedMilliseconds;
                for (int i = 0; i < 24; i++) { c.Passo(quando, 1, false); Olhar o = pal.Montar(q, ceu, .1f, 1); of.Terminar(); if (i > 21) p.Quadro(o); else p.Descartar(o); } Olhar f = pal.Montar(q, ceu, .016f, 1); p.Quadro(f); p.Mostrar(false, 1, 0, 1, 0, 1, 0, 0); p.Gravar(saida); tempos += ", imagem " + s.ElapsedMilliseconds; long tri = p.triangulos;
                p.Esperar(); if (pula != null) Pintor.Pula = int.Parse(pula); Stopwatch t = Stopwatch.StartNew(); double cpu = 0; int N = Environment.GetEnvironmentVariable("QUADROS") != null ? int.Parse(Environment.GetEnvironmentVariable("QUADROS")) : 60; for (int i = 0; i < N / 2 && N > 60; i++) { Olhar o = pal.Montar(q, ceu, 1 / 60f, 0); p.Quadro(o); p.Mostrar(false, 1, 0, 1, 0, 1, 0, 0); } p.Esperar(); t.Restart(); for (int i = 0; i < N; i++) { Stopwatch u = Stopwatch.StartNew(); if (i % 6 == 0) c.Passo(quando, 1, false); Olhar o = pal.Montar(q, ceu, 1 / 60f, i % 6 / 6f); of.Entregar(4); p.Quadro(o); p.Mostrar(false, 1, 0, 1, 0, 1, 0, 0); cpu += u.Elapsed.TotalMilliseconds; } p.Esperar();
                if (Environment.GetEnvironmentVariable("MAIS") != null) { string z = "  fungo:"; for (int i = 0; i < c.eco.jardins; i++) z += " " + c.Nivel(i).ToString("0.00", ci); Console.WriteLine(z + "; doente " + c.eco.praga + " " + (c.eco.praga >= 0 ? c.doenca[c.eco.praga] : 0).ToString("0.0", ci) + " em " + (c.eco.praga >= 0 ? c.mundo.camaras[c.eco.praga].cx + "," + c.mundo.camaras[c.eco.praga].cy : "") + "; crias " + c.eco.Crias + "; gente " + c.Populacao); Console.WriteLine(""); } Console.WriteLine(Path.GetFileName(saida) + ": " + tempos + " ms; quadro " + (t.Elapsed.TotalMilliseconds / N).ToString("0.0", ci) + " ms (processador " + (cpu / N).ToString("0.0", ci) + "), " + tri / 1000 + " mil triângulos, formigas " + pal.quantasPerto + "/" + pal.quantasMedias + "/" + pal.quantasLonge + ", " + (GC.GetTotalMemory(false) >> 20) + " MB");
            }
        }
        /// <summary>perfil amostra "data hora" c|s zoom x y máscaras...: quanto custa o quadro com cada parte desligada, sem recarregar nada.</summary>
        static void Perfil(string[] a)
        {
            CultureInfo ci = CultureInfo.InvariantCulture; Ceu ceu = Quando(a[2]); DateTime quando = DateTime.ParseExact(a[2], "yyyy-MM-dd HH:mm", ci); bool corte = a[3] == "c"; Colonia c = Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[1]); string tam = Environment.GetEnvironmentVariable("PERFIL") ?? "1920x1080"; bool eco = tam.EndsWith("e"); int w = int.Parse(tam.TrimEnd('e').Split('x')[0]), h = int.Parse(tam.TrimEnd('e').Split('x')[1]), voltas = eco ? 30 : 100, livres = eco ? 5 : 20;
            using (Gpu g = new Gpu(IntPtr.Zero, w, h, false)) using (Pintor p = new Pintor(g, w, h, eco)) using (Oficina of = new Oficina(Oficina.Linhas))
            {
                Cascalho casc = new Cascalho(p); Palco pal = new Palco(p, of, casc, c); Plano q = Cenario(c, pal, corte, float.Parse(a[4], ci), float.Parse(a[5], ci), float.Parse(a[6], ci)); pal.Preparar(q, true); of.Terminar(); for (int i = 0; i < 24; i++) { c.Passo(quando, 1, false); Olhar o = pal.Montar(q, ceu, .1f, 1); of.Terminar(); p.Descartar(o); } Array.Clear(Palco.Relogios, 0, 12);
                string r = a[1] + " " + string.Join(" ", a, 3, 4) + ":"; for (int m = 7; m < a.Length; m++) { Pintor.Pula = int.Parse(a[m]); Stopwatch t = new Stopwatch(); double cpu = 0; for (int i = 0; i < voltas; i++) { if (i == livres) { p.Esperar(); t.Start(); } Stopwatch u = Stopwatch.StartNew(); if (i % 6 == 0) c.Passo(quando, 1, false); Olhar o = pal.Montar(q, ceu, 1 / 60f, i % 6 / 6f); of.Entregar(4); if (i >= livres) cpu += u.Elapsed.TotalMilliseconds; if (i == voltas - 1 && m == 7) r = p.Contas() + "\n" + "" + "\n" + r; p.Quadro(o); p.Mostrar(false, 1, 0, 1, 0, 1, 0, 0); } p.Esperar(); r += "  [" + a[m] + "] " + (t.Elapsed.TotalMilliseconds / (voltas - livres)).ToString("0.0", ci) + " (monta " + (cpu / (voltas - livres)).ToString("0.0", ci) + ")"; } Console.WriteLine(r); r = "   montagem:"; for (int i = 0; i < 10; i++) r += " " + (Palco.Relogios[i] / (a.Length - 7) / 100).ToString("0.00", ci); Console.WriteLine(r); Pintor.Pula = 0;
            }
        }
        static Plano Cenario(Colonia c, Palco pal, bool corte, float zoom, float x, float y)
        {
            Plano q = new Plano { corte = corte, zoom = zoom }; if (corte) { q.meio = .194f; q.incl = zoom < 2 ? .085f : R.L(.16f, .30f, R.S(2, 9, zoom)); q.giro = zoom < 2 ? 0 : -.10f; q.alvo = new V3(Terreno.MmX(x), Terreno.MmY(y), -3); q.abertura = .045f * R.S(1.5f, 9, zoom); } else { q.meio = .36f; bool perto = zoom >= 9; q.incl = perto ? .16f : .12f; q.giro = -.20f; float mx = Terreno.MmX(x); q.alvo = new V3(mx, pal.piso.Chao.Altura(mx, Terreno.MmZ(y)) + (zoom >= 16 ? 6.6f : perto ? 9.4f : 21), Terreno.MmZ(y)); q.abertura = .024f; } return q;
        }
    }
}

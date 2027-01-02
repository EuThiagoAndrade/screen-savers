// Folhas e tremores sem relógio: a mesma colônia é vista em vários lugares e cada formiga é medida a cada passo.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Formigueiro
{
    sealed partial class Palco
    {
        /// <summary>Quantos dos pontos da folha estão dentro da terra ou atrás dela, com a folha reta ou como está.</summary>
        int Tapados(Bicho q, float rola, float deita) { int n = 0; Pose fo = PoseFolha(q, q.p1, q.n1, q.f1, rola, deita); foreach (V3 a in contornos[q.semente % 10]) if (Ar(q, fo.P(a)) < -.4f) n++; return n; }
        /// <summary>A folha mais inclinada à vista, para conferir em foto se a postura convence.</summary>
        public Bicho MaisVirada(Olhar o) { Bicho m = null; float mais = .6f; foreach (Bicho q in ativos) if (q.carga == (byte)Carga.Folha && !q.solta && !q.escondida && o.Ve(q.p1.x, q.p1.y, q.p1.z, -20) && Math.Abs(q.rola1) + q.deita1 > mais) { mais = Math.Abs(q.rola1) + q.deita1; m = q; } return m; }
        /// <summary>Soma em v: folhas olhadas, retas na terra, ajustadas na terra, e a formiga com a pior folha.</summary>
        public Bicho OlharFolhas(Olhar o, int[] v) { Bicho pior = null; int mais = 1; foreach (Bicho q in ativos) { if (q.carga != (byte)Carga.Folha || q.solta || q.escondida || q.folhaT < .9f || !o.Ve(q.p1.x, q.p1.y, q.p1.z, 0)) continue; v[0]++; if (Tapados(q, 0, 0) >= 2) v[1]++; int n = Tapados(q, q.rola1, q.deita1); if (n >= 2) v[2]++; if (n > mais) { mais = n; pior = q; } } return pior; }
    }
    static partial class Simulador
    {
        /// <summary>folhas amostra segundos [pasta]: entrada por dentro e por fora, poço e trilha; conta as folhas que atravessam a terra, com e sem o ajuste, e o vaivém das formigas.</summary>
        static void MedirFolhas(string[] a)
        {
            DateTime quando = new DateTime(2026, 6, 10, 10, 0, 0); Ceu ceu = Quando("2026-06-10 10:00"); string fotos = a.Length > 3 ? a[3] : null; if (fotos != null) Directory.CreateDirectory(fotos); using (Gpu g = new Gpu(IntPtr.Zero, 960, 540, false)) using (Pintor p = new Pintor(g, 960, 540, false)) using (Oficina of = new Oficina(Oficina.Linhas))
            {
                string[] nomes = { "entrada em corte", "poço", "entrada por fora", "trilha", "jardim" }; for (int cena = 0; cena < nomes.Length; cena++)
                {
                    Colonia c = Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[1]); Palco pal = new Palco(p, of, new Cascalho(p), c); float xe = Terreno.MmX(c.mundo.entrada + .5f); Camara k = c.mundo.camaras[0]; Plano q = cena == 0 ? Diretor.Enquadrar(true, 5, xe, -22, -3) : cena == 1 ? Diretor.Enquadrar(true, 3.5f, xe, -90, -3) : cena == 2 ? Diretor.Enquadrar(false, 5, xe, 2, -14) : cena == 3 ? Diretor.Enquadrar(false, 4, xe - 90, 2, -26) : Diretor.Enquadrar(true, 5, Terreno.MmX(k.cx), Terreno.MmY(k.cy), -3);
                    pal.Preparar(q, true); of.Terminar(); bool par = Environment.GetEnvironmentVariable("PAR") == "1"; int[] v = new int[3]; Palco.Exame x = new Palco.Exame(); int feitas = 0, ultima = -99; for (int i = 0; i < N(a[2]) * 10; i++) { c.Passo(quando, 1, true); Olhar o = pal.Montar(q, ceu, .1f, 1); of.Entregar(4); Bicho pior = pal.OlharFolhas(o, v); if (par) pior = pal.MaisVirada(o); pal.Examinar(o, x); if (fotos != null && pior != null && feitas < 4 && i - ultima > 40) { ultima = i; feitas++; p.Quadro(o); p.Mostrar(false, 1, 0, 1, 0, 1, 0, 0); p.Gravar(Path.Combine(fotos, F("{0}-{1}-{2:000}-em-{3:0}-{4:0}.png", a[1], cena, i, pior.p1.x - q.alvo.x, pior.p1.y - q.alvo.y))); } else p.Descartar(o); }
                    Console.WriteLine(F("{0}, {1}: {2} folhas olhadas; na terra: reta {3:0.0}%, ajustada {4:0.0}%; vaivém {5:0.0}% de {6}", a[1], nomes[cena], v[0], v[1] * 100.0 / Math.Max(1, v[0]), v[2] * 100.0 / Math.Max(1, v[0]), x.vibra * 100.0 / Math.Max(1, x.vistas), x.vistas)); foreach (KeyValuePair<string, int> z in x.onde.Where(y => y.Key.StartsWith("vaivém")).OrderByDescending(y => y.Value).Take(4)) Console.WriteLine("    " + z.Value + "  " + z.Key); pal.Soltar(null);
                }
            }
        }
    }
}

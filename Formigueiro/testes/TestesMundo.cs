// Testes do terreno e do plano do ninho.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        /// <summary>Desenha os planos de várias sementes em uma folha: cada obra com um tom, para conferir forma e distâncias.</summary>
        static void DesenharPlanos(string arq, int primeira, int quantos)
        {
            int col = 3, lin = (quantos + 2) / 3; using (Bitmap b = new Bitmap(col * Mundo.L, lin * Mundo.A))
            {
                for (int k = 0; k < quantos; k++)
                {
                    Mundo m = new Mundo(primeira + k); int ox = (k % col) * Mundo.L, oy = (k / col) * Mundo.A; for (int i = 0; i < Mundo.N; i++) b.SetPixel(ox + i % Mundo.L, oy + i / Mundo.L, m.cel[i] == Mundo.Ar ? Color.FromArgb(150, 180, 210) : m.cel[i] == Mundo.Pedra ? Color.Gray : Color.FromArgb(120, 70, 45));
                    for (int e = 0; e < m.obras.Count; e++) foreach (int i in m.obras[e].celulas) b.SetPixel(ox + i % Mundo.L, oy + i / Mundo.L, m.obras[e].camara >= 12 ? Color.FromArgb(60, 60, 60 + e * 4) : m.obras[e].camara == m.real ? Color.FromArgb(240, 200, 60) : Color.FromArgb(250 - e * 12, 200 - e * 8, 140 + e * 4));
                }
                b.Save(arq);
            }
        }
        static void TestarPlanos(int n)
        {
            int[] tot = new int[n]; bool[] liga = new bool[n]; int[] mi = new int[n], ma = new int[n]; Parallel.For(0, n, k =>
            {
                Mundo m = new Mundo(k + 1); int t = m.obras.Sum(e => e.celulas.Count); tot[k] = t; mi[k] = m.obras.Where((e, i) => i > 1 && e.camara < 12).Min(e => e.total); ma[k] = m.obras.Where((e, i) => i > 1 && e.camara < 12).Max(e => e.total);
                foreach (Escavacao e in m.obras) foreach (int c in e.celulas) m.Abrir(c); Mapa s = m.ParaSaida(); bool ok = m.camaras.All(c => c.celulas.Count(i => m.cel[i] == Mundo.Vao && s.d[i] < Mapa.Longe) > 200); int soltas = 0; for (int i = 0; i < Mundo.N; i++) if (m.cel[i] == Mundo.Vao && s.d[i] == Mapa.Longe) soltas++; liga[k] = ok && soltas == 0;
            });
            Console.WriteLine("Planos de " + n + " ninhos"); Confere(liga.All(x => x), "toda câmara e todo vão ligados à saída (" + liga.Count(x => !x) + " com problema)"); Confere(tot.Max() <= .18 * Mundo.Solo, F("ninho pronto ocupa de {0:0.0}% a {1:0.0}% do solo (limite 18%)", 100.0 * tot.Min() / Mundo.Solo, 100.0 * tot.Max() / Mundo.Solo)); Console.WriteLine(F("  câmara com galeria: de {0} a {1} células; média das menores {2:0}, das maiores {3:0}", mi.Min(), ma.Max(), mi.Average(), ma.Average()));
        }
    }
}

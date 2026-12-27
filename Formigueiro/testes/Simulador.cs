// Linha de comando para testar a colônia sem abrir janela. Uso: Simulador.exe <comando> [opções]. Sem comando, lista o que existe.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        static readonly CultureInfo I = CultureInfo.InvariantCulture;
        static float N(string s) { return float.Parse(s, I); }
        static string F(string f, params object[] a) { return string.Format(I, f, a); }
        static int falhas;
        static void Confere(bool ok, string o) { Console.WriteLine((ok ? "  ok     " : "  FALHOU ") + o); if (!ok) falhas++; }

        [STAThread]
        static int Main(string[] a)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; string c = a.Length > 0 ? a[0].TrimStart('/').ToLowerInvariant() : "";
            try { if (!Comando(c, a)) { Console.WriteLine("comandos: " + Lista); return 2; } } catch (Exception e) { Console.WriteLine(e); return 1; }
            return falhas > 0 ? 1 : 0;
        }

        // -------------------------------------------------------------------- economia
        sealed class Ciclo { public int[] pop = new int[400], cam = new int[400]; public int fim, revoadas, min = 9999, max, eventos, morteRainha; public bool extinta; }
        /// <summary>Uma colônia só com as contas, sem formigas andando. O calendário real avança conforme as horas de tela por semana.</summary>
        static Ciclo Rodar(int semente, double horasSemana, double ritmo, bool semAranha, int horaFixa)
        {
            Economia e = new Economia(semente * 7919L + 13); Sorteio s = new Sorteio(semente); DateTime d0 = new DateTime(2026, 1, 1).AddDays(s.D() * 365); Ciclo c = new Ciclo(); e.Abrir(d0);
            for (int i = 0; i < 2600; i++)
            {
                double horas = e.dia / ritmo; DateTime q = d0.AddDays(horas / horasSemana * 7).Date.AddHours(horaFixa >= 0 ? horaFixa + s.D() * 3 : s.D() * 24);
                e.Dia(q, semAranha, true); if (e.vitimas > 0) { int v = e.Podar(e.vitimas); for (int k = 0; k < v; k++) e.Remover(e.gente[e.s.N(e.gente.Count)]); e.vitimas = 0; } if (e.revoadaAgora) { e.revoadaAgora = false; c.revoadas++; }
                int w = e.dia / 7; if (e.dia % 7 == 0 && w < 400) { c.pop[w] = e.gente.Count; c.cam[w] = e.jardins; } if (w >= 60 && w < 200) { c.min = Math.Min(c.min, e.gente.Count); c.max = Math.Max(c.max, e.gente.Count); }
                if (e.rainhaViva && e.gente.Count < 12) c.extinta = true; if (!e.rainhaViva && c.morteRainha == 0) c.morteRainha = e.dia; if (e.Acabou) { c.fim = e.dia; break; }
            }
            c.eventos = e.contaEventos; return c;
        }
        static int Q(int[] v, double p) { Array.Sort(v); return v[Math.Min(v.Length - 1, (int)(p * v.Length))]; }
        static void TestarEconomia(int n)
        {
            int[] sem = { 8, 12, 20, 30, 40, 60, 100, 150, 220 }, med = { 44, 93, 227, 499, 1055, 2544, 2798, 2768, 2496 };
            object[][] casos = { new object[] { "padrão (45 h por semana)", 45.0, 1.0, false, -1 }, new object[] { "só de madrugada", 45.0, 1.0, false, 1 }, new object[] { "ritmo 2x", 45.0, 2.0, false, -1 }, new object[] { "ritmo 4x", 45.0, 4.0, false, -1 }, new object[] { "ritmo 4x, uso leve", 10.0, 4.0, false, 20 }, new object[] { "sem aranha", 45.0, 1.0, true, -1 }, new object[] { "3 h por semana", 3.0, 1.0, false, 20 } };
            foreach (object[] k in casos)
            {
                Ciclo[] r = new Ciclo[n]; Parallel.For(0, n, i => { r[i] = Rodar(i + 1, (double)k[1], (double)k[2], (bool)k[3], (int)k[4]); }); Console.WriteLine("Economia, " + k[0] + ", " + n + " colônias"); double pior = 0; string linha = "";
                for (int i = 0; i < sem.Length; i++) { int m = Q(r.Select(x => x.pop[sem[i]]).ToArray(), .5), a5 = Q(r.Select(x => x.pop[sem[i]]).ToArray(), .05), a95 = Q(r.Select(x => x.pop[sem[i]]).ToArray(), .95), cm = Q(r.Select(x => x.cam[sem[i]]).ToArray(), .5); double e = Math.Abs(m / (double)med[i] - 1); pior = Math.Max(pior, e); linha += F("    sem {0}: {1}/{2}/{3} (ref {4}), {5} câmaras\n", sem[i], a5, m, a95, med[i], cm); }
                Console.Write(linha); Confere(pior <= .20, F("mediana a até {0:0.0}% da tabela", pior * 100)); int mi = r.Min(x => x.min), ma = r.Max(x => x.max); Confere(mi >= 1000 && ma <= 4000, F("semanas 60 a 200: de {0} a {1} operárias", mi, ma)); Confere(!r.Any(x => x.extinta), "nenhuma extinta antes da rainha");
                double pr = 100.0 * r.Count(x => x.revoadas > 0) / n; Confere(pr >= 98, F("{0:0.0}% com ao menos uma revoada", pr)); Confere(r.Min(x => x.fim) >= 1650 && r.Max(x => x.fim) <= 1900, F("ciclo de {0} a {1} dias; {2:0.0} eventos em média", r.Min(x => x.fim), r.Max(x => x.fim), r.Average(x => x.eventos)));
            }
        }
    }
}

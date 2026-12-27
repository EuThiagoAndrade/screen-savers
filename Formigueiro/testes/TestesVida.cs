// Testes da colônia com formigas andando, sem desenho 3D: escavação, trilha, formigas presas, continuidade.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        static readonly DateTime Inicio = new DateTime(2026, 9, 10, 20, 0, 0);
        /// <summary>O relógio do PC em um uso de 45 horas de tela por semana.</summary>
        static DateTime Relogio(Colonia c, double horasTela) { return Inicio.AddHours(horasTela * 168 / 45); }
        static void Retrato(Colonia c, string arq, int k)
        {
            Mundo m = c.mundo; using (Bitmap b = new Bitmap(Mundo.L * k, Mundo.A * k)) using (Graphics g = Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(160, 190, 215)); using (SolidBrush q = new SolidBrush(Color.Black)) for (int i = 0; i < Mundo.N; i++) { byte v = m.cel[i]; if (v == Mundo.Ar) continue; q.Color = v == Mundo.Pedra ? Color.Gray : v == Mundo.Vao ? Color.FromArgb(48, 24, 14) : Color.FromArgb(150, 90, 60); g.FillRectangle(q, i % Mundo.L * k, i / Mundo.L * k, k, k); }
                for (int x = 0; x < Mundo.L; x++) { float h = (m.monte[x] + m.relevo[x]) / 2; g.FillRectangle(Brushes.SaddleBrown, x * k, (Mundo.Sup - h) * k, k, Math.Max(0, h * k)); } for (int j = 0; j < Mundo.Prof; j++) for (int x = 0; x < Mundo.L; x++) { float h = c.cheiro[j * Mundo.L + x]; if (h > .05f) using (SolidBrush q = new SolidBrush(Color.FromArgb(Math.Min(255, (int)(h * 40) + 20), 200, 60, 160))) g.FillRectangle(q, x * k, (6 + j) * k, k, k); }
                foreach (Obreira o in c.eco.gente) { if (!c.Viva(o) || o.tarefa == (byte)Tarefa.Fora) continue; float y = o.lugar == 0 ? o.y : 6 + o.y; Color cor = o.carga == 1 ? Color.Lime : o.carga == 2 ? Color.Orange : o.carga == 5 ? Color.Red : o.casta == Casta.Soldado ? Color.Yellow : o.casta <= Casta.Jardineira ? Color.LightGray : Color.IndianRed; float r = o.casta <= Casta.Jardineira ? 1 : 2; using (SolidBrush q = new SolidBrush(cor)) g.FillEllipse(q, o.x * k - r, y * k - r, 2 * r, 2 * r); }
                if (c.rainha.corpo) g.FillEllipse(Brushes.Magenta, c.rainha.x * k - 4, (c.rainha.lugar == 0 ? c.rainha.y : 6 + c.rainha.y) * k - 4, 8, 8); if (c.aranha.ativa) g.FillEllipse(Brushes.Black, c.aranha.x * k - 6, (6 + c.aranha.z) * k - 6, 12, 12); b.Save(arq);
            }
        }
        /// <summary>Roda uma colônia acelerada até certa semana, vigiando formigas presas, ritmo de escavação e limite do ninho.</summary>
        static string Viver(int semente, int semanas, int fator, string arq, List<string> problemas)
        {
            Colonia c = new Colonia(semente, 1, "", Inicio); Stopwatch sw = Stopwatch.StartNew(); double horas = 0; Dictionary<int, float[]> onde = new Dictionary<int, float[]>(); int presas = 0, maisLonga = 0, atrasos = 0, obras = 0; string semCam = ""; int jAnt = 1; double diaObra = 0; int obraAnt = 0; string det = ""; int minPop = 9999; long passos = 0;
            while (c.eco.dia < semanas * 7 && !c.encerrada)
            {
                c.Passo(Relogio(c, horas), fator, false); horas += fator / 36000.0; passos++;
                if (c.obra != obraAnt) { double d = c.DiaAgora - diaObra; if (c.obra > 2) { obras++; if (d > 32) { atrasos++; semCam += F(" obra {0} levou {1:0} dias;", c.obra - 1, d); } } obraAnt = c.obra; diaObra = c.DiaAgora; } if (c.eco.obra == Obra.Nenhuma) diaObra = c.DiaAgora; if (c.eco.jardins != jAnt) { jAnt = c.eco.jardins; }
                if (passos % 100 == 0 && c.abertura < 0) foreach (Obreira o in c.eco.gente)
                    {   // presa: não saiu do lugar por 60 segundos embora não estivesse esperando nada
                        float[] p; bool andando = o.tarefa != (byte)Tarefa.Repousar && o.tarefa != (byte)Tarefa.Cavar && o.tarefa != (byte)Tarefa.Fora && o.tarefa != (byte)Tarefa.Lutar && o.espera == 0 && !(o.tarefa == (byte)Tarefa.Subir && c.chuva > .5f); if (!onde.TryGetValue(o.id, out p)) onde[o.id] = p = new float[] { o.x, o.y, 0 };
                        if (!andando || Math.Abs(p[0] - o.x) + Math.Abs(p[1] - o.y) > .5f) { p[0] = o.x; p[1] = o.y; p[2] = 0; } else { p[2] += 10; maisLonga = Math.Max(maisLonga, (int)p[2]); if (p[2] == 60) { presas++; if (det.Length < 300) det += " " + (Tarefa)o.tarefa + "@" + (int)o.x + "," + (int)o.y + "/" + o.lugar; } }
                    }
                if (c.eco.dia > 60) minPop = Math.Min(minPop, c.eco.gente.Count);
            }
            float oc = 100f * c.mundo.cavadas / Mundo.Solo; if (arq != null) Retrato(c, arq, 4); lock (problemas) { if (presas > 0) problemas.Add("semente " + semente + ": " + presas + " presas;" + det); if (atrasos > 0) problemas.Add("semente " + semente + ":" + semCam); if (oc > 18) problemas.Add("semente " + semente + ": ninho ocupa " + oc + "%"); }
            return F("semente {0}: semana {1}, {2} operárias, {3} câmaras, {4} lixeiras, {5:0.0}% do solo, {6} obras, {7} presas (maior espera {8} s), {9} resgates, {10} marcos; {11:0.0} s, {12:0.00} ms por passo", semente, c.eco.Semana, c.Populacao, c.eco.jardins, c.eco.lixeiras, oc, obras, presas, maisLonga, c.resgates, c.eco.marcos.Count, sw.Elapsed.TotalSeconds, sw.Elapsed.TotalMilliseconds / passos);
        }
        static void TestarVida(int colonias, int semanas, int fator, string pasta)
        {
            string[] r = new string[colonias]; List<string> prob = new List<string>(); Parallel.For(0, colonias, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 4) }, k => { r[k] = Viver(k + 1, semanas, fator, pasta == null ? null : Path.Combine(pasta, "vida" + (k + 1) + ".png"), prob); }); foreach (string x in r) Console.WriteLine("  " + x); Confere(prob.Count == 0, colonias + " colônias por " + semanas + " semanas, " + fator + "x: " + prob.Count + " problemas"); foreach (string p in prob) Console.WriteLine("    " + p);
        }
    }
}

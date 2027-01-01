// Procura quadros atrasados numa sessão em velocidade normal, sem janela, e diz em que etapa o tempo foi gasto.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace Formigueiro
{
    static partial class Simulador
    {
        [DllImport("kernel32.dll")] static extern bool QueryThreadCycleTime(IntPtr h, out ulong c);
        [DllImport("kernel32.dll")] static extern IntPtr GetCurrentThread();
        /// <summary>engasgos amostra segundos [sorte] [largura altura]: 60 quadros por segundo, como o protetor. Com PRIORIDADES=1, alterna a prioridade antiga e a atual a cada 5 s. Roda numa cópia da colônia, em pasta temporária.</summary>
        static void Engasgos(string[] a)
        {
            string pasta = Path.Combine(Path.GetTempPath(), "formigueiro-engasgos-" + Process.GetCurrentProcess().Id); Directory.CreateDirectory(pasta); File.Copy(Path.Combine(Environment.GetEnvironmentVariable("AMOSTRAS"), a[1] + ".dat"), Path.Combine(pasta, "colonia.dat"), true); Cofre.Pasta = pasta; int seg = int.Parse(a[2]); Sala.sorte = a.Length > 3 ? long.Parse(a[3]) : 5; int w = a.Length > 4 ? int.Parse(a[4]) : 1920, h = a.Length > 5 ? int.Parse(a[5]) : 1080;
            Thread.CurrentThread.Priority = Protetor.Prioridade; Preferencias p = new Preferencias { cidade = "Cuiabá", limiteHoras = 0, qualidade = Qualidade.Alta }; Motor m = Motor.Abrir(p, delegate { return DateTime.Now; }, true); string[] nomes = { "passo", "câmera", "entrega", "monta", "pinta", "mostra" };
            // um coração em outra linha: se ele também para, o programa inteiro foi parado, e não só o desenho
            bool fim = false; double parou = 0; Stopwatch sw = Stopwatch.StartNew(); object trava = new object(); Thread bate = new Thread(delegate() { double u = sw.Elapsed.TotalMilliseconds; while (!fim) { Win.Esperar(.001); double n = sw.Elapsed.TotalMilliseconds; lock (trava) parou = Math.Max(parou, n - u); u = n; } }) { IsBackground = true, Priority = ThreadPriority.Highest };
            using (Sessao s = new Sessao(p, m, IntPtr.Zero, w, h, false, false, null))
            {
                bate.Start(); ulong c0, c1; Stopwatch cal = Stopwatch.StartNew(); QueryThreadCycleTime(GetCurrentThread(), out c0); while (cal.ElapsedMilliseconds < 50) { } QueryThreadCycleTime(GetCurrentThread(), out c1); double porMs = (c1 - c0) / cal.Elapsed.TotalMilliseconds; double antes = sw.Elapsed.TotalSeconds, ini = antes; List<double> dts = new List<double>(), custos = new List<double>(); int lentos = 0, modo = 0; bool troca = Environment.GetEnvironmentVariable("PRIORIDADES") == "1"; int[] qn = new int[2], ql = new int[2]; double[] piores = new double[2]; double[] rel = new double[12]; double custoAntes = 0; string descreve = "";
                while (sw.Elapsed.TotalSeconds - ini < seg)
                {
                    double agora = sw.Elapsed.TotalSeconds, falta = s.Intervalo - (agora - antes); if (falta > .0002) { Win.Esperar(falta); agora = sw.Elapsed.TotalSeconds; } double dt = agora - antes; antes = agora; if (dts.Count > 90) { qn[modo]++; piores[modo] = Math.Max(piores[modo], dt); if (dt > s.Intervalo * 2.2) ql[modo]++; } if (troca) { int novo = (int)((agora - ini) / 5) % 2; if (novo != modo) { modo = novo; Process.GetCurrentProcess().PriorityClass = modo == 0 ? ProcessPriorityClass.BelowNormal : ProcessPriorityClass.Normal; Thread.CurrentThread.Priority = modo == 0 ? ThreadPriority.Normal : Protetor.Prioridade; } } if (dts.Count > 90 && dt > s.Intervalo * 2.2) { lentos++; if (!troca) Console.WriteLine(F("{0,6:0.0} s: {1:0} ms entre quadros; {2}", agora - ini, dt * 1000, descreve)); } dts.Add(dt);
                    int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1), g2 = GC.CollectionCount(2); Array.Copy(Palco.Relogios, rel, 12); lock (trava) parou = 0; QueryThreadCycleTime(GetCurrentThread(), out c0); double q0 = sw.Elapsed.TotalMilliseconds; Sala.Fases[0] = 0; Sala.cronometro = sw; s.Quadro(dt); double q1 = sw.Elapsed.TotalMilliseconds; s.sala.p.g.Despejar(); double q2 = sw.Elapsed.TotalMilliseconds; QueryThreadCycleTime(GetCurrentThread(), out c1); custoAntes = q2 - q0; custos.Add(custoAntes);
                    double ant = q0; List<KeyValuePair<string, double>> f = new List<KeyValuePair<string, double>>(); for (int i = 0; i < 6; i++) { f.Add(new KeyValuePair<string, double>(nomes[i], Sala.Fases[i] - ant)); ant = Sala.Fases[i]; } f.Add(new KeyValuePair<string, double>("resto", q2 - ant)); double pa; lock (trava) pa = parou; string mm = ""; for (int i = 0; i < 12; i++) if (Palco.Relogios[i] - rel[i] > 3) mm += F(" m{0}={1:0}", i, Palco.Relogios[i] - rel[i]);
                    descreve = F("quadro de {0:0} ms, {1:0} de processador; ", custoAntes, (c1 - c0) / porMs) + string.Join(" ", f.Where(x => x.Value > 2).Select(x => x.Key + "=" + F("{0:0}", x.Value)).ToArray()) + mm + F("; limpezas {0}/{1}/{2}; coração parou {3:0} ms; {4}", GC.CollectionCount(0) - g0, GC.CollectionCount(1) - g1, GC.CollectionCount(2) - g2, pa, s.sala.dir.atual == null ? "" : s.sala.dir.atual.assunto.ToString());
                }
                if (troca) for (int i = 0; i < 2; i++) Console.WriteLine(F("  {0}: {1} atrasados em {2} quadros, pior {3:0} ms", new[] { "abaixo do normal, como era", "como o protetor roda" }[i], ql[i], qn[i], piores[i] * 1000));
                dts.Sort(); custos.Sort(); Console.WriteLine(F("{0}: {1} quadros, {2} atrasados, pior {3:0} ms; custo do quadro: metade até {4:0.0}, 99% até {5:0.0}, pior {6:0} ms; limpezas {7}/{8}/{9}", a[1], dts.Count, lentos, dts[dts.Count - 1] * 1000, custos[custos.Count / 2], custos[custos.Count * 99 / 100], custos[custos.Count - 1], GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)));
            }
            fim = true; bate.Join(); m.Encerrar(); foreach (string x in Directory.GetFiles(pasta)) File.Delete(x); Directory.Delete(pasta);
        }
    }
}

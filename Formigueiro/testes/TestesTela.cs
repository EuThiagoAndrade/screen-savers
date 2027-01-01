// Testes do programa em volta da colônia: argumentos do Windows, limite da sessão, prévia, retrospectiva, brilho e placa de vídeo perdida. Tudo sem abrir janela.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace Formigueiro
{
    static partial class Simulador
    {
        static void TestarArgumentos()
        {
            string[][] casos = { new[] { "", "c0" }, new[] { "/s", "s0" }, new[] { "/S", "s0" }, new[] { "-s", "s0" }, new[] { "s", "s0" }, new[] { "/p 1234", "p1234" }, new[] { "/P 1234", "p1234" }, new[] { "/p:1234", "p1234" }, new[] { "-p 99", "p99" }, new[] { "/p", "c0" }, new[] { "/p abc", "c0" }, new[] { "/c", "c0" }, new[] { "/c:123", "c123" }, new[] { "/C:123", "c123" }, new[] { "/c 123", "c123" }, new[] { "-c", "c0" }, new[] { "/visitar", "visitar0" }, new[] { "/xyz", "c0" }, new[] { "/p 4295032833", "p4295032833" } }; List<string> ruins = new List<string>();
            foreach (string[] k in casos) { long n; string m = Argumentos.Ler(k[0].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), out n); if (m + n != k[1]) ruins.Add("'" + k[0] + "' deu " + m + n); } Confere(ruins.Count == 0, casos.Length + " formas de argumento" + (ruins.Count > 0 ? ": " + string.Join("; ", ruins.ToArray()) : ""));
        }
        static void TestarTela()
        {
            TestarArgumentos(); string pasta = Path.Combine(Path.GetTempPath(), "formigueiro-tela-" + Guid.NewGuid().ToString("N")); Cofre.Pasta = pasta; try
            {
                Preferencias p = new Preferencias { cidade = "Cuiabá", qualidade = Qualidade.Economica, aoLimite = AoLimite.TelaPreta }; Colonia c = new Colonia(5, 1, "", Inicio); Historia h = Historia.Nova(c); double hora = 0; c.aoFecharDia = delegate(Colonia x, DateTime q) { h.Anotar(x, q); }; while (c.eco.dia < 30) { c.Passo(Relogio(c, hora), 20, false); hora += 20 / 36000.0; } Cofre.Gravar(Cofre.Empacotar(c));

                // limite com tela preta
                Motor m = Motor.Abrir(p, delegate { return Inicio; }, true); m.limite = 3; using (Sessao s = new Sessao(p, m, IntPtr.Zero, 320, 180, false, false, null)) { long ini = m.c.passo; for (int i = 0; i < 90; i++) s.Quadro(.1); Confere(m.noLimite && s.Dormindo, "no limite, a tela escurece e o desenho para"); Confere(m.c.passo - ini <= 30, "a colônia para no limite (" + (m.c.passo - ini) + " passos em 3 s)"); byte[] v = s.sala.p.Imagem(); int ma = 0; for (int i = 0; i < v.Length; i += 4) ma = Math.Max(ma, v[i + 1]); Confere(ma <= 1, "tela preta de verdade (brilho máximo " + ma + ")"); } m.Encerrar();
                // limite com o tempo parado
                p.aoLimite = AoLimite.Parado; m = Motor.Abrir(p, delegate { return Inicio; }, true); m.limite = 2; using (Sessao s = new Sessao(p, m, IntPtr.Zero, 320, 180, false, false, null)) { for (int i = 0; i < 60; i++) s.Quadro(.1); long ini = m.c.passo; for (int i = 0; i < 40; i++) s.Quadro(.1); int cl = Claro(s); Confere(!s.Dormindo && m.c.passo == ini && cl > 8, "com o tempo parado, a cena continua na tela (brilho médio " + cl + ")"); } m.Encerrar();
                // prévia
                byte[] antes = File.ReadAllBytes(Cofre.Principal); DateTime quando = File.GetLastWriteTimeUtc(Cofre.Principal); string av; Colonia pc = Cofre.Abrir(false, out av); long p0 = pc.passo; using (Sessao s = new Sessao(p, new Motor { c = pc, relogio = delegate { return Inicio; } }, IntPtr.Zero, 152, 112, false, true, null)) for (int i = 0; i < 30; i++) s.Quadro(.066); Confere(pc.passo > p0 && File.GetLastWriteTimeUtc(Cofre.Principal) == quando && File.ReadAllBytes(Cofre.Principal).SequenceEqual(antes), "a prévia anda só na memória e não grava");
                // placa perdida
                m = Motor.Abrir(p, delegate { return Inicio; }, true); using (Sessao s = new Sessao(p, m, IntPtr.Zero, 320, 180, false, false, null)) { for (int i = 0; i < 20; i++) s.Quadro(.1); Sala velha = s.sala; long ini = m.c.passo; velha.g.perdida = true; s.Quadro(.1); for (int i = 0; i < 40; i++) s.Quadro(.1); Confere(s.sala != velha && m.c.passo >= ini + 40 && Claro(s) > 8, "a placa cai e a cena volta, com a colônia no mesmo ponto"); } m.Encerrar();
                // arquivo preso por outro programa, e solto durante a sessão
                FileStream preso = new FileStream(Cofre.Principal, FileMode.Open, FileAccess.Read, FileShare.None); m = Motor.Abrir(p, delegate { return Inicio; }, true); using (Sessao s = new Sessao(p, m, IntPtr.Zero, 320, 180, false, false, null)) { Palco velho = s.sala.pal; long ini = m.c.passo; for (int i = 0; i < 70; i++) s.Quadro(.1); bool parada = m.presa && m.c.passo == ini && Claro(s) > 8; preso.Dispose(); for (int i = 0; i < 900 && (m.presa || m.pausado); i++) { s.Quadro(.1); Thread.Sleep(2); } ini = m.c.passo; for (int i = 0; i < 40; i++) s.Quadro(.1); Confere(parada && m.escreve && s.sala.pal != velho && s.sala.c == m.c && m.c.passo >= ini + 39 && Claro(s) > 8, "arquivo preso: a cópia aparece parada e, quando ele é solto, a colônia volta a andar"); } m.Encerrar();
                // brilho da noite
                foreach (Escurecer e in new[] { Escurecer.Nao, Escurecer.Leve, Escurecer.Medio }) { p.escurecer = e; using (Sala s = new Sala(IntPtr.Zero, 320, 180, m.c, p, false, 1)) { s.Relogio = new DateTime(2026, 6, 10, 4, 30, 0); s.Aquecer(); s.livre = Diretor.Largo(1.78f, 0); for (int i = 0; i < 40; i++) s.Quadro(.1f, 1); int a = Claro(s); s.PassarNoite(700); for (int i = 0; i < 20; i++) s.Quadro(5, 1); int b = Claro(s); double r = b / (double)a; Confere(Math.Abs(r - p.BrilhoNoite) < .05, F("escurecer {0}: depois de 10 minutos de noite, brilho em {1:0}%", e, r * 100)); } }
                // fim e retrospectiva
                p.escurecer = Escurecer.Nao; m = Motor.Abrir(p, delegate { return Inicio; }, true); m.c.encerrada = true; using (Sessao s = new Sessao(p, m, IntPtr.Zero, 320, 180, false, false, null)) { s.esperaDoFim = 2; bool passou = false, letras = false; int q = 0; for (; q < 900 && !m.c.retrospectiva; q++) { s.Quadro(.1); if (q % 5 == 0) Thread.Sleep(2); if (s.sala.passado != null) { passou = true; letras |= s.sala.p.wTexto > 0; } } for (int i = 0; i < 40; i++) s.Quadro(.1); Confere(passou && letras && m.c.retrospectiva && s.sala.c == m.c && s.sala.passado == null, F("a retrospectiva passa uma vez, com legenda, e a cena volta ({0:0} s)", q / 10.0)); for (int i = 0; i < 80 && !File.Exists(Sessao.Album(1)); i++) Thread.Sleep(100); Confere(File.Exists(Sessao.Album(1)), "a imagem final vai para o Livro"); } m.Encerrar();
                m = Motor.Abrir(p, delegate { return Inicio; }, true); Confere(m.c.numero == 2 && m.c.abertura >= 0 && Cofre.Livro().Count == 1, "na sessão seguinte, outra rainha chega e a colônia anterior está no Livro"); m.Encerrar();
            }
            finally { for (int i = 0; i < 10; i++) try { Directory.Delete(pasta, true); break; } catch (Exception) { Thread.Sleep(200); } }
        }
        /// <summary>Só cria e solta malhas, como a câmera faz ao passear, para ver se a memória reservada estabiliza: remexer vezes.</summary>
        static void Remexer(int vezes, bool despeja, bool degraus)
        {
            using (Gpu g = new Gpu(IntPtr.Zero, 256, 256, false)) { Random r = new Random(5); Queue<Recurso> q = new Queue<Recurso>(); long s = 0; byte[] d = new byte[4 << 20]; for (int k = 0; k <= vezes; k++) { if (k % (vezes / 8) == 0) { Process e = Process.GetCurrentProcess(); e.Refresh(); Console.WriteLine(F("  {0} malhas criadas: {1} MB vivos, {2} reservados, {3} em uso", k, s >> 20, e.PrivateMemorySize64 >> 20, e.WorkingSet64 >> 20)); } int tam = r.Next(60 << 10, 4 << 20); if (degraus) { int e2 = 1 << 16; while (e2 * 2 <= tam) e2 *= 2; int passo = Math.Max(1 << 16, e2 / 4); tam = Math.Min(4 << 20, (tam + passo - 1) / passo * passo); } Recurso b = g.Buffer(d, tam, 1); q.Enqueue(b); s += b.bytes; while (s > 120L << 20) { Recurso v = q.Dequeue(); s -= v.bytes; v.Dispose(); } if (despeja && k % 4 == 0) g.Despejar(); } while (q.Count > 0) q.Dequeue().Dispose(); }
        }
        /// <summary>Uma sessão longa do programa inteiro, sem janela e mais depressa que o relógio, de olho na memória: longa pasta minutos.</summary>
        static void Longa(string pasta, int minutos, bool real)
        {
            Cofre.Pasta = pasta; Preferencias p = new Preferencias { cidade = "Cuiabá", limiteHoras = 0, qualidade = Qualidade.Alta }; DateTime agora = DateTime.Now; Motor m = Motor.Abrir(p, delegate { return agora; }, true); long ini = m.c.passo; double uma = 0, pior = 0; Stopwatch sw = Stopwatch.StartNew(); Process eu = Process.GetCurrentProcess();
            using (Sessao s = new Sessao(p, m, IntPtr.Zero, real ? 1920 : 960, real ? 1080 : 540, false, false, null))
            {
                double dt = real ? 1 / 30.0 : 1 / 15.0; int porMin = real ? 1800 : 900; for (int k = 0; k < minutos * porMin; k++) { s.Quadro(dt); s.sala.p.g.Despejar(); if (real) { double falta = (k + 1) * dt - sw.Elapsed.TotalSeconds; if (falta > .001) Thread.Sleep((int)(falta * 1000)); } agora = agora.AddSeconds(dt); if ((k + 1) % (porMin * (minutos <= 20 ? 1 : 10)) == 0) { GC.Collect(); eu.Refresh(); double mb = eu.WorkingSet64 / 1048576.0; int min = (k + 1) / porMin; if (min == 60 || min <= 60 && min == minutos / 2) uma = mb; if (uma > 0) pior = Math.Max(pior, mb - uma); Console.WriteLine(F("  {0} min: {2:0} MB reservados, {1:0} em uso, {3} malhas, {4} passos, {5:0} s", min, mb, eu.PrivateMemorySize64 / 1048576.0, s.sala.p.Malhas, m.c.passo - ini, sw.Elapsed.TotalSeconds)); Memoria(s.sala.p, min + " min"); Console.Out.Flush(); } }
            }
            m.Encerrar(); Confere(pior <= 20, F("depois da primeira hora, a memória cresceu {0:0} MB", pior)); Confere(!File.Exists(Cofre.Arq("erros.txt")), "nenhum erro anotado");
        }
        /// <summary>Os picos de memória, segundo a segundo, em velocidade normal e com a câmera sempre igual: picos pasta segundos [sorte].</summary>
        static void Picos(string pasta, int segundos, long sorte)
        {
            Cofre.Pasta = pasta; Sala.sorte = sorte; Preferencias p = new Preferencias { cidade = "Cuiabá", limiteHoras = 0, qualidade = Qualidade.Alta }; DateTime agora = DateTime.Now; Motor m = Motor.Abrir(p, delegate { return agora; }, true); Process eu = Process.GetCurrentProcess(); List<double> usos = new List<double>(), fora = new List<double>(), quadros = new List<double>();
            using (Sessao s = new Sessao(p, m, IntPtr.Zero, 1920, 1080, false, false, null))
            {
                Stopwatch sw = Stopwatch.StartNew(); for (int k = 0; k < segundos * 30; k++)
                {
                    double q0 = sw.Elapsed.TotalMilliseconds; s.Quadro(1 / 30.0); s.sala.p.g.Despejar(); if (k > 90) quadros.Add(sw.Elapsed.TotalMilliseconds - q0); agora = agora.AddSeconds(1 / 30.0); double falta = (k + 1) / 30.0 - sw.Elapsed.TotalSeconds; if (falta > .001) Thread.Sleep((int)(falta * 1000));
                    if (k % 30 != 29) continue; eu.Refresh(); double uso = eu.WorkingSet64 / 1048576.0, net = GC.GetTotalMemory(false) / 1048576.0; usos.Add(uso); fora.Add(net); if (k % 150 == 149) Console.WriteLine(F("  {0} s: {1:0} em uso, {2:0} do .NET, {3:0} reservados, {4} limpezas, {5} malhas", (k + 1) / 30, uso, net, eu.PrivateMemorySize64 / 1048576.0, GC.CollectionCount(2), s.sala.p.Malhas));
                }
            }
            double pior = 0, piorNet = 0, soma = 0; int acima = 0; foreach (double u in usos) { pior = Math.Max(pior, u); soma += u; if (u > 400) acima++; } foreach (double u in fora) piorNet = Math.Max(piorNet, u); quadros.Sort(); int lentos = quadros.Count - quadros.FindLastIndex(delegate(double x) { return x <= 33; }) - 1; Console.WriteLine(F("  quadros: metade até {0:0.0} ms, 99% até {1:0.0}, pior {2:0}, {3} de {4} acima de 33 ms", quadros[quadros.Count / 2], quadros[quadros.Count * 99 / 100], quadros[quadros.Count - 1], lentos, quadros.Count)); m.Encerrar(); Console.WriteLine(F("  média {0:0} MB, maior {1:0}, maior do .NET {2:0}, acima de 400 em {3} de {4} s", soma / usos.Count, pior, piorNet, acima, usos.Count)); Confere(pior <= 400, "a memória ficou dentro dos 400 MB");
        }
        /// <summary>O plano aberto em qualquer formato de tela, já com o brilho da noite: aberto saída.png amostra "data hora" largura altura [lado de -1 a 1].</summary>
        static void Aberto(string[] a)
        {
            int w = int.Parse(a[4]), h = int.Parse(a[5]); using (Sala s = new Sala(IntPtr.Zero, w, h, Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[2]), new Preferencias { cidade = "Cuiabá" }, false, 0)) { s.Relogio = DateTime.ParseExact(a[3], "yyyy-MM-dd HH:mm", I).AddHours(4); s.livre = Diretor.Largo(w / (float)h, a.Length > 6 ? float.Parse(a[6], I) : 0); s.Aquecer(); for (int i = 0; i < 30; i++) s.Quadro(.1f, 1); s.PassarNoite(700); for (int i = 0; i < 30; i++) s.Quadro(5, 1); Folha f = new Folha(w); f.PorTela(s.p, " "); f.Gravar(a[1], 1); }
        }
        /// <summary>Sol e lua conferidos com outra conta (a da NOAA) e com a hora exata dos eclipses de 2025 e 2026.</summary>
        static void TestarCeu()
        {
            double pior = 0; string onde = ""; foreach (string nome in new[] { "Cuiabá", "Porto Alegre", "Manaus" }) foreach (DateTime q in new[] { new DateTime(2026, 3, 20), new DateTime(2026, 6, 21), new DateTime(2026, 9, 23), new DateTime(2026, 12, 21) })
            {
                Lugar l = Lugar.Achar(nome, 0, 0); DateTime n, p, z = q.AddHours(4); Ceu.NascerPor(z, l.lat, l.lon, false, out n, out p); double g = 2 * Math.PI / 365 * (q.DayOfYear - 1 + .5), eq = 229.18 * (.000075 + .001868 * Math.Cos(g) - .032077 * Math.Sin(g) - .014615 * Math.Cos(2 * g) - .040849 * Math.Sin(2 * g)), de = .006918 - .399912 * Math.Cos(g) + .070257 * Math.Sin(g) - .006758 * Math.Cos(2 * g) + .000907 * Math.Sin(2 * g) - .002697 * Math.Cos(3 * g) + .00148 * Math.Sin(3 * g), la = l.lat * Math.PI / 180, ha = Math.Acos(Math.Cos(90.833 * Math.PI / 180) / (Math.Cos(la) * Math.Cos(de)) - Math.Tan(la) * Math.Tan(de)) * 180 / Math.PI;
                double a = Math.Abs((n - q).TotalMinutes - (720 - 4 * (l.lon + ha) - eq)), b = Math.Abs((p - q).TotalMinutes - (720 - 4 * (l.lon - ha) - eq)); if (Math.Max(a, b) > pior) { pior = Math.Max(a, b); onde = nome + " em " + q.ToString("dd/MM"); } if (q.Month == 6) Console.WriteLine("  " + nome + ", 21/06/2026: nasce " + n.AddHours(l.fuso == "E" ? -3 : -4).ToString("HH:mm") + ", se põe " + p.AddHours(l.fuso == "E" ? -3 : -4).ToString("HH:mm"));
            }
            Confere(pior < 3, F("nascer e pôr do sol em 3 cidades e 4 datas: maior diferença {0:0.0} min ({1})", pior, onde));
            double ang = 0; foreach (string s in new[] { "2026-02-17 12:01 0", "2026-08-12 17:37 0", "2025-03-14 06:55 .5", "2025-09-07 18:09 .5", "2026-03-03 11:38 .5", "2026-08-28 04:18 .5" }) { double f = Ceu.Em(DateTime.ParseExact(s.Substring(0, 16), "yyyy-MM-dd HH:mm", I), 0, 0).faseLua, d = Math.Abs(f - double.Parse(s.Substring(17), I)); d = Math.Min(d, 1 - d); ang = Math.Max(ang, d * 360); } Confere(ang < 1.5, F("luas novas e cheias de seis eclipses: maior erro {0:0.0} graus, ou {1:0.0} h", ang, ang / .508));
            Lugar c = Lugar.Achar("Cuiabá", 0, 0); double jun = Ceu.Em(new DateTime(2026, 6, 21, 15, 46, 0), c.lat, c.lon).solAz, dez = Ceu.Em(new DateTime(2026, 12, 21, 15, 42, 0), c.lat, c.lon).solAz; Confere(Math.Cos(jun) > .9 && Math.Cos(dez) < -.9, "ao meio-dia em Cuiabá, o sol fica ao norte em junho e ao sul em dezembro");
            DateTime ln, lp, sn, sp; Ceu.NascerPor(new DateTime(2026, 8, 27, 12, 0, 0), c.lat, c.lon, true, out ln, out lp); Ceu.NascerPor(new DateTime(2026, 8, 27, 12, 0, 0), c.lat, c.lon, false, out sn, out sp); Confere(Math.Abs((ln - sp).TotalMinutes) < 35, "lua cheia nasce quando o sol se põe (" + (int)(ln - sp).TotalMinutes + " min de diferença)");
        }
        /// <summary>A última sessão de uma colônia e a primeira da seguinte, com fotos: fim pasta prefixo.</summary>
        static void VerFim(string pasta, string saida)
        {
            Cofre.Pasta = pasta; DateTime agora = new DateTime(2026, 6, 14, 15, 20, 0); Preferencias p = new Preferencias { cidade = "Cuiabá", escurecer = Escurecer.Nao }; Motor m = Motor.Abrir(p, delegate { return agora; }, true); int n = 0, q = 0; double passou = -1, durou = 0; Console.WriteLine("  colônia " + m.c.numero + ", dia " + m.c.eco.dia + ", fase " + m.c.Fase + ", tomado " + m.c.Tomado.ToString("0.00"));
            using (Sessao s = new Sessao(p, m, IntPtr.Zero, 1280, 720, false, false, null))
            {
                s.esperaDoFim = 6; for (; q < 9000 && !(m.c.retrospectiva && durou > 0 && s.sala.passado == null); q++) { double t = q / 30.0; s.Quadro(1 / 30.0); if (s.sala.passado != null) { if (passou < 0) passou = t; durou = t - passou; } if (q == 100 || passou >= 0 && (int)(durou / 9) > n - 1 && n < 9) { s.sala.Gravar(saida + "-" + n + ".png"); n++; } }
                for (int i = 0; i < 150; i++) s.Quadro(1 / 30.0); s.sala.Gravar(saida + "-depois.png"); Console.WriteLine(F("  retrospectiva de {0:0} s, começou aos {1:0} s, mostrada {2}", durou, passou, m.c.retrospectiva));
            }
            m.Encerrar(); m = Motor.Abrir(p, delegate { return agora; }, true); Console.WriteLine("  depois: colônia " + m.c.numero + ", abertura " + m.c.abertura + ", páginas no Livro " + Cofre.Livro().Count); using (Sessao s = new Sessao(p, m, IntPtr.Zero, 1280, 720, false, false, null)) { for (int i = 0; i < 1500; i++) { s.Quadro(1 / 30.0); if (i == 60 || i == 700 || i == 1400) s.sala.Gravar(saida + "-nova" + i + ".png"); } } m.Encerrar(); Confere(!File.Exists(Cofre.Arq("erros.txt")), "nenhum erro anotado");
        }
        static int Claro(Sessao s) { return Claro(s.sala); }
        static int Claro(Sala s) { s.p.Esperar(); byte[] v = s.p.Imagem(); long t = 0; for (int i = 0; i < v.Length; i += 4) t += v[i] + v[i + 1] + v[i + 2]; return (int)(t / (v.Length / 4 * 3)); }
    }
}

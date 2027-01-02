// Uma sessão na tela: junta a colônia e a sala, passa a retrospectiva, respeita o limite, ajusta a qualidade e se refaz se a placa de vídeo cair.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;

namespace Formigueiro
{
    sealed class Sessao : IDisposable
    {
        enum Fim { Nada, Esperando, Entrando, Passando, Saindo, Visto }
        public readonly Preferencias pref; public readonly Motor m; public Sala sala; readonly IntPtr janela; int w, h; readonly bool reduzir, previa; readonly List<KeyValuePair<IntPtr, Size>> outras; int grau, quedas; double desdeQueda = 99, ocupado, contado, vivo, aposFim, cpuAntes; int quadros, trocasDeRitmo; Fim fim; bool rebaixar; string resumoMostrado;
        /// <summary>Intervalo desejado entre dois quadros, em segundos.</summary>
        public double Intervalo = 1 / 60.0; public bool bateria; public int Grau { get { return grau; } } public string notas = "";
        /// <summary>Quanto depois do fim da colônia a retrospectiva começa.</summary>
        public double esperaDoFim = 45;

        public Sessao(Preferencias pref, Motor m, IntPtr janela, int w, int h, bool reduzir, bool previa, List<KeyValuePair<IntPtr, Size>> outras)
        {
            this.pref = pref; this.m = m; this.janela = janela; this.w = w; this.h = h; this.reduzir = reduzir; this.previa = previa; this.outras = outras; grau = previa ? 1 : pref.qualidade == Qualidade.Economica ? 1 : pref.qualidade == Qualidade.Alta ? 0 : Lembrado(); Criar(); if (!previa && pref.qualidade == Qualidade.Automatica) Provar(); if (m.c.encerrada && !m.c.retrospectiva) { fim = Fim.Esperando; aposFim = esperaDoFim - 7; }
        }
        void Criar()
        {
            for (int volta = 0; ; volta++)
            {
                try { Stopwatch s = Stopwatch.StartNew(); sala = new Sala(janela, w, h, m.c, pref, reduzir, grau, previa ? 2 : 0); grau = sala.grau; notas += "sala " + s.ElapsedMilliseconds + " ms (" + sala.marcas + "); "; s.Restart(); if (outras != null) foreach (KeyValuePair<IntPtr, Size> o in outras) sala.Espelhar(o.Key, o.Value.Width, o.Value.Height); sala.comEntrada = !previa; sala.Aquecer(); notas += "terreno " + s.ElapsedMilliseconds + " ms; "; return; }
                catch (Exception e) { Cofre.Anotar(e); if (sala != null) { try { sala.Dispose(); } catch (Exception) { } sala = null; } if (volta >= 3) throw; if (volta == 1) Environment.SetEnvironmentVariable("FORMIGUEIRO_SEM_PLACA", "1"); Thread.Sleep(300 * (volta + 1)); }
            }
        }
        /// <summary>Mede alguns quadros ainda no escuro e desce a qualidade se a placa não der conta.</summary>
        void Provar()
        {
            while (grau < 3) { sala.comEntrada = false; Stopwatch s = new Stopwatch(); double melhor = 1e9; for (int i = 0; i < 6; i++) { s.Restart(); sala.Quadro(0, 0); sala.p.Esperar(); if (i > 1) melhor = Math.Min(melhor, s.Elapsed.TotalMilliseconds); } sala.comEntrada = true; notas += string.Format(CultureInfo.InvariantCulture, "qualidade {0}: {1:0.0} ms; ", grau, melhor); if (melhor < (grau == 0 ? 27 : 45)) break; grau++; Refazer(); } Lembrar(grau);
        }
        // a qualidade que serviu da última vez, para não medir tudo de novo a cada abertura; vale por um mês
        static string ArqVideo { get { return Cofre.Arq("video.txt"); } }
        /// <summary>A qualidade que o protetor de tela escolheu neste computador, para o Visitar usar a mesma.</summary>
        public static int UltimoGrau() { try { int g; return File.Exists(ArqVideo) && int.TryParse(File.ReadAllText(ArqVideo).Split(' ')[0], out g) && g >= 0 && g <= 3 ? g : 0; } catch (Exception) { return 0; } }
        int Lembrado() { try { if (File.Exists(ArqVideo) && (DateTime.UtcNow - File.GetLastWriteTimeUtc(ArqVideo)).TotalDays < 30) { string[] q = File.ReadAllText(ArqVideo).Split(' '); int g; if (q.Length == 2 && q[1] == w + "x" + h && int.TryParse(q[0], out g) && g >= 0 && g <= 3) return g; } } catch (Exception) { } return 0; }
        void Lembrar(int g) { if (previa || g == Lembrado() && File.Exists(ArqVideo)) return; try { Directory.CreateDirectory(Cofre.Pasta); File.WriteAllText(ArqVideo, g + " " + w + "x" + h); } catch (Exception) { } }
        void Refazer() { m.pausado = false; if (sala != null) { try { sala.Dispose(); } catch (Exception e) { Cofre.Anotar(e); } sala = null; } Criar(); if (fim == Fim.Entrando || fim == Fim.Passando || fim == Fim.Saindo) { fim = Fim.Esperando; aposFim = esperaDoFim - 5; } }
        public void Redimensionar(int nw, int nh) { if (nw < 8 || nh < 8) return; w = nw; h = nh; sala.Redimensionar(w, h); }

        /// <summary>No limite, com a tela já preta: não há o que desenhar.</summary>
        public bool Dormindo { get { return m.noLimite && pref.aoLimite != AoLimite.Parado && sala.Apagada; } }
        /// <summary>Uma volta: o tempo que passou anda na colônia e vai para a tela.</summary>
        public void Quadro(double dt)
        {
            if (dt < 0) dt = 0; Stopwatch s = Stopwatch.StartNew(); vivo += dt; desdeQueda += dt; if (previa) Ensaiar(dt); else m.Avancar(dt); if (m.presa && m.Reabrir(pref, dt)) { m.pausado = true; if (m.aviso != null) sala.Dizer(new[] { m.aviso }, 10); sala.Trocar(m.c, delegate { m.pausado = false; }); } if (m.noLimite && pref.aoLimite != AoLimite.Parado) sala.Apagar(true);
            try { Encerramento(dt); if (vivo > 1.2 && resumoMostrado == null && !previa) Cumprimentar(); sala.Quadro((float)Math.Min(dt, .1), previa ? fracao : m.Fracao); }
            catch (FalhaVideo e) { Caiu(e); return; }
            catch (Exception e) { if (sala.g.perdida) { Caiu(e); return; } if (++erros > 5) throw; Cofre.Anotar(e); return; }
            if (sala.g.perdida) { Caiu(null); return; } if (rebaixar && sala.Apagada) { rebaixar = false; grau++; Refazer(); Lembrar(grau); } Ritmar(s.Elapsed.TotalSeconds, dt);
        }
        int erros; double resto; float fracao;
        /// <summary>A prévia usa uma cópia só na memória: anda, mas nunca é gravada.</summary>
        void Ensaiar(double dt) { resto += Math.Min(dt, .25); while (resto >= .1) { resto -= .1; m.c.Passo(DateTime.Now, 1, pref.aranha == OpAranha.Sem); } fracao = (float)(resto / .1); }
        void Caiu(Exception e) { if (e != null) Cofre.Anotar(e); if (desdeQueda < 60) quedas++; else quedas = 1; desdeQueda = 0; if (quedas > 4) Environment.SetEnvironmentVariable("FORMIGUEIRO_SEM_PLACA", "1"); if (quedas > 8) throw new Exception("a placa de vídeo não voltou", e); Refazer(); }
        /// <summary>Um monitor que chegou no meio da sessão passa a mostrar a mesma imagem.</summary>
        public void Acrescentar(KeyValuePair<IntPtr, Size> o) { foreach (KeyValuePair<IntPtr, Size> x in outras) if (x.Key == o.Key) return; outras.Add(o); try { sala.Espelhar(o.Key, o.Value.Width, o.Value.Height); } catch (Exception e) { Cofre.Anotar(e); } }
        void Cumprimentar() { List<string> l = new List<string>(); if (m.aviso != null) l.Add(m.aviso); if (pref.resumo && !m.c.encerrada) l.AddRange(Historia.Resumo(m.c, m.h, DateTime.Now)); resumoMostrado = string.Join("\n", l.ToArray()); if (l.Count > 0) sala.Dizer(l.ToArray(), 10); }

        // ==================================================================== o fim de uma colônia
        void Encerramento(double dt)
        {
            if (previa || m.noLimite || m.presa || m.diarioPreso || m.pausado) return; if (fim == Fim.Nada && m.c.encerrada && !m.c.retrospectiva) { fim = Fim.Esperando; aposFim = 0; }
            if (fim == Fim.Esperando) { aposFim += dt; if (aposFim < esperaDoFim) return; if (m.h == null || m.h.dias.Count < 2) { Visto(); return; } Passado p; try { p = new Passado(m.h); } catch (Exception e) { Cofre.Anotar(e); Visto(); return; } fim = Fim.Entrando; sala.Trocar(p.v, delegate { sala.passado = p; fim = Fim.Passando; }); }
            else if (fim == Fim.Passando && sala.passado.Acabou) { aposFim += dt; if (aposFim < esperaDoFim + 5) return; fim = Fim.Saindo; sala.Dizer(null, 0); sala.passado = null; sala.Trocar(m.c, Visto); }
        }
        void Visto()
        {
            fim = Fim.Visto; if (m.c.retrospectiva) return; m.c.retrospectiva = true; m.GravarDepois(); if (!m.escreve) return; Colonia copia = Cofre.Desempacotar(Cofre.Empacotar(m.c)); string arq = Album(copia.numero); retrato = new Thread(delegate() { try { Sala.Retrato(copia, arq); } catch (Exception e) { Cofre.Anotar(e); } }) { IsBackground = true, Priority = ThreadPriority.BelowNormal }; retrato.Start();
        }
        Thread retrato;   // a imagem final usa a placa de vídeo por conta própria: quem fecha espera por ela
        /// <summary>A imagem final de cada colônia, para o Livro.</summary>
        public static string Album(int numero) { return Cofre.Arq("colonia-" + numero + ".jpg"); }

        // ==================================================================== ritmo
        /// <summary>60 quadros por segundo quando sobra folga; senão, 30 estáveis. Na bateria e sem placa de vídeo, 15.</summary>
        void Ritmar(double gasto, double dt)
        {
            if (bateria || sala.g.semPlaca || previa) { Intervalo = sala.g.semPlaca ? Math.Max(1 / 15.0, Math.Min(.25, gasto * 1.5)) : 1 / 15.0; ocupado = contado = 0; quadros = 0; return; } if (Intervalo > .05) Intervalo = 1 / 30.0; if (m.noLimite) { Intervalo = 1 / 30.0; return; }
            ocupado += gasto; contado += dt; quadros++; if (contado < 4) return; double media = ocupado / quadros, cpu = Processo(contado); if (Intervalo < .02 ? media > .0135 || cpu > .10 : false) { Intervalo = 1 / 30.0; trocasDeRitmo++; } else if (Intervalo > .02 && trocasDeRitmo < 3 && media < .0100 && cpu < .045 && vivo > 8) Intervalo = 1 / 60.0;
            if (Intervalo > .02 && media > .040 && grau < 3 && pref.qualidade == Qualidade.Automatica && vivo > 12 && !rebaixar) { rebaixar = true; sala.Apagar(true); } ultimaMedia = media; ultimaCpu = cpu; ocupado = contado = 0; quadros = 0;
        }
        public double ultimaMedia, ultimaCpu;
        double Processo(double seg) { double t = Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds, d = t - cpuAntes; bool primeira = cpuAntes == 0; cpuAntes = t; return primeira ? 0 : d / seg / Environment.ProcessorCount; }
        public void Dispose() { try { if (sala != null) sala.Dispose(); } finally { sala = null; if (retrato != null) retrato.Join(10000); } }
    }
}

// A terra que continua nos outros monitores: uma paisagem sem ninho, fotografada de vez em quando com a luz da hora. Entre uma foto e outra não gasta a placa de vídeo.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Formigueiro
{
    sealed class Extensao
    {
        /// <summary>De quantos em quantos minutos a luz é refeita.</summary>
        const double Minutos = 10;
        readonly List<Janela> janelas; readonly long semente; readonly Preferencias pref; readonly Func<bool> parar, apagada; readonly Func<float> brilho; readonly Thread linha; public string notas = "";

        /// <summary>janelas: as que recebem a terra. A lista é lida só na linha das janelas.</summary>
        public Extensao(List<Janela> janelas, long semente, Preferencias pref, Func<bool> parar, Func<bool> apagada, Func<float> brilho)
        {
            this.janelas = janelas; this.semente = semente; this.pref = pref; this.parar = parar; this.apagada = apagada; this.brilho = brilho; linha = new Thread(Cuidar) { Name = "terra", IsBackground = true, Priority = ThreadPriority.BelowNormal }; linha.SetApartmentState(ApartmentState.MTA); linha.Start();
        }
        /// <summary>Espera a foto em andamento acabar, para a placa de vídeo ser devolvida antes de o programa sair.</summary>
        public void Esperar(int ms) { linha.Join(ms); }

        void Cuidar()
        {
            Dictionary<Janela, Size> feitas = new Dictionary<Janela, Size>(); Stopwatch idade = Stopwatch.StartNew(); int falhas = 0; bool escura = false; float luz = 1; Dormir(3000); while (!parar())
            {
                try
                {
                    if (apagada()) { if (!escura) { escura = true; foreach (Janela j in Abertas()) Entregar(j, null); } Dormir(500); continue; }
                    if (escura || idade.Elapsed.TotalMinutes > Minutos || Math.Abs(brilho() - luz) > .15f) { escura = false; luz = brilho(); feitas.Clear(); idade.Restart(); }
                    List<Janela> js = Abertas(); for (int i = 0; i < js.Count && !parar(); i++)
                    {
                        Size t = js[i].area.Size, f; if (feitas.TryGetValue(js[i], out f) && f == t) continue; Stopwatch s = Stopwatch.StartNew(); Bitmap b = Fotografar(semente + 101 * (janelas.IndexOf(js[i]) + 1), pref, t.Width, t.Height, luz, null); feitas[js[i]] = t; notas += "terra " + s.ElapsedMilliseconds + " ms; "; Entregar(js[i], b);
                    }
                }
                catch (Exception e) { Cofre.Anotar(e); if (++falhas >= 3) return; Dormir(5000); }   // sem a terra, o outro monitor fica preto, como na opção Apagar
                Dormir(1000);
            }
        }
        void Dormir(int ms) { for (int i = 0; i < ms && !parar(); i += 100) Thread.Sleep(100); }
        List<Janela> Abertas() { List<Janela> l = new List<Janela>(); if (!parar()) janelas[0].Invoke((MethodInvoker)delegate { for (int i = 1; i < janelas.Count; i++) if (janelas[i].Visible) l.Add(janelas[i]); }); return l; }
        void Entregar(Janela j, Bitmap b) { if (parar()) { if (b != null) b.Dispose(); return; } j.BeginInvoke((MethodInvoker)delegate { j.Paisagem(b); }); }

        /// <summary>Desenha um pedaço de terra sem ninho, sem janela. quando: hora universal fixa, só para os testes.</summary>
        public static Bitmap Fotografar(long semente, Preferencias pref, int w, int h, float luz, DateTime? quando)
        {
            Colonia c = new Colonia(semente, 1, "", DateTime.Now); c.rainha.x = -4000; using (Sala s = new Sala(IntPtr.Zero, w, h, c, pref, true, 1, 1)) { s.pal.comPlaca = false; return s.Paisagem(luz, quando); }
        }
    }
}

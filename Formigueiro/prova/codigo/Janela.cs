// Janela comum da prova. Mostra as duas cenas em rodízio até a pessoa assumir o controle pelo teclado.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Formigueiro
{
    sealed class Janela : Form
    {
        const string Ajuda = "Espaço: troca de cena   |   1, 2, 3: longe, perto, muito perto   |   A: automático   |   F11: tela cheia   |   Esc: fecha";
        // rodízio: cena, aproximação e duração em segundos
        static readonly float[] Roteiro = { 0, 12, 14, 0, 20, 14, 1, 12, 14, 1, 20, 14, 1, 6, 12, 0, 6, 12 };
        readonly Label aviso = new Label(); readonly Panel tela = new Panel(); Gpu g; Pintor p; Cena[] cenas; volatile bool pronta; volatile Exception falha; int cena, passo; float zoom = 12, resta = 14, clarao; bool auto = true, fechada;
        Janela()
        {
            Text = "Formigueiro - prova de realismo"; ClientSize = new Size(1600, 900); StartPosition = FormStartPosition.CenterScreen; BackColor = Color.Black; KeyPreview = true; try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            aviso.Dock = DockStyle.Fill; aviso.TextAlign = ContentAlignment.MiddleCenter; aviso.ForeColor = Color.FromArgb(200, 170, 140); aviso.Font = new Font("Segoe UI", 14); aviso.Text = "Preparando a terra e as formigas. Leva uns 10 segundos.\n\n" + Ajuda.Replace("   |   ", "\n"); tela.Dock = DockStyle.Fill; tela.Visible = false; Controls.Add(aviso); Controls.Add(tela);
        }
        protected override void OnFormClosed(FormClosedEventArgs e) { fechada = true; base.OnFormClosed(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F11) { bool cheia = FormBorderStyle != FormBorderStyle.None; WindowState = FormWindowState.Normal; FormBorderStyle = cheia ? FormBorderStyle.None : FormBorderStyle.Sizable; if (cheia) WindowState = FormWindowState.Maximized; }
            else if (e.KeyCode == Keys.Space) { auto = false; Ir(1 - cena, zoom); } else if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) { auto = false; Ir(cena, 6); } else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) { auto = false; Ir(cena, 12); } else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3) { auto = false; Ir(cena, 20); } else if (e.KeyCode == Keys.A) { auto = true; resta = 0; }
            e.Handled = e.SuppressKeyPress = true;
        }
        void Ir(int c, float z) { cena = c; zoom = z; clarao = 0; if (pronta) cenas[c].Cortar(); }
        void Preparar()
        {
            try { p = new Pintor(g, 1920, 1080, null, 3072); CorpoGpu corpo = new CorpoGpu(p, 0); Cena a = null, b = null; System.Threading.Tasks.Parallel.Invoke(delegate { a = new Subsolo(p, corpo); }, delegate { b = new Noite(p, corpo); }); cenas = new[] { a, b }; foreach (Cena c in cenas) { for (int i = 0; i < 60; i++) c.Avancar(1 / 60f); c.Cortar(); } pronta = true; }
            catch (Exception e) { falha = e; }
        }
        [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
        // temporizador de alta precisão: não depende da resolução do relógio do Windows, que muda quando a janela fica atrás de outra
        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern IntPtr CreateWaitableTimerEx(IntPtr seg, string nome, uint tipo, uint acesso);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool SetWaitableTimer(IntPtr h, ref long quando, int periodo, IntPtr f, IntPtr arg, bool acorda);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        static readonly IntPtr relogio = CreateWaitableTimerEx(IntPtr.Zero, null, 2, 0x1F0003);
        static void Esperar(double s) { long q = -(long)(s * 1e7); if (relogio == IntPtr.Zero || !SetWaitableTimer(relogio, ref q, 0, IntPtr.Zero, IntPtr.Zero, false)) Thread.Sleep(1); else WaitForSingleObject(relogio, 50); }
        public static bool medir;
        public static void Abrir()
        {
            double tEsp = 0, tQua = 0, fim0 = 0;
            timeBeginPeriod(1);
            Application.EnableVisualStyles(); Janela j = new Janela(); j.Show(); Application.DoEvents(); j.g = new Gpu(j.tela.Handle, 1920, 1080, false); Thread t = new Thread(j.Preparar) { IsBackground = true }; t.Start(); Stopwatch s = Stopwatch.StartNew(); double antes = 0, conta = 0; int quadros = 0;
            while (!j.fechada)
            {
                Application.DoEvents(); if (j.fechada) break; if (j.falha != null) { MessageBox.Show(j, "Não consegui preparar a cena.\n\n" + j.falha.Message, "Formigueiro"); break; } if (!j.pronta || j.WindowState == FormWindowState.Minimized) { Thread.Sleep(15); antes = s.Elapsed.TotalSeconds; continue; }
                if (!j.tela.Visible) { j.tela.Visible = true; j.aviso.Visible = false; } double agora = s.Elapsed.TotalSeconds, dt = agora - antes; if (dt < 1 / 60.0 - .0002) { if (dt < 1 / 60.0 - .0015) Esperar(1 / 60.0 - .001 - dt); else Thread.SpinWait(200); continue; } antes = agora; dt = Math.Min(dt, .05); j.clarao = Math.Min(1, j.clarao + (float)dt * 1.6f);
                if (j.auto) { j.resta -= (float)dt; if (j.resta <= 0) { j.passo = (j.passo + 1) % (Roteiro.Length / 3); j.Ir((int)Roteiro[j.passo * 3], Roteiro[j.passo * 3 + 1]); j.resta = Roteiro[j.passo * 3 + 2]; } }
                j.cenas[j.cena].Avancar((float)dt); Olhar o = j.cenas[j.cena].Desenhar(j.zoom, 16 / 9f); o.exposicao *= R.S(0, 1, j.auto ? Math.Min(j.clarao, j.resta * 1.6f) : j.clarao); j.p.Quadro(o, true); int hr = j.g.Apresentar(0); if (hr < 0) { MessageBox.Show(j, "A placa de vídeo parou de responder. Abra a prova de novo.", "Formigueiro"); break; }
                tEsp += agora - fim0; double f1 = s.Elapsed.TotalSeconds; tQua += f1 - agora; fim0 = f1; quadros++; if (agora - conta > 1) { j.Text = "Formigueiro - prova de realismo   |   " + Ajuda + "   |   " + Math.Round(quadros / (agora - conta)) + " quadros/s"; if (medir) Console.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} quadros{3}; por quadro: {1:0.0} ms desenhando, {2:0.0} ms esperando a vez", quadros, tQua / quadros * 1000, tEsp / quadros * 1000, GetForegroundWindow() == j.Handle ? ", na frente" : ", atras de outra")); tQua = tEsp = 0; conta = agora; quadros = 0; }
            }
            t.Join(20000); if (j.p != null) j.p.Dispose(); j.g.Dispose();
        }
    }
}

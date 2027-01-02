// O protetor em tela cheia e a prévia do painel do Windows. A janela responde às pessoas; o desenho roda em outra linha de execução.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Formigueiro
{
    /// <summary>Janela preta sem borda, uma por monitor.</summary>
    sealed class Janela : Form
    {
        public Rectangle area { get; set; } readonly bool discreta; public event Action<int, IntPtr, IntPtr> Aviso; public Func<int, IntPtr, bool> encerrando; public Action<string> mexeu;
        public Janela(Rectangle area, bool discreta) { this.area = area; this.discreta = discreta; FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None; BackColor = Color.Black; Text = "Formigueiro"; Bounds = area; SetStyle(ControlStyles.Opaque, false); KeyPreview = true; }
        protected override bool ShowWithoutActivation { get { return discreta; } }
        protected override CreateParams CreateParams { get { CreateParams p = base.CreateParams; p.ExStyle |= discreta ? 0x08000080 : 0x88; return p; } }
        Bitmap paisagem, chegando; float quanto; System.Windows.Forms.Timer fusao;
        /// <summary>Põe uma imagem parada na janela, surgindo aos poucos. Nula: volta ao preto.</summary>
        public void Paisagem(Bitmap b)
        {
            if (IsDisposed) { if (b != null) b.Dispose(); return; } if (b == null) { Assentar(); if (paisagem != null) paisagem.Dispose(); paisagem = null; Invalidate(); return; }
            Assentar(); chegando = b; quanto = 0; DoubleBuffered = true; if (fusao == null) { fusao = new System.Windows.Forms.Timer { Interval = 50 }; fusao.Tick += delegate { quanto += .04f; if (quanto >= 1) Assentar(); Invalidate(); }; } fusao.Start();
        }
        void Assentar() { if (fusao != null) fusao.Stop(); if (chegando == null) return; if (paisagem != null) paisagem.Dispose(); paisagem = chegando; chegando = null; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); Rectangle r = ClientRectangle; if (paisagem != null) e.Graphics.DrawImage(paisagem, r); if (chegando == null) return;
            using (System.Drawing.Imaging.ImageAttributes a = new System.Drawing.Imaging.ImageAttributes()) { a.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = quanto }); e.Graphics.DrawImage(chegando, r, 0, 0, chegando.Width, chegando.Height, GraphicsUnit.Pixel, a); }
        }
        protected override void Dispose(bool tudo) { if (tudo) { if (fusao != null) fusao.Dispose(); if (chegando != null) chegando.Dispose(); if (paisagem != null) paisagem.Dispose(); chegando = paisagem = null; } base.Dispose(tudo); }
        protected override void OnShown(EventArgs e) { base.OnShown(e); Ajustar(); }
        public void Ajustar() { Win.SetWindowPos(Handle, new IntPtr(discreta ? 1 : -1), area.X, area.Y, area.Width, area.Height, discreta ? 0x10u : 0u); }
        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case 0x112: { int c = m.WParam.ToInt32() & 0xFFF0; if (c == 0xF140) { m.Result = IntPtr.Zero; return; } break; }   // outro pedido de protetor de tela: já somos ele
                case 0x20: if (!discreta) { Cursor.Current = null; SetCursor(IntPtr.Zero); m.Result = new IntPtr(1); return; } break;
                case 0x218: if (Aviso != null) Aviso(m.Msg, m.WParam, m.LParam); m.Result = new IntPtr(1); return;
                case 0x7E: if (Aviso != null) Aviso(m.Msg, m.WParam, m.LParam); break;
                case 0x11: m.Result = new IntPtr(1); return;
                case 0x16: if (m.WParam != IntPtr.Zero && encerrando != null) encerrando(m.Msg, m.WParam); break;
                case 0x100: case 0x104: Mexeu("tecla"); return;
                case 0x201: case 0x204: case 0x207: case 0x20B: Mexeu("clique"); return;
                case 0x20A: case 0x20E: Mexeu("roda"); return;
                case 0x240: case 0x246: Mexeu("toque"); break;
                case 0x200: Mexeu("mouse"); break;
            }
            base.WndProc(ref m);
        }
        void Mexeu(string o) { if (mexeu != null) mexeu(o); }
        [DllImport("user32.dll")] static extern IntPtr SetCursor(IntPtr c);
    }

    sealed class Protetor : ApplicationContext
    {
        readonly Preferencias pref = Preferencias.Ler(); readonly List<Janela> janelas = new List<Janela>(); readonly Janela palco; readonly Stopwatch desde = Stopwatch.StartNew(); readonly int medir; readonly Rectangle? canto; readonly bool espelhar, continuar; Extensao terra; readonly System.Windows.Forms.Timer vigia = new System.Windows.Forms.Timer { Interval = 1000 }; Thread desenho; Point? inicio;
        volatile bool fechando, apagado, bateria, noLimite, salvar; volatile int novoW, novoH; object alcaPalco; readonly ManualResetEvent salvou = new ManualResetEvent(false); string motivo = ""; double fechouEm; Exception falha;

        /// <summary>O desenho usa poucos milissegundos por quadro, mas precisa deles na hora: com prioridade baixa, qualquer outro programa trabalhando fazia a imagem engasgar. Quem cede a vez são as tarefas de fundo, na Oficina.</summary>
        public const ThreadPriority Prioridade = ThreadPriority.AboveNormal;
        /// <summary>medir: segundos de um teste discreto, atrás das outras janelas; 0 é o uso normal.</summary>
        public static void Rodar(int medir, Rectangle? canto, Rectangle? outro, Rectangle? depois)
        {
            using (Mutex so = new Mutex(false, "Local\\Formigueiro.Tela" + (medir > 0 ? ".Teste" : "")))
            {
                bool meu; try { meu = so.WaitOne(8000); } catch (AbandonedMutexException) { meu = true; } if (!meu) return;
                try { Application.Run(new Protetor(medir, canto, outro, depois)); } finally { so.ReleaseMutex(); }
            }
        }
        Protetor(int medir, Rectangle? canto, Rectangle? outro, Rectangle? depois)
        {
            this.medir = medir; this.canto = canto;
            Screen dono = Win.Monitor(pref.monitor); palco = Abrir(canto ?? dono.Bounds); alcaPalco = palco.Handle; if (medir == 0 || canto == null) foreach (Screen s in Screen.AllScreens) if (s.DeviceName != dono.DeviceName) Abrir(s.Bounds); if (outro != null) Abrir(outro.Value); espelhar = pref.outros == Outros.Espelhar; continuar = pref.outros == Outros.Terra;   /* mesmo com um monitor só: outro pode chegar no meio */ if (medir == 0) { palco.Activate(); Cursor.Hide(); }
            novoW = palco.area.Width; novoH = palco.area.Height; bateria = Win.NaBateria; Win.AvisarMonitor(palco.Handle); vigia.Tick += delegate { Vigiar(); }; vigia.Start(); Vigiar(); desenho = new Thread(Desenhar) { Name = "desenho", IsBackground = true, Priority = Prioridade }; desenho.SetApartmentState(ApartmentState.MTA); desenho.Start(palco.Handle);
            if (depois != null) { System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 6000 }; t.Tick += delegate { t.Dispose(); if (!fechando) Chegou(depois.Value); }; t.Start(); }   // faz de conta que um monitor chegou: só para os testes
        }
        /// <summary>Abre a janela de um monitor ligado no meio da sessão. Para espelhar, quem prepara a imagem é a linha do desenho.</summary>
        void Chegou(Rectangle a) { Janela j = Abrir(a); if (espelhar) lock (chegadas) chegadas.Enqueue(new KeyValuePair<IntPtr, Size>(j.Handle, a.Size)); }
        readonly Queue<KeyValuePair<IntPtr, Size>> chegadas = new Queue<KeyValuePair<IntPtr, Size>>();
        Janela Abrir(Rectangle a) { Janela j = new Janela(a, medir > 0); j.mexeu = Mexeu; j.Aviso += Avisado; j.encerrando = delegate { fechando = true; desenho.Join(4500); return true; }; j.FormClosed += delegate { Fechar("janela fechada"); }; janelas.Add(j); j.Show(); j.Ajustar(); return j; }

        // ==================================================================== quem usa o computador
        void Mexeu(string o)
        {
            if (medir > 0 && canto == null) return; if (desde.ElapsedMilliseconds < 1000) { inicio = null; return; } if (o == "mouse") { Point p = Cursor.Position; if (inicio == null) { inicio = p; return; } if (Math.Abs(p.X - inicio.Value.X) <= 10 && Math.Abs(p.Y - inicio.Value.Y) <= 10) return; } Fechar(o);
        }
        /// <summary>Some da tela na hora; gravar a colônia fica para depois.</summary>
        void Fechar(string porque)
        {
            if (fechando) return; fechando = true; motivo = porque; fechouEm = desde.Elapsed.TotalMilliseconds; vigia.Stop(); foreach (Janela j in janelas) j.Hide(); if (medir == 0) Cursor.Show(); Win.SegurarTela(false); fechouEm = desde.Elapsed.TotalMilliseconds - fechouEm;
        }
        void Acabou() { vigia.Stop(); foreach (Janela j in janelas) j.Hide(); if (medir > 0) Relatar(); ExitThread(); }
        void Vigiar() { bateria = Win.NaBateria; if (fechando) return; Win.SegurarTela(pref.telaLigada && !bateria && !noLimite && medir == 0); if (medir > 0 && desde.Elapsed.TotalSeconds > medir) Fechar("fim da medição"); }
        void Avisado(int m, IntPtr a, IntPtr b)
        {
            if (m == 0x7E) { palco.BeginInvoke((MethodInvoker)Reposicionar); return; } int t = a.ToInt32();
            if (t == 0x8013) { int valor = Marshal.ReadInt32(b, 20); apagado = valor == 0; } else if (t == 4) { salvou.Reset(); salvar = true; salvou.WaitOne(1800); } else if (t == 0xA) bateria = Win.NaBateria;
        }
        void Reposicionar()
        {
            if (fechando || canto != null) return; Screen[] ss = Screen.AllScreens; Screen dono = Win.Monitor(pref.monitor); palco.area = dono.Bounds; palco.Ajustar(); novoW = palco.area.Width; novoH = palco.area.Height; List<Screen> resto = ss.Where(s => s.DeviceName != dono.DeviceName).ToList(); for (int i = 1; i < janelas.Count; i++) if (i - 1 < resto.Count) { janelas[i].area = resto[i - 1].Bounds; janelas[i].Ajustar(); janelas[i].Show(); } else janelas[i].Hide(); for (int i = janelas.Count - 1; i < resto.Count; i++) Chegou(resto[i].Bounds);
        }

        // ==================================================================== desenho
        Sessao s; double primeira; int quadros, lentos; double pior, soma; readonly List<string> amostras = new List<string>(); string notas = ""; long passos;
        void Desenhar(object alca)
        {
            Motor m = null; try
            {
                notas = "janela " + desde.ElapsedMilliseconds + " ms, processo " + (int)(DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMilliseconds; m = Motor.Abrir(pref, delegate { return DateTime.Now; }, true); notas += ", colônia aberta aos " + desde.ElapsedMilliseconds + "; "; List<KeyValuePair<IntPtr, Size>> outras = new List<KeyValuePair<IntPtr, Size>>(); if (espelhar) palco.Invoke((MethodInvoker)delegate { for (int i = 1; i < janelas.Count; i++) outras.Add(new KeyValuePair<IntPtr, Size>(janelas[i].Handle, janelas[i].area.Size)); }); int w = novoW, h = novoH; long ini = m.c.passo;
                if (!fechando) { bool menos = pref.movimento == Mov.Sim || pref.movimento == Mov.Windows && Win.MenosMovimento; s = new Sessao(pref, m, (IntPtr)alca, w, h, menos, false, outras); s.bateria = bateria; if (continuar) terra = new Extensao(janelas, m.c.semente, pref, delegate { return fechando; }, delegate { return apagado || s.Dormindo; }, delegate { Sala x = s.sala; return x == null ? 1 : x.Brilho; }); Laco(m, w, h); } passos = m.c.passo - ini; if (s != null) notas += s.notas + "qualidade final " + s.Grau + (s.sala != null ? ", " + s.sala.g.placa + (s.sala.g.semPlaca ? " pelo processador" : "") : "");
            }
            catch (Exception e) { falha = e; Cofre.Anotar(e); while (!fechando) Thread.Sleep(100); }   // sem desenho a tela fica preta, como qualquer protetor
            finally { try { if (m != null) m.Encerrar(); } catch (Exception e) { Cofre.Anotar(e); } Liberar(); try { palco.BeginInvoke((MethodInvoker)Acabou); } catch (InvalidOperationException) { } }
        }
        /// <summary>Encerra as tarefas de fundo e devolve a placa de vídeo antes de o programa sair. Vem depois de gravar: se algo falhar aqui, a colônia já está no disco.</summary>
        void Liberar() { if (terra != null) { terra.Esperar(6000); notas += "; " + terra.notas.TrimEnd(new[] { (char)59, (char)32 }); } if (s == null) return; double antes = desde.Elapsed.TotalMilliseconds; try { s.Dispose(); } catch (Exception e) { Cofre.Anotar(e); } notas += "; liberou em " + (int)(desde.Elapsed.TotalMilliseconds - antes) + " ms"; }
        void Laco(Motor m, int w, int h)
        {
            Stopwatch t = Stopwatch.StartNew(); double antes = t.Elapsed.TotalSeconds, amostra = 0; bool pediuApagar = false; while (!fechando)
            {
                if (salvar) { salvar = false; m.GravarJa(); salvou.Set(); } if (apagado || s.Dormindo) { if (s.Dormindo && !pediuApagar) { pediuApagar = true; noLimite = true; if (pref.aoLimite == AoLimite.DesligarMonitor && medir == 0) { palco.BeginInvoke((MethodInvoker)Vigiar); Win.DesligarMonitor((IntPtr)alcaPalco); } } Thread.Sleep(100); antes = t.Elapsed.TotalSeconds; continue; }
                double agora = t.Elapsed.TotalSeconds, falta = s.Intervalo - (agora - antes); if (falta > .0002) { Win.Esperar(falta); agora = t.Elapsed.TotalSeconds; } double dt = agora - antes; antes = agora; if (novoW != w || novoH != h) { w = novoW; h = novoH; s.Redimensionar(w, h); }
                if (espelhar) lock (chegadas) while (chegadas.Count > 0) s.Acrescentar(chegadas.Dequeue());
                s.bateria = bateria; noLimite = m.noLimite; s.Quadro(dt); if (quadros == 0) primeira = desde.Elapsed.TotalMilliseconds; quadros++; if (quadros > 90) { soma += dt; pior = Math.Max(pior, dt); if (dt > s.Intervalo * 2.2) lentos++; }
                if (medir > 0 && agora - amostra >= Math.Max(10, medir / 40.0)) { amostra = agora; Process p = Process.GetCurrentProcess(); amostras.Add(string.Format(CultureInfo.InvariantCulture, "{0,6:0} s: {1:0} quadros/s, {2:0.0} ms por quadro, processador {3:0.0}%, memória {4} MB, malhas {5}, {6}", agora, 1 / s.Intervalo, s.ultimaMedia * 1000, s.ultimaCpu * 100, p.WorkingSet64 >> 20, s.sala.p.lotes.Count, s.sala.dir.atual == null ? "" : s.sala.dir.atual.assunto.ToString())); }
            }
        }
        void Relatar()
        {
            try { List<string> l = new List<string> { string.Format(CultureInfo.InvariantCulture, "primeira imagem em {0:0} ms; {1} quadros, média {2:0.0} por segundo, pior {3:0} ms, {4} lentos; {5} passos; sumiu em {6:0} ms ({7}); {8}", primeira, quadros, soma > 0 ? (quadros - 90) / soma : 0, pior * 1000, lentos, passos, fechouEm, motivo, notas) }; if (falha != null) l.Add("FALHA: " + falha); l.AddRange(amostras); Directory.CreateDirectory(Cofre.Pasta); File.WriteAllLines(Cofre.Arq("medida.txt"), l.ToArray()); } catch (Exception e) { Cofre.Anotar(e); }
        }
    }

    /// <summary>A miniatura dentro do painel do Windows. Só lê; sem colônia salva, mostra uma de exemplo.</summary>
    static class Previa
    {
        sealed class Filha : NativeWindow { public Filha(IntPtr pai, int w, int h) { CreateHandle(new CreateParams { Parent = pai, Style = 0x50000000, Width = w, Height = h }); } }
        public static void Rodar(IntPtr pai)
        {
            Win.Ret r; if (!Win.IsWindow(pai) || !Win.GetClientRect(pai, out r) || r.r < 8 || r.b < 8) return; try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception) { } Filha f = new Filha(pai, r.r, r.b); Preferencias p = Preferencias.Ler(); p.resumo = false; p.enquadre = Enquadre.MaisPerto; p.escurecer = Escurecer.Nao; string av; Colonia c = null; try { c = Cofre.Abrir(false, out av); } catch (Exception) { } if (c == null || c.encerrada) c = Exemplo(p);
            using (Sessao s = new Sessao(p, new Motor { c = c, relogio = delegate { return DateTime.Now; } }, f.Handle, r.r, r.b, Win.MenosMovimento, true, null)) { Stopwatch t = Stopwatch.StartNew(); double antes = 0; while (Win.IsWindow(pai) && Win.IsWindow(f.Handle)) { Application.DoEvents(); double agora = t.Elapsed.TotalSeconds; s.Quadro(agora - antes); antes = agora; Win.Esperar(1 / 15.0 - (t.Elapsed.TotalSeconds - agora)); } }
        }
        public static Colonia Exemplo(Preferencias p) { byte[] v = Recursos.Bytes("exemplo.dat"); if (v != null) try { return Cofre.Desempacotar(v); } catch (Exception e) { Cofre.Anotar(e); } return Motor.NovaColonia(p.nome, DateTime.Now); }
    }
}

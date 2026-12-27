// O modo Visitar: o formigueiro em janela, com o tempo parado. Aproximar, arrastar, ver a história passar, guardar uma foto e folhear o Livro das Colônias.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WF = System.Windows.Forms;

namespace Formigueiro
{
    sealed class Visitar : Window
    {
        /// <summary>O painel onde a placa de vídeo desenha.</summary>
        sealed class Vidraca : WF.Control { public Vidraca() { SetStyle(WF.ControlStyles.Opaque | WF.ControlStyles.UserPaint | WF.ControlStyles.AllPaintingInWmPaint | WF.ControlStyles.Selectable, true); BackColor = System.Drawing.Color.Black; } protected override bool IsInputKey(WF.Keys k) { return true; } }
        enum Modo { Ninho, Superficie, Passeio }

        readonly Preferencias pref = Preferencias.Ler(); readonly Vidraca tela = new Vidraca(); readonly WindowsFormsHost dono; readonly TextBlock titulo, estado, dica; readonly StackPanel fatos; readonly ToggleButton bNinho, bChao, bPasseio; readonly Button bFoto, bHistoria, bLivro, bTocar, bHoje; readonly Slider tempo; readonly DockPanel barra; readonly TextBlock carregando; readonly Slider zoomer;
        Colonia c; Historia h; Sala sala; bool exemplo, mexendo, trocando; Modo modo = Modo.Ninho; readonly Stopwatch relogio = Stopwatch.StartNew(); double antes; int quadros;
        // onde a pessoa quer estar e onde a câmera já chegou
        float zoom = 1, alvoZoom = 1; V3 centro, alvoCentro; Point? arrasto; int falhas, largura, altura; float minimo = 1;

        public static void Abrir() { Application a = new Application(); a.DispatcherUnhandledException += delegate(object o, DispatcherUnhandledExceptionEventArgs e) { Cofre.Anotar(e.Exception); }; a.Run(new Visitar()); }
        public Visitar()
        {
            Title = "Visitar a colônia"; Rect area = SystemParameters.WorkArea; Width = Math.Min(1480, area.Width * .9); Height = Math.Min(900, area.Height * .9); MinWidth = 900; MinHeight = 520; WindowStartupLocation = WindowStartupLocation.CenterScreen; Estilo.Vestir(this); Grid g = new Grid(); Content = g; g.RowDefinitions.Add(new RowDefinition()); g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(292) });
            Border fundo = new Border { Background = Estilo.Cor(0x120C08) }; g.Children.Add(fundo); carregando = new TextBlock { Text = "Abrindo o ninho…", Foreground = Estilo.Cor(0xD8C4B0), FontSize = 18, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, MaxWidth = 520 }; g.Children.Add(carregando); dono = new WindowsFormsHost { Child = tela, Visibility = Visibility.Hidden, Background = Brushes.Black }; g.Children.Add(dono);

            StackPanel lado = new StackPanel { Margin = new Thickness(20, 18, 18, 12) }; ScrollViewer rola = new ScrollViewer { Content = lado, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; Grid.SetColumn(rola, 1); g.Children.Add(rola); titulo = Estilo.Texto("", 22, Estilo.Tinta, true); lado.Children.Add(titulo); estado = Estilo.Texto("", 14, Estilo.Fraca); estado.Margin = new Thickness(0, 2, 0, 10); lado.Children.Add(estado); fatos = new StackPanel(); lado.Children.Add(fatos);

            barra = new DockPanel { Margin = new Thickness(16, 10, 16, 0), Visibility = Visibility.Collapsed }; Grid.SetRow(barra, 1); Grid.SetColumnSpan(barra, 2); g.Children.Add(barra); bTocar = Estilo.Botao("Pausar"); bTocar.MinWidth = 96; bTocar.Click += delegate { Tocar(); }; DockPanel.SetDock(bTocar, Dock.Left); barra.Children.Add(bTocar); bHoje = Estilo.Botao("Voltar para hoje"); bHoje.Click += delegate { Hoje(); }; DockPanel.SetDock(bHoje, Dock.Right); barra.Children.Add(bHoje); tempo = new Slider { Minimum = 0, Maximum = 1, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 14, 0), IsMoveToPointEnabled = true, SmallChange = .01, LargeChange = .05 }; System.Windows.Automation.AutomationProperties.SetName(tempo, "Tempo da colônia"); tempo.ValueChanged += delegate { if (!mexendo && sala != null && sala.passado != null) { sala.passado.pausado = true; bTocar.Content = "Continuar"; sala.passado.Ir(tempo.Value); } }; barra.Children.Add(tempo);

            DockPanel pe = new DockPanel { Margin = new Thickness(16, 10, 16, 14), LastChildFill = false }; Grid.SetRow(pe, 2); Grid.SetColumnSpan(pe, 2); g.Children.Add(pe); bNinho = Estilo.Aba("O ninho", "Vê o corte da terra, com galerias e jardins"); bChao = Estilo.Aba("A superfície", "Vê a trilha e as cortadeiras do lado de fora"); bPasseio = Estilo.Aba("Passeio", "A câmera escolhe sozinha o que mostrar, como no protetor de tela"); bNinho.Click += delegate { Ir(Modo.Ninho); }; bChao.Click += delegate { Ir(Modo.Superficie); }; bPasseio.Click += delegate { Ir(Modo.Passeio); }; foreach (ToggleButton b in new[] { bNinho, bChao, bPasseio }) pe.Children.Add(b);
            zoomer = new Slider { Minimum = 0, Maximum = 1, Width = 130, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 4, 0), IsMoveToPointEnabled = true, ToolTip = "Aproximar" }; System.Windows.Automation.AutomationProperties.SetName(zoomer, "Aproximar"); zoomer.ValueChanged += delegate { if (!mexendo) Aproximar((float)Math.Pow(20 / Minimo, zoomer.Value) * Minimo, .5, .5); }; pe.Children.Add(zoomer); dica = Estilo.Texto("", 12.5, Estilo.Fraca); dica.VerticalAlignment = VerticalAlignment.Center; dica.Margin = new Thickness(8, 0, 0, 0); pe.Children.Add(dica); SizeChanged += delegate { dica.Visibility = ActualWidth < 1130 ? Visibility.Collapsed : Visibility.Visible; };
            bLivro = Estilo.Botao("Livro das Colônias"); bFoto = Estilo.Botao("Salvar imagem"); bHistoria = Estilo.Botao("Ver a história", true); foreach (Button b in new[] { bLivro, bFoto, bHistoria }) { b.Margin = new Thickness(8, 0, 0, 0); b.IsEnabled = false; DockPanel.SetDock(b, Dock.Right); pe.Children.Add(b); } bLivro.Click += delegate { AbrirLivro(); }; bFoto.Click += delegate { Foto(); }; bHistoria.Click += delegate { Contar(h); };

            tela.MouseWheel += delegate(object o, WF.MouseEventArgs e) { Aproximar(alvoZoom * (float)Math.Pow(1.18, e.Delta / 120.0), e.X / (double)tela.Width, e.Y / (double)tela.Height); }; tela.MouseEnter += delegate { if (IsActive) tela.Focus(); }; tela.MouseDown += delegate(object o, WF.MouseEventArgs e) { tela.Focus(); arrasto = new Point(e.X, e.Y); tela.Cursor = WF.Cursors.SizeAll; }; tela.MouseUp += delegate { arrasto = null; tela.Cursor = WF.Cursors.Hand; }; tela.Cursor = WF.Cursors.Hand;
            tela.MouseMove += delegate(object o, WF.MouseEventArgs e) { if (arrasto == null) return; Arrastar(e.X - arrasto.Value.X, e.Y - arrasto.Value.Y); arrasto = new Point(e.X, e.Y); }; tela.MouseDoubleClick += delegate(object o, WF.MouseEventArgs e) { Aproximar(alvoZoom < 3 ? 6 : alvoZoom < 10 ? 14 : Minimo, e.X / (double)tela.Width, e.Y / (double)tela.Height); }; tela.KeyDown += delegate(object o, WF.KeyEventArgs e) { Tecla(e.KeyCode); e.Handled = true; };
            ContentRendered += delegate { Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)Comecar); }; Closed += delegate { CompositionTarget.Rendering -= Quadro; if (sala != null) { Sala s = sala; sala = null; try { s.Dispose(); } catch (Exception x) { Cofre.Anotar(x); } } }; Ir(Modo.Ninho);
        }

        // ==================================================================== abrir
        void Comecar()
        {
            try
            {
                string aviso = null; try { c = Cofre.Abrir(false, out aviso); } catch (VersaoNova x) { carregando.Text = x.Message + " Atualize o programa para visitar a colônia."; return; }
                if (c == null) { c = Previa.Exemplo(pref); exemplo = true; } else h = Historia.Ler(c.numero); CriarSala(); Contar_(aviso); dono.Visibility = Visibility.Visible; carregando.Visibility = Visibility.Collapsed; bFoto.IsEnabled = true; bLivro.IsEnabled = true; bHistoria.IsEnabled = h != null && h.dias.Count >= 2; antes = relogio.Elapsed.TotalSeconds; CompositionTarget.Rendering += Quadro; tela.Focus();
            }
            catch (Exception x) { Cofre.Anotar(x); carregando.Text = "Não consegui abrir o formigueiro neste computador. O motivo ficou anotado em " + Cofre.Arq("erros.txt") + "."; }
        }
        void CriarSala() { int w = Math.Max(16, tela.Width), a = Math.Max(16, tela.Height); sala = new Sala(tela.Handle, w, a, c, pref, true, pref.qualidade == Qualidade.Economica ? 1 : pref.qualidade == Qualidade.Alta ? 0 : Sessao.UltimoGrau()) { escurece = false }; largura = w; altura = a; if (modo == Modo.Ninho) alvoZoom = zoom = Minimo; if (modo != Modo.Passeio) { Enquadrar(0); sala.livre = plano; sala.pal.Preparar(plano, true); sala.of.Terminar(); } }

        // ==================================================================== um quadro
        void Quadro(object o, EventArgs e)
        {
            if (sala == null) return; double agora = relogio.Elapsed.TotalSeconds, dt = agora - antes; if (dt < (sala.g.semPlaca || Win.NaBateria ? .066 : .0155) || WindowState == WindowState.Minimized) return; antes = agora; dt = Math.Min(dt, .1);
            try
            {
                if (tela.Width != largura || tela.Height != altura) { bool todo = zoom <= minimo * 1.001f; largura = tela.Width; altura = tela.Height; if (todo || alvoZoom < Minimo) { alvoZoom = zoom = Minimo; Prender(); Mostrador(); } } minimo = Minimo; sala.Redimensionar(tela.Width, tela.Height); if (modo == Modo.Passeio) sala.livre = null; else { Enquadrar(dt); sala.livre = plano; } sala.Quadro((float)dt, 1); if (sala.g.perdida) throw new FalhaVideo(-1, "a placa de vídeo caiu"); quadros++; if (falhas > 0 && quadros > 600) falhas = 0;
                if (sala.passado != null) { mexendo = true; tempo.Value = sala.passado.Pos; mexendo = false; if (sala.passado.Acabou && !sala.passado.pausado) { sala.passado.pausado = true; bTocar.Content = "De novo"; } }
            }
            catch (Exception x)
            {
                Cofre.Anotar(x); quadros = 0; if (++falhas > 4) { CompositionTarget.Rendering -= Quadro; dono.Visibility = Visibility.Hidden; carregando.Text = "A placa de vídeo parou de responder. Feche esta janela e abra de novo."; carregando.Visibility = Visibility.Visible; return; }
                try { sala.Dispose(); } catch (Exception) { } sala = null; trocando = false; barra.Visibility = Visibility.Collapsed; CriarSala();
            }
        }

        // ==================================================================== câmera na mão
        Plano plano; float Asp { get { return Math.Max(16, tela.Width) / (float)Math.Max(16, tela.Height); } } float Minimo { get { return modo == Modo.Superficie ? 2.4f : Math.Min(1, Diretor.Largo(Asp, 0).zoom); } }
        void Ir(Modo m)
        {
            bNinho.IsChecked = m == Modo.Ninho; bChao.IsChecked = m == Modo.Superficie; bPasseio.IsChecked = m == Modo.Passeio; dica.Text = m == Modo.Passeio ? "" : "Roda do mouse aproxima; arraste para passear."; zoomer.IsEnabled = m != Modo.Passeio; if (m == modo && sala != null) return; modo = m; if (sala != null) { sala.p.GuardarAnterior(); sala.fusao = 1; } if (m == Modo.Passeio) return;
            if (m == Modo.Ninho) { alvoZoom = zoom = Minimo; alvoCentro = centro = new V3(0, -130, -3); } else { float x = sala == null ? 0 : sala.pal.corte.t.buracoX - 60; alvoZoom = zoom = 5; alvoCentro = centro = new V3(x, 0, sala == null ? -40 : sala.pal.corte.t.TrilhaZ(x)); } Mostrador();
        }
        void Mostrador() { mexendo = true; zoomer.Value = Math.Log(Math.Max(1.0001, alvoZoom / Minimo)) / Math.Log(20 / Minimo); mexendo = false; }
        /// <summary>Milímetros de mundo em um ponto da janela.</summary>
        float Mm(float z) { return 540 / z / Math.Max(16, tela.Height); }
        void Aproximar(float z, double u, double v)
        {
            if (modo == Modo.Passeio || sala == null) return; z = R.Cl(z, Minimo, 20); float a = Mm(alvoZoom), b = Mm(z), dx = (float)(u - .5) * tela.Width * (a - b), dy = (float)(.5 - v) * tela.Height * (a - b); alvoZoom = z; if (modo == Modo.Ninho) alvoCentro += new V3(dx, dy, 0); else alvoCentro += new V3(dx, 0, -dy * 2.2f); Prender(); Mostrador();
        }
        void Arrastar(double dx, double dy) { if (modo == Modo.Passeio) return; float m = Mm(zoom); V3 d = modo == Modo.Ninho ? new V3(-dx * m, dy * m, 0) : new V3(-dx * m, 0, -dy * m * 3.2); alvoCentro += d; centro += d; Prender(); }
        void Prender()
        {
            float meia = 270 / alvoZoom, lar = meia * Asp; if (modo == Modo.Ninho) { float lx = Math.Max(0, 480 - lar * .8f), cy = R.Cl(alvoCentro.y, Math.Min(-130, -415 + meia * .8f), Math.Max(-130, 60 - meia * .4f)); alvoCentro = new V3(R.Cl(alvoCentro.x, -lx, lx), cy, -3); } else alvoCentro = new V3(R.Cl(alvoCentro.x, -400, 400), 0, R.Cl(alvoCentro.z, -118, -8));
        }
        void Enquadrar(double dt)
        {
            float k = dt <= 0 ? 1 : 1 - (float)Math.Exp(-dt * 9); zoom *= (float)Math.Pow(alvoZoom / zoom, k); centro += (alvoCentro - centro) * k; if (modo == Modo.Ninho) { Plano l = Diretor.Largo(Asp, 0); plano = Diretor.Enquadrar(true, zoom, centro.x, centro.y, centro.z); if (zoom < 1.2f) { float t = R.S(1.2f, 1, zoom); plano.incl = R.L(plano.incl, l.incl, t); plano.giro *= 1 - t; plano.abertura *= 1 - t; } } else { float y = sala == null ? 0 : sala.pal.piso.Chao.Altura(centro.x, centro.z); plano = Diretor.Enquadrar(false, zoom, centro.x, y, centro.z); }
        }
        void Tecla(WF.Keys t)
        {
            if (t == WF.Keys.Escape) { if (sala != null && sala.passado != null) Hoje(); else Close(); return; } if (t == WF.Keys.Space && sala != null && sala.passado != null) { Tocar(); return; } float p = 60; if (t == WF.Keys.Left) Arrastar(p, 0); else if (t == WF.Keys.Right) Arrastar(-p, 0); else if (t == WF.Keys.Up) Arrastar(0, p); else if (t == WF.Keys.Down) Arrastar(0, -p); else if (t == WF.Keys.Add || t == WF.Keys.Oemplus) Aproximar(alvoZoom * 1.25f, .5, .5); else if (t == WF.Keys.Subtract || t == WF.Keys.OemMinus) Aproximar(alvoZoom / 1.25f, .5, .5);
        }

        // ==================================================================== o que aconteceu
        void Contar_(string aviso)
        {
            fatos.Children.Clear(); titulo.Text = c.NomeVisivel != "" ? c.NomeVisivel : "Sua colônia"; estado.Text = c.encerrada ? "O ninho está vazio. Outra rainha chega na próxima sessão do protetor de tela." : c.Situacao + "."; if (exemplo) { titulo.Text = "Colônia de exemplo"; Fato("A sua colônia começa quando o protetor de tela ligar pela primeira vez. Enquanto isso, passeie por esta.", null); return; } if (aviso != null) Fato(aviso, null);
            Fato("O tempo aqui está parado. A colônia só cresce enquanto o protetor de tela está ligado.", null); string[] r = Historia.Resumo(c, h, DateTime.Now); if (r.Length > 0) { Cabeca("Últimas 24 horas"); foreach (string s in r) Fato(s, null); }
            Cabeca("A colônia"); if (c.abertura < 0) { int[] k = c.eco.PorCasta(); Fato("Fundada em " + c.fundada.ToString("dd/MM/yyyy") + ". Hoje é o dia " + (c.eco.dia + 1) + " da colônia.", null); Fato(c.eco.jardins + (c.eco.jardins == 1 ? " câmara de jardim e " : " câmaras de jardim e ") + (c.eco.lixeiras == 0 ? "nenhuma lixeira." : c.eco.lixeiras == 1 ? "uma lixeira." : c.eco.lixeiras + " lixeiras."), null); } else Fato("Fundada em " + c.fundada.ToString("dd/MM/yyyy") + ".", null);
            if (c.eco.marcos.Count > 0) { Cabeca("Marcos"); foreach (Marco m in c.eco.marcos.AsEnumerable().Reverse().Take(14)) Fato(char.ToUpper(m.texto[0]) + m.texto.Substring(1), "Semana " + (m.dia / 7 + 1)); }
        }
        void Cabeca(string t) { fatos.Children.Add(new TextBlock { Text = t, FontWeight = FontWeights.SemiBold, Foreground = Estilo.Barro, Margin = new Thickness(0, 12, 0, 4) }); }
        void Fato(string t, string quando) { StackPanel p = new StackPanel { Margin = new Thickness(0, 0, 0, 7) }; if (quando != null) p.Children.Add(Estilo.Texto(quando, 12, Estilo.Fraca)); p.Children.Add(Estilo.Texto(t, 13.5)); fatos.Children.Add(p); }

        // ==================================================================== a história em um minuto
        /// <summary>Passa o diário de uma colônia, dia a dia.</summary>
        void Contar(Historia d)
        {
            if (sala == null || trocando || d == null || d.dias.Count < 2) return; trocando = true; bHistoria.IsEnabled = false; Passado p = new Passado(d); if (modo != Modo.Ninho) Ir(Modo.Ninho); alvoZoom = Minimo; alvoCentro = new V3(0, -130, -3); Mostrador(); sala.passado = null; sala.Trocar(p.v, delegate { trocando = false; sala.passado = p; p.pausado = false; bTocar.Content = "Pausar"; barra.Visibility = Visibility.Visible; bPasseio.IsEnabled = false; });
        }
        void Tocar() { Passado p = sala == null ? null : sala.passado; if (p == null) return; if (p.Acabou) { p.Ir(0); p.pausado = false; } else p.pausado = !p.pausado; bTocar.Content = p.pausado ? "Continuar" : "Pausar"; }
        void Hoje() { if (sala == null || trocando || sala.passado == null) return; trocando = true; sala.passado = null; sala.Dizer(null, 0); barra.Visibility = Visibility.Collapsed; sala.Trocar(c, delegate { trocando = false; bPasseio.IsEnabled = true; bHistoria.IsEnabled = h != null && h.dias.Count >= 2; }); }

        void Foto()
        {
            if (sala == null) return; string temp = Path.Combine(Path.GetTempPath(), "formigueiro-" + Guid.NewGuid().ToString("N") + ".png"); try
            {
                sala.Gravar(temp); Microsoft.Win32.SaveFileDialog d = new Microsoft.Win32.SaveFileDialog { Title = "Salvar imagem", Filter = "Imagem PNG|*.png|Imagem JPEG|*.jpg", FileName = "Formigueiro " + DateTime.Now.ToString("yyyy-MM-dd HH'h'mm") + ".png", InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) }; if (d.ShowDialog(this) != true) return;
                if (d.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)) { JpegBitmapEncoder j = new JpegBitmapEncoder { QualityLevel = 93 }; j.Frames.Add(BitmapFrame.Create(new Uri(temp), BitmapCreateOptions.None, BitmapCacheOption.OnLoad)); using (FileStream s = File.Create(d.FileName)) j.Save(s); } else File.Copy(temp, d.FileName, true); dica.Text = "Imagem salva.";
            }
            catch (Exception x) { Cofre.Anotar(x); MessageBox.Show(this, "Não consegui salvar a imagem.\n\n" + x.Message, "Formigueiro", MessageBoxButton.OK, MessageBoxImage.Warning); } finally { try { File.Delete(temp); } catch (Exception) { } antes = relogio.Elapsed.TotalSeconds; }
        }
        void AbrirLivro() { Livro l = new Livro(exemplo ? null : c) { Owner = this }; if (l.ShowDialog() == true && l.escolhida > 0) { Historia d = !exemplo && l.escolhida == c.numero ? h : Historia.Ler(l.escolhida); Contar(d); } antes = relogio.Elapsed.TotalSeconds; }
    }

    /// <summary>O Livro das Colônias: uma página por colônia, da mais nova para a mais antiga.</summary>
    sealed class Livro : Window
    {
        public int escolhida;
        public Livro(Colonia atual)
        {
            Title = "Livro das Colônias"; Width = 720; Height = 640; WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowInTaskbar = false; Estilo.Vestir(this); StackPanel p = new StackPanel { Margin = new Thickness(24, 18, 24, 18) }; Content = new ScrollViewer { Content = p, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; p.Children.Add(Estilo.Texto("Livro das Colônias", 24, Estilo.Tinta, true)); TextBlock t = Estilo.Texto("Cada colônia que viveu neste computador. As três últimas guardam a história inteira.", 13, Estilo.Fraca); t.Margin = new Thickness(0, 2, 0, 14); p.Children.Add(t);
            List<Cofre.Pagina> l = Cofre.Livro(); l.Reverse(); if (atual != null && !l.Any(x => x.numero == atual.numero)) Pagina(p, atual.numero, atual.NomeVisivel, atual.fundada, null, atual.eco.dia, Math.Max(atual.eco.picoPop, atual.Populacao), atual.eco.revoadas, null); foreach (Cofre.Pagina x in l) Pagina(p, x.numero, x.nome, x.inicio, x.fim, x.dias, x.pico, x.revoadas, x.causa); if (p.Children.Count == 2) p.Children.Add(Estilo.Texto("Ainda não há colônias. A primeira começa quando o protetor de tela ligar."));
        }
        void Pagina(StackPanel p, int numero, string nome, DateTime ini, DateTime? fim, int dias, int pico, int revoadas, string causa)
        {
            DockPanel d = new DockPanel(); string foto = Sessao.Album(numero); if (File.Exists(foto)) try { BitmapImage b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.DecodePixelWidth = 480; b.UriSource = new Uri(foto); b.EndInit(); Border q = new Border { Width = 228, Height = 128, CornerRadius = new CornerRadius(4), Background = new ImageBrush(b) { Stretch = Stretch.UniformToFill }, Margin = new Thickness(0, 0, 16, 0), VerticalAlignment = VerticalAlignment.Top }; DockPanel.SetDock(q, Dock.Left); d.Children.Add(q); } catch (Exception) { }
            StackPanel s = new StackPanel(); d.Children.Add(s); string padrao = "Colônia nº " + numero; s.Children.Add(Estilo.Texto(string.IsNullOrWhiteSpace(nome) ? padrao : nome, 17, Estilo.Tinta, true)); if (!string.IsNullOrWhiteSpace(nome) && nome != padrao) s.Children.Add(Estilo.Texto(padrao, 12.5, Estilo.Fraca)); s.Children.Add(Estilo.Texto(fim == null ? "Desde " + ini.ToString("dd/MM/yyyy") + ", em andamento" : ini.ToString("dd/MM/yyyy") + " a " + fim.Value.ToString("dd/MM/yyyy") + (causa == "recomeçada" ? ", recomeçada" : ""), 13, Estilo.Fraca)); TextBlock n = Estilo.Texto((dias / 7 + 1) + (dias / 7 == 0 ? " semana" : " semanas") + " da colônia. No auge, " + Colonia.Milhar(pico) + (pico == 1 ? " operária" : " operárias") + "." + (revoadas > 0 ? " " + (revoadas == 1 ? "Uma revoada." : revoadas + " revoadas.") : ""), 13.5); n.Margin = new Thickness(0, 6, 0, 0); s.Children.Add(n);
            if (File.Exists(Historia.Arquivo(numero)) && dias >= 2) { Button b = Estilo.Botao("Ver a história"); b.HorizontalAlignment = HorizontalAlignment.Left; b.Margin = new Thickness(0, 10, 0, 0); int q = numero; b.Click += delegate { escolhida = q; DialogResult = true; }; s.Children.Add(b); } p.Children.Add(new Border { Background = Estilo.Cartao, BorderBrush = Estilo.Risco, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(16), Margin = new Thickness(0, 0, 0, 12), Child = d });
        }
    }
}

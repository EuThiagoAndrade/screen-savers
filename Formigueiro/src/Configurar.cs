// Janela de configurações: 15 opções em quatro grupos, na linguagem de quem só quer ver as formigas.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Formigueiro
{
    /// <summary>Cores e peças comuns às janelas do programa.</summary>
    static class Estilo
    {
        public static readonly Brush Papel = Cor(0xF5F0E8), Cartao = Cor(0xFFFDF9), Tinta = Cor(0x33261D), Fraca = Cor(0x6E5C4E), Barro = Cor(0x9C4A2A), Risco = Cor(0xDDD0C0), Escolhida = Cor(0xF0D9C8), Alerta = Cor(0xA32020);
        public static Brush Cor(int c) { SolidColorBrush b = new SolidColorBrush(Color.FromRgb((byte)(c >> 16), (byte)(c >> 8), (byte)c)); b.Freeze(); return b; }
        public static void Vestir(Window w) { w.Background = Papel; w.Foreground = Tinta; w.FontFamily = new FontFamily("Segoe UI"); w.FontSize = 14; w.UseLayoutRounding = true; TextOptions.SetTextFormattingMode(w, TextFormattingMode.Display); try { w.Icon = Imagem("icone.ico"); } catch (Exception) { } if (Environment.GetEnvironmentVariable("FORMIGUEIRO_DISCRETO") == "1") { w.ShowActivated = false; w.SourceInitialized += delegate { Win.SetWindowPos(new WindowInteropHelper(w).Handle, new IntPtr(1), 0, 0, 0, 0, 0x13); }; } }
        public static BitmapSource Imagem(string recurso) { byte[] v = Recursos.Bytes(recurso); if (v == null) return null; BitmapDecoder d = BitmapDecoder.Create(new System.IO.MemoryStream(v), BitmapCreateOptions.None, BitmapCacheOption.OnLoad); BitmapSource m = d.Frames[0]; foreach (BitmapFrame f in d.Frames) if (f.PixelWidth > m.PixelWidth) m = f; return m; }
        public static TextBlock Texto(string t, double tam = 14, Brush cor = null, bool forte = false) { return new TextBlock { Text = t, FontSize = tam, Foreground = cor ?? Tinta, FontWeight = forte ? FontWeights.SemiBold : FontWeights.Normal, TextWrapping = TextWrapping.Wrap }; }
        public static Button Botao(string t, bool principal = false)
        {
            Button b = new Button { Content = t, Padding = new Thickness(16, 7, 16, 8), MinWidth = 88, Cursor = Cursors.Hand, Foreground = principal ? Brushes.White : Tinta, Background = principal ? Barro : Cartao, BorderBrush = principal ? Barro : Risco, BorderThickness = new Thickness(1) }; b.Template = Molde(typeof(Button)); b.FocusVisualStyle = null; return b;
        }
        /// <summary>Botão que fica apertado: a aba escolhida ganha a cor de barro.</summary>
        public static ToggleButton Aba(string t, string dica) { ToggleButton b = new ToggleButton { Content = t, ToolTip = dica, Padding = new Thickness(13, 7, 13, 8), Margin = new Thickness(0, 0, 4, 0), Cursor = Cursors.Hand, Background = Cartao, BorderBrush = Risco, Foreground = Tinta, BorderThickness = new Thickness(1), Template = Molde(typeof(ToggleButton)), FocusVisualStyle = null }; return b; }
        static ControlTemplate Molde(Type tipo)
        {
            FrameworkElementFactory f = new FrameworkElementFactory(typeof(Border), "fundo"); f.SetValue(Border.CornerRadiusProperty, new CornerRadius(5)); f.SetBinding(Border.BackgroundProperty, De("Background")); f.SetBinding(Border.BorderBrushProperty, De("BorderBrush")); f.SetBinding(Border.BorderThicknessProperty, De("BorderThickness")); FrameworkElementFactory c = new FrameworkElementFactory(typeof(ContentPresenter)); c.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center); c.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center); c.SetBinding(FrameworkElement.MarginProperty, De("Padding")); f.AppendChild(c);
            ControlTemplate m = new ControlTemplate(tipo) { VisualTree = f }; if (tipo == typeof(ToggleButton)) { Trigger q = new Trigger { Property = ToggleButton.IsCheckedProperty, Value = true }; q.Setters.Add(new Setter(Border.BackgroundProperty, Escolhida, "fundo")); q.Setters.Add(new Setter(Border.BorderBrushProperty, Barro, "fundo")); m.Triggers.Add(q); } foreach (KeyValuePair<DependencyProperty, double> k in new Dictionary<DependencyProperty, double> { { UIElement.IsMouseOverProperty, .88 }, { ButtonBase.IsPressedProperty, .74 } }) { Trigger g = new Trigger { Property = k.Key, Value = true }; g.Setters.Add(new Setter(UIElement.OpacityProperty, k.Value, "fundo")); m.Triggers.Add(g); } Trigger off = new Trigger { Property = UIElement.IsEnabledProperty, Value = false }; off.Setters.Add(new Setter(UIElement.OpacityProperty, .45, "fundo")); m.Triggers.Add(off); Trigger foco = new Trigger { Property = UIElement.IsKeyboardFocusedProperty, Value = true }; foco.Setters.Add(new Setter(Border.BorderBrushProperty, Tinta, "fundo")); m.Triggers.Add(foco); return m;
        }
        static System.Windows.Data.Binding De(string p) { return new System.Windows.Data.Binding(p) { RelativeSource = new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent) }; }
        public static Border Grupo(string titulo, UIElement dentro) { StackPanel p = new StackPanel(); p.Children.Add(new TextBlock { Text = titulo, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Barro, Margin = new Thickness(0, 0, 0, 8) }); p.Children.Add(dentro); return new Border { Background = Cartao, BorderBrush = Risco, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(18, 13, 18, 13), Margin = new Thickness(0, 0, 0, 14), Child = p }; }
    }

    sealed class Configurar : Window
    {
        readonly Preferencias p = Preferencias.Ler(); readonly TextBlock situacao = Estilo.Texto("", 14, Estilo.Fraca), aviso = Estilo.Texto("", 13, Estilo.Alerta); readonly TextBox nome, lat, lon; readonly ComboBox ritmo, aranha, enquadre, escurecer, movimento, qualidade, limite, fim, monitor, outros, cidade; readonly CheckBox placa, resumo, ligada; readonly StackPanel pontos; readonly Button recomecar;

        public static void Abrir(IntPtr dono) { Configurar c = new Configurar(); if (dono != IntPtr.Zero && Win.IsWindow(dono)) { new WindowInteropHelper(c).Owner = dono; c.WindowStartupLocation = WindowStartupLocation.CenterOwner; } new Application().Run(c); }
        public Configurar()
        {
            Title = "Formigueiro: configurações"; Width = 960; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; WindowStartupLocation = WindowStartupLocation.CenterScreen; Estilo.Vestir(this); StackPanel tudo = new StackPanel(); Content = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = tudo, MaxHeight = Math.Max(480, SystemParameters.WorkArea.Height - 60) };
            Grid topo = new Grid { Height = 132, ClipToBounds = true, Background = Estilo.Cor(0x1C1410) }; BitmapSource faixa = Estilo.Imagem("faixa.jpg"); if (faixa != null) topo.Children.Add(new Image { Source = faixa, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }); topo.Children.Add(new Border { Background = new LinearGradientBrush(Color.FromArgb(215, 18, 11, 7), Color.FromArgb(0, 18, 11, 7), 0) { EndPoint = new Point(.62, 0) } }); StackPanel t = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(26, 0, 0, 0) }; t.Children.Add(new TextBlock { Text = "Formigueiro", FontSize = 34, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White }); situacao.Foreground = Estilo.Cor(0xF0E2D2); situacao.FontSize = 15; t.Children.Add(situacao); topo.Children.Add(t); tudo.Children.Add(topo);
            Grid g = new Grid { Margin = new Thickness(24, 18, 24, 0) }; g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) }); g.ColumnDefinitions.Add(new ColumnDefinition()); tudo.Children.Add(g); StackPanel e = new StackPanel(), d = new StackPanel(); Grid.SetColumn(d, 2); g.Children.Add(e); g.Children.Add(d);

            Grid a = Tabela(); e.Children.Add(Estilo.Grupo("Colônia", a)); nome = Caixa(p.nome, 24); Linha(a, "Nome da colônia", nome, "Opcional, até 24 letras. Aparece na plaquinha.");
            ritmo = Lista(new[] { "Natural", "Rápido (2×)", "Muito rápido (4×)" }, p.ritmo == 4 ? 2 : p.ritmo == 2 ? 1 : 0); Linha(a, "Ritmo", ritmo, "No natural, uma colônia dura uns 9 meses, com 45 horas de tela por semana. O passo das formigas é sempre o mesmo."); aranha = Lista(new[] { "Normal", "Só de longe", "Sem aranha" }, (int)p.aranha); Linha(a, "Aranha", aranha, "De vez em quando uma aranha ronda a trilha. Sem ela, os outros percalços continuam.");

            Grid b = Tabela(); e.Children.Add(Estilo.Grupo("Tela e energia", b)); ligada = Marca("Manter a tela ligada na tomada", p.telaLigada); Linha(b, null, ligada, "Na bateria, o programa nunca segura a tela.");
            limite = Lista(new[] { "2 horas", "4 horas", "8 horas", "12 horas", "Sem limite" }, p.limiteHoras == 2 ? 0 : p.limiteHoras == 4 ? 1 : p.limiteHoras == 12 ? 3 : p.limiteHoras == 0 ? 4 : 2); Linha(b, "Limite por sessão", limite, "Depois desse tempo de tela, a colônia para e espera a próxima vez."); fim = Lista(new[] { "Tela preta", "Desligar o monitor", "Mostrar com o tempo parado" }, (int)p.aoLimite); Linha(b, "Ao atingir o limite", fim, null);
            monitor = new ComboBox { Padding = new Thickness(8, 5, 8, 5) }; foreach (KeyValuePair<string, string> m in Win.Monitores()) { monitor.Items.Add(new ComboBoxItem { Content = m.Value, Tag = m.Key }); if (m.Key == p.monitor) monitor.SelectedIndex = monitor.Items.Count - 1; } if (monitor.SelectedIndex < 0) monitor.SelectedIndex = 0; Linha(b, "Mostrar a colônia em", monitor, null); outros = Lista(new[] { "Apagar", "Espelhar", "Continuar a terra" }, (int)p.outros); Linha(b, "Outros monitores", outros, "Continuar a terra mostra a mesma paisagem, sem o ninho, com a luz da hora.");

            Grid c = Tabela(); d.Children.Add(Estilo.Grupo("Imagem", c)); enquadre = Lista(new[] { "Documentário", "Mais perto", "Plano aberto fixo" }, (int)p.enquadre); Linha(c, "Enquadramento", enquadre, "Documentário alterna o ninho inteiro, cenas próximas e closes das formigas."); escurecer = Lista(new[] { "Não", "Leve (80%)", "Médio (60%)" }, (int)p.escurecer); Linha(c, "Escurecer à noite", escurecer, null); movimento = Lista(new[] { "Segue o Windows", "Sim", "Não" }, (int)p.movimento); Linha(c, "Reduzir movimento", movimento, "Troca os passeios da câmera por fusões lentas."); qualidade = Lista(new[] { "Automática", "Alta", "Econômica" }, (int)p.qualidade); Linha(c, "Qualidade", qualidade, null);
            placa = Marca("Mostrar a plaquinha no jardim", p.plaquinha); Linha(c, null, placa, null); resumo = Marca("Contar as novidades na entrada", p.resumo); Linha(c, null, resumo, "Por 10 segundos, o que aconteceu desde ontem.");

            Grid l = Tabela(); d.Children.Add(Estilo.Grupo("Lugar", l)); cidade = new ComboBox { Padding = new Thickness(8, 5, 8, 5), MaxDropDownHeight = 320 }; cidade.Items.Add(new ComboBoxItem { Content = "Pelo fuso do Windows" + (Lugar.PeloFuso(TimeZoneInfo.Local).nome == "fuso" ? "" : " (" + Lugar.PeloFuso(TimeZoneInfo.Local).nome + ")"), Tag = "" }); List<string> nomes = new List<string>(); foreach (Lugar x in Lugar.Capitais) nomes.Add(x.nome); nomes.Sort(StringComparer.Create(new CultureInfo("pt-BR"), true)); foreach (string n in nomes) cidade.Items.Add(new ComboBoxItem { Content = n, Tag = n }); cidade.Items.Add(new ComboBoxItem { Content = "Outro lugar, por coordenadas", Tag = "coordenadas" }); foreach (ComboBoxItem i in cidade.Items) if ((string)i.Tag == p.cidade) cidade.SelectedItem = i; if (cidade.SelectedIndex < 0) cidade.SelectedIndex = 0; Linha(l, "Cidade", cidade, "Define a hora do sol e a fase da lua. O clima é sempre o do Cerrado.");
            lat = Caixa(p.latitude == 0 && p.longitude == 0 ? "" : p.latitude.ToString("0.####", Br), 12); lon = Caixa(p.latitude == 0 && p.longitude == 0 ? "" : p.longitude.ToString("0.####", Br), 12); lat.Width = lon.Width = 92; pontos = new StackPanel { Orientation = Orientation.Horizontal, Visibility = Visibility.Collapsed }; pontos.Children.Add(Rotulo("Latitude")); pontos.Children.Add(lat); pontos.Children.Add(Rotulo("Longitude", 14)); pontos.Children.Add(lon); l.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); Grid.SetRow(pontos, l.RowDefinitions.Count - 1); Grid.SetColumnSpan(pontos, 2); pontos.Margin = new Thickness(0, 6, 0, 2); l.Children.Add(pontos); cidade.SelectionChanged += delegate { Coordenadas(); }; Coordenadas();

            aviso.Margin = new Thickness(26, 0, 26, 0); tudo.Children.Add(aviso); DockPanel pe = new DockPanel { Margin = new Thickness(24, 6, 24, 20), LastChildFill = false }; tudo.Children.Add(pe); Button v = Estilo.Botao("Visitar a colônia"); v.ToolTip = "Abre o formigueiro em uma janela, com o tempo parado."; v.Click += delegate { if (Guardar()) Visitar_(); }; pe.Children.Add(v); recomecar = Estilo.Botao("Recomeçar colônia…"); recomecar.Margin = new Thickness(10, 0, 0, 0); recomecar.Click += delegate { Recomecar(); }; pe.Children.Add(recomecar);
            Button ok = Estilo.Botao("Salvar", true); ok.IsDefault = true; DockPanel.SetDock(ok, Dock.Right); ok.Click += delegate { if (Guardar()) Close(); }; pe.Children.Add(ok); Button no = Estilo.Botao("Cancelar"); no.IsCancel = true; no.Margin = new Thickness(0, 0, 10, 0); DockPanel.SetDock(no, Dock.Right); no.Click += delegate { Close(); }; pe.Children.Add(no); Onde();
        }
        static readonly CultureInfo Br = new CultureInfo("pt-BR");
        static TextBlock Rotulo(string t, double antes = 0) { return new TextBlock { Text = t, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(antes, 0, 8, 0) }; }
        static TextBox Caixa(string t, int max) { return new TextBox { Text = t, MaxLength = max, Padding = new Thickness(6, 5, 6, 5), VerticalContentAlignment = VerticalAlignment.Center }; }
        static CheckBox Marca(string t, bool sim) { return new CheckBox { Content = t, IsChecked = sim, VerticalContentAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 0, 3), Foreground = Estilo.Tinta }; }
        static ComboBox Lista(string[] v, int atual) { ComboBox c = new ComboBox { Padding = new Thickness(8, 5, 8, 5) }; foreach (string s in v) c.Items.Add(s); c.SelectedIndex = atual; return c; }
        static Grid Tabela() { Grid g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(158) }); g.ColumnDefinitions.Add(new ColumnDefinition()); return g; }
        static void Linha(Grid g, string rotulo, Control c, string dica)
        {
            int n = g.RowDefinitions.Count; g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); c.Margin = new Thickness(0, 4, 0, dica == null ? 4 : 1); Grid.SetRow(c, n); g.Children.Add(c); if (rotulo == null) Grid.SetColumnSpan(c, 2); else { Grid.SetColumn(c, 1); TextBlock t = new TextBlock { Text = rotulo, VerticalAlignment = VerticalAlignment.Center }; Grid.SetRow(t, n); g.Children.Add(t); System.Windows.Automation.AutomationProperties.SetName(c, rotulo); }
            if (dica == null) return; c.ToolTip = null; n++; g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); TextBlock d = Estilo.Texto(dica, 12, Estilo.Fraca); d.Margin = new Thickness(0, 0, 0, 7); Grid.SetRow(d, n); Grid.SetColumnSpan(d, 2); g.Children.Add(d); System.Windows.Automation.AutomationProperties.SetHelpText(c, dica);
        }
        void Coordenadas() { pontos.Visibility = Valor(cidade) == "coordenadas" ? Visibility.Visible : Visibility.Collapsed; }
        static string Valor(ComboBox c) { ComboBoxItem i = c.SelectedItem as ComboBoxItem; return i == null ? "" : (string)i.Tag; }
        void Onde()
        {
            try { string av; Colonia c = Cofre.Abrir(false, out av); situacao.Text = c == null ? "A colônia começa quando o protetor de tela ligar pela primeira vez." : (c.NomeVisivel != "" ? c.NomeVisivel + ". " : "") + (c.encerrada ? "O ninho está vazio. Outra rainha chega na próxima sessão." : c.Situacao + "."); recomecar.IsEnabled = c != null; if (av != null) aviso.Text = av; }
            catch (VersaoNova x) { situacao.Text = x.Message; recomecar.IsEnabled = false; } catch (Exception x) { Cofre.Anotar(x); situacao.Text = "Não consegui ler a colônia agora."; recomecar.IsEnabled = false; }
        }
        static bool Grau(string t, double max, out double v) { t = t.Trim().Replace(',', '.'); return double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && Math.Abs(v) <= max; }
        bool Guardar()
        {
            double a = p.latitude, o = p.longitude; string onde = Valor(cidade); if (onde == "coordenadas") { if (!Grau(lat.Text, 90, out a)) { aviso.Text = "A latitude vai de -90 a 90, por exemplo -15,6. No Brasil ela é quase sempre negativa."; lat.Focus(); return false; } if (!Grau(lon.Text, 180, out o)) { aviso.Text = "A longitude vai de -180 a 180, por exemplo -56,1. No Brasil ela é negativa."; lon.Focus(); return false; } }
            p.nome = Preferencias.Limpo(nome.Text); p.ritmo = new[] { 1, 2, 4 }[ritmo.SelectedIndex]; p.aranha = (OpAranha)aranha.SelectedIndex; p.enquadre = (Enquadre)enquadre.SelectedIndex; p.escurecer = (Escurecer)escurecer.SelectedIndex; p.movimento = (Mov)movimento.SelectedIndex; p.qualidade = (Qualidade)qualidade.SelectedIndex; p.plaquinha = placa.IsChecked == true; p.resumo = resumo.IsChecked == true; p.telaLigada = ligada.IsChecked == true; p.limiteHoras = new[] { 2, 4, 8, 12, 0 }[limite.SelectedIndex]; p.aoLimite = (AoLimite)fim.SelectedIndex; p.monitor = Valor(monitor); p.outros = (Outros)outros.SelectedIndex; p.cidade = onde; p.latitude = a; p.longitude = o;
            try { p.Gravar(); aviso.Text = ""; return true; } catch (Exception x) { Cofre.Anotar(x); aviso.Text = "Não consegui salvar em " + Cofre.Pasta + ". " + x.Message; return false; }
        }
        static void Visitar_() { Process.Start(new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, "/visitar") { UseShellExecute = false }); }
        void Recomecar()
        {
            if (MessageBox.Show(this, "A colônia atual vai para o Livro das Colônias, e outra rainha funda um ninho novo na próxima vez que o protetor ligar.\n\nNão dá para voltar atrás. Recomeçar?", "Recomeçar a colônia", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            Mouse.OverrideCursor = Cursors.Wait; try { string av; Colonia c = Cofre.Abrir(false, out av); if (c != null) try { Sala.Retrato(c, Sessao.Album(c.numero)); } catch (Exception x) { Cofre.Anotar(x); } p.nome = Preferencias.Limpo(nome.Text); if (!Motor.Recomecar(p, DateTime.Now)) aviso.Text = "O protetor de tela está aberto agora. Feche e tente de novo."; Onde(); }
            catch (Exception x) { Cofre.Anotar(x); aviso.Text = "Não consegui recomeçar. A colônia atual continua salva. " + x.Message; } finally { Mouse.OverrideCursor = null; }
        }
    }
}

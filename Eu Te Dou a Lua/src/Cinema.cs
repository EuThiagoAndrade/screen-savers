// Assistir cena a cena, com o mouse livre: lista, pausa, avançar, voltar e um resumo de cada cena. Não mexe no ponto salvo da história.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace WisThiago
{
    sealed class Cinema : Window
    {
        static readonly Dictionary<string, string> About = new Dictionary<string, string>
        {
            { "abertura", "Toda vez que o protetor liga, ele começa aqui: o título e um cumprimento para a Wis, que muda com a hora. Depois a história segue de onde parou." },
            { "promessa", "Os dois param para ver a Lua, a Wis acha linda e o Thiago promete dar a Lua de presente. Fica na ilha: o coração gravado na árvore." },
            { "escada", "Primeiro plano: uma escada. A Lua se afasta, a escada tomba e o Thiago vai parar na árvore. Fica na ilha: a escada, que passa a dar flores." },
            { "baloes", "Segundo plano: subir com balões, e a Wis vai junto. No céu, um passarinho confunde os balões com poleiro. Fica na ilha: o balão de coração." },
            { "pescaria", "Terceiro plano: pescar a Lua no cais. A Lua espirra e cai uma estrelinha com soluço. Fica na ilha: a estrela, que vai morar na árvore." },
            { "estilingue", "Quarto plano: ir voando de estilingue. O Thiago passa reto, dá a volta no mundo e cai do lado da Wis, com um pinguim de carona. Fica na ilha: o elástico, que vira rede." },
            { "foguete", "Quinto plano: um foguete. Ele decola sem o Thiago e vira fogos de artifício. Fica na ilha: o bico do foguete, que vira vaso de girassol." },
            { "dente-de-leao", "Agora o plano é da Wis: voar num dente-de-leão gigante. Falta um dedo para alcançar a Lua, e uma baleia traz os dois para casa. Ficam na ilha: os dentes-de-leão." },
            { "sem-lua", "A virada da história. A Lua não aparece e o Thiago desanima. A Wis chega com uma lanterna e mostra tudo o que ele já deu a ela. Fica na ilha: a lanterna acesa no cais." },
            { "cachecol", "A Lua volta resfriada. Era a chance de pegá-la, mas os dois tricotam um cachecol para ela. Daqui em diante, a Lua usa o cachecol." },
            { "a-lua-desce", "O final. O Thiago não tem mais plano, e é a Lua que desce para buscar os dois. Lá de cima, eles veem que tudo o que deu errado virou casa." },
            { "album", "Os desenhos originais de vocês viram um álbum de fotos, e nasce outra ilhota no céu. Depois daqui, a história recomeça da primeira noite." },
            { "cafe", "O Thiago leva café para a Wis ainda sonolenta, e um peixe mergulha na xícara dele." },
            { "regador", "A Wis rega o canteiro e, de quebra, o Thiago, que cochilava sentado. Nasce uma flor no chapéu dele." },
            { "chapeu", "O vento leva o chapéu do Thiago. Embaixo há outro menor, e mais outro. No fim todos voltam, só que na cabeça da Wis." },
            { "aviaozinho", "O Thiago manda um bilhete de aviãozinho, que dá a volta no mundo até chegar à Wis. O texto é um dos recados escritos em Configurações." },
            { "baleia", "A baleia passa voando para dar oi e molha os dois. O guarda-chuva chega tarde." },
            { "ovni", "Um disco voador leva o Thiago. Ele fala tanto da Wis que é devolvido, com laço no chapéu." },
            { "pescar", "O Thiago pesca uma bota e depois uma nuvem mal-humorada, que chove nele. A Wis chega com o guarda-chuva." },
            { "barquinho", "Um casal de velhinhos passa de barco, com os mesmos chapéus. São os dois, lá na frente, mas ninguém diz. É uma cena rara." },
            { "danca", "Os dois dançam mal ao som do gramofone, e a Lua dança junto." },
            { "esconde", "O Thiago sabe onde a Wis se escondeu, mas finge que procura mais um pouquinho." },
            { "rede", "Um cochilo a dois, com carneirinhos pulando por cima. O último resolve ficar. Só aparece depois da noite 5, quando a rede já existe." },
            { "pipa", "A pipa puxa a Wis para o alto, o Thiago se agarra nela e o caracol segura os dois." },
            { "bolo", "O Thiago troca a colher de fermento por um balde, e o bolo fica quase do tamanho deles." },
            { "por-do-sol", "Os dois sentam para ver o sol ir embora, e ele volta um pouquinho para espiar." },
            { "retrato", "O Thiago pinta a Wis, que não se mexe nem com um passarinho na cabeça. O quadro sai do jeito dele, e ela adora." },
            { "natal", "Dias 24 e 25 de dezembro. O trenó cruza o céu e os dois trocam presentes: uma Lua de bolso e um cachecol em que cabem os dois." },
            { "ano-novo", "Dias 31 de dezembro e 1º de janeiro. Contagem regressiva, fogos e o primeiro plano do ano." },
            { "namorados", "Dias 12 de junho e 14 de fevereiro. Um piquenique, uma dança e as iniciais W e T nas estrelas." },
            { "nosso-dia", "No dia do casal, preenchido em Configurações. É o piquenique dos namorados, com a conta dos anos de vocês dois." },
            { "niver-wis", "No aniversário da Wis, preenchido em Configurações. Bolo, balões e confete, com o caracol e um pinguim de convidados." },
            { "niver-thiago", "No aniversário do Thiago, preenchido em Configurações. A mesma festa, com a Wis levando o bolo." },
            { "sao-joao", "Dias 23 e 24 de junho. Fogueira, “Olha a chuva!” e uma nuvem sentida que acaba entrando na quadrilha." },
        };

        const string STYLE = @"<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
<Style TargetType='Button'><Setter Property='Foreground' Value='#F6F2FF'/><Setter Property='Background' Value='#2C3476'/><Setter Property='Padding' Value='16,8'/><Setter Property='Margin' Value='0,0,8,0'/><Setter Property='MinWidth' Value='96'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='b' Background='{TemplateBinding Background}' BorderBrush='Transparent' BorderThickness='2' CornerRadius='7' Padding='{TemplateBinding Padding}'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
 <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='#3D479A'/></Trigger><Trigger Property='IsPressed' Value='True'><Setter TargetName='b' Property='Background' Value='#212860'/></Trigger><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='b' Property='BorderBrush' Value='#FFE9A8'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='ListBoxItem'><Setter Property='Foreground' Value='#E6E3FA'/><Setter Property='Padding' Value='12,6'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Cursor' Value='Hand'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'><Border x:Name='b' Background='Transparent' BorderBrush='Transparent' BorderThickness='2' CornerRadius='7' Padding='{TemplateBinding Padding}' Margin='0,1'><ContentPresenter/></Border>
 <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='#252C66'/></Trigger><Trigger Property='IsSelected' Value='True'><Setter TargetName='b' Property='Background' Value='#3D479A'/><Setter Property='Foreground' Value='#FFFFFF'/></Trigger><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='b' Property='BorderBrush' Value='#FFE9A8'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='head' TargetType='ListBoxItem'><Setter Property='IsEnabled' Value='False'/><Setter Property='Foreground' Value='#FFE9A8'/><Setter Property='FontWeight' Value='SemiBold'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'><Border Padding='14,18,8,4'><ContentPresenter/></Border></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='CheckBox'><Setter Property='Foreground' Value='#E6E3FA'/><Setter Property='VerticalContentAlignment' Value='Center'/><Setter Property='Margin' Value='0,0,22,0'/></Style>
<Style x:Key='rb' TargetType='RepeatButton'><Setter Property='Focusable' Value='False'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'><Border Height='6' CornerRadius='3' Background='{TemplateBinding Background}'/></Border></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='Slider'><Setter Property='Height' Value='26'/><Setter Property='Focusable' Value='False'/><Setter Property='Cursor' Value='Hand'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'><Track x:Name='PART_Track'><Track.DecreaseRepeatButton><RepeatButton Style='{StaticResource rb}' Background='#FFE9A8' Command='Slider.DecreaseLarge'/></Track.DecreaseRepeatButton><Track.IncreaseRepeatButton><RepeatButton Style='{StaticResource rb}' Background='#414A92' Command='Slider.IncreaseLarge'/></Track.IncreaseRepeatButton><Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Width='18' Height='18' Fill='#FFE9A8'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb></Track></ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='sb' TargetType='RepeatButton'><Setter Property='Focusable' Value='False'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='ScrollBar'><Setter Property='Width' Value='10'/><Setter Property='MinWidth' Value='10'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'><Track x:Name='PART_Track' IsDirectionReversed='True'><Track.DecreaseRepeatButton><RepeatButton Style='{StaticResource sb}' Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton><Track.IncreaseRepeatButton><RepeatButton Style='{StaticResource sb}' Command='ScrollBar.PageDownCommand'/></Track.IncreaseRepeatButton><Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Border CornerRadius='4' Margin='1' Background='#58619F'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb></Track></ControlTemplate></Setter.Value></Setter></Style>
</ResourceDictionary>";

        readonly Director d = new Director(Store.Load()); readonly Stage stage = new Stage(); readonly List<Scene> order = Scenes.All(); readonly Stopwatch sw = Stopwatch.StartNew(); readonly Random rnd = new Random();
        readonly Grid root = new Grid(), host = new Grid { Background = new SolidColorBrush(Color.FromRgb(0x0B, 0x0E, 0x26)), ClipToBounds = true, Focusable = true, FocusVisualStyle = null }; readonly DockPanel side = new DockPanel { Margin = new Thickness(14, 16, 8, 12) }; readonly Border bar = new Border { Padding = new Thickness(22, 10, 22, 16), Background = Br(0x151A3F) };
        readonly ListBox list = new ListBox { Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = Brushes.White }; readonly Slider pos = new Slider { IsMoveToPointEnabled = true, Minimum = 0 };
        readonly TextBlock clock = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 0, 0), MinWidth = 84, TextAlignment = TextAlignment.Right }, name = new TextBlock { FontSize = 20, FontWeight = FontWeights.SemiBold }, about = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0), MinHeight = 42, LineHeight = 21, Foreground = Br(0xDAD8F2) };
        readonly Button play; readonly Button full; readonly CheckBox next = new CheckBox { Content = "Passar para a próxima cena sozinho", IsChecked = true }, deco = new CheckBox { Content = "Com a decoração de hoje", IsChecked = true };
        Scene cur; double t, T, last, lastMove; int seed = 7, errors; bool paused, ended, dirty = true, moving, fs; Point mouse; WindowState before;

        static SolidColorBrush Br(int c) { SolidColorBrush b = new SolidColorBrush(Color.FromRgb((byte)(c >> 16), (byte)(c >> 8), (byte)c)); b.Freeze(); return b; }

        public Cinema(string first)
        {
            Resources = (ResourceDictionary)XamlReader.Parse(STYLE); Title = "Eu te dou a Lua · Cena a cena"; Width = Math.Min(1320, SystemParameters.WorkArea.Width * .94); Height = Math.Min(860, SystemParameters.WorkArea.Height * .94); MinWidth = 900; MinHeight = 560; WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Br(0x151A3F); Foreground = Br(0xF6F2FF); FontFamily = new FontFamily("Segoe UI"); FontSize = 14; Content = root;
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(272) }); root.ColumnDefinitions.Add(new ColumnDefinition()); root.RowDefinitions.Add(new RowDefinition()); root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            TextBlock title = new TextBlock { Text = "Eu te dou a Lua", FontFamily = new FontFamily("Segoe Print"), FontWeight = FontWeights.Bold, FontSize = 23, Margin = new Thickness(14, 0, 0, 0) }; DockPanel.SetDock(title, Dock.Top); side.Children.Add(title); side.Children.Add(list); Grid.SetRowSpan(side, 2); root.Children.Add(side);
            ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled); System.Windows.Automation.AutomationProperties.SetName(list, "Cenas");
            Kind? k = null; foreach (Scene s in order)
            {
                if (s.kind != k && s.kind != Kind.Abertura) list.Items.Add(new ListBoxItem { Content = s.kind == Kind.Noite ? "A história, em ordem" : (s.kind == Kind.Dia ? "De dia, entre as noites" : "Datas especiais"), Style = (Style)Resources["head"] }); k = s.kind;
                list.Items.Add(new ListBoxItem { Content = Label(s), Tag = s });
            }
            list.SelectionChanged += delegate { ListBoxItem i = list.SelectedItem as ListBoxItem; if (i != null && i.Tag != null) Load((Scene)i.Tag); };

            host.Children.Add(stage); host.SizeChanged += delegate { Fit(); }; Grid.SetColumn(host, 1); root.Children.Add(host); host.MouseLeftButtonDown += delegate(object o, MouseButtonEventArgs e) { if (e.ClickCount == 2) Full(!fs); else Toggle(); };
            Grid.SetColumn(bar, 1); Grid.SetRow(bar, 1); root.Children.Add(bar); StackPanel p = new StackPanel(); bar.Child = p;
            DockPanel line = new DockPanel(); DockPanel.SetDock(clock, Dock.Right); line.Children.Add(clock); line.Children.Add(pos); p.Children.Add(line); System.Windows.Automation.AutomationProperties.SetName(pos, "Posição na cena");
            pos.ValueChanged += delegate { if (moving) return; t = Math.Min(pos.Value, cur.dur - .01); ended = false; dirty = true; };
            p.Children.Add(name); p.Children.Add(about); DockPanel tools = new DockPanel { Margin = new Thickness(0, 10, 0, 0), LastChildFill = false }; p.Children.Add(tools);
            Button prev = new Button { Content = "Anterior" }, nx = new Button { Content = "Próxima" }; play = new Button { Content = "Pausar", MinWidth = 112 }; full = new Button { Content = "Tela cheia" };
            prev.Click += delegate { Step(-1); list.Focus(); }; nx.Click += delegate { Step(1); list.Focus(); }; play.Click += delegate { Toggle(); list.Focus(); }; full.Click += delegate { Full(!fs); };
            tools.Children.Add(prev); tools.Children.Add(play); tools.Children.Add(nx); tools.Children.Add(full); next.Margin = new Thickness(14, 0, 22, 0); next.VerticalAlignment = deco.VerticalAlignment = VerticalAlignment.Center; tools.Children.Add(next); if (d.DecoFor(DateTime.Now) != Deco.None) tools.Children.Add(deco);
            deco.Click += delegate { dirty = true; };
            p.Children.Add(new TextBlock { Text = "Espaço pausa. As setas ← e → voltam e avançam 5 segundos. F11 alterna a tela cheia e Esc sai dela.", FontSize = 12.5, Foreground = Br(0xB9BEE8), Margin = new Thickness(0, 12, 0, 0), TextWrapping = TextWrapping.Wrap });

            PreviewKeyDown += Keys; PreviewMouseMove += delegate { Point q = Mouse.GetPosition(this); if (Math.Abs(q.X - mouse.X) + Math.Abs(q.Y - mouse.Y) < 3) return; mouse = q; lastMove = sw.Elapsed.TotalSeconds; };
            Scene start = order.FirstOrDefault(s => s.id == first) ?? order[0]; Loaded += delegate { PresentationSource ps = PresentationSource.FromVisual(this); if (ps != null) stage.PixelScale = ps.CompositionTarget.TransformToDevice.M11; Select(start); list.Focus(); }; cur = start; CompositionTarget.Rendering += Draw;
        }

        static string Label(Scene s) { return s.kind == Kind.Noite && s.night <= 10 ? s.night + ". " + s.name : s.name; }
        static string Clock(double s) { int n = (int)Math.Max(0, s); return n / 60 + ":" + (n % 60).ToString("00"); }
        void Fit() { if (fs) { stage.Width = stage.Height = double.NaN; } else { double w = host.ActualWidth, h = host.ActualHeight; double z = Math.Min(w / 16, h / 9); stage.Width = Math.Max(1, z * 16); stage.Height = Math.Max(1, z * 9); } dirty = true; }
        void Select(Scene s) { foreach (object o in list.Items) { ListBoxItem i = (ListBoxItem)o; if (i.Tag == s) { if (list.SelectedItem == i) Load(s); else list.SelectedItem = i; list.ScrollIntoView(i); } } }
        void Load(Scene s)
        {
            cur = s; t = 0; ended = false; seed = rnd.Next(1, 100000); d.only = s.id; Pause(false); name.Text = s.kind == Kind.Noite && s.night <= 10 ? "Noite " + s.night + " · " + s.name : s.name; string a; about.Text = About.TryGetValue(s.id, out a) ? a : ""; moving = true; pos.Maximum = s.dur; pos.Value = 0; moving = false; dirty = true;
        }
        void Step(int n) { int i = order.IndexOf(cur) + n; if (i >= 0 && i < order.Count) Select(order[i]); else if (i < 0) Select(cur); }
        void Pause(bool v) { paused = v; play.Content = v ? "Continuar" : "Pausar"; }
        void Toggle() { if (ended) Load(cur); else Pause(!paused); }
        void Full(bool v)
        {
            if (fs == v) return; if (v) before = WindowState; fs = v; side.Visibility = v ? Visibility.Collapsed : Visibility.Visible; root.ColumnDefinitions[0].Width = new GridLength(v ? 0 : 272); Grid.SetRowSpan(host, v ? 2 : 1); bar.Background = v ? new SolidColorBrush(Color.FromArgb(0xE6, 0x15, 0x1A, 0x3F)) : Br(0x151A3F); full.Content = v ? "Sair da tela cheia" : "Tela cheia";
            if (v) { WindowState = WindowState.Normal; WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize; WindowState = WindowState.Maximized; } else { ResizeMode = ResizeMode.CanResize; WindowStyle = WindowStyle.SingleBorderWindow; WindowState = before; bar.Visibility = Visibility.Visible; Cursor = null; }
            lastMove = sw.Elapsed.TotalSeconds; Fit(); if (v) host.Focus(); else list.Focus();     // para o Espaço continuar pausando
        }
        void Keys(object o, KeyEventArgs e)
        {
            Key k = e.Key; bool onButton = Keyboard.FocusedElement is ButtonBase; e.Handled = true;
            if (k == Key.Space && !onButton) Toggle(); else if (k == Key.Left || k == Key.Right) { t = M.Cl((t + (k == Key.Left ? -5 : 5)) / cur.dur) * cur.dur; if (t >= cur.dur) t = cur.dur - .01; ended = false; dirty = true; }
            else if (k == Key.F11) Full(!fs); else if (k == Key.Escape && fs) Full(false); else e.Handled = false;
        }

        void Draw(object o, EventArgs e)
        {
            double n = sw.Elapsed.TotalSeconds, dt = Math.Min(.1, n - last); if (n - last < .012) return; last = n;
            if (fs) { bool show = n - lastMove < 3 || paused; if (bar.IsVisible != show) bar.Visibility = show ? Visibility.Visible : Visibility.Hidden; Cursor = show ? null : Cursors.None; }
            if (WindowState == WindowState.Minimized || stage.ActualWidth < 2) return; if (!paused && !ended) { t += dt; T += dt; dirty = true; }
            if (t >= cur.dur) { if (next.IsChecked == true && order.IndexOf(cur) < order.Count - 1) { Step(1); } else { t = cur.dur - Director.COVER - .02; ended = true; play.Content = "Ver de novo"; } }
            if (!dirty) return; dirty = false;
            try
            {
                d.deco = deco.IsChecked == true ? d.DecoFor(DateTime.Now) : Deco.None; Frame f = d.MakeFrame(cur, t, 100 + T, cur.kind == Kind.Abertura ? Director.HourTod(DateTime.Now.Hour) : cur.tod, seed);
                double wipe = 0; int dir = 1; if (!ended && t > cur.dur - Director.COVER) wipe = M.P(t, cur.dur - Director.COVER, cur.dur); else if (cur.kind != Kind.Abertura && t < Director.HOLD + Director.OPEN) { wipe = 1 - M.P(t, Director.HOLD, Director.HOLD + Director.OPEN); dir = -1; }
                stage.Compose(f, stage.ActualWidth, stage.ActualHeight, wipe, dir, f.tod, false);
            }
            catch (Exception x) { if (errors++ < 5) Program.Log(x); ended = true; }
            moving = true; pos.Value = t; moving = false; clock.Text = Clock(t) + " / " + Clock(cur.dur);
        }
    }
}

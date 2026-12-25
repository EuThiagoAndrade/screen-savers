// Janela de configuração (botão "Configurações..." do Windows): datas, recados e escolher uma cena para assistir.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WisThiago
{
    sealed class Config : Window
    {
        readonly Store st = Store.Load(); readonly TextBox bWis, bThi, bNos, bNotes; readonly ComboBox scenes; readonly TextBlock where, msg;
        public Config()
        {
            Title = "Wis & Thiago · Eu te dou a Lua"; Width = 640; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xFB, 0xFA)); FontFamily = new FontFamily("Segoe UI"); FontSize = 14; Foreground = new SolidColorBrush(Color.FromRgb(0x2E, 0x1F, 0x42));
            StackPanel p = new StackPanel { Margin = new Thickness(26, 20, 26, 22) }; Content = p;
            p.Children.Add(new TextBlock { Text = "Eu te dou a Lua", FontFamily = new FontFamily("Segoe Print"), FontWeight = FontWeights.Bold, FontSize = 26 });
            where = new TextBlock { Margin = new Thickness(0, 2, 0, 0), Opacity = .75, TextWrapping = TextWrapping.Wrap }; p.Children.Add(where); Where();
            Head(p, "Datas de vocês"); p.Children.Add(Note("Nesses dias a ilha faz festa. Use dia/mês. No dia do casal, com o ano, ela também conta o tempo juntos."));
            Grid g = new Grid { Margin = new Thickness(0, 8, 0, 0) }; for (int i = 0; i < 3; i++) g.ColumnDefinitions.Add(new ColumnDefinition()); p.Children.Add(g);
            bWis = Field(g, 0, "Aniversário da Wis", st.nWis); bThi = Field(g, 1, "Aniversário do Thiago", st.nThi); bNos = Field(g, 2, "Dia do casal (dd/mm/aaaa)", st.nNos);
            Head(p, "Recados para a Wis"); p.Children.Add(Note("Um por linha. Chegam de aviãozinho de papel, um de cada vez."));
            bNotes = new TextBox { Text = string.Join("\r\n", st.notes), AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 128, Margin = new Thickness(0, 8, 0, 0), Padding = new Thickness(8), VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; p.Children.Add(bNotes);
            Head(p, "Assistir cena a cena"); p.Children.Add(Note("Abre uma janela com pausa e a lista de cenas. Ali o mouse não fecha nada.")); DockPanel d = new DockPanel { Margin = new Thickness(0, 8, 0, 0) }; p.Children.Add(d); Button go = Btn("Assistir"); go.Margin = new Thickness(10, 0, 0, 0); DockPanel.SetDock(go, Dock.Right); d.Children.Add(go);
            scenes = new ComboBox { Padding = new Thickness(8, 6, 8, 6) }; foreach (Scene s in Scenes.All()) if (s.kind != Kind.Abertura) scenes.Items.Add(new ComboBoxItem { Tag = s.id, Content = (s.kind == Kind.Noite ? (s.night <= 10 ? "Noite " + s.night + " · " : "Fim · ") : (s.kind == Kind.Dia ? "De dia · " : "Data especial · ")) + s.name }); scenes.SelectedIndex = 0; d.Children.Add(scenes);
            go.Click += delegate { if (Keep()) Process.Start(new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, "/assistir /cena:" + ((ComboBoxItem)scenes.SelectedItem).Tag) { UseShellExecute = false }); };
            msg = new TextBlock { Margin = new Thickness(0, 14, 0, 0), Foreground = new SolidColorBrush(Color.FromRgb(0xB0, 0x2A, 0x4A)), TextWrapping = TextWrapping.Wrap }; p.Children.Add(msg);
            DockPanel f = new DockPanel { Margin = new Thickness(0, 8, 0, 0), LastChildFill = false }; p.Children.Add(f);
            Button re = Btn("Recomeçar a história"); re.Click += delegate { if (MessageBox.Show(this, "Voltar para a primeira noite? As datas e os recados continuam salvos.", "Recomeçar", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) { st.night = 1; st.slot = 0; st.cycle = 0; st.recent.Clear(); st.Save(); Where(); } }; f.Children.Add(re);
            Button ok = Btn("Salvar"); ok.IsDefault = true; DockPanel.SetDock(ok, Dock.Right); ok.Click += delegate { if (Keep()) Close(); }; f.Children.Add(ok);
            Button no = Btn("Cancelar"); no.IsCancel = true; no.Margin = new Thickness(0, 0, 10, 0); DockPanel.SetDock(no, Dock.Right); no.Click += delegate { Close(); }; f.Children.Add(no);
        }
        void Where() { Scene s = Scenes.All().First(x => x.kind == Kind.Noite && x.night == st.night); where.Text = "A história está em: " + (st.night <= 10 ? "noite " + st.night + ", " : "") + s.name + (st.cycle > 0 ? ". Voltas completas: " + st.cycle : "") + "."; }
        bool Keep()
        {
            foreach (TextBox b in new[] { bWis, bThi, bNos }) { int d, m, y; if (b.Text.Trim().Length > 0 && !Store.ParseDate(b.Text, out d, out m, out y)) { msg.Text = "Não entendi a data \"" + b.Text + "\". Use dia/mês, por exemplo 05/08."; b.Focus(); return false; } }
            st.nWis = bWis.Text.Trim(); st.nThi = bThi.Text.Trim(); st.nNos = bNos.Text.Trim();
            string[] n = bNotes.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0).ToArray(); st.notes = n.Length > 0 ? n : Store.Default; st.Save(); msg.Text = ""; return true;
        }
        static void Head(Panel p, string s) { p.Children.Add(new TextBlock { Text = s, FontWeight = FontWeights.SemiBold, FontSize = 16, Margin = new Thickness(0, 20, 0, 0) }); }
        static TextBlock Note(string s) { return new TextBlock { Text = s, Opacity = .75, TextWrapping = TextWrapping.Wrap, FontSize = 13, Margin = new Thickness(0, 2, 0, 0) }; }
        static Button Btn(string s) { return new Button { Content = s, Padding = new Thickness(16, 7, 16, 7), MinWidth = 96 }; }
        static TextBox Field(Grid g, int c, string label, string v)
        {
            StackPanel s = new StackPanel { Margin = new Thickness(c == 0 ? 0 : 6, 0, c == 2 ? 0 : 6, 0) }; Grid.SetColumn(s, c); g.Children.Add(s); s.Children.Add(new TextBlock { Text = label, FontSize = 13 });
            TextBox t = new TextBox { Text = v, Padding = new Thickness(6), Margin = new Thickness(0, 4, 0, 0) }; System.Windows.Automation.AutomationProperties.SetName(t, label); s.Children.Add(t); return t;
        }
    }
}

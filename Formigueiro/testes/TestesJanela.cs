// Abre as janelas de verdade, atrás das outras e sem tomar o foco, mexe nelas como uma pessoa mexeria e fotografa cada passo.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Formigueiro
{
    static partial class Simulador
    {
        /// <summary>Uma colônia com o diário inteiro, vivida depressa: diario semente dias pasta [número] [nome].</summary>
        static void Diario(long semente, int dias, string pasta, int numero, string nome)
        {
            Cofre.Pasta = pasta; Directory.CreateDirectory(pasta); DateTime ini = DateTime.Now.AddHours(-dias * 24 * .16); Colonia c = new Colonia(semente, numero, nome, ini); Historia h = Historia.Nova(c); c.aoFecharDia = delegate(Colonia x, DateTime q) { h.Anotar(x, q); }; double t = 0; Stopwatch sw = Stopwatch.StartNew();
            while (!c.encerrada && c.eco.dia < dias) { int f = c.eco.jardins < 12 && c.eco.dia < 600 ? 20 : 80; c.Passo(ini.AddHours(t * 168 / 45), f, false); t += f / 36000.0; } for (int i = 0; i < 3000 && !c.encerrada; i++) c.Passo(DateTime.Now, 1, false); if (c.encerrada) Cofre.Registrar(c, DateTime.Now, "ciclo completo"); Cofre.Gravar(Cofre.Empacotar(c));
            Console.WriteLine(F("semente {0}: dia {1}, {2} dias no diário de {3} KB, encerrada {4}; {5:0} s", semente, c.eco.dia, h.dias.Count, new FileInfo(Historia.Arquivo(numero)).Length / 1024, c.encerrada, sw.Elapsed.TotalSeconds));
        }

        [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, int f);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Caixa r); struct Caixa { public int e, c, d, b; }
        static string prefixo; static int fotos;
        static void Retratar(Window w, string nome) { Caixa r; IntPtr h = new WindowInteropHelper(w).Handle; GetWindowRect(h, out r); using (Bitmap b = new Bitmap(Math.Max(8, r.d - r.e), Math.Max(8, r.b - r.c))) { using (Graphics g = Graphics.FromImage(b)) { IntPtr dc = g.GetHdc(); PrintWindow(h, dc, 2); g.ReleaseHdc(dc); } b.Save(prefixo + "-" + nome + ".png"); fotos++; } }
        static T Campo<T>(object o, string n) { return (T)o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).GetValue(o); }
        static void Chamar(object o, string n, params object[] a) { o.GetType().GetMethods(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).First(m => m.Name == n && m.GetParameters().Length == a.Length).Invoke(o, a); }
        static void Clicar(ButtonBase b) { b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)); }
        /// <summary>Faz uma lista de passos, cada um depois de alguns segundos, e fecha tudo no fim.</summary>
        static void Roteiro(Window w, params object[] passos)
        {
            int i = 0; DispatcherTimer t = new DispatcherTimer { Interval = TimeSpan.FromSeconds((double)passos[0]) }; t.Tick += delegate { Action a = (Action)passos[i + 1]; i += 2; t.Stop(); try { a(); } catch (Exception e) { Confere(false, "passo " + i / 2 + ": " + (e.InnerException ?? e)); } if (i < passos.Length) { t.Interval = TimeSpan.FromSeconds((double)passos[i]); t.Start(); } else Application.Current.Shutdown(); }; w.ContentRendered += delegate { t.Start(); };
        }
        static void VerVisitar(string pasta, string saida)
        {
            Cofre.Pasta = pasta; prefixo = saida; Environment.SetEnvironmentVariable("FORMIGUEIRO_DISCRETO", "1"); Application app = new Application(); app.DispatcherUnhandledException += delegate(object o, DispatcherUnhandledExceptionEventArgs e) { Confere(false, "erro na janela: " + e.Exception); e.Handled = true; }; Visitar v = new Visitar(); string foto = Path.Combine(pasta, "teste.png"); byte[] antes = File.Exists(Cofre.Principal) ? File.ReadAllBytes(Cofre.Principal) : null; Slider tempo = Campo<Slider>(v, "tempo"); Livro livro = null;
            Roteiro(v, 4.0, (Action)delegate { Retratar(v, "ninho"); Chamar(v, "Aproximar", 9f, .30, .42); }, 2.0, (Action)delegate { Retratar(v, "perto"); Chamar(v, "Aproximar", 20f, .5, .5); }, 2.0, (Action)delegate { Retratar(v, "macro"); for (int i = 0; i < 30; i++) Chamar(v, "Arrastar", 60.0, -40.0); }, 1.5, (Action)delegate { Retratar(v, "canto"); Clicar(Campo<ToggleButton>(v, "bChao")); }, 2.5, (Action)delegate { Retratar(v, "chao"); Chamar(v, "Aproximar", 14f, .5, .7); }, 2.0, (Action)delegate { Retratar(v, "chaoperto"); Clicar(Campo<ToggleButton>(v, "bPasseio")); }, 3.0, (Action)delegate { Retratar(v, "passeio"); Clicar(Campo<Button>(v, "bHistoria")); },
                9.0, (Action)delegate { Retratar(v, "historia1"); if (tempo.IsVisible) tempo.Value = .5; }, 1.5, (Action)delegate { Retratar(v, "historia2"); double p = tempo.Value; Confere(!tempo.IsVisible || Math.Abs(p - .5) < .01, "a história para onde a pessoa solta a barra (" + p.ToString("0.00") + ")"); Clicar(Campo<Button>(v, "bHoje")); }, 4.0, (Action)delegate { Retratar(v, "hoje"); Campo<Sala>(v, "sala").Gravar(foto); Confere(new FileInfo(foto).Length > 200000, "a imagem é salva (" + new FileInfo(foto).Length / 1024 + " KB)"); v.Width = 900; v.Height = 520; },
                1.5, (Action)delegate { Retratar(v, "pequena"); livro = new Livro(Campo<Colonia>(v, "c")); livro.WindowStartupLocation = WindowStartupLocation.CenterScreen; livro.Show(); }, 1.0, (Action)delegate { Retratar(livro, "livro"); livro.Close(); });
            app.Run(v); Confere(antes == null || File.ReadAllBytes(Cofre.Principal).SequenceEqual(antes), "visitar não muda a colônia"); Confere(!File.Exists(Cofre.Arq("erros.txt")), "nenhum erro anotado"); Console.WriteLine("  " + fotos + " fotos; memória " + Process.GetCurrentProcess().WorkingSet64 / 1048576 + " MB");
        }
        static void VerConfigurar(string pasta, string saida)
        {
            Cofre.Pasta = pasta; prefixo = saida; Environment.SetEnvironmentVariable("FORMIGUEIRO_DISCRETO", "1"); Application app = new Application(); app.DispatcherUnhandledException += delegate(object o, DispatcherUnhandledExceptionEventArgs e) { Confere(false, "erro na janela: " + e.Exception); e.Handled = true; }; Configurar w = new Configurar(); app.ShutdownMode = ShutdownMode.OnExplicitShutdown; ComboBox cidade = Campo<ComboBox>(w, "cidade"); TextBox lat = Campo<TextBox>(w, "lat"), lon = Campo<TextBox>(w, "lon"), nome = Campo<TextBox>(w, "nome"); TextBlock aviso = Campo<TextBlock>(w, "aviso"); Func<bool> salvar = delegate { return (bool)typeof(Configurar).GetMethod("Guardar", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(w, null); };
            Roteiro(w, 1.0, (Action)delegate { Retratar(w, "config"); foreach (ComboBoxItem i in cidade.Items) if ((string)i.Tag == "coordenadas") cidade.SelectedItem = i; lat.Text = "95"; lon.Text = "-56,1"; Confere(!salvar() && aviso.Text != "", "latitude impossível é recusada, com explicação"); }, .5, (Action)delegate { Retratar(w, "coordenadas"); lat.Text = "-15,6"; nome.Text = "  Pequi|do\tCerrado, com um nome comprido demais "; Campo<ComboBox>(w, "ritmo").SelectedIndex = 2; Campo<ComboBox>(w, "limite").SelectedIndex = 4; Campo<ComboBox>(w, "outros").SelectedIndex = 1; Campo<ComboBox>(w, "aranha").SelectedIndex = 2; Campo<ComboBox>(w, "escurecer").SelectedIndex = 0; bool ok = salvar(); Preferencias p = Preferencias.Ler(); Confere(ok && p.ritmo == 4 && p.limiteHoras == 0 && p.outros == Outros.Espelhar && p.aranha == OpAranha.Sem && p.escurecer == Escurecer.Nao && p.cidade == "coordenadas" && Math.Abs(p.latitude + 15.6) < 1e-6 && Math.Abs(p.longitude + 56.1) < 1e-6 && p.nome.Length <= 24 && !p.nome.Contains("|"), "tudo o que foi escolhido volta do arquivo (nome: " + p.nome + ")"); });
            w.Show(); app.Run(); int n = Cofre.Livro().Count; string av; Colonia c = Cofre.Abrir(false, out av); if (c != null) { Sala.Retrato(c, Sessao.Album(c.numero)); Confere(File.Exists(Sessao.Album(c.numero)), "o retrato da colônia fica guardado (" + new FileInfo(Sessao.Album(c.numero)).Length / 1024 + " KB)"); Confere(Motor.Recomecar(Preferencias.Ler(), DateTime.Now), "recomeçar funciona"); Colonia d = Cofre.Abrir(false, out av); Confere(d != null && d.numero == c.numero + 1 && d.abertura >= 0 && Cofre.Livro().Count == n + 1, "a colônia vai para o Livro e outra rainha chega"); }
            Confere(!File.Exists(Cofre.Arq("erros.txt")), "nenhum erro anotado");
        }
    }
}

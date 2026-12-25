// Entrada do protetor de tela: /s mostra, /p <janela> miniatura do Windows, /c configura, /assistir abre a janela cena a cena.
// Ferramentas de desenvolvimento: /folha <cena> <arquivo.png> [quadros] [largura] e /icone <arquivo.ico>
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WF = System.Windows.Forms;

[assembly: AssemblyTitle("Eu Te Dou a Lua")]
[assembly: AssemblyDescription("Eu te dou a Lua: um protetor de tela com história")]
[assembly: AssemblyProduct("Wis & Thiago")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace WisThiago
{
    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int l, t, r, b; }

        static double measure;                 // /medir:<segundos> fecha sozinho e informa a fluidez
        [STAThread]
        static int Main(string[] args)
        {
            string a = args.Length > 0 ? args[0].Trim().ToLowerInvariant() : "/c"; string scene = null;
            foreach (string s in args) if (s.StartsWith("/cena:")) scene = s.Substring(6); else if (s.StartsWith("/medir:")) measure = double.Parse(s.Substring(7), CultureInfo.InvariantCulture);
            try
            {
                if (a.StartsWith("/s") || a.StartsWith("-s")) { Show(scene); return 0; }
                if (a.StartsWith("/p") || a.StartsWith("-p")) { string h = a.Length > 3 ? a.Substring(3) : (args.Length > 1 ? args[1] : "0"); Preview(new IntPtr(long.Parse(h))); return 0; }
                if (a == "/assistir") { new Application().Run(new Cinema(scene)); return 0; }
                if (a == "/folha") { Sheet(args); return 0; }
                if (a == "/roteiro") { Rehearse(args); return 0; }
                if (a == "/icone") { Icon(args[1]); return 0; }
                new Application().Run(new Config()); return 0;
            }
            catch (Exception e) { Log(e); return 1; }
        }
        public static void Log(Exception e) { try { Directory.CreateDirectory(Store.Dir); File.AppendAllText(Path.Combine(Store.Dir, "erros.txt"), DateTime.Now + " " + e + "\r\n\r\n"); } catch { } }

        // ---------------------------------------------------------------- tela cheia
        static void Show(string scene)
        {
            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
            Application app = new Application(); app.ShutdownMode = ShutdownMode.OnExplicitShutdown; Director d = new Director(Store.Load()); if (scene != null && d.Find(scene) != null) d.only = scene;
            List<Stage> stages = new List<Stage>(); Point? first = null; Stopwatch sw = Stopwatch.StartNew(); bool closing = false;
            Action<string> quit = delegate(string why) { if (closing) return; closing = true; if (measure > 0) Console.WriteLine("fechou por: " + why + " aos " + sw.ElapsedMilliseconds + " ms"); app.Shutdown(); };
            foreach (WF.Screen sc in WF.Screen.AllScreens.OrderByDescending(s => s.Primary))
            {
                System.Drawing.Rectangle b = sc.Bounds; Stage st = new Stage(); stages.Add(st);
                Window w = new Window { WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, Topmost = measure <= 0, ShowActivated = measure <= 0, Background = Brushes.Black, Cursor = Cursors.None, Content = st, Title = "Wis & Thiago", WindowStartupLocation = WindowStartupLocation.Manual, Left = b.Left, Top = b.Top, Width = 400, Height = 300 };
                w.SourceInitialized += delegate { IntPtr h = new WindowInteropHelper(w).Handle; SetWindowPos(h, new IntPtr(measure > 0 ? 1 : -1), b.Left, b.Top, b.Width, b.Height, measure > 0 ? 0x0050u : 0x0040u); PresentationSource ps = PresentationSource.FromVisual(w); if (ps != null) st.PixelScale = ps.CompositionTarget.TransformToDevice.M11; };
                w.KeyDown += delegate(object o, KeyEventArgs e) { quit("tecla " + e.Key); }; w.MouseDown += delegate { quit("clique"); }; w.MouseWheel += delegate { quit("roda do mouse"); };
                w.MouseMove += delegate
                {
                    if (measure > 0) return;      // medindo atrás das outras janelas
                    System.Drawing.Point c = WF.Cursor.Position; Point p = new Point(c.X, c.Y); if (first == null || sw.ElapsedMilliseconds < 700) { first = p; return; }
                    if (Math.Abs(p.X - first.Value.X) + Math.Abs(p.Y - first.Value.Y) > 14) quit("mouse de " + first.Value + " para " + p);
                };
                w.Closed += delegate { quit("janela fechada"); }; w.Show(); if (sc.Primary && measure <= 0) { w.Activate(); w.Focus(); }
            }
            Loop(d, stages, delegate { return true; }); app.Run();
        }
        static void Loop(Director d, List<Stage> stages, Func<bool> alive)
        {
            Stopwatch sw = Stopwatch.StartNew(); double last = 0, worst = 0, work = 0; int errors = 0, count = 0, slow = 0, tick = 0; TimeSpan prev = TimeSpan.Zero;
            CompositionTarget.Rendering += delegate(object s, EventArgs e)
            {
                TimeSpan rt = ((RenderingEventArgs)e).RenderingTime; if (rt == prev) return; prev = rt;
                // monitores de 120/144 Hz não precisam de tudo isso: ~60 quadros na tomada, ~30 na bateria
                bool battery = WF.SystemInformation.PowerStatus.PowerLineStatus == WF.PowerLineStatus.Offline; if (sw.Elapsed.TotalSeconds - last < (battery ? .028 : .012)) return;
                if (!alive()) { Application.Current.Shutdown(); return; }
                double n = sw.Elapsed.TotalSeconds, dt = Math.Min(.1, n - last); if (n > 2) { count++; worst = Math.Max(worst, n - last); if (n - last > .034) slow++; } last = n;
                try
                {
                    d.Tick(dt); double wipe, wt; int dir; Frame f = d.Build(out wipe, out dir, out wt);
                    tick++;     // telas secundárias só têm céu: metade dos quadros basta
                    for (int i = 0; i < stages.Count; i++) if (stages[i].ActualWidth > 1 && (i == 0 || (tick + i) % 2 == 0)) stages[i].Compose(f, stages[i].ActualWidth, stages[i].ActualHeight, wipe, dir, wt, i > 0);
                    if (n > 2) work += sw.Elapsed.TotalSeconds - n;
                    if (measure > 0 && n > measure) { Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "quadros/s={0:0.0} pior={1:0}ms lentos={2}/{3} montagem_media={4:0.0}ms telas={5} erros={6}", count / (n - 2), worst * 1000, slow, count, work / count * 1000, stages.Count, errors)); Application.Current.Shutdown(); }
                }
                catch (Exception x) { if (errors++ < 5) Log(x); d.Skip(); }     // uma cena com problema nunca derruba a história
            };
        }
        // ---------------------------------------------------------------- miniatura do painel do Windows
        static void Preview(IntPtr parent)
        {
            RECT r; if (!IsWindow(parent) || !GetClientRect(parent, out r)) return; Application app = new Application(); app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            HwndSourceParameters p = new HwndSourceParameters("preview", r.r, r.b) { ParentWindow = parent, WindowStyle = 0x50000000, PositionX = 0, PositionY = 0 };
            HwndSource src = new HwndSource(p); Stage st = new Stage(); double m = src.CompositionTarget.TransformToDevice.M11; st.PixelScale = m; st.Width = r.r / m; st.Height = r.b / m; src.RootVisual = st;
            Loop(new Director(Store.Load()) { preview = true }, new List<Stage> { st }, delegate { return IsWindow(parent); }); app.Run();
        }
        // ---------------------------------------------------------------- folha de contato (para revisar cenas sem ocupar a tela)
        static void Sheet(string[] a)
        {
            string id = a[1], file = a[2]; int n = a.Length > 3 ? int.Parse(a[3]) : 12, w = a.Length > 4 ? int.Parse(a[4]) : 640; double from = a.Length > 5 ? double.Parse(a[5], CultureInfo.InvariantCulture) : -1, to = a.Length > 6 ? double.Parse(a[6], CultureInfo.InvariantCulture) : -1;
            string date = a.Length > 7 ? a[7] : null; double tod = a.Length > 8 ? double.Parse(a[8], CultureInfo.InvariantCulture) : double.NaN; double ar = a.Length > 9 ? double.Parse(a[9], CultureInfo.InvariantCulture) : 16.0 / 9;
            Store so = new Store(); so.nNos = "15/03/2015"; Director d = new Director(so) { only = id }; if (date != null) { DateTime q = DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture); d.now = delegate { return q; }; } else d.now = delegate { return new DateTime(2026, 8, 5); };
            d.deco = d.DecoFor(d.now()); Scene s = d.Find(id); int h = (int)(w / ar), cols = Math.Min(n, w > 1000 ? 1 : (w > 500 ? 3 : 4)), rows = (n + cols - 1) / cols; if (from < 0) { from = s.dur * .5 / n; to = s.dur - from; }
            DrawingVisual v = new DrawingVisual(); Stage st = new Stage(); st.Measure(new Size(w, h)); st.Arrange(new Rect(0, 0, w, h)); G g = new G(); double worst = 0;
            using (g.dc = v.RenderOpen()) for (int i = 0; i < n; i++)
                {
                    double t = n == 1 ? from : from + (to - from) * i / (n - 1); Stopwatch q = Stopwatch.StartNew(); Frame f = d.MakeFrame(s, t, 100 + t, double.IsNaN(tod) ? s.tod : tod, 7); st.Compose(f, w, h, 0, 1, 1, false); if (i > 1) worst = Math.Max(worst, q.Elapsed.TotalMilliseconds);
                    RenderTargetBitmap b = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32); b.Render(st); int cx = (i % cols) * w, cy = (i / cols) * h; g.dc.DrawImage(b, new Rect(cx, cy, w, h)); if (n > 1) g.Txt(t.ToString("0.0", CultureInfo.InvariantCulture), cx + 34, cy + 16, 15, 0xFFFFFF, 0, 5);
                }
            RenderTargetBitmap o = new RenderTargetBitmap(cols * w, rows * h, 96, 96, PixelFormats.Pbgra32); o.Render(v); Save(o, file); Console.WriteLine(id + " dur=" + s.dur + " montagem_max=" + worst.ToString("0.0") + "ms");
        }
        // ---------------------------------------------------------------- ensaio: percorre a história toda, sem janela e sem gravar, à procura de erros
        static void Rehearse(string[] a)
        {
            Store.Dry = true; DateTime day = a.Length > 1 ? DateTime.ParseExact(a[1], "yyyy-MM-dd", CultureInfo.InvariantCulture) : DateTime.Now; double hours = a.Length > 2 ? double.Parse(a[2], CultureInfo.InvariantCulture) : 1; double w = 480, h = 270;
            Store so = new Store(); so.nWis = "05/05"; so.nThi = "09/09"; so.nNos = "15/03/2015"; Director d = new Director(so) { now = delegate { return day; } }; Stage st = new Stage(); st.Measure(new Size(w, h)); st.Arrange(new Rect(0, 0, w, h)); RenderTargetBitmap b = new RenderTargetBitmap(480, 270, 96, 96, PixelFormats.Pbgra32);
            Scene prev = null; double total = 0; int errors = 0, scenes = 0, frames = 0; Dictionary<string, int> seen = new Dictionary<string, int>(); System.Text.StringBuilder log = new System.Text.StringBuilder();
            while (total < hours * 3600)
            {
                d.Tick(.83); total += .83; double wipe, wt; int dir; if (d.cur != prev) { prev = d.cur; scenes++; int c; seen.TryGetValue(prev.id, out c); seen[prev.id] = c + 1; log.Append((log.Length > 0 ? " > " : "") + prev.id + "(" + so.night + "." + so.slot + ")"); }
                try { Frame f = d.Build(out wipe, out dir, out wt); st.Compose(f, w, h, wipe, dir, wt, false); if (frames++ % 6 == 0) b.Render(st); }
                catch (Exception x) { errors++; if (errors < 6) Console.WriteLine("ERRO em " + d.cur.id + " t=" + d.t.ToString("0.0") + ": " + x); d.Skip(); }
            }
            Console.WriteLine(log); Console.WriteLine("cenas=" + scenes + " quadros=" + frames + " erros=" + errors + " voltas=" + so.cycle); foreach (Scene s in d.all) if (!seen.ContainsKey(s.id)) Console.WriteLine("  nao tocou: " + s.id);
        }
        static void Save(BitmapSource b, string file) { PngBitmapEncoder e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using (FileStream f = File.Create(file)) e.Save(f); }
        static void Icon(string file)
        {
            int[] sizes = { 256, 64, 48, 32, 16 }; List<byte[]> png = new List<byte[]>();
            foreach (int z in sizes)
            {
                DrawingVisual v = new DrawingVisual(); G g = new G(); using (g.dc = v.RenderOpen()) using (g.At(0, 0, 0, z / 256.0))
                {
                    g.Ell(128, 128, 126, 126, 0x2A3380); using (g.Clip("M2,128 A126,126 0 1 0 254,128 A126,126 0 1 0 2,128Z"))
                    {
                        g.Glow(128, 96, 150, 0xFFF0B8, .55); g.Raw = true; using (g.At(136, 74, -35, 62)) g.Path("M.639,-.769 A1,1 0 1 0 .639,.769 A.8,.8 0 1 1 .639,-.769Z", 0xFFE993, 0xB98545, .05); g.Raw = false;
                        foreach (bool b0 in new[] { true, false }) { Pup q = new Pup(b0, 1); q.x = b0 ? 82 : 175; q.y = 268; q.s = 1.06; q.dir = b0 ? 1 : -1; q.shadow = 0; q.eye = Eye.Open; q.headRot = 4; q.Draw(g); }
                    }
                    g.Ell(128, 128, 125, 125, G.N, 0x1B2158, 5);
                }
                RenderTargetBitmap b = new RenderTargetBitmap(z, z, 96, 96, PixelFormats.Pbgra32); b.Render(v); PngBitmapEncoder e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using (MemoryStream m = new MemoryStream()) { e.Save(m); png.Add(m.ToArray()); }
            }
            using (BinaryWriter w = new BinaryWriter(File.Create(file)))
            {
                w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length); int off = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++) { w.Write((byte)(sizes[i] % 256)); w.Write((byte)(sizes[i] % 256)); w.Write((short)0); w.Write((short)1); w.Write((short)32); w.Write(png[i].Length); w.Write(off); off += png[i].Length; }
                foreach (byte[] b in png) w.Write(b);
            }
        }
    }
}

// Assiste à colônia com a câmera de verdade, sem janela, e monta folhas com um retrato a cada tantos segundos.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        sealed class Folha
        {
            readonly List<Bitmap> l = new List<Bitmap>(); readonly int w; public Folha(int w) { this.w = w; }
            public void Por(Pintor p, string nome) { p.Mostrar(false, 0, 0, 1, 0, 1, 0, 0); PorTela(p, nome); }
            /// <summary>A última imagem, já com legenda, brilho e fusão.</summary>
            public void PorTela(Pintor p, string nome) { byte[] v = p.Imagem(); using (Bitmap b = new Bitmap(p.w, p.h, PixelFormat.Format32bppRgb)) { BitmapData d = b.LockBits(new Rectangle(0, 0, p.w, p.h), ImageLockMode.WriteOnly, b.PixelFormat); Marshal.Copy(v, 0, d.Scan0, v.Length); b.UnlockBits(d); int h = w * p.h / p.w; Bitmap m = new Bitmap(w, h); using (Graphics g = Graphics.FromImage(m)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(b, 0, 0, w, h); using (Font f = new Font("Segoe UI", 12, GraphicsUnit.Pixel)) { g.DrawString(nome, f, Brushes.Black, 7, 5); g.DrawString(nome, f, Brushes.Yellow, 6, 4); } } l.Add(m); } }
            public void Gravar(string arq, int col) { if (l.Count == 0) return; int h = l[0].Height, n = (l.Count + col - 1) / col; using (Bitmap b = new Bitmap(w * col, h * n)) using (Graphics g = Graphics.FromImage(b)) { for (int i = 0; i < l.Count; i++) g.DrawImage(l[i], i % col * w, i / col * h); b.Save(arq, ImageFormat.Png); } }
        }
        /// <summary>Quanto demora cada parte do que é montado na abertura, uma de cada vez e depois todas juntas.</summary>
        static void MedirAbertura()
        {
            Gpu g = new Gpu(IntPtr.Zero, 640, 360, false); Pintor p = new Pintor(g, 640, 360, false); Colonia c = Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), "dia420"); Action<string, Action> t = delegate(string n, Action a) { Stopwatch s = Stopwatch.StartNew(); a(); long m = s.ElapsedMilliseconds; s.Restart(); a(); Console.WriteLine(F("  {0,-28} {1,5} ms na primeira vez, {2,5} ms na segunda", n, m, s.ElapsedMilliseconds)); };
            t("formiga cortadeira", delegate { new Casca(p, 0, 0); }); t("soldado", delegate { new Casca(p, 1, 0); }); t("folhas cortadas", delegate { Parallel.For(0, 10, i => { p.Novo(Malhas.Folha(i)); p.Novo(Malhas.Folha(i, true)); }); }); t("pedras do chão", delegate { new Cascalho(p); }); t("crias", delegate { p.Novo(Crias.Larva(.035f)); p.Novo(Crias.Larva(.10f)); p.Novo(Crias.Pupa(.022f)); p.Novo(Crias.Pupa(.06f)); for (int i = 0; i < 3; i++) p.Novo(Crias.Ovos(i, .035f)); for (int i = 0; i < 4; i++) p.Novo(Crias.Lasca(i)); });
            t("capim", delegate { Parallel.For(0, 12, i => { p.Novo(Malhas.Capim(i)); p.Novo(Malhas.Capim(i, true)); }); for (int i = 0; i < 3; i++) p.Novo(Malhas.Espiga(3 + i * 5)); }); Oficina of = new Oficina(Oficina.Linhas); Cascalho k = new Cascalho(p); t("terreno do corte", delegate { new Corte(p, of, k, c); }); Palco q = null; t("palco inteiro", delegate { q = new Palco(p, of, k, c); }); t("palco com molde", delegate { new Palco(p, of, k, c, q); });
        }
        static void Memoria(Pintor p, string quando)
        {
            long solto = GC.GetTotalMemory(false) >> 20; GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); long b = 0; int n = 0; Dictionary<int, long> mat = new Dictionary<int, long>(); lock (p.lotes) foreach (Lote l in p.lotes) if (l.vb != null) { long k = l.vb.bytes + l.ib.bytes; b += k; n++; long q; mat.TryGetValue(l.material, out q); mat[l.material] = q + k; } string s = ""; foreach (KeyValuePair<int, long> k in mat) s += " " + k.Key + ":" + (k.Value >> 20); Process e = Process.GetCurrentProcess(); e.Refresh();
            Console.WriteLine("  memória (" + quando + "): programa " + (e.PrivateMemorySize64 >> 20) + " MB, em uso agora " + (e.WorkingSet64 >> 20) + ", gerenciada " + solto + " antes e " + (GC.GetTotalMemory(false) >> 20) + " depois da coleta, malhas " + n + " com " + (b >> 20) + " MB (por material" + s + ")");
        }
        /// <summary>filme saída.png amostra|nova "data hora" segundos cada [w h] [eco] [parado] [pressa]: o tempo corre até quatro vezes mais rápido que o relógio.</summary>
        static void Filmar(string[] a)
        {
            float seg = N(a[4]), cada = N(a[5]); int w = a.Length > 6 ? int.Parse(a[6]) : 1920, h = a.Length > 7 ? int.Parse(a[7]) : 1080; bool eco = Array.IndexOf(a, "eco") > 0, parado = Array.IndexOf(a, "parado") > 0; DateTime quando = DateTime.ParseExact(a[3], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture); Colonia c = a[2] == "nova" ? new Colonia(100, 1, "", quando) : Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[2]);
            Preferencias pr = new Preferencias { cidade = "Cuiabá" }; if (Array.IndexOf(a, "fixo") > 0) pr.enquadre = Enquadre.AbertoFixo; if (Array.IndexOf(a, "perto") > 0) pr.enquadre = Enquadre.MaisPerto; if (Array.IndexOf(a, "aranha") > 0) pr.aranha = OpAranha.Normal; Stopwatch s = Stopwatch.StartNew(); using (Sala sala = new Sala(IntPtr.Zero, w, h, c, pr, parado, eco ? 1 : 0))
            {
                sala.Relogio = quando.AddHours(4); sala.comEntrada = false; string nome = ""; Stopwatch t = new Stopwatch(); sala.dir.anotar = delegate(Tomada x) { nome = x.assunto + F(" {0:0.0}x a {1:0.0}x", x.a.zoom, x.b.zoom); Console.WriteLine(F("{0,6:0.0} s  {1,-7} {2}", sala.dir.total, x.classe, nome)); }; Memoria(sala.p, "palco"); sala.Aquecer(); Memoria(sala.p, "aquecida"); Console.WriteLine("primeira cena em " + s.ElapsedMilliseconds + " ms"); Folha fo = new Folha(w > h ? 640 : 300); const float dt = 1 / 20f; double pior = 0, soma = 0; int lentos = 0, n = 0; float prox = 0; int passo = 0;
                for (float q = 0; q < seg; q += dt) { Stopwatch u = Stopwatch.StartNew(); if (passo++ % 2 == 0) c.Passo(quando, 1, false); sala.Quadro(dt, passo % 2 == 0 ? .5f : 0); sala.p.Esperar(); double ms = u.Elapsed.TotalMilliseconds; if (n++ > 4) { soma += ms; if (ms > pior) pior = ms; if (ms > 45) { lentos++; Console.WriteLine(F("        travou {0:0} ms em {1:0.0} s ({2})", ms, q, nome)); } } if (q >= prox) { fo.Por(sala.p, F("{0:0} s  {1}", q, nome)); prox += cada; } int resta = (int)(dt * 250 - u.Elapsed.TotalMilliseconds); if (resta > 0) Thread.Sleep(resta); }
                Memoria(sala.p, "fim"); fo.Gravar(a[1], w > h ? 3 : 6); Console.WriteLine(F("média {0:0.0} ms, pior {1:0} ms, {2} quadros acima de 45 ms; {3} MB", soma / n, pior, lentos, Process.GetCurrentProcess().PrivateMemorySize64 >> 20));
            }
        }
    }
}

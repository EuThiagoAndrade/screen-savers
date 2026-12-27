// Prepara as texturas do programa a partir das imagens aprovadas em assets.
// Uso: Simulador.exe texturas <pasta assets> <pasta de saída>. Só precisa rodar de novo se as imagens mudarem.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

static class Texturas
{
    sealed class Img
    {
        public int w, h; public float[] c;     // RGB de 0 a 255
        public Img(int w, int h) { this.w = w; this.h = h; c = new float[w * h * 3]; }
        public static Img Ler(string arq, Rectangle r)
        {
            using (Bitmap b = new Bitmap(arq))
            {
                BitmapData d = b.LockBits(r, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb); byte[] v = new byte[d.Stride * r.Height]; Marshal.Copy(d.Scan0, v, 0, v.Length); b.UnlockBits(d); Img o = new Img(r.Width, r.Height);
                for (int y = 0; y < o.h; y++) for (int x = 0; x < o.w; x++) for (int k = 0; k < 3; k++) o.c[(y * o.w + x) * 3 + k] = v[y * d.Stride + x * 3 + 2 - k]; return o;
            }
        }
        public void Gravar(string arq, long q)
        {
            using (Bitmap b = new Bitmap(w, h, PixelFormat.Format24bppRgb))
            {
                BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb); byte[] v = new byte[d.Stride * h];
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int k = 0; k < 3; k++) v[y * d.Stride + x * 3 + 2 - k] = (byte)Math.Max(0, Math.Min(255, c[(y * w + x) * 3 + k] + .5f));
                Marshal.Copy(v, 0, d.Scan0, v.Length); b.UnlockBits(d);
                foreach (ImageCodecInfo i in ImageCodecInfo.GetImageEncoders()) if (i.MimeType == "image/jpeg") { EncoderParameters p = new EncoderParameters(1); p.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, q); b.Save(arq, i, p); }
            }
        }
        public float[] Lum() { float[] l = new float[w * h]; for (int i = 0; i < l.Length; i++) l[i] = .3f * c[i * 3] + .59f * c[i * 3 + 1] + .11f * c[i * 3 + 2]; return l; }
    }
    static float[] Borrar(float[] s, int w, int h, int r, bool roda)
    {
        float[] a = (float[])s.Clone(), b = new float[s.Length];
        for (int volta = 0; volta < 3; volta++)
        {
            Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float t = 0; int n = 0; for (int k = -r; k <= r; k++) { int q = x + k; if (roda) q = (q + w) % w; else if (q < 0 || q >= w) continue; t += a[y * w + q]; n++; } b[y * w + x] = t / n; } });
            Parallel.For(0, w, x => { for (int y = 0; y < h; y++) { float t = 0; int n = 0; for (int k = -r; k <= r; k++) { int q = y + k; if (roda) q = (q + h) % h; else if (q < 0 || q >= h) continue; t += b[q * w + x]; n++; } a[y * w + x] = t / n; } });
        }
        return a;
    }
    /// <summary>Tira a iluminação grande da foto e iguala a cor, para a luz do programa mandar.</summary>
    static void TirarLuz(Img m, int raio, float forca, float[] alvo)
    {
        for (int k = 0; k < 3; k++)
        {
            float[] l = new float[m.w * m.h]; for (int i = 0; i < l.Length; i++) l[i] = m.c[i * 3 + k]; float[] b = Borrar(l, m.w, m.h, raio, false);
            for (int i = 0; i < l.Length; i++) m.c[i * 3 + k] = Math.Min(250, l[i] * (float)Math.Pow(alvo[k] / Math.Max(10, b[i]), forca));
        }
    }
    static float Ruido(int x, int y, int s) { uint h = (uint)(x * 374761393 + y * 668265263 + s * 974634); h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xFFFF) / 65535f; }
    static float Suave(float x, float y, int s) { int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float u = x - ix, v = y - iy; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return (Ruido(ix, iy, s) * (1 - u) + Ruido(ix + 1, iy, s) * u) * (1 - v) + (Ruido(ix, iy + 1, s) * (1 - u) + Ruido(ix + 1, iy + 1, s) * u) * v; }
    /// <summary>Costura retalhos da foto até formar um ladrilho que se repete sem emenda.</summary>
    static Img Ladrilho(Img[] fontes, int lado, int p, int s, int semente, bool terra)
    {
        Random rnd = new Random(semente); System.Collections.Generic.List<Point> usados = new System.Collections.Generic.List<Point>(); Img o = new Img(lado, lado); bool[] cheio = new bool[lado * lado]; int passo = p - s, n = lado / passo; if (n * passo != lado) throw new Exception("lado precisa ser multiplo de " + passo);
        for (int gy = 0; gy < n; gy++) for (int gx = 0; gx < n; gx++)
            {
                int ox = gx * passo, oy = gy * passo; int cand = 260; int[] cf = new int[cand], cx = new int[cand], cy = new int[cand]; double[] erro = new double[cand];
                for (int i = 0; i < cand; i++) { cf[i] = rnd.Next(fontes.Length); Img f = fontes[cf[i]]; cx[i] = rnd.Next(f.w - p); cy[i] = rnd.Next(f.h - p); }
                Parallel.For(0, cand, i =>
                {
                    Img f = fontes[cf[i]]; double e = 0; int q = 0;
                    for (int y = 0; y < p; y += 2) for (int x = 0; x < p; x += 2)
                        {
                            if (x >= s && y >= s && x < p - s && y < p - s) continue; int d = ((oy + y) % lado) * lado + (ox + x) % lado; if (!cheio[d]) continue; int a = ((cy[i] + y) * f.w + cx[i] + x) * 3; q++;
                            for (int k = 0; k < 3; k++) { double z = o.c[d * 3 + k] - f.c[a + k]; e += z * z; }
                        }
                    erro[i] = (q == 0 ? 0 : e / q) + 40; int claros = 0; if (terra)
                    for (int y = 0; y < p; y += 2) for (int x = 0; x < p; x += 2) { int a = ((cy[i] + y) * f.w + cx[i] + x) * 3; if (f.c[a] > 196 && f.c[a + 1] > 140 && f.c[a + 2] > 96) claros++; }
                    erro[i] *= 1 + claros * .16;   // raiz e pedra clara são feitas em 3D; repetidas na textura denunciam o ladrilho
                    foreach (Point u in usados) { int dx = Math.Abs(u.X - (cf[i] * 10000 + cx[i])), dy = Math.Abs(u.Y - cy[i]); if (dx < p && dy < p) erro[i] *= 1 + 1.6 * (1 - dx / (double)p) * (1 - dy / (double)p); }   // evita repetir o mesmo trecho
                });
                double melhor = double.MaxValue; foreach (double e in erro) melhor = Math.Min(melhor, e); int esc = 0; do esc = rnd.Next(cand); while (erro[esc] > melhor * 1.06 + 1e-6); Img g = fontes[cf[esc]]; usados.Add(new Point(cf[esc] * 10000 + cx[esc], cy[esc]));
                // borda irregular: o contorno do retalho segue um ruído, e a mistura prefere o ponto mais claro (o que está mais alto)
                int sr = rnd.Next(100000);
                for (int y = 0; y < p; y++) for (int x = 0; x < p; x++)
                    {
                        int d = ((oy + y) % lado) * lado + (ox + x) % lado, i = ((cy[esc] + y) * g.w + cx[esc] + x) * 3; float t = 1;
                        if (cheio[d])
                        {
                            float bx = Math.Min(x, p - 1 - x) / (float)s, by = Math.Min(y, p - 1 - y) / (float)s, borda = Math.Min(1, Math.Min(bx, by)); float r = Suave(x / 17f, y / 17f, sr) * .6f + Suave(x / 6f, y / 6f, sr + 7) * .4f;
                            float dl = (g.c[i] + g.c[i + 1] - o.c[d * 3] - o.c[d * 3 + 1]) / 260f; t = Math.Max(0, Math.Min(1, (borda * 1.9f - .35f - r * .9f + dl * .5f) * 3.5f)); t *= Math.Min(1, borda * 12);
                        }
                        for (int k = 0; k < 3; k++) o.c[d * 3 + k] = o.c[d * 3 + k] * (1 - t) + g.c[i + k] * t; cheio[d] = true;
                    }
            }
        // grão azulado ou branco demais puxa para o tom da terra
        if (terra) for (int i = 0; i < lado * lado; i++) { float R = o.c[i * 3]; o.c[i * 3 + 1] = Math.Min(o.c[i * 3 + 1], R * .76f); o.c[i * 3 + 2] = Math.Min(o.c[i * 3 + 2], R * .62f); }
        return o;
    }
    /// <summary>Relevo estimado pela claridade: inclinação em X e Y e altura.</summary>
    static Img Relevo(Img m, float forca)
    {
        int w = m.w, h = m.h; float[] l = m.Lum(), g1 = Borrar(l, w, h, 1, true), g2 = Borrar(l, w, h, 5, true), g3 = Borrar(l, w, h, 24, true), a = new float[l.Length];
        for (int i = 0; i < a.Length; i++) a[i] = (g1[i] - g2[i]) * .55f + (g2[i] - g3[i]) * 1.1f; Img o = new Img(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float dx = a[y * w + (x + 1) % w] - a[y * w + (x + w - 1) % w], dy = a[((y + 1) % h) * w + x] - a[((y + h - 1) % h) * w + x]; int i = (y * w + x) * 3; o.c[i] = 127.5f - dx * forca; o.c[i + 1] = 127.5f - dy * forca; o.c[i + 2] = 127.5f + a[y * w + x] * 2.2f;
            }
        return o;
    }
    public static void Gerar(string e, string s)
    {
        Directory.CreateDirectory(s); string mat = null; foreach (string f in Directory.GetFiles(e, "materiais*")) mat = f;
        // terra da parede: trechos sem formiga e sem túnel
        string ex = Path.Combine(e, "escavacao.jpeg"); float[] corParede = { 164, 103, 78 }, corChao = { 158, 106, 80 };
        Img[] parede = { Img.Ler(ex, new Rectangle(640, 200, 640, 380)), Img.Ler(ex, new Rectangle(1150, 5, 1000, 330)), Img.Ler(ex, new Rectangle(1420, 1190, 1240, 318)), Img.Ler(ex, new Rectangle(300, 200, 420, 420)) };
        foreach (Img i in parede) TirarLuz(i, 40, .9f, corParede); Img p = Ladrilho(parede, 1056, 184, 96, 5, true); p.Gravar(Path.Combine(s, "parede.jpg"), 93); Relevo(p, 2.6f).Gravar(Path.Combine(s, "parede_relevo.jpg"), 95);
        Img[] chao = { Img.Ler(mat, new Rectangle(0, 0, 2688, 498)) }; TirarLuz(chao[0], 60, .8f, corChao); Img c = Ladrilho(chao, 1056, 184, 96, 9, true); c.Gravar(Path.Combine(s, "chao.jpg"), 93); Relevo(c, 2.4f).Gravar(Path.Combine(s, "chao_relevo.jpg"), 95);
        Img folha = Img.Ler(Path.Combine(e, "trilha a noite.jpeg"), new Rectangle(905, 385, 512, 400)); TirarLuz(folha, 70, .6f, new float[] { 62, 92, 26 }); folha.Gravar(Path.Combine(s, "folha_recorte.jpg"), 94);
        // fungo: a imagem aprovada, com a luz igualada; madeira: a faixa de baixo dos materiais
        Img[] fungo = { Img.Ler(Path.Combine(e, "Fungo.jpeg"), new Rectangle(0, 0, 2688, 1512)) }; TirarLuz(fungo[0], 90, .75f, new float[] { 205, 176, 128 }); Img u = Ladrilho(fungo, 1056, 360, 96, 4, false); u.Gravar(Path.Combine(s, "fungo.jpg"), 93); Relevo(u, 2.0f).Gravar(Path.Combine(s, "fungo_relevo.jpg"), 95);
        Img mad = Img.Ler(mat, new Rectangle(330, 1016, 980, 490)); TirarLuz(mad, 120, .5f, new float[] { 150, 138, 126 }); mad.Gravar(Path.Combine(s, "madeira.jpg"), 93);
        Console.WriteLine("texturas prontas em " + s);
    }
}

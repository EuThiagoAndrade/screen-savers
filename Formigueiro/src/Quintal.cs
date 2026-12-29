// O quintal: capim, palha, pedras, raízes, grãos despejados, a plaquinha de madeira, a chuva e a água nos túneis.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Formigueiro
{
    sealed partial class Palco
    {
        sealed class Folhinha { public V3 pe; public Pose p; public int k; public V3 cor; public float alt, fase, raio; public bool nova; }
        const int TiposCapim = 12; Lote[] capim, capimLeve, palha; Lote[] espiga, espigaLeve; Lote gota, tabua, estacas, pregos, pedrona, risco; readonly List<Folhinha> laminas = new List<Folhinha>(); readonly List<Folhinha> ciscos = new List<Folhinha>(); Lote[] raizes; float[] raizX; bool pediuRaizes; Lote[] seixos; Lote folhaGrande; float temGrande = -1; bool pediuGrande; float grandeX;
        public string textoPlaca = ""; public float tomado; const float PlacaX = 358, PlacaZ = -22, PlacaL = 216, PlacaA = 112, PlacaY = 72;

        void PrepararQuintal()
        {
            if (molde != null) { capim = molde.capim; capimLeve = molde.capimLeve; espiga = molde.espiga; espigaLeve = molde.espigaLeve; palha = molde.palha; seixos = molde.seixos; gota = molde.gota; tabua = molde.tabua; estacas = molde.estacas; pregos = molde.pregos; pedrona = molde.pedrona; risco = molde.risco; Plantar(); return; }
            capim = new Lote[TiposCapim]; capimLeve = new Lote[TiposCapim]; espiga = new Lote[3]; espigaLeve = new Lote[3]; palha = new Lote[6]; seixos = new Lote[6]; Parallel.For(0, TiposCapim, i => { capim[i] = p.Novo(Malhas.Capim(i)); capimLeve[i] = p.Novo(Malhas.Capim(i, true)); capim[i].magro = capimLeve[i]; }); Parallel.Invoke(delegate { for (int i = 0; i < 3; i++) { espiga[i] = p.Novo(Malhas.Espiga(3 + i * 5)); espigaLeve[i] = p.Novo(Malhas.Espiga(3 + i * 5, true)); espiga[i].magro = espigaLeve[i]; } }, delegate { for (int i = 0; i < 6; i++) palha[i] = p.Novo(Malhas.Palha(i)); }, delegate { gota = p.Novo(Malhas.Gota()); gota.sombra = false; }, delegate { tabua = p.Novo(Tabua()); }, delegate { estacas = p.Novo(Estacas()); pregos = p.Novo(Pregos()); }, delegate { pedrona = p.Novo(Malhas.Pedra(33, false, .045f)); }, delegate { risco = p.Novo(Risco()); risco.alfa = true; risco.sombra = false; }, delegate { Parallel.For(0, 6, i => { seixos[i] = p.Novo(Malhas.Pedra(51 + i, false, .055f)); }); });
            Plantar();
        }
        float Perto(float x, float z, out bool placa) { placa = Math.Abs(x - PlacaX) < PlacaL / 2 + 18 && z > -64; float d = Math.Abs(z - corte.t.TrilhaZ(x)); d = Math.Min(d, (float)Math.Sqrt((x - corte.t.buracoX) * (x - corte.t.buracoX) + (z + 6) * (z + 6)) - 34); return Math.Min(d, (float)Math.Sqrt((x - planta.pe.x) * (x - planta.pe.x) + (z - planta.pe.z) * (z - planta.pe.z)) - 6); }
        void Plantar()
        {
            Random r = new Random((int)(c.semente % 100003) + 17); Terreno t = corte.t;
            for (int i = 0; i < 520; i++)
            {
                bool nova = i >= 400; float u = (float)r.NextDouble(), z = nova ? -4 - 50 * (float)r.NextDouble() : i < 60 ? -46 - 22 * u : -58 - 330 * u * u, x = nova ? (float)(r.NextDouble() - .5) * 300 + t.buracoX : (float)(r.NextDouble() - .5) * (1050 + Math.Max(0, -z - 60) * 2.6f); bool placa; float d = Perto(x, z, out placa); if (!nova && (d < 13 || placa)) continue; float tufo = R.Ruido(x * .014f, z * .016f, 3) * .5f + .5f; if (!nova && r.NextDouble() > .35 + tufo) continue;
                int n = 3 + r.Next(7); float base1 = (nova ? 26 + 60 * (float)r.NextDouble() : 24 + 62 * (float)r.NextDouble() * (.55f + .75f * tufo)) * (1 + Math.Max(0, -z - 60) * .0022f); int tipo = r.Next(TiposCapim);
                for (int k = 0; k < n; k++) { float px = x + 6.5f * (float)(r.NextDouble() - .5), pz = z + 6.5f * (float)(r.NextDouble() - .5); int q = r.NextDouble() < .6 ? tipo : r.Next(TiposCapim); if (q % 7 == 6 && r.NextDouble() < .55) q--; float a = base1 * (.35f + .75f * (float)r.NextDouble()); V3 pe = new V3(px, t.Altura(px, pz) - 1, pz); Pose g = Pose.GiraY(r.NextDouble() * 6.28) * Pose.GiraZ((r.NextDouble() - .5) * .8); float v = .70f + .5f * (float)r.NextDouble(); laminas.Add(new Folhinha { pe = pe, p = g.Escala(a, a, a * (.9f + .6f * (float)r.NextDouble())), k = q, cor = new V3(v * (.85 + .35 * r.NextDouble()), v, v * (.8 + .3 * r.NextDouble())), alt = a, fase = (float)r.NextDouble() * 6, nova = nova }); }
                if (!nova && r.NextDouble() < .10) { V3 pe = new V3(x, t.Altura(x, z) - 1, z); float a = base1 * 1.15f + 12; laminas.Add(new Folhinha { pe = pe, p = Pose.GiraY(r.NextDouble() * 6.28).Escala(a), k = 100 + r.Next(3), cor = new V3(1, 1, 1), alt = a, fase = (float)r.NextDouble() * 6 }); }
            }
            for (int i = 0; i < 260; i++) { float x = (float)(r.NextDouble() - .5) * 980, z = -3 - 150 * (float)r.NextDouble(); if (i > 170) z = 8 + 150 * (float)r.NextDouble(); bool placa; if (Perto(x, z, out placa) < 7) continue; float a = 7 + 22 * (float)(r.NextDouble() * r.NextDouble()); V3 n = piso.Chao.NormalChao(x, z, 2); V3 o = piso.Chao.Chao(x, z); double g = r.NextDouble() * 6.28; V3 ex = new V3(Math.Cos(g), 0, Math.Sin(g)); ex = (ex - n * V3.Ponto(ex, n)).N; ciscos.Add(new Folhinha { pe = o + n * .4f, p = new Pose(ex, n, V3.Cruz(ex, n), new V3(0, 0, 0)).Escala(a, a * 1.3f, a * 1.3f), k = r.Next(6), cor = new V3(1, 1, 1) * (.8f + .5f * (float)r.NextDouble()), alt = a, raio = z }); }
        }
        static Malha Risco() { Malha m = new Malha(); V3 n = new V3(0, 0, 1), k = new V3(1, 1, 1); foreach (int s in new[] { 0, 1 }) { V3 l = s == 0 ? new V3(.5, 0, 0) : new V3(0, 0, .5); int a = m.Vert(-l, n, k, 1, 1, 15, 0, 0), b = m.Vert(l, n, k, 1, 1, 15, 0, 1), c = m.Vert(l + new V3(0, 1, 0), n, k, 1, 1, 15, 1, 1), d = m.Vert(-l + new V3(0, 1, 0), n, k, 1, 1, 15, 1, 0); m.Tri(a, b, c); m.Tri(a, c, d); } return m; }

        // ---------------------------------------------------------------- plaquinha
        /// <summary>Tábua com as bordas gastas. A frente vai de 0 a 1 nos dois sentidos, para a gravação cair no lugar.</summary>
        static Malha Tabua()
        {
            Malha m = new Malha(); const int NX = 96, NY = 56; V3 um = new V3(1, 1, 1); Func<float, float, V3> face = delegate(float u, float v) { float bx = .0045f * R.Ruido(v * 6, 1, 0) + .0022f * R.Ruido(v * 23, 5, 0), by = .0050f * R.Ruido(u * 5, 2, 0) + .0030f * R.Ruido(u * 26, 6, 0); float x = u + bx * (1 - 2 * u) * 2, y = v + by * (1 - 2 * v) * 2, e = Math.Min(Math.Min(u, 1 - u) * PlacaL, Math.Min(v, 1 - v) * PlacaA); float z = 1 - .32f * R.S(2.2f, 0, e) * R.S(0, 1, 1) + .10f * R.Ruido(u * 5, v * 34, 0) + .05f * R.Ruido(u * 16, v * 90, 3); return new V3(x, y, z); };
            for (int j = 0; j <= NY; j++) for (int i = 0; i <= NX; i++) { float u = i / (float)NX, v = j / (float)NY; V3 q = face(u, v), a = face(Math.Min(1, u + .004f), v) - face(Math.Max(0, u - .004f), v), b = face(u, Math.Min(1, v + .004f)) - face(u, Math.Max(0, v - .004f)); a = new V3(a.x * PlacaL, a.y * PlacaA, a.z * 3.5f); b = new V3(b.x * PlacaL, b.y * PlacaA, b.z * 3.5f); V3 n = V3.Cruz(a, b).N; n = new V3(n.x * PlacaL, n.y * PlacaA, n.z * 3.5).N; m.Vert(q, n, um * (.92f + .10f * R.Ruido(u * 3, v * 7, 9)), .9f, 1, 10, u * .92f + .04f, .06f + v * .88f); }
            for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++) { int a = j * (NX + 1) + i; m.Tri(a, a + 1, a + NX + 1); m.Tri(a + 1, a + NX + 2, a + NX + 1); }
            Action<bool, bool> lado = delegate(bool hor, bool fim) { int N = hor ? NX : NY, v0 = m.NumV; for (int i = 0; i <= N; i++) { float t = i / (float)N; V3 q = hor ? face(t, fim ? 1 : 0) : face(fim ? 1 : 0, t); V3 n = hor ? new V3(0, fim ? 1 : -1, 0) : new V3(fim ? 1 : -1, 0, 0); m.Vert(q, n, um * .62f, .2f, 1, 10, hor ? t : .5f, hor ? .02f : t); m.Vert(new V3(q.x, q.y, -1), n, um * .55f, .2f, 1, 10, hor ? t : .56f, hor ? .05f : t); } for (int i = 0; i < N; i++) { int a = v0 + i * 2; m.Tri(a, a + 1, a + 2); m.Tri(a + 2, a + 1, a + 3); } }; lado(true, false); lado(true, true); lado(false, false); lado(false, true); { int a = m.Vert(new V3(0, 0, -1), new V3(0, 0, -1), um * .5f, .2f, 1, 10, 0, 0), b = m.Vert(new V3(1, 0, -1), new V3(0, 0, -1), um * .5f, .2f, 1, 10, 1, 0), c = m.Vert(new V3(1, 1, -1), new V3(0, 0, -1), um * .5f, .2f, 1, 10, 1, 1), d = m.Vert(new V3(0, 1, -1), new V3(0, 0, -1), um * .5f, .2f, 1, 10, 0, 1); m.Tri(a, c, b); m.Tri(a, d, c); } return m;
        }
        static Malha Estacas() { Malha m = new Malha(); foreach (int s in new[] { 0, 1 }) { float x = PlacaX + (s == 0 ? -76 : 76), alto = PlacaY + PlacaA / 2 + (s == 0 ? 9 : 5); int k = s; Malhas.Juntar(m, Modelo.Tubo(delegate(float t) { return new V3(x + 1.6 * R.Ruido(t * 3, k * 7, 0), -14 + t * (alto + 14), PlacaZ - 6 + .8 * R.Ruido(t * 4, k * 5, 3)); }, delegate(float t) { return 3.6f * (1 + .09f * R.Ruido(t * 11, k, 1)) * (1 - .25f * R.S(.97f, 1, t)); }, delegate(float t) { return new V3(.62, .56, .50) * (.8f + .3f * R.Ruido(t * 9, k, 4)); }, 60, 16, 10, .3f)); } return m; }
        static Malha Pregos() { Malha m = new Malha(); foreach (float x in new[] { PlacaX - 75.5f, PlacaX + 75.5f }) foreach (float y in new[] { PlacaY - PlacaA * .44f, PlacaY + PlacaA * .44f }) { Malha g = Malhas.Gota(); for (int i = 0; i < g.NumV; i++) { int k = i * Malha.Campos; g.v[k] = x + g.v[k] * 1.35f; g.v[k + 1] = y + g.v[k + 1] * 1.35f; g.v[k + 2] = PlacaZ + 3.4f + g.v[k + 2] * .7f; g.v[k + 6] = .028f; g.v[k + 7] = .020f; g.v[k + 8] = .017f; g.v[k + 9] = .5f; g.v[k + 11] = 0; } Malhas.Juntar(m, g); } return m; }
        /// <summary>O letreiro pintado e entalhado: devolve onde há tinta escura e a inclinação das bordas. Primeira linha grande; o nome científico em itálico; as outras em um tamanho só, o maior que couber.</summary>
        public static byte[] Gravura(string[] linhas, int w, int h)
        {
            float[] f = new float[w * h]; using (Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppRgb)) using (Graphics g = Graphics.FromImage(b))
            {
                g.Clear(Color.Black); g.TextRenderingHint = TextRenderingHint.AntiAlias; g.SmoothingMode = SmoothingMode.AntiAlias; string fam = Familia(); List<Font> fs = new List<Font>(); float tot = 0; float[] alt = new float[linhas.Length]; string[] tx = new string[linhas.Length]; float esc = linhas.Length > 6 ? .87f : 1, corpo = 66; using (Font q = new Font(fam, 100, FontStyle.Bold, GraphicsUnit.Pixel)) for (int i = 2; i < linhas.Length; i++) if (!linhas[i].StartsWith("*")) corpo = Math.Min(corpo, 100 * w * .90f / Math.Max(1, g.MeasureString(linhas[i], q).Width) * 552 / h / esc); for (int i = 0; i < linhas.Length; i++) { bool nome = linhas[i].StartsWith("*"); tx[i] = nome ? linhas[i].Substring(1) : linhas[i]; float k = i == 0 ? 104 : i == 1 ? 58 : nome ? 70 : corpo; k *= h / 552f * esc; Font q = new Font(fam, k, i == 1 ? FontStyle.Bold | FontStyle.Italic : FontStyle.Bold, GraphicsUnit.Pixel); SizeF t = g.MeasureString(tx[i], q); if (t.Width > w * .905f) { Font q2 = new Font(fam, k * w * .905f / t.Width, q.Style, GraphicsUnit.Pixel); q.Dispose(); q = q2; } fs.Add(q); alt[i] = q.Size * (i == 0 ? 1.08f : i == 1 ? 1.30f : 1.16f); tot += alt[i]; }
                float y = (h - tot) / 2 - h * .005f; using (StringFormat c = new StringFormat { Alignment = StringAlignment.Center }) for (int i = 0; i < linhas.Length; i++) { g.DrawString(tx[i], fs[i], Brushes.White, w / 2f, y, c); y += alt[i]; fs[i].Dispose(); } b.RotateFlip(RotateFlipType.RotateNoneFlipY); BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, b.PixelFormat); byte[] v = new byte[w * h * 4]; Marshal.Copy(d.Scan0, v, 0, v.Length); b.UnlockBits(d); for (int i = 0; i < f.Length; i++) f[i] = v[i * 4] / 255f;
            }
            float[] s = new float[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { float a = 0; int n = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int px = x + i, py = y + j; if (px < 0 || py < 0 || px >= w || py >= h) continue; a += f[py * w + px]; n++; } s[y * w + x] = a / n; }
            byte[] o = new byte[w * h * 4]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int i = y * w + x; float gx = s[y * w + Math.Min(w - 1, x + 1)] - s[y * w + Math.Max(0, x - 1)], gy = s[Math.Min(h - 1, y + 1) * w + x] - s[Math.Max(0, y - 1) * w + x]; o[i * 4] = (byte)(255 * R.Cl(f[i] * .9f + s[i] * .1f, 0, 1)); o[i * 4 + 1] = (byte)(255 * R.Cl(.5f + gx * .5f, 0, 1)); o[i * 4 + 2] = (byte)(255 * R.Cl(.5f - gy * .5f, 0, 1)); o[i * 4 + 3] = 255; } return o;
        }
        static string Familia() { foreach (string n in new[] { "Trebuchet MS", "Segoe UI", "Verdana", "Arial" }) try { using (FontFamily f = new FontFamily(n)) return n; } catch (Exception) { } return FontFamily.GenericSansSerif.Name; }
        double placaEm = -99; public bool comPlaca = true;
        void DesenharPlaca(Olhar o)
        {
            if (!comPlaca || o.zona == 1 && o.zoom > 3 || !o.Ve(PlacaX, PlacaY, PlacaZ, 125)) return; if (agora - placaEm > 2) { placaEm = agora; string[] l = c.Plaquinha(); string t = string.Join("\n", l); if (t != textoPlaca) { textoPlaca = t; const int W = 1280, H = 664; bool ja = textoPronto; if (!ja) { textoPronto = true; p.Placa(W, H, Gravura(l, W, H)); } else of.Pedir(delegate { byte[] v = Gravura(l, W, H); return delegate { p.Placa(W, H, v); }; }, false); } }
            V3 um = new V3(1, 1, 1); float g = corte.t.Altura(PlacaX, PlacaZ) * .5f; Pose b = Pose.Em(new V3(PlacaX, PlacaY + g, PlacaZ)) * Pose.GiraZ(.014) * Pose.GiraX(.02); tabua.Por((b * Pose.Em(new V3(-PlacaL / 2, -PlacaA / 2, 0))).Escala(PlacaL, PlacaA, 3.5f), um, 0); estacas.Por(Pose.Em(new V3(0, g, 0)), um, 3); pregos.Por(Pose.Em(new V3(0, g, 0)) , um, 0);
        }
        bool textoPronto;

        // ---------------------------------------------------------------- tudo o que cresce ou cai do lado de fora
        /// <summary>vento: 0 parado, 1 brisa, 2 chuva.</summary>
        void DesenharQuintal(Olhar o, Ceu ceu, bool corteAgora)
        {
            float vento = (.55f + .45f * (float)Math.Sin(relogio * .23) + .8f * c.chuva) * brisa; bool orvalho = ceu.solAlt > -.12 && ceu.solAlt < .30 && ceu.solAz < Math.PI && c.seca < .2f && c.chuva < .05f; int n = 0, quer = (int)(laminas.Count); float sec = c.seca;
            foreach (Folhinha f in laminas)
            {
                n++; if (f.nova && (tomado <= 0 || (n % 97) / 97f > tomado)) continue; float al = f.nova ? f.alt * R.S(0, .8f, tomado) : f.alt; if (!o.Ve(f.pe.x, f.pe.y + al * .4f, f.pe.z, al * .75f)) continue; float livre = Livre(o, f.pe, al); if (livre < .04f) continue; al *= livre; float px = o.Pontos(f.pe, p.h); float x = f.pe.x * .012f - relogio * .9f, i = vento * (.045f * (float)Math.Sin(x + f.fase * .3f) + .022f * (float)Math.Sin(relogio * 2.3f + f.fase * 3)); Pose q = f.p; if (f.nova) q = q.Escala(R.S(0, .8f, tomado)); if (livre < 1) q = q.Escala(livre); q.Y = q.Y + new V3(i * al, 0, i * al * .4f); q.O = f.pe; V3 co = f.cor * (1.45f - .15f * sec);
                if (f.k >= 100) { (px * al > 260 ? espiga : espigaLeve)[f.k - 100].Por(q, co, f.fase); continue; } (px * al > 420 ? capim : capimLeve)[f.k].Por(q, co, f.fase); if (orvalho && f.pe.z > -110 && px > 3 && (n & 3) != 0) for (int k = 0; k < 4; k++) { V3 d; float u = .28f + .70f * R.Acaso(n, k, 5); V3 g = Malhas.PontoCapim(f.k, u, out d); gota.Por(Pose.Em(q.P(g) + new V3(0, .15, 0)).Escala(.12f + .26f * R.Acaso(n, k, 8) * R.Acaso(n, k, 9)), new V3(1, 1, 1), 0); }
            }
            foreach (Folhinha f in ciscos) { if (corteAgora && f.raio > 0 || !o.Ve(f.pe.x, f.pe.y, f.pe.z, f.alt)) continue; if (o.Pontos(f.pe, p.h) * f.alt < 9) continue; Pose q = f.p; q.O = f.pe; palha[f.k].Por(q, f.cor, f.fase); }
            float[] ob = c.obstaculos; if (ob.Length >= 3) { float x = Terreno.MmX(ob[0]), z = Terreno.MmZ(ob[1]), r = ob[2] * 2 * 1.12f; if (o.Ve(x, 6, z, r * 1.5f)) pedrona.Por((Pose.Em(new V3(x, corte.t.Altura(x, z) + r * .22f, z)) * Pose.GiraY(.8)).Escala(r * 1.05f, r * .82f, r), new V3(.36, .29, .24), 4); }
            for (int i = 0; i < 96; i++) { float t = c.graos[i * 3 + 2]; if (t <= 0) continue; float x = Terreno.MmX(c.graos[i * 3]), z = Terreno.MmZ(c.graos[i * 3 + 1]); if (!o.Ve(x, 5, z, 12)) continue; V3 q = piso.Chao.Chao(x, z); if (o.Pontos(q, p.h) * t < 1.1f) continue; V3 nn = piso.Chao.NormalChao(x, z, 1); V3 ex = Outro(nn, i * 1.7f); bolinha.Por(new Pose(ex, nn, V3.Cruz(ex, nn), q + nn * (.45f * t)).Escala(t * 1.15f), new V3(.92, .82, .78) * (.8f + .4f * R.Acaso(i, 3, 3)), i); }
            planta.vento = vento; planta.Desenhar(c.folhas, o); DesenharPlaca(o); DesenharGrande(o); if (c.chuva > .01f) DesenharChuva(o);
        }
        public float brisa = 1;
        /// <summary>De perto, o capim que ficaria entre a câmera e o assunto se encolhe. 1 é a altura inteira.</summary>
        static float Livre(Olhar o, V3 pe, float al)
        {
            float perto = o.zona == 1 ? R.S(4.5f, 6.5f, o.zoom) : 0; if (perto <= 0) return 1; V3 d = o.alvo - o.olho; float t = d.Tam; d = d * (1 / t); V3 q = pe + new V3(0, al * .45f, 0) - o.olho; float s = V3.Ponto(q, d); if (s < 1 || s > t - 4) return 1;
            float lado = Math.Abs(V3.Ponto(q, new V3(-d.z, 0, d.x).N)), meia = 270 / o.zoom * s / t; return 1 - perto * R.S(t - 4, t - 16, s) * R.S(1.15f, .6f, (lado - al * .22f) / meia);
        }
        void DesenharGrande(Olhar o)
        {
            Fonte f = c.fontes.Count > 3 ? c.fontes[3] : null; if (f == null) { if (folhaGrande != null) { p.Tirar(folhaGrande); folhaGrande = null; temGrande = -1; } return; } float x = Terreno.MmX(f.x), z = Terreno.MmZ(f.z); if ((temGrande < 0 || Math.Abs(f.tem - temGrande) > .012f || grandeX != x) && !pediuGrande) { pediuGrande = true; float q = f.tem; Terreiro t = piso.Chao; int s = (int)(c.semente & 255); of.Pedir(delegate { Malha m = FolhaCaida.Fazer(t, x, z, q, s); return delegate { pediuGrande = false; p.Tirar(folhaGrande); folhaGrande = p.Novo(m); temGrande = q; grandeX = x; }; }, true); }
            if (folhaGrande != null && o.Ve(x, 4, z, 55)) folhaGrande.Por(Pose.Zero, new V3(1, 1, 1), .4f);
        }
        void DesenharChuva(Olhar o)
        {
            float meia = 270 / o.zoom, asp = p.w / (float)p.h, d = o.Dist, H = meia * 3.2f + 40, vel = 420 + meia * 9, comp = 9 + meia * .30f; int n = (int)(c.chuva * (o.zoom > 5 ? 170 : 620)); double t = relogio;
            for (int i = 0; i < n; i++) { double fase = t * vel / H + R.Acaso(i, 1, 1); int ciclo = (int)Math.Floor(fase); float u = (float)(fase - ciclo), z = o.alvo.z + (R.Acaso(i, ciclo, 2) * 1.6f - 1.15f) * Math.Max(60, d * .55f); if (o.zona == 2 && z > -4) z = -4 - (z + 4) * .3f; float larg = meia * asp * (1 + Math.Max(0, o.alvo.z - z) / d) * 1.1f, x = o.alvo.x + (R.Acaso(i, ciclo, 3) * 2 - 1) * larg, ch = corte.t.Altura(x, z), y = ch + H * (1 - u) - comp; float cb = comp; if (y < ch) { cb = comp - (ch - y); y = ch; if (cb < 1) continue; } float px = o.Pontos(new V3(x, y, z), p.h), g = Math.Max(1.0f / px, .16f), a = Math.Min(1, .16f * px / 1.0f + .25f) * (.45f + .4f * R.Acaso(i, 7, 7)); risco.Por(new Pose(new V3(g, 0, 0), new V3(-.045f * cb, cb, 0), new V3(0, 0, g), new V3(x, y, z)), new V3(1, 1, 1) * (.75f + .5f * a), 0); }
            int m = (int)(c.chuva * (o.zoom > 5 ? 60 : 110)); for (int i = 0; i < m; i++) { double fase = t / (.42 + .25 * R.Acaso(i, 5, 5)) + R.Acaso(i, 6, 6); int ciclo = (int)Math.Floor(fase); float u = (float)(fase - ciclo) * .42f, z = o.zona == 2 ? -6 - 70 * R.Acaso(i, ciclo, 11) : o.alvo.z + (R.Acaso(i, ciclo, 11) * 1.4f - .9f) * Math.Max(30, d * .4f), x = o.alvo.x + (R.Acaso(i, ciclo, 12) * 2 - 1) * meia * asp * 1.2f; V3 q = piso.Chao.Chao(x, z); if (o.Pontos(q, p.h) < 1.4f) continue; for (int k = 0; k < 5; k++) { double an = k * 1.2566 + i; float vh = 34 + 26 * R.Acaso(i, k, ciclo & 1023), vy = 150 + 110 * R.Acaso(k, i, ciclo & 1023), y = vy * u - 980 * .5f * u * u * 1.6f; if (y < 0) continue; gota.Por(Pose.Em(q + new V3(Math.Cos(an) * vh * u, y, Math.Sin(an) * vh * u)).Escala(.17f + .2f * R.Acaso(k, i, 4)), new V3(1, 1, 1), 0); } }
        }

        // ---------------------------------------------------------------- o que está preso na terra do corte
        void DesenharFace(Olhar o)
        {
            foreach (Pedrona q in c.mundo.pedras) { float x = Terreno.MmX(q.x), y = Terreno.MmY(q.y), r = q.r * 2.12f; if (!o.Ve(x, y, 0, r * 1.2f)) continue; seixos[q.forma % 6].Por((Pose.Em(new V3(x, y, 2.2f - r * .52f)) * Pose.GiraZ(-q.giro)).Escala(r * 1.12f, r * q.esticada * 1.30f, r * .74f), new V3(.27, .165, .110) * (.75f + .5f * R.Acaso(q.forma, (int)q.x, 1)), q.forma); }
            if (!pediuRaizes) { pediuRaizes = true; Terreno t = corte.t; int s = (int)(c.semente & 0xFFFF); of.Pedir(delegate { const int G = 10; Malha[] m = new Malha[G]; for (int g = 0; g < G; g++) m[g] = Brotar(t, -480 + g * 96, 96, s * 31 + g); return delegate { raizes = new Lote[G]; raizX = new float[G]; for (int g = 0; g < G; g++) { raizes[g] = p.Novo(m[g]); raizX[g] = -480 + g * 96 + 48; } }; }, true); }
            if (raizes != null) for (int g = 0; g < raizes.Length; g++) if (o.Ve(raizX[g], -45, 1, 78)) raizes[g].Por(Pose.Zero, new V3(1, 1, 1), g);
        }
        static Malha Brotar(Terreno t, float x0, float larg, int semente)
        {
            Malha m = new Malha(); Random r = new Random(semente); m.Vert(new V3(x0, -300, -40), new V3(0, 0, 1), new V3(0, 0, 0), 0, 1, 7, 0, 0); for (int i = 0; i < 11; i++) { V3 q = new V3(x0 + r.NextDouble() * larg, -3 - 46 * Math.Pow(r.NextDouble(), 1.6), 5); if (i == 0 && r.NextDouble() < .5) q.y -= 45; bool ok = false; for (int k = 0; k < 30; k++) { float d = t.D(q); if (d < .04f) { ok = true; break; } q.z -= Math.Min(1.2f, d * .7f); } if (!ok || q.z < -5) continue; bool grossa = r.NextDouble() < .22; float raio = grossa ? .34f + .42f * (float)r.NextDouble() : .11f + .16f * (float)Math.Pow(r.NextDouble(), 1.5); Malhas.Raiz(m, t, q, new V3((r.NextDouble() - .5) * 1.1, -1, .1), t.Normal(q, .4f), raio, grossa ? 28 + 45 * (float)r.NextDouble() : 10 + 26 * (float)r.NextDouble(), r, grossa ? 2 : 1); } return m;
        }

        // ---------------------------------------------------------------- água empoçada nos túneis altos
        Lote poca; int pocaDe = -1, pocaObra = -1; bool pediuPoca;
        void DesenharAgua(Olhar o)
        {
            int q = (int)Math.Ceiling(c.agua * 12); if (q <= 0) { if (poca != null) { p.Tirar(poca); poca = null; pocaDe = -1; } return; } int ob = c.mundo.cavadas; if ((q != pocaDe || ob != pocaObra) && !pediuPoca) { pediuPoca = true; byte[] cel = (byte[])c.mundo.cel.Clone(); of.Pedir(delegate { Malha m = Empocar(cel, 1 + q * .5f); return delegate { pediuPoca = false; p.Tirar(poca); poca = p.Novo(m); poca.alfa = true; poca.sombra = false; pocaDe = q; pocaObra = ob; }; }, true); } if (poca != null) poca.Por(Pose.Zero, new V3(1, 1, 1), 0);
        }
        /// <summary>Preenche de baixo para cima os trechos que não têm por onde escoar.</summary>
        static Malha Empocar(byte[] cel, float altura)
        {
            Malha m = new Malha(); const int L = Mundo.L; byte[] ag = new byte[cel.Length]; int teto = (int)altura; List<int[]> seg = new List<int[]>();
            for (int y = Mundo.Sup + 78; y > Mundo.Sup + 4; y--) for (int x = 1; x < L - 1; x++)
            {
                int i = y * L + x; if (cel[i] != Mundo.Vao || cel[i - 1] == Mundo.Vao) continue; int x1 = x, nivel = 0; bool segura = true; while (x1 < L - 1 && cel[y * L + x1] == Mundo.Vao) { int b = (y + 1) * L + x1; if (cel[b] == Mundo.Vao) { if (ag[b] == 0) segura = false; else nivel = Math.Max(nivel, ag[b]); } x1++; }
                if (!segura || nivel >= teto + 1) continue; for (int k = x; k < x1; k++) ag[y * L + k] = (byte)(nivel + 1); seg.Add(new[] { x, x1, y, nivel });
            }
            // a frente da poça em cada linha e a superfície só onde não há mais água por cima
            foreach (int[] s in seg)
            {
                bool topo = true; for (int k = s[0]; k < s[1]; k++) if (ag[(s[2] - 1) * L + k] > 0) { topo = false; break; } float ya = Terreno.MmY(s[2]) - (topo ? .7f : 0), a = Terreno.MmX(s[0]) - 1.5f, d = Terreno.MmX(s[1]) + 1.5f, f = Terreno.MmY(s[2]) - (s[3] == 0 ? 3.4f : 2);
                if (topo) Quadro(m, new V3(a, ya, -2.2), new V3(d, ya, -2.2), new V3(d, ya, -17), new V3(a, ya, -17), new V3(0, 1, 0), .80f, 1); Quadro(m, new V3(a, f, -2.2), new V3(d, f, -2.2), new V3(d, ya, -2.2), new V3(a, ya, -2.2), new V3(0, .2, 1).N, .72f, topo ? 2 : 1);
            }
            if (m.NumV == 0) m.Vert(new V3(0, 0, 0), new V3(0, 1, 0), new V3(1, 1, 1), 0, 0, 14, 0, 0); if (m.i.Count == 0) m.Tri(0, 0, 0); return m;
        }
        static void Quadro(Malha m, V3 a, V3 b, V3 c, V3 d, V3 n, float alfa, float borda) { V3 k = new V3(borda, 1, 1); int i = m.Vert(a, n, k, alfa, 1, 14, 0, 0); m.Vert(b, n, k, alfa, 1, 14, 1, 0); m.Vert(c, n, k, alfa, 1, 14, 1, 1); m.Vert(d, n, k, alfa, 1, 14, 0, 1); m.Tri(i, i + 1, i + 2); m.Tri(i, i + 2, i + 3); }
    }
}

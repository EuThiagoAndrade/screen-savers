// A sala de exibição: cena, câmera, legenda, brilho e retrospectiva em um lugar só. O protetor de tela, a prévia e o Visitar usam a mesma.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace Formigueiro
{
    /// <summary>Texto discreto sobre a cena, que surge e some devagar.</summary>
    sealed class Letreiro
    {
        string[] atual, proximo; float alfa; double resta; bool direto; public float Alfa { get { return R.S(0, 1, alfa); } }
        public void Mostrar(string[] linhas, double segundos) { if (linhas == null || linhas.Length == 0) { proximo = null; resta = 0; return; } resta = segundos; if (atual != null && string.Join("\n", atual) == string.Join("\n", linhas)) return; proximo = linhas; direto = false; }
        /// <summary>Troca as palavras sem apagar, como em um contador.</summary>
        public void Trocar(string[] linhas) { Mostrar(linhas, 1e9); direto = atual != null && atual.Length > 0; }
        public void Quadro(float dt, Pintor p) { resta -= dt; if (proximo != null && (alfa <= 0 || direto)) { int w, h; byte[] v = Fazer(proximo, p.h, p.w, out w, out h); p.Texto(w, h, v); atual = proximo; proximo = null; direto = false; } bool some = proximo != null || resta < .9; alfa = R.Cl(alfa + (some ? -dt : dt) / .9f, 0, 1); if (alfa <= 0 && proximo == null && resta <= 0) atual = null; }
        /// <summary>Letra clara com uma sombra macia. A primeira linha é maior.</summary>
        public static byte[] Fazer(string[] linhas, int alturaTela, int larguraTela, out int w, out int h)
        {
            float u = Math.Min(alturaTela, larguraTela * .75f) / 1080f, k = 30 * u; int m = (int)Math.Ceiling(18 * u); List<Font> f = new List<Font>(); List<SizeF> t = new List<SizeF>(); float lar = 0, alt = 0; List<string> tx = new List<string>(); using (Bitmap b0 = new Bitmap(4, 4)) using (Graphics g0 = Graphics.FromImage(b0))
            {
                float max = larguraTela * .86f; for (int i = 0; i < linhas.Length; i++) { Font q = new Font(i == 0 ? "Segoe UI Semibold" : "Segoe UI", i == 0 ? k * 1.10f : k * .92f, FontStyle.Regular, GraphicsUnit.Pixel); string resto = linhas[i]; while (resto.Length > 0) { string parte = resto; while (g0.MeasureString(parte, q).Width > max && parte.LastIndexOf(' ') > 0) parte = parte.Substring(0, parte.LastIndexOf(' ')); resto = resto.Substring(parte.Length).Trim(); SizeF s = g0.MeasureString(parte, q); f.Add(q); t.Add(s); tx.Add(parte); lar = Math.Max(lar, s.Width); alt += s.Height * 1.06f; } }
            }
            w = Math.Max(4, ((int)lar + 2 * m + 3) / 4 * 4); h = Math.Max(4, ((int)alt + 2 * m + 3) / 4 * 4); byte[] cru; using (Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppRgb)) using (Graphics g = Graphics.FromImage(b)) { g.Clear(Color.Black); g.TextRenderingHint = TextRenderingHint.AntiAlias; float y = m; for (int i = 0; i < tx.Count; i++) { g.DrawString(tx[i], f[i], Brushes.White, m, y); y += t[i].Height * 1.06f; } BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, b.PixelFormat); cru = new byte[w * h * 4]; Marshal.Copy(d.Scan0, cru, 0, cru.Length); b.UnlockBits(d); }
            float[] a = new float[w * h]; for (int i = 0; i < a.Length; i++) a[i] = cru[i * 4] / 255f; float[] s1 = a; int r = Math.Max(1, (int)(4 * u)); for (int v = 0; v < 3; v++) s1 = Borrar(s1, w, h, r); byte[] o = new byte[w * h * 4]; for (int i = 0; i < a.Length; i++) { float ta = a[i] * .96f, sa = Math.Min(.80f, s1[i] * 1.7f), q = 1 - (1 - ta) * (1 - sa); byte c = (byte)(q <= 0 ? 0 : 255 * Math.Min(1, ta / q * .97f)); o[i * 4] = c; o[i * 4 + 1] = (byte)(c * .985f); o[i * 4 + 2] = (byte)(c * .955f); o[i * 4 + 3] = (byte)(255 * q); } return o;
        }
        static float[] Borrar(float[] a, int w, int h, int r) { float[] b = new float[a.Length], c = new float[a.Length]; for (int y = 0; y < h; y++) { float s = 0; for (int x = -r; x < w; x++) { if (x + r < w) s += a[y * w + x + r]; if (x - r - 1 >= 0) s -= a[y * w + x - r - 1]; if (x >= 0) b[y * w + x] = s / (2 * r + 1); } } for (int x = 0; x < w; x++) { float s = 0; for (int y = -r; y < h; y++) { if (y + r < h) s += b[(y + r) * w + x]; if (y - r - 1 >= 0) s -= b[(y - r - 1) * w + x]; if (y >= 0) c[y * w + x] = s / (2 * r + 1); } } return c; }
    }

    /// <summary>A história de uma colônia passada em cerca de um minuto, dia a dia, a partir do diário.</summary>
    sealed class Passado
    {
        public readonly Historia h; public readonly Colonia v; int dia = -1; double pos; public bool pausado; public readonly double dur; readonly double[] ate;   // que parte da história já passou ao fim de cada dia
        public Passado(Historia h) { this.h = h; v = h.Vitrine(); dur = Math.Max(12, Math.Min(66, h.dias.Count / 24.0)); ate = Passo(h.dias); Ir(0); }
        /// <summary>O tempo rende mais onde o ninho muda: escavação e jardins contam mais que os meses parecidos da maturidade.</summary>
        static double[] Passo(List<Registro> dias)
        {
            int n = dias.Count; double[] cava = new double[n], jardim = new double[n], a = new double[n]; double sc = 1e-9, sj = 1e-9; for (int i = 0; i < n; i++) { cava[i] = Math.Sqrt(dias[i].celulas.Count); if (i > 0) for (int k = 0; k < 12; k++) jardim[i] += Math.Abs(dias[i].fungo[k] - dias[i - 1].fungo[k]); sc += cava[i]; sj += jardim[i]; }
            double s = 0; for (int i = 0; i < n; i++) { s += .35 / n + .40 * cava[i] / sc + .25 * jardim[i] / sj; a[i] = s; } for (int i = 0; i < n; i++) a[i] /= s; return a;
        }
        public double Pos { get { return pos; } } public bool Acabou { get { return pos >= 1; } } public Registro Hoje { get { return h.dias[Math.Max(0, dia)]; } }
        public void Avancar(double dt) { if (!pausado) Ir(pos + dt / dur); }
        public void Ir(double p) { pos = Math.Max(0, Math.Min(1, p)); int d = Array.BinarySearch(ate, pos); if (d < 0) d = ~d; d = Math.Min(h.dias.Count - 1, d); if (d != dia) { h.Mostrar(v, dia, d); dia = d; } }
        public string[] Legenda() { Registro r = Hoje; List<string> l = new List<string> { "Semana " + (r.dia / 7 + 1) + (r.pop > 0 ? "  ·  ± " + Colonia.Milhar(r.pop) + (r.pop == 1 ? " operária" : " operárias") : "  ·  ninho vazio") }; l.Add(v.vitrineMarco == "" ? " " : char.ToUpper(v.vitrineMarco[0]) + v.vitrineMarco.Substring(1)); return l.ToArray(); }
    }

    sealed class Sala : IDisposable
    {
        public readonly Gpu g; public readonly Pintor p; public readonly Oficina of; readonly Cascalho casc; public Palco pal; public Diretor dir; public Colonia c; public readonly Preferencias pref; readonly bool naTela, reduzir; public readonly int grau; readonly Letreiro letra = new Letreiro(); Ceu ceu; double ceuEm = -99, tempo, noite; float brilho = 1, entrada, preto = 1; public bool escurece = true, comEntrada = true, legendaEmbaixo = true; int w, h; public Plano ultimo; public string marcas = ""; readonly List<Gpu.Vidro> espelhos = new List<Gpu.Vidro>();
        /// <summary>grau: 0 qualidade alta, 1 econômica, 2 e 3 econômica com menos pontos, 4 sem placa de vídeo.</summary>
        public Sala(IntPtr janela, int w, int h, Colonia c, Preferencias pref, bool reduzir, int grau, int linhas = 0)
        {
            naTela = janela != IntPtr.Zero; this.pref = pref; this.reduzir = reduzir; this.c = c; this.w = w; this.h = h; System.Diagnostics.Stopwatch s = System.Diagnostics.Stopwatch.StartNew(); g = new Gpu(janela, Lado(w, grau), Lado(h, grau), false); if (g.semPlaca) { grau = 4; g.Redimensionar(Lado(w, grau), Lado(h, grau)); } this.grau = grau; marcas = "placa " + s.ElapsedMilliseconds; p = new Pintor(g, Lado(w, grau), Lado(h, grau), grau > 0); marcas += ", pintor " + s.ElapsedMilliseconds; of = new Oficina(linhas > 0 ? linhas : Math.Min(4, Oficina.Linhas)); casc = new Cascalho(p); pal = new Palco(p, of, casc, c) { comPlaca = pref.plaquinha }; dir = Dirigir(pal, c); Astros(); marcas += ", palco " + s.ElapsedMilliseconds; if (naTela) g.Alheia(janela);
        }
        /// <summary>Passa a mostrar a mesma imagem em mais uma janela.</summary>
        public void Espelhar(IntPtr janela, int w, int h) { espelhos.Add(g.Outra(janela, w, h)); }
        static int Lado(int v, int grau) { return Math.Max(8, (int)(v * (grau >= 4 ? .334 : grau == 3 ? .5 : grau == 2 ? .72 : 1)) / 2 * 2); }
        public static long sorte = Environment.TickCount;
        Diretor Dirigir(Palco q, Colonia d) { return new Diretor(d, delegate(float x, float z) { return q.piso.Chao.t.Altura(x, z); }, q.Preparar, q.NoPe, pref, reduzir, sorte += 7919); }
        public float Asp { get { return w / (float)h; } }
        public void Redimensionar(int nw, int nh) { if (nw < 8 || nh < 8 || nw == w && nh == h) return; w = nw; h = nh; p.Redimensionar(Lado(w, grau), Lado(h, grau)); }
        void Astros() { Lugar l = pref.Lugar; ceu = Relogio.HasValue ? Ceu.Em(Relogio.Value, l.lat, l.lon) : Ceu.Em(DateTime.UtcNow, l.lat, l.lon); ceuEm = tempo; }
        /// <summary>Hora universal fixa, só para fotografias.</summary>
        public DateTime? Relogio;
        /// <summary>Deixa pronto o terreno do primeiro plano, para a cena já surgir inteira. Pode rodar fora da linha de execução do desenho.</summary>
        public void Aquecer() { bool corta; Plano q = dir.Quadro(0, Asp, out corta); pal.Preparar(q, true); of.Terminar(); ultimo = q; }

        // ==================================================================== um quadro
        public static double[] Fases = new double[6]; public static System.Diagnostics.Stopwatch cronometro;   // só para os testes: a que horas cada etapa do quadro acabou
        [System.Diagnostics.Conditional("SIMULADOR")] static void Fase(int i) { if (cronometro != null) Fases[i] = cronometro.Elapsed.TotalMilliseconds; }
        float emenda; int grauVisto = -1;   // a terra trocou de grau de detalhe: a imagem passa de uma para a outra em poucos quadros, sem estalo
        public Plano? livre; public float fusao;   // livre: quando preenchido, manda no lugar da câmera. fusao: quanto da cena anterior ainda se vê nesse caso
        public Passado passado; Palco proximo; Colonia proxima; volatile bool feito; Action aoTrocar; Plano planoNovo;
        /// <summary>Desenha e apresenta. dt em segundos de relógio; fracao, quanto falta para o próximo passo da colônia.</summary>
        public void Quadro(float dt, float fracao)
        {
            Fase(0); tempo += dt; if (tempo - ceuEm > 2) Astros(); if (passado != null) { passado.Avancar(dt); letra.Trocar(passado.Legenda()); } bool corta = false; Plano q = livre.HasValue ? livre.Value : passado != null ? Diretor.Largo(Asp, 0) : dir.Quadro(dt, Asp, out corta); if (corta) p.GuardarAnterior(); ultimo = q;
            Fase(1); of.Entregar(3); Fase(2); Olhar o = pal.Montar(q, ceu, dt, fracao); Fase(3); int grauAgora = q.corte ? pal.corte.GrauVisto : 10 + pal.piso.GrauVisto; if (!corta && grauAgora >= 0 && grauVisto >= 0 && grauAgora != grauVisto && dir.antigo <= 0 && fusao <= 0) { p.GuardarAnterior(); emenda = .8f; } grauVisto = grauAgora; p.Quadro(o); Fase(4); emenda = Math.Max(0, emenda - dt / .22f); Luzes(dt); letra.Quadro(dt, p); Emendar(); Mostrar(p, naTela); Fase(5); foreach (Gpu.Vidro v in espelhos) p.Repetir(v); if (naTela) g.Apresentar(0);
        }
        void Mostrar(Pintor p, bool tela) { float tw = p.wTexto / (float)p.w, th = p.hTexto / (float)p.h, x = .5f - tw / 2, y = legendaEmbaixo ? .93f - th : .05f; if (Asp > 1) x = .045f; p.Mostrar(tela, (float)(tempo % 1000), Math.Max(emenda, livre.HasValue || passado != null ? fusao : Math.Max(fusao, dir.antigo)), brilho, letra.Alfa, R.S(0, 1, entrada) * preto, x, y); }
        /// <summary>Repete a última imagem, sem montar outra: para quando só a janela mudou.</summary>
        void Luzes(float dt)
        {
            entrada = comEntrada ? Math.Min(1, entrada + dt / 2.2f) : 1; bool escuro = ceu.solAlt < -.07; noite = escuro ? noite + dt : 0; fusao = Math.Max(0, fusao - dt / .7f); float alvo = escurece && noite > 600 ? pref.BrilhoNoite : 1; brilho += R.Cl(alvo - brilho, -dt / 90, dt / 20); preto = R.Cl(preto + (aoTrocar != null || apagar ? -dt / 1.4f : dt / 1.4f), 0, 1);
        }
        /// <summary>Faz de conta que já é noite há tantos segundos. Só para os testes.</summary>
        public void PassarNoite(float s) { noite += s; }
        bool apagar; public bool Apagada { get { return preto <= 0; } } public void Apagar(bool sim) { apagar = sim; }
        public void Dizer(string[] linhas, double segundos) { letra.Mostrar(linhas, segundos); }
        /// <summary>Põe outra colônia em cena, com a tela escurecendo e voltando.</summary>
        public void Trocar(Colonia nova, Action feitoIsso)
        {
            proxima = nova; feito = false; proximo = null; aoTrocar = feitoIsso ?? delegate { }; Palco molde = pal; of.Pedir(delegate { Palco x = new Palco(p, of, casc, nova, molde) { comPlaca = pref.plaquinha }; return delegate { proximo = x; planoNovo = livre.HasValue ? livre.Value : Diretor.Largo(Asp, 0); x.Preparar(planoNovo, true); feito = true; }; }, true);
        }
        void Emendar() { if (aoTrocar == null || !feito || preto > 0 || !proximo.Preparar(planoNovo, true)) return; Palco velho = pal; pal = proximo; proximo = null; c = proxima; velho.Soltar(pal); dir = Dirigir(pal, c); p.temAnterior = false; Action a = aoTrocar; aoTrocar = null; a(); }

        // ==================================================================== retratos
        public void Gravar(string arq) { p.Mostrar(false, 0, 0, 1, 0, 1, 0, 0); Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(arq))); p.Gravar(arq); }
        /// <summary>Fotografa o ninho inteiro, de dia, sem janela. Serve para a página do Livro das Colônias.</summary>
        public static void Retrato(Colonia c, string arq)
        {
            Preferencias p = new Preferencias(); using (Sala s = new Sala(IntPtr.Zero, 1280, 720, c, p, true, 0)) { Lugar l = p.Lugar; DateTime d = DateTime.UtcNow.Date; for (int i = 0; i < 24; i++) if (Ceu.Em(d.AddHours(i), l.lat, l.lon).solAlt > .8) { s.Relogio = d.AddHours(i); break; } s.Astros(); s.livre = Diretor.Largo(s.Asp, 0); s.pal.Preparar(s.livre.Value, true); s.of.Terminar(); for (int i = 0; i < 3; i++) { s.Quadro(.1f, 1); s.of.Terminar(); } s.Quadro(.1f, 1); s.Gravar(arq); }
        }
        /// <summary>O lugar inteiro parado, com a luz de agora. O tamanho da imagem acompanha a qualidade; quem mostra, estica.</summary>
        public System.Drawing.Bitmap Paisagem(float luz, DateTime? quando) { Relogio = quando; Astros(); livre = Diretor.Largo(Asp, 0); pal.Preparar(livre.Value, true); of.Terminar(); for (int i = 0; i < 3; i++) { Quadro(.1f, 1); of.Terminar(); } Quadro(.1f, 1); p.Mostrar(false, 0, 0, luz, 0, 1, 0, 0); return p.Foto(); }
        /// <summary>Quanto do brilho se vê agora: à noite a tela escurece aos poucos.</summary>
        public float Brilho { get { return brilho; } }
        public void Dispose() { of.Dispose(); foreach (Gpu.Vidro v in espelhos) v.Dispose(); p.Dispose(); g.Dispose(); }
    }
}

// O terreno em células de 2 mm, o plano de crescimento do ninho e os mapas de distância que guiam as formigas lá dentro.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    sealed class Camara { public int cx, cy, rx, ry; public bool lixeira; public float giro; public readonly List<int> celulas = new List<int>(); public void Passar(Fita f) { f.V(ref cx); f.V(ref cy); f.V(ref rx); f.V(ref ry); f.V(ref lixeira); f.V(ref giro); f.V(celulas); } }
    /// <summary>Uma obra: as células que faltam, na ordem em que a terra vai sendo alcançada.</summary>
    sealed class Escavacao { public int camara, total; public readonly List<int> celulas = new List<int>(); public void Passar(Fita f) { f.V(ref camara); f.V(ref total); f.V(celulas); } }
    sealed class Pedrona { public float x, y, r, esticada, giro; public int forma; public void Passar(Fita f) { f.V(ref x); f.V(ref y); f.V(ref r); f.V(ref esticada); f.V(ref giro); f.V(ref forma); } }

    /// <summary>Fila que devolve sempre o menor valor; empates saem na ordem em que entraram.</summary>
    sealed class Fila
    {
        float[] v = new float[1024]; int[] q = new int[1024], o = new int[1024]; int n, conta; public int Conta { get { return n; } }
        bool Antes(int a, int b) { return v[a] < v[b] || v[a] == v[b] && o[a] < o[b]; }
        void Troca(int a, int b) { float t = v[a]; v[a] = v[b]; v[b] = t; int k = q[a]; q[a] = q[b]; q[b] = k; k = o[a]; o[a] = o[b]; o[b] = k; }
        public void Por(float valor, int quem) { if (n == v.Length) { Array.Resize(ref v, n * 2); Array.Resize(ref q, n * 2); Array.Resize(ref o, n * 2); } int i = n++; v[i] = valor; q[i] = quem; o[i] = conta++; while (i > 0) { int p = (i - 1) / 2; if (!Antes(i, p)) break; Troca(i, p); i = p; } }
        public int Tirar(out float valor) { int r = q[0]; valor = v[0]; n--; v[0] = v[n]; q[0] = q[n]; o[0] = o[n]; int i = 0; while (true) { int a = i * 2 + 1; if (a >= n) break; if (a + 1 < n && Antes(a + 1, a)) a++; if (!Antes(a, i)) break; Troca(a, i); i = a; } return r; }
    }

    sealed class Mundo
    {
        public const int L = 480, A = 270, Sup = 60, Prof = 24, N = L * A; public const byte Ar = 0, Terra = 1, Pedra = 2, Vao = 3;
        public byte[] cel = new byte[N]; public float[] relevo = new float[L], monte = new float[L]; public int entrada; public float[] tronco = new float[A];
        public readonly List<Camara> camaras = new List<Camara>(); public readonly List<Escavacao> obras = new List<Escavacao>(); public readonly List<Pedrona> pedras = new List<Pedrona>(); public int real = 1;
        /// <summary>Células que mudaram desde que o mundo foi aberto, para quem desenha saber o que refazer.</summary>
        public readonly List<int> mudancas = new List<int>(), doDia = new List<int>(); public int cavadas;
        public static int I(int x, int y) { return y * L + x; }
        public bool Livre(int x, int y) { return x >= 0 && y >= Sup && x < L && y < A && cel[y * L + x] == Vao; }
        public int Soltas { get { return cavadas; } }
        public const int Solo = L * (A - Sup);

        public Mundo() { }
        // ==================================================================== geração
        public Mundo(long semente)
        {
            Sorteio s = new Sorteio(semente ^ 0x5DEECE66DL); float o1 = s.F() * 500, o2 = s.F() * 500; entrada = 196 + s.N(70);
            for (int i = 0; i < L; i++) relevo[i] = 2.6f * R.Ruido(i * .021f, o1, 0) + 1.1f * R.Ruido(i * .07f, o1, 5); float r0 = relevo[entrada]; for (int i = 0; i < L; i++) relevo[i] -= r0 * R.S(60, 0, Math.Abs(i - entrada));
            for (int y = Sup; y < A; y++) for (int x = 0; x < L; x++) cel[I(x, y)] = Terra;
            float am = s.Entre(5, 10), fr = s.Entre(.018f, .030f); for (int y = 0; y < A; y++) { float d = Math.Max(0, y - Sup); tronco[y] = entrada + R.S(0, 26, d) * (am * (R.Ruido(d * fr, o2, 0) - R.Ruido(0, o2, 0)) * 2.0f + 2.2f * R.Ruido(d * .11f, o2, 9)); }
            for (int t = 0; t < 60 && pedras.Count < 9 + s.N(5); t++)
            {
                Pedrona p = new Pedrona { x = 12 + s.F() * (L - 24), y = Sup + 16 + s.F() * (A - Sup - 26), r = 3 + 5.5f * s.F() * s.F() + 1.2f, esticada = s.Entre(.62f, .95f), giro = s.Entre(-.6f, .6f), forma = s.N(6) }; if (Math.Abs(p.x - tronco[(int)p.y]) < p.r + 12) continue; bool ok = true; foreach (Pedrona q in pedras) if (Math.Abs(q.x - p.x) + Math.Abs(q.y - p.y) < 46) ok = false; if (ok) pedras.Add(p);
            }
            Posicionar(s); foreach (Pedrona p in pedras) Elipse(p.x, p.y, p.r + .6f, p.r * p.esticada + .6f, p.giro, delegate(int c, float e) { cel[c] = Pedra; }); Planejar(s, o1);
        }
        delegate void NaCelula(int c, float e);
        static void Elipse(float cx, float cy, float rx, float ry, float giro, NaCelula f)
        {
            float co = (float)Math.Cos(giro), se = (float)Math.Sin(giro); int m = (int)Math.Max(rx, ry) + 2; for (int y = (int)cy - m; y <= cy + m; y++) for (int x = (int)cx - m; x <= cx + m; x++) { if (x < 3 || y < Sup || x >= L - 3 || y >= A - 4) continue; float dx = x + .5f - cx, dy = y + .5f - cy, u = (dx * co + dy * se) / rx, v = (-dx * se + dy * co) / ry, e = u * u + v * v; if (e <= 1) f(I(x, y), e); }
        }
        /// <summary>Espalha as câmaras a partir do poço, com distância mínima entre elas, longe das pedras. As lixeiras ficam nos cantos.</summary>
        void Posicionar(Sorteio s)
        {
            List<Camara> jard = new List<Camara>(), lix = new List<Camara>(); int lado0 = s.N(2) * 2 - 1;
            { int y = Sup + 44 + s.N(14); jard.Add(new Camara { cy = y, cx = (int)(tronco[y] + lado0 * (24 + s.N(5))), rx = 20, ry = 10, giro = s.Entre(-.06f, .06f) }); }
            for (int k = 0; k < 2; k++) for (int t = 0; ; t++) { int l = k == 0 ? -lado0 : lado0; Camara c = new Camara { cx = l < 0 ? 30 + s.N(46) : L - 30 - s.N(46), cy = Sup + 104 + s.N(80), rx = 15, ry = 9, lixeira = true, giro = s.Entre(-.1f, .1f) }; if (Cabe(c, jard, lix, t)) { lix.Add(c); break; } }
            for (int k = 1; k < Economia.MaxJardins; k++)
            {
                Camara melhor = null; float nota = 1e9f; int bons = 0; for (int t = 0; t < 900 && bons < (k == 3 ? 60 : 26); t++)
                {
                    Camara c = new Camara { cx = 26 + s.N(L - 52), cy = Sup + 32 + s.N(A - Sup - 46), rx = 19 + s.N(3), ry = 9 + s.N(3), giro = s.Entre(-.12f, .12f) }; if (!Cabe(c, jard, lix, t)) continue; bons++; float d = Math.Abs(c.cx - tronco[c.cy]), n = d * .55f + (c.cy - Sup) * .62f + s.F() * 46;
                    foreach (Camara j in jard) if (Math.Sign(j.cx - tronco[j.cy]) == Math.Sign(c.cx - tronco[c.cy])) n += 6; if (k == 3) n = Math.Abs(d - 32) * 1.2f + Math.Abs(c.cy - Sup - 122); if (n < nota) { nota = n; melhor = c; }
                }
                if (melhor == null) { for (int t = 0; melhor == null; t += 40) { Camara c = new Camara { cx = 26 + s.N(L - 52), cy = Sup + 30 + s.N(A - Sup - 44), rx = 18, ry = 9 }; if (Cabe(c, jard, lix, t)) melhor = c; } } jard.Add(melhor);
            }
            // a câmara da rainha é a mais funda e central entre as seis primeiras
            float mn = 1e9f; for (int k = 1; k < 6; k++) { float n = Math.Abs(jard[k].cx - tronco[jard[k].cy]) - .9f * (jard[k].cy - Sup); if (n < mn) { mn = n; real = k; } } camaras.AddRange(jard); camaras.AddRange(lix);
        }
        bool Cabe(Camara c, List<Camara> a, List<Camara> b, int t)
        {
            float k = Math.Max(.80f, 1 - t * .0002f); if (Math.Abs(c.cx - tronco[c.cy]) < c.rx + 6 || c.cx < c.rx + 5 || c.cx > L - c.rx - 5 || c.cy + c.ry > A - 7) return false;
            foreach (List<Camara> l in new[] { a, b }) foreach (Camara o in l) { float dx = (o.cx - c.cx) / (float)(o.rx + c.rx + 7), dy = (o.cy - c.cy) / (float)(o.ry + c.ry + 8); if (dx * dx + dy * dy < k) return false; }
            foreach (Pedrona p in pedras) { float dx = (p.x - c.cx) / (p.r + c.rx + 3), dy = (p.y - c.cy) / (p.r + c.ry + 3); if (dx * dx + dy * dy < 1) return false; } return true;
        }
        /// <summary>Liga cada câmara à rede com uma galeria sinuosa e transforma tudo em listas de células a cavar.</summary>
        void Planejar(Sorteio s, float o1)
        {
            bool[] rede = new bool[N], prevista = new bool[N]; byte[] perto = new byte[N]; int fundo = camaras[0].cy - 3;      // até onde o poço já foi previsto
            foreach (Camara c in camaras) Elipse(c.cx, c.cy, c.rx + 5, c.ry + 5, c.giro, delegate(int i, float e) { perto[i] = 1; }); foreach (Pedrona p in pedras) Elipse(p.x, p.y, p.r + 4, p.r + 4, 0, delegate(int i, float e) { perto[i] = 2; });
            for (int k = 0; k < camaras.Count; k++) { Camara c = camaras[k]; float g1 = s.F() * 90; Elipse(c.cx, c.cy, c.rx + 1.5f, c.ry + 1.5f, c.giro, delegate(int i, float e) { float ru = .20f * R.Ruido((i % L) * .16f + g1, (i / L) * .2f, k * 3.1f); if (e < .92f + ru && cel[i] == Terra) c.celulas.Add(i); }); }
            // fundação: a rainha cava um poço só um pouco mais largo que o abdômen dela e uma câmara pequena
            Escavacao e0 = new Escavacao { camara = 0 }; List<int> l0 = new List<int>(); Poco(l0, Sup, fundo, 2.7f, 3.2f, o1); Camara c0 = camaras[0]; int la = Math.Sign(c0.cx - tronco[c0.cy]); Caminho(l0, new List<float[]> { new[] { tronco[fundo], (float)fundo }, new[] { tronco[fundo] + la * 5, c0.cy + 1f }, new[] { c0.cx - la * 13f, c0.cy + 2.5f } }, 3.3f, o1); Elipse(tronco[fundo] + la * 3, fundo - 1, 5.2f, 5, 0, delegate(int i, float e) { if (cel[i] == Terra) l0.Add(i); }); Elipse(c0.cx - la * 6, c0.cy + 2, 9.5f, 6, 0, delegate(int i, float e) { if (cel[i] == Terra) l0.Add(i); });
            Fechar(e0, l0, prevista, rede, s, I((int)tronco[Sup], Sup)); obras.Add(e0); Escavacao e1 = new Escavacao { camara = 0 }; List<int> l1 = new List<int>(c0.celulas); Fechar(e1, l1, prevista, rede, s, -1); obras.Add(e1);
            // ordem das obras: jardins 2 e 3, lixeira, jardins 4 a 8, lixeira, jardins 9 a 12
            List<int> ordem = new List<int>(); for (int k = 1; k < 12; k++) { ordem.Add(k); if (k == 2) ordem.Add(12); if (k == 7) ordem.Add(13); } int alargado = Sup;
            foreach (int k in ordem)
            {
                Camara c = camaras[k]; int chega; List<float[]> cam = Rota(c, fundo, perto, rede, o1, out chega); List<int> l = new List<int>(); int novo = Math.Max(fundo, chega); if (chega >= 0 && novo > fundo) { Poco(l, fundo - 3, novo, 3.4f, 4.2f, o1); fundo = novo; }
                if (alargado < fundo - 4) { int ate = Math.Min(fundo, alargado + 60); Poco(l, alargado, ate, 3.6f, 4.6f, o1); alargado = ate; }
                Caminho(l, cam, k >= 12 ? 2.3f : 2.6f, o1); l.AddRange(c.celulas); Escavacao e = new Escavacao { camara = k }; Fechar(e, l, prevista, rede, s, -1); obras.Add(e);
            }
        }
        void Poco(List<int> l, int y0, int y1, float r0, float r1, float o) { for (int y = y0; y <= y1; y++) { float r = r0 + (r1 - r0) * (.5f + .5f * R.Ruido(y * .13f, o, 31)); int c = (int)Math.Floor(tronco[y]); for (int x = c - 7; x <= c + 7; x++) if (Math.Abs(x + .5f - tronco[y]) <= r && x > 2 && x < L - 3 && cel[I(x, y)] == Terra) l.Add(I(x, y)); } }
        void Caminho(List<int> l, List<float[]> p, float raio, float o)
        {
            for (int i = 0; i + 1 < p.Count; i++) { float dx = p[i + 1][0] - p[i][0], dy = p[i + 1][1] - p[i][1]; int n = Math.Max(1, (int)(Math.Sqrt(dx * dx + dy * dy) * 1.5)); for (int k = 0; k <= n; k++) { float x = p[i][0] + dx * k / n, y = p[i][1] + dy * k / n, r = raio + .45f * R.Ruido(x * .14f, y * .14f, o); Elipse(x, y, r, r, 0, delegate(int c, float e) { if (cel[c] == Terra) l.Add(c); }); } }
        }
        /// <summary>Menor caminho da rede atual até a lateral da câmara, com ruído para sair sinuoso e desvio de pedras e de outras câmaras.</summary>
        List<float[]> Rota(Camara c, int fundo, byte[] perto, bool[] rede, float o, out int chega)
        {
            float[] d = new float[N]; int[] de = new int[N]; for (int i = 0; i < N; i++) { d[i] = 1e9f; de[i] = -1; } Fila fila = new Fila(); bool[] fim = new bool[N], dela = new bool[N]; HashSet<int> alvo = new HashSet<int>();
            Elipse(c.cx, c.cy, c.rx + 5, c.ry + 5, c.giro, delegate(int i, float e) { dela[i] = true; }); foreach (int i in c.celulas) { int y = i / L; if (y >= c.cy - 2 && y <= c.cy + 5 && Math.Abs(i % L - c.cx) > c.rx * .72f) alvo.Add(i); }
            Action<int, float, int> por = delegate(int i, float v, int pai) { if (v < d[i]) { d[i] = v; de[i] = pai; fila.Por(v, i); } }; for (int y = Sup + 22; y < A - 8; y++) { int i = I((int)tronco[y], y); if (cel[i] == Terra) por(i, y <= fundo ? 0 : (y - fundo) * .85f, -1); } for (int i = 0; i < N; i++) if (rede[i] && i / L > Sup + 22 && cel[i] == Terra && perto[i] != 1 && Math.Abs(i % L - tronco[i / L]) > 6) por(i, 6, -1);
            int acha = -1; while (fila.Conta > 0) { float vi; int i = fila.Tirar(out vi); if (fim[i]) continue; fim[i] = true; if (alvo.Contains(i)) { acha = i; break; } int x = i % L, y = i / L; for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { int nx = x + dx, ny = y + dy; if (dx == 0 && dy == 0 || nx < 6 || ny < Sup + 14 || nx >= L - 6 || ny >= A - 7) continue; int j = I(nx, ny); if (cel[j] == Pedra || fim[j]) continue; float cu = (1 + 1.5f * (R.Ruido(nx * .055f, ny * .055f, o) + .6f)) * (dx != 0 && dy != 0 ? 1.41f : 1) * (dx == 0 ? 1.7f : 1); if (!dela[j]) cu += perto[j] == 1 ? 26 : perto[j] == 2 ? 9 : 0; if (rede[j]) cu += 2.5f; por(j, d[i] + cu, i); } }
            List<float[]> p = new List<float[]>(); chega = -1; if (acha < 0) { p.Add(new[] { tronco[c.cy], (float)c.cy }); p.Add(new[] { (float)c.cx, (float)c.cy }); chega = c.cy; return p; } for (int i = acha; i >= 0; i = de[i]) p.Add(new[] { i % L + .5f, i / L + .5f }); p.Reverse(); int ini = (int)p[0][1]; if (Math.Abs(p[0][0] - tronco[ini]) < 2) chega = ini;
            for (int v = 0; v < 5; v++) for (int i = 1; i < p.Count - 1; i++) { p[i][0] = p[i][0] * .5f + (p[i - 1][0] + p[i + 1][0]) * .25f; p[i][1] = p[i][1] * .5f + (p[i - 1][1] + p[i + 1][1]) * .25f; } p.Add(new[] { p[p.Count - 1][0] * .6f + c.cx * .4f, p[p.Count - 1][1] * .6f + (c.cy + 2) * .4f }); return p;
        }
        /// <summary>Ordena as células pela distância até o que já está aberto: ninguém cava terra que não alcança.</summary>
        void Fechar(Escavacao e, List<int> l, bool[] prevista, bool[] rede, Sorteio s, int inicio)
        {
            HashSet<int> q = new HashSet<int>(); foreach (int i in l) if (!prevista[i]) q.Add(i); Fila fila = new Fila(); HashSet<int> visto = new HashSet<int>(); List<int> base0 = new List<int>(q); base0.Sort();
            foreach (int i in base0) { bool toca = i == inicio; if (inicio < 0) foreach (int j in new[] { i - 1, i + 1, i - L, i + L }) if (prevista[j]) toca = true; if (toca && visto.Add(i)) fila.Por(0, i); }
            while (fila.Conta > 0) { float d; int i = fila.Tirar(out d); e.celulas.Add(i); foreach (int j in new[] { i - 1, i + 1, i - L, i + L }) if (q.Contains(j) && visto.Add(j)) fila.Por(d + .7f + .9f * s.F(), j); }
            foreach (int i in e.celulas) { prevista[i] = true; rede[i] = true; } e.total = e.celulas.Count;
        }

        // ==================================================================== mudanças
        public void Abrir(int c) { if (cel[c] == Vao) return; cel[c] = Vao; cavadas++; mudancas.Add(c); doDia.Add(c); foreach (Mapa m in mapas) if (m != null && m.pronto) m.Abriu(this, c); }
        public void Tapar(int c) { if (cel[c] != Vao) return; cel[c] = Terra; cavadas--; mudancas.Add(c); doDia.Add(~c); foreach (Mapa m in mapas) if (m != null) m.pronto = false; }
        /// <summary>Uma célula aberta que pode ser tapada sem cortar passagem: a vizinhança continua ligada sem ela.</summary>
        public bool Dispensavel(int c)
        {
            int x = c % L, y = c / L; if (x < 2 || x > L - 3 || y < Sup + 2 || y > A - 3) return false; int[] vx = { 1, 1, 0, -1, -1, -1, 0, 1 }, vy = { 0, 1, 1, 1, 0, -1, -1, -1 }; int trocas = 0, abertas = 0; for (int i = 0; i < 8; i++) { bool a = Livre(x + vx[i], y + vy[i]), b = Livre(x + vx[(i + 1) % 8], y + vy[(i + 1) % 8]); if (a) abertas++; if (a != b) trocas++; }
            return trocas == 2 && abertas >= 4 && abertas <= 6;
        }

        // ==================================================================== mapas de distância
        /// <summary>Mapas por destino: 0 saída, 1 obra atual, 2 em diante cada câmara.</summary>
        public readonly Mapa[] mapas = new Mapa[2 + Economia.MaxJardins + Economia.MaxLixeiras]; readonly List<int> fontes = new List<int>();
        public Mapa ParaSaida() { Mapa m = mapas[0] ?? (mapas[0] = new Mapa()); if (!m.pronto) { fontes.Clear(); for (int x = 0; x < L; x++) if (cel[I(x, Sup)] == Vao) fontes.Add(I(x, Sup)); m.Refazer(this, fontes); } return m; }
        public Mapa ParaCamara(int k) { Mapa m = mapas[2 + k] ?? (mapas[2 + k] = new Mapa()); if (!m.pronto) { fontes.Clear(); Camara c = camaras[k]; foreach (int i in c.celulas) if (cel[i] == Vao) fontes.Add(i); m.Refazer(this, fontes); m.dono = c.celulas; } return m; }
        public Mapa ParaCelulas(List<int> f) { Mapa m = mapas[1] ?? (mapas[1] = new Mapa()); m.Refazer(this, f); m.pronto = false; return m; }
        public Mapa ObraAtual { get { return mapas[1]; } }

        /// <summary>Altura da terra solta e do relevo na superfície, em mm.</summary>
        public float Monte(float x) { int i = (int)x; if (i < 0 || i >= L - 1) return 0; float t = x - i; return monte[i] * (1 - t) + monte[i + 1] * t; }

        public void Passar(Fita f)
        {
            f.V(ref cel); f.V(ref relevo); f.V(ref monte); f.V(ref entrada); f.V(ref tronco); f.V(ref real); f.V(ref cavadas); f.V(doDia); f.Lista(camaras, delegate(Camara c) { c.Passar(f); }); f.Lista(obras, delegate(Escavacao e) { e.Passar(f); }); f.Lista(pedras, delegate(Pedrona p) { p.Passar(f); });
        }
    }

    /// <summary>Distância andando até um destino, em quintos de célula. Descer o mapa é chegar. Só depende das células abertas, então não precisa ser salvo.</summary>
    sealed class Mapa
    {
        public const ushort Longe = 65535; public ushort[] d = new ushort[Mundo.N]; public bool pronto; public List<int> dono; int[] fila = new int[4096]; int fi, ff;
        static readonly int[] Vx = { 1, -1, 0, 0, 1, 1, -1, -1 }, Vy = { 0, 0, 1, -1, 1, -1, 1, -1 }, Vc = { 5, 5, 5, 5, 7, 7, 7, 7 };
        void Por(int i) { fila[ff++] = i; if (ff == fila.Length) ff = 0; if (ff == fi) { int[] n = new int[fila.Length * 2]; int k = 0; do { n[k++] = fila[fi++]; if (fi == fila.Length) fi = 0; } while (fi != ff); fila = n; fi = 0; ff = k; } }
        public void Refazer(Mundo m, List<int> fontes) { for (int i = 0; i < d.Length; i++) d[i] = Longe; fi = ff = 0; foreach (int i in fontes) { d[i] = 0; Por(i); } Espalhar(m); pronto = true; }
        /// <summary>Uma célula nova só encurta caminhos: basta propagar a melhora a partir dela.</summary>
        public void Abriu(Mundo m, int c)
        {
            if (dono != null && dono.Contains(c)) { d[c] = 0; fi = ff = 0; Por(c); Espalhar(m); return; } if (dono == null && c / Mundo.L == Mundo.Sup) { d[c] = 0; fi = ff = 0; Por(c); Espalhar(m); return; }
            int x = c % Mundo.L, y = c / Mundo.L, melhor = Longe; for (int k = 0; k < 8; k++) { int nx = x + Vx[k], ny = y + Vy[k]; if (!m.Livre(nx, ny) || k >= 4 && (!m.Livre(nx, y) || !m.Livre(x, ny))) continue; int v = d[Mundo.I(nx, ny)]; if (v < Longe) melhor = Math.Min(melhor, v + Vc[k]); }
            d[c] = (ushort)melhor; fi = ff = 0; if (melhor < Longe) Por(c); for (int k = 0; k < 4; k++) { int nx = x + Vx[k], ny = y + Vy[k]; if (m.Livre(nx, ny) && d[Mundo.I(nx, ny)] < Longe) Por(Mundo.I(nx, ny)); } Espalhar(m);
        }
        void Espalhar(Mundo m)
        {
            while (fi != ff) { int i = fila[fi++]; if (fi == fila.Length) fi = 0; int x = i % Mundo.L, y = i / Mundo.L, b = d[i]; for (int k = 0; k < 8; k++) { int nx = x + Vx[k], ny = y + Vy[k]; if (!m.Livre(nx, ny) || k >= 4 && (!m.Livre(nx, y) || !m.Livre(x, ny))) continue; int j = Mundo.I(nx, ny), v = b + Vc[k]; if (v < d[j]) { d[j] = (ushort)v; Por(j); } } }
        }
        /// <summary>A célula vizinha que mais aproxima do destino; empates se resolvem por formiga, para não andarem todas em cima umas das outras.</summary>
        public int Proxima(Mundo m, int c, int quem)
        {
            int x = c % Mundo.L, y = c / Mundo.L, melhor = c, v = d[c], nota = v * 8; for (int k = 0; k < 8; k++) { int nx = x + Vx[k], ny = y + Vy[k]; if (!m.Livre(nx, ny) || k >= 4 && (!m.Livre(nx, y) || !m.Livre(x, ny))) continue; int j = Mundo.I(nx, ny); if (d[j] >= v) continue; int n = (d[j] + (k < 4 ? 2 : 0)) * 8 + ((quem * 31 + j * 7) & 15); if (n < nota || melhor == c) { nota = n; melhor = j; } } return melhor;
        }
    }
}

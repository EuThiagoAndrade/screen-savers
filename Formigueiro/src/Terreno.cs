// O ninho em volume: transforma as células escavadas em um campo contínuo, com galerias que têm fundo, piso e teto, e com o jardim de fungo dentro das câmaras.
// Medidas em milímetros. X = (coluna - 240) * 2, Y = (60 - linha) * 2 e Z = 0 na face do corte, negativo para dentro da terra.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    static class Rapido
    {
        // ruído suave lido de uma tabela: mesmo aspecto do R.Ruido, várias vezes mais rápido
        const int B = 6, T = 1 << B, M = T - 1; static readonly float[] t = Fazer();
        static float[] Fazer() { float[] v = new float[T * T * T]; for (int z = 0; z < T; z++) for (int y = 0; y < T; y++) for (int x = 0; x < T; x++) v[(z << 2 * B) + (y << B) + x] = R.Acaso(x + 911, y - 377, z + 53) * 2 - 1; return v; }
        static int Chao(float v) { int i = (int)v; return v < i ? i - 1 : i; }
        public static float Ruido(float x, float y, float z)
        {
            float gx = .8192f * x - .5736f * y, gy = .5199f * x + .7424f * y - .4226f * z; z = .2424f * x + .3462f * y + .9063f * z; x = gx; y = gy;   // gira a grade, para ela nunca aparecer
            int ix = Chao(x), iy = Chao(y), iz = Chao(z); float u = x - ix, v = y - iy, w = z - iz; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w); int x0 = ix & M, x1 = ix + 1 & M, y0 = (iy & M) << B, y1 = (iy + 1 & M) << B, z0 = (iz & M) << 2 * B, z1 = (iz + 1 & M) << 2 * B; float[] q = t;
            float a = q[z0 + y0 + x0], b = q[z0 + y0 + x1], c = q[z0 + y1 + x0], d = q[z0 + y1 + x1], e = q[z1 + y0 + x0], f = q[z1 + y0 + x1], g = q[z1 + y1 + x0], h = q[z1 + y1 + x1]; a += (b - a) * u; c += (d - c) * u; e += (f - e) * u; g += (h - g) * u; a += (c - a) * v; e += (g - e) * v; return a + (e - a) * w;
        }
        public static float Fbm(float x, float y, float z, int n) { float s = 0, a = 1, k = 0; for (int i = 0; i < n; i++) { s += Ruido(x, y, z) * a; k += a; a *= .5f; x = x * 2.07f + 17.3f; y = y * 2.07f - 9.1f; z = z * 2.07f + 5.7f; } return s / k; }
        public static float MaxSuave(float a, float b, float k) { float h = k - Math.Abs(a - b); if (h <= 0) return a > b ? a : b; h /= k; return (a > b ? a : b) + h * h * k * .25f; }
    }

    /// <summary>Uma fotografia do ninho, que nunca muda depois de pronta. As linhas de execução que esculpem a terra leem dela sem travar ninguém.</summary>
    sealed class Campo
    {
        public const int L = Mundo.L, A = Mundo.A; public readonly float[] s = new float[L * A], fundo, relevo = new float[L], monte = new float[L]; public readonly byte[] aberto = new byte[L * A]; public readonly int entrada;
        public readonly byte[] cel; public readonly float[] monteCru;
        public Campo(Mundo m, float[] fundo) : this((byte[])m.cel.Clone(), (float[])m.monte.Clone(), m.relevo, m.entrada, fundo) { }
        /// <summary>Recebe cópias: pode rodar em outra linha de execução enquanto a colônia segue.</summary>
        public Campo(byte[] cel, float[] monteCru, float[] rel, int entrada, float[] fundo)
        {
            this.cel = cel; this.monteCru = monteCru; this.fundo = fundo; this.entrada = entrada; Array.Copy(rel, relevo, L); Array.Copy(monteCru, monte, L); Suavizar(monte, 2); for (int i = 0; i < aberto.Length; i++) aberto[i] = cel[i] == Mundo.Vao ? (byte)1 : (byte)0; for (int y = 44; y < Mundo.Sup; y++) for (int x = 0; x < L; x++) aberto[y * L + x] = aberto[Mundo.Sup * L + x]; Medir(); }
        static void Suavizar(float[] v, int vezes) { for (int k = 0; k < vezes; k++) { float a = v[0]; for (int i = 1; i < v.Length - 1; i++) { float b = v[i]; v[i] = (a + 2 * b + v[i + 1]) * .25f; a = b; } } }
        /// <summary>Quanto cada ponto é câmara, de 0 a 1: as câmaras são mais fundas que as galerias.</summary>
        public static float[] Fundos(Mundo m)
        {
            float[] f = new float[L * A]; foreach (Camara c in m.camaras) foreach (int i in c.celulas) f[i] = 1; float[] g = new float[L * A]; for (int v = 0; v < 4; v++) { for (int y = 1; y < A - 1; y++) for (int x = 1; x < L - 1; x++) { int i = y * L + x; g[i] = (f[i] * 4 + (f[i - 1] + f[i + 1] + f[i - L] + f[i + L]) * 2 + f[i - L - 1] + f[i - L + 1] + f[i + L - 1] + f[i + L + 1]) / 16; } float[] t = f; f = g; g = t; } return f;
        }
        void Medir()
        {
            // distância com sinal até a borda do vão, em mm: positiva dentro dele
            const float Longe = 40; float[] f = new float[L * A], d = new float[L * A]; for (int i = 0; i < f.Length; i++) { f[i] = aberto[i] != 0 ? Longe : 0; d[i] = aberto[i] != 0 ? 0 : Longe; } Varrer(f); Varrer(d); for (int i = 0; i < f.Length; i++) s[i] = aberto[i] != 0 ? f[i] - 1 : 1 - d[i];
            for (int y = 1; y < A - 1; y++) for (int x = 1; x < L - 1; x++) { int i = y * L + x; f[i] = (s[i] * 4 + (s[i - 1] + s[i + 1] + s[i - L] + s[i + L]) * 2 + s[i - L - 1] + s[i - L + 1] + s[i + L - 1] + s[i + L + 1]) / 16; } for (int y = 1; y < A - 1; y++) for (int x = 1; x < L - 1; x++) { int i = y * L + x; s[i] = f[i]; }
        }
        static void Varrer(float[] d)
        {
            const float r = 2, q = 2.828f; for (int y = 0; y < A; y++) for (int x = 0; x < L; x++) { int i = y * L + x; float m = d[i]; if (m == 0) continue; if (x > 0) m = Math.Min(m, d[i - 1] + r); if (y > 0) { m = Math.Min(m, d[i - L] + r); if (x > 0) m = Math.Min(m, d[i - L - 1] + q); if (x < L - 1) m = Math.Min(m, d[i - L + 1] + q); } d[i] = m; }
            for (int y = A - 1; y >= 0; y--) for (int x = L - 1; x >= 0; x--) { int i = y * L + x; float m = d[i]; if (m == 0) continue; if (x < L - 1) m = Math.Min(m, d[i + 1] + r); if (y < A - 1) { m = Math.Min(m, d[i + L] + r); if (x > 0) m = Math.Min(m, d[i + L - 1] + q); if (x < L - 1) m = Math.Min(m, d[i + L + 1] + q); } d[i] = m; }
        }
        /// <summary>Lê o campo com uma curva cúbica, para que a grade nunca apareça. Devolve também para onde ele cresce.</summary>
        public float Ler(float x, float y, out float gx, out float gy)
        {
            float fx = x * .5f + 239.5f, fy = 59.5f - y * .5f; int ix = (int)Math.Floor(fx), iy = (int)Math.Floor(fy); if (ix < 1 || iy < 1 || ix > L - 3 || iy > A - 3) { gx = gy = 0; return -30; } float u = fx - ix, v = fy - iy; float u2 = u * u, u3 = u2 * u, v2 = v * v, v3 = v2 * v;
            float a0 = (1 - 3 * u + 3 * u2 - u3) / 6, a1 = (4 - 6 * u2 + 3 * u3) / 6, a2 = (1 + 3 * u + 3 * u2 - 3 * u3) / 6, a3 = u3 / 6, d0 = -(1 - 2 * u + u2) * .5f, d1 = (-4 * u + 3 * u2) * .5f, d2 = (1 + 2 * u - 3 * u2) * .5f, d3 = u2 * .5f; float b0 = (1 - 3 * v + 3 * v2 - v3) / 6, b1 = (4 - 6 * v2 + 3 * v3) / 6, b2 = (1 + 3 * v + 3 * v2 - 3 * v3) / 6, b3 = v3 / 6, e0 = -(1 - 2 * v + v2) * .5f, e1 = (-4 * v + 3 * v2) * .5f, e2 = (1 + 2 * v - 3 * v2) * .5f, e3 = v2 * .5f;
            int i = (iy - 1) * L + ix - 1; float r0 = a0 * s[i] + a1 * s[i + 1] + a2 * s[i + 2] + a3 * s[i + 3], k0 = d0 * s[i] + d1 * s[i + 1] + d2 * s[i + 2] + d3 * s[i + 3]; i += L; float r1 = a0 * s[i] + a1 * s[i + 1] + a2 * s[i + 2] + a3 * s[i + 3], k1 = d0 * s[i] + d1 * s[i + 1] + d2 * s[i + 2] + d3 * s[i + 3]; i += L; float r2 = a0 * s[i] + a1 * s[i + 1] + a2 * s[i + 2] + a3 * s[i + 3], k2 = d0 * s[i] + d1 * s[i + 1] + d2 * s[i + 2] + d3 * s[i + 3]; i += L; float r3 = a0 * s[i] + a1 * s[i + 1] + a2 * s[i + 2] + a3 * s[i + 3], k3 = d0 * s[i] + d1 * s[i + 1] + d2 * s[i + 2] + d3 * s[i + 3];
            gx = (b0 * k0 + b1 * k1 + b2 * k2 + b3 * k3) * .5f; gy = -(e0 * r0 + e1 * r1 + e2 * r2 + e3 * r3) * .5f; return b0 * r0 + b1 * r1 + b2 * r2 + b3 * r3;
        }
        public float Camara(float x, float y) { float fx = x * .5f + 239.5f, fy = 59.5f - y * .5f; int ix = (int)Math.Floor(fx), iy = (int)Math.Floor(fy); if (ix < 0 || iy < 0 || ix > L - 2 || iy > A - 2) return 0; fx -= ix; fy -= iy; int i = iy * L + ix; float a = fundo[i] + (fundo[i + 1] - fundo[i]) * fx, b = fundo[i + L] + (fundo[i + L + 1] - fundo[i + L]) * fx; return a + (b - a) * fy; }
    }

    /// <summary>A terra do corte. D maior que zero é ar.</summary>
    sealed class Terreno : Superficie
    {
        public Campo c; public readonly Func<float, float> leito; public readonly float buracoX;
        public Terreno(Campo c, Func<float, float> leito) { this.c = c; this.leito = leito; buracoX = (c.entrada + .5f - 240) * 2; }
        public static float MmX(float cel) { return (cel - 240) * 2; } public static float MmY(float cel) { return (60 - cel) * 2; } public static float MmZ(float z) { return -(4 + 2 * z); } public static float CelX(float mm) { return mm * .5f + 240; }
        public float TrilhaZ(float x) { return MmZ(leito(R.Cl(CelX(x), 0, Mundo.L))); }

        // ---------------------------------------------------------------- superfície
        float Montinho(float x, float z, out float raio) { float dx = x - buracoX, dz = (z + 6) * 1.05f, r = (float)Math.Sqrt(dx * dx + dz * dz); raio = r; r *= .5f; if (r > 60) return 0; float t = R.S(0, 1, .5f + .5f * dx * .5f / Math.Max(.5f, r)); return Monte(c.entrada - r) * (1 - t) + Monte(c.entrada + r) * t; }
        float Monte(float x) { int i = (int)x; if (i < 0 || i >= Mundo.L - 1) return 0; float t = x - i; return c.monte[i] * (1 - t) + c.monte[i + 1] * t; }
        /// <summary>Altura do chão sem os grãos miúdos.</summary>
        public float Altura(float x, float z)
        {
            float cx = R.Cl(CelX(x), 0, Mundo.L - 1.01f), t = cx - (int)cx, rel = c.relevo[(int)cx] * (1 - t) + c.relevo[(int)cx + 1] * t, longe = R.S(-30, -170, z) + R.S(470, 640, Math.Abs(x)); rel += longe * 3.2f * Rapido.Ruido(x * .011f + 3, z * .013f, 8) + R.S(0, -40, z) * 1.6f * Rapido.Ruido(x * .035f, z * .035f, 2);
            float r, m = Montinho(x, z, out r), dt = Math.Abs(z - TrilhaZ(x)), fora = R.S(7, 22, dt); rel += -.7f * (1 - fora) * R.S(16, 40, r) + fora * .5f * Rapido.Ruido(x * .17f, z * .17f, 4); return rel * R.S(4, 34, r) + m;
        }
        /// <summary>Quanto o ponto está fora do caminho batido, de 0 a 1.</summary>
        public float Solto(float x, float z) { return R.S(7, 22, Math.Abs(z - TrilhaZ(x))); }
        public float Graos(float x, float z, float h) { return Graos(x, z, h, .25f); }
        /// <summary>passo: tamanho da malha. O detalhe menor do que ela fica de fora, para não virar uma trama.</summary>
        public float Graos(float x, float z, float h, float passo) { float r, m = Montinho(x, z, out r), k = R.S(1, 7, m), fora = Solto(x, z); return (.09f + .20f * fora) * Rapido.Fbm(x * .7f, z * .7f, 3, Oitavas(passo)) + k * (.55f * (Math.Abs(Rapido.Ruido(x * .42f, h * .42f, z * .42f)) - .3f) + .35f * Cabe(.95f, passo) * (Math.Abs(Rapido.Ruido(x * .95f, h * .95f, z * .95f + 7)) - .3f)) + .03f * Cabe(3, passo) * Rapido.Ruido(x * 3, z * 3, 1); }
        static int Oitavas(float passo) { return passo < .3f ? 3 : passo < .9f ? 2 : 1; } static float Cabe(float f, float passo) { return R.S(1.1f, .45f, f * passo); }

        // ---------------------------------------------------------------- vãos
        static float Vao(float s, float z, float w, float fundo)
        {
            float u = 1 - s / w, t = z < 0 ? -z / fundo : 0; if (u < 0) u = 0; float u2 = u * u, t2 = t * t, a = u2 * u2 + t2 * t2; if (a < 1e-5f) return Math.Min(w, fundo); float r = (float)Math.Sqrt(Math.Sqrt(a)), k = r / a, gu = u2 * u * k / w, gt = t2 * t * k / fundo; return (1 - r) / (float)Math.Sqrt(gu * gu + gt * gt + 1e-6f);
        }
        float Liso(V3 p, out float s, out float gy)
        {
            float gx; s = c.Ler(p.x, p.y, out gx, out gy); float frente = p.z - 1.5f * Rapido.Fbm(p.x * .055f, p.y * .055f, 3, 2), d;
            if (s > -6) { float m = c.Camara(p.x, p.y), w = 1.0f * Rapido.Ruido(p.x * .16f, p.y * .2f, p.z * .16f + 40); float v = Vao(s + w, p.z, 4.6f + 4 * m, 12 + 9 * m); d = Rapido.MaxSuave(frente, v, 1.3f); } else d = Math.Max(frente, s + 2);
            if (p.y > -9) d = Rapido.MaxSuave(d, (p.y - Altura(p.x, p.z)) * .95f, 1.6f); return d;
        }
        public override float Base(V3 p) { float s, g; return Liso(p, out s, out g); }
        /// <summary>O detalhe somado a uma medida lisa já conhecida.</summary>
        public float Fino(V3 p, float liso, float passo) { float gx, gy, s = c.Ler(p.x, p.y, out gx, out gy); return liso + Lascas(p, s, gy, passo); }
        public override float D(V3 p) { float s, g; float d = Liso(p, out s, out g); return Math.Abs(d) > 2.6f ? d : d + Lascas(p, s, g, .25f); }
        /// <summary>Lascas e degraus na face cortada; o piso é batido de tanto passar.</summary>
        public float Lascas(V3 p, float s, float gy, float passo)
        {
            float x = p.x, y = p.y, z = p.z; float topo = 0; if (y > -9) { float h = Altura(x, z); topo = R.S(-2.2f, -.3f, y - h); if (topo > .99f) return -Graos(x, z, h, passo); }
            float piso = R.S(.35f, .85f, gy) * R.S(4.5f, 2, Math.Abs(s)) * R.S(1.5f, -1.5f, z), k = 1 - .74f * piso;
            float r1 = Math.Abs(Rapido.Ruido(x * .17f + .9f * Rapido.Ruido(y * .13f, 5, x * .1f), y * .19f + 1.1f * Rapido.Ruido(x * .09f, 2, 1), z * .2f)); float fenda = 0, onde = R.S(.22f, .50f, Rapido.Ruido(x * .031f + 4, y * .037f, 21)) * R.S(-2.2f, -.6f, z);
            if (onde > 0) { float fu = x * .062f + y * .043f, fv = y * .070f - x * .049f; fenda = onde * R.S(.028f + .024f * Rapido.Ruido(x * .12f, y * .12f, 9), .004f, Math.Abs(Rapido.Ruido(fu + .30f * Rapido.Ruido(x * .21f, y * .21f, 8), fv + .30f * Rapido.Ruido(x * .23f, y * .19f, 14), 3) + .16f * Rapido.Ruido(x * .17f - y * .11f, y * .15f + x * .1f, 5))); }
            float v = k * (.34f * Cabe(1.1f, passo) * fenda + 1.05f * (r1 - .28f) + .34f * Rapido.Fbm(x * .55f, y * .55f, z * .55f, Oitavas(passo)) + .17f * Cabe(.95f, passo) * (Math.Abs(Rapido.Ruido(x * .75f + 9, y * .95f, z * .75f)) - .25f)) + .05f * Cabe(3.3f, passo) * Rapido.Ruido(x * 3.3f, y * 3.3f, z * 3.3f); return topo > 0 ? v * (1 - topo) - topo * Graos(x, z, y, passo) : v;
        }
        /// <summary>Cor da terra: escura em cima, pela matéria orgânica, vermelha embaixo e mais úmida no fundo.</summary>
        public V3 Cor(V3 p)
        {
            float um = R.S(.1f, .8f, Rapido.Fbm(p.x * .045f, p.y * .045f, p.z * .045f, 2)); V3 cor = V3.Mix(new V3(1, 1, 1), new V3(.66, .58, .58), um * .6f); float faixa = -23 + 7 * Rapido.Ruido(p.x * .022f, 0, 3) + 2.5f * Rapido.Ruido(p.x * .09f, p.y * .05f, 0), e = R.S(faixa - 7, faixa + 5, p.y); cor = V3.Mix(cor, new V3(.40, .46, .55), e); float f = R.S(-60, -430, p.y); cor = cor * (1 - .30f * f); if (p.y < -3) cor = cor * (1 - .52f * R.S(-3, -17, p.z));
            float r, m = Montinho(p.x, p.z, out r); if (m > .8f && p.y > -2) cor = V3.Mix(cor, new V3(1.06, .98, .94), R.S(.8f, 5, m) * R.S(-2, 1, p.y)); return cor;
        }
    }

    /// <summary>O chão inteiro, sem o corte: é por ele que a câmera passeia na superfície. O buraco da entrada fica completo.</summary>
    sealed class Terreiro : Superficie
    {
        public readonly Terreno t; public Terreiro(Terreno t) { this.t = t; }
        public float Altura(float x, float z) { float dx = x - t.buracoX, dz = z + 6, r = (float)Math.Sqrt(dx * dx + dz * dz) + .8f * Rapido.Ruido(x * .3f, z * .3f, 5); float h = t.Altura(x, z); if (r < 11 && t.c.aberto[Mundo.Sup * Mundo.L + t.c.entrada] != 0) h -= 34 * R.S(8.6f, 4.2f, r); return h; }
        float Dist(V3 p, float h) { float d = p.y - h; if (Math.Abs(d) > 30) return d * .5f; float e = .6f, gx = (Altura(p.x + e, p.z) - h) / e, gz = (Altura(p.x, p.z + e) - h) / e; return d / (float)Math.Sqrt(1 + gx * gx + gz * gz); }
        public override float Base(V3 p) { return Dist(p, Altura(p.x, p.z)); }
        public override float D(V3 p) { float h = Altura(p.x, p.z); return Dist(p, h) - t.Graos(p.x, p.z, h); }
        public V3 Chao(float x, float z) { float h = Altura(x, z); return new V3(x, h + t.Graos(x, z, h), z); }
        public V3 NormalChao(float x, float z, float e) { return new V3(Altura(x - e, z) - Altura(x + e, z), 2 * e, Altura(x, z - e) - Altura(x, z + e)).N; }
    }

    /// <summary>A massa de fungo de uma câmara: cresce de baixo para cima, esfarelada, com cavidades desiguais. D maior que zero é ar.</summary>
    sealed class Horta : Superficie
    {
        public readonly Terreno t; public readonly int camara; public readonly float cx, cy, rx, ry, nivel, sem; public readonly bool lixo;
        public Horta(Terreno t, Camara c, int k, float nivel) { this.t = t; camara = k; cx = Terreno.MmX(c.cx); cy = Terreno.MmY(c.cy); rx = c.rx * 2; ry = c.ry * 2; this.nivel = nivel; sem = k * 31.7f; lixo = c.lixeira; }
        float Corpo(V3 p)
        {
            float gx, gy, s = t.c.Ler(p.x, p.y, out gx, out gy); float n1 = Rapido.Ruido(p.x * .10f, p.y * .10f, p.z * .1f + sem), n2 = Rapido.Ruido(p.x * .045f + sem, .5f, 3); float n = R.Cl(nivel, 0, 1), topo = cy - ry + 2 * ry * (.16f + .74f * (float)Math.Pow(n, .8)) + 2.6f * n2 + 1.2f * n1, dx = Math.Abs(p.x - cx + 6 * n2), lar = rx * (.30f + .66f * (float)Math.Sqrt(n)); topo -= 7 * R.S(lar * .45f, lar * 1.05f, dx) + (lixo ? 5 : 2.5f) * R.S(0, lar, dx);
            float pe = R.S(cy - ry * .95f, cy + ry * .05f, p.y), d = Rapido.MaxSuave(R.L(-.8f, (lixo ? 1.2f : 2.3f) + 1.1f * n1, pe) - s, p.y - topo, 5); if (!lixo) d += 1.5f * Rapido.Ruido(p.x * .17f, p.y * .17f, p.z * .17f + sem) * pe; d = Rapido.MaxSuave(d, dx - lar, 6); { float ex = (p.x - cx) / rx, ey = (p.y - cy) / ry; d = Rapido.MaxSuave(d, ((float)Math.Sqrt(ex * ex + ey * ey) - 1.0f) * ry, 1.5f); } return Rapido.MaxSuave(d, p.z + 6.0f - 1.6f * n1 + (lixo ? 2 : 0) - .10f * Math.Max(0, topo - p.y - 6), 4);
        }
        /// <summary>O ponto da massa que corresponde a um lugar da câmara, com u e v de -1 a 1. A jardineira anda sobre o fungo, não no ar acima dele.</summary>
        public V3 Lugar(float u, float v) { float n = R.Cl(nivel, 0, 1), lar = rx * (.30f + .66f * (float)Math.Sqrt(n)), x = cx + R.Cl(u, -1, 1) * lar * .96f, n2 = Rapido.Ruido(x * .045f + sem, .5f, 3), topo = cy - ry + 2 * ry * (.16f + .74f * (float)Math.Pow(n, .8)) + 2.6f * n2 - 7 * R.S(lar * .45f, lar * 1.05f, Math.Abs(x - cx)), chao = cy - ry * (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow((x - cx) / rx, 2))) * .92f; return new V3(x, chao + (topo - chao + 2) * R.Cl(v * .55f + .5f, 0, 1), 1.5f); }
        /// <summary>Cavidades de tamanhos variados, espalhadas sem regularidade.</summary>
        float Covas(V3 p, float passo, float r0, float r1, float chance)
        {
            float x = p.x / passo + sem, y = p.y / passo, z = p.z / passo; int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y), iz = (int)Math.Floor(z); float m = 9; for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int a = ix + i, b = iy + j, c = iz + k; if (R.Acaso(a, b, c + 77) > chance) continue; float dx = a + R.Acaso(a, b, c) - x, dy = b + R.Acaso(b, c, a + 5) - y, dz = c + R.Acaso(c, a, b + 9) - z, r = r0 + (r1 - r0) * R.Acaso(a + 3, c, b); float q = (float)Math.Sqrt(dx * dx + dy * dy * 1.25f + dz * dz) * passo - r; if (q < m) m = q; } return m;
        }
        public override float Base(V3 p) { float d = Corpo(p); return d > 3 || d < -6 || lixo ? d : Rapido.MaxSuave(d, -Covas(p, 8.5f, 1.4f, 3.6f, .62f) - .6f, 1.4f); }
        public override float D(V3 p) { float d = Base(p); return Math.Abs(d) > 2.4f ? d : Farelo(p, d); }
        public float Farelo(V3 p, float d)
        {
            float x = p.x, y = p.y, z = p.z; if (!lixo) { float poro = -Covas(new V3(x + .8f * Rapido.Ruido(x * .5f, y * .5f, z * .5f), y, z), 2.7f, .25f, 1.05f, .55f); d = Rapido.MaxSuave(d, poro, .35f); } return d + .62f * Rapido.Ruido(x * .42f, y * .42f, z * .42f + sem) + .34f * (Math.Abs(Rapido.Ruido(x * .95f, y * .95f, z * .95f + sem)) - .3f) + .22f * (Math.Abs(Rapido.Ruido(x * 2.1f, y * 2.1f, z * 2.1f)) - .3f) + .08f * Rapido.Ruido(x * 4.7f, y * 4.7f, z * 4.7f);
        }
    }

    /// <summary>Terra e jardim juntos: é nisso que as formigas de dentro do ninho pisam.</summary>
    sealed class Interior : Superficie
    {
        public readonly Terreno t; public readonly Horta[] hortas = new Horta[14]; readonly sbyte[] qual = new sbyte[Mundo.N];
        public Interior(Terreno t, Mundo m) { this.t = t; for (int i = 0; i < qual.Length; i++) qual[i] = -1; for (int k = 0; k < m.camaras.Count; k++) { Camara c = m.camaras[k]; for (int y = c.cy - c.ry - 3; y <= c.cy + c.ry + 3; y++) for (int x = c.cx - c.rx - 3; x <= c.cx + c.rx + 3; x++) if (x >= 0 && y >= 0 && x < Mundo.L && y < Mundo.A) qual[y * Mundo.L + x] = (sbyte)k; } }
        public Horta Em(float x, float y) { int cx = (int)(x * .5f + 240), cy = (int)(60 - y * .5f); if (cx < 0 || cy < 0 || cx >= Mundo.L || cy >= Mundo.A) return null; int k = qual[cy * Mundo.L + cx]; return k < 0 ? null : hortas[k]; }
        public int Camara(float x, float y) { int cx = (int)(x * .5f + 240), cy = (int)(60 - y * .5f); return cx < 0 || cy < 0 || cx >= Mundo.L || cy >= Mundo.A ? -1 : qual[cy * Mundo.L + cx]; }
        public override float Base(V3 p) { float d = t.Base(p); Horta h = Em(p.x, p.y); if (h != null && h.nivel > .01f && p.z < 1) d = Math.Min(d, h.Base(p)); return d; }
        public override float D(V3 p) { float d = t.D(p); Horta h = Em(p.x, p.y); if (h != null && h.nivel > .01f && p.z < 1) d = Math.Min(d, h.D(p)); return d; }
    }
}

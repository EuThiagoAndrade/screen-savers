// Matemática 3D, ruído e a transformação de volumes (campos de distância) em malhas.
// Unidade do mundo: milímetro. X para a direita, Y para cima, Z na direção de quem olha.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    struct V3
    {
        public float x, y, z;
        public V3(double a, double b, double c) { x = (float)a; y = (float)b; z = (float)c; }
        public static V3 operator +(V3 a, V3 b) { return new V3(a.x + b.x, a.y + b.y, a.z + b.z); }
        public static V3 operator -(V3 a, V3 b) { return new V3(a.x - b.x, a.y - b.y, a.z - b.z); }
        public static V3 operator -(V3 a) { return new V3(-a.x, -a.y, -a.z); }
        public static V3 operator *(V3 a, float k) { return new V3(a.x * k, a.y * k, a.z * k); }
        public static V3 operator *(float k, V3 a) { return new V3(a.x * k, a.y * k, a.z * k); }
        public static float Ponto(V3 a, V3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
        public static V3 Cruz(V3 a, V3 b) { return new V3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); }
        public float Tam { get { return (float)Math.Sqrt(x * x + y * y + z * z); } }
        public V3 N { get { float t = Tam; return t < 1e-9f ? new V3(0, 1, 0) : new V3(x / t, y / t, z / t); } }
        public static V3 Mix(V3 a, V3 b, float t) { return new V3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t); }
        public V3 EspelhoZ { get { return new V3(x, y, -z); } }
    }

    /// <summary>Posição e orientação: três eixos e uma origem.</summary>
    struct Pose
    {
        public V3 X, Y, Z, O;
        public Pose(V3 x, V3 y, V3 z, V3 o) { X = x; Y = y; Z = z; O = o; }
        public static readonly Pose Zero = new Pose(new V3(1, 0, 0), new V3(0, 1, 0), new V3(0, 0, 1), new V3(0, 0, 0));
        public V3 P(V3 p) { return O + X * p.x + Y * p.y + Z * p.z; }
        public V3 D(V3 p) { return X * p.x + Y * p.y + Z * p.z; }
        public V3 Dentro(V3 p) { V3 d = p - O; return new V3(V3.Ponto(d, X), V3.Ponto(d, Y), V3.Ponto(d, Z)); }
        public static Pose operator *(Pose a, Pose b) { return new Pose(a.D(b.X), a.D(b.Y), a.D(b.Z), a.P(b.O)); }
        public Pose Escala(float k) { return new Pose(X * k, Y * k, Z * k, O); }
        public Pose Escala(float a, float b, float c) { return new Pose(X * a, Y * b, Z * c, O); }
        public static Pose Em(V3 o) { Pose p = Zero; p.O = o; return p; }
        public static Pose GiraX(double a) { float c = (float)Math.Cos(a), s = (float)Math.Sin(a); return new Pose(new V3(1, 0, 0), new V3(0, c, s), new V3(0, -s, c), new V3(0, 0, 0)); }
        public static Pose GiraY(double a) { float c = (float)Math.Cos(a), s = (float)Math.Sin(a); return new Pose(new V3(c, 0, -s), new V3(0, 1, 0), new V3(s, 0, c), new V3(0, 0, 0)); }
        public static Pose GiraZ(double a) { float c = (float)Math.Cos(a), s = (float)Math.Sin(a); return new Pose(new V3(c, s, 0), new V3(-s, c, 0), new V3(0, 0, 1), new V3(0, 0, 0)); }
        /// <summary>Eixo X de a até b, com Y o mais perto possível de cima.</summary>
        public static Pose Osso(V3 a, V3 b, V3 cima) { V3 x = (b - a).N, z = V3.Cruz(x, cima).N; return new Pose(x, V3.Cruz(z, x), z, a); }
    }

    static class R
    {
        public static float Cl(float v, float a, float b) { return v < a ? a : (v > b ? b : v); }
        public static float L(float a, float b, float t) { return a + (b - a) * t; }
        public static float S(float a, float b, float v) { float t = Cl((v - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }
        static uint H(int x, int y, int z) { uint h = (uint)(x * 374761393) ^ (uint)(y * 668265263) ^ (uint)(z * 1440662683); h = (h ^ (h >> 13)) * 1274126177u; h = (h ^ (h >> 15)) * 2246822519u; return h ^ (h >> 16); }
        public static float Acaso(int x, int y, int z) { return (H(x, y, z) & 0xFFFFFF) / 16777216f; }
        /// <summary>Ruído suave de -1 a 1.</summary>
        public static float Ruido(float x, float y, float z)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y), iz = (int)Math.Floor(z); float u = x - ix, v = y - iy, w = z - iz; u = u * u * u * (u * (u * 6 - 15) + 10); v = v * v * v * (v * (v * 6 - 15) + 10); w = w * w * w * (w * (w * 6 - 15) + 10);
            float a = L(L(Acaso(ix, iy, iz), Acaso(ix + 1, iy, iz), u), L(Acaso(ix, iy + 1, iz), Acaso(ix + 1, iy + 1, iz), u), v), b = L(L(Acaso(ix, iy, iz + 1), Acaso(ix + 1, iy, iz + 1), u), L(Acaso(ix, iy + 1, iz + 1), Acaso(ix + 1, iy + 1, iz + 1), u), v); return L(a, b, w) * 2 - 1;
        }
        public static float Fbm(V3 p, float escala, int n) { float s = 0, a = 1, t = 0; for (int i = 0; i < n; i++) { s += Ruido(p.x * escala + i * 17.3f, p.y * escala - i * 9.1f, p.z * escala + i * 5.7f) * a; t += a; a *= .5f; escala *= 2.07f; } return s / t; }
        // ---- volumes
        public static float Une(float a, float b, float k) { float h = Math.Max(k - Math.Abs(a - b), 0) / k; return Math.Min(a, b) - h * h * k * .25f; }
        public static float Tira(float a, float b, float k) { return -Une(-a, b, k); }
        public static float Elipse(V3 p, V3 c, V3 r) { p = p - c; float k0 = new V3(p.x / r.x, p.y / r.y, p.z / r.z).Tam, k1 = new V3(p.x / (r.x * r.x), p.y / (r.y * r.y), p.z / (r.z * r.z)).Tam; return k1 < 1e-6f ? -Math.Min(r.x, Math.Min(r.y, r.z)) : k0 * (k0 - 1) / k1; }
        public static float Haste(V3 p, V3 a, V3 b, float ra, float rb) { V3 pa = p - a, ba = b - a; float h = Cl(V3.Ponto(pa, ba) / V3.Ponto(ba, ba), 0, 1); return (pa - ba * h).Tam - L(ra, rb, h); }
    }

    /// <summary>Vértices prontos para a placa: posição, normal, cor com brilho, e quatro extras (sombra de canto, tipo de material e coordenadas).</summary>
    sealed class Malha
    {
        public const int Passo = 56, Campos = 14; public readonly List<float> v = new List<float>(); public readonly List<int> i = new List<int>(); public int iniPelo = -1;
        public int NumV { get { return v.Count / Campos; } }
        public int Vert(V3 p, V3 n, V3 cor, float brilho, float canto, int tipo, float u, float w) { int k = NumV; v.Add(p.x); v.Add(p.y); v.Add(p.z); v.Add(n.x); v.Add(n.y); v.Add(n.z); v.Add(cor.x); v.Add(cor.y); v.Add(cor.z); v.Add(brilho); v.Add(canto); v.Add(tipo); v.Add(u); v.Add(w); return k; }
        public void Tri(int a, int b, int c) { i.Add(a); i.Add(b); i.Add(c); }
        public V3 P(int k) { return new V3(v[k * Campos], v[k * Campos + 1], v[k * Campos + 2]); }
        public V3 N(int k) { return new V3(v[k * Campos + 3], v[k * Campos + 4], v[k * Campos + 5]); }
        public Malha Espelho() { Malha m = new Malha { iniPelo = iniPelo }; m.v.AddRange(v); for (int k = 0; k < NumV; k++) { m.v[k * Campos + 2] *= -1; m.v[k * Campos + 5] *= -1; } for (int k = 0; k < i.Count; k += 3) { m.i.Add(i[k]); m.i.Add(i[k + 2]); m.i.Add(i[k + 1]); } return m; }

        public delegate float Campo(V3 p); public delegate void Pintura(V3 p, V3 n, out V3 cor, out float brilho, out int tipo);
        public static V3 Inclinacao(Campo f, V3 p, float e) { return new V3(f(new V3(p.x + e, p.y, p.z)) - f(new V3(p.x - e, p.y, p.z)), f(new V3(p.x, p.y + e, p.z)) - f(new V3(p.x, p.y - e, p.z)), f(new V3(p.x, p.y, p.z + e)) - f(new V3(p.x, p.y, p.z - e))).N; }

        /// <summary>Extrai a superfície do volume por redes de superfície: um vértice por célula cortada, puxado para o zero do campo.</summary>
        public static Malha Extrair(Campo f, V3 min, V3 max, float h, Pintura pinta, float raioCanto)
        {
            int nx = (int)Math.Ceiling((max.x - min.x) / h) + 1, ny = (int)Math.Ceiling((max.y - min.y) / h) + 1, nz = (int)Math.Ceiling((max.z - min.z) / h) + 1; float[] g = new float[nx * ny * nz];
            Parallel.For(0, nz, z => { for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++) g[(z * ny + y) * nx + x] = f(new V3(min.x + x * h, min.y + y * h, min.z + z * h)); });
            int[] id = new int[g.Length]; List<int> cel = new List<int>(); List<V3> pos = new List<V3>();
            for (int z = 0; z < nz - 1; z++) for (int y = 0; y < ny - 1; y++) for (int x = 0; x < nx - 1; x++)
                    {
                        int b = (z * ny + y) * nx + x; id[b] = -1; int m = 0; for (int k = 0; k < 8; k++) if (g[b + (k & 1) + ((k >> 1) & 1) * nx + ((k >> 2) & 1) * nx * ny] < 0) m |= 1 << k; if (m == 0 || m == 255) continue;
                        float sx = 0, sy = 0, sz = 0; int n = 0;
                        for (int k = 0; k < 8; k++) for (int e = 0; e < 3; e++)
                            {
                                if (((k >> e) & 1) != 0) continue; int q = k | (1 << e); bool da = ((m >> k) & 1) != 0, db = ((m >> q) & 1) != 0; if (da == db) continue;
                                float va = g[b + (k & 1) + ((k >> 1) & 1) * nx + ((k >> 2) & 1) * nx * ny], vb = g[b + (q & 1) + ((q >> 1) & 1) * nx + ((q >> 2) & 1) * nx * ny], t = va / (va - vb); sx += (k & 1) + (e == 0 ? t : 0); sy += ((k >> 1) & 1) + (e == 1 ? t : 0); sz += ((k >> 2) & 1) + (e == 2 ? t : 0); n++;
                            }
                        id[b] = pos.Count; cel.Add(b); pos.Add(new V3(min.x + (x + sx / n) * h, min.y + (y + sy / n) * h, min.z + (z + sz / n) * h));
                    }
            Malha r = new Malha(); float[] dados = new float[pos.Count * Campos];
            Parallel.For(0, pos.Count, k =>
            {
                V3 p = pos[k]; V3 n = Inclinacao(f, p, h * .5f); for (int volta = 0; volta < 2; volta++) p = p - n * R.Cl(f(p), -h, h); n = Inclinacao(f, p, h * .45f);
                float canto = 1; if (raioCanto > 0) { float soma = 0, peso = 0, d = raioCanto; for (int a = 0; a < 4; a++) { float w = 1f / (1 + a); soma += w * R.Cl(f(p + n * d) / d, 0, 1); peso += w; d *= 2; } canto = soma / peso; }
                V3 cor; float br; int tipo; pinta(p, n, out cor, out br, out tipo); int o = k * Campos; dados[o] = p.x; dados[o + 1] = p.y; dados[o + 2] = p.z; dados[o + 3] = n.x; dados[o + 4] = n.y; dados[o + 5] = n.z; dados[o + 6] = cor.x; dados[o + 7] = cor.y; dados[o + 8] = cor.z; dados[o + 9] = br; dados[o + 10] = canto; dados[o + 11] = tipo; dados[o + 12] = p.x; dados[o + 13] = p.y;
            });
            r.v.AddRange(dados); int[] pulo = { 1, nx, nx * ny };
            for (int z = 0; z < nz - 1; z++) for (int y = 0; y < ny - 1; y++) for (int x = 0; x < nx - 1; x++)
                    {
                        int b = (z * ny + y) * nx + x; bool d0 = g[b] < 0;
                        for (int e = 0; e < 3; e++)
                        {
                            bool d1 = g[b + pulo[e]] < 0; if (d0 == d1) continue; int u = (e + 1) % 3, w = (e + 2) % 3; if ((u == 0 || w == 0) && x == 0 || (u == 1 || w == 1) && y == 0 || (u == 2 || w == 2) && z == 0) continue;
                            int a0 = id[b], a1 = id[b - pulo[u]], a2 = id[b - pulo[u] - pulo[w]], a3 = id[b - pulo[w]]; if (a0 < 0 || a1 < 0 || a2 < 0 || a3 < 0) continue;
                            if (d0) { r.Tri(a0, a1, a2); r.Tri(a0, a2, a3); } else { r.Tri(a0, a2, a1); r.Tri(a0, a3, a2); }
                        }
                    }
            return r;
        }

        public delegate bool Onde(V3 p, V3 n, out V3 dir, out float comp);
        /// <summary>Semeia pelos finos e curvos na superfície. Ficam no fim da malha, para poderem ser pulados de longe.</summary>
        public void Pelos(int quantos, float raio, V3 cor, int semente, Onde onde)
        {
            if (iniPelo < 0) iniPelo = i.Count; Random rnd = new Random(semente); int nt = iniPelo / 3; double[] acum = new double[nt]; double total = 0;
            for (int t = 0; t < nt; t++) { V3 a = P(i[t * 3]), b = P(i[t * 3 + 1]), c = P(i[t * 3 + 2]); total += V3.Cruz(b - a, c - a).Tam; acum[t] = total; }
            for (int k = 0, tenta = 0; k < quantos && tenta < quantos * 12; tenta++)
            {
                int t = Array.BinarySearch(acum, rnd.NextDouble() * total); if (t < 0) t = ~t; if (t >= nt) continue; float u = (float)rnd.NextDouble(), w = (float)rnd.NextDouble(); if (u + w > 1) { u = 1 - u; w = 1 - w; }
                int ia = i[t * 3], ib = i[t * 3 + 1], ic = i[t * 3 + 2]; V3 p = P(ia) + (P(ib) - P(ia)) * u + (P(ic) - P(ia)) * w, n = (N(ia) * (1 - u - w) + N(ib) * u + N(ic) * w).N, dir; float comp; if (!onde(p, n, out dir, out comp)) continue; k++;
                comp *= .7f + .6f * (float)rnd.NextDouble(); dir = (dir + new V3(rnd.NextDouble() - .5, rnd.NextDouble() - .5, rnd.NextDouble() - .5) * .35f).N; V3 lado = V3.Cruz(dir, new V3(.31, .77, .55)).N, outro = V3.Cruz(dir, lado), dobra = V3.Cruz(V3.Cruz(dir, n), dir) * (-comp * .16f); int[] an = new int[3], me = new int[3];
                V3 c0 = cor * (.75f + .5f * (float)rnd.NextDouble()); for (int q = 0; q < 3; q++) { double g = q * 2.0944; V3 e = lado * (float)Math.Cos(g) + outro * (float)Math.Sin(g); an[q] = Vert(p - n * .02f + e * raio, e, c0, .4f, 1, 1, 0, raio); me[q] = Vert(p + dir * (comp * .55f) + e * (raio * .62f) + dobra * .3f, e, c0, .4f, 1, 1, .5f, raio * .62f); }
                int ponta = Vert(p + dir * comp + dobra, dir, c0, .4f, 1, 1, 1, raio * .3f); for (int q = 0; q < 3; q++) { int s = (q + 1) % 3; Tri(an[q], an[s], me[q]); Tri(an[s], me[s], me[q]); Tri(me[q], me[s], ponta); }
            }
        }
    }
}

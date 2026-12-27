// Peças de cenário: terra, pedras, torrões, raízes, capim, folhas cortadas, palha e orvalho. Tudo por fórmula.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    static class Malhas
    {
        /// <summary>Chão visto de cima em grade, com o relevo do campo. O passo em Z cresce com a distância.</summary>
        public static Malha Grade(Superficie s, float x0, float x1, float z0, float z1, float h, int camada, float tile, float cresce)
        {
            List<float> zs = new List<float>(); float zz = z1; while (zz > z0) { zs.Add(zz); zz -= h * (1 + cresce * Math.Max(0, -zz)); } zs.Add(z0); int nx = (int)((x1 - x0) / h) + 1, nz = zs.Count; V3[] p = new V3[nx * nz], n = new V3[nx * nz]; float[] c = new float[nx * nz];
            Parallel.For(0, nz, j =>
            {
                for (int i = 0; i < nx; i++)
                {
                    float abre = 1 + Math.Max(0, -zs[j]) * .006f; V3 q = new V3((x0 + i * h) * abre, 0, zs[j]); for (int k = 0; k < 3; k++) q.y -= s.D(q); int m = j * nx + i; p[m] = q; n[m] = s.Normal(q, h * .5f); float soma = 0, d = .5f; for (int k = 0; k < 4; k++) { soma += R.Cl(s.D(q + n[m] * d) / d, 0, 1); d *= 2; } c[m] = soma / 4;
                }
            });
            Malha r = new Malha(); for (int k = 0; k < p.Length; k++) r.Vert(p[k], n[k], new V3(1, 1, 1), 0, c[k], 3, camada, tile); for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++) { int a = j * nx + i; r.Tri(a, a + 1, a + nx); r.Tri(a + 1, a + nx + 1, a + nx); } return r;
        }
        public static void Juntar(Malha a, Malha b) { int k = a.NumV; a.v.AddRange(b.v); foreach (int x in b.i) a.i.Add(x + k); }
        /// <summary>Pedra ou torrão de raio 1. Torrão é mais quebrado e áspero.</summary>
        public static Malha Pedra(int semente, bool torrao, float h)
        {
            Random r = new Random(semente); V3 raio = new V3(.82 + .3 * r.NextDouble(), .62 + .3 * r.NextDouble(), .72 + .3 * r.NextDouble()); float o = semente * 7.7f; V3[] corte = new V3[7]; float[] dist = new float[7]; for (int i = 0; i < 7; i++) { corte[i] = new V3(r.NextDouble() * 2 - 1, r.NextDouble() * 2 - 1, r.NextDouble() * 2 - 1).N; dist[i] = .40f + .26f * (float)r.NextDouble(); }
            Malha.Campo f = delegate(V3 p)
            {
                float d = R.Elipse(p, new V3(0, 0, 0), raio); V3 q = new V3(p.x + o, p.y, p.z); if (torrao) return d + .34f * R.Fbm(q, 1.5f, 3) + .07f * Math.Abs(R.Ruido(q.x * 3.6f, q.y * 3.6f, q.z * 3.6f)) + .05f * R.Ruido(q.x * 9, q.y * 9, q.z * 9);
                for (int i = 0; i < 7; i++) d = -R.Une(-d, -(V3.Ponto(p, corte[i]) - dist[i]), .07f); return d + .10f * R.Fbm(q, 1.6f, 3);
            };
            return Malha.Extrair(f, new V3(-1.4, -1.4, -1.4), new V3(1.4, 1.4, 1.4), h, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { c = new V3(1, 1, 1); b = torrao ? 0 : .32f; t = 4; }, torrao ? .08f : 0);
        }
        public static Modelo.Curva Linha(List<V3> p) { return delegate(float t) { float u = R.Cl(t, 0, 1) * (p.Count - 1); int i = Math.Min((int)u, p.Count - 2); u -= i; V3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Count - 1, i + 2)]; return (b * 2 + (c - a) * u + (a * 2 - b * 5 + c * 4 - d) * (u * u) + (b * 3 - a - c * 3 + d) * (u * u * u)) * .5f; }; }
        /// <summary>Raiz fina que sai da terra e rasteja pela superfície.</summary>
        public static void Raiz(Malha m, Superficie s, V3 p, V3 dir, V3 n, float raio, float comp, Random r, int nivel)
        {
            List<V3> l = new List<V3>(); int passos = Math.Max(5, (int)(comp / 1.1f)); V3 d = dir.N, q = p - n * (raio * 3); float solta = .4f + 1.1f * (float)r.NextDouble(); V3 vira = new V3(0, 0, 0);
            for (int i = 0; i <= passos; i++) { l.Add(q); if (i == 0) q = p + n * raio; vira = vira * .72f + new V3(r.NextDouble() - .5, r.NextDouble() - .62, r.NextDouble() - .5) * .75f; d = (d + vira * .55f).N; q = q + d * (comp / passos); float dist = s.D(q); V3 nn = s.Normal(q, .3f); float alvo = raio * .7f + solta * (float)Math.Sin(Math.PI * i / passos * .9f); q = q + nn * R.Cl((alvo - dist) * .6f, -.6f, .8f); }
            V3 cor = V3.Mix(new V3(.50, .30, .15), new V3(.24, .115, .06), (float)r.NextDouble()); float irr = (float)r.NextDouble() * 50; Juntar(m, Modelo.Tubo(Linha(l), delegate(float t) { return raio * (1 - .82f * t) * (1 + .16f * R.Ruido(t * comp * 1.4f, irr, 0)); }, delegate(float t) { return cor * (1 - .25f * t); }, passos * 5, 8, 7, .3f));
            if (nivel > 0) for (int k = 0, nk = r.Next(1, 4); k < nk; k++) { V3 o = l[r.Next(1, l.Count - 1)]; Raiz(m, s, o, (d + new V3(r.NextDouble() - .5, r.NextDouble() - .7, r.NextDouble() - .3) * 2.2f).N, s.Normal(o, .3f), raio * .42f, comp * (.18f + .25f * (float)r.NextDouble()), r, nivel - 1); }
        }

        // -------------------------------------------------------------------- capim
        public static V3 PontoCapim(int k, float t, out V3 dir) { Random r = new Random(700 + k); float dobra = .35f + 1.7f * (float)r.NextDouble() * (float)r.NextDouble() + .1f, tor = (float)r.NextDouble() * .5f - .25f; V3 p = new V3(0, 0, 0); dir = new V3(0, 1, 0); int n = 40; for (int i = 0; i < n * t; i++) { float u = i / (float)n; double a = .10 + dobra * 1.45 * Math.Pow(u, 1.7); dir = new V3(Math.Sin(a), Math.Cos(a), tor * u); p = p + dir * (1f / n); } return p; }
        /// <summary>Lâmina de comprimento 1, com quilha no meio e ponta fina.</summary>
        public static Malha Capim(int k, bool leve = false)
        {
            Malha m = new Malha(); int N = leve ? 9 : 26, L = leve ? 2 : 4; Random r = new Random(k); float larg = .0085f + .0085f * (float)r.NextDouble(); V3 baseCor = new V3(.115, .120, .050), meio = new V3(.060, .098, .030), ponta = new V3(.090, .105, .040); bool seca = k % 7 == 6; if (seca) { baseCor = new V3(.20, .15, .07); meio = new V3(.24, .17, .075); ponta = new V3(.20, .13, .055); }
            for (int i = 0; i <= N; i++) { float t = i / (float)N; V3 d; V3 p = PontoCapim(k, t, out d); V3 lado = V3.Cruz(d, new V3(1, .2, 0)).N; lado = (lado + new V3(.35 * Math.Sin(t * 2.2 + k), 0, 0)).N; V3 n = V3.Cruz(lado, d).N; float w = larg * (.45f + .55f * R.S(0, .25f, t)) * (1 - (float)Math.Pow(t, 2.6)) + .0006f; V3 cor = V3.Mix(V3.Mix(baseCor, meio, R.S(0, .3f, t)), ponta, R.S(.6f, 1, t)); for (int j = 0; j <= L; j++) { float u = j / (float)L * 2 - 1; V3 q = p + lado * (u * w) + n * (Math.Abs(u) * w * .38f); m.Vert(q, (n - lado * (Math.Sign(u) * .42f * Math.Min(1, Math.Abs(u) * 3))).N, cor, .55f, R.S(0, .35f, t) * .75f + .25f, 6, t, u * .5f + .5f); } }
            for (int i = 0; i < N; i++) for (int j = 0; j < L; j++) { int a = i * (L + 1) + j; m.Tri(a, a + 1, a + L + 1); m.Tri(a + 1, a + L + 2, a + L + 1); } return m;
        }
        public static Malha Espiga(int k, bool leve = false)
        {
            Malha m = new Malha(); V3 d; Malhas.Juntar(m, Modelo.Tubo(delegate(float t) { V3 e; return PontoCapim(k, t, out e); }, delegate(float t) { return .0055f * (1 - .5f * t); }, delegate(float t) { return V3.Mix(new V3(.10, .12, .035), new V3(.20, .16, .07), R.S(.7f, .85f, t)); }, leve ? 10 : 30, leve ? 3 : 7, 6, .4f)); Random r = new Random(k); int pula = leve ? 3 : 1;
            for (int i = 0; i < 110; i += pula) { float t = .76f + .235f * (i + .8f * (float)r.NextDouble()) / 110f; V3 p = PontoCapim(k, t, out d); double a = i * 2.4 + 2.2 * r.NextDouble(); V3 l = V3.Cruz(d, new V3(1, .3, .2)).N, o = V3.Cruz(d, l), g = (d * 1.5f + l * (float)Math.Cos(a) + o * (float)Math.Sin(a)).N; float c = (.022f + .012f * (float)r.NextDouble()) * (1.1f - .6f * i / 110f); Juntar(m, Modelo.Tubo(delegate(float u) { return p + g * (c * u); }, delegate(float u) { return (leve ? .0072f : .0042f) * (float)Math.Sin(Math.PI * (.12 + .86 * u)); }, delegate(float u) { return new V3(.22, .17, .085); }, leve ? 2 : 5, leve ? 3 : 5, 6, .3f)); } return m;
        }

        // -------------------------------------------------------------------- pedaço de folha
        /// <summary>Contorno do pedaço cortado. A origem é o canto que as mandíbulas prendem; X aponta para trás da formiga e Y para cima.
        /// A borda de baixo sobe para trás, por cima da cabeça, e o resto é o arco que a operária corta girando em torno da pata.</summary>
        public sealed class Recorte
        {
            readonly double[] ox, oy, or; public readonly double cx, cy, giro; readonly double curva, onda, z0; readonly int k; const double Entra = .026;
            public Recorte(int k)
            {
                this.k = k; giro = k * 1.3; Random r = new Random(90 + k); double g = Math.PI / 180, baixo = (45 + 8 * r.NextDouble()) * g, frente = (132 + 12 * r.NextDouble()) * g, rb = 1.25 + .9 * r.NextDouble(), rf = .62 + .08 * r.NextDouble(), rt = .53 + .05 * r.NextDouble(), at = (70 + 10 * r.NextDouble()) * g; curva = .10 + .10 * r.NextDouble(); onda = r.NextDouble() * 6;
                ox = new[] { Math.Cos(baixo + Math.PI / 2) * rb, Math.Cos(frente - Math.PI / 2) * rf, Math.Cos(at) * .50 }; oy = new[] { Math.Sin(baixo + Math.PI / 2) * rb, Math.Sin(frente - Math.PI / 2) * rf, Math.Sin(at) * .50 }; or = new[] { rb, rf, rt }; cx = Math.Cos(78 * g) * .42; cy = Math.Sin(78 * g) * .42; z0 = Curva(-cx, -cy);
            }
            double Curva(double x, double y) { return curva * (x * x * 1.6 - y * y * .7 + .25 * x * y) + .014 * Math.Sin(x * 9 + onda) * Math.Cos(y * 8); }
            public double Borda(double a) { double b = 9, x = Math.Cos(a), y = Math.Sin(a); for (int i = 0; i < 3; i++) { double px = ox[i] - cx, py = oy[i] - cy, bb = x * px + y * py, cc = px * px + py * py - or[i] * or[i]; b = Math.Min(b, bb + Math.Sqrt(Math.Max(0, bb * bb - cc))); } return b * (1 + .006 * Math.Sin(a * 23 + k) + .004 * Math.Sin(a * 41)); }
            /// <summary>Ponto da folha a partir do centro do recorte.</summary>
            public V3 Em(double x, double y) { return new V3(x + cx - .21 * Entra, y + cy - .98 * Entra, Curva(x, y) - z0); }
            /// <summary>Lado e distância de um ponto em relação à lâmina; falso quando ele está fora do contorno.</summary>
            public bool Lado(V3 p, out float d) { double x = p.x - cx + .21 * Entra, y = p.y - cy + .98 * Entra; d = p.z - (float)(Curva(x, y) - z0); return Math.Sqrt(x * x + y * y) < Borda(Math.Atan2(y, x)); }
        }
        public static Malha Folha(int k, bool leve = false)
        {
            Recorte f = new Recorte(k); int A = leve ? 30 : 180, D = leve ? 3 : 18; Malha m = new Malha(); double c = Math.Cos(f.giro), s = Math.Sin(f.giro);
            for (int j = 0; j <= D; j++) for (int i = 0; i <= A; i++) { double a = i * 2 * Math.PI / A, q = f.Borda(a) * j / D, x = Math.Cos(a) * q, y = Math.Sin(a) * q; V3 p = f.Em(x, y), dx = f.Em(x + .01, y) - p, dy = f.Em(x, y + .01) - p; float fio = R.S(.955f, 1, j / (float)D); m.Vert(p, V3.Cruz(dx, dy).N, V3.Mix(new V3(1, 1, 1), new V3(.75, .55, .35), fio * .7f), .5f, 1, 5, (float)(.50 + (x * c - y * s) * .54), (float)(.50 + (x * s + y * c) * .54)); }
            for (int j = 0; j < D; j++) for (int i = 0; i < A; i++) { int a = j * (A + 1) + i; m.Tri(a, a + A + 1, a + 1); m.Tri(a + 1, a + A + 1, a + A + 2); } return m;
        }
        public static Malha Gota() { Malha m = new Malha(); const int A = 14, B = 9; for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { double b = j * Math.PI / B, a = i * 2 * Math.PI / A; V3 n = new V3(Math.Sin(b) * Math.Cos(a), Math.Cos(b), Math.Sin(b) * Math.Sin(a)); m.Vert(n, n, new V3(.10, .16, .07), 1, 1, 8, 0, 0); } for (int j = 0; j < B; j++) for (int i = 0; i < A; i++) { int a = j * (A + 1) + i; m.Tri(a, a + 1, a + A + 1); m.Tri(a + 1, a + A + 2, a + A + 1); } return m; }
        public static Malha Palha(int k) { Random r = new Random(k); List<V3> l = new List<V3>(); for (int i = 0; i < 6; i++) l.Add(new V3(i / 5.0 - .5, .015 * r.NextDouble(), .05 * (r.NextDouble() - .5))); V3 c = V3.Mix(new V3(.32, .20, .09), new V3(.12, .07, .035), (float)r.NextDouble()); return Modelo.Tubo(Linha(l), delegate(float t) { return .0065f * (1 - .5f * t) + .0015f * R.Ruido(t * 5, k, 0); }, delegate(float t) { return c; }, 24, 7, 7, .3f); }
    }

    /// <summary>Pedras e torrões de um pedaço do mundo, já com posição e cor.</summary>
    sealed class Pedrinhas
    {
        public List<float> d = new List<float>(); public readonly List<byte> qual = new List<byte>(); public int N { get { return qual.Count; } }
        /// <summary>tipo 0 é torrão, 1 é pedra.</summary>
        public void Por(V3 c, V3 n, float raio, int tipo, V3 cor, Random r) { qual.Add((byte)(tipo * 3 + r.Next(3))); V3 x = V3.Cruz(n, new V3(r.NextDouble() - .5, r.NextDouble() - .5, r.NextDouble() - .5)).N; Pose p = new Pose(x, n, V3.Cruz(x, n), c + n * (raio * (-.12f + .42f * (float)r.NextDouble()))).Escala(raio); d.AddRange(new[] { p.X.x, p.X.y, p.X.z, cor.x, p.Y.x, p.Y.y, p.Y.z, cor.y, p.Z.x, p.Z.y, p.Z.z, cor.z, p.O.x, p.O.y, p.O.z, (float)r.NextDouble() * 20 }); }
        float[] v; public float[] Dados { get { Fechar(); return v; } } public void Fechar() { if (v == null) { v = d.ToArray(); d = null; } }
        public static V3 CorTorrao(Random r) { float k = .75f + .5f * (float)r.NextDouble(); return new V3(.95 * k, .92 * k, .90 * k); }
        public static V3 CorPedra(Random r) { double a = r.NextDouble(); float k = .7f + .6f * (float)r.NextDouble(); return (a < .40 ? new V3(.42, .24, .135) : a < .80 ? new V3(.33, .15, .085) : a < .90 ? new V3(.12, .092, .08) : new V3(.47, .37, .27)) * k; }
    }
    /// <summary>As poucas malhas de pedra e torrão que todas as pedrinhas compartilham.</summary>
    sealed class Cascalho
    {
        public readonly Lote[] cisco = new Lote[6], fino = new Lote[6], medio = new Lote[6], grosso = new Lote[6];
        readonly bool eco; public Cascalho(Pintor p) { eco = p.economico; Parallel.For(0, 6, i => { cisco[i] = p.Novo(Malhas.Pedra(20 + i, i < 3, .70f)); cisco[i].sombra = false; fino[i] = p.Novo(Malhas.Pedra(20 + i, i < 3, .40f)); fino[i].sombra = false; medio[i] = p.Novo(Malhas.Pedra(20 + i, i < 3, .19f)); grosso[i] = p.Novo(Malhas.Pedra(20 + i, i < 3, .085f)); grosso[i].magro = medio[i]; medio[i].magro = cisco[i]; }); }
        public void Desenhar(Olhar o, Pedrinhas l, int altura)
        {
            float[] q = l.Dados; for (int i = 0, k = 0; i < l.N; i++, k += 16) { V3 c = new V3(q[k + 12], q[k + 13], q[k + 14]); if (!o.Ve(c.x, c.y, c.z, 2.5f)) continue; float px = (float)Math.Sqrt(q[k] * q[k] + q[k + 1] * q[k + 1] + q[k + 2] * q[k + 2]) * o.Pontos(c, altura); if (eco) px *= .6f; if (px < .8f) continue; (px > 21 ? grosso : px > 6 ? medio : px > 2.4f ? fino : cisco)[l.qual[i]].Por(q, k); }
        }
    }
}

// A plantinha que a colônia corta, a folha gigante caída e o capim do cerrado em volta.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    /// <summary>Uma folha viva: contorno, curvatura e as mordidas em arco que as cortadeiras vão deixando na borda.</summary>
    sealed class FolhaViva
    {
        public const int N = 84, Q = 5; public readonly float larg, arco, vinco, onda, ondaF; public readonly int semente;
        public FolhaViva(int semente) { this.semente = semente; Random r = new Random(semente * 7 + 3); larg = .235f + .07f * (float)r.NextDouble(); arco = .10f + .16f * (float)r.NextDouble(); vinco = .10f + .14f * (float)r.NextDouble(); onda = .010f + .016f * (float)r.NextDouble(); ondaF = (float)r.NextDouble() * 6; }
        /// <summary>Meia largura natural em cada altura da folha, de 0 no pecíolo a 1 na ponta.</summary>
        public float Meia(float x) { if (x <= 0 || x >= 1) return 0; float t = (float)Math.Pow(x, .62); return larg * (float)Math.Pow(Math.Sin(Math.PI * Math.Min(1, t * (1.0 - .06 * t) + .02)), .82) * (1 + .018f * (float)Math.Sin(x * 46 + ondaF)) * (1 - .25f * R.S(.8f, 1, x)); }
        public V3 Em(float x, float y) { float v = Math.Abs(y); return new V3(x, -arco * x * x * 1.7f + arco * .55f * x + vinco * v - .30f * v * v / Math.Max(.05f, larg) * vinco * 2 + onda * (float)Math.Sin(x * 17 + ondaF) * v / larg * Math.Sign(y), y); }
        /// <summary>O que sobra de cada lado depois das mordidas. nivel 1 é a folha inteira.</summary>
        public void Bordas(float nivel, float[] e, float[] d)
        {
            for (int i = 0; i <= N; i++) { float m = Meia(i / (float)N); e[i] = m; d[i] = m; } int n = (int)Math.Round((1 - nivel) * 20); Random r = new Random(semente * 31 + 7); int lado = r.Next(2); float onde = .97f;
            for (int k = 0; k < n; k++)
            {   // cada corte tira um arco da borda; a operária seguinte continua ao lado do corte anterior
                float[] b = lado == 0 ? e : d; float x0 = onde + .03f * (float)(r.NextDouble() - .5), ra = .105f + .05f * (float)r.NextDouble(); int c = Math.Max(0, Math.Min(N, (int)(x0 * N))); float y0 = b[c] + ra * .22f; for (int i = 0; i <= N; i++) { float dx = i / (float)N - x0; if (Math.Abs(dx) >= ra) continue; float corta = y0 - (float)Math.Sqrt(ra * ra - dx * dx) * (1 + .03f * (float)Math.Sin(i * 1.7)); if (corta < b[i]) b[i] = Math.Max(.006f, corta); }
                onde -= ra * 1.45f; if (onde < .10f) { onde = .97f - .06f * (float)r.NextDouble(); lado = 1 - lado; } if (k % 5 == 4) lado = 1 - lado;
            }
        }
        public Malha Fazer(float nivel)
        {
            float[] e = new float[N + 1], d = new float[N + 1]; Bordas(nivel, e, d); Malha m = new Malha(); V3 cor = new V3(.062, .118, .026); for (int i = 0; i <= N; i++) { float x = i / (float)N, meia = Math.Max(.01f, Meia(x)); for (int j = -Q; j <= Q; j++) { float y = (j < 0 ? e[i] : d[i]) * j / Q; V3 p = Em(x, y), a = Em(x + .01f, y) - p, b = Em(x, y + .01f) - p; bool corte = Math.Abs(j) == Q && (j < 0 ? e[i] : d[i]) < Meia(x) * .97f; m.Vert(p, V3.Cruz(b, a).N, corte ? new V3(.10, .10, .035) : cor, .6f, 1, 16, x, R.Cl(y / meia, -1, 1)); } }
            int L = 2 * Q + 1; for (int i = 0; i < N; i++) for (int j = 0; j < L - 1; j++) { int a = i * L + j; m.Tri(a, a + 1, a + L); m.Tri(a + 1, a + L + 1, a + L); } return m;
        }
    }

    /// <summary>A plantinha: caule, ramos e catorze folhas, com o caminho que cada operária sobe até a dela.</summary>
    sealed class Planta
    {
        readonly Pintor p; public readonly V3 pe; readonly List<V3> tronco = new List<V3>(); public readonly Pose[] folha = new Pose[14]; public readonly float[] tam = new float[14], altura = new float[14]; readonly V3[] no = new V3[14]; readonly FolhaViva[] forma = new FolhaViva[14]; readonly Lote[] malha = new Lote[14]; readonly int[] feito = new int[14]; readonly Lote caule; const float Alto = 104;
        Modelo.Curva linha; static float Raio(float t) { return 1.9f * (1 - .62f * t); }
        public Planta(Pintor p, V3 pe, long semente)
        {
            this.p = p; this.pe = pe; Random r = new Random((int)(semente % 9973) + 5); V3 q = new V3(0, -4, 0); for (int i = 0; i <= 9; i++) { tronco.Add(q); q = q + new V3((r.NextDouble() - .5) * 4.6, Alto / 8.6, (r.NextDouble() - .5) * 3.2); } linha = Malhas.Linha(tronco); Malha m = Modelo.Tubo(linha, delegate(float t) { return Raio(t) * (1 + .05f * (float)Math.Sin(t * 90)); }, delegate(float t) { return V3.Mix(new V3(.13, .085, .045), new V3(.085, .125, .030), R.S(.15f, .65f, t)); }, 90, 12, 7, .3f);
            for (int i = 0; i < 14; i++)
            {
                float t = .24f + .755f * i / 13f; altura[i] = t; no[i] = linha(t); double a = i * 2.39996 + r.NextDouble() * .5; tam[i] = (25 + 15 * (float)r.NextDouble()) * (1.12f - .42f * t); V3 fora = new V3(Math.Cos(a), 0, Math.Sin(a) * .8).N; float sobe = .20f + .75f * t; V3 dir = (fora + new V3(0, sobe, 0)).N; float pc = 5 + 3 * (float)r.NextDouble(); V3 n0 = no[i], n1 = n0 + dir * pc; int ii = i; Malhas.Juntar(m, Modelo.Tubo(delegate(float u) { return V3.Mix(n0, n1, u) - new V3(0, .5 * Math.Sin(u * 3.14), 0); }, delegate(float u) { return .62f - .22f * u; }, delegate(float u) { return new V3(.10, .125, .035); }, 12, 8, 7, .3f));
                V3 x = (fora * 1.0f + new V3(0, sobe * .55f, 0)).N, z = V3.Cruz(x, new V3(0, 1, 0)).N, y = V3.Cruz(z, x); folha[i] = (new Pose(x, y, z, n1) * Pose.GiraX((r.NextDouble() - .5) * .7)).Escala(tam[i]); forma[i] = new FolhaViva(i + (int)(semente % 97)); feito[i] = -1;
            }
            caule = p.Novo(m);
        }
        /// <summary>Balanço leve, o mesmo para a folha e para quem anda nela.</summary>
        Pose Agora(int i, float tempo, float vento) { double a = .030 * vento * Math.Sin(tempo * 1.1 + i * 1.9) + .018 * vento * Math.Sin(tempo * 2.7 + i * 3.1); Pose f = folha[i]; f = f * Pose.GiraZ(a); f.O = f.O + pe; return f; }
        public float tempo, vento = 1;
        /// <summary>Nos planos bem fechados, rentes ao chão, a folha quase encostada na lente viraria uma laje escura: ela se encolhe. 1 é a folha inteira.</summary>
        static float Livre(Olhar o, V3 q, float raio)
        {
            float perto = o.zona == 1 ? R.S(4.5f, 6.5f, o.zoom) * R.S(34, 22, o.alvo.y) : 0; if (perto <= 0) return 1; V3 d = o.alvo - o.olho; float t = d.Tam, s = V3.Ponto(q - o.olho, d * (1 / t)) - raio * .5f; return 1 - perto * (1 - R.S(.45f, .70f, s / t));
        }
        public bool Encolhida(Olhar o, int k) { k %= 14; return Livre(o, Agora(k, tempo, vento).P(new V3(.5, 0, 0)), tam[k]) < .97f; }
        public void Desenhar(float[] nivel, Olhar o) { caule.Por(Pose.Em(pe), new V3(1, 1, 1), 1); for (int i = 0; i < 14; i++) { int q = (int)Math.Round(R.Cl(nivel[i], .05f, 1) * 20); if (q != feito[i]) { p.Tirar(malha[i]); malha[i] = p.Novo(forma[i].Fazer(q / 20f)); feito[i] = q; } float v = .85f + .3f * R.Acaso(i, 3, 5); Pose f = Agora(i, tempo, vento); float livre = Livre(o, f.P(new V3(.5, 0, 0)), tam[i]); if (livre < .04f) continue; if (livre < 1) f = f.Escala(livre); malha[i].Por(f, new V3(1.05 * v, v, .95 * v), i * .37f); } }
        public void Soltar() { p.Tirar(caule); for (int i = 0; i < 14; i++) p.Tirar(malha[i]); }
        /// <summary>A altura do chão em volta do pé.</summary>
        public Func<float, float, float> chao;
        const float Curva = 9;   // raio, em mm, da curva com que a operária passa do chão para o caule e do caule para o chão
        /// <summary>O lugar da operária na subida, no corte ou na descida.</summary>
        public void Subida(int k, Tarefa a, float u, int semente, float nivel, out V3 onde, out V3 n, out V3 olha, out float estreito)
        {
            k %= 14; float t1 = altura[k], lt = Alto * t1, lp = 6, borda = .30f + .5f * R.Acaso(semente, k, 1); int lado = (semente >> 2 & 1) * 2 - 1; FolhaViva f = forma[k]; float lf = tam[k] * (borda + .35f), tot = lt + lp + lf; if (a == Tarefa.Descer) u = 1 - u; float s = a == Tarefa.Cortar ? tot : u * tot; float sentido = a == Tarefa.Descer ? -1 : 1; double g = 1.2 + 1.5 * R.Acaso(semente, 5, 9);
            float arco = Curva * 1.5708f, t0 = (Curva + 4) / 108.8f; if (s < lt) { bool noChao = s < arco; float t = noChao ? t0 : t0 + (t1 - t0) * (s - arco) / (lt - arco); V3 c = linha(t), d = (linha(Math.Min(1, t + .02f)) - linha(Math.Max(0, t - .02f))).N, r = new V3(Math.Cos(g + t * 3), 0, Math.Sin(g + t * 3)); r = (r - d * V3.Ponto(r, d)).N; onde = pe + c + r * Raio(t); n = r; olha = d * sentido; estreito = .8f;
                // o pé do caule: em vez de enfiar a cabeça na terra, o corpo faz a curva e já sai andando no chão, com a folha no alto
                if (noChao) { float fi = 1.5708f * (1 - s / arco), co = (float)Math.Cos(fi), se = (float)Math.Sin(fi); onde = onde + r * (Curva * (1 - co)) - d * (Curva * se); if (chao != null) onde.y += (chao(onde.x, onde.z) - onde.y) * se; n = (r * co + d * se).N; olha = (d * co - r * se).N * sentido; estreito = .8f * (1 - se); } return; }
            Pose fo = Agora(k, tempo, vento); if (s < lt + lp) { float v = (s - lt) / lp; V3 c = V3.Mix(pe + no[k], fo.O, v); onde = c + new V3(0, .6, 0); n = fo.Y.N; olha = fo.X.N * sentido; estreito = .8f; return; }
            { float v = (s - lt - lp) / lf, x = borda * Math.Min(1, v * 1.35f), y = 0; float[] e = new float[FolhaViva.N + 1], d2 = new float[FolhaViva.N + 1]; float meia = f.Meia(borda) * R.Cl(nivel, .3f, 1) * .80f; float w = R.S(.55f, 1, v); y = lado * meia * w; V3 q = f.Em(x, y), a1 = f.Em(x + .01f, y) - q, b1 = f.Em(x, y + .01f) - q; onde = fo.P(q); n = fo.D(V3.Cruz(b1, a1)).N; V3 dx = fo.X.N, dy = fo.Z.N * lado; olha = V3.Mix(dx, dy, w).N * sentido; if (a == Tarefa.Cortar) { double gi = -.5 + 1.1 * u; olha = (dy * (float)Math.Cos(gi) + dx * (float)Math.Sin(gi)).N; } estreito = 0; }
        }
    }

    /// <summary>Uma folha enorme caída perto da trilha, que vai sendo consumida pelas duas pontas.</summary>
    static class FolhaCaida
    {
        public const float Meio = 47, Largura = 17;
        public static Malha Fazer(Terreiro t, float x0, float z0, float tem, int semente)
        {
            const int NY = 24, NX = 70; Malha m = new Malha(); float lim = 4 + 43 * tem; for (int j = 0; j <= NY; j++) { float w = j / (float)NY * 2 - 1, y = w * Largura, nat = Meio * (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(w), 1.7))); float e = -nat, d = nat; if (tem < .985f) { float a = y / 6.2f, b = y / 6.2f + .5f; float es = lim - 2.6f * (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow((a - Math.Round(a)) * 2, 2))) + 1.5f * R.Ruido(y * .3f, semente, tem * 9), ds = lim - 2.6f * (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow((b - Math.Round(b)) * 2, 2))) + 1.5f * R.Ruido(y * .3f, semente + 5, tem * 9); e = Math.Max(e, -es); d = Math.Min(d, ds); } if (d < e) d = e = 0; for (int i = 0; i <= NX; i++) { float x = e + (d - e) * i / NX; m.Vert(Em(t, x0, z0, x, y), new V3(0, 1, 0), new V3(.085, .105, .030), .5f, 1, 16, x / Meio * .5f + .5f, w); } }
            int L = NX + 1; for (int j = 0; j <= NY; j++) for (int i = 0; i <= NX; i++) { int a = j * L + i; V3 dx = m.P(j * L + Math.Min(NX, i + 1)) - m.P(j * L + Math.Max(0, i - 1)), dz = m.P(Math.Min(NY, j + 1) * L + i) - m.P(Math.Max(0, j - 1) * L + i), n = V3.Cruz(dz, dx).N; if (n.y < 0) n = -n; m.v[a * Malha.Campos + 3] = n.x; m.v[a * Malha.Campos + 4] = n.y; m.v[a * Malha.Campos + 5] = n.z; if (i < NX && j < NY) { m.Tri(a, a + L, a + 1); m.Tri(a + 1, a + L, a + L + 1); } } return m;
        }
        static V3 Em(Terreiro t, float x0, float z0, float x, float y) { float h = t.Altura(x0 + x, z0 + y); return new V3(x0 + x, h + .8 + 3.4 * Math.Pow(Math.Abs(y) / Largura, 2) + 1.3 * Math.Sin(x * .11 + 1) * Math.Sin(x * .11 + 1) + .5 * Math.Sin(y * .5 + x * .16), z0 + y); }
    }
}

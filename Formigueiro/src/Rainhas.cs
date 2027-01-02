// Quem não é operária: a rainha, as içás e os bitus com asas, a aranha-lobo e a mosca que persegue as cortadeiras.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    sealed partial class Modelo
    {
        public readonly int forma;
        /// <summary>forma 1 é a rainha (e a içá); 2 é o macho, o bitu.</summary>
        public Modelo(int forma, float grao)
        {
            this.forma = forma; this.grao = grao; bool m = forma == 2; soldado = m ? 0 : .42f; float s = soldado; antena = new V3(R.L(1.80f, 2.45f, s), R.L(.40f, .55f, s), R.L(.33f, .42f, s)); mandibula = new V3(R.L(2.12f, 2.92f, s), -.20, R.L(.50f, .70f, s)); olho = new V3(R.L(1.50f, 2.20f, s) - .15, R.L(.10f, .16f, s), R.L(1.045f, 1.36f, s) - .05); pescoco = new V3(m ? 1.72 : 1.88, .22, 0); cintura = new V3(-1.58, -.04, 0);
            quadril[0] = new V3(1.10, -.80, .60); quadril[1] = new V3(.05, -.86, .66); quadril[2] = new V3(-.95, -.74, .62); if (m) { antena = antena * .72f; mandibula = new V3(1.42, -.15, .30); olho = new V3(1.02, .08, .60); }
            if (grao > 0) Parallel.Invoke(delegate { pecas[0] = ToraxAlado(); }, delegate { pecas[1] = m ? CabecaMacho() : CabecaRainha(); }, delegate { Malha a = Mandibula(); if (m) for (int i = 0; i < a.NumV; i++) for (int k = 0; k < 3; k++) a.v[i * Malha.Campos + k] *= .45f; pecas[2] = a; pecas[3] = a.Espelho(); }, delegate { pecas[4] = Cintura(); }, delegate { pecas[5] = GasterGrande(); }, Membros);
        }
        static V3 Bronze(V3 p, V3 n) { float d = R.S(.2f, .95f, n.y) * .35f + .30f * R.Fbm(p, 1.3f, 3) + .10f * R.Fbm(p, 6f, 2); return V3.Mix(new V3(.170, .050, .016), new V3(.050, .0150, .0085), R.Cl(d + .12f, 0, .95f)); }
        float FToraxAlado(V3 q)
        {
            V3 p = M(q); float k = forma == 2 ? .88f : 1; float d = R.Elipse(p, new V3(.36, .48, 0), new V3(1.24, .92, .98 * k)); d = R.Une(d, R.Elipse(p, new V3(1.18, .10, 0), new V3(.62, .60, .70 * k)), .10f); d = R.Une(d, R.Elipse(p, new V3(.15, -.30, 0), new V3(1.22, .58, .72 * k)), .12f); d = R.Une(d, R.Elipse(p, new V3(-.58, .98, 0), new V3(.40, .26, .48)), .07f); d = R.Une(d, R.Elipse(p, new V3(-.82, .10, 0), new V3(.74, .70, .72 * k)), .08f);
            d = R.Une(d, R.Haste(p, new V3(1.45, .18, 0), new V3(2.0, .23, 0), .34f, .17f), .14f); d = R.Une(d, R.Haste(p, new V3(-1.25, -.02, 0), new V3(-1.64, -.03, 0), .32f, .16f), .12f); d = R.Une(d, R.Haste(p, new V3(-1.12, .50, .34), new V3(-1.46, .74, .46), .13f, .012f), .12f);
            for (int i = 0; i < 3; i++) d = R.Une(d, R.Haste(p, new V3(quadril[i].x, -.35, .34), quadril[i], .32f, .17f), .08f); d = R.Une(d, R.Elipse(p, new V3(.05, .62, .92 * k), new V3(.22, .13, .10)), .05f);
            float s1 = Math.Abs(p.x - .92f + .45f * p.y) - .010f, s2 = Math.Abs(p.x + .28f - .10f * p.y) - .012f, s3 = Math.Abs(p.y + .02f) - .008f, s4 = Math.Abs(p.z - .36f - .12f * p.x) - .006f; if (p.y > -.35f) d = R.Tira(d, d > -.08f ? s1 : 1, .06f); if (p.y > .55f) { d = R.Tira(d, d > -.08f ? s2 : 1, .07f); if (p.x > -.1f && p.x < .95f) d = R.Tira(d, d > -.03f ? s4 : 1, .035f); } if (Math.Abs(p.x) < 1) d = R.Tira(d, d > -.05f ? s3 : 1, .04f); return d + .006f * R.Ruido(q.x * 8, q.y * 8, q.z * 8);
        }
        Malha ToraxAlado()
        {
            Malha m = Malha.Extrair(FToraxAlado, new V3(-1.95, -1.25, -1.25), new V3(2.2, 1.6, 1.25), .042f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .5f; c = Bronze(p, n); float l = R.S(.09f, .02f, Math.Abs(Math.Abs(p.z) - .36f - .12f * p.x)) * R.S(.5f, .8f, p.y); c = V3.Mix(c, Escuro, l * .6f); }, .06f);
            m.Pelos(Q(1500), .0042f, PeloCor * 1.15f, 71, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .6f + new V3(-.8, .1, 0)).N; c = .15f + .08f * Math.Max(0, n.y); return p.y > -.9f; }); return m;
        }
        Malha CabecaRainha()
        {
            float s = soldado; Malha m = Malha.Extrair(FCabeca, new V3(-.45, -1.1, -1.55), new V3(3.0, 1.4, 1.55), .040f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t)
            {
                if (R.Elipse(M(p), olho, new V3(.165, .15, .085)) < .012f) { t = 2; b = .9f; c = new V3(.012, .012, .014); return; } foreach (V3 o in Ocelos) if ((M(p) - o).Tam < .085f) { t = 2; b = .9f; c = new V3(.06, .035, .02); return; } t = 0; b = .5f; c = V3.Mix(Bronze(p, n), Escuro, R.S(1.9f, 2.6f, p.x) * .6f);
            }, .05f); m.Pelos(Q(760), .0044f, PeloCor * 1.1f, 72, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .7f + new V3(-.4, .1, 0)).N; c = .13f + .06f * Math.Max(0, n.y); if (p.x > 2.4f) { d = (n * .4f + new V3(.9, -.2, 0)).N; c = .22f; } return (M(p) - olho).Tam > .22f; }); return m;
        }
        static readonly V3[] Ocelos = { new V3(1.25, .90, 0), new V3(1.02, .93, .17) };
        Malha CabecaMacho()
        {
            Malha.Campo f = delegate(V3 q) { V3 p = M(q); float d = R.Elipse(p, new V3(.62, .06, 0), new V3(.66, .52, .55)); d = R.Une(d, R.Elipse(p, new V3(1.10, -.08, 0), new V3(.42, .34, .46)), .15f); d = R.Une(d, R.Haste(p, new V3(-.02, .0, 0), new V3(.3, .02, 0), .17f, .3f), .15f); float ol = R.Elipse(p, new V3(.86, .10, .47), new V3(.30, .34, .20)); d = R.Tira(d, ol - .02f, .03f); d = Math.Min(d, ol); d = R.Une(d, R.Elipse(p, antena + new V3(0, -.05, 0), new V3(.10, .10, .10)), .06f); d = Math.Min(d, R.Elipse(p, new V3(.72, .56, 0), new V3(.09, .07, .09))); return Math.Min(d, R.Elipse(p, new V3(.52, .56, .16), new V3(.09, .07, .09))); };
            Malha m = Malha.Extrair(f, new V3(-.3, -.7, -.85), new V3(1.7, .8, .85), .034f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { V3 a = M(p); if (R.Elipse(a, new V3(.86, .10, .47), new V3(.30, .34, .20)) < .012f || (a - new V3(.72, .56, 0)).Tam < .10f || (a - new V3(.52, .56, .16)).Tam < .10f) { t = 2; b = .9f; c = new V3(.012, .011, .012); return; } t = 0; b = .5f; c = Bronze(p, n) * .8f; }, .05f); m.Pelos(Q(300), .0044f, PeloCor, 73, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .8f + new V3(-.3, .1, 0)).N; c = .14f; return Math.Abs(p.z) < .4f; }); return m;
        }
        Malha GasterGrande()
        {
            bool mc = forma == 2; V3 ce = mc ? new V3(-1.85, .0, 0) : new V3(-2.02, .10, 0), ra = mc ? new V3(1.95, 1.02, 1.08) : new V3(2.16, 1.52, 1.72); float[] an = mc ? new[] { 1.05f, 1.75f, 2.4f, 3.0f, 3.45f } : new[] { 2.15f, 2.95f, 3.5f, 3.88f };
            Malha.Campo f = delegate(V3 q) { V3 p = M(q); float d = R.Elipse(p, ce, ra); d = R.Une(d, R.Haste(p, new V3(.08, .05, 0), new V3(-.4, .02, 0), .18f, .5f), .2f); float a = -p.x - .20f * p.y; foreach (float x in an) d += .030f * R.S(0, .05f, a - x) - .012f * R.S(.30f, 0, a - x) * R.S(-.001f, .001f, a - x); return d + .008f * R.Ruido(q.x * 5, q.y * 5, q.z * 5); };
            Malha m = Malha.Extrair(f, new V3(-4.4, -1.6, -1.95), new V3(.4, 1.8, 1.95), .052f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .50f; c = Bronze(p, n) * .85f; float a = -p.x - .20f * p.y; foreach (float x in an) c = V3.Mix(c, Ambar * .55f, .6f * R.S(.055f, 0, Math.Abs(a - x))); }, .07f);
            m.Pelos(Q(2000), .0042f, PeloCor * 1.1f, 74, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .45f + new V3(-.9, -.05, 0)).N; c = .15f; return p.x < -.1f; }); return m;
        }
        /// <summary>Asa de comprimento 1: X para a ponta, Z para trás. As nervuras são desenhadas pelo sombreador.</summary>
        public static Malha Asa(bool frente)
        {
            Malha m = new Malha(); const int N = 26, Q2 = 6; for (int i = 0; i <= N; i++) { float x = i / (float)N, l = (frente ? .30f : .27f) * (float)Math.Pow(Math.Sin(Math.PI * Math.Min(1, .06 + .94 * Math.Pow(x, .78))), .62) * (.55f + .45f * R.S(0, .45f, x)), borda = -.05f * (float)Math.Sin(x * 3.1) * l; for (int j = 0; j <= Q2; j++) { float y = j / (float)Q2; m.Vert(new V3(x, .012 * Math.Sin(y * 9 + x * 4) * l * 3 - .05 * x * x, borda + y * l), new V3(.08 * Math.Cos(y * 9), 1, .05).N, new V3(1, 1, 1), .92f, 1, 13, x, y); } } for (int i = 0; i < N; i++) for (int j = 0; j < Q2; j++) { int a = i * (Q2 + 1) + j; m.Tri(a, a + 1, a + Q2 + 1); m.Tri(a + 1, a + Q2 + 2, a + Q2 + 1); } return m;
        }
    }

    /// <summary>A aranha-lobo: oito pernas que pisam no terreno, corpo peludo e um padrão que some no chão.</summary>
    sealed class Lobo
    {
        readonly Lote corpo, abdome, corpoL, abdomeL, femur, canela, tarso, palpo, quelicera; V3 pos, n = new V3(0, 1, 0), f = new V3(1, 0, 0); readonly V3[] pe = new V3[8], de = new V3[8]; readonly bool[] ar = new bool[8]; float fase, tempo; bool pronta; public const float Tam = 1.0f;
        static readonly V3[] Quadril = { new V3(5.4, -.5, 1.9), new V3(3.9, -.7, 2.5), new V3(2.3, -.7, 2.5), new V3(.7, -.5, 2.0) }, Apoio = { new V3(16.5, 0, 9.5), new V3(8.2, 0, 14.5), new V3(-1.8, 0, 13.6), new V3(-13.5, 0, 12.2) }; static readonly float[] Fe = { 6.6f, 6.2f, 5.6f, 7.4f }, Ca = { 7.2f, 6.7f, 5.9f, 7.9f }, Ta = { 6.2f, 6.0f, 6.1f, 8.8f }; const float Passada = 11, Altura = 4.6f;
        static readonly V3 Pardo = new V3(.105, .070, .042), Claro = new V3(.30, .225, .145), Negro = new V3(.022, .015, .011);
        static V3 M(V3 p) { return new V3(p.x, p.y, Math.Abs(p.z)); }
        static readonly V3[] Olhos = { new V3(7.15, .55, .30), new V3(7.02, .50, .92), new V3(6.90, 1.42, .62), new V3(5.85, 2.05, .95) }; static readonly float[] RaioOlho = { .20f, .17f, .46f, .38f };
        static float FCef(V3 q) { V3 p = M(q); float d = R.Elipse(p, new V3(2.6, .10, 0), new V3(3.5, 1.75, 2.85)); d = R.Une(d, R.Elipse(p, new V3(5.4, .75, 0), new V3(1.9, 1.55, 1.55)), 1.1f); d = R.Tira(d, R.Haste(p, new V3(1.5, 1.95, 0), new V3(2.6, 1.9, 0), .16f, .05f), .4f); for (int i = 0; i < 4; i++) d = R.Une(d, R.Haste(p, Quadril[i] * .7f, Quadril[i], .85f, .72f), .25f); for (int i = 0; i < 4; i++) d = R.Une(d, (p - Olhos[i]).Tam - RaioOlho[i], .06f); return d + .03f * R.Ruido(q.x * 2.2f, q.y * 2.2f, q.z * 2.2f); }
        static float FAbd(V3 q) { V3 p = M(q); float d = R.Elipse(p, new V3(-5.0, .35, 0), new V3(4.9, 2.9, 3.1)); d = R.Une(d, R.Haste(p, new V3(.2, -.15, 0), new V3(-1.2, .0, 0), .42f, .7f), .4f); d = R.Une(d, R.Haste(p, new V3(-9.4, -.3, .35), new V3(-10.6, -.4, .55), .36f, .14f), .25f); return d + .05f * R.Ruido(q.x * 1.6f, q.y * 1.6f, q.z * 1.6f); }
        static void TintaCef(V3 p, V3 n, out V3 c, out float b, out int t) { V3 a = M(p); for (int i = 0; i < 4; i++) if ((a - Olhos[i]).Tam < RaioOlho[i] + .05f) { t = 2; b = .95f; c = new V3(.010, .010, .012); return; } t = 0; b = .2f; float g = R.Fbm(p, 1.1f, 3), faixa = R.S(.95f, .55f, a.z + .25f * g), lado = R.S(.35f, .15f, Math.Abs(a.z - 2.35f) + .2f * g); c = V3.Mix(Pardo * (1 + .35f * g), Claro, Math.Max(faixa, lado * .8f) * .85f); }
        static void TintaAbd(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .2f; V3 a = M(p); float g = R.Fbm(p, .9f, 3), x = -p.x, cor = R.S(.22f, -.10f, a.z - (x < 4.4f ? .95f * R.S(.4f, 2, x) * (1 - .12f * x) : 0) + .15f * g), v = Math.Abs((x - 4.2f) / 1.15f - (float)Math.Floor((x - 4.2f) / 1.15f) - .5f + a.z * .16f), ch = x > 4.4f ? R.S(.30f, .12f, v) * R.S(2.1f, 1.1f, a.z) : 0; c = V3.Mix(Pardo * (1.05f + .4f * g), Claro * .85f, R.S(1.7f, .7f, a.z) * .75f); c = V3.Mix(c, Negro, Math.Max(cor * .8f, ch * .75f)); if (n.y < -.3f) c = V3.Mix(c, Claro * .6f, .6f); }
        static void Peludo(Malha m, int q, float raio, float comp, int s, float tras) { m.Pelos(q, raio, new V3(.215, .155, .098), s, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .55f + new V3(tras, .05, 0)).N; c = comp; for (int i = 0; i < 4; i++) if (tras > -.9f && (M(p) - Olhos[i]).Tam < RaioOlho[i] + .12f) return false; return true; }); }
        Lote Perna(Pintor p, float comp, float r0, float r1, int s, int anel, bool fina) { Malha m = Modelo.Tubo(delegate(float a) { return new V3(a * comp, (fina ? -.03 : .04) * comp * Math.Sin(a * Math.PI), 0); }, delegate(float a) { return R.L(r0, r1, a) * (1 + .12f * (float)Math.Sin(a * Math.PI)) * (1 - .3f * R.S(.94f, 1, a)); }, delegate(float a) { float f = .5f + .5f * (float)Math.Sin(a * anel * 6.28 + 1); return V3.Mix(V3.Mix(Pardo, Claro, .25f), Negro, R.S(.55f, .85f, f) * .65f); }, 30, 12, 0, .22f); m.Pelos(560, .0017f, new V3(.21, .155, .100), s, delegate(V3 q, V3 n, out V3 d, out float c) { d = (n * .55f + new V3(.85, 0, 0)).N; c = fina ? .040f : .052f; return true; }); m.Pelos(14, .0034f, new V3(.045, .030, .020), s + 9, delegate(V3 q, V3 n, out V3 d, out float c) { d = (n * 1.0f + new V3(.7, 0, 0)).N; c = .15f; return true; }); return p.Novo(m); }
        public Lobo(Pintor p)
        {
            Lote a = null, b = null, c = null, d = null, e = null, g = null, h = null, i = null, j = null; Parallel.Invoke(delegate { Malha m = Malha.Extrair(FCef, new V3(-1.6, -2.6, -3.7), new V3(7.8, 2.9, 3.7), .13f, TintaCef, .2f); Peludo(m, 3600, .013f, .38f, 81, -.8f); a = p.Novo(m); }, delegate { Malha m = Malha.Extrair(FAbd, new V3(-10.9, -3.1, -3.6), new V3(.8, 3.7, 3.6), .15f, TintaAbd, .2f); Peludo(m, 5200, .013f, .48f, 82, -1.1f); b = p.Novo(m); }, delegate { c = p.Novo(Malha.Extrair(FCef, new V3(-1.8, -2.8, -3.9), new V3(8, 3.1, 3.9), .36f, TintaCef, .2f)); }, delegate { d = p.Novo(Malha.Extrair(FAbd, new V3(-11.1, -3.4, -3.8), new V3(1, 3.9, 3.8), .40f, TintaAbd, .2f)); }, delegate { e = Perna(p, 1, .115f, .085f, 90, 2, false); }, delegate { g = Perna(p, 1, .095f, .062f, 93, 2, true); }, delegate { h = Perna(p, 1, .055f, .022f, 96, 2, true); }, delegate { i = Perna(p, 1, .12f, .10f, 99, 1, true); }, delegate { Malha m = Malha.Extrair(delegate(V3 q) { float v = R.Haste(q, new V3(0, 0, 0), new V3(.1, -2.0, 0), .78f, .56f); return R.Une(v, R.Haste(q, new V3(.15, -2.35, .1), new V3(-.05, -3.05, -.45), .20f, .03f), .08f); }, new V3(-1.1, -3.3, -1.1), new V3(1.2, 1, 1.1), .10f, delegate(V3 q, V3 n, out V3 co, out float br, out int t) { t = 0; br = q.y < -2.4f ? .8f : .4f; co = q.y < -2.4f ? Negro : V3.Mix(new V3(.12, .045, .020), Claro, R.S(-.6f, .3f, q.y) * .6f); }, .1f); m.Pelos(420, .014f, new V3(.27, .205, .135), 88, delegate(V3 q, V3 n, out V3 dd, out float cc) { dd = (n * .8f + new V3(0, -.6, 0)).N; cc = .5f; return q.y > -1.9f; }); j = p.Novo(m); });
            corpo = a; abdome = b; corpoL = c; abdomeL = d; femur = e; canela = g; tarso = h; palpo = i; quelicera = j; corpo.magro = corpoL; abdome.magro = abdomeL;
        }
        static int Grupo(int i) { return (i / 2 + i % 2) % 2; } static int Lado(int i) { return i % 2 == 0 ? 1 : -1; }
        V3 Base(int i, float adiante) { V3 a = Apoio[i / 2]; V3 z = V3.Cruz(f, n).N; return pos + f * (a.x - 2.2f + adiante) + z * (a.z * Lado(i)); }
        /// <summary>chao dá a altura do terreno. ameaca ergue as pernas da frente, na postura de defesa.</summary>
        public void Seguir(float dt, Terreiro t, V3 p, V3 dir, float ameaca, float bote)
        {
            tempo += dt; V3 ant = pos; pos = p; V3 nn = t.NormalChao(p.x, p.z, 7); n = pronta ? (n + nn * Math.Min(1, dt * 5)).N : nn; dir.y = 0; if (dir.Tam > .01f) f = pronta ? (f + dir.N * Math.Min(1, dt * 5)).N : dir.N; f = (f - n * V3.Ponto(f, n)).N; float anda = pronta ? (pos - ant).Tam : 0; if (!pronta || anda > 30) { pronta = true; for (int i = 0; i < 8; i++) { V3 b = Base(i, 0); pe[i] = t.Chao(b.x, b.z); ar[i] = false; } }
            fase += anda / Passada; float vel = dt > 0 ? anda / dt : 0; for (int i = 0; i < 8; i++) { float q = fase + .5f * Grupo(i) + .06f * (i / 2); q -= (float)Math.Floor(q); if (q < .62f) { if (ar[i]) ar[i] = false; V3 b = Base(i, 0); if ((new V3(b.x - pe[i].x, 0, b.z - pe[i].z)).Tam > 7.5f) { V3 c = t.Chao(b.x, b.z); pe[i] = V3.Mix(pe[i], c, Math.Min(1, dt * 9)); } continue; } float u = (q - .62f) / .38f; if (!ar[i]) { ar[i] = true; de[i] = pe[i]; } V3 g = Base(i, Passada * .31f + vel * .02f), ch = t.Chao(g.x, g.z); float v = u * u * (3 - 2 * u); pe[i] = V3.Mix(de[i], ch, v) + n * ((float)Math.Sin(u * Math.PI) * 2.4f); }
            erguida = ameaca;
        }
        float erguida;
        public void Desenhar(Olhar o)
        {
            float resp = .05f * (float)Math.Sin(tempo * 1.7); V3 z = V3.Cruz(f, n).N; V3 med = new V3(0, 0, 0); for (int i = 0; i < 8; i++) med = med + pe[i] * .125f; float alto = R.Cl(V3.Ponto(med - pos, n), -1, 3); Pose b = new Pose(f, n, z, pos + n * (Altura + alto + resp)) * Pose.GiraZ(.05 + .30 * erguida) * Pose.Em(new V3(-2.2, 0, 0)); V3 um = new V3(1, 1, 1); corpo.Por(b, um, 1); Pose ab = b * Pose.Em(new V3(-.9, .25, 0)) * Pose.GiraZ(-.06 - .16 * erguida) ; abdome.Por(ab, um, 1); o.Mancha(b.P(new V3(3, 0, 0)), 3.0f); o.Mancha(ab.P(new V3(-5, 0, 0)), 3.6f);
            for (int s = -1; s <= 1; s += 2) { quelicera.Por(b * Pose.Em(new V3(6.7, -.35, .72 * s)) * Pose.GiraZ(.18 + .35 * erguida) * (s > 0 ? Pose.Zero : new Pose(new V3(1, 0, 0), new V3(0, 1, 0), new V3(0, 0, -1), new V3(0, 0, 0))), um, 1); V3 a = b.P(new V3(6.0, -.6, 1.7 * s)), c = b.P(new V3(9.2, 1.0 + .5 * Math.Sin(tempo * 2.3 + s), 2.6 * s)), d = b.P(new V3(11.0, -1.9 + .7 * Math.Sin(tempo * 2.3 + s), 2.1 * s)); palpo.Por(Osso(a, c, n), um, 1); palpo.Por(Osso(c, d, n), um, 1); }
            for (int i = 0; i < 8; i++)
            {
                int k = i / 2; V3 q = Quadril[k]; q.z *= Lado(i); V3 h = b.P(q), alvo = pe[i] + n * .12f; if (k == 0 && erguida > .02f) alvo = V3.Mix(alvo, b.P(new V3(11.5, 9.5 + Math.Sin(tempo * 5 + i), 6.5 * Lado(i))), erguida); V3 fora = h - alvo, pl = fora - n * V3.Ponto(fora, n); float dist = Math.Max(.01f, pl.Tam); V3 para = pl * (1 / dist); float sobe = .52f; V3 torn = alvo + (para * (float)Math.Sqrt(1 - sobe * sobe) + n * sobe) * (Ta[k] * .96f); V3 d = torn - h; float A = Fe[k], B = Ca[k], dd = d.Tam, max = (A + B) * .985f; if (dd > max) { d = d * (max / dd); torn = h + d; dd = max; } V3 u = d * (1 / Math.Max(.01f, dd)), polo = (n - para * .35f); polo = (polo - u * V3.Ponto(polo, u)).N; float x = (A * A - B * B + dd * dd) / (2 * dd), al = (float)Math.Sqrt(Math.Max(0, A * A - x * x)); V3 j = h + u * x + polo * al;
                femur.Por(Osso(h, j, polo), um, i); canela.Por(Osso(j, torn, polo), um, i); tarso.Por(Osso(torn, alvo, n), um, i);
            }
        }
        /// <summary>Tubo de comprimento 1 esticado entre dois pontos; a grossura acompanha.</summary>
        static Pose Osso(V3 a, V3 b, V3 cima) { float l = (b - a).Tam; return Pose.Osso(a, b, cima).Escala(l); }
    }

    /// <summary>A mosca forídea: pouco mais de dois milímetros, corcunda, sempre perto de uma cortadeira carregada.</summary>
    sealed class Moscas
    {
        readonly Lote corpo, asa; readonly V3[] p = new V3[6], v = new V3[6]; readonly int[] alvo = new int[6]; readonly float[] troca = new float[6]; readonly Random r = new Random(9); float tempo;
        public Moscas(Pintor q, Lote asa) { this.asa = asa; corpo = q.Novo(Malha.Extrair(delegate(V3 a) { V3 m = new V3(a.x, a.y, Math.Abs(a.z)); float d = R.Elipse(m, new V3(.25, .35, 0), new V3(.55, .50, .42)); d = R.Une(d, R.Elipse(m, new V3(.85, .10, 0), new V3(.28, .34, .36)), .08f); d = R.Une(d, R.Elipse(m, new V3(-.62, -.02, 0), new V3(.70, .32, .30)), .10f); for (int i = 0; i < 3; i++) { V3 k = new V3(.45 - i * .3, -.35, .75), t = new V3(.25 - i * .45, -.95, .55); d = R.Une(d, R.Haste(m, new V3(.4 - i * .2, .0, .25), k, .10f, .06f), .04f); d = Math.Min(d, R.Haste(m, k, t, .055f, .03f)); } return d; }, new V3(-1.5, -1.1, -1), new V3(1.3, 1, 1), .055f, delegate(V3 a, V3 n, out V3 c, out float b, out int t) { t = a.x > .8f && Math.Abs(a.z) > .16f && a.y > -.05f ? 2 : 0; b = .5f; c = t == 2 ? new V3(.05, .012, .010) : a.x < -.25f ? new V3(.050, .032, .020) : new V3(.115, .062, .028); }, .06f)); }
        public void Voar(float dt, List<Bicho> l, float frac)
        {
            tempo += dt; List<Bicho> c = new List<Bicho>(); foreach (Bicho b in l) if (b.fora && b.carga == (byte)Carga.Folha && !b.escondida) c.Add(b); if (c.Count == 0) return; for (int i = 0; i < p.Length; i++)
            {
                Bicho b = null; foreach (Bicho x in c) if (x.id == alvo[i]) b = x; if (b == null || (troca[i] -= dt) < 0) { b = c[r.Next(c.Count)]; alvo[i] = b.id; troca[i] = 2 + 5 * (float)r.NextDouble(); } V3 q = b.P(frac) + new V3(9 * Math.Sin(tempo * 2.1 + i * 2), 13 + 5 * Math.Sin(tempo * 1.3 + i * 4), 8 * Math.Cos(tempo * 1.7 + i * 3)); if (p[i].Tam < .1f || (q - p[i]).Tam > 160) { p[i] = q + new V3(20, 18, 0); v[i] = new V3(0, 0, 0); } V3 a = (q - p[i]) * 26 - v[i] * 5.5f + new V3(r.NextDouble() - .5, r.NextDouble() - .5, r.NextDouble() - .5) * 2600; v[i] = v[i] + a * Math.Min(.05f, dt); p[i] = p[i] + v[i] * Math.Min(.05f, dt);
            }
        }
        public void Desenhar(Olhar o) { for (int i = 0; i < p.Length; i++) { if (p[i].Tam < .1f || !o.Ve(p[i].x, p[i].y, p[i].z, 3)) continue; V3 f = new V3(v[i].x, v[i].y * .3f, v[i].z); if (f.Tam < 1) f = new V3(1, 0, 0); f = f.N; V3 z = V3.Cruz(f, new V3(0, 1, 0)).N, y = V3.Cruz(z, f); Pose b = new Pose(f, y, z, p[i]); corpo.Por(b, new V3(1, 1, 1), i); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 2; k++) { double g = .75 * Math.Sin(tempo * 700 + k * 1.9 + i); V3 x = (z * (float)(s * Math.Cos(g)) + y * (float)Math.Sin(g) - f * .25f).N; asa.Por(new Pose(x, V3.Cruz(-f, x).N, -f, b.P(new V3(.2, .75, .25 * s))).Escala(2.5f), new V3(.7, .7, .7), 0); } } }
    }
}

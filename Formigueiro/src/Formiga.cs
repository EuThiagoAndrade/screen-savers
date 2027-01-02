// A saúva-limão em 3D: o corpo esculpido, o esqueleto e o andar.
// Medidas em milímetros, de uma cortadeira de uns 8 mm. As outras castas saem daqui mudando o parâmetro "soldado" e a escala.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    /// <summary>Chão, parede ou teto: qualquer superfície em que se possa andar.</summary>
    abstract class Superficie
    {
        public abstract float D(V3 p);
        /// <summary>O mesmo chão sem frestas e lascas: é por ele que o corpo viaja, para não cair em um buraco menor que a formiga.</summary>
        public virtual float Base(V3 p) { return D(p); }
        public V3 NormalBase(V3 p, float e) { return Malha.Inclinacao(Base, p, e); }
        public V3 ProjetarBase(V3 p, V3 n) { for (int i = 0; i < 8; i++) { float d = Base(p); if (Math.Abs(d) < .01f) break; p = p - (i < 3 ? n : NormalBase(p, .4f)) * R.Cl(d, -1.2f, 1.2f); } return p; }
        public V3 Normal(V3 p, float e) { return Malha.Inclinacao(D, p, e); }
        public V3 Projetar(V3 p, V3 n) { for (int i = 0; i < 6; i++) { float d = D(p); if (Math.Abs(d) < .01f) break; p = p - n * R.Cl(d, -1.2f, 1.2f); } for (int i = 0; i < 6 && Math.Abs(D(p)) > .03f; i++) p = p - Normal(p, .15f) * R.Cl(D(p), -.8f, .8f); return p; }   // na beirada, agarra o ponto mais próximo
    }

    enum Peca { Torax, Cabeca, MandibulaE, MandibulaD, Cintura, Gaster, Escapo, Flagelo, Femur0, Femur1, Femur2, Tibia0, Tibia1, Tibia2, Tarso0, Tarso1, Tarso2, Total }

    sealed partial class Modelo
    {
        public readonly Malha[] pecas = new Malha[(int)Peca.Total]; public readonly float soldado, grao;
        public readonly float[] femur = { 1.95f, 2.25f, 2.85f }, tibia = { 1.6f, 1.95f, 2.65f }, tarso = { 1.6f, 1.9f, 2.3f }; public readonly float escapo = 1.42f, flagelo = 2.25f;
        public readonly V3[] quadril = { new V3(.90, -.60, .50), new V3(-.02, -.66, .52), new V3(-.92, -.52, .52) }; public V3 pescoco = new V3(1.60, .30, 0), cintura = new V3(-1.40, -.02, 0), antena, mandibula, olho;

        // cores em luz linear
        static readonly V3 Mogno = new V3(0.143, 0.035, 0.010), Escuro = new V3(.030, .0095, .0072), Preto = new V3(.010, .0065, .006), Ambar = new V3(.26, .095, .032), PeloCor = new V3(.27, .150, .066);

        /// <summary>grao 1 é o corpo completo; maior que 1 faz a versão leve, para longe e para as sombras; 0 traz só as medidas.</summary>
        public Modelo(float soldado, float grao)
        {
            this.soldado = soldado; this.grao = grao; float s = soldado; antena = new V3(R.L(1.80f, 2.45f, s), R.L(.40f, .55f, s), R.L(.33f, .42f, s)); mandibula = new V3(R.L(2.12f, 2.92f, s), -.20, R.L(.50f, .70f, s)); olho = new V3(R.L(1.50f, 2.20f, s), R.L(.10f, .10f, s), R.L(1.045f, 1.36f, s));
            if (grao > 0) System.Threading.Tasks.Parallel.Invoke(delegate { pecas[0] = Torax(); }, delegate { pecas[1] = Cabeca(); }, delegate { Malha m = Mandibula(); pecas[2] = m; pecas[3] = m.Espelho(); }, delegate { pecas[4] = Cintura(); }, delegate { pecas[5] = Gaster(); }, Membros);
        }
        int Q(int pelos) { return grao > 3 ? 0 : grao > 1.8f ? pelos / 9 : grao > 1 ? pelos * 2 / 3 : pelos; }
        int G(int n) { return grao > 6 ? Math.Max(3, n / 11) : grao > 3 ? Math.Max(4, n / 5) : grao > 1.8f ? Math.Max(5, (int)(n / 1.8f)) : grao > 1 ? Math.Max(6, (int)(n / 1.3f)) : n; }
        static V3 M(V3 p) { return new V3(p.x, p.y, Math.Abs(p.z)); }
        static V3 Cor(V3 p, V3 n, float claro)
        {
            // dorso mais escuro, flancos avermelhados, manchas suaves
            float d = R.S(.15f, .95f, n.y) * .55f + .28f * R.Fbm(p, 1.7f, 3) + .10f * R.Fbm(p, 7f, 2); return V3.Mix(Mogno, Escuro, R.Cl(d + .12f - claro, 0, .92f));
        }

        // -------------------------------------------------------------------- tórax
        float FTorax(V3 q)
        {
            V3 p = M(q); float d = R.Elipse(p, new V3(.86, .20, 0), new V3(.60, .58, .54)); d = R.Une(d, R.Elipse(p, new V3(.62, .46, .16), new V3(.42, .32, .34)), .16f);
            float meso = R.Elipse(p, new V3(.16, .26, 0), new V3(.52, .42, .43)); meso = R.Une(meso, R.Elipse(p, new V3(.02, -.18, .10), new V3(.60, .40, .36)), .14f); d = R.Une(d, meso, .07f);
            float prop = R.Elipse(p, new V3(-.72, .10, 0), new V3(.60, .38, .41)); prop = R.Une(prop, R.Elipse(p, new V3(-.92, -.10, .12), new V3(.50, .36, .32)), .15f); d = R.Une(d, prop, .06f);
            d = R.Une(d, R.Haste(p, new V3(1.20, .22, 0), new V3(1.72, .30, 0), .30f, .17f), .14f);                                   // pescoço
            d = R.Une(d, R.Haste(p, new V3(-1.15, .02, 0), new V3(-1.46, -.01, 0), .27f, .15f), .12f);                                // encaixe da cintura
            // espinhos: um par alto na frente, um pequeno no meio, um inclinado para trás
            d = R.Une(d, R.Haste(p, new V3(.70, .60, .34), new V3(.62, 1.20, .53), .165f, .008f), .16f); d = R.Une(d, R.Haste(p, new V3(.10, .60, .24), new V3(.03, .80, .29), .10f, .015f), .10f);
            d = R.Une(d, R.Haste(p, new V3(-.98, .36, .24), new V3(-1.50, .84, .43), .15f, .008f), .14f); d = R.Une(d, R.Elipse(p, new V3(.80, -.02, .50), new V3(.12, .09, .07)), .06f);
            // coxas: a base de cada perna
            d = R.Une(d, R.Haste(p, new V3(.88, -.18, .30), quadril[0], .29f, .155f), .06f); d = R.Une(d, R.Haste(p, new V3(.02, -.36, .28), quadril[1], .25f, .15f), .06f); d = R.Une(d, R.Haste(p, new V3(-.74, -.26, .28), quadril[2], .27f, .16f), .06f);
            // sulcos finos entre as placas
            float s1 = Math.Abs(p.x - .42f + .30f * p.y - .10f * p.z) - .008f, s2 = Math.Abs(p.x + .27f - .12f * p.y) - .012f, s3 = Math.Abs(p.y + .06f + .25f * (p.x + .5f)) - .006f; d = R.Tira(d, Math.Max(s1, d - .02f) < 0 && d > -.05f ? s1 : 1, .05f); d = R.Tira(d, d > -.09f ? s2 : 1, .07f); if (p.x < -.2f && p.x > -1.2f) d = R.Tira(d, d > -.04f ? s3 : 1, .035f);
            return d + .006f * R.Ruido(q.x * 9, q.y * 9, q.z * 9);
        }
        Malha Torax()
        {
            Malha m = Malha.Extrair(FTorax, new V3(-1.75, -1.1, -.95), new V3(1.95, 1.35, .95), .036f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .5f; c = Cor(p, n, .02f); if (p.y > .84f || (p.x < -1.12f && p.y > .52f)) c = V3.Mix(c, Preto, .75f); if (p.y < -.62f) c = V3.Mix(c, Escuro, .35f); }, .05f);
            m.Pelos(Q(420), .0046f, PeloCor, 11, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .85f + new V3(-.55, .1, 0)).N; c = .13f + .09f * Math.Max(0, n.y); return p.y > -.7f && (n.y > -.2f || p.y > -.2f); }); return m;
        }

        // -------------------------------------------------------------------- cabeça: origem no pescoço, X para as mandíbulas
        float FCabeca(V3 q)
        {
            float s = soldado; V3 p = M(q); float d = R.Elipse(p, new V3(R.L(.86f, 1.18f, s), R.L(.10f, .22f, s), R.L(.50f, .76f, s)), new V3(R.L(.92f, 1.28f, s), R.L(.74f, 1.08f, s), R.L(.63f, .82f, s)));
            float rosto = R.Elipse(p, new V3(R.L(1.42f, 1.95f, s), -.04, 0), new V3(R.L(.92f, 1.12f, s), R.L(.60f, .80f, s), R.L(.93f, 1.22f, s))); d = R.Une(d, rosto, .26f);
            d = R.Une(d, R.Elipse(p, new V3(R.L(2.02f, 2.78f, s), -.10, .28), new V3(.32, R.L(.34f, .44f, s), R.L(.42f, .58f, s))), .20f);                 // clípeo e bochechas
            d = R.Une(d, R.Haste(p, new V3(.05, -.05, 0), new V3(.45, .0, 0), .22f, .4f), .2f);                                                          // forame
            // quilhas da testa, que cobrem a base das antenas
            V3 a = antena; d = R.Une(d, R.Haste(p, a + new V3(-.42, .06, .02), a + new V3(.02, .06, -.06), .06f, .10f), .10f); d = R.Tira(d, R.Elipse(p, a + new V3(.05, .02, .05), new V3(.13, .11, .12)), .07f); d = R.Une(d, R.Elipse(p, a + new V3(0, -.03, .03), new V3(.075, .075, .075)), .02f);
            // sulco no meio da cabeça
            d = R.Tira(d, R.Haste(p, new V3(.30, R.L(.80f, 1.22f, s), 0), new V3(R.L(1.3f, 1.8f, s), R.L(.66f, .92f, s), 0), .10f, .02f), .16f);
            // espinhos dos lobos: longos na cortadeira, quase nada no soldado
            float e = 1 - .72f * s; V3 b = new V3(R.L(.12f, .10f, s), R.L(.36f, .55f, s), R.L(.70f, 1.0f, s)); d = R.Une(d, R.Haste(p, b, b + new V3(-.30, .42, .26) * e, .15f, .008f), .15f); d = R.Une(d, R.Haste(p, b + new V3(-.02, -.42, .12), b + new V3(-.12, -.44, .22), .06f, .01f), .08f);
            // olho
            float ol = R.Elipse(p, olho, new V3(.165, .15, .085)); d = R.Tira(d, ol - .012f, .03f); d = Math.Min(d, ol); return d + .005f * R.Ruido(q.x * 8, q.y * 8, q.z * 8);
        }
        Malha Cabeca()
        {
            float s = soldado; Malha m = Malha.Extrair(FCabeca, new V3(-.45, R.L(-.95f, -1.2f, s), R.L(-1.3f, -1.75f, s)), new V3(R.L(2.5f, 3.4f, s), R.L(1.15f, 1.6f, s), R.L(1.3f, 1.75f, s)), R.L(.036f, .044f, s) * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t)
            {
                if (R.Elipse(M(p), olho, new V3(.165, .15, .085)) < .012f) { t = 2; b = .9f; c = new V3(.012, .012, .014); return; } t = 0; b = .5f; c = Cor(p, n, .10f); float frente = R.S(R.L(1.75f, 2.4f, s), R.L(2.25f, 3.0f, s), p.x); c = V3.Mix(c, Escuro, frente * .7f); if (Math.Abs(p.z) < .16f && n.y > .3f) c = V3.Mix(c, Escuro, .45f);
                float ponta = R.S(.62f, .80f, p.y) * R.S(.8f, .95f, Math.Abs(p.z)) * (1 - s); c = V3.Mix(c, Preto, ponta * .7f);
            }, .05f);
            m.Pelos(Q(s > .5f ? 760 : 520), .0046f, PeloCor, 12, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .8f + new V3(-.35, .15, 0)).N; c = .11f + .08f * Math.Max(0, n.y); if (p.x > 2.0f + s) { d = (n * .4f + new V3(.9, -.2, 0)).N; c = .24f; } return (M(p) - olho).Tam > .22f; }); return m;
        }
        Malha Mandibula()
        {
            // lâmina curva e larga, com dentes na borda de dentro; origem na articulação, X para a frente
            float k = R.L(1.12f, 1.6f, soldado); Malha.Campo f = delegate(V3 q)
            {
                V3 p = q * (1 / k); float d = R.Haste(p, new V3(-.05, 0, 0), new V3(.30, -.02, .10), .17f, .16f); d = R.Une(d, R.Haste(p, new V3(.30, -.02, .10), new V3(.66, -.06, -.04), .16f, .12f), .10f); d = R.Une(d, R.Haste(p, new V3(.66, -.06, -.04), new V3(.90, -.10, -.34), .11f, .035f), .08f);
                d = R.Une(d, R.Haste(p, new V3(.22, -.04, -.02), new V3(.74, -.08, -.20), .10f, .07f), .10f); for (int i = 0; i < 6; i++) { float t = i / 5f; V3 a = V3.Mix(new V3(.26, -.05, -.10), new V3(.80, -.09, -.28), t); d = R.Une(d, R.Haste(p, a, a + new V3(.02 + .04 * t, -.01, -.11 - .03 * (i % 2)), .045f, .006f), .025f); }
                d = Math.Max(d, Math.Abs(p.y + .05f + .10f * p.x) - .115f - .09f * R.S(.55f, 0, p.x) + .07f * R.S(.5f, 1, p.x)); return d * k;
            };
            Malha m = Malha.Extrair(f, new V3(-.3, -.3, -.75) * k, new V3(1.1, .3, .4) * k, .022f * k * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .72f; float d = R.S(.15f, .75f, (p.x - p.z * .9f) / k); c = V3.Mix(new V3(.15, .040, .020), Preto, d * .95f); }, .03f);
            m.Pelos(Q(46), .0045f, PeloCor, 13, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .6f + new V3(.6, 0, 0)).N; c = .16f; return p.z > -.1f; }); return m;
        }
        Malha Cintura()
        {
            Malha.Campo f = delegate(V3 q)
            {
                V3 p = M(q); float d = R.Haste(p, new V3(.05, 0, 0), new V3(-.24, .05, 0), .125f, .12f); d = R.Une(d, R.Elipse(p, new V3(-.42, .15, 0), new V3(.21, .23, .23)), .10f); d = R.Une(d, R.Haste(p, new V3(-.42, .30, .10), new V3(-.46, .42, .15), .07f, .01f), .08f); d = R.Une(d, R.Haste(p, new V3(-.55, .10, 0), new V3(-.68, .10, 0), .115f, .115f), .05f);
                d = R.Une(d, R.Elipse(p, new V3(-.94, .16, 0), new V3(.26, .28, .34)), .05f); d = R.Une(d, R.Haste(p, new V3(-.98, .34, .14), new V3(-1.03, .45, .18), .07f, .01f), .08f); d = R.Une(d, R.Haste(p, new V3(-1.1, .12, 0), new V3(-1.26, .08, 0), .19f, .2f), .06f); return d + .006f * R.Ruido(q.x * 9, q.y * 9, q.z * 9);
            };
            Malha m = Malha.Extrair(f, new V3(-1.5, -.35, -.5), new V3(.25, .6, .5), .030f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .5f; c = Cor(p, n, -.06f); }, .05f);
            m.Pelos(Q(130), .0046f, PeloCor, 14, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .8f + new V3(-.6, .2, 0)).N; c = .24f; return n.y > -.3f; }); return m;
        }
        Malha Gaster()
        {
            // globoso, cantos da frente em coração, um segmento dominante e três anéis curtos na ponta
            Malha.Campo f = delegate(V3 q)
            {
                V3 p = M(q); float g = 1 + .10f * soldado; float d = R.Elipse(p, new V3(-.98, -.08, 0), new V3(1.00, .84, .86) * g); d = R.Une(d, R.Elipse(p, new V3(-.62, .02, .34), new V3(.62, .62, .50) * g), .22f); d = R.Une(d, R.Haste(p, new V3(.08, .05, 0), new V3(-.3, 0, 0), .16f, .4f), .16f);
                float ponta = -p.x - .30f * p.y; float corte = 1.50f; d = Math.Max(d, Math.Min(ponta - corte, 0) + (ponta > corte ? .035f * R.S(0, .05f, ponta - corte) + d : -9)); if (ponta > 1.74f) d += .035f * R.S(0, .05f, ponta - 1.74f); if (ponta > 1.92f) d += .03f * R.S(0, .04f, ponta - 1.92f); return d + .005f * R.Ruido(q.x * 7, q.y * 7, q.z * 7);
            };
            Malha m = Malha.Extrair(f, new V3(-2.35, -1.15, -1.2), new V3(.35, 1.0, 1.2), .040f * grao, delegate(V3 p, V3 n, out V3 c, out float b, out int t) { t = 0; b = .46f; c = V3.Mix(Cor(p, n, -.05f) * .42f, Ambar * .16f, .35f); float a = -p.x - .30f * p.y; if (a > 1.46f) c = V3.Mix(c, Escuro, .5f); foreach (float x in new[] { 1.49f, 1.73f, 1.91f }) c = V3.Mix(c, Ambar * .5f, .5f * R.S(.045f, 0, Math.Abs(a - x))); }, .06f);
            m.Pelos(Q(820), .0046f, PeloCor, 15, delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .55f + new V3(-.85, -.05, 0)).N; c = .12f + .05f * R.S(-1.2f, -2f, p.x); return p.x < .02f; }); return m;
        }

        // -------------------------------------------------------------------- pernas e antenas: tubos ao longo de X
        public delegate V3 Curva(float t); public delegate float Raio(float t); public delegate V3 Tinta(float t);
        public static Malha Tubo(Curva c, Raio r, Tinta tinta, int n, int lados, int tipo, float brilho)
        {
            Malha m = new Malha(); V3 cima = new V3(0, 1, 0);
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, e = .004f; V3 o = c(t), dir = (c(Math.Min(1, t + e)) - c(Math.Max(0, t - e))).N, z = V3.Cruz(dir, cima).N, y = V3.Cruz(z, dir); float ra = i == 0 || i == n ? 0 : r(t), comp = (c(1) - c(0)).Tam, inc = (r(Math.Min(1, t + .01f)) - r(Math.Max(0, t - .01f))) / (.02f * Math.Max(.01f, comp)); V3 cor = tinta(t); cima = y;
                for (int k = 0; k <= lados; k++) { double a = k * 2 * Math.PI / lados; V3 lado = y * (float)Math.Cos(a) + z * (float)Math.Sin(a); V3 nn = i == 0 ? -dir : (i == n ? dir : (lado - dir * R.Cl(inc, -2, 2)).N); m.Vert(o + lado * ra, nn, cor, brilho, 1, tipo, t, k / (float)lados); }
            }
            for (int i = 0; i < n; i++) for (int k = 0; k < lados; k++) { int a = i * (lados + 1) + k, b = a + lados + 1; m.Tri(a, b, a + 1); m.Tri(a + 1, b, b + 1); } return m;
        }
        static Malha.Onde PeloPerna(float comp, float distal, int linhas) { return delegate(V3 p, V3 n, out V3 d, out float c) { d = (n * .75f + new V3(distal, 0, 0)).N; c = comp; return p.x > .12f && (linhas == 0 || n.y < .75f); }; }
        void Membros()
        {
            for (int k = 0; k < 3; k++)
            {
                float f = femur[k], t = tibia[k], g = tarso[k], q = .93f + .07f * k; int kk = k;
                Malha m = Tubo(delegate(float a) { return new V3(a * f, .05 * f * Math.Sin(a * Math.PI), 0); }, delegate(float a) { return q * (.072f + .040f * R.S(0, .30f, a) - .034f * R.S(.45f, .92f, a) + .022f * R.S(.90f, .97f, a) - .035f * R.S(.97f, 1, a)); }, delegate(float a) { return V3.Mix(V3.Mix(Escuro, Mogno, R.S(0, .25f, a) * .75f), Ambar * .7f, .55f * R.S(.93f, 1, a) + .4f * R.S(.06f, 0, a)); }, G(40), G(14), 0, .55f);
                m.Pelos(Q(120), .0040f, PeloCor, 20 + k, PeloPerna(.085f, .75f, 0)); pecas[(int)Peca.Femur0 + k] = m;
                m = Tubo(delegate(float a) { return new V3(a * t, -.025 * t * Math.Sin(a * Math.PI), 0); }, delegate(float a) { return q * (.062f + .022f * R.S(0, .1f, a) + .012f * R.S(.3f, .85f, a) - .035f * R.S(.95f, 1, a)); }, delegate(float a) { return V3.Mix(V3.Mix(Mogno * .9f, Escuro, .22f), Ambar * .6f, .5f * R.S(.05f, 0, a) + .3f * R.S(.9f, 1, a)); }, G(34), G(12), 0, .5f);
                m.Pelos(Q(170), .0044f, PeloCor, 30 + k, PeloPerna(.11f, .9f, 0)); m.Pelos(Q(3), .020f, Ambar, 40 + k, delegate(V3 p, V3 n, out V3 d, out float c) { d = new V3(.95, -.35, n.z * .3); c = .26f; return p.x > t * .95f && n.y < 0; }); pecas[(int)Peca.Tibia0 + k] = m;
                // tarso: um segmento longo e quatro curtos, clareando para a ponta, com duas garras
                Curva linha = delegate(float a) { return new V3(a * g, -.085 * g * Math.Sin(Math.Pow(a, .8) * Math.PI), 0); }; float[] junta = { 0, .50f, .66f, .78f, .88f, 1.0001f };
                m = Tubo(linha, delegate(float a) { int j = 0; while (a >= junta[j + 1]) j++; float u = (a - junta[j]) / (junta[j + 1] - junta[j]); return q * (.044f + .018f * u * u - .014f * R.S(.93f, 1, u) * (j < 4 ? 1 : .2f)) * (1 - .18f * a); }, delegate(float a) { return V3.Mix(V3.Mix(Mogno, Escuro, .3f), Ambar, R.S(.25f, 1, a) * .8f); }, G(64), G(10), 0, .45f);
                int ini = m.i.Count; if (grao < 3) foreach (int s in new[] { -1, 1 }) { V3 b = linha(1); int z = s; Malha c = Tubo(delegate(float a) { return b + new V3(.13 * a, .03 * Math.Sin(a * 2.6) - .05 * a * a, z * (.02 + .07 * Math.Sin(a * 1.7))); }, delegate(float a) { return .018f * (1 - a) + .002f; }, delegate(float a) { return Ambar * .55f; }, 8, 6, 0, .7f); int v0 = m.NumV; m.v.AddRange(c.v); foreach (int x in c.i) m.i.Add(x + v0); }
                m.Pelos(Q(190), .0038f, PeloCor * 1.1f, 50 + k, PeloPerna(.075f, 1.1f, 1)); pecas[(int)Peca.Tarso0 + kk] = m;
            }
            Malha e = Tubo(delegate(float a) { return new V3(a * escapo, .05 * Math.Sin(a * Math.PI), 0); }, delegate(float a) { return .030f + .024f * R.S(.05f, .9f, a) + .012f * R.S(.05f, 0, a) - .03f * R.S(.96f, 1, a); }, delegate(float a) { return V3.Mix(Mogno, Escuro, .35f + .25f * a); }, G(30), G(10), 0, .5f); e.Pelos(Q(110), .0034f, PeloCor, 60, PeloPerna(.055f, .8f, 0)); pecas[(int)Peca.Escapo] = e;
            Malha fl = Tubo(delegate(float a) { return new V3(a * flagelo, -.16 * flagelo * a * a + .05 * flagelo * a, 0); }, delegate(float a) { float u = a * 10; int j = (int)u; u -= j; float corpo = .034f + .022f * R.S(.1f, .85f, a); return corpo * (.80f + .24f * R.S(0, .5f, u) - .26f * R.S(.82f, 1, u) * (a < .985f ? 1 : 0)) * (1 - .7f * R.S(.95f, 1, a)); }, delegate(float a) { return V3.Mix(V3.Mix(Mogno, Escuro, .45f), new V3(.30, .20, .12), R.S(.2f, 1, a) * .75f); }, G(100), G(10), 0, .32f);
            fl.Pelos(Q(700), .0030f, PeloCor, 61, PeloPerna(.036f, .9f, 0)); pecas[(int)Peca.Flagelo] = fl;
        }
    }

    /// <summary>Uma formiga viva: onde está, como pisa e o que carrega.</summary>
    sealed class Formiga
    {
        public readonly Modelo mod; public V3 pos, n = new V3(0, 1, 0), f = new V3(1, 0, 0), tinta = new V3(1, 1, 1); public float escala = 1, fase, vel, semente, altura = 1.95f, abaixa, ergue, gasterBaixo, estreito, abre = .25f, tempo, mexeCabeca = 1, peso, chao; public Pose cabeca, corpo;
        public readonly V3[] joelhos = new V3[6]; readonly V3[] pe = new V3[6], de = new V3[6], ate = new V3[6]; public V3 Pe(int i) { return pe[i]; } 
        /// <summary>O pé que se vê: sempre do seu lado do corpo e nunca acima das costas, mesmo quando o apoio mais próximo está no teto ou na parede de trás.</summary>
        public V3 Apoia(int i) { V3 l = pe[i] - pos, z = V3.Cruz(f, n).N * Lado(i); float a = V3.Ponto(l, f) / escala, b = V3.Ponto(l, n) / escala, c = V3.Ponto(l, z) / escala, x = Apoio[Par(i)].x; c = Math.Max(c, 1.7f - 1.1f * estreito); a = R.Cl(a, x - 3.6f, x + 3.6f); b = R.Cl(b, -2.4f, 1.3f + .6f * Math.Max(0, c - 2.2f)); return pos + (f * a + n * b + z * c) * escala; } public bool NoAr(int i) { return ar[i]; } public float esticaMin = 9, esticaMax, ondeEstica; public int pernas, esticadas; readonly bool[] ar = new bool[6]; readonly float[] prog = new float[6]; bool pronta;
        // apoio de cada pé em relação ao corpo: frente, meio e trás
        static readonly V3[] Apoio = { new V3(3.3, 0, 2.7), new V3(-.15, 0, 4.25), new V3(-5.0, 0, 3.5) }; const float Passada = 4.6f, Apoiado = .60f;
        public Formiga(Modelo m, float escala, int semente) { mod = m; this.escala = escala; this.semente = semente; Random r = new Random(semente); fase = (float)r.NextDouble(); tempo = (float)r.NextDouble() * 50; float c = .86f + .28f * (float)r.NextDouble(); tinta = new V3(c, c * (.94 + .12 * r.NextDouble()), c * (.92 + .16 * r.NextDouble())); }
        /// <summary>Troca a identidade de um corpo emprestado: tom da casca e jeito de olhar em volta.</summary>
        public void Semear(int s) { semente = s; float a = R.Acaso(s, 1, 7), b = R.Acaso(s, 2, 7), d = R.Acaso(s, 3, 7), c = .86f + .28f * a; tinta = new V3(c, c * (.94 + .12 * b), c * (.92 + .16 * d)); }
        /// <summary>Põe a formiga em um chão plano, com o passo na fase pedida. Serve para meia distância e para quem está em folha ou caule.</summary>
        public void Plano(V3 p, V3 nn, V3 ff, float fa, float v, int solto)
        {
            pos = p; n = nn; f = (ff - nn * V3.Ponto(ff, nn)).N; fase = fa; vel = v; chao = 0; float anda = R.Cl(v / 3, .12f, 1); for (int i = 0; i < 6; i++) { float q = fa + Grupo(i); q -= (float)Math.Floor(q); V3 a = Apoio[Par(i)]; a.z *= Lado(i) * (1 - .72f * estreito); a.y = -.9f * estreito; if (q < Apoiado) a.x += (Apoiado * .5f - q) * Passada; else { float u = (q - Apoiado) / (1 - Apoiado); a.y += (float)Math.Sin(u * Math.PI) * .62f * anda; u = u * u * (3 - 2 * u); a.x += (u - .5f) * Apoiado * Passada; } pe[i] = Local(a, pos, f); } pronta = false;
        }
        /// <summary>Em voo, as pernas pendem.</summary>
        public void Pender() { for (int i = 0; i < 6; i++) { V3 a = Apoio[Par(i)]; pe[i] = Local(new V3(a.x * .62f + .25f * On(1.3f, 30 + i), .10f + .3f * On(1.1f, 40 + i), a.z * .42f * Lado(i)), pos, f); } }
        public void Recolher() { for (int i = 0; i < 6; i++) { V3 a = Apoio[Par(i)]; pe[i] = Local(new V3(a.x * .34f, 1.0f + .3f * (i & 1), a.z * .30f * Lado(i)), pos, f); } }
        /// <summary>Vai para onde o corpo está agora. O pé apoiado fica parado no mundo; só o que está no ar se move.</summary>
        public void Seguir(float dt, Superficie s, V3 p, V3 nn, V3 ff, float fa, float v)
        {
            tempo += dt; if (s == null) { float t0 = tempo; Plano(p, nn, ff, fa, v, 1); tempo = t0; return; } bool longe = (p - pos).Tam > 3 * escala; pos = p; n = nn; f = (ff - nn * V3.Ponto(ff, nn)).N; fase = fa; vel += (v - vel) * Math.Min(1, dt * 7);
            if (!pronta || longe) { chao = 0; for (int i = 0; i < 6; i++) { float q = fase + Grupo(i); q -= (float)Math.Floor(q); pe[i] = Pisar(s, i, q < Apoiado ? (Apoiado * .5f - q) * Passada : 0, pos, 0); de[i] = ate[i] = pe[i]; ar[i] = false; } pronta = true; }
            Pernas(dt, s, .25f + .75f * R.Cl(vel / 3, 0, 1)); for (int i = 0; i < 6; i++) if (!ar[i]) { V3 a = Apoio[Par(i)]; a.z *= Lado(i); if ((pe[i] - Local(a, pos + n * chao, f)).Tam > 3.1f * escala) { V3 b = Pisar(s, i, 0, pos, .2f); pe[i] = V3.Mix(pe[i], b, Math.Min(1, dt * 11)); } }
        }
        static int Par(int i) { return i / 2; }            // 0 frente, 1 meio, 2 trás
        static int Lado(int i) { return i % 2 == 0 ? 1 : -1; }
        static float Grupo(int i) { return (Par(i) + (i % 2)) % 2 == 0 ? 0 : .5f; }   // trípodes alternados
        V3 Local(V3 a, V3 onde, V3 frente) { V3 z = V3.Cruz(frente, n).N; return onde + frente * (a.x * escala) + n * (a.y * escala) + z * (a.z * escala); }

        /// <summary>Procura onde pisar: se o ponto natural cai no vazio ou longe demais, tenta mais perto do corpo.</summary>
        V3 Pisar(Superficie s, int i, float adiante, V3 onde, float sobe)
        {
            V3 p = onde; float melhor = 1e9f; foreach (float e in new[] { 1f, .84f, .68f, .52f, .36f }) { V3 a = Apoio[Par(i)]; a.z *= Lado(i) * e; a.x = a.x * (.4f + .6f * e) + adiante; V3 l = Local(a, onde, f), q = s.Projetar(l + n * sobe, n); float erro = Math.Abs(s.D(q)) * 6 + Math.Max(0, (q - l).Tam - 1.1f * escala) + 3 * Math.Max(0, (q - (onde + n * (altura * escala + chao) + f * (mod.quadril[Par(i)].x * escala))).Tam - .93f * escala * (mod.femur[Par(i)] + mod.tibia[Par(i)] + mod.tarso[Par(i)])); V3 m = (q - onde) * (1 / escala); float cz = V3.Ponto(m, V3.Cruz(f, n).N) * Lado(i); erro += 2 * Math.Max(0, .8f - cz) + 2 * Math.Max(0, V3.Ponto(m, n) - 1.2f - .6f * Math.Max(0, cz - 2.2f)); if (erro < melhor) { melhor = erro; p = q; } if (erro < .3f) break; } return p;
        }
        public void Assentar(Superficie s) { pos = s.ProjetarBase(pos, n); V3 m = s.NormalBase(pos, 1.6f * escala); chao = 0; n = m; f = (f - n * V3.Ponto(f, n)).N; for (int i = 0; i < 6; i++) { float p = (fase + Grupo(i)) % 1; pe[i] = Pisar(s, i, p < Apoiado ? (Apoiado * .5f - p) * Passada : 0, pos, 0); de[i] = ate[i] = pe[i]; ar[i] = false; } pronta = true; }
        /// <summary>Avança o tempo. O pé apoiado fica parado no mundo; só o pé no ar se move. É isso que impede o deslize.</summary>
        public void Avancar(float dt, Superficie s, V3 rumo, float velocidade)
        {
            if (!pronta) Assentar(s); tempo += dt; vel = velocidade; if (vel > .01f)
            {
                rumo = rumo - n * V3.Ponto(rumo, n); if (rumo.Tam > .001f) f = (f + rumo.N * Math.Min(1, dt * 3.2f)).N; pos = s.ProjetarBase(pos + f * (vel * dt), n); V3 m = s.NormalBase(pos, 1.7f * escala); n = (n + m * Math.Min(1, dt * 7)).N; f = (f - n * V3.Ponto(f, n)).N; fase += vel * dt / (Passada * escala);
            }
            Pernas(dt, s, 1);
        }
        void Pernas(float dt, Superficie s, float alto)
        {
            // a altura do corpo acompanha a média dos pés que estão no chão
            float h = 0; int nh = 0; for (int i = 0; i < 6; i++) if (!ar[i]) { h += V3.Ponto(pe[i] - pos, n); nh++; } if (nh > 0) chao += (R.Cl(h / nh, -.9f, .9f) - chao) * Math.Min(1, dt * 6);
            float durAr = (1 - Apoiado) * Passada * escala / Math.Max(1, vel);
            for (int i = 0; i < 6; i++)
            {
                float p = fase + Grupo(i); p -= (float)Math.Floor(p); if (p < Apoiado) { if (ar[i]) { pe[i] = ate[i]; ar[i] = false; } continue; } float q = (p - Apoiado) / (1 - Apoiado); if (!ar[i]) { ar[i] = true; de[i] = pe[i]; }
                ate[i] = Pisar(s, i, Passada * Apoiado * .5f, pos + f * (vel * durAr * (1 - q)), .4f); float u = q * q * (3 - 2 * q); pe[i] = V3.Mix(de[i], ate[i], u) + n * ((float)Math.Sin(q * Math.PI) * .62f * alto * escala); prog[i] = q;
            }
        }
        float On(float v, float k) { return R.Ruido(tempo * v, semente * 3.7f + k, k * 1.3f); }
        public delegate void Saida(Peca p, Pose m, V3 tinta, float semente);
        public void Montar(Saida sai)
        {
            float anda = R.Cl(vel / 12, 0, 1); double b = fase * Math.PI * 4; V3 z0 = V3.Cruz(f, n).N; Pose base0 = new Pose(f, n, z0, pos + n * ((altura - abaixa) * escala + chao + (float)Math.Sin(b) * .055f * escala * anda));
            corpo = (base0 * Pose.GiraY(On(1.3f, 1) * .05 + Math.Sin(fase * Math.PI * 2) * .035 * anda)) * Pose.GiraZ(.04 + On(.9f, 2) * .03 + abaixa * .06); Pose c = corpo.Escala(escala); sai(Peca.Torax, c, tinta, semente);
            // cabeça inclinada para baixo, olhando em volta
            cabeca = c * Pose.Em(mod.pescoco) * Pose.GiraY(On(.8f, 3) * .22 * mexeCabeca) * Pose.GiraZ(-.62 + ergue - abaixa * .12 + On(1.1f, 4) * .10 * mexeCabeca) * Pose.GiraX(On(.7f, 5) * .08 * mexeCabeca + peso * (.055 * Math.Sin(fase * Math.PI * 2) + .05 * On(.8f, 21))) * Pose.GiraZ(peso * (.022 * Math.Sin(b + .8) + .03 * On(1.1f, 22))); sai(Peca.Cabeca, cabeca, tinta, semente);
            float ab = abre + .06f * (1 - peso) * On(2.1f, 6); V3 m = mod.mandibula; sai(Peca.MandibulaE, cabeca * Pose.Em(m) * Pose.GiraX(.42) * Pose.GiraY(-ab), tinta, semente); sai(Peca.MandibulaD, cabeca * Pose.Em(m.EspelhoZ) * Pose.GiraX(-.42) * Pose.GiraY(ab), tinta, semente);
            Pose ci = c * Pose.Em(mod.cintura) * Pose.GiraZ(-.06 + On(.8f, 7) * .04) * Pose.GiraY(On(.6f, 8) * .06); sai(Peca.Cintura, ci, tinta, semente); sai(Peca.Gaster, ci * Pose.Em(new V3(-1.24, .08, 0)) * Pose.GiraZ(.20 + gasterBaixo + On(.7f, 9) * .06 + Math.Sin(b) * .015 * anda), tinta, semente);
            for (int s = -1; s <= 1; s += 2)
            {
                V3 a = mod.antena; a.z *= s; float o = s * 7; V3 dir = new V3(.62 + On(1.7f, 10 + o) * .22, .28 + On(1.9f, 11 + o) * .26, s * (.80 + On(1.5f, 12 + o) * .18)).N; Pose es = cabeca * Pose.Osso(a, a + dir, new V3(0, 1, 0)); sai(Peca.Escapo, es, tinta, semente);
                V3 cot = es.P(new V3(mod.escapo * .985, .005, 0)); V3 alvo = (f * (.95f + On(2.3f, 13 + o) * .25f) - n * (.62f + On(2.7f, 14 + o) * .42f) + z0 * (s * (.12f + On(2.1f, 15 + o) * .30f))).N; Pose fl = Pose.Osso(cot, cot + alvo, n).Escala(escala); sai(Peca.Flagelo, fl, tinta, semente);
            }
            for (int i = 0; i < 6; i++) Perna(i, c, sai);
        }
        void Perna(int i, Pose c, Saida sai)
        {
            int k = Par(i); V3 h = mod.quadril[k]; h.z *= Lado(i); V3 q = c.P(h), alvo = Apoia(i) + n * (.035f * escala); float a = mod.femur[k] * escala, b = mod.tibia[k] * escala, t = mod.tarso[k] * escala;
            V3 fora = q - alvo; V3 la = V3.Cruz(f, n).N * Lado(i), plano = fora - n * V3.Ponto(fora, n); plano = plano - la * Math.Max(0, .9f * escala + V3.Ponto(plano, la));   /* a perna sempre abre para o seu lado, mesmo com o pé embaixo do corpo */ float dist = plano.Tam; V3 para = plano * (1 / Math.Max(.001f, dist)); float sobe = k == 0 ? .78f : .76f; /* canela e pé seguem quase na mesma linha, para fora */ V3 torn = alvo + (para * (float)Math.Sqrt(1 - sobe * sobe) + n * sobe) * t; V3 d = torn - q; float dd = d.Tam, max = (a + b) * .992f, min = Math.Abs(a - b) + .12f;
            if (dd > max) { d = d * (max / dd); torn = q + d; dd = max; } else if (dd < min) { d = d * (min / Math.Max(.001f, dd)); torn = q + d; dd = min; }
            V3 u = d * (1 / dd), polo = n + la * (.35f + 2.2f * R.Cl(1 - dd / max, 0, .8f)) - para * .12f;   /* quanto mais dobrada, mais aberta */ polo = (polo - u * V3.Ponto(polo, u)).N; float x = (a * a - b * b + dd * dd) / (2 * dd), alt = (float)Math.Sqrt(Math.Max(0, a * a - x * x)); V3 joelho = q + u * x + polo * alt; joelhos[i] = joelho;
            sai((Peca)((int)Peca.Femur0 + k), Pose.Osso(q, joelho, polo).Escala(escala), tinta, semente); sai((Peca)((int)Peca.Tibia0 + k), Pose.Osso(joelho, torn, polo).Escala(escala), tinta, semente);
            float real = (alvo - torn).Tam / t; esticaMin = Math.Min(esticaMin, real); esticaMax = Math.Max(esticaMax, real); pernas++; if (real > 1.35f) { esticadas++; ondeEstica = pos.x; } Pose ta = Pose.Osso(torn, alvo, n); sai((Peca)((int)Peca.Tarso0 + k), ta.Escala(escala * Math.Min(real, 1.25f), escala, escala), tinta, semente);
        }
    }
}

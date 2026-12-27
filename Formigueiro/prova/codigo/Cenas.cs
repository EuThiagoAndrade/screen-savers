// As cenas da prova: o subsolo cortado, a trilha à noite e uma bancada para examinar o modelo.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    /// <summary>As malhas da formiga já na placa.</summary>
    sealed class CorpoGpu
    {
        public readonly Modelo mod; readonly Lote[] l = new Lote[(int)Peca.Total], leve = new Lote[(int)Peca.Total];
        public CorpoGpu(Pintor p, float soldado) { Modelo m = null, b = null; System.Threading.Tasks.Parallel.Invoke(delegate { m = new Modelo(soldado, 1); }, delegate { b = new Modelo(soldado, 2.4f); }); mod = m; for (int i = 0; i < l.Length; i++) { l[i] = p.Novo(m.pecas[i]); leve[i] = p.Novo(b.pecas[i]); l[i].magro = leve[i]; } }
        public void Desenhar(Formiga f, Olhar o) { float px = o.zoom * 2 * f.escala * (o.alvo - o.olho).Tam / Math.Max(1, (f.pos - o.olho).Tam); Lote[] usa = px < 17 ? leve : l; f.Montar(delegate(Peca q, Pose m, V3 t, float s) { usa[(int)q].Por(m, t, s); }); o.Mancha(f.corpo.P(new V3(0, 0, 0)) , .75f * f.escala); o.Mancha(f.cabeca.P(new V3(1.2, 0, 0)), .95f * f.escala); o.Mancha(f.corpo.P(new V3(-3.4, 0, 0)), .95f * f.escala); }
    }
    abstract class Cena
    {
        public readonly List<Andante> gente = new List<Andante>(); public Superficie chaoDaCena; protected float fx, seg0 = -46, seg1 = 28; Andante seguida; float troca;
        /// <summary>A câmera acompanha uma formiga por alguns segundos e depois passa para outra.</summary>
        protected void Seguir(float dt) { troca -= dt; if (seguida == null || troca < 0 || seguida.f.pos.x < seg0 || seguida.f.pos.x > seg1) { float m = 1e9f; Andante novo = null; foreach (Andante a in gente) { float x = a.f.pos.x; if (a.trilho != 0 || a == seguida || x < seg0 + 4 || x > seg1 - 4) continue; float k = Math.Abs(x - fx) - (a.carga > 0 ? 40 : 0) + (a.sentido > 0 && x > seg1 - 25 || a.sentido < 0 && x < seg0 + 25 ? 30 : 0); if (k < m) { m = k; novo = a; } } if (novo != null) { seguida = novo; troca = 16; } } if (seguida != null) fx += R.Cl((seguida.f.pos.x + seguida.sentido * (seguida.vel / .9f + 3) - fx) * (1 - (float)Math.Exp(-dt * .9f)), -20 * dt, 20 * dt); }
        public void Cortar() { troca = -1; Seguir(0); if (seguida != null) fx = seguida.f.pos.x + seguida.sentido * 3; }
        /// <summary>Quem alcança outra na mesma faixa diminui o passo, sem nunca parar.</summary>
        protected float Folga(Andante a, float livre) { float g = 99; foreach (Andante b in gente) { if (b == a || b.trilho != a.trilho || b.sentido != a.sentido) continue; float x = (b.f.pos.x - a.f.pos.x) * a.sentido; if (x > 0 && x < 40) g = Math.Min(g, (b.f.pos - a.f.pos).Tam); } return .45f + .55f * R.S(livre - 4, livre + 3, g); }
        public abstract void Avancar(float dt); public abstract Olhar Desenhar(float zoom, float asp); protected static float Meio(float zoom) { return 1080f / (zoom * 2) / 2; }   // metade da altura do quadro, em mm: 1 vez = 2 pontos por mm
    }

    sealed class Plano : Superficie { public override float D(V3 p) { return p.y - .10f * R.Fbm(new V3(p.x, 0, p.z), .35f, 3); } }
    sealed class Bancada : Cena
    {
        readonly Plano chao = new Plano(); readonly CorpoGpu a; readonly Formiga f; readonly Lote piso; public float giro, incl; float t;
        public Bancada(Pintor p, float soldado, float giro, float incl) { this.giro = giro; this.incl = incl; a = new CorpoGpu(p, soldado); f = new Formiga(a.mod, 1, 3) { pos = new V3(1, 0, 0) }; f.mexeCabeca = .3f; piso = p.Novo(Malhas.Grade(chao, -40, 40, -40, 40, .4f, 1, 26, 0)); }
        public override void Avancar(float dt) { t += dt; f.Avancar(dt, chao, new V3(1, 0, 0), 0); }
        public override Olhar Desenhar(float zoom, float asp)
        {
            Olhar o = new Olhar { tempo = t, zoom = zoom, cena = 0 }; float d = Meio(zoom) / o.meio; o.alvo = new V3(.6, 1.9, 0); o.olho = o.alvo + new V3(Math.Sin(giro) * Math.Cos(incl), Math.Sin(incl), Math.Cos(giro) * Math.Cos(incl)) * d; o.foco = d; o.areaSombra = 20; o.luz = new V3(.35, .8, .55); o.saturacao = .86f; o.abertura = .10f; o.nevoa = new V3(.02, .012, .008); a.Desenhar(f, o); piso.Por(Pose.Zero, new V3(1, 1, 1), 0); return o;
        }
    }

    /// <summary>Uma formiga em um caminho que ela percorre sem parar, com o que leva na boca.</summary>
    sealed class Andante { public Formiga f; public int sentido, trilho, carga; public float faixa, vel, giraFolha, rolaFolha, tamFolha, pausa; public int folha; }

    // ------------------------------------------------------------------------ subsolo
    /// <summary>Barranco cortado de frente, com duas galerias abertas que somem no escuro.</summary>
    sealed class Barranco : Superficie
    {
        public static float Eixo(int g, float x) { return g == 0 ? .10f * x + 3.0f * (float)Math.Sin(x * .055 + .5) : -28 - .13f * x + 2.4f * (float)Math.Sin(x * .07 + 2); }
        public static float Fundo(int g, float x) { return g == 0 ? -3.0f - 17 * R.S(22, 46, x) - 9 * R.S(-64, -98, x) : -3.2f - 17 * R.S(-22, -46, x) - 8 * R.S(64, 98, x); }
        static float Galeria(int g, V3 p, float w) { float y = p.y - Eixo(g, p.x), z = p.z - Fundo(g, p.x), ry = 5.8f + .9f * R.Ruido(p.x * .11f, g * 9, 0) + w, rz = 9.2f + w; float e = (float)Math.Sqrt(y * y / (ry * ry) + z * z / (rz * rz)); return Math.Max((e - 1) * ry, -(y + 3.5f) * .9f); }
        static float Liso(V3 p) { float w = 1.1f * R.Ruido(p.x * .16f, p.y * .2f, p.z * .16f + 40), g = Math.Min(Galeria(0, p, w), Galeria(1, p, w)), frente = p.z - 1.5f * R.Fbm(new V3(p.x, p.y, 3), .055f, 2); return -R.Une(-frente, g, 1.3f); }
        public override float Base(V3 p) { return Liso(p); }
        public override float D(V3 p)
        {
            float d = Liso(p); if (Math.Abs(d) > 2.6f) return d;
            // lascas e degraus na face cortada, mais lisos no piso, que é batido de tanto passar
            float piso = R.S(1.6f, .3f, Math.Abs(Math.Min(Math.Abs(p.y - Eixo(0, p.x) + 3.5f), Math.Abs(p.y - Eixo(1, p.x) + 3.5f)))) * R.S(1.5f, -1.5f, p.z), k = 1 - .72f * piso; float r1 = Math.Abs(R.Ruido(p.x * .17f + .9f * R.Ruido(p.y * .13f, 5, p.x * .1f), p.y * .19f + 1.1f * R.Ruido(p.x * .09f, 2, 1), p.z * .2f)), fu = p.x * .062f + p.y * .043f, fv = p.y * .070f - p.x * .049f, fenda = R.S(-2.2f, -.6f, p.z) * R.S(.028f + .024f * R.Ruido(p.x * .12f, p.y * .12f, 9), .004f, Math.Abs(R.Ruido(fu + .30f * R.Ruido(p.x * .21f, p.y * .21f, 8), fv + .30f * R.Ruido(p.x * .23f, p.y * .19f, 14), 3) +   .16f * R.Ruido(p.x * .17f - p.y * .11f, p.y * .15f + p.x * .1f, 5))) * R.S(.22f, .50f, R.Ruido(p.x * .031f + 4, p.y * .037f, 21)), r2 = R.Fbm(p, .55f, 3), r3 = Math.Abs(R.Ruido(p.x * .75f + 9, p.y * .95f, p.z * .75f));
            return d + k * (1.3f * fenda + 1.05f * (r1 - .28f) + .34f * r2 + .17f * (r3 - .25f)) + .05f * R.Ruido(p.x * 3.3f, p.y * 3.3f, p.z * 3.3f);
        }
    }
    sealed class Subsolo : Cena
    {
        readonly Barranco s = new Barranco(); readonly CorpoGpu corpo; readonly Lote terra, raizes; readonly Lote grao; readonly Cascalho casc; float t;
        public Subsolo(Pintor p, CorpoGpu corpo)
        {
            chaoDaCena = s; this.corpo = corpo; Malha m = Malha.Extrair(s.D, new V3(-100, -64, -28), new V3(98, 52, 4.5f), .36f, delegate(V3 q, V3 n, out V3 c, out float b, out int k) { k = 3; b = 0; float um = R.S(.1f, .8f, R.Fbm(q, .045f, 2)); c = V3.Mix(new V3(1, 1, 1), new V3(.66, .58, .58), um * .7f); float e = R.S(26, 44, q.y + 4 * R.Ruido(q.x * .09f, 0, 0)); c = V3.Mix(c, new V3(.45, .50, .58), e); }, .45f);
            for (int i = 0; i < m.NumV; i++) { m.v[i * Malha.Campos + 12] = 0; m.v[i * Malha.Campos + 13] = 30; } terra = p.Novo(m); Random r = new Random(4); Malha z = new Malha();
            for (int i = 0; i < 46; i++) { V3 q = new V3(r.NextDouble() * 150 - 75, r.NextDouble() * 86 - 41, 2), n = new V3(0, 0, 1); q = Ate(q, new V3(0, 0, -1)); if (q.z < -6) continue; n = s.Normal(q, .4f); Malhas.Raiz(z, s, q, new V3(r.NextDouble() - .5, -.5 - r.NextDouble() * .4, .15), n, .10f + .22f * (float)Math.Pow(r.NextDouble(), 2.2), 6 + 17 * (float)r.NextDouble(), r, 2); }
            for (int i = 0; i < 16; i++) { float x = (float)r.NextDouble() * 110 - 60; int g = i % 3 == 2 ? 1 : 0; V3 q = Ate(new V3(x, Barranco.Eixo(g, x), Barranco.Fundo(g, x) + 1.5 + 2.5 * r.NextDouble()), new V3(0, 1, 0)); Malhas.Raiz(z, s, q, new V3(r.NextDouble() - .5, -1, .3), s.Normal(q, .4f), .07f + .12f * (float)r.NextDouble(), 2.5f + 5 * (float)r.NextDouble(), r, 1); }
            raizes = p.Novo(z); grao = p.Novo(Malhas.Pedra(5, true, .05f)); casc = new Cascalho(p);
            for (int i = 0; i < 5200; i++) { V3 q = Ate(new V3(r.NextDouble() * 170 - 85, r.NextDouble() * 96 - 48, 3), new V3(0, 0, -1)); if (q.z < -14) continue; bool pedra = r.NextDouble() < .42; float ra = (.10f + .62f * (float)Math.Pow(r.NextDouble(), 5)) * (pedra ? 1.15f : 1); casc.Por(q, s.Normal(q, .3f), ra, pedra ? 1 : 0, pedra ? Cascalho.CorPedra(r) : Cascalho.CorTorrao(r), r); }
            for (int i = 0; i < 1700; i++) { int g = i % 3 == 2 ? 1 : 0; float x = (float)r.NextDouble() * 170 - 85, lado = (float)r.NextDouble() * 9 - 6; V3 q = Ate(new V3(x, Barranco.Eixo(g, x), Barranco.Fundo(g, x) + lado), new V3(0, -1, 0)); bool canto = lado < -3.8f || lado > 2.4f; float ra = canto ? .12f + .85f * (float)Math.Pow(r.NextDouble(), 3.2) : .07f + .16f * (float)Math.Pow(r.NextDouble(), 2); bool pedra = r.NextDouble() < .25; casc.Por(q, s.Normal(q, .3f), ra, pedra ? 1 : 0, pedra ? Cascalho.CorPedra(r) : Cascalho.CorTorrao(r), r); }
            Por(0, -1, 14, 2.7f, 11.5f, .90f, 1, 1); Por(0, 1, -11, -2.6f, 13, .84f, 0, 2); Por(0, -1, 33, 2.7f, 11.5f, .86f, 0, 3); Por(0, 1, -44, -2.6f, 13, .95f, 0, 4); Por(0, -1, -30, 2.7f, 11.5f, .82f, 1, 5); Por(1, -1, 6, 2.7f, 12, .85f, 0, 6); Por(1, 1, 26, -2.6f, 12, .9f, 0, 7); Por(1, -1, 48, 2.7f, 12, .88f, 1, 8); Por(0, -1, -62, 2.7f, 11.5f, .92f, 0, 9); Por(0, 1, -74, -2.6f, 13, .8f, 0, 10); Por(1, 1, -14, -2.6f, 12, .86f, 0, 11); Por(1, -1, 74, 2.7f, 12, .9f, 0, 12);
        }
        V3 Ate(V3 p, V3 d) { for (int i = 0; i < 90; i++) { float k = s.D(p); if (k < .02f) break; p = p + d * Math.Min(1.2f, k * .6f); } return p; }
        void Por(int tr, int sen, float x, float faixa, float v, float e, int carga, int sem) { Formiga f = new Formiga(corpo.mod, e, sem) { f = new V3(sen, 0, 0) }; f.pos = new V3(x, Barranco.Eixo(tr, x) - 3.5f, Barranco.Fundo(tr, x) + faixa); f.tinta = f.tinta * 1.18f; if (carga == 1) { f.abre = .62f; f.mexeCabeca = .35f; } gente.Add(new Andante { f = f, sentido = sen, trilho = tr, faixa = faixa, vel = v, carga = carga }); }
        public override void Avancar(float dt)
        {
            t += dt; foreach (Andante a in gente)
            {
                float x = a.f.pos.x, nx = x + a.sentido * 5; V3 alvo = new V3(nx, Barranco.Eixo(a.trilho, nx) - 3.5f, Barranco.Fundo(a.trilho, nx) + a.faixa + 1.1f * R.Ruido(x * .09f, a.f.semente, 0)); float v = a.vel * (1 + .25f * R.Ruido(t * .35f, a.f.semente * 5, 0)) * Folga(a, 14); a.f.Avancar(dt, s, alvo - a.f.pos, v);
                float lim0 = a.trilho == 0 ? -90 : -44, lim1 = a.trilho == 0 ? 43 : 90; if (a.sentido > 0 && x > lim1 || a.sentido < 0 && x < lim0) { float n = a.sentido > 0 ? lim0 : lim1; a.f.pos = new V3(n, Barranco.Eixo(a.trilho, n) - 3.5f, Barranco.Fundo(a.trilho, n) + a.faixa); a.f.f = new V3(a.sentido, 0, 0); a.f.n = new V3(0, 1, 0); a.f.Assentar(s); }
            }
            Seguir(dt);
        }
        public override Olhar Desenhar(float zoom, float asp)
        {
            Olhar o = new Olhar { tempo = t, zoom = zoom, cena = 0 }; float d = Meio(zoom) / o.meio, cx = (zoom < 9 ? 0 : fx) + 1.2f * (float)Math.Sin(t * .10), cy = zoom < 9 ? -6 : Barranco.Eixo(0, cx) - 1.2f; o.alvo = new V3(cx, cy, -3); double inc = .30, gi = -.10 + .03 * Math.Sin(t * .07); o.olho = o.alvo + new V3(Math.Sin(gi) * Math.Cos(inc), Math.Sin(inc), Math.Cos(gi) * Math.Cos(inc)) * d; o.foco = d - .5f; o.Mirar(asp); o.areaSombra = Math.Min(100, Meio(zoom) * asp * 1.25f + 14); o.tamLuz = .20f; o.luz = new V3(-.40, .66, .82); o.corLuz = new V3(2.9, 2.78, 2.6); o.ceu = new V3(.58, .56, .56); o.solo = new V3(.24, .135, .095); o.rim = new V3(.75, .45, .10); o.corRim = new V3(.95, .93, .93); o.nevoa = new V3(.012, .005, .003); o.densidade = .008f; o.abertura = .045f; o.saturacao = .90f; o.vinheta = .45f; o.contraste = .18f;
            foreach (Andante a in gente) { if (!o.Ve(a.f.pos.x, a.f.pos.y, a.f.pos.z, 11)) continue; corpo.Desenhar(a.f, o); if (a.carga == 1) { V3 m = corpo.mod.mandibula; V3 c = a.f.cabeca.P(new V3(m.x + 1.0f, m.y - .30f, 0)); grao.Por(new Pose(a.f.cabeca.X, a.f.cabeca.Y, a.f.cabeca.Z, c).Escala(1.05f), new V3(1, .97, .95), a.f.semente); } }
            terra.Por(Pose.Zero, new V3(1, 1, 1), 0); raizes.Por(Pose.Zero, new V3(1, 1, 1), 0); casc.Desenhar(o); return o;
        }
    }

    // ------------------------------------------------------------------------ trilha à noite
    sealed class Terreiro : Superficie
    {
        /// <summary>Linha da trilha: passa de lado pela câmera e se afasta à direita.</summary>
        public static float Trilha(float x) { float u = x + 14; return u > 0 ? -.0105f * u * u : .0035f * u * u; }
        public override float D(V3 p) { V3 q = new V3(p.x, 0, p.z); float dt = Math.Abs(p.z - Trilha(p.x)) / (1 + .02f * Math.Max(0, p.x + 14)), fora = R.S(6, 20, dt); float h = -.9f * (1 - fora) + (.35f + .65f * fora) * (2.2f * R.Fbm(q, .035f, 2) + .55f * R.Fbm(q, .17f, 2)) + (.10f + .22f * fora) * R.Fbm(q, .7f, 3) + .03f * R.Ruido(q.x * 3, 0, q.z * 3); return (p.y - h) * .93f; }
        public V3 Chao(float x, float z) { V3 p = new V3(x, 0, z); for (int i = 0; i < 3; i++) p.y -= D(p); return p; }
    }
    sealed class Noite : Cena
    {
        readonly Terreiro s = new Terreiro(); readonly CorpoGpu corpo; readonly Lote chao, gotas; readonly Lote[] capim = new Lote[14], espiga = new Lote[3], folhas = new Lote[5], palha = new Lote[4]; readonly Cascalho casc; readonly List<Pose> pc = new List<Pose>(), pe = new List<Pose>(), pp = new List<Pose>(), pg = new List<Pose>(); readonly List<int> kc = new List<int>(); readonly List<V3> cc = new List<V3>(); float t;
        public Noite(Pintor p, CorpoGpu corpo)
        {
            chaoDaCena = s; this.corpo = corpo; seg0 = -30; seg1 = 27; chao = p.Novo(Malhas.Grade(s, -125, 150, -330, 78, .38f, 1, 27, .022f)); for (int i = 0; i < capim.Length; i++) capim[i] = p.Novo(Malhas.Capim(i)); for (int i = 0; i < 3; i++) espiga[i] = p.Novo(Malhas.Espiga(3 + i * 5)); for (int i = 0; i < folhas.Length; i++) folhas[i] = p.Novo(Malhas.Folha(i)); for (int i = 0; i < 4; i++) palha[i] = p.Novo(Malhas.Palha(i)); gotas = p.Novo(Malhas.Gota()); gotas.sombra = false; casc = new Cascalho(p); Random r = new Random(12);
            for (int i = 0; i < 6000; i++) { double u = r.NextDouble(); float z = 62 - 210 * (float)Math.Pow(u, 1.6), x = (float)(r.NextDouble() * 2 - 1) * (92 + Math.Max(0, -z) * .5f), dt = Math.Abs(z - Terreiro.Trilha(x)); float lim = dt < 7 ? .32f : 1.5f; bool pedra = r.NextDouble() < .38; float ra = .13f + lim * (float)Math.Pow(r.NextDouble(), 6) + .12f * (float)r.NextDouble(); casc.Por(s.Chao(x, z), new V3(0, 1, 0), ra, pedra ? 1 : 0, pedra ? Cascalho.CorPedra(r) : Cascalho.CorTorrao(r) * .85f, r); }
            // touceiras: as da frente emolduram, as do fundo fecham o horizonte
            float[] fix = { -47, -13, -60, -4, -41, -27, 47, -8, 60, -1, 68, -18, -72, 4, 58, -40, -30, -46 }; for (int i = 0; i < fix.Length; i += 2) Touceira(r, fix[i], fix[i + 1], 9 + r.Next(5), 1);
            for (int i = 0; i < 260; i++) { float z = -34 - 230 * (float)Math.Pow(r.NextDouble(), 1.4), x = (float)(r.NextDouble() * 2 - 1) * (70 - z * .75f); float dt = Math.Abs(x + 14 - (float)Math.Sqrt(Math.Max(0, -z / .0105f))); if (dt < 11 - z * .06f) continue; Touceira(r, x, z, 9 + r.Next(8), .9f); }
            for (int i = 0; i < 46; i++) { float x = (float)r.NextDouble() * 170 - 85, z = 30 - 100 * (float)r.NextDouble(); if (Math.Abs(z - Terreiro.Trilha(x)) < 7) continue; V3 c = s.Chao(x, z); pp.Add((Pose.Em(c + new V3(0, .25, 0)) * Pose.GiraY(r.NextDouble() * 6.28) * Pose.GiraZ(r.NextDouble() * .1 - .05)).Escala(9 + 24 * (float)r.NextDouble())); }
            for (int i = 0; i < 9; i++) { float x = -52 + i * 21 + 5 * (float)r.NextDouble(); Por(-1, x, 0, 9.6f, .92f + .16f * (float)r.NextDouble(), 2, i + 1, r); } for (int i = 0; i < 8; i++) Por(1, -80 + i * 27 + 8 * (float)r.NextDouble(), -6.2f, 13.5f, .62f + .26f * (float)r.NextDouble(), 0, i + 30, r);
        }
        void Touceira(Random r, float x, float z, int n, float esc)
        {
            float alt = (esc < 1 ? 16 + 34 * (float)r.NextDouble() : 40 + 48 * (float)r.NextDouble()) * (1 + Math.Max(0, -z - 60) * .004f); for (int i = 0; i < n; i++) { V3 b = s.Chao(x + 5 * (float)(r.NextDouble() - .5), z + 5 * (float)(r.NextDouble() - .5)); int k = r.Next(capim.Length); if (k % 7 == 6 && r.NextDouble() < .5) k--; float c = alt * (.35f + .75f * (float)r.NextDouble()); Pose p = (Pose.Em(b - new V3(0, 1, 0)) * Pose.GiraY(r.NextDouble() * 6.28) * Pose.GiraZ((r.NextDouble() - .5) * .8)).Escala(c, c, c * (.9f + .6f * (float)r.NextDouble())); pc.Add(p); kc.Add(k); float v = .75f + .5f * (float)r.NextDouble(); cc.Add(new V3(v * (.85 + .3 * r.NextDouble()), v, v * (.8 + .3 * r.NextDouble()))); if (z > -30 && r.NextDouble() < .8) for (int g = 0; g < 5; g++) { V3 d; V3 q = Malhas.PontoCapim(k, .3f + .68f * (float)r.NextDouble(), out d); pg.Add(Pose.Em(p.P(q) + new V3(0, .15, 0)).Escala(.11f + .17f * (float)Math.Pow(r.NextDouble(), 2))); } }
            if (r.NextDouble() < .34) { V3 b = s.Chao(x, z); float c = alt * (1.15f + .5f * (float)r.NextDouble()); pe.Add((Pose.Em(b) * Pose.GiraY(r.NextDouble() * 6.28)).Escala(c)); }
        }
        void Por(int sen, float x, float faixa, float v, float e, int carga, int sem, Random r) { Formiga f = new Formiga(corpo.mod, e, sem) { f = new V3(sen, 0, 0) }; f.pos = s.Chao(x, Terreiro.Trilha(x) + faixa); if (carga == 2) { f.abre = -.07f; f.mexeCabeca = .25f; f.ergue = .60f; f.peso = 1; } gente.Add(new Andante { f = f, sentido = sen, faixa = faixa, vel = v, carga = carga, folha = r.Next(folhas.Length), giraFolha = (float)r.NextDouble() * .16f - .08f, rolaFolha = (float)r.NextDouble() * .24f - .12f, tamFolha = 10.5f + 3.5f * (float)r.NextDouble() }); }
        public override void Avancar(float dt)
        {
            t += dt; foreach (Andante a in gente)
            {
                float x = a.f.pos.x, nx = x + a.sentido * 5; float incl = (float)Math.Sqrt(1 + Math.Pow((Terreiro.Trilha(x + 1) - Terreiro.Trilha(x - 1)) / 2, 2)); V3 alvo = new V3(nx, 0, Terreiro.Trilha(nx) + a.faixa * incl + 1.3f * R.Ruido(x * .07f, a.f.semente, 0)); alvo.y = a.f.pos.y; a.f.Avancar(dt, s, alvo - a.f.pos, a.vel * (1 + .22f * R.Ruido(t * .4f, a.f.semente * 5, 0)) * Folga(a, a.carga == 2 ? 21 : 14));
                if (a.sentido > 0 && x > 135 || a.sentido < 0 && x < -86) { float n = a.sentido > 0 ? -86 : 135; a.f.pos = s.Chao(n, Terreiro.Trilha(n) + a.faixa); a.f.f = new V3(a.sentido, 0, 0); a.f.n = new V3(0, 1, 0); a.f.Assentar(s); }
            }
            Seguir(dt);
        }
        /// <summary>A folha é presa pelo canto, entre as duas mandíbulas, e fica rígida em relação à cabeça.</summary>
        public Pose PoseFolha(Andante a) { V3 m = corpo.mod.mandibula, g = a.f.cabeca.P(new V3(m.x + .82f, m.y - .08f, 0)), x = -a.f.cabeca.X.N, y = a.f.cabeca.Y.N; return (new Pose(x, y, V3.Cruz(x, y), g) * Pose.GiraX(a.rolaFolha) * Pose.GiraY(a.giraFolha)).Escala(a.tamFolha); }
        public override Olhar Desenhar(float zoom, float asp)
        {
            Olhar o = new Olhar { tempo = t, zoom = zoom, cena = 1, meio = .36f }; bool perto = zoom >= 9; float d = Meio(zoom) / o.meio; float ax = (perto ? fx + 1 : 6) + 1.0f * (float)Math.Sin(t * .09); o.alvo = new V3(ax, zoom >= 16 ? 6.6f : perto ? 9.4f : 21, perto ? Terreiro.Trilha(ax) : 0); double inc = perto ? .16 : .12, gi = -.20 + .03 * Math.Sin(t * .06); o.olho = o.alvo + new V3(Math.Sin(gi) * Math.Cos(inc), Math.Sin(inc), Math.Cos(gi) * Math.Cos(inc)) * d; o.foco = d; o.Mirar(asp); o.areaSombra = zoom >= 16 ? 46 : perto ? 70 : 120; o.tamLuz = .15f; o.luz = new V3(-.42, .60, .80); o.corLuz = new V3(2.7, 2.62, 2.5); o.ceu = new V3(.17, .21, .28); o.solo = new V3(.085, .052, .038); o.rim = new V3(.50, .50, -.72); o.corRim = new V3(.55, .68, .90); o.nevoa = new V3(.0022, .0052, .0085); o.densidade = .0065f; o.abertura = .024f; o.desfoque = 26; o.saturacao = .90f; o.vinheta = .75f; o.contraste = .20f; o.exposicao = 1.5f;
            foreach (Andante a in gente)
            {
                if (!o.Ve(a.f.pos.x, a.f.pos.y + 5, a.f.pos.z, 16)) continue; corpo.Desenhar(a.f, o); if (a.carga != 2) continue; folhas[a.folha].Por(PoseFolha(a), new V3(.92, .86, 1.0) * (.9f + .02f * (a.f.semente % 9)), a.f.semente);
            }
            chao.Por(Pose.Zero, new V3(.82, .78, .78), 0); casc.Desenhar(o); for (int i = 0; i < pc.Count; i++) { Pose q = pc[i]; float alt = q.Y.Tam; if (!o.Ve(q.O.x, q.O.y + alt * .5f, q.O.z, alt * .8f + 4)) continue; float v = .025f * R.Ruido(t * .5f + q.O.x * .02f, q.O.z * .02f, 0); q.Y = q.Y + new V3(v, 0, v * .5f) * q.Y.Tam; capim[kc[i]].Por(q, cc[i], i * .37f); } for (int i = 0; i < pe.Count; i++) espiga[i % 3].Por(pe[i], new V3(1, 1, 1), i); for (int i = 0; i < pp.Count; i++) palha[i % 4].Por(pp[i], new V3(1, 1, 1), i); foreach (Pose g in pg) gotas.Por(g, new V3(1, 1, 1), 0); return o;
        }
    }
}

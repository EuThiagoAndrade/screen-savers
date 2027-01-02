// As formigas na tela: cada operária da colônia tem um corpo que caminha colado na terra, no fungo ou na folha, atrás da posição que a simulação lhe dá.
// Perto, as pernas pisam de verdade no relevo; a meia distância, em um plano; de longe, uma malha só, com o passo já gravado.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    /// <summary>O corpo de uma formiga no mundo em três dimensões. Guarda dois instantes, para o movimento ser contínuo entre dois passos da simulação.</summary>
    sealed class Bicho
    {
        public int id, semente, visto; public Casta casta; public float tam; public V3 p0, p1, n0 = new V3(0, 1, 0), n1 = new V3(0, 1, 0), f0 = new V3(1, 0, 0), f1 = new V3(1, 0, 0); public float a0, a1, vel; public Formiga corpo; public int usouCorpo, grau; public bool novo = true, fora, escondida; public float modo, fundo; public byte tarefa, carga, folha; public float px, alvoV, estreito; public bool solta, parada; public int especie; public float asas, voo, pondo; public V3 alvo, nAlvo, olha, rumo; public List<V3> trilho; public bool noTunel, trilhando; public Horta sobre; public V3 ponta, cauda, desvio; public int preso, terra, mexeu; public float rola0, rola1, deita0, deita1, querRola, querDeita, gira, claro = 1, puxa, vira; public V3 embalo, afasta; public float folhaT = 1;   // preso: há quantos passos o corpo não consegue chegar mais perto; folhaT: tamanho da folha que surge ou some nas mandíbulas
        public V3 P(float t) { return V3.Mix(p0, p1, t); } public V3 N(float t) { return V3.Mix(n0, n1, t).N; } public V3 F(float t) { return V3.Mix(f0, f1, t); }
    }

    /// <summary>As malhas de um tipo de formiga: completa, leve e as fases do passo em uma peça só.</summary>
    sealed class Casca
    {
        public readonly Modelo mod; public readonly int forma; public readonly Lote[] cheia = new Lote[(int)Peca.Total], media = new Lote[(int)Peca.Total], leve = new Lote[(int)Peca.Total], minima = new Lote[(int)Peca.Total], tosca = new Lote[(int)Peca.Total]; public const int Fases = 8; public readonly Lote[] longe = new Lote[Fases], pontinho = new Lote[Fases], migalha = new Lote[Fases];
        static Modelo Fazer(float soldado, int forma, float g) { return forma == 0 ? new Modelo(soldado, g) : new Modelo(forma, g); }
        /// <summary>Esculpir uma formiga custa meio segundo de todos os núcleos. O resultado fica guardado e serve até o programa mudar.</summary>
        public Casca(Pintor p, float soldado, int forma)
        {
            this.forma = forma; const int P = (int)Peca.Total; string nome = "forma" + forma + (soldado > 0 ? "s" : ""); mod = Fazer(soldado, forma, 0); Pronta[] q = Pronta.Ler(nome); if (q == null || q.Length != P * 5 + Fases * 3) { q = Esculpir(soldado, forma); Pronta[] g = q; System.Threading.ThreadPool.QueueUserWorkItem(delegate { Pronta.Guardar(nome, g); }); }
            Lote[][] onde = { cheia, media, leve, minima, tosca }; for (int k = 0; k < 5; k++) for (int i = 0; i < P; i++) onde[k][i] = p.Novo(q[k * P + i]); for (int i = 0; i < Fases; i++) { longe[i] = p.Novo(q[P * 5 + i]); pontinho[i] = p.Novo(q[P * 5 + Fases + i]); migalha[i] = p.Novo(q[P * 5 + Fases * 2 + i]); pontinho[i].magro = migalha[i]; longe[i].magro = p.economico ? migalha[i] : pontinho[i]; } for (int i = 0; i < P; i++) { minima[i].magro = tosca[i]; cheia[i].magro = leve[i]; media[i].magro = minima[i]; leve[i].magro = minima[i]; }
        }
        static Pronta[] Esculpir(float soldado, int forma)
        {
            const int P = (int)Peca.Total; float[] grao = { 1, 1.5f, 2.5f, 3.6f, 10.5f, 15 }; Modelo[] m = new Modelo[6]; Parallel.For(0, 6, i => { m[i] = Fazer(soldado, forma, grao[i]); }); Pronta[] q = new Pronta[P * 5 + Fases * 3];
            Parallel.For(0, q.Length, i => { if (i < P * 5) { q[i] = new Pronta(m[i / P].pecas[i % P]); return; } int k = i - P * 5; if (k >= Fases * 2) { q[i] = new Pronta(Resumir(m[5], (k % Fases) / (float)Fases)); return; } bool ponto = k >= Fases; q[i] = new Pronta(Assar(ponto ? m[5] : m[4], (k % Fases) / (float)Fases, ponto ? 2.3f : 1.5f)); }); return q;
        }
        /// <summary>A formiga de poucos pontos na tela: três bolotas e pernas de fita, com menos de duzentos triângulos.</summary>
        static Malha Resumir(Modelo mod, float fase)
        {
            Malha r = new Malha(); Formiga f = new Formiga(mod, 1, 5) { mexeCabeca = 0 }; f.tinta = new V3(1, 1, 1); f.Plano(new V3(0, 0, 0), new V3(0, 1, 0), new V3(1, 0, 0), fase, 12, 1);
            f.Montar(delegate(Peca q, Pose m, V3 t, float s)
            {
                if (q == Peca.MandibulaE || q == Peca.MandibulaD || q == Peca.Cintura) return; Malha o = mod.pecas[(int)q]; int n = o.NumV; if (n == 0) return; V3 a = o.P(0), b = a, cor = new V3(0, 0, 0); for (int i = 0; i < n; i++) { V3 p = o.P(i); a = new V3(Math.Min(a.x, p.x), Math.Min(a.y, p.y), Math.Min(a.z, p.z)); b = new V3(Math.Max(b.x, p.x), Math.Max(b.y, p.y), Math.Max(b.z, p.z)); int k = i * Malha.Campos; cor += new V3(o.v[k + 6], o.v[k + 7], o.v[k + 8]) * (1f / n); } V3 c = (a + b) * .5f, d = (b - a) * .5f; int tipo = (int)o.v[11];
                if (q >= Peca.Escapo) { for (int j = 0; j < 2; j++) { V3 lado = j == 0 ? m.Y * Math.Max(.13f, d.y * 1.1f) : m.Z * Math.Max(.13f, d.z * 1.1f), nn = (j == 0 ? m.Z : m.Y).N, p0 = m.P(new V3(a.x, c.y, c.z)), p1 = m.P(new V3(b.x, c.y, c.z)); int v = r.Vert(p0 - lado, nn, cor, .2f, 1, tipo, 0, 0); r.Vert(p0 + lado, nn, cor, .2f, 1, tipo, 0, 0); r.Vert(p1 + lado * .7f, nn, cor, .2f, 1, tipo, 0, 0); r.Vert(p1 - lado * .7f, nn, cor, .2f, 1, tipo, 0, 0); r.Tri(v, v + 1, v + 2); r.Tri(v, v + 2, v + 3); } return; }
                const int A = 6, H = 4; d = d * (q == Peca.Torax ? .80f : .96f); int v0 = r.NumV; for (int y = 0; y <= H; y++) for (int x = 0; x < A; x++) { double la = Math.PI * y / H, lo = Math.PI * 2 * x / A; V3 e = new V3(Math.Cos(la), Math.Sin(la) * Math.Cos(lo), Math.Sin(la) * Math.Sin(lo)); r.Vert(m.P(new V3(c.x + e.x * d.x, c.y + e.y * d.y, c.z + e.z * d.z)), (m.X * (e.x / d.x) + m.Y * (e.y / d.y) + m.Z * (e.z / d.z)).N, cor, .25f, 1, tipo, 0, 0); }
                for (int y = 0; y < H; y++) for (int x = 0; x < A; x++) { int i0 = v0 + y * A + x, i1 = v0 + y * A + (x + 1) % A; if (y > 0) r.Tri(i0, i1, i0 + A); if (y < H - 1) r.Tri(i1, i1 + A, i0 + A); }
            });
            return r;
        }
        static Malha Assar(Modelo mod, float fase, float grossa)
        {
            Malha r = new Malha(); Formiga f = new Formiga(mod, 1, 5) { mexeCabeca = 0 }; f.tinta = new V3(1, 1, 1); f.Plano(new V3(0, 0, 0), new V3(0, 1, 0), new V3(1, 0, 0), fase, 12, 1);
            f.Montar(delegate(Peca q, Pose m, V3 t, float s) { Malha o = mod.pecas[(int)q]; bool perna = q >= Peca.Escapo; if (perna) { m.Y = m.Y * grossa; m.Z = m.Z * grossa; } int v0 = r.NumV, n = o.iniPelo < 0 ? o.i.Count : o.iniPelo; float[] v = o.v.ToArray(); int nv = 0; for (int i = 0; i < n; i++) nv = Math.Max(nv, o.i[i] + 1); for (int i = 0; i < nv; i++) { int k = i * Malha.Campos; V3 p = m.P(new V3(v[k], v[k + 1], v[k + 2])), c = new V3(v[k + 3], v[k + 4], v[k + 5]), nn = (m.X * (c.x / V3.Ponto(m.X, m.X)) + m.Y * (c.y / V3.Ponto(m.Y, m.Y)) + m.Z * (c.z / V3.Ponto(m.Z, m.Z))).N; r.Vert(p, nn, new V3(v[k + 6], v[k + 7], v[k + 8]), v[k + 9], v[k + 10], (int)v[k + 11], 0, 0); } for (int i = 0; i < n; i++) r.i.Add(o.i[i] + v0); });
            return r;
        }
    }

    sealed partial class Palco
    {
        const float Tamanho = 8.2f; const int MaxPerto = 44, MaxMedio = 520;   // mm de uma cortadeira na escala 1
        Casca operaria, soldada; readonly Dictionary<int, Bicho> bichos = new Dictionary<int, Bicho>(); public readonly List<Bicho> ativos = new List<Bicho>(); int volta; Lote[] pedacos, pedacosLeves; Lote grao, bolinha; Interior dentro; long passoVisto = -1; bool modoCorte = true; public int quantasPerto, quantasMedias, quantasLonge;
        /// <summary>Atualiza os corpos a cada passo da simulação. Só cuida de quem pode aparecer.</summary>
        void Passear(Olhar o, bool corteAgora)
        {
            if (corteAgora != modoCorte) { bichos.Clear(); ativos.Clear(); modoCorte = corteAgora; passoVisto = -1; } if (passoVisto == c.passo) return; int pulou = passoVisto < 0 ? 1 : (int)Math.Min(20, c.passo - passoVisto); passoVisto = c.passo; volta++; ativos.Clear(); double dia = c.DiaAgora; float margem = 26;
            foreach (Obreira b in c.eco.gente)
            {
                if (b.nasce > dia || b.tarefa == (byte)Tarefa.Fora) continue; bool fora = b.lugar == 1; float x = Terreno.MmX(b.x), y = fora ? 0 : Terreno.MmY(b.y), z = fora ? Terreno.MmZ(b.y) : -8; V3? noPe = fora ? NoPe(b) : null; float sobe = noPe.HasValue ? noPe.Value.y : 0; if (!corteAgora && !fora && y < -34) continue; Bicho q; bool tem = bichos.TryGetValue(b.id, out q); if (!o.Ve(x, y + (fora ? 8 + sobe : 0), z, margem)) { if (tem) bichos.Remove(b.id); continue; }
                if (!tem) { bichos[b.id] = q = new Bicho { id = b.id, semente = b.semente, casta = b.casta }; float h = (b.semente >> 3 & 255) / 255f; q.modo = b.casta >= Casta.Cortadeira ? h < .52f ? 0 : h < .82f ? 1 : 2 : h < .80f ? 0 : h < .92f ? 1 : 2; q.fundo = (b.semente >> 11 & 255) / 255f; q.a1 = h * 7; } q.tam = b.tam; q.visto = volta; ativos.Add(q); q.solta = false; q.estreito = 0; q.tarefa = b.tarefa; if (q.novo) q.folhaT = 1; else if (b.carga == (byte)Carga.Folha) q.folhaT = q.carga == b.carga ? Math.Min(1, q.folhaT + .2f) : .2f; if (q.carga == (byte)Carga.Folha && b.carga == 0 && !q.novo && q.folhaT > .15f) q.folhaT -= .12f; else q.carga = b.carga; q.folha = b.folha; Alvo(q, b, fora, x, y, corteAgora, pulou);
            }
            Especiais(o, corteAgora, pulou);
            if (volta % 40 == 0) { List<int> l = new List<int>(); foreach (KeyValuePair<int, Bicho> kv in bichos) if (kv.Value.visto != volta && kv.Key != -1) l.Add(kv.Key); foreach (int k in l) bichos.Remove(k); }
            if (ativos.Count > 60) Parallel.For(0, ativos.Count, new ParallelOptions { MaxDegreeOfParallelism = Oficina.Linhas }, i => Mover(ativos[i])); else for (int i = 0; i < ativos.Count; i++) Mover(ativos[i]); Separar(); if (ativos.Count > 60) Parallel.For(0, ativos.Count, new ParallelOptions { MaxDegreeOfParallelism = Oficina.Linhas }, i => Inclinar(ativos[i], o)); else foreach (Bicho q in ativos) Inclinar(q, o);
        }
        // ---- a folha nas mandíbulas
        static readonly float[] Rolas = { 0, .35f, -.35f, .7f, -.7f, 1.05f, -1.05f, 1.4f, -1.4f }, Deitas = { 0, .4f, .8f, 1.2f }; static V3[][] contornos;
        /// <summary>Pontos do contorno e do meio de cada recorte, para saber se ele entra na terra.</summary>
        static V3[][] Contornos() { V3[][] r = new V3[10][]; for (int k = 0; k < 10; k++) { Malhas.Recorte f = new Malhas.Recorte(k); r[k] = new V3[13]; for (int i = 0; i < 9; i++) { double a = i * 2 * Math.PI / 9, b = f.Borda(a) * .96; r[k][i] = f.Em(Math.Cos(a) * b, Math.Sin(a) * b); } for (int i = 0; i < 4; i++) { double a = i * Math.PI / 2 + .4, b = f.Borda(a) * .55; r[k][9 + i] = f.Em(Math.Cos(a) * b, Math.Sin(a) * b); } } return r; }
        /// <summary>A folha vista pela posição do corpo, antes do balanço da cabeça. rola: para o lado; deita: para trás, por cima do corpo.</summary>
        Pose PoseFolha(Bicho q, V3 p, V3 n, V3 f, float rola, float deita) { float e = Escala(q); V3 x = -(f - n * V3.Ponto(f, n)).N; return (new Pose(x, n, V3.Cruz(x, n), p + (n * 1.9f - x * 3.1f) * e) * Pose.GiraX(rola) * Pose.GiraZ(-deita)).Escala(TamFolha(q, e)); }
        /// <summary>Quanto de ar há em volta de um ponto da folha. Dentro do ninho conta também a terra da frente, que a esconderia da câmera.</summary>
        float Ar(Bicho q, V3 b) { if (q.fora && !modoCorte || !q.fora && !modoCorte) return piso.Chao.Base(b); if (q.fora && b.z < -1) return b.y - piso.Chao.t.Altura(b.x, b.z); float d = dentro.Base(b); if (b.z < -1 && b.y < -4) { float gx, gy; d = Math.Min(d, corte.t.c.Ler(b.x, b.y - .16f * b.z, out gx, out gy) + .3f); } return d; }
        float Enterra(Bicho q, float rola, float deita) { V3[] l = contornos[q.semente % 10]; Pose m = PoseFolha(q, q.p1, q.n1, q.f1, rola, deita); float s = 0; foreach (V3 a in l) { float falta = .5f - Ar(q, m.P(a)); if (falta > 0) s += Math.Min(falta, 4); } return s; }
        /// <summary>A operária vira a folha para o lado ou para trás até ela caber, como as de verdade fazem na entrada e nas galerias.</summary>
        void Inclinar(Bicho q, Olhar o)
        {
            q.rola0 = q.rola1; q.deita0 = q.deita1; if (q.carga != (byte)Carga.Folha || q.escondida || q.solta || semInclinar) { q.rola1 *= .8f; q.deita1 *= .8f; q.querRola = q.querDeita = 0; if (semInclinar) q.rola1 = q.deita1 = 0; return; } bool nova = q.p0.x == q.p1.x && q.p0.y == q.p1.y && q.p0.z == q.p1.z && q.a0 == q.a1 && q.rola0 == 0 && q.deita0 == 0;
            float agora = Nota(q, q.querRola, q.querDeita), melhor = agora * .8f - .25f; if (agora > .3f) foreach (float d in Deitas) foreach (float r in Rolas) { float v = Nota(q, r, d); if (v < melhor) { melhor = v; q.querRola = r; q.querDeita = d; } }
            float passo = nova ? 9 : .16f; q.rola1 += R.Cl(q.querRola - q.rola1, -passo, passo); q.deita1 += R.Cl(q.querDeita - q.deita1, -passo, passo); if (nova) { q.rola0 = q.rola1; q.deita0 = q.deita1; }
        }
        float Nota(Bicho q, float r, float d) { return Enterra(q, r, d) + .55f * Math.Abs(r) + .5f * d + 1.5f * Math.Max(0, d - .8f); }
#if SIMULADOR
        public static bool semInclinar;
#else
        const bool semInclinar = false;
#endif
        /// <summary>Onde o corpo deve estar, conforme o que a operária está fazendo.</summary>
        void Alvo(Bicho q, Obreira b, bool fora, float x, float y, bool corteAgora, int pulou)
        {
            bool grande = q.especie != 0; q.p0 = q.p1; q.n0 = q.n1; q.f0 = q.f1; q.a0 = q.a1; q.fora = fora; q.alvoV = Math.Max(1.6f, 1.6f * pulou); q.olha = new V3(b.dx, fora ? 0 : -b.dy, fora ? -b.dy : 0); q.parada = b.espera > 0;
            q.sobre = null; if (fora) { float z = Terreno.MmZ(b.y); q.alvo = new V3(x, 0, z); if (planta != null) { /* quem acabou de descer espera a simulação sair de dentro do caule, em vez de voltar até ele */ q.alvo = Contornar(q.alvo, 6); if (b.extra == 0 && b.tarefa == (byte)Tarefa.Voltar && !q.novo) { float ax = x - planta.pe.x, az = z - planta.pe.z, bx = q.p0.x - planta.pe.x, bz = q.p0.z - planta.pe.z; if (ax * ax + az * az < 169 && bx * bx + bz * bz < 256) q.alvo = new V3(q.p0.x, 0, q.p0.z); } } if (b.extra == 0 && b.tarefa >= (byte)Tarefa.Escalar && b.tarefa <= (byte)Tarefa.Descer && planta != null) { float u = b.parada > 0 ? R.Cl(1 - b.espera / (float)b.parada, 0, 1) : 1; planta.Subida(b.folha, (Tarefa)b.tarefa, u, b.semente, c.folhas[b.folha % c.folhas.Length], out q.alvo, out q.nAlvo, out q.olha, out q.estreito); q.solta = true; } }
            else { int k = corteAgora ? dentro.Camara(x, y) : -1; Horta h = k < 0 ? null : dentro.hortas[k]; bool horta = h != null && h.nivel > .02f && (q.modo == 0 || q.especie != 0) && Math.Abs(x - h.cx) < h.rx * .92f; float modo = grande && (k < 0 || c.abertura >= 0 && c.passoAbertura < 1100) ? 1 : q.modo;   // rainha e alados não cabem no piso do túnel: sobem na parede do fundo, para o corpo não atravessar a terra da frente
                q.noTunel = grande && modo == 1; if (q.especie == 3 && h != null && h.nivel > .01f && c.eco.rainhaViva) q.sobre = h; float junto = grande ? .6f : 1; if (horta) { q.alvo = h.Lugar(junto * (x - h.cx) / (h.rx * .92f), junto * (y - h.cy) / h.ry); q.alvo.z -= 5 * q.fundo; } else q.alvo = new V3(x, y + (horta ? 0 : modo == 0 ? -4.5f : modo == 2 ? 4.5f : 0), modo == 1 ? -16 : -2.5f - 7.5f * (grande ? .8f + .2f * q.fundo : q.fundo)); }
        }
        void Mover(Bicho q)
        {
            float passo = q.alvoV; if (q.solta) { q.p1 = q.novo ? q.alvo : q.p0 + Limitar(q.alvo - q.p0, passo * 1.4f); bool pe = q.especie == 0; q.n1 = V3.Mix(q.n0, q.nAlvo, q.novo ? 1 : pe ? .5f : .25f).N; q.a1 = q.a0 + (q.p1 - q.p0).Tam / Escala(q); Virar(q, q.olha, q.novo ? 1 : pe ? .45f : .22f); if (pe) Levantar(q); if (q.novo) { q.p0 = q.p1; q.n0 = q.n1; q.f0 = q.f1; q.a0 = q.a1; q.novo = false; } return; }
            if (q.fora || !modoCorte)
            {
                Terreiro t = piso.Chao; V3 a; V3 n; if (q.fora) { if (q.especie == 0 || q.voo <= 0) q.alvo = Borda(t, q.alvo, 9.4f); a = new V3(q.alvo.x, t.Altura(q.alvo.x, q.alvo.z), q.alvo.z); n = t.NormalChao(a.x, a.z, 1.2f); }
                else { float d = -q.alvo.y, g = q.fundo * 6.28f + q.id, r = 5.2f + 2.6f * R.S(12, 0, d); a = new V3(t.t.buracoX + r * Math.Cos(g), -d, -6 + r * Math.Sin(g)); n = new V3(-Math.Cos(g), .55f + .5f * R.S(10, 0, d), -Math.Sin(g)).N; if (d > 30) q.escondida = true; else q.escondida = false; }
                if (q.fora) q.escondida = false; V3 v = a - q.p0; if (q.novo || v.Tam > 40) { q.p1 = q.p0 = a; q.n1 = q.n0 = n; Virar(q, q.olha, 1); q.f0 = q.f1; q.a0 = q.a1; q.embalo = new V3(0, 0, 0); q.novo = false; return; } V3 m = q.parada && q.especie == 0 && v.Tam < 3.5f ? new V3(0, 0, 0) : Limitar(v, passo); q.embalo = V3.Mix(q.embalo, m, .5f); if (q.embalo.Tam < .05f) q.embalo = new V3(0, 0, 0); m = q.embalo; q.p1 = q.p0 + m; if (q.fora) { q.p1.y = t.Altura(q.p1.x, q.p1.z); Beirar(q, t, passo); } if (q.fora && q.especie == 0 && planta != null) { V3 b = Contornar(q.p1, 4); if (b.x != q.p1.x || b.z != q.p1.z) { float rx = (b.x - planta.pe.x) / 4, rz = (b.z - planta.pe.z) / 4, lado = rx * (a.z - planta.pe.z) - rz * (a.x - planta.pe.x); float l = Math.Abs(lado) < 1.5f ? (q.id & 1) * 2 - 1 : Math.Sign(lado); float k = Math.Min(passo * .8f, v.Tam); b = Contornar(new V3(b.x - rz * l * k, b.y, b.z + rx * l * k), 4.05f); b.y = t.Altura(b.x, b.z); q.p1 = b; } } q.n1 = (q.n0 + Limitar((n - q.n0) * .5f, .2f)).N; /* debruça-se aos poucos na boca do ninho: a folha levada não chicoteia */ q.a1 = q.a0 + m.Tam / Escala(q); Virar(q, m.Tam > .15f ? m : q.olha, m.Tam > .15f ? .45f : .12f); return;
            }
            // dentro do ninho: rasteja pela superfície mais próxima, puxada pela posição da simulação
            { V3 v = q.alvo - q.p0; if (q.noTunel && !q.novo && v.Tam < 90) { Trilhar(q, passo); return; } q.trilhando = false; q.claro += R.Cl(1 - q.claro, -.03f, .03f); if (q.sobre != null && !q.novo && v.Tam < 60) { Montada(q, passo); return; } if (q.novo || v.Tam > (q.especie != 0 ? 60 : 34)) { V3 p = q.alvo; V3 n = new V3(0, 1, 0); for (int i = 0; i < 10; i++) { float d = Inclinar(p, out n); if (Math.Abs(d) < .05f && i > 0) break; p = p - n * R.Cl(d, -4, 4); } Virar(q, q.olha, 1); q.f0 = q.f1; for (int i = 0; i < 6; i++) Caber(q, ref p, ref n, 4); q.p1 = q.p0 = p; q.n1 = q.n0 = n; Virar(q, q.olha, 1); q.f0 = q.f1; q.preso = 0; q.rumo = q.f1; q.embalo = new V3(0, 0, 0); q.novo = false; if (q.especie != 0) Alinhar(q, 3.2f); q.f0 = q.f1; return; }
                float plano = (float)Math.Sqrt(v.x * v.x + v.y * v.y); V3 t = Limitar(v - q.n0 * V3.Ponto(v, q.n0), passo), p2 = q.p0 + t, n2; if (q.preso > 10 && plano > 11 && !q.parada) { p2 = q.p0 + Limitar(v, passo); n2 = q.n0; } else { float e = Inclinar(p2, out n2); p2 = p2 - n2 * R.Cl(e, -1.5f, 1.5f); } Caber(q, ref p2, ref n2, 1.5f);
                // o ponto pedido pode não existir na superfície: se o passo não aproxima, o corpo para ali, em vez de correr em volta dele
                float falta0 = v.Tam, falta1 = (q.alvo - p2).Tam; bool para = falta1 > falta0 - (q.preso == 0 ? .05f : q.parada ? 1.8f : q.especie != 0 ? .4f : .05f); if (para) { q.preso++; p2 = q.p0; float e = Inclinar(p2, out n2); if (q.terra != trocas) { q.terra = trocas; q.mexeu = 3; } else if (q.mexeu > 0) q.mexeu--; bool assentou = q.preso > 3 && (q.mexeu == 0 || q.especie == 0 && q.parada); if (assentou && q.preso < 40 && q.especie == 0) { V3 meio = q.p0 + q.n0 * (1.9f * Escala(q)); if (dentro.Base(meio) < -.2f || dentro.Base(meio + q.f0 * (2.4f * Escala(q))) < -.2f || dentro.Base(meio - q.f0 * (2.4f * Escala(q))) < -.2f) assentou = false; } if (Math.Abs(e) > (assentou ? .8f : q.especie != 0 ? .5f : .25f)) p2 = p2 - n2 * R.Cl(e, -.3f, .3f); if (!assentou) { V3 antes = p2; Caber(q, ref p2, ref n2, .5f); if ((p2 - antes).Tam < (q.especie != 0 ? .35f : .12f)) p2 = antes; } else n2 = q.n0; } else if (q.preso <= 10 || plano <= 11) q.preso = 0;
                // a velocidade muda aos poucos: sem isto, quem anda rente à parede avança um passo sim, outro não
                q.embalo = V3.Mix(q.embalo, p2 - q.p0, .45f); if (q.embalo.Tam < .05f) q.embalo = new V3(0, 0, 0); p2 = q.p0 + q.embalo;
                q.p1 = p2; q.n1 = V3.Mix(q.n0, n2, para ? .2f : .55f).N; V3 foi = q.p1 - q.p0; float anda = foi.Tam; q.a1 = q.a0 + anda / Escala(q); if (!para) q.rumo = V3.Mix(q.rumo, foi * (1 / Math.Max(.01f, anda)), .35f); if (q.especie != 0) Rumar(q, !para && anda > .2f ? q.rumo : q.parada ? q.f0 : q.olha); else Virar(q, !para && anda > .2f ? q.rumo : q.olha, !para && anda > .2f ? .40f : .10f); }
        }
        static readonly float[] Eixo = { -.60f, -.45f, -.20f, .10f, .34f }, Folga = { 1, 5.2f, 2, 2, 2.6f };   // da ponta do abdômen à cabeça, em partes do comprimento, e o raio do corpo em mm
        /// <summary>Mantém o corpo dentro do vão. A operária não é empurrada para a face da terra; a rainha e os alados, compridos, recuam para o meio da câmara ou, se nem assim couberem, para o fundo, onde a terra da frente os cobre.</summary>
        void Caber(Bicho q, ref V3 p, ref V3 n, float passo)
        {
            if (p.y > (q.especie == 0 ? -5 : -14)) return; Campo k = dentro.t.c; float gx, gy; if (q.especie == 0)
            {
                // cabeça, tórax e abdômen precisam de vão em volta e também na linha até a câmera, que olha um pouco de cima
                float e = Escala(q); V3 soma = new V3(0, 0, 0); for (int v = 0; v < 3; v++) { V3 c = new V3(0, 0, 0); for (int i = -1; i <= 1; i++) { V3 b = p + n * (1.9f * e) + q.f0 * (i * 2.9f * e); float quer = i == 1 && q.tarefa == (byte)Tarefa.Cavar ? .3f : 1.3f + .13f * Math.Max(0, -6 - b.z); for (int j = 0; j < 2; j++) { float s = k.Ler(b.x, b.y - j * .2f * Math.Min(0, b.z), out gx, out gy), falta = quer - s; if (falta <= 0) continue; V3 g = new V3(gx, gy, 0); if (g.Tam > .05f) c = c + g.N * (Math.Min(3, falta) * .3f); } } if (c.Tam < .02f) break; p = p + c; soma = soma + c; } if (soma.Tam > passo) p = p - soma + Limitar(soma, passo); return;
            }
            V3 ini = p; float pior = 0; for (int v = 0; v < 5; v++) { V3 c = new V3(0, 0, 0); pior = 0; for (int i = 0; i < 5; i++) { float a = Eixo[i], quer = Folga[i]; V3 b = p + n * 3 + q.f0 * (a * q.tam); float s = k.Ler(b.x, b.y, out gx, out gy), falta = quer - s; if (falta <= 0) continue; pior = Math.Max(pior, falta); V3 g = new V3(gx, gy, 0); if (g.Tam > .05f) c = c + g.N * (falta * .35f); } if (pior <= 0) break; p = p + c; }
            float funda = R.S(.5f, 3, pior); V3 d = p - ini; d.z = Math.Min(0, -11.5f - p.z) * funda; p = q.novo ? ini + d : q.p0 + Limitar(ini + d - q.p0, passo * 1.6f); n = V3.Mix(n, new V3(0, 0, 1), funda * .95f).N;
        }
        /// <summary>No túnel, a rainha e os alados andam como um trem: a frente do corpo passa por onde a simulação passou e o abdômen vem arrastado atrás. Assim o corpo comprido faz as curvas sem entrar na parede.</summary>
        void Trilhar(Bicho q, float passo)
        {
            const float Frente = 5, Tras = 8; q.claro += R.Cl(1.45f - q.claro, -.03f, .03f);   /* na sombra do túnel, o corpo escuro sumiria */ List<V3> l = q.trilho ?? (q.trilho = new List<V3>()); if (!q.trilhando) { q.trilhando = true; q.puxa = 0; l.Clear(); q.ponta = q.p0 + q.f0 * Frente; q.cauda = q.p0 - q.f0 * Tras; q.desvio = q.embalo = new V3(0, 0, 0); q.preso = 0; }
            V3 a = new V3(q.alvo.x, q.alvo.y, 0); if (l.Count == 0 || (a - l[l.Count - 1]).Tam > .8f) l.Add(a); V3 antes = q.ponta; float resta = 0; { V3 u = q.ponta; foreach (V3 b in l) { resta += (b - new V3(u.x, u.y, 0)).Tam; u = b; } } q.puxa += (Math.Min(3.4f, resta * .2f) - q.puxa) * .3f; resta = q.puxa;   /* a simulação anda em arrancos; o corpo os transforma em marcha contínua */ while (l.Count > 0 && resta > .01f) { V3 d = new V3(l[0].x - q.ponta.x, l[0].y - q.ponta.y, 0); float t = d.Tam; if (t <= resta) { q.ponta = q.ponta + d; resta -= t; l.RemoveAt(0); } else { q.ponta = q.ponta + d * (resta / t); resta = 0; } }
            V3 c = q.ponta - q.cauda; c.z = 0; if (c.Tam > Frente + Tras) { q.cauda = q.ponta - c.N * (Frente + Tras); c = q.ponta - q.cauda; c.z = 0; }
            float giro = .9f * (q.ponta - antes).Tam / (Frente + Tras) + .02f; V3 f = q.f0; f.z = 0; f = f.Tam < .05f ? new V3(0, -1, 0) : f.N; if (c.Tam > 1) { V3 alvo = c.N; float cruz = f.x * alvo.y - f.y * alvo.x, ang = R.Cl((float)Math.Atan2(cruz, V3.Ponto(f, alvo)), -2.2f * giro, 2.2f * giro), co = (float)Math.Cos(ang), se = (float)Math.Sin(ang); f = new V3(f.x * co - f.y * se, f.x * se + f.y * co, 0); }
            // folga dos lados: o corpo se afasta da parede aos poucos, sem perder o caminho
            V3 p = q.ponta - f * Frente, quer = q.desvio; float falta = 0, gx, gy; for (int i = 0; i < 5; i++) { V3 b = p + q.desvio + f * (Eixo[i] * q.tam); if (b.y > -8) continue; /* a câmera olha um pouco de cima: a beirada da terra cobre quem anda rente ao teto */ float s = Math.Min(Folga[i] + 1.4f, 5.8f) - dentro.t.c.Ler(b.x, b.y + 1.6f, out gx, out gy); if (s <= .15f) continue; falta += s; V3 g = new V3(gx, gy, 0); if (g.Tam > .05f) quer = quer + g.N * (Math.Min(s, 4) * .25f); } if (falta > 0 || (q.ponta - antes).Tam > .05f) { q.embalo = V3.Mix(q.embalo, (Limitar(quer * (falta > 0 ? 1 : .96f), 5.5f) - q.desvio) * .24f, .4f); q.desvio = q.desvio + q.embalo; } else q.embalo = new V3(0, 0, 0);
            p = p + q.desvio; float fundo = R.S(0, -9, p.y); V3 n = new V3(0, 1 - fundo, fundo); n = V3.Mix(q.n0, n.N, .3f).N; p.z = q.p0.z; float z = -12 * fundo + (1 - fundo) * p.z; if (fundo > .9f) { float e = dentro.Base(new V3(p.x, p.y, p.z)); z = R.Cl(p.z - R.Cl(e, -1, 1), -20, -11); if (Math.Abs(e) < .3f) z = p.z; } p.z += R.Cl(z - p.z, -.8f, .8f);
            q.p1 = (p - q.p0).Tam < .04f ? q.p0 : p; q.n1 = n; q.f1 = (f - n * V3.Ponto(f, n)).N; if (q.f1.Tam < .5f) q.f1 = q.f0; q.a1 = q.a0 + (q.p1 - q.p0).Tam / Escala(q) + (q.f1 - q.f0).Tam * 2.2f;
        }
        /// <summary>Na curva do pé do caule, a cabeça das maiores ainda tocaria a terra: o corpo se ergue o que faltar.</summary>
        void Levantar(Bicho q) { float e = Escala(q); V3 h = q.p1 + q.n1 * (1.6f * e) + q.f1 * (3.2f * e); if (h.y > planta.pe.y + 12) return; float falta = piso.Chao.t.Altura(h.x, h.z) + .5f - h.y; if (falta <= 0) return; q.f1 = (q.f1 + new V3(0, 1, 0) * Math.Min(1.2f, falta / (2.6f * e))).N; V3 n = q.n1 - q.f1 * V3.Ponto(q.n1, q.f1); if (n.Tam > .1f) q.n1 = n.N; }
        /// <summary>O caule é sólido: quem passa rente dá a volta.</summary>
        /// <summary>A boca do ninho: quem sai sobe pela parede do buraco, e quem passa perto dá a volta. Sem isto, a formiga caía até o fundo num passo só.</summary>
        static V3 Borda(Terreiro t, V3 p, float raio)
        {
            if (t.t.c.aberto[Mundo.Sup * Mundo.L + t.t.c.entrada] == 0) return p; float bx = t.t.buracoX, x = p.x - bx, z = p.z + 6, r = (float)Math.Sqrt(x * x + z * z); if (r >= raio) return p; if (r < .5f) { z = -1; r = (float)Math.Sqrt(x * x + 1); }
            V3 s = new V3(bx + x / r * raio, p.y, -6 + z / r * raio); if (s.z > -2.2f) { s.z = -2.2f; s.x = bx + (x < 0 ? -1 : 1) * (float)Math.Sqrt(Math.Max(1, raio * raio - 14.4f)); } return s;
        }
        void Beirar(Bicho q, Terreiro t, float passo)
        {
            float x = q.p1.x - t.t.buracoX, z = q.p1.z + 6; if (x * x + z * z > 100 || q.especie != 0 && q.voo > 0) return; float borda = t.t.Altura(q.p1.x, q.p1.z); if (q.p1.y > borda - .4f && q.p0.y > borda - 2) return;
            float d = Math.Max(0, borda - q.p0.y - passo * .9f), raio = d < .6f ? 9.2f : 8.6f - 4.8f * (float)Math.Sqrt(Math.Min(34, d) / 102); V3 p = q.p1; if (d >= .6f) { float r = Math.Max(.5f, (float)Math.Sqrt(x * x + z * z)); p.x -= x * (1 - .7f / r); p.z -= z * (1 - .7f / r); } p = Borda(t, p, raio); p.y = d < .6f ? t.Altura(p.x, p.z) : borda - d; q.p1 = q.p0 + Limitar(p - q.p0, passo * 1.4f);
        }
        V3 Contornar(V3 p, float raio) { float x = p.x - planta.pe.x, z = p.z - planta.pe.z, d = (float)Math.Sqrt(x * x + z * z); if (d >= raio) return p; if (d < .1f) { x = 0; z = d = 1; } return new V3(planta.pe.x + x / d * raio, p.y, planta.pe.z + z / d * raio); }
        /// <summary>A rainha fica por cima do fungo, à vista. Quando a massa cresce embaixo dela, o corpo sobe junto, em vez de ser coberto.</summary>
        void Montada(Bicho q, float passo)
        {
            float vx = q.alvo.x - q.p0.x, vy = q.alvo.y - q.p0.y, falta0 = (float)Math.Sqrt(vx * vx + vy * vy); V3 p = q.p0; bool anda = falta0 > (q.parada ? 4 : 1.5f); V3 quer = new V3(0, 0, 0); if (anda) quer = new V3(vx, vy, 0) * (Math.Min(.5f, falta0 * .06f) / falta0);
            // a parede empurra de leve e a velocidade muda aos poucos: o corpo encosta e para, em vez de ir e voltar
            float gx, gy; V3 s = new V3(0, 0, 0); for (int i = 0; i < 5; i++) { V3 b = p + q.f0 * (Eixo[i] * q.tam); float falta = Math.Min(Folga[i], 4.6f) - .2f - dentro.t.c.Ler(b.x, b.y, out gx, out gy); if (falta <= 0) continue; V3 g = new V3(gx, gy, 0); if (g.Tam > .05f) s = s + g.N * (falta * .16f); } quer = quer + Limitar(s, .6f); if (quer.Tam < .03f) quer = new V3(0, 0, 0);
            q.embalo = q.embalo + Limitar(quer - q.embalo, .05f); if (q.embalo.Tam < .012f) q.embalo = new V3(0, 0, 0); V3 m = Limitar(q.embalo, passo); p = q.p0 + m;
            // a altura é a da parte mais saliente do fungo embaixo do corpo e logo à volta dele
            float alto = -15; for (int i = 0; i < 5; i++) for (int j = -1; j <= 1; j++) { V3 b = p + q.f0 * (Eixo[i] * q.tam) + new V3(q.f0.y, -q.f0.x, 0) * (j * 2.6f); for (float z = 0; z > alto; z -= .8f) if (q.sobre.Base(new V3(b.x, b.y, z)) < 0) { alto = z; break; } }
            p.z = q.p0.z + (Math.Abs(alto - q.p0.z) < .6f ? 0 : R.Cl((alto - q.p0.z) * .14f, -.16f, .3f)); q.p1 = p; q.n1 = V3.Mix(q.n0, new V3(0, .18, 1).N, .2f).N; q.a1 = q.a0 + m.Tam / Escala(q); Rumar(q, anda && falta0 > 3 ? new V3(vx, vy, 0) : q.f0); q.preso = 0; q.rumo = q.f1;
        }
        /// <summary>O giro dos corpos compridos: um só rumo, que pesa para onde o corpo quer ir e onde ele cabe, seguido com inércia. Duas correções separadas brigavam, e o corpo tremia.</summary>
        void Rumar(Bicho q, V3 quer)
        {
            V3 f = (q.f0 - q.n1 * V3.Ponto(q.f0, q.n1)).N, lado = V3.Cruz(q.n1, f).N; quer = quer - q.n1 * V3.Ponto(quer, q.n1); float pede = quer.Tam < .01f ? 0 : (float)Math.Atan2(V3.Ponto(quer, lado), V3.Ponto(quer, f)); float melhor = 1e9f, ang = 0; bool mexe = Math.Abs(q.gira) > .004f;
            for (int i = 0; i < 25; i++) { float a = (i + 1) / 2 * .1309f * (i % 2 == 0 ? 1 : -1), d = Math.Abs(a - pede); if (d > Math.PI) d = 6.2832f - d; float v = 1.6f * Math.Min(12, Math.Max(0, Aperto(q, f * (float)Math.Cos(a) + lado * (float)Math.Sin(a)) - .4f)) + .8f * d + .25f * Math.Abs(a) - (mexe && a * q.gira > 0 ? .12f : 0); if (v < melhor) { melhor = v; ang = a; } }
            float vel = Math.Abs(ang) < .1f ? 0 : R.Cl(ang * .2f, -.05f, .05f); q.gira += R.Cl(vel - q.gira, -.008f, .008f); q.f1 = (f * (float)Math.Cos(q.gira) + lado * (float)Math.Sin(q.gira)).N; q.a1 += Math.Abs(q.gira) * 2.2f;
        }
        /// <summary>Quanto falta de vão ao longo do corpo comprido, se ele apontar para f.</summary>
        float Aperto(Bicho q, V3 f) { Campo k = dentro.t.c; float soma = 0, gx, gy; for (int i = 0; i < 5; i++) { V3 b = q.p1 + q.n1 * 3 + f * (Eixo[i] * q.tam); float falta = Math.Min(Folga[i], 4.2f) - k.Ler(b.x, b.y, out gx, out gy); if (falta > 0) soma += falta * falta; } return soma; }
        /// <summary>No túnel, a rainha e os alados só cabem ao comprido: o corpo gira até acompanhar o vão.</summary>
        void Alinhar(Bicho q, float giro)
        {
            float agora = Aperto(q, q.f1); if (agora < .5f) return; V3 lado = V3.Cruz(q.n1, q.f1).N; float melhor = agora * .9f, ang = 0; for (int i = 1; i < 24; i++) { float a = (i + 1) / 2 * .1309f * 2 * (i % 2 == 0 ? 1 : -1), x = Aperto(q, q.f1 * (float)Math.Cos(a) + lado * (float)Math.Sin(a)) + .6f * Math.Abs(a); if (x < melhor) { melhor = x; ang = a; } }
            if (ang == 0) return; V3 antes = q.f1; ang = R.Cl(ang, -giro, giro); q.f1 = (q.f1 * (float)Math.Cos(ang) + lado * (float)Math.Sin(ang)).N; q.a1 += (q.f1 - antes).Tam * 2.2f;
        }
        float Inclinar(V3 p, out V3 n)
        {
            const float e = 1.1f; float a = dentro.Base(new V3(p.x + e, p.y - e, p.z - e)), b = dentro.Base(new V3(p.x - e, p.y - e, p.z + e)), c1 = dentro.Base(new V3(p.x - e, p.y + e, p.z - e)), d = dentro.Base(new V3(p.x + e, p.y + e, p.z + e)); n = new V3(a - b - c1 + d, -a - b + c1 + d, -a + b - c1 + d).N; return (a + b + c1 + d) * .25f;
        }
        static V3 Limitar(V3 v, float m) { float t = v.Tam; return t > m ? v * (m / t) : v; }
        static void Virar(Bicho q, V3 d, float k) { d = d - q.n1 * V3.Ponto(d, q.n1); if (d.Tam < 1e-3f) d = q.f0; V3 f = q.f0 - q.n1 * V3.Ponto(q.f0, q.n1); f = f.N; d = d.N; if (V3.Ponto(f, d) < -.6f && k < 1) { /* a meia-volta alterna o lado: sempre para o mesmo, quem vai e vem pareceria rodopiar */ if (Math.Abs(q.gira) < .02f) q.vira = q.vira == 0 ? (q.id & 1) * 2 - 1 : -q.vira; else q.vira = Math.Sign(q.gira); d = (d + V3.Cruz(q.n1, f) * q.vira).N; } if (k >= 1) { q.f1 = d; q.gira = 0; } else { /* gira com inércia e com limite: a folha levada não troca de face de um quadro para o outro */ V3 lado = V3.Cruz(q.n1, f); float ang = (float)Math.Atan2(V3.Ponto(d, lado), V3.Ponto(d, f)), max = k > .2f ? .36f : .16f; q.gira += R.Cl(R.Cl(ang * k, -max, max) - q.gira, -.09f, .09f); if (Math.Abs(q.gira) < .004f) q.gira = 0; q.f1 = (f * (float)Math.Cos(q.gira) + lado * (float)Math.Sin(q.gira)).N; } q.a1 += (q.f1 - f).Tam * 2.2f; }
        static float Escala(Bicho q) { return q.especie == 2 ? q.tam / 9.4f : q.especie != 0 ? q.tam / 11.2f : q.casta == Casta.Soldado ? q.tam / 10.2f : q.tam / Tamanho; }
        readonly Dictionary<int, List<Bicho>> perto = new Dictionary<int, List<Bicho>>();
        /// <summary>Duas formigas não ocupam o mesmo lugar: quem está perto demais se afasta de lado.</summary>
        void Separar()
        {
            const float C = 7; foreach (List<Bicho> l in perto.Values) l.Clear(); if (perto.Count > 4000) perto.Clear(); foreach (Bicho q in ativos) { if (q.escondida || q.solta) continue; int k = Caixa(q.p1, C, 0, 0, 0); List<Bicho> l; if (!perto.TryGetValue(k, out l)) perto[k] = l = new List<Bicho>(); l.Add(q); }
            foreach (Bicho q in ativos)
            {
                if (q.escondida || q.solta) continue; V3 m = new V3(0, 0, 0); int n = 0; for (int i = 0; i < 27; i++) { List<Bicho> l; if (!perto.TryGetValue(Caixa(q.p1, C, i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1), out l)) continue; foreach (Bicho b in l) { if (b == q) continue; V3 d = q.p1 - b.p1; float r = (q.tam + b.tam) * .46f, t = d.Tam; if (t >= r) continue; if (t < .01f) { d = new V3((q.id & 3) - 1.5, 0, (q.id >> 2 & 3) - 1.5); t = d.Tam; } m = m + d * ((r - t) / r / t); if (++n > 6) break; } if (n > 6) break; }
                if (n == 0 && q.afasta.Tam < .04f) { q.afasta = new V3(0, 0, 0); continue; } m = m - q.n1 * V3.Ponto(m, q.n1); V3 lado = m; if (!q.parada) lado = m - q.f1 * (V3.Ponto(m, q.f1) * .5f); else { lado = m * .35f; if (lado.Tam < (q.preso > 20 ? .5f : .16f)) lado = new V3(0, 0, 0); } lado = q.afasta = V3.Mix(q.afasta, Limitar(lado, .42f), .35f); if (lado.Tam < .04f) continue; if (!q.fora && modoCorte) { float gx, gy, s0 = dentro.t.c.Ler(q.p1.x, q.p1.y, out gx, out gy), s1 = dentro.t.c.Ler(q.p1.x + lado.x, q.p1.y + lado.y, out gx, out gy); if (q.especie != 0 || s1 < 1.3f && s1 < s0) continue; } if (q.fora && q.p1.y < piso.Chao.t.Altura(q.p1.x, q.p1.z) - 1.5f) continue; q.p1 = q.p1 + lado; if (q.fora) q.p1 = Borda(piso.Chao, q.p1, 9.2f); if (q.fora || !modoCorte) q.p1.y = q.fora ? piso.Chao.Altura(q.p1.x, q.p1.z) : q.p1.y;
            }
        }
        static int Caixa(V3 p, float c, int i, int j, int k) { return ((int)Math.Floor(p.x / c) + i) * 73856093 ^ ((int)Math.Floor(p.y / c) + j) * 19349663 ^ ((int)Math.Floor(p.z / c) + k) * 83492791; }

        void DesenharBichos(Olhar o, float t, float dt)
        {
            List<Bicho> l = new List<Bicho>(); foreach (Bicho q in ativos) { if (q.escondida) continue; V3 p = q.P(t); if (q.fora && q.tarefa >= (byte)Tarefa.Escalar && q.tarefa <= (byte)Tarefa.Descer && p.y > 8 && planta.Encolhida(o, q.folha)) continue; if (!o.Ve(p.x, p.y, p.z, q.carga == (byte)Carga.Folha ? 18 : 10)) continue; q.px = o.Pontos(p, this.p.h) * q.tam; l.Add(q); } l.Sort(delegate(Bicho a, Bicho b) { return b.px.CompareTo(a.px); }); float fator = economico ? .55f : 1;
            // quem está perto pisa de verdade; depois vem o passo em um plano; o resto usa a malha com o passo gravado
            int nP = 0, nM = 0; foreach (Bicho q in l) { q.grau = 2; Casca k = Pele(q); if (k == null) { q.grau = 3; continue; } if (q.px * fator > 62 && nP < MaxPerto && q.voo <= 0) { q.grau = 0; nP++; if (q.corpo == null || volta - q.usouCorpo > 3) { q.corpo = new Formiga(k.mod, Escala(q), q.semente & 4095); q.corpo.Semear(q.semente & 4095); q.corpo.tinta = q.corpo.tinta * 1.12f; } q.usouCorpo = volta; } else if (q.px * fator > 22 && nM < MaxMedio) { q.grau = 1; nM++; } }
            quantasPerto = nP; quantasMedias = nM; quantasLonge = l.Count - nP - nM; int soma = nP * 3 + nM, partes = soma < 40 ? 1 : elencos.Length; int[] corta = new int[partes + 1]; { int a = 0, j = 1; for (int i = 0; i < l.Count && j < partes; i++) { a += l[i].grau == 0 ? 3 : l[i].grau == 1 ? 1 : 0; if (l[i].grau > 1 || a * partes >= soma * j) { corta[j++] = i + 1; if (l[i].grau > 1) break; } } int fim = Math.Min(l.Count, corta[j - 1]); while (j < partes) corta[j++] = fim; corta[partes] = l.Count; }
            if (partes == 1) DesenharFaixa(l, 0, l.Count, elencos[0], o, t, dt); else { Parallel.For(0, partes, new ParallelOptions { MaxDegreeOfParallelism = Math.Min(4, Oficina.Linhas) }, i => { Caderno.Atual = elencos[i].caderno; try { DesenharFaixa(l, corta[i], corta[i + 1], elencos[i], o, t, dt); } finally { Caderno.Atual = null; } }); foreach (Elenco e in elencos) e.caderno.Passar(o); }
        }
        Casca Pele(Bicho q) { return q.especie == 2 ? bitu : q.especie != 0 ? rainha : q.casta == Casta.Soldado ? soldada : operaria; }
        void DesenharFaixa(List<Bicho> l, int ini, int fim, Elenco el, Olhar o, float t, float dt)
        {
            for (int j = ini; j < fim; j++)
            {
                Bicho q = l[j]; if (q.grau == 3) continue; Casca k = q.especie == 2 ? bitu : q.especie != 0 ? rainha : q.casta == Casta.Soldado ? soldada : operaria; if (k == null) continue; float e = Escala(q); V3 p = q.P(t), n = q.N(t), f = q.F(t); float fase = q.a0 + (q.a1 - q.a0) * t, an = (q.a1 - q.a0) * e * 10;
                if (q.grau == 0)
                {
                    Formiga b = q.corpo; b.escala = e; b.estreito = q.estreito; Superficie s = q.solta ? null : (Superficie)(q.fora || !modoCorte ? (Superficie)piso.Chao : dentro); b.Seguir(dt, s, p, n, f, fase / 4.6f + (q.semente & 63) / 64f, an); Gesto(b, q); V3 cor = b.tinta; b.tinta = cor * q.claro; Montar(b, q.px > (q.especie != 0 ? 700 : 430) ? k.cheia : q.px > 165 ? k.media : q.px > 80 ? k.leve : k.minima, o); b.tinta = cor; Vestir(b, q); Levar(b, q, k, el, t);
                }
                else if (q.grau == 1)
                {
                    Formiga b = el.Molde(this, q); b.escala = e; b.Semear(q.semente & 4095); b.tinta = b.tinta * (1.12f * q.claro); b.tempo = relogio + (q.semente & 1023) * .05f; b.estreito = q.estreito; b.Plano(p, n, f, fase / 4.6f + (q.semente & 63) / 64f, an, 1); b.estreito = 0; Gesto(b, q); if (q.voo > 0) b.Pender(); Montar(b, q.px > 80 ? k.leve : q.px > 44 ? k.minima : k.tosca, null); Vestir(b, q); Levar(b, q, k, el, t); if (q.px > 40) o.Mancha(p + n * (1.8f * e), .9f * e);
                }
                else
                {
                    int fi = (int)((fase / 4.6f + (q.semente & 63) / 64f) * Casca.Fases % Casca.Fases); if (fi < 0) fi += Casca.Fases; float v = .92f + .30f * ((q.semente >> 5 & 255) / 255f); V3 x = (f - n * V3.Ponto(f, n)).N; Pose b = new Pose(x, n, V3.Cruz(x, n), p).Escala(e * 1.06f); (q.px > (economico ? 15 : 9) ? k.longe : q.px > (economico ? 8 : 4.5f) ? k.pontinho : k.migalha)[fi].Por(b, new V3(v, v, v), q.semente & 1023);
                    if (q.carga == (byte)Carga.Folha) { V3 g = p + (x * 3.1f + n * 1.9f) * e; Pose lf = new Pose(-x, (n + x * .28f).N, V3.Cruz(-x, (n + x * .28f).N).N, g) * Pose.GiraX(R.L(q.rola0, q.rola1, t)) * Pose.GiraZ(-R.L(q.deita0, q.deita1, t)); pedacosLeves[q.semente % pedacos.Length].Por(lf.Escala(TamFolha(q, e)), CorFolha(q), q.semente & 255); } else if (q.carga == (byte)Carga.Grao) bolinha.Por(Pose.Em(p + (x * 3.4f + n * 1.2f) * e).Escala(1.0f), CorGrao(p), q.semente & 255); else if (q.carga == (byte)Carga.Cria) larva.Por(new Pose(x, n, V3.Cruz(x, n), p + (x * 3.6f + n * 1.4f) * e).Escala(1.5f), new V3(1, 1, 1), 0);
                }
            }
        }
        void Montar(Formiga b, Lote[] pecas, Olhar o) { b.Montar(delegate(Peca q, Pose m, V3 t, float s) { pecas[(int)q].Por(m, t, s); }); if (o != null) { o.Mancha(b.corpo.P(new V3(0, 0, 0)), .75f * b.escala); o.Mancha(b.cabeca.P(new V3(1.2, 0, 0)), .95f * b.escala); o.Mancha(b.corpo.P(new V3(-3.4, 0, 0)), .95f * b.escala); } }
        /// <summary>O que as mandíbulas, a cabeça e o corpo fazem em cada tarefa.</summary>
        void Gesto(Formiga b, Bicho q)
        {
            float t = b.tempo; b.abre = .25f; b.mexeCabeca = 1; b.ergue = 0; b.peso = 0; b.abaixa = 0; b.gasterBaixo = 0; b.altura = q.especie == 0 ? 1.95f : q.especie == 2 ? 2.0f : 2.2f; if (q.especie != 0) { b.mexeCabeca = .7f; if (q.pondo > 0) { b.gasterBaixo = .30f + .06f * (float)Math.Sin(t * 1.6f); b.abaixa = -.1f; } if (q.voo > 0) { b.gasterBaixo = .12f; b.abaixa = 0; } return; } Carga g = (Carga)q.carga; Tarefa a = (Tarefa)q.tarefa;
            if (g == Carga.Folha) { b.abre = -.07f; b.mexeCabeca = .25f; b.ergue = .60f; b.peso = 1; } else if (g != Carga.Nada) { b.abre = g == Carga.Morta ? .4f : .62f; b.mexeCabeca = .35f; if (g == Carga.Morta) { b.ergue = .35f; b.peso = .6f; } }
            else if (a == Tarefa.Cavar) { float c1 = (float)Math.Sin(t * 3.4f); b.abre = .45f + .40f * c1; b.ergue = -.10f + .16f * c1; b.mexeCabeca = .6f; b.abaixa = .22f; }
            else if (a == Tarefa.Cortar) { b.abre = .30f + .34f * (float)Math.Sin(t * 7.5f); b.mexeCabeca = .3f; b.abaixa = .35f; b.gasterBaixo = -.15f; }
            else if (a == Tarefa.Cuidar && q.parada) { b.abaixa = .30f; b.ergue = -.12f; b.abre = .20f + .15f * (float)Math.Sin(t * 2.6f + q.id); }
            else if (a == Tarefa.Repousar) { b.abaixa = .25f; b.mexeCabeca = .35f; }
            else if (a == Tarefa.Lutar) { b.abre = .85f + .15f * (float)Math.Sin(t * 5); b.ergue = .42f; b.mexeCabeca = .7f; } else if (a == Tarefa.Guardar) { b.abre = .55f; b.ergue = .12f; }
        }
        static float TamFolha(Bicho q, float e) { return (10.2f + 3.4f * ((q.semente >> 7 & 255) / 255f)) * Math.Max(.72f, e) * q.folhaT; }
        static V3 CorFolha(Bicho q) { float v = .86f + .28f * ((q.semente >> 9 & 127) / 127f); return new V3(.92 * v, .88 * v, 1.0 * v); }
        V3 CorGrao(V3 p) { return modoCorte && p.y > -26 ? new V3(.62, .60, .62) : new V3(1, .97, .95); }
        /// <summary>A folha é presa pelo canto, entre as duas mandíbulas, e fica rígida em relação à cabeça.</summary>
        void Levar(Formiga b, Bicho q, Casca k, Elenco el, float t)
        {
            if (q.carga == 0) return; float rola = R.L(q.rola0, q.rola1, t), deita = R.L(q.deita0, q.deita1, t); V3 m = k.mod.mandibula; Pose h = b.cabeca; float e = b.escala;
            if (q.carga == (byte)Carga.Folha)
            {
                V3 g = h.P(new V3(m.x + .82f, m.y - .08f, 0)), x = -h.X.N, y = h.Y.N; float gi = ((q.semente >> 3 & 127) / 127f - .5f) * .16f, ro = ((q.semente >> 10 & 127) / 127f - .5f) * .24f, tf = TamFolha(q, e); Pose fo = (new Pose(x, y, V3.Cruz(x, y), g) * Pose.GiraX(ro + rola) * Pose.GiraZ(-deita) * Pose.GiraY(gi)).Escala(tf); int qual = q.semente % pedacos.Length; (q.px > 40 ? pedacos : pedacosLeves)[qual].Por(fo, CorFolha(q), q.semente & 255);
                bool guarda = c.eco.evento == TipoEvento.Forideos ? (q.semente & 3) != 0 : (q.semente & 15) == 3; if (guarda && q.px > 34) { V3 lp = fo.P(new V3(.10, .52 + .08 * Math.Sin(relogio * .4 + q.id), 0)); V3 ln = fo.Z.N; Formiga s = el.miuda; s.escala = .30f; s.Semear(q.semente & 511); s.tempo = relogio * 1.3f + q.id; s.Plano(lp + ln * .05f, ln, (fo.Y * .8f + fo.X * (float)Math.Sin(relogio * .3 + q.id)).N, 0, 0, 1); s.abre = .5f; s.ergue = .2f; s.mexeCabeca = 1.4f; Montar(s, q.px > 240 ? k.leve : q.px > 120 ? k.minima : k.tosca, null); }
            }
            else if (q.carga == (byte)Carga.Grao) grao.Por(new Pose(h.X.N, h.Y.N, h.Z.N, h.P(new V3(m.x + 1.0f, m.y - .30f, 0))).Escala(1.05f * Math.Max(.75f, e)), CorGrao(q.p1), q.semente & 63);
            else if (q.carga == (byte)Carga.Lixo) grao.Por(new Pose(h.X.N, h.Y.N, h.Z.N, h.P(new V3(m.x + 1.0f, m.y - .20f, 0))).Escala(1.3f * Math.Max(.35f, e)), new V3(.55, .50, .36), q.semente & 63);
            else if (q.carga == (byte)Carga.Cria) larva.Por(new Pose(h.Z.N, h.Y.N, -h.X.N, h.P(new V3(m.x + 1.0f, m.y - .15f, 0))).Escala(1.3f * Math.Max(.7f, e)), new V3(1, 1, 1), q.semente & 63);
            else if (q.carga == (byte)Carga.Morta) { Morta z = null; foreach (Morta x in c.mortas) if (x.levadora == q.id) z = x; float ez = z == null ? .8f : z.tam / Tamanho; Formiga s = el.morta; s.escala = ez; s.Semear(q.semente & 511); s.tempo = 0; Encolher(s, h.P(new V3(m.x + 1.2f, m.y + .9f, 0)), h.Y.N, h.Z.N); Montar(s, operaria.minima, null); }
        }
        /// <summary>Corpo sem vida: pernas recolhidas, de lado.</summary>
        void Encolher(Formiga s, V3 p, V3 n, V3 f) { s.Plano(p, n, f, .3f, 0, 1); s.Recolher(); s.abre = .1f; s.mexeCabeca = 0; s.ergue = -.5f; }
        /// <summary>Corpos de apoio e anotações de cada linha de trabalho.</summary>
        sealed class Elenco
        {
            public Formiga molde, moldeS, moldeR, moldeB, miuda, morta; public readonly Caderno caderno = new Caderno();
            public Elenco(Palco p) { molde = new Formiga(p.operaria.mod, 1, 1); moldeS = new Formiga(p.soldada.mod, 1, 2); miuda = new Formiga(p.operaria.mod, .3f, 3); morta = new Formiga(p.operaria.mod, 1, 4); }
            public Formiga Molde(Palco p, Bicho q) { if (q.especie == 2) return moldeB ?? (moldeB = new Formiga(p.bitu.mod, 1, 8)); if (q.especie != 0) return moldeR ?? (moldeR = new Formiga(p.rainha.mod, 1, 7)); return q.casta == Casta.Soldado ? moldeS : molde; }
        }
        Lote larva; Planta planta; readonly Elenco[] elencos = new Elenco[24]; Formiga morta;
        void PrepararBichos()
        {
            if (contornos == null) contornos = Contornos();
            if (molde != null) { operaria = molde.operaria; soldada = molde.soldada; rainha = molde.rainha; bitu = molde.bitu; pediuRainha = rainha != null; pediuBitu = bitu != null; pedacos = molde.pedacos; pedacosLeves = molde.pedacosLeves; grao = molde.grao; bolinha = molde.bolinha; } else Parallel.Invoke(delegate { operaria = new Casca(p, 0, 0); }, delegate { soldada = new Casca(p, 1, 0); }, delegate { pedacos = new Lote[10]; pedacosLeves = new Lote[10]; Parallel.For(0, 10, i => { pedacos[i] = p.Novo(Malhas.Folha(i)); pedacosLeves[i] = p.Novo(Malhas.Folha(i, true)); pedacos[i].magro = pedacosLeves[i]; }); }, delegate { grao = p.Novo(Malhas.Pedra(21, true, .10f)); }, delegate { bolinha = p.Novo(Malhas.Pedra(22, true, .30f)); });
            for (int i = 0; i < elencos.Length; i++) elencos[i] = new Elenco(this); morta = elencos[0].morta;
        }
        void DesenharMortas(Olhar o) { foreach (Morta m in c.mortas) { if (m.levadora != 0) { bool leva = false; foreach (Obreira b in c.eco.gente) if (b.id == m.levadora) { leva = b.tarefa == (byte)Tarefa.LevarMorta; break; } if (leva) continue; } bool fora = m.lugar == 1; if (!fora && !modoCorte) continue; V3 p = new V3(Terreno.MmX(m.x), fora ? 0 : Terreno.MmY(m.y), fora ? Terreno.MmZ(m.y) : -6); if (!o.Ve(p.x, p.y, p.z, 10)) continue; V3 n; if (fora) { p = piso.Chao.Chao(p.x, p.z); n = piso.Chao.NormalChao(p.x, p.z, 1); } else { V3 q = p; n = new V3(0, 1, 0); for (int i = 0; i < 12; i++) { float d = dentro.Base(q); if (d < .1f) break; q = q - new V3(0, 1, 0) * Math.Min(d, 2); } p = q; } Formiga s = morta; s.escala = m.tam / Tamanho; s.Semear((int)(m.giro * 80)); s.tempo = 0; V3 l = new V3(Math.Cos(m.giro), 0, Math.Sin(m.giro)); Encolher(s, p + n * (.9f * s.escala), (n * .15f + V3.Cruz(l, n)).N, l); Montar(s, o.Pontos(p, this.p.h) * m.tam > 44 ? operaria.minima : operaria.tosca, null); } }
    }
}
namespace Formigueiro
{
    sealed partial class Palco
    {
        Casca rainha, bitu; Lote asaF, asaT; Lobo lobo; Moscas moscas; V3 lobo0, lobo1, loboF0, loboF1; bool pediuRainha, pediuBitu, pediuLobo; bool loboNovo = true;
        void PrepararAsas() { if (molde != null) { asaF = molde.asaF; asaT = molde.asaT; return; } asaF = p.Novo(Modelo.Asa(true)); asaT = p.Novo(Modelo.Asa(false)); asaF.alfa = asaT.alfa = true; asaF.sombra = asaT.sombra = false; }
        /// <summary>A rainha, os alados e a aranha têm malhas próprias, feitas em segundo plano só quando vão aparecer.</summary>
        void Especiais(Olhar o, bool corteAgora, int pulou)
        {
            if (!pediuRainha) { pediuRainha = true; of.Pedir(delegate { Casca k = new Casca(p, 0, 1); return delegate { rainha = k; }; }, true); } if (!pediuBitu && c.alados.Count > 0) { pediuBitu = true; of.Pedir(delegate { Casca k = new Casca(p, 0, 2); return delegate { bitu = k; }; }, false); }
            Rainha r = c.rainha; float porta = c.mundo.entrada + 7; bool chega = c.abertura >= 0 && c.passoAbertura > 330 && c.passoAbertura <= 1080, boca = chega && r.lugar == 0 && r.y < Mundo.Sup + 1;   // o poço ainda é raso: ela cava da beirada, com a cabeça na boca
            if (r.corpo && (corteAgora || r.lugar == 1 || boca)) { Bicho q; if (!bichos.TryGetValue(-1, out q)) { bichos[-1] = q = new Bicho { id = -1, semente = 77, especie = 3, tam = 24.5f, casta = Casta.Nanitica, fundo = .12f }; } q.visto = volta; q.asas = r.asas; q.pondo = r.pondo; if (boca) Por(q, true, porta, Colonia.PortaZ, -1, 0, 0, corteAgora, pulou, true); else Por(q, r.lugar == 1, chega && r.lugar == 1 ? Math.Max(r.x, porta) : r.x, r.y, r.dx, r.dy, r.altura, corteAgora, pulou, r.espera > 0 || r.pondo > 0); if (!c.eco.rainhaViva) q.modo = 0; ativos.Add(q); }
            foreach (Alado a in c.alados) { bool fora = a.lugar == 1; float x = Terreno.MmX(a.x), y = fora ? a.altura : Terreno.MmY(a.y), z = fora ? Terreno.MmZ(a.y) : -8; int id = -1000 - a.semente; Bicho q; bool tem = bichos.TryGetValue(id, out q); if (!corteAgora && !fora || !o.Ve(x, y, z, 40)) { if (tem) bichos.Remove(id); continue; } if (!tem) { float h = (a.semente & 255) / 255f; bichos[id] = q = new Bicho { id = id, semente = a.semente, especie = a.femea ? 1 : 2, tam = a.femea ? 21.5f + 1.5f * h : 13.5f + 1.5f * h, casta = Casta.Nanitica, asas = 1, fundo = h, modo = h < .7f ? 0 : 1 }; } q.visto = volta; Por(q, fora, a.x, a.y, a.dx, a.dy, a.altura, corteAgora, pulou, a.espera > 0 && a.estado != 4); ativos.Add(q); }
        }
        void Por(Bicho q, bool fora, float cx, float cy, float dx, float dy, float altura, bool corteAgora, int pulou, bool parada)
        {
            Obreira b = new Obreira { x = cx, y = cy, dx = dx, dy = dy, extra = -1, espera = (short)(parada ? 5 : 0) }; q.solta = false; q.estreito = 0; q.voo = 0; float x = Terreno.MmX(cx); Alvo(q, b, fora, x, fora ? 0 : Terreno.MmY(cy), corteAgora, pulou); if (q.especie == 3) q.alvoV = Math.Max(2.4f, q.alvoV); if (fora && altura > .3f) { float z = Terreno.MmZ(cy); q.alvo = new V3(x, corte.t.Altura(x, z) + altura, z); q.solta = true; q.voo = altura; q.alvoV = 60; q.nAlvo = new V3(-dx * .25, 1, .15).N; q.olha = new V3(dx, .1, -dy); }
        }
        /// <summary>Asas: dobradas sobre o corpo no chão; em voo, o batimento é um borrão.</summary>
        void Vestir(Formiga b, Bicho q)
        {
            if (q.especie == 0 || q.asas <= 0) return; Pose t = b.corpo.Escala(b.escala); float cf = q.especie == 2 ? 10.8f : 11.6f, ct = cf * .70f; V3 cor = new V3(1, 1, 1); for (int s = -1; s <= 1; s += 2)
            {
                if (q.asas < .9f && s > 0) continue; V3 r1 = new V3(-.05, .92, .62 * s), r2 = new V3(-.75, .72, .60 * s); if (q.voo > 0) { for (int k = 0; k < 4; k++) { double g = .15 + .95 * Math.Sin(b.tempo * 170 + k * .55 + q.id); Asa(t, asaF, r1, new V3(-.18, Math.Sin(g), s * Math.Cos(g)), s, cf, cor * .5f); Asa(t, asaT, r2, new V3(-.42, Math.Sin(g * .9), s * Math.Cos(g * .9)), s, ct, cor * .5f); } continue; }
                float vib = .02f * (float)Math.Sin(b.tempo * 2 + s); Asa(t, asaT, r2, new V3(-1, .06 + vib, s * .20), s, ct, cor); Asa(t, asaF, r1, new V3(-1, .13 + vib, s * .13), s, cf, cor);
            }
        }
        static void Asa(Pose t, Lote l, V3 raiz, V3 dir, int s, float comp, V3 cor) { V3 x = dir.N, tras = new V3(-1, 0, 0); V3 z = tras - x * V3.Ponto(tras, x); if (z.Tam < .35f) z = new V3(0, 0, -s) - x * (-s * x.z); z = z.N; V3 y = V3.Cruz(z, x); l.Por((t * new Pose(x, y, z, raiz)).Escala(comp), cor, 0); }
        void DesenharLobo(Olhar o, float frac, float dt)
        {
            Aranha a = c.aranha; if (!a.ativa) { loboNovo = true; return; } if (!pediuLobo) { pediuLobo = true; of.Pedir(delegate { Lobo l = new Lobo(p); return delegate { lobo = l; }; }, true); } if (loboPasso != c.passo) { loboPasso = c.passo; float x = Terreno.MmX(a.x), z = Terreno.MmZ(a.z); lobo0 = loboNovo ? new V3(x, 0, z) : lobo1; loboF0 = loboF1; lobo1 = new V3(x, 0, z); loboF1 = new V3(a.dx, 0, -a.dz); if (loboNovo) loboF0 = loboF1; loboNovo = false; }
            V3 q = V3.Mix(lobo0, lobo1, frac), f = V3.Mix(loboF0, loboF1, frac); q.y = piso.Chao.Altura(q.x, q.z); if (lobo == null || !o.Ve(q.x, q.y, q.z, 34)) return; lobo.Seguir(dt, piso.Chao, q, f, a.ameaca * (a.estado == 3 ? 0 : .8f), a.estado == 2 ? 1 : 0); lobo.Desenhar(o);
        }
        long loboPasso = -1;
    }
}

// O terreno em pedaços: cada um é esculpido em segundo plano quando a câmera vai precisar dele, no grau de detalhe que o quadro pede.
using System;
using System.Collections.Generic;
using System.Threading;

namespace Formigueiro
{
    /// <summary>Oficina: roda os trabalhos pesados em poucas linhas de execução (cada uma segura uns 15 MB enquanto esculpe), sem disputar o processador com quem estiver usando o PC.</summary>
    sealed class Oficina : IDisposable
    {
        readonly object trava = new object(); readonly LinkedList<Action> fila = new LinkedList<Action>(); readonly Queue<Action> prontos = new Queue<Action>(); int ativos; volatile bool fim; public Exception erro;
        readonly Thread[] linhas; public Oficina(int n) { linhas = new Thread[n]; for (int i = 0; i < n; i++) { Thread t = linhas[i] = new Thread(Trabalhar) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = "oficina" }; t.Start(); } }
        public static int Linhas { get { return Math.Max(1, Math.Min(8, Environment.ProcessorCount - 2)); } }
        /// <summary>faz roda em segundo plano e devolve o que entregar na linha de execução do desenho.</summary>
        public void Pedir(Func<Action> faz, bool urgente) { Action a = delegate { Action pronto = null; try { pronto = faz(); } catch (Exception e) { erro = e; } lock (trava) { ativos--; if (pronto != null) prontos.Enqueue(pronto); Monitor.PulseAll(trava); } }; lock (trava) { if (urgente) fila.AddFirst(a); else fila.AddLast(a); ativos++; Monitor.PulseAll(trava); } }
        void Trabalhar() { while (!fim) { Action a; lock (trava) { while (fila.Count == 0 && !fim) if (!Monitor.Wait(trava, 1500)) Escultor.Largar(); if (fim) return; if (fila.Count == 0) continue; a = fila.First.Value; fila.RemoveFirst(); } a(); Palco.Varrer(); } }
        public bool Parada { get { lock (trava) return ativos == 0 && prontos.Count == 0; } }
        /// <summary>Entrega o que ficou pronto, até o limite pedido, para um quadro nunca engasgar.</summary>
        public int Entregar(int maximo) { int n = 0; while (n < maximo) { Action a; lock (trava) { if (prontos.Count == 0) break; a = prontos.Dequeue(); } a(); n++; } if (erro != null) { Exception e = erro; erro = null; throw new Exception("oficina: " + e.Message, e); } return n; }
        public void Terminar() { while (true) { Entregar(1000); lock (trava) { if (ativos == 0 && prontos.Count == 0) return; if (prontos.Count == 0) Monitor.Wait(trava, 200); } } }
        public void Dispose() { fim = true; lock (trava) { fila.Clear(); prontos.Clear(); Monitor.PulseAll(trava); } foreach (Thread t in linhas) if (t != null) t.Join(8000); }
    }

    sealed class Ladrilho { public Lote terra; public Pedrinhas pedras; public V3 centro; public float raio; public bool pedido, velho, vencido; public int versao; public void Soltar(Pintor p) { p.Tirar(terra); terra = null; } }

    /// <summary>Uma malha que pode ser solta quando a memória aperta. Sai primeiro a que está há mais tempo sem aparecer.</summary>
    sealed class Guardado
    {
        public Lote l; public Action solta;
        public static void De(Dictionary<int, Ladrilho> d, Pintor p, List<Guardado> g) { foreach (KeyValuePair<int, Ladrilho> kv in d) if (kv.Value.terra != null && !kv.Value.pedido) { int k = kv.Key; Ladrilho q = kv.Value; g.Add(new Guardado { l = q.terra, solta = delegate { q.Soltar(p); d.Remove(k); } }); } }
        /// <summary>Se passou do teto, solta o que não aparece há uns dez segundos, do mais antigo para o mais novo, até o piso.</summary>
        public static void Enxugar(List<Guardado> g, long agora, long teto, long piso) { long s = 0; foreach (Guardado x in g) s += x.l.Bytes; if (s <= teto) return; g.Sort(delegate(Guardado a, Guardado b) { return a.l.visto.CompareTo(b.l.visto); }); foreach (Guardado x in g) { if (s <= piso || agora - x.l.visto < 600) return; s -= x.l.Bytes; x.solta(); } }
    }

    /// <summary>A face do corte, com as galerias.</summary>
    sealed class Corte
    {
        public static readonly float[] Grao = { .25f, .4f, .8f, 1.6f, 3.4f }; static readonly int[] Bloco = { 8, 5, 3, 2, 1 }; const int Lado = 80; const float Fundo = -30, Frente = 4;
        readonly Dictionary<int, Ladrilho>[] tudo = { new Dictionary<int, Ladrilho>(), new Dictionary<int, Ladrilho>(), new Dictionary<int, Ladrilho>(), new Dictionary<int, Ladrilho>(), new Dictionary<int, Ladrilho>() }; readonly Pintor p; readonly Oficina of; readonly Cascalho casc; readonly long semente; public Terreno t; float[] fundos; bool refazendo; double ultima = -9; int versao, usado = -1;
        public Corte(Pintor p, Oficina of, Cascalho casc, Colonia c) { this.p = p; this.of = of; this.casc = casc; semente = c.semente; fundos = Campo.Fundos(c.mundo); t = new Terreno(new Campo(c.mundo, fundos), Copia(c)); c.mundo.mudancas.Clear(); }
        /// <summary>O leito da trilha não muda durante a vida da colônia: vai em tabela, para outras linhas de execução lerem.</summary>
        static Func<float, float> Copia(Colonia c) { float[] v = new float[Mundo.L + 1]; for (int i = 0; i <= Mundo.L; i++) v[i] = c.Leito(i); return delegate(float x) { int i = Math.Max(0, Math.Min(Mundo.L - 1, (int)x)); return v[i] + (v[i + 1] - v[i]) * R.Cl(x - i, 0, 1); }; }
        static int Chave(int x, int y) { return (y + 500) * 1000 + x + 500; }
        /// <summary>O grau de detalhe para um quadro com tantos pontos por milímetro.</summary>
        public static int Nivel(float pontos, bool economico) { if (economico) pontos *= .6f; return pontos >= 28 ? 0 : pontos >= 11 ? 1 : pontos >= 4.2f ? 2 : pontos >= .95f ? 3 : 4; }

        List<int[]> Visiveis(Olhar o, int nivel, float folga)
        {
            float l = Grao[nivel] * Lado; List<int[]> r = new List<int[]>(); float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; foreach (float z in new[] { Frente, -22f }) for (int k = 0; k < 4; k++) { V3 q = o.NoPlano((k & 1) * 2 - 1, (k >> 1) * 2 - 1, z); q.x = R.Cl(q.x, -900, 900); q.y = R.Cl(q.y, -700, 30); x0 = Math.Min(x0, q.x); x1 = Math.Max(x1, q.x); y0 = Math.Min(y0, q.y); y1 = Math.Max(y1, q.y); }
            for (int y = (int)Math.Floor((y0 - folga) / l); y <= (int)Math.Floor((y1 + folga) / l); y++) for (int x = (int)Math.Floor((x0 - folga) / l); x <= (int)Math.Floor((x1 + folga) / l); x++) if (y * l < 30) r.Add(new[] { x, y }); return r;
        }
        double reservou = -9;
        /// <summary>O ninho inteiro no grau mais grosso fica sempre na memória. Num computador lento ou ocupado, a terra pode aparecer simples por um instante, nunca com um buraco.</summary>
        public void Reservar(double agora)
        {
            if (agora - reservou < 1.5) return; reservou = agora; int n = Grao.Length - 1; float l = Grao[n] * Lado; for (int y = (int)Math.Floor(-700 / l); y * l < 30; y++) for (int x = (int)Math.Floor(-900 / l); x * l < 900; x++) { Ladrilho q; int k = Chave(x, y); if (!tudo[n].TryGetValue(k, out q)) { tudo[n][k] = q = new Ladrilho(); Fazer(q, n, x, y, true); } else if (q.vencido && !q.pedido) Fazer(q, n, x, y, false); }
        }
        /// <summary>Encomenda o que o olhar vai ver. Verdadeiro quando já está tudo pronto.</summary>
        // blocos logo fora da tela, que ainda fazem sombra dentro dela: sem eles, a luz entrava de uma vez quando um bloco saía do quadro
        const float Alcance = 26; readonly HashSet<int> naTela = new HashSet<int>();
        public bool Pedir(Olhar o, int nivel, bool urgente) { bool ok = true; naTela.Clear(); foreach (int[] q in Visiveis(o, nivel, 0)) naTela.Add(Chave(q[0], q[1])); foreach (int[] q in Visiveis(o, nivel, Alcance)) { bool mostra = naTela.Contains(Chave(q[0], q[1])); Ladrilho l; if (!tudo[nivel].TryGetValue(Chave(q[0], q[1]), out l)) { tudo[nivel][Chave(q[0], q[1])] = l = new Ladrilho(); Fazer(l, nivel, q[0], q[1], urgente); } else if (l.vencido && !l.pedido && urgente) Fazer(l, nivel, q[0], q[1], urgente); if (l.terra == null && mostra) ok = false; } return ok; }
        void Fazer(Ladrilho l, int nivel, int x, int y, bool urgente) { l.pedido = true; Terreno u = t; int v = versao; of.Pedir(delegate { Pedaco m; Pedrinhas ped; Esculpir(u, nivel, x, y, out m, out ped); return delegate { if (l.terra != null && l.versao > v) { l.pedido = l.velho = false; return; } Receber(l, nivel, x, y, m, ped); l.versao = v; if (l.velho) { l.velho = false; l.vencido = l.versao != versao; } }; }, urgente); }
        void Receber(Ladrilho l, int nivel, int x, int y, Pedaco m, Pedrinhas ped) { l.pedido = l.vencido = false; Lote a = l.terra; l.terra = p.Novo(m); l.pedras = ped; float d = Grao[nivel] * Lado; l.centro = new V3((x + .5) * d, (y + .5) * d, -13); l.raio = d * .75f + 17; p.Tirar(a); }

        void Esculpir(Terreno u, int nivel, int x, int y, out Pedaco m, out Pedrinhas ped)
        {
            float h = Grao[nivel], l = h * Lado; int nz = (int)Math.Ceiling((Frente - Fundo) / h); V3 min = new V3(x * l, y * l, Fundo); bool topo = (y + 1) * l > -12;
            m = Escultor.Meu.Extrair(u.Base, delegate(V3 q, float liso) { return u.Fino(q, liso, h); }, min, Lado, Lado, nz, h, Bloco[nivel], 2.3f, delegate(V3 q, V3 n, out V3 cor, out float br, ref float cam) { cor = u.Cor(q); br = 0; if (topo && q.y > -7 && n.y > .3f) { float a = q.y - u.Altura(q.x, q.z); if (a > -1.6f) { cam = 1; cor = new V3(.82 * cor.x / Math.Max(.4f, cor.x), .78 * cor.y / Math.Max(.4f, cor.y), .78 * cor.z / Math.Max(.4f, cor.z)); } } }, 3, 0, 30);
            ped = new Pedrinhas(); const float C = 16; float menor = nivel <= 1 ? .10f : nivel == 2 ? .27f : .5f; for (int cy = (int)Math.Floor(min.y / C); cy * C < min.y + l; cy++) for (int cx = (int)Math.Floor(min.x / C); cx * C < min.x + l; cx++)
                {
                    if (cy >= 0) continue; Random r = new Random((int)(semente & 0xFFFF) * 7919 ^ cx * 73856093 ^ cy * 19349663); for (int i = 0; i < 96; i++)
                    {
                        float px = (cx + (float)r.NextDouble()) * C, py = (cy + (float)r.NextDouble()) * C; bool pedra = r.NextDouble() < .42; float ra = (.10f + .62f * (float)Math.Pow(r.NextDouble(), 5)) * (pedra ? 1.15f : 1); bool chao = i >= 82; int s0 = r.Next(); if (chao) ra = .10f + .55f * (float)Math.Pow(r.NextDouble(), 3);
                        if (ra < menor || px < min.x || py < min.y || px >= min.x + l || py >= min.y + l) continue; float gx, gy, dentro = u.c.Ler(px, py, out gx, out gy); V3 q, d; if (chao) { if (dentro < 1.5f) continue; q = new V3(px, py, -2 - (s0 % 1000) * .009f); d = new V3(0, -1, 0); } else { q = new V3(px, py, 3.5); d = new V3(0, 0, -1); } if (dentro > 3 && !chao) continue;
                        bool achou = false; for (int k = 0; k < 40; k++) { float e = u.D(q); if (e < .03f) { achou = true; break; } q = q + d * Math.Min(1.4f, e * .7f); } if (!achou || q.z < -20) continue; Random rr = new Random(s0); ped.Por(q, u.Normal(q, .3f), ra, pedra ? 1 : 0, pedra ? Pedrinhas.CorPedra(rr) : V3.Mix(new V3(1, 1, 1), u.Cor(q), .7f) * Pedrinhas.CorTorrao(rr).x, rr);
                    }
                }
            m.Apertar(); ped.Fechar();
        }

        /// <summary>Troca o campo quando a colônia cavou ou o montinho cresceu. Só refaz o que mudou de lugar e está à vista.</summary>
        public void Atualizar(Mundo m, double agora, Olhar o, int nivel, Action<Terreno> trocou)
        {
            if (refazendo || agora - ultima < .35) return; Campo velho = t.c; bool mudou = m.mudancas.Count > 0; if (!mudou) { if (agora - ultima < 20) return; float dif = 0; for (int i = 0; i < Mundo.L; i++) dif = Math.Max(dif, Math.Abs(m.monte[i] - velho.monteCru[i])); if (dif < .4f) { ultima = agora; return; } }
            ultima = agora; refazendo = true; m.mudancas.Clear(); byte[] cel = (byte[])m.cel.Clone(); float[] monte = (float[])m.monte.Clone(), rel = m.relevo; int ent = m.entrada; List<int[]> ve = new List<int[]>(); if (o != null) for (int i = 0; i < 2; i++) { int n = i == 0 ? nivel : usado; if (n >= 0 && (i == 0 || n != nivel)) foreach (int[] q in Visiveis(o, n, 12)) ve.Add(new[] { q[0], q[1], n }); }   // o grau pedido e o que ainda está na tela: os dois trocam de uma vez só
            of.Pedir(delegate
            {
                Campo novo = new Campo(cel, monte, rel, ent, fundos); int x0 = 9999, x1 = -1, y0 = 9999, y1 = -1; for (int y = Mundo.Sup; y < Mundo.A; y++) for (int x = 0; x < Mundo.L; x++) { int i = y * Mundo.L + x; if (cel[i] != velho.cel[i]) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); } } bool monteMudou = false; for (int x = 0; x < Mundo.L; x++) if (Math.Abs(monte[x] - velho.monteCru[x]) > .05f) { monteMudou = true; x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, Mundo.Sup - 14); y1 = Math.Max(y1, Mundo.Sup); }
                Terreno u = new Terreno(novo, t.leito); float mx0 = Terreno.MmX(x0) - 14, mx1 = Terreno.MmX(x1 + 1) + 14, my1 = Terreno.MmY(y0) + 14, my0 = Terreno.MmY(y1 + 1) - 14; if (monteMudou) { mx0 = Math.Min(mx0, u.buracoX - 70); mx1 = Math.Max(mx1, u.buracoX + 70); }
                List<int[]> refaz = new List<int[]>(); foreach (int[] q in ve) { float l = Grao[q[2]] * Lado; if (x1 >= 0 && (q[0] + 1) * l > mx0 && q[0] * l < mx1 && (q[1] + 1) * l > my0 && q[1] * l < my1) refaz.Add(q); } Pedaco[] pm = new Pedaco[refaz.Count]; Pedrinhas[] pp = new Pedrinhas[refaz.Count]; int falta = refaz.Count; object tr = new object();
                Action final = delegate
                {
                    t = u; versao++; refazendo = false; ux0 = x1 < 0 ? 1e9f : Terreno.MmX(x0); ux1 = x1 < 0 ? -1e9f : Terreno.MmX(x1 + 1); uy0 = Terreno.MmY(y1 + 1); uy1 = Terreno.MmY(y0); for (int n = 0; n < Grao.Length; n++) { float ln = Grao[n] * Lado; foreach (KeyValuePair<int, Ladrilho> kv in tudo[n]) { int kx = kv.Key % 1000 - 500, ky = kv.Key / 1000 - 500; if (x1 < 0 || !((kx + 1) * ln > mx0 && kx * ln < mx1 && (ky + 1) * ln > my0 && ky * ln < my1)) continue; int nn = n, j = refaz.FindIndex(delegate(int[] q) { return q[2] == nn && q[0] == kx && q[1] == ky; }); if (j < 0 && kv.Value.pedido) { kv.Value.velho = kv.Value.vencido = true; continue; } if (j >= 0) { Receber(kv.Value, n, kx, ky, pm[j], pp[j]); kv.Value.versao = versao; kv.Value.velho = false; } else kv.Value.vencido = true; } } if (trocou != null) trocou(u);
                };
                if (falta == 0) return final; for (int i = 0; i < refaz.Count; i++) { int k = i; of.Pedir(delegate { Esculpir(u, refaz[k][2], refaz[k][0], refaz[k][1], out pm[k], out pp[k]); lock (tr) { if (--falta > 0) return null; } return final; }, true); } return null;
            }, true);
        }
        /// <summary>Desenha no grau pedido quando ele está completo e em dia; até lá, no que já estava na tela, ou no mais grosso que servir. Nunca mistura terra nova com antiga se houver escolha, porque o túnel apareceria cortado.</summary>
        public void Desenhar(Olhar o, int nivel, int altura)
        {
            int usa = -1, vencido = -1, parte = -1; float mais = 0; for (int i = -1; i < Grao.Length - nivel; i++) { int n = i <= 0 ? nivel : nivel + i; if (i == 0) { if (usado < 0) continue; n = usado; } List<int[]> v = Visiveis(o, n, 0); int tem = 0; bool fresco = true; foreach (int[] q in v) { Ladrilho l; if (tudo[n].TryGetValue(Chave(q[0], q[1]), out l) && l.terra != null) { tem++; if (l.vencido) fresco = false; } } if (tem == v.Count) { if (fresco && (n <= nivel + 1 || vencido < 0) || i == 0 && usado == nivel) { usa = n; break; } if (vencido < 0 || i == 0) vencido = n; } else if (tem > mais * v.Count) { mais = tem / (float)v.Count; parte = n; } }
            if (usa < 0) usa = vencido >= 0 ? vencido : parte; if (usa >= 0) { int n = usado = usa; GrauVisto = n; foreach (int[] q in Visiveis(o, n, Alcance)) { Ladrilho l; if (!tudo[n].TryGetValue(Chave(q[0], q[1]), out l) || l.terra == null || !o.Ve(l.centro.x, l.centro.y, l.centro.z, l.raio + Alcance)) continue; l.terra.Por(Pose.Zero, new V3(1, 1, 1), 0); if (o.Ve(l.centro.x, l.centro.y, l.centro.z, l.raio)) casc.Desenhar(o, l.pedras, altura); } }
        }
        /// <summary>Os pedaços finos, que podem sair da memória e ser refeitos quando a câmera voltar. Os graus mais grossos cobrem o ninho inteiro e ficam.</summary>
        public void Guardados(List<Guardado> g) { for (int n = 0; n < 3; n++) Guardado.De(tudo[n], p, g); }
        public int GrauVisto = -1;
        float ux0, ux1, uy0, uy1;
        /// <summary>Se a última troca de campo mexeu perto da câmara.</summary>
        public bool MudouPerto(Camara m) { float x = Terreno.MmX(m.cx), y = Terreno.MmY(m.cy); return x + m.rx * 2 + 4 > ux0 && x - m.rx * 2 - 4 < ux1 && y + m.ry * 2 + 4 > uy0 && y - m.ry * 2 - 4 < uy1; }
        public int Contar() { int c = 0; foreach (Dictionary<int, Ladrilho> d in tudo) c += d.Count; return c; }
    }

    /// <summary>O chão visto de fora: pedaços finos perto da câmera e uma malha só para o que está longe.</summary>
    sealed class Piso
    {
        static readonly float[] Grao = { .42f, 1.1f }; const int Lado = 112; readonly Dictionary<int, Ladrilho>[] tudo = { new Dictionary<int, Ladrilho>(), new Dictionary<int, Ladrilho>() }; readonly Pintor p; readonly Oficina of; readonly Cascalho casc; readonly long semente; Terreiro t; Lote longeCorte, longePerto; int versao, longeVersao = -1, longeFalta;
        public Piso(Pintor p, Oficina of, Cascalho casc, Terreno u, long semente) { this.p = p; this.of = of; this.casc = casc; this.semente = semente; t = new Terreiro(u); Medir(); }
        /// <summary>A altura do ponto mais alto do chão. O montinho de uma colônia adulta fica bem na frente da câmera.</summary>
        void Medir() { pico = 0; for (int i = 0; i < Mundo.L; i++) pico = Math.Max(pico, t.t.c.monte[i]); pico += 6; }
        float pico;
        public Terreiro Chao { get { return t; } }
        /// <summary>O montinho mudou: refaz só o que está perto dele. O chão antigo fica na tela até o novo chegar.</summary>
        public void Trocar(Terreno u) { bool mudou = false; for (int i = 0; i < Mundo.L; i++) if (Math.Abs(u.c.monte[i] - t.t.c.monte[i]) > .3f) mudou = true; bool abriu = u.c.aberto[Mundo.Sup * Mundo.L + u.c.entrada] != t.t.c.aberto[Mundo.Sup * Mundo.L + u.c.entrada]; if (!mudou && !abriu) return; t = new Terreiro(u); Medir(); versao++; for (int n = 0; n < tudo.Length; n++) foreach (KeyValuePair<int, Ladrilho> kv in tudo[n]) { float l = Grao[n] * Lado, x = (kv.Key % 1000 - 500) * l; if (kv.Value.versao == versao - 1 && !kv.Value.pedido && (x > u.buracoX + 130 || x + l < u.buracoX - 130)) kv.Value.versao = versao; } }
        static int Chave(int x, int z) { return (z + 500) * 1000 + x + 500; }
        List<int[]> Visiveis(Olhar o, int n)
        {
            float l = Grao[n] * Lado, x0 = 1e9f, x1 = -1e9f, z0 = 1e9f, z1 = -1e9f; for (int k = 0; k < 12; k++) { float u = (k & 1) * 2 - 1, v = -1 + (k >> 1) * .38f; V3 a = o.NoPlano(u, v, -1e5f), d = (a - o.olho).N; if (d.y > -.02f) d.y = -.02f; foreach (float alto in new[] { -6f, Math.Max(12, pico) }) { float q = Math.Max(0, (o.olho.y - alto) / -d.y); V3 g = o.olho + d * q; x0 = Math.Min(x0, g.x); x1 = Math.Max(x1, g.x); z0 = Math.Min(z0, g.z); z1 = Math.Max(z1, g.z); } }
            z0 = Math.Max(z0, -140); z1 = Math.Min(z1, 190); x0 = Math.Max(x0, -560); x1 = Math.Min(x1, 560); List<int[]> r = new List<int[]>(); for (int z = (int)Math.Floor(z0 / l); z <= (int)Math.Floor(z1 / l); z++) for (int x = (int)Math.Floor(x0 / l); x <= (int)Math.Floor(x1 / l); x++) { if ((z + 1) * l <= -140) continue; if (o.Ve((x + .5f) * l, t.t.Altura((x + .5f) * l, (z + .5f) * l), (z + .5f) * l, l * .95f)) r.Add(new[] { x, z }); } return r;
        }
        public static int Nivel(float pontos, bool economico) { return pontos * (economico ? .6f : 1) >= 12 ? 0 : 1; }
        public bool Pedir(Olhar o, bool corte, int nivel, bool urgente)
        {
            bool ok = corte ? longeCorte != null : longePerto != null; if (longeFalta == 0 && longeVersao != versao) { longeFalta = 2; longeVersao = versao; Terreiro u = t; foreach (bool c in new[] { true, false }) { bool cc = c; of.Pedir(delegate { Malha m = Longe(u, cc ? -28 : -138, (cc ? 1.6f : 2.4f) * (p.economico ? 1.9f : 1)); return delegate { longeFalta--; Lote l = p.Novo(m); if (cc) { p.Tirar(longeCorte); longeCorte = l; } else { p.Tirar(longePerto); longePerto = l; } }; }, true); } }
            if (corte) return ok; foreach (int[] q in Visiveis(o, nivel)) { Ladrilho l; int k = Chave(q[0], q[1]); if (!tudo[nivel].TryGetValue(k, out l)) tudo[nivel][k] = l = new Ladrilho(); if (!l.pedido && (l.terra == null || l.versao != versao)) { l.pedido = true; Ladrilho a = l; Terreiro u = t; int v = versao, x = q[0], z = q[1]; of.Pedir(delegate { Pedrinhas ped; Pedaco m = Fazer(u, nivel, x, z, out ped); return delegate { Lote antes = a.terra; a.pedido = false; a.versao = v; float d = Grao[nivel] * Lado; a.terra = p.Novo(m); p.Tirar(antes); a.pedras = ped; a.centro = new V3((x + .5) * d, 0, (z + .5) * d); a.raio = d * .75f + 12; }; }, urgente); } if (l.terra == null) ok = false; } return ok;
        }
        Pedaco Fazer(Terreiro u, int nivel, int tx, int tz, out Pedrinhas ped)
        {
            const int M = 6; int n = Lado + 1, g = n + 2 * M; float h = Grao[nivel], l = h * Lado, x0 = tx * l, z0 = tz * l; float[] a = new float[g * g]; for (int j = 0; j < g; j++) for (int i = 0; i < g; i++) { float x = x0 + (i - M) * h, z = z0 + (j - M) * h, q = u.Altura(x, z); a[j * g + i] = q + u.t.Graos(x, z, q); }
            Pedaco r = new Pedaco(n * n, (n - 1) * (n - 1) * 6); float[] V = r.v; int k = 0; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    int c = (j + M) * g + i + M; float y = a[c]; V3 nn = new V3(a[c - 1] - a[c + 1], 2 * h, a[c - g] - a[c + g]).N; float oc = 0; foreach (int d in new[] { 1, 3, 6 }) { float e = Math.Max(0, a[c - d] - y) + Math.Max(0, a[c + d] - y) + Math.Max(0, a[c - d * g] - y) + Math.Max(0, a[c + d * g] - y); oc += e / (d * h); } float ao = 1 / (1 + oc * .42f); float x = x0 + i * h, z = z0 + j * h; V3 cor = Cor(u, x, z);
                    V[k] = x; V[k + 1] = y; V[k + 2] = z; V[k + 3] = nn.x; V[k + 4] = nn.y; V[k + 5] = nn.z; V[k + 6] = cor.x; V[k + 7] = cor.y; V[k + 8] = cor.z; V[k + 9] = 0; V[k + 10] = ao; V[k + 11] = 3; V[k + 12] = 1; V[k + 13] = 27; k += 14;
                }
            r.nv = n * n; k = 0; for (int j = 0; j < n - 1; j++) for (int i = 0; i < n - 1; i++) { int c = j * n + i; r.i[k++] = c; r.i[k++] = c + n; r.i[k++] = c + 1; r.i[k++] = c + 1; r.i[k++] = c + n; r.i[k++] = c + n + 1; } r.ni = k;
            ped = new Pedrinhas(); const float C = 16; for (int cz = (int)Math.Floor(z0 / C); cz * C < z0 + l; cz++) for (int cx = (int)Math.Floor(x0 / C); cx * C < x0 + l; cx++) Espalhar(u, cx, cz, C, nivel == 0 ? .1f : .3f, delegate(float x, float z) { return x >= x0 && z >= z0 && x < x0 + l && z < z0 + l; }, ped, semente); r.Apertar(); ped.Fechar(); return r;
        }
        public static V3 Cor(Terreiro u, float x, float z) { float m = R.S(-1, 1, Rapido.Fbm(x * .022f, z * .022f, 9, 2)); V3 c = V3.Mix(new V3(.86, .82, .80), new V3(.62, .60, .60), m * .8f * u.t.Solto(x, z)); return c; }
        delegate bool Cabe(float x, float z);
        static void Espalhar(Terreiro u, int cx, int cz, float C, float menor, Cabe cabe, Pedrinhas ped, long semente)
        {
            Random r = new Random((int)(semente & 0xFFFF) * 104729 ^ cx * 83492791 ^ cz * 73856093); for (int i = 0; i < 74; i++)
            {
                float x = (cx + (float)r.NextDouble()) * C, z = (cz + (float)r.NextDouble()) * C; bool pedra = r.NextDouble() < .38; float solto = u.t.Solto(x, z), lim = solto < .5f ? .30f : 1.45f, ra = .12f + lim * (float)Math.Pow(r.NextDouble(), 6) + .10f * (float)r.NextDouble(); int s = r.Next(); if (ra < menor || !cabe(x, z)) continue; float dx = x - u.t.buracoX, dz = z + 6; if (dx * dx + dz * dz < 80) continue;
                Random q = new Random(s); ped.Por(u.Chao(x, z), u.NormalChao(x, z, .5f), ra, pedra ? 1 : 0, pedra ? Pedrinhas.CorPedra(q) : Pedrinhas.CorTorrao(q) * .85f, q);
            }
        }
        static Malha Longe(Terreiro u, float zIni, float h)
        {
            List<float> zs = new List<float>(), xs = new List<float>(); for (float z = zIni; z > -640; z -= h * (1 + .010f * (zIni - z))) zs.Add(z); zs.Add(-660); for (float x = 0; x < 860; x += h * (1 + (x > 480 ? .02f * (x - 480) : 0))) xs.Add(x); int nx = xs.Count * 2 - 1, nz = zs.Count; Pedaco r = new Pedaco(nx * nz, (nx - 1) * (nz - 1) * 6); r.nv = nx * nz;
            System.Threading.Tasks.Parallel.For(0, nz, j => { for (int i = 0; i < nx; i++) { int m = i - xs.Count + 1; float x = m < 0 ? -xs[-m] : xs[m], z = zs[j], abre = 1 + Math.Max(0, zIni - z) * .0016f; x *= abre; float y = u.t.Altura(x, z) + u.t.Graos(x, z, 0) * .8f - (j == 0 ? .5f : 0), e = h; V3 n = u.NormalChao(x, z, e), c = Cor(u, x, z); int k = (j * nx + i) * 14; float[] V = r.v; V[k] = x; V[k + 1] = y; V[k + 2] = z; V[k + 3] = n.x; V[k + 4] = n.y; V[k + 5] = n.z; V[k + 6] = c.x; V[k + 7] = c.y; V[k + 8] = c.z; V[k + 10] = .85f; V[k + 11] = 3; V[k + 12] = 1; V[k + 13] = 27; } });
            int q = 0; for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++) { int a = j * nx + i; r.i[q++] = a; r.i[q++] = a + 1; r.i[q++] = a + nx; r.i[q++] = a + 1; r.i[q++] = a + nx + 1; r.i[q++] = a + nx; } r.ni = q; return r.ComoMalha();
        }
        public int GrauVisto = -1;
        public void Desenhar(Olhar o, bool corte, int nivel, int altura)
        {
            Lote g = corte ? longeCorte : longePerto; if (g != null) g.Por(Pose.Zero, new V3(1, 1, 1), 0); if (corte) return;
            // enquanto o grau pedido não chega, fica o outro, que já estava na tela
            int n = nivel; float mais = -1; for (int i = 0; i < 2 && mais < 1; i++) { int k = i == 0 ? nivel : 1 - nivel, tem = 0; List<int[]> w = Visiveis(o, k); foreach (int[] q in w) { Ladrilho l; if (tudo[k].TryGetValue(Chave(q[0], q[1]), out l) && l.terra != null) tem++; } float parte = w.Count == 0 ? 1 : tem / (float)w.Count; if (parte > mais) { mais = parte; n = k; } }
            GrauVisto = n; foreach (int[] q in Visiveis(o, n)) { Ladrilho l; if (!tudo[n].TryGetValue(Chave(q[0], q[1]), out l) || l.terra == null) continue; l.terra.Por(Pose.Zero, new V3(1, 1, 1), 0); casc.Desenhar(o, l.pedras, altura); }
        }
        public void Guardados(List<Guardado> g) { for (int n = 0; n < 2; n++) Guardado.De(tudo[n], p, g); }
    }
}

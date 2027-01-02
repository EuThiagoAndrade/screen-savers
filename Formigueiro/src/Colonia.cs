// A colônia inteira: junta a economia, o terreno e as formigas, e avança em passos fixos de um décimo de segundo.
// Não lê relógio nem configuração do Windows: data, hora e ritmo chegam de fora. A câmera nunca escreve aqui.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    enum Tarefa : byte { Repousar, Mudar, Cuidar, Sair, Procurar, Escalar, Cortar, Descer, Voltar, Entregar, IrObra, Cavar, Subir, Despejar, Recolher, LevarLixo, Guardar, Fora, LevarCria, BuscarMorta, LevarMorta, Lutar }
    enum Carga : byte { Nada, Folha, Grao, Lixo, Cria, Morta }

    /// <summary>De onde sai folha: a plantinha, as duas beiradas do mundo e, às vezes, uma folha gigante caída.</summary>
    sealed class Fonte { public byte tipo; public float x, z, forca, tem = 1; public bool conhecida; public void Passar(Fita f) { f.V(ref tipo); f.V(ref x); f.V(ref z); f.V(ref forca); f.V(ref tem); f.V(ref conhecida); } }
    sealed class Morta { public byte lugar; public float x, y, tam, giro; public Casta casta; public int levadora, idade; public void Passar(Fita f) { f.V(ref lugar); f.V(ref x); f.V(ref y); f.V(ref tam); f.V(ref giro); byte c = (byte)casta; f.V(ref c); casta = (Casta)c; f.V(ref levadora); f.V(ref idade); } }
    /// <summary>Içá ou bitu à espera da revoada.</summary>
    sealed class Alado { public bool femea; public byte lugar, estado; public float x, y, ax, ay, altura, dx, dy, faixa; public int cel = -1, espera, camara, semente; public void Passar(Fita f) { f.V(ref femea); f.V(ref lugar); f.V(ref estado); f.V(ref x); f.V(ref y); f.V(ref ax); f.V(ref ay); f.V(ref altura); f.V(ref dx); f.V(ref dy); f.V(ref faixa); f.V(ref cel); f.V(ref espera); f.V(ref camara); f.V(ref semente); } }
    sealed class Aranha { public bool ativa; public float x, z, dx = 1, dz, ameaca; public int resta, bote, estado, pausa; public void Passar(Fita f) { f.V(ref ativa); f.V(ref x); f.V(ref z); f.V(ref dx); f.V(ref dz); f.V(ref ameaca); f.V(ref resta); f.V(ref bote); f.V(ref estado); f.V(ref pausa); } }
    sealed class Rainha { public float x, y, dx = 1, dy, ax, ay, px, py, altura; public byte lugar; public int camara, cel = -1, espera, pondo; public float asas; public bool corpo = true, mudando; public int postos; public void Passar(Fita f) { f.V(ref x); f.V(ref y); f.V(ref dx); f.V(ref dy); f.V(ref ax); f.V(ref ay); f.V(ref px); f.V(ref py); f.V(ref altura); f.V(ref lugar); f.V(ref camara); f.V(ref cel); f.V(ref espera); f.V(ref pondo); f.V(ref asas); f.V(ref corpo); f.V(ref mudando); f.V(ref postos); } }

    sealed partial class Colonia
    {
        public const int PassosPorSegundo = 10, PassosPorHora = 36000; public const int Versao = 1;
        // ---- identidade
        public long semente; public int numero = 1; public string nome = ""; public DateTime fundada;
        // ---- estado
        public long passo; public double fracDia; public Economia eco; public Mundo mundo; public Sorteio s; public float abertura = 0; public bool encerrada, retrospectiva;
        public float[] cheiro = new float[Mundo.L * Mundo.Prof]; public readonly List<Fonte> fontes = new List<Fonte>(); public float[] folhas = new float[14]; public float seca, chuva, chuvaAlvo, molhado, agua, aguaAlvo; public int chuvaResta, proximaChuva = 200000; public readonly List<Morta> mortas = new List<Morta>(); public Rainha rainha = new Rainha(); public Aranha aranha = new Aranha(); public readonly List<Alado> alados = new List<Alado>(); public int revoadaPasso = -1;
        public int obra = 0; public float credito; public float[] lixo = new float[2], doenca = new float[Economia.MaxJardins]; public float[] graos = new float[96 * 3]; public int proximoGrao; public readonly List<int> reparos = new List<int>(); public int desabadas; public float[] obstaculos = new float[0]; public bool semAranhaAgora;
        readonly List<int> frente = new List<int>(), fontesObra = new List<int>(); bool frenteSuja = true; readonly int[] conta = new int[32]; public int[] Contagem { get { return conta; } }
        public Action<Colonia, DateTime> aoFecharDia; public Action<Colonia> aoMarcar; int marcosVistos;

        public Colonia() { }
        public Colonia(long semente, int numero, string nome, DateTime agora)
        {
            this.semente = semente; this.numero = numero; this.nome = nome ?? ""; fundada = agora; eco = new Economia(semente); mundo = new Mundo(semente); s = new Sorteio(semente * 31 + 7); Sorteio g = new Sorteio(semente * 17 + 3); float xe = mundo.entrada;
            fontes.Add(new Fonte { tipo = 0, x = Math.Max(52, xe - 92 - g.F() * 34), z = 8 + g.F() * 4 }); fontes.Add(new Fonte { tipo = 1, x = 0, z = 9 + g.F() * 6 }); fontes.Add(new Fonte { tipo = 2, x = Mundo.L, z = 13 + g.F() * 5 }); for (int i = 0; i < folhas.Length; i++) folhas[i] = .75f + .25f * g.F();
            obstaculos = new[] { Math.Min(xe + 72 + g.F() * 24, 362), 19, 8, 410, 9, 1.6f, 462, 9, 1.6f }; rainha.x = xe + 200; rainha.y = 6; rainha.lugar = 1; rainha.altura = 70; rainha.asas = 1; rainha.dx = -1;
        }
        public Fase Fase { get { return abertura >= 0 ? Formigueiro.Fase.Fundacao : eco.FaseAtual; } }
        public double DiaAgora { get { return eco.dia + fracDia; } }
        public bool Viva(Obreira o) { return o.nasce <= DiaAgora; }
        public int Populacao { get { int n = 0; double d = DiaAgora; foreach (Obreira o in eco.gente) if (o.nasce <= d) n++; return n; } }
        /// <summary>Quanto o mato já tomou o lugar, de 0 a 1. Começa semanas depois da morte da rainha.</summary>
        public float Tomado { get { return encerrada ? 1 : eco.rainhaViva ? 0 : R.S(14, 84, (float)(DiaAgora - eco.diaMorteRainha)); } }
        public Escavacao ObraEmCurso { get { return obra < mundo.obras.Count && mundo.obras[obra].celulas.Count > 0 && (obra <= 1 || eco.obra != Obra.Nenhuma) ? mundo.obras[obra] : null; } }
        public float Nivel(int jardim) { return abertura >= 0 ? (jardim == 0 ? nivelAbertura : 0) : jardim < eco.jardins ? Math.Min(1, eco.fungo[jardim] / 100f) : 0; }
        public float nivelAbertura;

        // ==================================================================== passo
        public void Passo(DateTime agora, int ritmo, bool semAranha)
        {
            if (encerrada) return; passo++; semAranhaAgora = semAranha; agoraVisto = agora; ritmoVisto = ritmo; if (abertura >= 0) { Abertura(agora); return; } if (eco.Acabou) { encerrada = true; eco.Marcar("a colônia se apagou", agora); return; }
            fracDia += ritmo / (double)PassosPorHora; if (passo % 20 == 0) RecolherMortos(eco.bio + Math.Min(1, fracDia) * eco.avanco); if (fracDia >= 1) { fracDia -= 1; FecharDia(agora, semAranha); }
            if (passo % 100 == 0) eco.Hora(agora); Clima(agora); Obras(ritmo); Acontecimentos(ritmo); MoverRainha(ritmo); Array.Clear(conta, 0, conta.Length); double d = DiaAgora; List<Obreira> g = eco.gente; for (int i = 0; i < g.Count; i++) if (g[i].nasce <= d) conta[g[i].tarefa]++;
            for (int i = 0; i < g.Count; i++) { Obreira o = g[i]; if (o.nasce <= d) Viver(o); } if (passo % 10 == 0) for (int i = 0; i < cheiro.Length; i++) cheiro[i] *= .9972f;
            foreach (Fonte f in fontes) f.forca *= .99994f; for (int i = mortas.Count - 1; i >= 0; i--) if (++mortas[i].idade > 6000 && mortas[i].levadora == 0) mortas.RemoveAt(i);
            if (eco.marcos.Count != marcosVistos) { marcosVistos = eco.marcos.Count; if (aoMarcar != null) aoMarcar(this); }
        }
        void FecharDia(DateTime agora, bool semAranha)
        {
            TipoEvento antes = eco.evento; int inicio = eco.contaEventos; eco.Dia(agora, semAranha, false); frenteSuja = true; foreach (Obreira o in eco.recemNascidas) Colocar(o); if (eco.contaEventos != inicio) IniciarEvento(eco.evento); if (antes == TipoEvento.Aranha && eco.evento != antes && aranha.ativa) aranha.estado = 3;
            int A = eco.gente.Count; for (int i = 0; i < folhas.Length; i++) folhas[i] = Math.Min(1, folhas[i] + (seca > .3f ? .015f : .05f) * (1.2f - folhas[i])); if (eco.revoadaAviso >= 0) CriarAlados();
            for (int i = 0; i < doenca.Length; i++) doenca[i] = eco.evento == TipoEvento.Praga && eco.praga == i ? Math.Min(1, doenca[i] + .3f) : Math.Max(0, doenca[i] - .12f); for (int i = 0; i < 2; i++) if (i < eco.lixeiras) lixo[i] = Math.Min(1, lixo[i] + A * 1.6e-6f); if (!eco.rainhaViva && eco.dia - eco.diaMorteRainha > 4) rainha.corpo = false; if (aoFecharDia != null) aoFecharDia(this, agora);
        }
        void RecolherMortos(double bio) { List<Obreira> g = eco.gente; for (int i = g.Count - 1; i >= 0; i--) { Obreira o = g[i]; if (o.morre > bio || o.nasce > DiaAgora) continue; if (eco.rainhaViva && g.Count <= 12) { o.morre += 10; continue; } Morrer(o, true); } }
        void Morrer(Obreira o, bool deixaCorpo) { if (deixaCorpo && o.tarefa != (byte)Tarefa.Fora && mortas.Count < 60) mortas.Add(new Morta { lugar = o.lugar, x = o.x, y = o.y, tam = o.tam, casta = o.casta, giro = s.F() * 6.28f }); if (o.tarefa == (byte)Tarefa.LevarMorta || o.tarefa == (byte)Tarefa.BuscarMorta) SoltarMorta(o); eco.Remover(o); }
        void SoltarMorta(Obreira o) { foreach (Morta m in mortas) if (m.levadora == o.id) { m.levadora = 0; m.x = o.x; m.y = o.y; m.lugar = o.lugar; } }

        /// <summary>Uma recém-nascida aparece no jardim, perto das crias.</summary>
        void Colocar(Obreira o)
        {
            int k = s.Chance(.12) ? rainha.camara : Casa(o); o.alvo = (short)k; int c = NoVao(mundo.camaras[k].celulas); if (c < 0) c = NoVao(mundo.camaras[0].celulas); o.x = c % Mundo.L + .5f; o.y = c / Mundo.L + .5f; o.faixa = s.F() * 2 - 1; o.lugar = 0; o.cel = -1; o.tarefa = (byte)Tarefa.Repousar; o.espera = (short)(20 + s.N(80)); o.dx = s.Chance(.5) ? 1 : -1;
        }
        int NoVao(List<int> l) { for (int t = 0; t < 40; t++) { int c = l[s.N(l.Count)]; if (mundo.cel[c] == Mundo.Vao) return c; } foreach (int c in l) if (mundo.cel[c] == Mundo.Vao) return c; return -1; }
        /// <summary>O jardim com mais fungo por habitante atrai mais.</summary>
        int Casa(Obreira o) { if (eco.jardins == 1) return 0; float t = 0; for (int i = 0; i < eco.jardins; i++) t += 8 + eco.fungo[i]; float r = s.F() * t; for (int i = 0; i < eco.jardins; i++) { r -= 8 + eco.fungo[i]; if (r <= 0) return i; } return 0; }

        // ==================================================================== clima
        public void Chover(float forca, int passos) { chuvaAlvo = forca; chuvaResta = passos; }
        void Clima(DateTime agora)
        {
            if (chuvaResta > 0) { if (--chuvaResta == 0) { chuvaAlvo = 0; } } else if (--proximaChuva <= 0) { bool aguas = agora.Month >= 10 || agora.Month <= 4; proximaChuva = 60000 + s.N(180000) * (aguas ? 1 : 4); if (seca < .2f && !aranha.ativa && revoadaPasso < 0) Chover(s.Entre(.25f, .6f), 2400 + s.N(4800)); }
            chuva += (chuvaAlvo - chuva) * .004f; if (chuva < .002f && chuvaAlvo == 0) chuva = 0; molhado = chuva > .05f ? Math.Min(1, molhado + chuva * .0012f) : Math.Max(0, molhado - .000055f); aguaAlvo = chuvaResta > 0 && eco.evento == TipoEvento.Alagamento && chuvaAlvo > .8f ? 1 : 0; agua += (aguaAlvo - agua) * (aguaAlvo > agua ? .0009f : .0006f); if (agua < .004f && aguaAlvo == 0) agua = 0;
            float sa = eco.evento == TipoEvento.Seca ? 1 : 0; seca += (sa - seca) * .0004f; if (chuva > .2f && passo % 30 == 0) for (int i = 0; i < Mundo.L; i++) mundo.monte[i] *= 1 - .00012f * chuva;
        }

        // ==================================================================== obras
        public float TaxaPorHora { get { Escavacao e = ObraEmCurso; return e == null ? (reparos.Count > 0 ? 4 : 0) : obra <= 1 ? 15 : e.total / (e.camara >= 12 ? 11.5f : 22f); } }
        void Obras(int ritmo)
        {
            if (obra <= 1 && obra < mundo.obras.Count && mundo.obras[obra].celulas.Count == 0) { obra++; frenteSuja = true; }
            credito = Math.Min(8, credito + TaxaPorHora * ritmo / PassosPorHora); if (frenteSuja) RefazerFrente();
        }
        public int VagasObra { get { float t = TaxaPorHora * ritmoVisto; return t <= 0 ? 0 : Math.Min(60, 2 + (int)(t / 20)); } }
        int ritmoVisto = 1;
        /// <summary>As próximas células a cavar que já têm vizinha aberta, e o mapa que leva até elas.</summary>
        void RefazerFrente()
        {
            frenteSuja = false; frente.Clear(); fontesObra.Clear(); Escavacao e = ObraEmCurso; List<int> l = e != null ? e.celulas : reparos; l.RemoveAll(delegate(int c) { return mundo.cel[c] != Mundo.Terra; });
            for (int i = 0; i < l.Count && frente.Count < 18; i++) { int c = l[i], x = c % Mundo.L, y = c / Mundo.L; bool toca = false; if (mundo.Livre(x - 1, y)) { toca = true; fontesObra.Add(c - 1); } if (mundo.Livre(x + 1, y)) { toca = true; fontesObra.Add(c + 1); } if (mundo.Livre(x, y - 1)) { toca = true; fontesObra.Add(c - Mundo.L); } if (mundo.Livre(x, y + 1)) { toca = true; fontesObra.Add(c + Mundo.L); } if (toca) frente.Add(c); }
            if (fontesObra.Count > 0) mundo.ParaCelulas(fontesObra); if (l.Count == 0 && e != null && obra > 1) { obra++; eco.ObraPronta(agoraVisto); frenteSuja = true; }
        }
        DateTime agoraVisto;
        /// <summary>A formiga tira um grão da frente de escavação que alcança. Às vezes a parede cede um pouco além do previsto.</summary>
        bool Tirar(Obreira o)
        {
            int m = -1; float md = 9; foreach (int c in frente) { float dx = c % Mundo.L + .5f - o.x, dy = c / Mundo.L + .5f - o.y, d = dx * dx + dy * dy; if (d < md) { md = d; m = c; } } if (m < 0) return false;
            mundo.Abrir(m); credito -= 1; frenteSuja = true; o.dx = m % Mundo.L + .5f - o.x; o.dy = m / Mundo.L + .5f - o.y; if (ObraEmCurso != null && s.Chance(.055)) { int[] v = { m - 1, m + 1, m - Mundo.L, m + Mundo.L }; int q = v[s.N(4)]; if (mundo.cel[q] == Mundo.Terra && Folgada(q, m)) ObraEmCurso.celulas.Add(q); } return true;
        }
        bool Folgada(int q, int perto) { int x = q % Mundo.L, y = q / Mundo.L; if (y < Mundo.Sup + 6) return false; for (int dy = -3; dy <= 3; dy++) for (int dx = -3; dx <= 3; dx++) { int nx = x + dx, ny = y + dy; if (nx < 3 || nx >= Mundo.L - 3 || ny >= Mundo.A - 4) return false; if (mundo.cel[Mundo.I(nx, ny)] == Mundo.Vao && (Math.Abs(nx - perto % Mundo.L) > 3 || Math.Abs(ny - perto / Mundo.L) > 3)) return false; } return true; }
        /// <summary>Só um em cada dez grãos fica no montinho; o resto se espalha pelo terreiro.</summary>
        void Largar(float x, float z)
        {
            int k = proximoGrao++ % 96; graos[k * 3] = x; graos[k * 3 + 1] = z; graos[k * 3 + 2] = .5f + .5f * s.F(); if (!s.Chance(.1)) return; for (int i = -5; i <= 5; i++) { int c = (int)x + i; if (c < 1 || c >= Mundo.L - 1) continue; float d = Math.Abs(c - mundo.entrada), teto = 23 * (float)Math.Exp(-Math.Pow(Math.Max(0, d - 9) / 19, 2)) * R.S(1.5f, 7, d); float falta = 1 - mundo.monte[c] / Math.Max(.01f, teto); if (falta > 0) mundo.monte[c] += .16f * falta * (float)Math.Exp(-i * i / 7f); }
        }

        // ==================================================================== rainha
        void MoverRainha(int ritmo)
        {
            Rainha q = rainha; if (!eco.rainhaViva) return; if (q.pondo > 0) q.pondo--; if (!q.mudando && !eco.rainhaMudou && eco.jardins >= 6) { q.mudando = true; q.cel = -1; }
            if (q.mudando) { if (AndarAte(mundo.ParaCamara(mundo.real), ref q.x, ref q.y, ref q.ax, ref q.ay, ref q.cel, ref q.dx, ref q.dy, 0, .16f, 7)) { q.mudando = false; eco.rainhaMudou = true; q.camara = mundo.real; q.cel = -1; eco.Marcar("a rainha mudou de câmara", agoraVisto); } return; }
            if (q.espera > 0) { q.espera--; if (q.espera == 0) q.cel = -1; return; }
            Camara c = mundo.camaras[q.camara]; if (q.cel < 0) { for (int t = 0; t < 30; t++) { int k = NoVao(c.celulas), x = k % Mundo.L, y = k / Mundo.L; if (Math.Abs(x - c.cx) < c.rx * .55f && Math.Abs(y - c.cy) < c.ry * .5f && mundo.Livre(x - 2, y) && mundo.Livre(x + 2, y)) { q.cel = k; q.ax = x + .5f; q.ay = y + .5f; break; } } if (q.cel < 0) { q.espera = 200; return; } }
            float dx = q.ax - q.x, dy = q.ay - q.y, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < .3f) { q.espera = 300 + s.N(900); if (eco.postura > 0 && s.Chance(.75)) { q.pondo = 90; q.postos++; } return; } q.dx += (dx / d - q.dx) * .05f; q.dy += (dy / d - q.dy) * .05f; q.x += dx / d * .055f; q.y += dy / d * .055f;
        }
        /// <summary>Desce um mapa de distância. Devolve verdadeiro ao chegar.</summary>
        bool AndarAte(Mapa m, ref float x, ref float y, ref float ax, ref float ay, ref int cel, ref float dirx, ref float diry, float faixa, float v, int quem)
        {
            int c = Mundo.I(Math.Max(0, Math.Min(Mundo.L - 1, (int)x)), Math.Max(Mundo.Sup, Math.Min(Mundo.A - 1, (int)y))); if (m.d[c] == 0) return true; if (m.d[c] == Mapa.Longe) { int p = Perto(x, y, m); if (p >= 0) { x = p % Mundo.L + .5f; y = p / Mundo.L + .5f; cel = -1; resgates++; } return false; }
            float dx = ax - x, dy = ay - y; if (cel >= 0 && mundo.cel[cel] != Mundo.Vao) cel = -1; if (cel < 0 || dx * dx + dy * dy < v * v * 1.3f) { cel = m.Proxima(mundo, c, quem); if (cel == c) { cel = -1; return false; } ax = cel % Mundo.L + .5f + faixa * .32f; ay = cel / Mundo.L + .5f + ((quem & 7) - 3.5f) * .08f; dx = ax - x; dy = ay - y; }
            float d = (float)Math.Sqrt(dx * dx + dy * dy); if (d > 1e-4f) { float k = Math.Min(1, v / d); x += dx * k; y += dy * k; dirx += (dx / d - dirx) * .22f; diry += (dy / d - diry) * .22f; } return false;
        }
        public int resgates;
        int Perto(float x, float y, Mapa m) { for (int r = 0; r < 24; r++) { int mel = -1; float md = 1e9f; for (int dy = -r; dy <= r; dy++) for (int dx = -r; dx <= r; dx++) { if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r) continue; int nx = (int)x + dx, ny = (int)y + dy; if (!mundo.Livre(nx, ny) || m != null && m.d[Mundo.I(nx, ny)] == Mapa.Longe) continue; float d = dx * dx + dy * dy; if (d < md) { md = d; mel = Mundo.I(nx, ny); } } if (mel >= 0) return mel; } return -1; }

        public void Passar(Fita f)
        {
            f.V(ref semente); f.V(ref numero); f.V(ref nome); f.V(ref fundada); f.V(ref passo); f.V(ref fracDia); if (f.lendo) { eco = new Economia(0); mundo = new Mundo(); s = new Sorteio(0); } eco.Passar(f); mundo.Passar(f); s.Passar(f); f.V(ref abertura); f.V(ref encerrada); f.V(ref retrospectiva);
            f.V(ref cheiro); f.Lista(fontes, delegate(Fonte x) { x.Passar(f); }); f.V(ref folhas); f.V(ref seca); f.V(ref chuva); f.V(ref chuvaAlvo); f.V(ref molhado); f.V(ref agua); f.V(ref aguaAlvo); f.V(ref chuvaResta); f.V(ref proximaChuva); f.Lista(mortas, delegate(Morta x) { x.Passar(f); }); rainha.Passar(f); aranha.Passar(f); f.Lista(alados, delegate(Alado x) { x.Passar(f); }); f.V(ref revoadaPasso);
            f.V(ref obra); f.V(ref credito); f.V(ref lixo); f.V(ref doenca); f.V(ref graos); f.V(ref proximoGrao); f.V(reparos); f.V(ref desabadas); f.V(ref obstaculos); f.V(ref nivelAbertura); f.V(ref resgates); f.V(ref passoAbertura); f.V(ref ritmoVisto); f.V(ref agoraVisto); f.V(ref vagasTrilha); f.V(ref vagasEm); if (f.lendo) marcosVistos = eco.marcos.Count;
        }
    }
}

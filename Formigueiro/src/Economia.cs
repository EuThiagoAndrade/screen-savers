// A economia da colônia, um passo por dia dela (Anexo A do briefing): comida, fungo, postura, crias, idade, obras, eventos e revoada.
// Não sabe de tela, de Windows nem de formiga andando. Recebe data e hora de fora.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    enum Casta : byte { Nanitica, Jardineira, Cortadeira, Escavadora, Soldado }
    enum TipoEvento : byte { Nenhum, Aranha, Alagamento, Seca, FolhaGigante, Praga, Forideos }
    enum Fase : byte { Fundacao, Crescimento, Maturidade, Revoada, Declinio, SemRainha, Fim }
    enum Jardim : byte { Vigoroso, Estavel, Sofrendo }
    enum Obra : byte { Nenhuma, Jardim, Lixeira }

    sealed class Marco { public int dia; public string texto; public DateTime quando; }

    sealed class Economia
    {
        public const int MaxJardins = 12, MaxLixeiras = 2, MaxOperarias = 4000;
        public const float DiasJardim = 24, DiasLixeira = 13;

        // ---- estado
        public readonly List<Obreira> gente = new List<Obreira>(); public int proximoId = 1, dia; public double bio; public float avanco = 1;
        public float[] fungo = new float[MaxJardins]; public int jardins = 1, lixeiras; public int[] ovos = new int[7], larvas = new int[16], pupas = new int[12]; public float restoOvos, reserva = 10, postura;
        public bool rainhaViva = true, rainhaMudou; public int diaMorteRainha, picoPop = 12, mortesTotais, nascimentosTotais; public Obra obra; public float obraResta;
        public TipoEvento evento; public int eventoInicio, eventoFim, ultimoEvento, praga = -1, contaEventos; public float forca;
        public int revoadaAviso = -1, ultimaRevoada = -1, revoadas; public bool revoadaAgora; public Jardim jardim = Jardim.Estavel; public bool madura;
        public readonly List<Marco> marcos = new List<Marco>(); public readonly Sorteio s; public readonly List<Obreira> recemNascidas = new List<Obreira>();

        public Economia(long semente) { s = new Sorteio(semente); fungo[0] = 40; }
        /// <summary>O ninho acabou de se abrir: doze naníticas e o primeiro punhado de fungo.</summary>
        public void Abrir(DateTime agora) { diaMorteRainha = 7 * 232 + s.N(7 * 16 + 1); for (int i = 0; i < 12; i++) Nascer(Casta.Nanitica); Marcar("o ninho se abriu", agora); }

        // ---- leituras
        public float F { get { float t = 0; for (int i = 0; i < jardins; i++) t += fungo[i]; return t; } }
        public int Soma(int[] v) { int t = 0; foreach (int x in v) t += x; return t; }
        public int Crias { get { return Soma(ovos) + Soma(larvas) + Soma(pupas); } }
        public int Semana { get { return dia / 7 + 1; } }
        public Fase FaseAtual
        {
            get
            {
                if (!rainhaViva) return Acabou ? Fase.Fim : Fase.SemRainha; if (revoadaAviso >= 0) return Fase.Revoada; if (dia >= 200 * 7) return Fase.Declinio;
                return madura ? Fase.Maturidade : gente.Count >= 40 || jaTeveMedias ? Fase.Crescimento : Fase.Fundacao;
            }
        }
        public bool jaTeveMedias, jaTeveSoldados, jaTeveFolha;
        public bool Acabou { get { return !rainhaViva && (gente.Count < 5 || dia - diaMorteRainha >= 84); } }
        public void Marcar(string t, DateTime q) { marcos.Add(new Marco { dia = dia, texto = t, quando = q }); }

        // ---- nascimento e morte
        Obreira Nascer(Casta c)
        {
            Obreira o = new Obreira { id = proximoId++, casta = c, nasce = dia + s.D(), morre = bio + 90 + s.D() * 60 }; float v = s.F();
            o.tam = c == Casta.Nanitica ? 2.6f + .8f * v : c == Casta.Jardineira ? 2.1f + 1.1f * v : c == Casta.Soldado ? 11.2f + 1.8f * v : 6.2f + 2.6f * v; o.semente = s.N(1 << 20); gente.Add(o); recemNascidas.Add(o); nascimentosTotais++; return o;
        }
        /// <summary>A casta que mais falta para chegar às proporções da espécie.</summary>
        Casta Escolher(int[] tem, int total)
        {
            if (!jaTeveMedias && total < 40) return Casta.Nanitica; float[] quer = { 0, .45f, .35f, .15f, .05f }; if (total < 300 && !jaTeveSoldados) { quer[4] = 0; quer[2] = .40f; }
            int m = 1; float falta = -9; for (int i = 1; i < 5; i++) { if (quer[i] <= 0) continue; float x = quer[i] * (total + 1) - tem[i] - (i == 1 ? tem[0] : 0); x /= quer[i]; if (x > falta) { falta = x; m = i; } } return (Casta)m;
        }
        public int[] PorCasta() { int[] t = new int[5]; foreach (Obreira o in gente) t[(int)o.casta]++; return t; }
        /// <summary>Tira operárias por acidente. Enquanto houver rainha, nunca deixa menos de 12.</summary>
        public int Podar(int quantas) { return Math.Max(0, Math.Min(quantas, gente.Count - (rainhaViva ? 12 : 0))); }
        public void Remover(Obreira o) { if (gente.Remove(o)) { o.morta = true; mortesTotais++; } }

        // ---- um dia
        /// <summary>Fecha o dia que passou e abre o próximo. As mortes por idade já vencidas são recolhidas aqui, se ninguém as recolheu antes.</summary>
        public void Dia(DateTime agora, bool semAranha, bool obraPeloTempo)
        {
            dia++; bio += avanco; recemNascidas.Clear(); Recolher(bio);
            // ---- crias avançam um dia
            int novas = pupas[11]; for (int i = 11; i > 0; i--) pupas[i] = pupas[i - 1]; pupas[0] = larvas[15]; for (int i = 15; i > 0; i--) larvas[i] = larvas[i - 1]; larvas[0] = ovos[6]; for (int i = 6; i > 0; i--) ovos[i] = ovos[i - 1]; ovos[0] = 0;
            int[] tem = PorCasta(); for (int i = 0; i < novas && gente.Count < MaxOperarias; i++) { Casta c = Escolher(tem, gente.Count); tem[(int)c]++; Nascer(c); if (c != Casta.Nanitica && !jaTeveMedias) { jaTeveMedias = true; Marcar("nasceram as operárias médias", agora); } if (c == Casta.Soldado && !jaTeveSoldados) { jaTeveSoldados = true; Marcar("primeiros soldados nasceram", agora); } }
            int A = gente.Count, L = Soma(larvas); picoPop = Math.Max(picoPop, A);
            // ---- comida
            float coleta = 1, fator = 1; if (evento == TipoEvento.Aranha) coleta = .5f; else if (evento == TipoEvento.Seca) { coleta = .6f; fator = .45f; } else if (evento == TipoEvento.FolhaGigante) fator = 1.4f; else if (evento == TipoEvento.Forideos) coleta = .75f;
            float N = .01f * A + .02f * L, oferta = 95 * Estacao(agora) * fator, H = Math.Min(A * .35f * .12f * coleta, oferta), f0 = F, cap = 100f * jardins, perda = rainhaViva ? .005f : .030f;
            float cresce = .5f * H * (1 - f0 / cap), gasta = perda * f0 + N; Repartir(cresce, gasta); float f1 = F; reserva = N > 0 ? f1 / N : 99;
            float fart = Math.Max(0, Math.Min(1, (reserva - 2) / 8)), vigor = dia <= 1400 ? 1 : Math.Max(.15f, 1 - .85f * (dia - 1400) / 280f);
            postura = rainhaViva ? Math.Min(34 * vigor, 1 + .045f * A) * fart : 0; restoOvos += postura; ovos[0] = (int)restoOvos; restoOvos -= ovos[0]; avanco = (rainhaViva ? 1 : 3) + (f1 <= 0 ? 1 : 0);
            // jardim da plaquinha, com margem para não alternar a toda hora
            if (reserva >= 6.6f) jardim = Jardim.Vigoroso; else if (reserva < 2.6f) jardim = Jardim.Sofrendo; else if (reserva < 5.6f && jardim == Jardim.Vigoroso) jardim = Jardim.Estavel; else if (reserva >= 3.4f && jardim == Jardim.Sofrendo) jardim = Jardim.Estavel;
            if (!madura && A >= 2000) { madura = true; Marcar("a colônia amadureceu", agora); }
            // ---- obras: uma por vez, quando a população pede
            if (obra != Obra.Nenhuma && obraPeloTempo) { obraResta -= 1; if (obraResta <= 0) ObraPronta(agora); }
            if (obra == Obra.Nenhuma && rainhaViva && dia >= 21) { Obra q = Pedida(A); if (q != Obra.Nenhuma) { obra = q; obraResta = q == Obra.Jardim ? DiasJardim : DiasLixeira; if (q == Obra.Jardim && jardins == 1) Marcar("começou a obra da segunda câmara", agora); } }
            // ---- eventos
            if (evento != TipoEvento.Nenhum && dia >= eventoFim) { if (evento == TipoEvento.Praga) praga = -1; evento = TipoEvento.Nenhum; }
            if (evento == TipoEvento.Praga && praga >= 0) fungo[praga] *= .80f;
            if (evento == TipoEvento.Nenhum && rainhaViva && dia >= 42 && dia - ultimoEvento >= 21 && revoadaAviso < 0 && s.Chance(1 / 42.0)) Sortear(agora, semAranha);
            // ---- revoada
            if (revoadaAviso < 0 && rainhaViva && madura && dia >= 420 && dia < 1400 && reserva > 8 && evento == TipoEvento.Nenhum)
            {
                int desde = ultimaRevoada < 0 ? 9999 : dia - ultimaRevoada; bool epoca = agora.Month >= 9, garantia = ultimaRevoada < 0 ? dia >= 770 : desde >= 350;
                if (desde >= 315 && (epoca || garantia)) { revoadaAviso = dia; Marcar("os alados apareceram", agora); }
            }
            Hora(agora);
            if (rainhaViva && dia >= diaMorteRainha) { rainhaViva = false; diaMorteRainha = dia; revoadaAviso = -1; obra = Obra.Nenhuma; Marcar("a rainha morreu", agora); }
        }
        /// <summary>A revoada espera uma tarde; depois de 14 dias de espera, sai em qualquer horário.</summary>
        public void Hora(DateTime agora) { if (revoadaAviso < 0 || dia < revoadaAviso + 14 || revoadaAgora) return; if (agora.Hour >= 12 && agora.Hour < 18 || dia >= revoadaAviso + 28) { revoadaAgora = true; ultimaRevoada = dia; revoadas++; Marcar(revoadas == 1 ? "a primeira revoada" : "outra revoada", agora); revoadaAviso = -1; } }
        public static float Estacao(DateTime d) { return 1 + .15f * (float)Math.Cos(2 * Math.PI * (d.DayOfYear - 15) / 365.0); }
        public void Recolher(double ate) { for (int i = gente.Count - 1; i >= 0; i--) { Obreira o = gente[i]; if (o.morre > ate) continue; if (rainhaViva && gente.Count <= 12) { o.morre += 10; continue; } o.morta = true; mortesTotais++; gente.RemoveAt(i); } }
        Obra Pedida(int A)
        {
            if (lixeiras < 1 && jardins >= 3 || lixeiras < 2 && jardins >= 8) return Obra.Lixeira;
            return jardins < MaxJardins && A >= 80 + 200 * (jardins - 1) ? Obra.Jardim : Obra.Nenhuma;
        }
        public void ObraPronta(DateTime agora)
        {
            if (obra == Obra.Jardim) { jardins++; float ceder = 0; for (int i = 0; i < jardins - 1; i++) { float c = fungo[i] * .04f; fungo[i] -= c; ceder += c; } fungo[jardins - 1] = ceder; Marcar(jardins == 2 ? "segunda câmara pronta" : jardins == MaxJardins ? "o ninho está completo" : "câmara nova, a " + Ordinal(jardins), agora); }
            else if (obra == Obra.Lixeira) { lixeiras++; Marcar(lixeiras == 1 ? "primeira lixeira pronta" : "segunda lixeira pronta", agora); }
            obra = Obra.Nenhuma; obraResta = 0;
        }
        public static string Ordinal(int n) { string[] o = { "", "1ª", "2ª", "3ª", "4ª", "5ª", "6ª", "7ª", "8ª", "9ª", "10ª", "11ª", "12ª" }; return o[Math.Min(n, 12)]; }
        /// <summary>Folha nova vai mais para onde há espaço; o consumo sai de todos por igual. O total segue a fórmula do anexo.</summary>
        void Repartir(float cresce, float gasta)
        {
            float espaco = 0, tot = F; for (int i = 0; i < jardins; i++) espaco += Math.Max(.001f, 100 - fungo[i]); float antes = tot; for (int i = 0; i < jardins; i++) { float e = Math.Max(.001f, 100 - fungo[i]); fungo[i] += cresce * e / espaco; }
            tot = F; float alvo = Math.Max(0, antes + cresce - gasta), k = tot > 0 ? alvo / tot : 0; for (int i = 0; i < jardins; i++) fungo[i] *= k;
        }

        // ---- eventos
        void Sortear(DateTime agora, bool semAranha)
        {
            List<TipoEvento> p = new List<TipoEvento>(); int m = agora.Month; if (!semAranha) p.Add(TipoEvento.Aranha); p.Add(m >= 5 && m <= 9 ? TipoEvento.Seca : TipoEvento.Alagamento); p.Add(TipoEvento.FolhaGigante); if (jardins >= 2) p.Add(TipoEvento.Praga); if (jaTeveMedias) p.Add(TipoEvento.Forideos);
            Comecar(p[s.N(p.Count)], agora);
        }
        /// <summary>Quantas operárias o evento ainda vai levar; quem desenha o evento escolhe quais.</summary>
        public int vitimas;
        public void Comecar(TipoEvento t, DateTime agora)
        {
            evento = t; eventoInicio = ultimoEvento = dia; contaEventos++; forca = s.F(); vitimas = 0;
            if (t == TipoEvento.Aranha) { eventoFim = dia + 3; vitimas = Podar(Math.Min(60, (int)(gente.Count * (.02f + .03f * forca)))); Marcar("uma aranha rondou a trilha", agora); }
            else if (t == TipoEvento.Seca) { eventoFim = dia + 10; Marcar("a seca apertou", agora); }
            else if (t == TipoEvento.FolhaGigante) { eventoFim = dia + 5; Marcar("caiu uma folha gigante", agora); }
            else if (t == TipoEvento.Forideos) { eventoFim = dia + 4; vitimas = Podar(Math.Min(30, (int)(gente.Count * (.005f + .010f * forca)))); Marcar("moscas atacaram as carregadeiras", agora); }
            else if (t == TipoEvento.Praga) { eventoFim = dia + 4; praga = 0; for (int i = 1; i < jardins; i++) if (fungo[i] > fungo[praga]) praga = i; if (jardins > 1 && s.Chance(.6)) praga = s.N(jardins); Marcar("praga em um jardim de fungo", agora); }
            else if (t == TipoEvento.Alagamento)
            {
                eventoFim = dia + 1; for (int i = 0; i < jardins; i++) fungo[i] *= .85f; Reduzir(ovos); Reduzir(larvas); Reduzir(pupas); Marcar("a chuva alagou os túneis altos", agora);
            }
        }
        void Reduzir(int[] v) { for (int i = 0; i < v.Length; i++) { int perde = 0; for (int k = 0; k < v[i]; k++) if (s.Chance(.25)) perde++; v[i] -= perde; } }

        public void Passar(Fita f)
        {
            f.V(ref proximoId); f.V(ref dia); f.V(ref bio); f.V(ref avanco); f.V(ref fungo); f.V(ref jardins); f.V(ref lixeiras); f.V(ref ovos); f.V(ref larvas); f.V(ref pupas); f.V(ref restoOvos); f.V(ref reserva); f.V(ref postura); f.V(ref rainhaViva); f.V(ref rainhaMudou); f.V(ref diaMorteRainha); f.V(ref picoPop); f.V(ref mortesTotais); f.V(ref nascimentosTotais);
            byte b = (byte)obra; f.V(ref b); obra = (Obra)b; f.V(ref obraResta); b = (byte)evento; f.V(ref b); evento = (TipoEvento)b; f.V(ref eventoInicio); f.V(ref eventoFim); f.V(ref ultimoEvento); f.V(ref praga); f.V(ref contaEventos); f.V(ref forca); f.V(ref vitimas); f.V(ref revoadaAviso); f.V(ref ultimaRevoada); f.V(ref revoadas); f.V(ref revoadaAgora);
            b = (byte)jardim; f.V(ref b); jardim = (Jardim)b; f.V(ref madura); f.V(ref jaTeveMedias); f.V(ref jaTeveSoldados); f.V(ref jaTeveFolha); s.Passar(f); f.Lista(marcos, delegate(Marco m) { f.V(ref m.dia); f.V(ref m.texto); f.V(ref m.quando); }); f.Lista(gente, delegate(Obreira o) { o.Passar(f); });
        }
    }

    /// <summary>Uma operária: a vida, que a economia conta, e o corpo, que anda pelo mundo. Existe uma para cada formiga da colônia.</summary>
    sealed class Obreira
    {
        // vida
        public int id, semente; public Casta casta; public float tam; public double nasce, morre; public bool morta;
        // corpo: posição em células. No subsolo (x, y) da grade; na superfície x e a distância do corte em z
        public byte lugar, tarefa, carga, folha; public float x, y, ax, ay, dx, dy, faixa; public short alvo, espera; public int extra; public float melhor; public short parada; public int cel = -1;
        public void Passar(Fita f)
        {
            f.V(ref id); f.V(ref semente); byte c = (byte)casta; f.V(ref c); casta = (Casta)c; f.V(ref tam); f.V(ref nasce); f.V(ref morre); f.V(ref lugar); f.V(ref tarefa); f.V(ref carga); f.V(ref folha); f.V(ref x); f.V(ref y); f.V(ref ax); f.V(ref ay); f.V(ref dx); f.V(ref dy); f.V(ref faixa);
            f.V(ref alvo); f.V(ref espera); f.V(ref extra); f.V(ref melhor); f.V(ref parada); f.V(ref cel);
        }
    }
}

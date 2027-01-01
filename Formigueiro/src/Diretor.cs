// A câmera de documentário: escolhe o assunto, o enquadramento e o movimento. Só lê a colônia e tem sorteio próprio, para nunca mudar a história.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    enum Classe { Aberto, Medio, Macro }
    enum Assunto { Geral, Trilha, Entrada, Planta, Carregadeira, Soldado, Jardim, Crias, Rainha, Obra, Escavadora, Galeria, Lixeira, Poco, Aranha, Gigante, Moscas, Praga, Agua, Revoada, Fundacao }

    /// <summary>Uma tomada: de um enquadramento a outro, parada ou atrás de alguém.</summary>
    sealed class Tomada
    {
        public Assunto assunto; public Classe classe; public Plano a, b; public double dur, muda = 1, leva = 8; public int segue; public float fase; public int passoFim;
        /// <summary>Quem a câmera acompanha: uma operária pelo número, -1 a rainha, -2 a aranha, menor que -999 um alado, 0 ninguém.</summary>
        public const int ARainha = -1, AAranha = -2;
    }

    sealed class Diretor
    {
        readonly Colonia c; readonly Sorteio s; readonly Func<float, float, float> altura; readonly Func<Plano, bool, bool> preparar; readonly Func<Obreira, V3?> noPe; readonly Enquadre enquadre; readonly bool reduzir, soDeLonge, plaquinha; float asp = 16 / 9f;
        public Tomada atual, prox; public double tempo, total, semPlaca; public readonly double[] gasto = new double[3]; public Plano ultimo; public float antigo; readonly List<Assunto> passados = new List<Assunto>(); public Action<Tomada> anotar; double vigia, vazio; bool viajando, pronto; double viagem, durViagem; Plano de; int quadros; public int vazias; public bool Viajando { get { return viajando; } }
        V3 pos, vel, guia; bool temPos; double perdeu; int seguindo;

        /// <summary>preparar encomenda o terreno de um plano e diz se já está pronto. noPe diz onde está quem subiu na plantinha.</summary>
        public Diretor(Colonia c, Func<float, float, float> altura, Func<Plano, bool, bool> preparar, Func<Obreira, V3?> noPe, Preferencias p, bool reduzir, long semente)
        {
            this.c = c; this.altura = altura; this.preparar = preparar; this.noPe = noPe; enquadre = p.enquadre; this.reduzir = reduzir; soDeLonge = p.aranha == OpAranha.SoDeLonge; plaquinha = p.plaquinha; s = new Sorteio(semente);
        }

        // ==================================================================== enquadrar
        /// <summary>O enquadramento padrão para cada distância. No corte, x e y são o centro; na superfície, x e z são o lugar no chão.</summary>
        public static Plano Enquadrar(bool corte, float zoom, float x, float y, float z)
        {
            Plano q = new Plano { corte = corte, zoom = zoom }; if (corte) { q.meio = .194f; q.incl = R.L(.085f, R.L(.16f, .30f, R.S(2, 9, zoom)), R.S(1.2f, 3, zoom)); q.giro = -.10f * R.S(1.2f, 3, zoom); q.alvo = new V3(x, y, z); q.abertura = .045f * R.S(1.5f, 9, zoom); }
            else { q.meio = .36f; q.incl = R.L(.12f, .16f, R.S(5, 9, zoom)); q.giro = -.20f; q.alvo = new V3(x, y + Acima(zoom), z); q.abertura = .024f; } return q;
        }
        /// <summary>Quantos milímetros acima do chão a câmera mira, para a formiga ficar no terço de baixo e a folha caber.</summary>
        static float Acima(float zoom) { return zoom < 9 ? R.L(24, 9.4f, R.S(3.5f, 9, zoom)) : R.L(9.4f, 6.2f, R.S(9, 16, zoom)); }
        Plano Corte(float zoom, float cx, float cy) { return Enquadrar(true, zoom, Terreno.MmX(cx), Terreno.MmY(cy), -3); }
        Plano Chao(float zoom, float cx, float cz) { float x = Terreno.MmX(cx), z = Terreno.MmZ(cz); return Enquadrar(false, zoom, x, altura(x, z), z); }
        bool EmPe { get { return asp < 1.15f; } }
        /// <summary>O ninho inteiro. Em tela larga sobra paisagem; em tela em pé, a altura inteira, e a câmera passeia de lado.</summary>
        public static Plano Largo(float asp, float lado) { bool empe = asp < 1.15f; float z = empe ? 1 : Math.Max(.80f, Math.Min(.975f, 270 * asp / 486)), sobra = empe ? Math.Max(0, 478 - 270 * asp) : Math.Max(0, 486 - 270 / z * asp); Plano q = Enquadrar(true, z, sobra * lado, -130, -3); q.incl = .085f; q.giro = 0; q.abertura = 0; return q; }
        public static float Suave(double u) { u = Math.Max(0, Math.Min(1, u)); return (float)(u * u * u * (u * (u * 6 - 15) + 10)); }
        static Plano Mistura(Plano a, Plano b, float u)
        {
            Plano q = b; double r = Math.Log(b.zoom / a.zoom); q.zoom = a.zoom * (float)Math.Exp(r * u); float w = Math.Abs(r) < .08 ? u : (float)((1 / (double)a.zoom - 1 / (double)q.zoom) / (1 / (double)a.zoom - 1 / (double)b.zoom)); q.alvo = V3.Mix(a.alvo, b.alvo, w); q.incl = R.L(a.incl, b.incl, u); q.giro = R.L(a.giro, b.giro, u); q.meio = R.L(a.meio, b.meio, u); q.foco = R.L(a.foco, b.foco, u); q.abertura = R.L(a.abertura, b.abertura, u); return q;
        }

        // ==================================================================== quem está onde
        V3 Lugar(Obreira o) { if (o.lugar == 1) { V3? p = noPe == null ? null : noPe(o); if (p.HasValue) return p.Value; float x = Terreno.MmX(o.x), z = Terreno.MmZ(o.y); return new V3(x, altura(x, z), z); } return new V3(Terreno.MmX(o.x), Terreno.MmY(o.y), -3); }
        /// <summary>Onde está quem a câmera acompanha, ou nada se saiu de cena.</summary>
        V3? Alvo(Tomada t)
        {
            if (t.segue == Tomada.ARainha) { Rainha r = c.rainha; if ((r.lugar == 0) != t.a.corte) return null; if (r.lugar == 0) return new V3(Terreno.MmX(r.x), Terreno.MmY(r.y), -3); float x = Terreno.MmX(r.x), z = Terreno.MmZ(r.y); return new V3(x, altura(x, z) + r.altura, z); }
            if (t.segue == Tomada.AAranha) { Aranha a = c.aranha; if (!a.ativa) return null; float x = Terreno.MmX(a.x), z = Terreno.MmZ(a.z); return new V3(x, altura(x, z), z); }
            if (t.segue < -999) { foreach (Alado a in c.alados) if (-1000 - a.semente == t.segue) { if ((a.lugar == 0) != t.a.corte) return null; float x = Terreno.MmX(a.x), z = Terreno.MmZ(a.y); return a.lugar == 0 ? new V3(x, Terreno.MmY(a.y), -3) : new V3(x, altura(x, z) + a.altura, z); } return null; }
            foreach (Obreira o in c.eco.gente) if (o.id == t.segue) { if ((o.lugar == 0) != t.a.corte || o.tarefa == (byte)Tarefa.Fora || NaBoca(o)) return null; return Lugar(o); } return null;
        }
        /// <summary>Quem já desce pelo buraco da entrada: a câmera de fora não vai atrás, senão filma o escuro de dentro.</summary>
        bool NaBoca(Obreira o) { if (o.lugar != 1) return false; float x = Terreno.MmX(o.x) - Terreno.MmX(c.mundo.entrada + .5f), z = Terreno.MmZ(o.y) + 6; return x * x + z * z < 100; }
        /// <summary>Quantas formigas aparecem em um enquadramento.</summary>
        public int Contar(Plano q)
        {
            float hh = 270 / q.zoom, hw = hh * asp; int n = 0; double d = c.DiaAgora; if (q.corte)
            {
                float x0 = q.alvo.x - hw * .92f, x1 = q.alvo.x + hw * .92f, y0 = q.alvo.y - hh * .92f, y1 = q.alvo.y + hh * .92f; foreach (Obreira o in c.eco.gente) { if (o.nasce > d) continue; float x = Terreno.MmX(o.x), y = o.lugar == 1 ? 1 : Terreno.MmY(o.y); if (x > x0 && x < x1 && y > y0 && y < y1 && o.tarefa != (byte)Tarefa.Fora) n++; }
                if (c.rainha.corpo) { float x = Terreno.MmX(c.rainha.x), y = c.rainha.lugar == 1 ? 1 : Terreno.MmY(c.rainha.y); if (x > x0 && x < x1 && y > y0 && y < y1) n++; } return n;
            }
            hw *= 1.0f; foreach (Obreira o in c.eco.gente) { if (o.lugar != 1 || o.nasce > d || o.tarefa == (byte)Tarefa.Fora) continue; if (Math.Abs(Terreno.MmX(o.x) - q.alvo.x) < hw && Math.Abs(Terreno.MmZ(o.y) - q.alvo.z) < 12 + hh) n++; }
            if (c.rainha.lugar == 1 && Math.Abs(Terreno.MmX(c.rainha.x) - q.alvo.x) < hw) n++; foreach (Alado a in c.alados) if (a.lugar == 1 && Math.Abs(Terreno.MmX(a.x) - q.alvo.x) < hw) n++; if (c.aranha.ativa && Math.Abs(Terreno.MmX(c.aranha.x) - q.alvo.x) < hw) n++; return n;
        }
        bool Proibido(Plano q) { return soDeLonge && c.aranha.ativa && q.zoom > 2.6f && (!q.corte || q.alvo.y + 270 / q.zoom > -6); }

        // ==================================================================== escolher
        static readonly double[][] Metas = { new[] { .25, .45, .30 }, new[] { .10, .45, .45 } };
        /// <summary>Quantos segundos ainda cabem antes de a plaquinha precisar voltar: ela aparece ao menos a cada cinco minutos.</summary>
        double Resto { get { return plaquinha && atual != null && atual.classe != Classe.Aberto ? 268 - semPlaca : 999; } }
        Classe Proxima()
        {
            double[] m = Metas[enquadre == Enquadre.MaisPerto ? 1 : 0]; double t = 60; foreach (double g in gasto) t += g; if (Resto < 36) return Classe.Aberto; int k = 1; double melhor = -1e9; for (int i = 0; i < 3; i++) { double f = m[i] * t - gasto[i] + 14 * s.D(); if (atual != null && (int)atual.classe == i) f -= i == 0 ? 1e6 : 25; if (f > melhor) { melhor = f; k = i; } } if (k == 1 && Resto < 64) k = atual.classe == Classe.Macro ? 0 : 2; return (Classe)k;
        }
        double Dur(Classe k) { return k == Classe.Aberto ? enquadre == Enquadre.MaisPerto ? s.Entre(26, 32) : s.Entre(40, 60) : k == Classe.Medio ? s.Entre(60, 110) : s.Entre(32, 60); }
        void Peso(List<KeyValuePair<Assunto, double>> l, Assunto a, double p) { int i = passados.LastIndexOf(a); if (i >= 0) { int ha = passados.Count - i; if (ha <= 2) return; if (ha <= 4) p *= .35; } if (p > 0) l.Add(new KeyValuePair<Assunto, double>(a, p)); }
        Tomada Escolher()
        {
            if (c.abertura >= 0) return Fundar(atual == null ? c.passoAbertura : Math.Max(c.passoAbertura, atual.passoFim)); if (enquadre == Enquadre.AbertoFixo) return Geral(); if (c.encerrada || c.vitrine) return Vazio(); Classe quer = Proxima(); for (int volta = 0; volta < 3; volta++)
            {
                Classe k = volta == 0 ? quer : quer == Classe.Aberto ? (volta == 1 ? Classe.Medio : Classe.Macro) : volta == 1 ? (quer == Classe.Medio ? Classe.Macro : Classe.Medio) : Classe.Aberto; if (k == Classe.Aberto) { Tomada g = Longe(); if (g != null) return g; continue; }
                List<KeyValuePair<Assunto, double>> l = new List<KeyValuePair<Assunto, double>>(); TipoEvento ev = c.eco.evento; bool medio = k == Classe.Medio; double fora = c.chuva > .3f ? .6 : 1;
                Peso(l, Assunto.Jardim, medio ? 1.3 : 0); Peso(l, Assunto.Crias, medio ? 0 : 1.5); Peso(l, Assunto.Rainha, medio ? .9 : 1.2); Peso(l, Assunto.Trilha, (medio ? 1.3 : .9) * fora); Peso(l, Assunto.Entrada, medio ? .9 : 0); Peso(l, Assunto.Soldado, medio ? 0 : 1); Peso(l, Assunto.Planta, (medio ? .8 : 1) * fora); Peso(l, Assunto.Carregadeira, medio ? 0 : 1.9 * fora); Peso(l, Assunto.Obra, medio ? 1.3 : 0); Peso(l, Assunto.Escavadora, medio ? 0 : 1.3); Peso(l, Assunto.Galeria, medio ? .5 : .8); Peso(l, Assunto.Lixeira, medio ? .5 : 0); Peso(l, Assunto.Poco, medio ? .9 : 0);
                if (c.aranha.ativa && !soDeLonge) Peso(l, Assunto.Aranha, 5); if (ev == TipoEvento.FolhaGigante) Peso(l, Assunto.Gigante, 3); if (ev == TipoEvento.Forideos && !medio) Peso(l, Assunto.Moscas, 4); if (ev == TipoEvento.Praga) Peso(l, Assunto.Praga, 3); if (c.agua > .08f && medio) Peso(l, Assunto.Agua, 5); if (c.alados.Count > 0) Peso(l, Assunto.Revoada, NoAr() ? 7 : medio ? 0 : .7);
                while (l.Count > 0) { double soma = 0; foreach (KeyValuePair<Assunto, double> x in l) soma += x.Value; double r = s.D() * soma; int i = 0; while (i < l.Count - 1 && (r -= l[i].Value) >= 0) i++; Tomada t = Fazer(l[i].Key, k); if (t != null) t.dur = Math.Min(t.dur, Math.Max(medio ? 60 : 30, Resto)); if (t != null && !Proibido(t.a) && !Proibido(t.b)) return t; l.RemoveAt(i); }
            }
            return Geral();
        }
        bool NoAr() { foreach (Alado a in c.alados) if (a.lugar == 1) return true; return false; }
        Tomada Longe()
        {
            if (c.aranha.ativa && s.Chance(.6)) { float x = R.Cl(Terreno.MmX(c.aranha.x), -330, 330); Plano p = Enquadrar(true, 2.1f, x, -30, -3); Tomada t = new Tomada { assunto = Assunto.Aranha, classe = Classe.Aberto, a = p, b = Enquadrar(true, 2.4f, x, -22, -3), dur = Dur(Classe.Aberto) * .7, muda = 3, leva = 9, fase = s.F() * 9 }; if (Contar(p) > 0) return t; } return Geral();
        }
        Tomada Geral()
        {
            bool fixo = enquadre == Enquadre.AbertoFixo; double d = fixo ? 1e9 : Dur(Classe.Aberto); Tomada t = new Tomada { assunto = Assunto.Geral, classe = Classe.Aberto, dur = d, fase = s.F() * 9 }; if (EmPe) { float x = R.Cl(Terreno.MmX(c.mundo.entrada) / Math.Max(1, 478 - 270 * asp), -1, 1); bool vai = s.Chance(.7); t.a = Largo(asp, vai ? x * .6f : .98f); t.b = Largo(asp, vai ? .98f : x * .6f); if (reduzir) t.a = t.b = Largo(asp, .98f); t.muda = 2; t.leva = Math.Min(d, 60) * .92; } else { t.a = t.b = Largo(asp, 0); if (!reduzir && !fixo) { t.b.zoom = t.a.zoom * 1.012f; t.muda = 4; t.leva = Math.Max(10, d - 8); } } return t;
        }
        /// <summary>O ninho depois do fim: planos lentos do que ficou.</summary>
        Tomada Vazio()
        {
            if (atual == null || atual.classe != Classe.Aberto) return Geral(); if (s.Chance(.5)) { Plano p = Enquadrar(true, 2.0f, Terreno.MmX(c.mundo.entrada), -26, -3); Plano q = Enquadrar(true, 2.6f, Terreno.MmX(c.mundo.entrada) + 20, -14, -3); return new Tomada { assunto = Assunto.Entrada, classe = Classe.Medio, a = p, b = q, dur = Dur(Classe.Medio), muda = 2, leva = 30, fase = s.F() * 9 }; }
            Camara k = c.mundo.camaras[s.N(Math.Max(1, c.eco.jardins))]; Tomada t = Medio(Assunto.Jardim, Corte(4.4f, k.cx, k.cy), 1.2f); t.leva = 30; return t;
        }
        // ---- cenas da fundação: seguem o roteiro da rainha, passo a passo
        /// <summary>p: o passo em que a tomada vai começar. Quem escolhe com antecedência precisa olhar para lá, senão a mesma tomada se repete.</summary>
        Tomada Fundar(int p)
        {
            if (enquadre == Enquadre.AbertoFixo || p >= Colonia.FimAbertura) return Geral(); float xe = c.mundo.entrada + .5f; Camara k = c.mundo.camaras[0]; Tomada t = new Tomada { assunto = Assunto.Fundacao, segue = Tomada.ARainha, fase = s.F() * 9, muda = 1.5 }; int fim;
            if (p < 55) { t = Geral(); t.assunto = Assunto.Fundacao; fim = 60; } else if (p < 325) { fim = 335; t.classe = Classe.Medio; t.a = Chao(5.2f, c.rainha.x, c.rainha.y); t.b = Chao(9.5f, c.rainha.x, c.rainha.y); t.muda = Math.Max(0, (185 - p) / 10.0); t.leva = 7; } else if (p < 430) { fim = 432; t.classe = Classe.Medio; t.a = Chao(8, c.rainha.x, c.rainha.y); t.b = Chao(6, c.rainha.x, c.rainha.y); }
            else if (p < 740) { fim = 760; t.classe = Classe.Medio; t.a = Corte(3.6f, xe, 70); t.b = Corte(5.2f, xe, 75); t.leva = 14; } else if (p < 1150) { fim = 1165; t.classe = Classe.Medio; t.a = Corte(7, c.rainha.x, c.rainha.y); t.b = Corte(9, c.rainha.x, c.rainha.y); t.muda = 6; } else if (p < 1340) { fim = 1355; t.classe = Classe.Medio; t.segue = 0; t.a = Corte(6, k.cx, k.cy - 2); t.b = Corte(7, k.cx, k.cy); t.leva = 12; }
            else if (p < 1690) { fim = 1705; t.classe = Classe.Macro; t.a = Corte(10, c.rainha.x, c.rainha.y); t.b = Corte(12.5f, c.rainha.x, c.rainha.y); t.muda = 8; t.leva = 14; } else { fim = Colonia.FimAbertura; t.classe = Classe.Medio; t.segue = 0; t.a = Corte(6.5f, k.cx, k.cy); t.b = Corte(5, k.cx, k.cy - 4); t.leva = 12; }
            t.passoFim = fim; t.dur = Math.Max(4, (fim - p) / 10.0); if (reduzir) { t.segue = 0; t.a = t.b = p < 430 ? Chao(4, xe + 10, 8) : p < 1165 ? Corte(4, xe, 74) : t.b; } return t;
        }

        Tomada Medio(Assunto a, Plano p, float aproxima) { Tomada t = new Tomada { assunto = a, classe = Classe.Medio, dur = Dur(Classe.Medio), fase = s.F() * 9 }; if (EmPe) p = Reenquadrar(p, p.zoom * .78f); p.giro += s.Entre(-.05f, .07f); t.a = p; t.b = reduzir ? p : Reenquadrar(p, p.zoom * aproxima); t.muda = t.dur * s.Entre(.25f, .45f); t.leva = s.Entre(7, 10); if (!reduzir && s.Chance(.35)) { Plano x = t.a; t.a = t.b; t.b = x; } return t; }
        Tomada Perto(Assunto a, Plano p, float aproxima, int segue) { Tomada t = Medio(a, p, aproxima); t.classe = Classe.Macro; t.dur = Dur(Classe.Macro); t.segue = reduzir ? 0 : segue; t.muda = t.dur * s.Entre(.15f, .35f); return t; }
        static Plano Reenquadrar(Plano p, float zoom) { Plano q = Enquadrar(p.corte, zoom, p.alvo.x, p.corte ? p.alvo.y : p.alvo.y - Acima(p.zoom), p.alvo.z); q.giro = p.giro; return q; }
        /// <summary>Sorteia uma operária que sirva, sem percorrer a lista mais de uma vez.</summary>
        Obreira Uma(Predicate<Obreira> serve) { Obreira r = null; int n = 0; double d = c.DiaAgora; foreach (Obreira o in c.eco.gente) if (o.nasce <= d && serve(o) && s.N(++n) == 0) r = o; return r; }
        Tomada Fazer(Assunto a, Classe k)
        {
            Mundo m = c.mundo; bool medio = k == Classe.Medio; float xe = m.entrada + .5f; switch (a)
            {
                case Assunto.Jardim: case Assunto.Crias:
                    { int melhor = -1, mn = -1; for (int v = 0; v < 3; v++) { int j = s.N(Math.Max(1, c.eco.jardins)); if (c.Nivel(j) < .06f) continue; int n = Contar(Corte(5, m.camaras[j].cx, m.camaras[j].cy)); if (n > mn) { mn = n; melhor = j; } } if (melhor < 0 || mn < 2) return null; Camara q = m.camaras[melhor]; if (medio) return Medio(a, Corte(s.Entre(4.6f, 6), q.cx, q.cy), 1.25f); Obreira o = Uma(x => x.lugar == 0 && Math.Abs(x.x - q.cx) < q.rx * .7f && Math.Abs(x.y - q.cy) < q.ry * .8f); if (o == null) return null; return Perto(a, Corte(s.Entre(12, 17), o.x, q.cy + (o.y - q.cy) * .6f), 1.15f, 0); }
                case Assunto.Rainha: if (!c.rainha.corpo || c.rainha.lugar != 0 || !c.eco.rainhaViva) return null; return medio ? Medio(a, Corte(s.Entre(5, 6.4f), c.rainha.x, c.rainha.y), 1.25f) : Perto(a, Corte(s.Entre(9, 12), c.rainha.x, c.rainha.y), 1.2f, Tomada.ARainha);
                case Assunto.Trilha:
                    { Plano b = new Plano(); int mn = medio ? 2 : 0; for (int v = 0; v < 10; v++) { float x = xe + (s.Chance(.7) ? -1 : 1) * s.Entre(16, 150); if (x < 26 || x > Mundo.L - 26) continue; Plano q = Chao(medio ? s.Entre(3.8f, 6) : s.Entre(9.5f, 14), x, c.Leito(x)); int n = Contar(q); if (n > mn) { mn = n; b = q; } } if (b.zoom == 0) return null; return medio ? Medio(a, b, 1.3f) : Perto(a, b, 1.15f, 0); }
                case Assunto.Entrada: { float x = xe + s.Entre(-10, 10); Plano q = Chao(s.Entre(3.8f, 5.6f), x, 9); return Contar(q) < 2 ? null : Medio(a, q, 1.25f); }
                case Assunto.Soldado: { Obreira o = Uma(x => x.casta == Casta.Soldado && x.lugar == 1 && Math.Abs(x.x - xe) < 40 && !NaBoca(x)); if (o == null) o = Uma(x => x.casta == Casta.Soldado && x.lugar == 0 && x.y < Mundo.Sup + 60); if (o == null) return null; return Perto(a, o.lugar == 1 ? Chao(s.Entre(12, 16), o.x, o.y) : Corte(s.Entre(9, 12), o.x, o.y), 1.2f, o.id); }
                case Assunto.Planta:
                    { Fonte f = c.fontes[0]; if (medio) { Plano q = Chao(s.Entre(3.2f, 3.9f), f.x, f.z); q.alvo.y += 34; Obreira u = Uma(x => x.lugar == 1 && x.extra == 0 && x.tarefa >= (byte)Tarefa.Escalar && x.tarefa <= (byte)Tarefa.Descer); if (u == null) return null; Tomada t = Medio(a, q, 1); if (!reduzir) { t.b = t.a; t.b.alvo.y -= 26; } return t; } Obreira o = Uma(x => x.lugar == 1 && x.extra == 0 && x.tarefa == (byte)Tarefa.Cortar && x.espera > 60); if (o == null) return null; V3 l = Lugar(o); Plano p = Enquadrar(false, s.Entre(10, 14), l.x, l.y - 4, l.z); return Perto(a, p, 1.15f, o.id); }
                case Assunto.Carregadeira: case Assunto.Moscas: { Obreira o = Uma(x => x.lugar == 1 && x.carga == (byte)Carga.Folha && x.tarefa == (byte)Tarefa.Voltar && x.casta != Casta.Nanitica && x.casta != Casta.Jardineira && Math.Abs(x.x - xe) > 90 && x.x > 30 && x.x < Mundo.L - 30) ?? Uma(x => x.lugar == 1 && x.carga == (byte)Carga.Folha && x.tarefa == (byte)Tarefa.Voltar && Math.Abs(x.x - xe) > 34 && x.x > 30 && x.x < Mundo.L - 30); if (o == null) return null; return Perto(a, Chao(s.Entre(11, 17), o.x, o.y), 1.2f, o.id); }
                case Assunto.Obra: { Escavacao e = c.ObraEmCurso; if (e == null) return null; Obreira o = Uma(x => x.lugar == 0 && x.tarefa == (byte)Tarefa.Cavar); if (o == null) return null; return Medio(a, Corte(s.Entre(4.2f, 5.6f), o.x, o.y), 1.3f); }
                case Assunto.Escavadora: { Obreira o = Uma(x => x.lugar == 0 && (x.tarefa == (byte)Tarefa.Cavar || x.tarefa == (byte)Tarefa.Subir && x.carga == (byte)Carga.Grao)); if (o == null) return null; return Perto(a, Corte(s.Entre(9.5f, 13), o.x, o.y), 1.2f, o.id); }
                case Assunto.Galeria: { Obreira o = Uma(x => x.lugar == 0 && x.espera <= 0 && (x.tarefa == (byte)Tarefa.Entregar || x.tarefa == (byte)Tarefa.Mudar || x.tarefa == (byte)Tarefa.LevarCria || x.tarefa == (byte)Tarefa.Subir)); if (o == null) return null; Plano q = Corte(medio ? s.Entre(4.5f, 6) : s.Entre(9.5f, 13), o.x, o.y); if (Contar(q) < (medio ? 3 : 1)) return null; return medio ? Medio(a, q, 1.2f) : Perto(a, q, 1.15f, o.id); }
                case Assunto.Lixeira: { if (c.eco.lixeiras == 0) return null; int j = 12 + s.N(c.eco.lixeiras); if (j >= m.camaras.Count || m.camaras[j].celulas.Count == 0) return null; Plano q = Corte(s.Entre(4.4f, 5.4f), m.camaras[j].cx, m.camaras[j].cy); return Contar(q) < 2 ? null : Medio(a, q, 1.25f); }
                case Assunto.Poco: { Plano q = Corte(s.Entre(2.9f, 4.2f), xe + s.Entre(-10, 10), Mundo.Sup + s.Entre(4, 16)); return Contar(q) < 3 ? null : Medio(a, q, 1.35f); }
                case Assunto.Aranha: { Aranha q = c.aranha; if (!q.ativa || q.x < 20 || q.x > Mundo.L - 20) return null; Plano p = Chao(medio ? s.Entre(3.6f, 5) : s.Entre(7, 9), q.x, q.z); return medio ? Medio(a, p, 1.15f) : Perto(a, p, 1.1f, Tomada.AAranha); }
                case Assunto.Gigante: { if (c.fontes.Count < 4 || c.fontes[3].tem <= 0) return null; Fonte f = c.fontes[3]; Plano p = Chao(medio ? s.Entre(3.6f, 4.8f) : s.Entre(9, 12), f.x + (medio ? 0 : s.Entre(-14, 14)), f.z); return Contar(p) < 1 ? null : medio ? Medio(a, p, 1.25f) : Perto(a, p, 1.15f, 0); }
                case Assunto.Praga: { int j = c.eco.praga; if (j < 0 || c.doenca[j] < .1f) return null; Camara q = m.camaras[j]; return medio ? Medio(a, Corte(s.Entre(4.6f, 6), q.cx, q.cy), 1.25f) : Perto(a, Corte(s.Entre(10, 13), q.cx + s.Entre(-8, 8), q.cy), 1.2f, 0); }
                case Assunto.Agua: { float y = Mundo.Sup + 34 + s.Entre(-8, 20); for (int v = 0; v < 6; v++) { Camara q = m.camaras[s.N(Math.Max(1, c.eco.jardins))]; if (q.cy < Mundo.Sup + 85) return Medio(a, Corte(s.Entre(3.8f, 5), q.cx, q.cy), 1.25f); } return Medio(a, Corte(3.6f, m.tronco[(int)y], y), 1.25f); }
                case Assunto.Revoada:
                    { Alado r = null; int n = 0; bool ar = NoAr(); foreach (Alado x in c.alados) if (ar ? x.lugar == 1 && x.altura < 20 && x.x > 20 && x.x < Mundo.L - 20 : x.lugar == 0) if (s.N(++n) == 0) r = x; if (r == null) return null; if (!ar) return Perto(a, Corte(s.Entre(9, 12), r.x, r.y), 1.15f, -1000 - r.semente); if (medio) { Plano q = Chao(s.Entre(3.2f, 4.2f), xe, 9); q.alvo.y += 14; return Medio(a, q, 1.2f); } return Perto(a, Chao(s.Entre(7, 9), r.x, r.y), 1.1f, -1000 - r.semente); }
            }
            return null;
        }

        // ==================================================================== mover
        /// <summary>O enquadramento de uma tomada depois de tantos segundos.</summary>
        Plano Em(Tomada t, double q)
        {
            Plano p = reduzir ? t.b : Mistura(t.a, t.b, Suave((q - t.muda) / t.leva)); if (enquadre == Enquadre.AbertoFixo) { if (EmPe && !reduzir) p = Largo(asp, (float)Math.Sin(q * 2 * Math.PI / 300 - 1.2)); double w = q * 2 * Math.PI / 1200; p.alvo.x += 3 * (float)Math.Sin(w); p.alvo.y += 1.6f * (float)Math.Sin(w * 2); return p; }
            if (!reduzir && t.classe != Classe.Aberto) { float k = 270 / p.zoom; p.alvo.x += k * .045f * (float)(Math.Sin(q * .11 + t.fase) - Math.Sin(t.fase)); p.alvo.y += k * .016f * (float)(Math.Sin(q * .083 + t.fase * 2) - Math.Sin(t.fase * 2)); p.giro += .018f * (float)(Math.Sin(q * .07 + t.fase * 3) - Math.Sin(t.fase * 3)); } return p;
        }
        /// <summary>Leva a mira até quem está sendo acompanhado, com atraso e sem tranco.</summary>
        void Acompanhar(Tomada t, float dt)
        {
            if (t.segue == 0) return; V3? a = perdeu > 1.2 ? null : Alvo(t);   // quem sumiu de vista não é procurado de novo
            if (seguindo != t.segue || !temPos) { if (!a.HasValue) return; seguindo = t.segue; pos = a.Value; vel = guia = new V3(0, 0, 0); temPos = true; return; }
            guia = guia + (vel - guia) * Math.Min(1, dt * .8f); if (!a.HasValue) { perdeu += dt; vel = vel * (float)Math.Exp(-dt * 1.1); pos = pos + vel * dt; return; } perdeu = 0; float k = t.segue == Tomada.ARainha && c.rainha.altura > 1 ? 9 : 3.2f; for (float r = Math.Min(dt, .25f); r > 0; r -= .02f) { float h = Math.Min(.02f, r); vel = vel + ((a.Value - pos) * k - vel * (2 * (float)Math.Sqrt(k))) * h; pos = pos + vel * h; }
        }
        Plano Seguir(Tomada t, Plano p) { if (t.segue == 0 || !temPos || seguindo != t.segue) return p; V3 ini = t.a.alvo; float acima = p.corte ? 0 : Acima(p.zoom); p.alvo = new V3(pos.x, pos.y + acima, pos.z) + new V3(guia.x * (p.corte ? .5f : .9f), 0, 0); return p; }

        /// <summary>Avança a câmera. corta fica verdadeiro no quadro em que a cena muda: quem desenha guarda o quadro anterior para a fusão.</summary>
        public Plano Quadro(float dt, float proporcao, out bool corta)
        {
            corta = false; asp = proporcao; total += dt; quadros++; if (antigo > 0) antigo = Math.Max(0, antigo - dt / (reduzir ? 3.2f : 1.7f)); if (atual == null) { atual = c.abertura >= 0 ? Fundar(c.passoAbertura) : Geral(); tempo = 0; Avisar(atual); Preparo(); }
            if (viajando) { viagem += dt; Acompanhar(prox, dt); de.alvo = de.alvo + embalo * dt; embalo = embalo * (float)Math.Exp(-dt * 1.6); Plano fim = Seguir(prox, Em(prox, 0)); float u = Suave(viagem / durViagem); ultimo = Mistura(de, fim, u); Gastar(u < .5f ? atual.classe : prox.classe, dt); if (viagem >= durViagem) { viajando = false; atual = prox; prox = null; tempo = 0; perdeu = vazio = 0; Avisar(atual); } return ultimo; }
            tempo += dt; Gastar(atual.classe, dt); Acompanhar(atual, dt); Vigiar(dt); if (atual.segue != 0 && quadros % 20 == 0 && vel.Tam > .5f) { Plano f = ultimo; f.alvo = f.alvo + vel * 5; preparar(f, false); }
            if (atual.passoFim > 0 && c.passoAbertura >= atual.passoFim) atual.dur = Math.Min(atual.dur, tempo); else if (atual.passoFim > 0 && c.abertura >= 0 && tempo > atual.dur - .1) atual.dur = tempo + .1;
            if (prox == null && tempo > atual.dur - 9) { prox = Escolher(); pronto = false; } if (prox != null && quadros % 5 == 0) Preparo();
            if (prox != null && tempo >= atual.dur && (pronto || tempo > atual.dur + (prox.assunto == Assunto.Fundacao ? 3 : 14)))
            {
                if (prox.segue != 0 && !Alvo(prox).HasValue) { prox = Escolher(); pronto = false; } else
                {
                    Plano a = ultimo; Tomada velha = atual; temPos = temPos && seguindo == prox.segue; perdeu = 0; Acompanhar(prox, 0); Plano b = Seguir(prox, Em(prox, 0)); if (PodeViajar(a, b)) { embalo = anda; de = a; de.alvo = de.alvo + embalo * dt; viajando = true; viagem = 0; durViagem = Viagem(a, b); return ultimo = de; }   // a viagem sai com a velocidade que a câmera já tinha, sem freada
                    atual = prox; prox = null; tempo = 0; perdeu = vazio = 0; antigo = 1; corta = true; Avisar(atual);
                }
            }
            Plano novo = Seguir(atual, Em(atual, tempo)); if (dt > 1e-4f) anda = corta || ultimo.corte != novo.corte ? new V3(0, 0, 0) : (novo.alvo - ultimo.alvo) * (1 / dt); if (anda.Tam > 60) anda = anda * (60 / anda.Tam); return ultimo = novo;
        }
        V3 anda, embalo;   // velocidade da mira, em mm por segundo
        void Avisar(Tomada t) { passados.Add(t.assunto); if (passados.Count > 12) passados.RemoveAt(0); if (anotar != null) anotar(t); }
        void Gastar(Classe k, float dt) { gasto[(int)k] += dt; if (k == Classe.Aberto && ultimo.zoom < 1.2f) semPlaca = 0; else semPlaca += dt; }
        void Preparo()
        {
            if (prox == null) return; if (prox.segue != 0) { V3? v = Alvo(prox); if (!v.HasValue) { if (prox.assunto == Assunto.Fundacao) pronto = preparar(Em(prox, 0), true); else if (tempo < atual.dur) { prox = null; } return; } float dy = prox.a.corte ? 0 : Acima(prox.a.zoom); Plano x = prox.a; x.alvo = v.Value + new V3(0, dy, 0); pronto = preparar(x, prox.assunto == Assunto.Fundacao); return; }
            Plano d = Em(prox, 0); pronto = preparar(d, prox.assunto == Assunto.Fundacao); if (PodeViajar(ultimo, d)) for (int i = 1; i < 4; i++) pronto &= preparar(Mistura(ultimo, d, i / 4f), false);
        }
        /// <summary>Quantos segundos a câmera precisa para ir de um plano ao outro sem correr mais que uns 420 pontos por segundo.</summary>
        static double Viagem(Plano a, Plano b) { double pico = 0; Plano x = a; const int N = 24; for (int i = 1; i <= N; i++) { Plano y = Mistura(a, b, Suave(i / (double)N)); pico = Math.Max(pico, ((y.alvo - x.alvo).Tam * y.zoom * 2 + Math.Abs(y.zoom / x.zoom - 1) * 540) * N); x = y; } return Math.Max(6, pico / 420); }
        bool PodeViajar(Plano a, Plano b) { if (reduzir || a.corte != b.corte || a.zoom == 0) return false; float r = Math.Max(a.zoom, b.zoom) / Math.Min(a.zoom, b.zoom); return r < (a.corte ? 8 : 3) && Viagem(a, b) <= 10; }
        void Vigiar(float dt)
        {
            if ((vigia += dt) < .5) return; double q = vigia; vigia = 0; if (atual.classe == Classe.Aberto || atual.assunto == Assunto.Fundacao || c.encerrada) return; if (Proibido(ultimo)) { atual.dur = Math.Min(atual.dur, tempo + .4); return; } if (Contar(ultimo) == 0) { vazio += q; if (vazio > 1) vazias++; } else vazio = 0; if (vazio > 4 && tempo > 6) atual.dur = Math.Min(atual.dur, tempo + 2);
        }
        /// <summary>Muda de cena já, por exemplo quando a colônia mostrada é outra.</summary>
        public void Recomecar() { atual = prox = null; viajando = false; temPos = false; antigo = 0; }
    }
}

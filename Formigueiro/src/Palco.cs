// O palco: junta terreno, formigas, jardim, superfície e céu em um quadro, a partir do estado da colônia e do lugar da câmera. Só lê a colônia.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    /// <summary>Onde a câmera está. No corte, ela olha o ninho aberto; fora dele, está no chão, entre as formigas.</summary>
    struct Plano { public bool corte; public float zoom, incl, giro, meio; public V3 alvo; public float foco; public float abertura; }

    sealed partial class Palco : IDisposable
    {
        public readonly Pintor p; public readonly Colonia c; public readonly Oficina of; public readonly Cascalho casc; public readonly Corte corte; public readonly Piso piso; public readonly bool economico; float relogio, ceuAlt; double agora;
        /// <summary>molde: outro palco no mesmo pintor, de onde vêm as malhas que não dependem da colônia.</summary>
        public Palco(Pintor p, Oficina of, Cascalho casc, Colonia c, Palco molde = null) { this.molde = molde; this.p = p; this.of = of; this.casc = casc; this.c = c; economico = p.economico; corte = new Corte(p, of, casc, c); piso = new Piso(p, of, casc, corte.t, c.semente); Parallel.Invoke(PrepararBichos, PrepararJardins); Fonte f = c.fontes[0]; float fx = Terreno.MmX(f.x), fz = Terreno.MmZ(f.z); planta = new Planta(p, new V3(fx, corte.t.Altura(fx, fz), fz), c.semente); planta.chao = delegate(float x, float z) { return piso.Chao.t.Altura(x, z); }; Parallel.Invoke(PrepararQuintal, PrepararAsas); this.molde = null; }
        Palco molde;
        public void Dispose() { Soltar(null); }
        /// <summary>Devolve à placa de vídeo as malhas que só este palco usa.</summary>
        public void Soltar(Palco outro) { HashSet<Lote> meus = new HashSet<Lote>(), dele = new HashSet<Lote>(); Alcancar(this, meus, new HashSet<object>()); if (outro != null) Alcancar(outro, dele, new HashSet<object>()); Alcancar(casc, dele, new HashSet<object>()); foreach (Lote l in meus) if (!dele.Contains(l)) p.Tirar(l); }
        static void Alcancar(object o, HashSet<Lote> l, HashSet<object> visto)
        {
            if (o == null || o is Pintor || o is Oficina || o is Colonia || o is Malha || o is Delegate || !visto.Add(o)) return; Lote q = o as Lote; if (q != null) { if (l.Add(q)) Alcancar(q.magro, l, visto); return; } System.Collections.IDictionary d = o as System.Collections.IDictionary; if (d != null) { foreach (object v in d.Values) Alcancar(v, l, visto); return; } Type t = o.GetType(); if (t.IsArray) { if (!t.GetElementType().IsPrimitive && !t.GetElementType().IsValueType) foreach (object v in (Array)o) Alcancar(v, l, visto); return; } if (t.Namespace != "Formigueiro") return;
            for (; t != null && t != typeof(object); t = t.BaseType) foreach (System.Reflection.FieldInfo f in t.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly)) if (!f.FieldType.IsPrimitive && !f.FieldType.IsValueType && f.FieldType != typeof(string)) Alcancar(f.GetValue(o), l, visto);
        }
#if SIMULADOR
        public static readonly double[] Relogios = new double[12]; readonly System.Diagnostics.Stopwatch rel = System.Diagnostics.Stopwatch.StartNew(); void Marca(int i) { Relogios[i] += rel.Elapsed.TotalMilliseconds; rel.Restart(); }
#else
        void Marca(int i) { }
#endif

        /// <summary>Onde está, no ar, quem subiu na plantinha; nada para quem anda no chão.</summary>
        public V3? NoPe(Obreira b) { if (b.extra != 0 || b.tarefa < (byte)Tarefa.Escalar || b.tarefa > (byte)Tarefa.Descer) return null; float u = b.parada > 0 ? R.Cl(1 - b.espera / (float)b.parada, 0, 1) : 1, e; V3 onde, n, olha; planta.Subida(b.folha, (Tarefa)b.tarefa, u, b.semente, c.folhas[b.folha % c.folhas.Length], out onde, out n, out olha, out e); return onde; }
        public float Pontos(Plano q) { return q.zoom * 2 * p.h / 1080f; }
        public Olhar Mirar(Plano q)
        {
            Olhar o = new Olhar { zoom = q.zoom, meio = q.meio, tempo = relogio }; float meia = 270 / q.zoom, d = meia / o.meio, asp = p.w / (float)p.h; o.alvo = q.alvo; o.olho = o.alvo + new V3(Math.Sin(q.giro) * Math.Cos(q.incl), Math.Sin(q.incl), Math.Cos(q.giro) * Math.Cos(q.incl)) * d; o.foco = d + q.foco; o.Mirar(asp); float larga = Math.Max(meia * asp, meia);
            o.areaSombra = larga * 1.20f + 26; o.areaFora = larga * 1.35f + 30; o.saturacao = .90f; o.contraste = .18f; o.vinheta = R.L(.45f, .26f, R.S(-.05f, .25f, ceuAlt)); o.abertura = q.abertura;
            float topo = o.NoPlano(0, 1, 0).y, base1 = o.NoPlano(0, -1, 0).y; o.zona = !q.corte ? 1 : topo < -14 ? 0 : 2; if (q.corte && o.zona == 2) { o.temCentroFora = true; o.centroFora = new V3(o.alvo.x, 6, -30); } if (!q.corte) { o.areaFora = Math.Min(260, larga * 1.7f + 26); o.vinheta = R.L(.62f, .34f, R.S(-.05f, .25f, ceuAlt)); o.contraste = .20f; } return o;
        }
        /// <summary>Encomenda o terreno que o plano mostra. Verdadeiro quando está tudo pronto.</summary>
        public bool Preparar(Plano q, bool urgente) { corte.Reservar(agora); Olhar o = Mirar(q); float px = Pontos(q); bool ok = true; if (q.corte) { ok &= corte.Pedir(o, Corte.Nivel(px, economico), urgente); ok &= Jardinar(o, Math.Min(3, Corte.Nivel(px, economico)), urgente); if (o.zona == 2) ok &= piso.Pedir(o, true, 0, urgente); } else ok &= piso.Pedir(o, false, Piso.Nivel(px, economico), urgente); return ok; }

        /// <summary>Mantém terra e jardins dentro de um teto de memória, por mais que a câmera passeie.</summary>
        void Enxugar()
        {
            List<Guardado> g = new List<Guardado>(); corte.Guardados(g); piso.Guardados(g); foreach (Canteiro q in canteiros) if (!q.pedido) for (int i = 0; i < 3; i++) if (q.malha[i] != null && q.malha[3] != null) { Canteiro a = q; int k = i; g.Add(new Guardado { l = q.malha[i], solta = delegate { p.Tirar(a.malha[k]); a.malha[k] = null; } }); }
            Guardado.Enxugar(g, p.vez, economico ? 40 << 20 : 64 << 20, economico ? 28 << 20 : 48 << 20);
        }
        /// <summary>Esculpir deixa vetores grandes para trás, e o .NET pode levar um minuto para recolher. Passou do limite, a limpeza começa já, em segundo plano, para não parar a imagem.</summary>
        public static void Varrer() { int t = Environment.TickCount; if (GC.GetTotalMemory(false) <= 64L << 20 || t - varrido < 250) return; varrido = t; GC.Collect(2, GCCollectionMode.Forced, false); }
        static int varrido;
        /// <summary>fracao: quanto do próximo passo da simulação já passou, de 0 a 1.</summary>
        public Olhar Montar(Plano q, Ceu ceu, float dt, float fracao)
        {
            relogio += dt; agora += dt; corte.Reservar(agora); ceuAlt = (float)ceu.solAlt; tomado = c.Tomado; Olhar o = Mirar(q); float px = Pontos(q); Luz.Acender(o, ceu, c.chuva, c.molhado, c.seca, c.agua, 0); Luz.Astros(o, ceu, .92f); Marca(0);
            if (q.corte) { int n = Corte.Nivel(px, economico); corte.Atualizar(c.mundo, agora, o, n, delegate(Terreno t) { piso.Trocar(t); TrocarInterior(); }); corte.Pedir(o, n, true); Jardinar(o, Math.Min(3, n), true); Marca(1); DesenharJardins(o, Math.Min(3, n)); Marca(2); DesenharFace(o); DesenharAgua(o); Marca(3); corte.Desenhar(o, n, p.h); Marca(4); if (o.zona == 2) { piso.Pedir(o, true, 0, true); piso.Desenhar(o, true, 0, p.h); } }
            else { int n = Piso.Nivel(px, economico); corte.Atualizar(c.mundo, agora, null, 3, delegate(Terreno t) { piso.Trocar(t); TrocarInterior(); }); piso.Pedir(o, false, n, true); float pe = px * (economico ? .6f : 1); if (pe > 8 && pe < 17) piso.Pedir(o, false, 1 - n, false); piso.Desenhar(o, false, n, p.h); }
            if (p.vez % 240 == 0) Enxugar(); if (p.vez % 60 == 0) Varrer();
            Marca(5); planta.tempo = relogio; Passear(o, q.corte); Marca(6); DesenharBichos(o, fracao, dt); Marca(7); DesenharMortas(o); Marca(8); if (o.zona != 0) { DesenharQuintal(o, ceu, q.corte); DesenharLobo(o, fracao, dt); if (c.eco.evento == TipoEvento.Forideos) { if (moscas == null) moscas = new Moscas(p, asaT); moscas.Voar(dt, ativos, fracao); moscas.Desenhar(o); } }
            Marca(9); return o;
        }
    }
}

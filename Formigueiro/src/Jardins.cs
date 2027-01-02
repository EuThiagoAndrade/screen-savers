// O que vive dentro das câmaras: o fungo, os pedacinhos de folha, ovos, larvas e pupas, e a rainha.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Formigueiro
{
    static class Crias
    {
        static Malha Leitosa(Malha.Campo f, V3 a, V3 b, float h, V3 cor) { return Malha.Extrair(f, a, b, h, delegate(V3 p, V3 n, out V3 c, out float br, out int t) { c = cor * (1 + .06f * R.Ruido(p.x * 5, p.y * 5, p.z * 5)); br = 1; t = 12; }, .08f); }
        /// <summary>Larva: um "C" gorducho e sem pernas, de anéis suaves. Mede 1 de comprimento.</summary>
        public static Malha Larva(float h) { return Leitosa(delegate(V3 p) { double a = Math.Atan2(p.y + .16, p.x); float q = (float)Math.Sqrt(p.x * p.x + (p.y + .16f) * (p.y + .16f)), t = R.Cl((float)((a + .5) / (Math.PI + 1.0)), 0, 1), ra = .20f + .055f * (float)Math.Sin(t * 3.0) + .008f * (float)Math.Sin(t * 60); double c = -.5 + t * (Math.PI + 1.0); V3 o = new V3(.33 * Math.Cos(c), .33 * Math.Sin(c) - .16, 0); return (p - o).Tam - ra * (.72f + .4f * R.S(0, .5f, t) * R.S(1.25f, .7f, t)); }, new V3(-.65, -.75, -.34), new V3(.65, .52, .34), h, new V3(.70, .63, .46)); }
        /// <summary>Pupa: a formiga pronta por fora, ainda branca, de pernas recolhidas.</summary>
        public static Malha Pupa(float h) { return Leitosa(delegate(V3 p) { V3 q = new V3(p.x, p.y, Math.Abs(p.z)); float d = R.Elipse(q, new V3(.30, .02, .03), new V3(.17, .15, .16)); d = R.Une(d, R.Elipse(q, new V3(.05, .03, 0), new V3(.17, .12, .11)), .05f); d = R.Une(d, R.Elipse(q, new V3(-.27, 0, 0), new V3(.22, .17, .17)), .06f); for (int i = 0; i < 3; i++) d = R.Une(d, R.Haste(q, new V3(.12 - i * .06, -.05, .08), new V3(-.02 - i * .10, -.13, .05), .026f, .018f), .015f); d = R.Une(d, R.Haste(q, new V3(.38, -.05, .06), new V3(.12, -.13, .10), .022f, .016f), .015f); return d; }, new V3(-.55, -.24, -.24), new V3(.55, .24, .24), h, new V3(.72, .66, .52)); }
        /// <summary>Cacho de ovos: grãos alongados, colados uns nos outros.</summary>
        public static Malha Ovos(int semente, float h) { Random r = new Random(semente); int n = 26; V3[] o = new V3[n], d = new V3[n]; for (int i = 0; i < n; i++) { double a = r.NextDouble() * 6.28, q = Math.Sqrt(r.NextDouble()) * .42; o[i] = new V3(Math.Cos(a) * q, .06 + .30 * (1 - q / .42) * r.NextDouble(), Math.Sin(a) * q); d[i] = new V3(r.NextDouble() - .5, r.NextDouble() * .5, r.NextDouble() - .5).N * .065f; } return Leitosa(delegate(V3 p) { float m = 9; for (int i = 0; i < n; i++) { V3 e = p - o[i]; if (Math.Abs(e.x) > .25f || Math.Abs(e.y) > .25f || Math.Abs(e.z) > .25f) { m = Math.Min(m, e.Tam - .16f); continue; } m = Math.Min(m, R.Haste(p, o[i] - d[i], o[i] + d[i], .072f, .072f)); } return m; }, new V3(-.62, -.12, -.62), new V3(.62, .56, .62), h, new V3(.74, .68, .52)); }
        /// <summary>Lasca de folha já mastigada, que as jardineiras põem no topo da massa.</summary>
        public static Malha Lasca(int k) { Malha m = new Malha(); Random r = new Random(k + 40); int n = 9; V3 c0 = new V3(1, 1, 1); m.Vert(new V3(0, .06, 0), new V3(0, 1, 0), c0, .4f, 1, 5, .5f, .5f); for (int i = 0; i < n; i++) { double a = i * 6.2832 / n, q = .38 + .24 * r.NextDouble(); m.Vert(new V3(Math.Cos(a) * q, .10 * Math.Sin(a * 2 + k), Math.Sin(a) * q * .7), new V3(.1 * Math.Cos(a), 1, .1 * Math.Sin(a)).N, c0 * .8f, .4f, .8f, 5, .5f + .10f * (float)Math.Cos(a), .5f + .10f * (float)Math.Sin(a)); } for (int i = 0; i < n; i++) m.Tri(0, 1 + (i + 1) % n, 1 + i); return m; }
    }

    sealed partial class Palco
    {
        sealed class Canteiro { public float nivel = -9; public Lote[] malha = new Lote[4]; public Horta horta; public bool pedido; public int pedidoNivel; public V3[] lugar = new V3[0], normal = new V3[0]; public int[] marca = new int[0]; public float nivelLugar = -9; public bool lugarPedido; }
        readonly Canteiro[] canteiros = new Canteiro[14]; Lote larvaMini, pupa, pupaMini; readonly Lote[] ovos = new Lote[3], lascas = new Lote[4]; int trocas;
        void PrepararJardins()
        {
            for (int i = 0; i < 14; i++) canteiros[i] = new Canteiro(); if (molde != null) { larva = molde.larva; larvaMini = molde.larvaMini; pupa = molde.pupa; pupaMini = molde.pupaMini; molde.ovos.CopyTo(ovos, 0); molde.lascas.CopyTo(lascas, 0); } else Parallel.Invoke(delegate { larva = p.Novo(Crias.Larva(.035f)); }, delegate { larvaMini = p.Novo(Crias.Larva(.10f)); larvaMini.sombra = false; }, delegate { pupa = p.Novo(Crias.Pupa(.022f)); }, delegate { pupaMini = p.Novo(Crias.Pupa(.06f)); pupaMini.sombra = false; }, delegate { for (int i = 0; i < 3; i++) ovos[i] = p.Novo(Crias.Ovos(i, .035f)); }, delegate { for (int i = 0; i < 4; i++) lascas[i] = p.Novo(Crias.Lasca(i)); }); dentro = new Interior(corte.t, c.mundo);
        }
        /// <summary>Quanto da câmara o fungo parece ocupar. A massa é porosa: pouca já enche bastante espaço.</summary>
        static float Volume(float n) { return n <= 0 ? 0 : Math.Min(1, 1.55f * (float)Math.Pow(n, .55)); }
        float NivelDe(int k) { return k < 12 ? c.abertura >= 0 ? c.Nivel(k) * 2.35f : Volume(c.Nivel(k)) : k - 12 < c.eco.lixeiras || c.lixo[k - 12] > 0 ? R.Cl(c.lixo[k - 12] * 1.1f, 0, .75f) : 0; }
        /// <summary>O campo mudou: as medidas do interior passam a usar a terra nova.</summary>
        void TrocarInterior() { trocas++; dentro = new Interior(corte.t, c.mundo); for (int k = 0; k < 14; k++) { float n = NivelDe(k); if (n > .01f) { canteiros[k].horta = new Horta(corte.t, c.mundo.camaras[k], k, n); dentro.hortas[k] = canteiros[k].horta; } if (n > .01f && corte.MudouPerto(c.mundo.camaras[k])) canteiros[k].nivel = -9; } }
        /// <summary>Encomenda e atualiza a massa de fungo das câmaras à vista.</summary>
        bool Jardinar(Olhar o, int nivelMalha, bool urgente)
        {
            bool ok = true; for (int k = 0; k < 14; k++)
            {
                Canteiro q = canteiros[k]; float n = NivelDe(k); Camara m = c.mundo.camaras[k]; if (n < .012f) { if (dentro.hortas[k] != null) { dentro.hortas[k] = null; q.horta = null; q.nivel = -9; for (int i = 0; i < 4; i++) { p.Tirar(q.malha[i]); q.malha[i] = null; } } continue; }
                if (q.horta == null || Math.Abs(q.horta.nivel - n) > (c.abertura >= 0 ? .005f : .03f) && !q.pedido) { q.horta = new Horta(corte.t, m, k, n); dentro.hortas[k] = q.horta; } if (!o.Ve(Terreno.MmX(m.cx), Terreno.MmY(m.cy), -10, m.rx * 2.2f)) continue;
                if ((q.malha[nivelMalha] == null || Math.Abs(q.nivel - q.horta.nivel) > .001f) && !q.pedido)
                {
                    q.pedido = true; Horta h = q.horta; bool mudou = Math.Abs(q.nivel - h.nivel) > .001f; float g = Math.Max(.3f, Corte.Grao[nivelMalha] * (nivelMalha == 0 ? 1.1f : .95f)); int nm = nivelMalha; of.Pedir(delegate
                    {
                        int nx = (int)((h.rx * 2 + 16) / g), ny = (int)((h.ry * 2 + 12) / g), nz = (int)(26 / g); Pedaco x = Escultor.Meu.Extrair(h.Base, delegate(V3 s, float l) { return h.Farelo(s, h.Base(s)); }, new V3(h.cx - h.rx - 8, h.cy - h.ry - 6, -27), nx, ny, nz, g, g < .5f ? 4 : 2, 2.2f, delegate(V3 s, V3 no, out V3 cor, out float br, ref float cam) { br = 0; float v = 1 + .10f * Rapido.Ruido(s.x * .11f, s.y * .11f, s.z * .1f + 5); cor = h.lixo ? new V3(.40, .31, .22) * v : new V3(1.10, 1.05, .98) * v; }, 9, 2, h.lixo ? 17 : 23);
                        x.Apertar(); V3[] lug = null, nor = null; int[] mar = null; if (mudou) Lugares(h, out lug, out nor, out mar); return delegate { q.pedido = false; if (mudou) { for (int i = 0; i < 4; i++) { p.Tirar(q.malha[i]); q.malha[i] = null; } q.nivel = h.nivel; q.lugar = lug; q.normal = nor; q.marca = mar; } p.Tirar(q.malha[nm]); q.malha[nm] = p.Novo(x); };
                    }, urgente);
                }
                bool tem = false; for (int i = 0; i < 4; i++) tem |= q.malha[i] != null; if (!tem) ok = false;
            }
            return ok;
        }
        /// <summary>Pontos da superfície do fungo onde cabem crias e lascas de folha. A marca de cada ponto não muda quando o fungo cresce: a cria e a folha continuam onde estavam.</summary>
        static void Lugares(Horta h, out V3[] lug, out V3[] nor, out int[] mar)
        {
            List<V3> l = new List<V3>(), n = new List<V3>(); List<int> m = new List<int>(); Random r = new Random(h.camara * 71 + 5); for (int i = 0; i < 900 && l.Count < 520; i++) { double a = r.NextDouble() * 6.2832, q = Math.Sqrt(r.NextDouble()); V3 p = new V3(h.cx + Math.Cos(a) * q * h.rx * .95, h.cy + Math.Sin(a) * q * h.ry * .95, 2); float d = 9; for (int k = 0; k < 26; k++) { d = h.D(p); if (d < .05f) break; p.z -= Math.Min(2, d * .8f); } if (d > .05f || p.z < -22 || p.z > 1.5f) continue; float gx, gy; if (h.t.c.Ler(p.x, p.y, out gx, out gy) < 2.2f) continue; V3 no = h.Normal(p, .5f); l.Add(p); n.Add(no); m.Add(i); } lug = l.ToArray(); nor = n.ToArray(); mar = m.ToArray();
        }
        static V3 Outro(V3 n, float g) { V3 a = V3.Cruz(n, Math.Abs(n.y) < .9f ? new V3(0, 1, 0) : new V3(1, 0, 0)).N, b = V3.Cruz(n, a); return a * (float)Math.Cos(g) + b * (float)Math.Sin(g); }
        static float Somar(int[] v) { int s = 0; foreach (int x in v) s += x; return s; }
        void DesenharJardins(Olhar o, int nivelMalha)
        {
            int real = c.abertura >= 0 ? 0 : c.rainha.camara; float ov = c.abertura >= 0 ? (c.passoAbertura > Colonia.Atos[6] ? 18 * R.S(Colonia.Atos[6], Colonia.Atos[7], c.passoAbertura) : 0) : Somar(c.eco.ovos), la = c.abertura >= 0 ? (c.passoAbertura > 1500 ? 10 : 0) : Somar(c.eco.larvas), pu = c.abertura >= 0 ? (c.passoAbertura > 1600 ? 5 : 0) : Somar(c.eco.pupas); int nj = Math.Max(1, c.eco.jardins);
            for (int k = 0; k < 14; k++)
            {
                Canteiro q = canteiros[k]; Camara m = c.mundo.camaras[k]; if (q.horta == null || !o.Ve(q.horta.cx, q.horta.cy, -10, m.rx * 2.2f)) continue; Lote l = q.malha[nivelMalha]; for (int i = 0; i < 4 && l == null; i++) l = q.malha[i]; if (l != null) l.Por(Pose.Zero, new V3(1, 1, 1), k < 12 ? c.doenca[k] : 0); if (k >= 12 || q.lugar.Length == 0) continue;
                float px = o.Pontos(new V3(q.horta.cx, q.horta.cy, -8), p.h); if (px < 2.2f) continue; float parte = k == real ? .55f : nj > 1 ? .45f / (nj - 1) : 0; if (nj == 1) parte = 1; int no = (int)Math.Min(46, Math.Ceiling(ov * parte / 9)), nl = (int)Math.Min(170, la * parte), np = (int)Math.Min(90, pu * parte), nf = (int)(14 + 26 * q.horta.nivel); if (k != real) no /= 3; int j = 0, tot = q.lugar.Length; float cri = (k * 37 % 100) * .01f;
                // as crias ficam juntas, no meio da massa; as lascas novas, no alto
                float mx = q.horta.cx + (cri - .5f) * m.rx, my = q.horta.cy - m.ry * .35f; int po = 0, pl = 0, pp = 0; for (int a = 0; a < tot && (po < no || pl < nl || pp < np); a++) { int i = q.marca[a]; V3 s = q.lugar[a], n = q.normal[a]; float dx = (s.x - mx) / (m.rx * 1.35f), dy = (s.y - my) / (m.ry * 1.6f), d = dx * dx + dy * dy, ac = R.Acaso(i, k, 3); if (d > .25f + ac) continue; if (!o.Ve(s.x, s.y, s.z, 3)) { continue; } float gi = R.Acaso(i, k, 9) * 6.28f; V3 x = Outro(n, gi); Pose b = new Pose(x, n, V3.Cruz(x, n), s); bool perto = px * 2.6f > 26; if (d < .3f && po < no && i % 3 == 0) { po++; ovos[i % 3].Por(b.Escala(1.5f + .8f * ac), new V3(1, 1, 1), i); } else if (pl < nl && i % 5 < 3) { pl++; float t = 1.5f + 1.7f * R.Acaso(i, k, 12) * R.Acaso(i, k, 13); (perto ? larva : larvaMini).Por((new Pose(x, V3.Cruz(n, x), n, s + n * (t * .16f))).Escala(t), new V3(1, .98, .94), i); } else if (pp < np) { pp++; float t = 2.1f + .9f * R.Acaso(i, k, 14); (perto ? pupa : pupaMini).Por((new Pose(x, n, V3.Cruz(x, n), s + n * (t * .15f))).Escala(t), new V3(1, .95, .85), i); } }
                for (int a = tot - 1; a >= 0 && j < nf; a--) { int i = q.marca[a]; V3 s = q.lugar[a], n = q.normal[a]; if (n.y < .25f || R.Acaso(i, k, 21) > .75f || !o.Ve(s.x, s.y, s.z, 3)) continue; j++; V3 x = Outro(n, i * 2.4f); float t = .8f + 1.3f * R.Acaso(i, k, 22); lascas[i & 3].Por(new Pose(x, n, V3.Cruz(x, n), s + n * .15f).Escala(t), new V3(.55, .62, .60) * (.7f + .6f * R.Acaso(i, k, 23)), i); }
            }
        }
    }
}

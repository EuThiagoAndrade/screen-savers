// A bancada: um modelo parado sobre um chão liso, para examinar de qualquer ângulo.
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
        public abstract void Avancar(float dt); public abstract Olhar Desenhar(float zoom, float asp); protected static float Meio(float zoom) { return 1080f / (zoom * 2) / 2; }   // metade da altura do quadro, em mm: 1 vez = 2 pontos por mm
    }

    sealed class Mesa : Superficie { public override float D(V3 p) { return p.y - .10f * R.Fbm(new V3(p.x, 0, p.z), .35f, 3); } }
    sealed class Bancada : Cena
    {
        readonly Mesa chao = new Mesa(); readonly CorpoGpu a; readonly Formiga f; readonly Lote piso; public float giro, incl; float t;
        public Bancada(Pintor p, float soldado, float giro, float incl) { this.giro = giro; this.incl = incl; a = new CorpoGpu(p, soldado); f = new Formiga(a.mod, 1, 3) { pos = new V3(1, 0, 0) }; f.mexeCabeca = .3f; piso = p.Novo(Malhas.Grade(chao, -40, 40, -40, 40, .4f, 1, 26, 0)); }
        public override void Avancar(float dt) { t += dt; f.Avancar(dt, chao, new V3(1, 0, 0), 0); }
        public override Olhar Desenhar(float zoom, float asp)
        {
            Olhar o = new Olhar { tempo = t, zoom = zoom }; float d = Meio(zoom) / o.meio; o.alvo = new V3(.6, 1.9, 0); o.olho = o.alvo + new V3(Math.Sin(giro) * Math.Cos(incl), Math.Sin(incl), Math.Cos(giro) * Math.Cos(incl)) * d; o.foco = d; o.areaSombra = 20; o.dentro.luz = new V3(.35, .8, .55); o.saturacao = .86f; o.abertura = .10f; o.dentro.nevoa = new V3(.02, .012, .008); o.Mirar(asp); a.Desenhar(f, o); piso.Por(Pose.Zero, new V3(1, 1, 1), 0); return o;
        }
    }
}

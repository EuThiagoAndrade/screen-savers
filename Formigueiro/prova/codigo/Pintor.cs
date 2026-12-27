// Desenha um quadro: sombra, cena em alta faixa de luz, oclusão de canto, foco de lente e acabamento de filme.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace Formigueiro
{
    /// <summary>Uma malha na placa e as cópias dela neste quadro.</summary>
    sealed class Lote : IDisposable
    {
        public Recurso vb, ib; public int nOpaco, nPelo, n; public float[] inst = new float[16 * 64]; public bool sombra = true; public Lote magro;   // magro: malha leve que projeta a sombra no lugar desta
        public Lote(Gpu g, Malha m) { float[] v = m.v.ToArray(); int[] i = m.i.ToArray(); vb = g.Buffer(v, v.Length * 4, 1); ib = g.Buffer(i, i.Length * 4, 2); nOpaco = m.iniPelo < 0 ? i.Length : m.iniPelo; nPelo = i.Length - nOpaco; }
        public void Por(Pose p, V3 t, float semente)
        {
            if ((n + 1) * 16 > inst.Length) Array.Resize(ref inst, inst.Length * 2); int k = n++ * 16; float[] a = inst; a[k] = p.X.x; a[k + 1] = p.X.y; a[k + 2] = p.X.z; a[k + 3] = t.x; a[k + 4] = p.Y.x; a[k + 5] = p.Y.y; a[k + 6] = p.Y.z; a[k + 7] = t.y;
            a[k + 8] = p.Z.x; a[k + 9] = p.Z.y; a[k + 10] = p.Z.z; a[k + 11] = t.z; a[k + 12] = p.O.x; a[k + 13] = p.O.y; a[k + 14] = p.O.z; a[k + 15] = semente;
        }
        public void Dispose() { vb.Dispose(); ib.Dispose(); }
    }

    /// <summary>Câmera, luz e acabamento de um quadro.</summary>
    sealed class Olhar
    {
        public V3 olho, alvo, luz = new V3(-.4, .75, .5), corLuz = new V3(3, 2.8, 2.5), ceu = new V3(.5, .5, .55), solo = new V3(.3, .16, .1), rim = new V3(.5, .4, -.7), corRim = new V3(.5, .55, .7), nevoa;
        public float zoom, meio = .194f, densidade, tamLuz = .16f, forcaSombra = 1, areaSombra = 110, exposicao = 1, foco = 100, abertura, desfoque = 26, saturacao = 1, contraste = .3f, vinheta = .5f, tempo, brilhoCeu = 1; public int cena; public readonly List<float> manchas = new List<float>();
        V3 vx, vy, vz; float lim;
        /// <summary>Prepara o teste de visibilidade, depois de definir olho, alvo e proporção.</summary>
        public void Mirar(float asp) { vz = (alvo - olho).N; vx = V3.Cruz(vz, new V3(0, 1, 0)).N; vy = V3.Cruz(vx, vz); lim = meio * asp; }
        public bool Ve(float x, float y, float z, float raio) { V3 d = new V3(x - olho.x, y - olho.y, z - olho.z); float p = V3.Ponto(d, vz); return p > -raio && Math.Abs(V3.Ponto(d, vx)) < p * lim + raio * 1.4f && Math.Abs(V3.Ponto(d, vy)) < p * meio + raio * 1.2f; }
        public void Mancha(V3 c, float r) { if (manchas.Count < 256) { manchas.Add(c.x); manchas.Add(c.y); manchas.Add(c.z); manchas.Add(r); } }
    }

    sealed class Pintor : IDisposable
    {
        public long triangulos; public readonly Gpu g; public readonly List<Lote> lotes = new List<Lote>(); readonly int w, h, lado; const int Amostras = 4, NumC = 92 + 256;
        Recurso cb, inst, mapa, corMs, profMs, cor, oc1, oc2, meio1, meio2, saida, terra, relevo, folha; int capInst; float[] junto = new float[0]; readonly float[] c = new float[NumC];
        IntPtr vs, vsSombra, vsTela, layout, ps, psPelo, psCeu, psOc, psBorra, psMetade, psDesf, psFim, rNormal, rSombra, pLiga, pLe, pNada, mLiga, mNao, aAniso, aComp, aLin, aPonto;
        public Pintor(Gpu g, int w, int h, string texturas, int ladoSombra)
        {
            this.g = g; this.w = w; this.h = h; lado = ladoSombra; string f = Recursos.Texto("Cena.hlsl"); IntPtr nada; vs = g.ShaderV(f, "Vs", true, out layout); vsSombra = g.ShaderV(f, "VsSombra", false, out nada); vsTela = g.ShaderV(f, "VsTela", false, out nada);
            ps = g.ShaderP(f, "Ps"); psPelo = g.ShaderP(f, "PsPelo"); psCeu = g.ShaderP(f, "PsCeu"); psOc = g.ShaderP(f, "PsOclusao"); psBorra = g.ShaderP(f, "PsBorrar"); psMetade = g.ShaderP(f, "PsMetade"); psDesf = g.ShaderP(f, "PsDesfoque"); psFim = g.ShaderP(f, "PsFinal");
            rNormal = g.EstadoRaster(1, 0, 0); rSombra = g.EstadoRaster(1, 0, 1.2f); pLiga = g.EstadoProf(true, true); pLe = g.EstadoProf(true, false); pNada = g.EstadoProf(false, false); mLiga = g.EstadoMistura(true); mNao = g.EstadoMistura(false);
            aAniso = g.Amostrador(0x55, 1, 1, 4); aComp = g.Amostrador(0x94, 4, 4, 1); aLin = g.Amostrador(0x15, 3, 1, 1); aPonto = g.Amostrador(0, 3, 1, 1);
            cb = g.Dinamico(NumC * 4, 4); mapa = g.Profundidade(lado, lado, 1); corMs = g.Alvo(w, h, Gpu.F16x4, Amostras); profMs = g.Profundidade(w, h, Amostras); cor = g.Alvo(w, h, Gpu.F16x4, 1);
            oc1 = g.Alvo(w / 2, h / 2, Gpu.R8, 1); oc2 = g.Alvo(w / 2, h / 2, Gpu.R8, 1); meio1 = g.Alvo(w / 2, h / 2, Gpu.F16x4, 1); meio2 = g.Alvo(w / 2, h / 2, Gpu.F16x4, 1); saida = g.Alvo(w, h, Gpu.U8x4, 1);
            int tw, th; byte[] a = Recursos.Imagem("parede.jpg", out tw, out th), b = Recursos.Imagem("chao.jpg", out tw, out th); terra = g.Textura(tw, th, true, a, b); a = Recursos.Imagem("parede_relevo.jpg", out tw, out th); b = Recursos.Imagem("chao_relevo.jpg", out tw, out th); relevo = g.Textura(tw, th, false, a, b); a = Recursos.Imagem("folha_recorte.jpg", out tw, out th); folha = g.Textura(tw, th, true, a, a);
        }
        public void Dispose() { foreach (Lote l in lotes) l.Dispose(); foreach (Recurso r in new[] { cb, inst, mapa, corMs, profMs, cor, oc1, oc2, meio1, meio2, saida, terra, relevo, folha }) if (r != null) r.Dispose(); }
        public Lote Novo(Malha m) { Lote l = new Lote(g, m); lock (lotes) lotes.Add(l); return l; }

        void Vet(int k, V3 a, float d) { c[k] = a.x; c[k + 1] = a.y; c[k + 2] = a.z; c[k + 3] = d; }
        public void Quadro(Olhar o, bool naTela)
        {
            // ---- constantes
            V3 cz = (o.olho - o.alvo).N, cx = V3.Cruz(new V3(0, 1, 0), cz).N, cy = V3.Cruz(cz, cx); float asp = w / (float)h, ct = 1 / o.meio, zn = 5, zf = 3000; float[] v = { cx.x, cx.y, cx.z, -V3.Ponto(cx, o.olho), cy.x, cy.y, cy.z, -V3.Ponto(cy, o.olho), cz.x, cz.y, cz.z, -V3.Ponto(cz, o.olho) };
            for (int i = 0; i < 4; i++) { c[i] = v[i] * ct / asp; c[4 + i] = v[4 + i] * ct; c[8 + i] = v[8 + i] * zf / (zn - zf) + (i == 3 ? zn * zf / (zn - zf) : 0); c[12 + i] = -v[8 + i]; }
            V3 lz = o.luz.N, lx = V3.Cruz(new V3(.13, 1, .07), lz).N, ly = V3.Cruz(lz, lx); float S = o.areaSombra, D = o.areaSombra * 1.6f, tex = 2 * S / lado; V3 ce = o.alvo; float ax = (float)Math.Round(V3.Ponto(ce, lx) / tex) * tex, ay = (float)Math.Round(V3.Ponto(ce, ly) / tex) * tex, az = V3.Ponto(ce, lz);
            float[] m = { lx.x / S, lx.y / S, lx.z / S, -ax / S, ly.x / S, ly.y / S, ly.z / S, -ay / S, -lz.x / (2 * D), -lz.y / (2 * D), -lz.z / (2 * D), .5f + az / (2 * D), 0, 0, 0, 1 }; Array.Copy(m, 0, c, 16, 16);
            Vet(32, o.olho, o.tempo); Vet(36, lz, o.tamLuz); Vet(40, o.corLuz, o.forcaSombra); Vet(44, o.ceu, 0); Vet(48, o.solo, 0); Vet(52, o.rim.N, 0); Vet(56, o.corRim, 0); Vet(60, o.nevoa, o.densidade); Vet(64, new V3(o.cena, 2 * S, h), o.meio); Vet(68, new V3(o.foco, o.abertura * h, o.desfoque * h / 1080f), o.exposicao);
            Vet(72, new V3(1f / w, 1f / h, asp), 2 * D); Vet(76, cx, 0); Vet(80, cy, 0); Vet(84, cz, 0); Vet(88, new V3(o.saturacao, o.contraste, o.vinheta), o.manchas.Count / 4); if (o.manchas.Count > 0) o.manchas.CopyTo(c, 92); g.Escrever(cb, c, NumC); g.Constantes(cb); g.Amostradores(aAniso, aComp, aLin, aPonto); g.Misturar(mNao);
            // ---- cópias de cada malha em um só buffer
            int total = 0; triangulos = 0; foreach (Lote l in lotes) { total += l.n; triangulos += (long)l.n * (l.nOpaco + (l.sombra ? (l.magro ?? l).nOpaco : 0) + l.nPelo) / 3; } if (total > capInst) { if (inst != null) inst.Dispose(); capInst = total * 3 / 2 + 64; inst = g.Dinamico(capInst * 64, 1); } if (junto.Length < total * 16) junto = new float[capInst * 16]; int p = 0; foreach (Lote l in lotes) { Array.Copy(l.inst, 0, junto, p, l.n * 16); p += l.n * 16; } g.Escrever(inst, junto, total * 16);
            // ---- sombra
            g.SemTexturas(7); g.Alvos(null, mapa, lado, lado); g.LimparProf(mapa); g.Estados(rSombra, pLiga); g.Shaders(vsSombra, IntPtr.Zero, layout); int k = 0; foreach (Lote l in lotes) { if (l.n > 0 && l.sombra) { Lote m2 = l.magro ?? l; g.Desenhar(m2.vb, Malha.Passo, m2.ib, 0, m2.nOpaco, inst, k, l.n); } k += l.n; }
            // ---- cena
            g.Alvos(corMs, profMs, w, h); g.LimparProf(profMs); g.Texturas(0, terra, relevo, mapa, folha); g.Estados(rNormal, pNada); g.Shaders(vsTela, psCeu, IntPtr.Zero); g.TelaCheia(); g.Estados(rNormal, pLiga); g.Shaders(vs, ps, layout);
            k = 0; foreach (Lote l in lotes) { if (l.n > 0) g.Desenhar(l.vb, Malha.Passo, l.ib, 0, l.nOpaco, inst, k, l.n); k += l.n; } g.Estados(rNormal, pLe); g.Misturar(mLiga); g.Shaders(vs, psPelo, layout); k = 0; foreach (Lote l in lotes) { if (l.n > 0 && l.nPelo > 0) g.Desenhar(l.vb, Malha.Passo, l.ib, l.nOpaco, l.nPelo, inst, k, l.n); k += l.n; }
            g.Misturar(mNao); g.Estados(rNormal, pNada); g.Resolver(cor, corMs);
            // ---- acabamento
            Passo(psOc, oc1, 0, cor, null, null); Passo(psBorra, oc2, 0, cor, null, oc1); Passo(psMetade, meio1, 0, cor, null, oc2); Passo(psDesf, meio2, 0, cor, meio1, oc2); Passo(psFim, naTela ? g.fundo : saida, 0, cor, meio2, oc2); foreach (Lote l in lotes) l.n = 0; o.manchas.Clear();
        }
        void Passo(IntPtr sh, Recurso destino, int nada, Recurso a, Recurso b, Recurso d) { g.SemTexturas(7); g.Alvos(destino, null, destino.w, destino.h); g.Texturas(4, a, b, d); g.Shaders(vsTela, sh, IntPtr.Zero); g.TelaCheia(); }
        /// <summary>Espera a placa terminar, lendo um alvo minúsculo.</summary>
        public void Esperar() { if (espera == null) espera = g.Alvo(4, 4, Gpu.U8x4, 1); g.Limpar(espera, 0, 0, 0, 0); g.Ler(espera); }
        Recurso espera;
        public void Gravar(string arq)
        {
            byte[] v = g.Ler(saida); for (int i = 0; i < v.Length; i += 4) { byte t = v[i]; v[i] = v[i + 2]; v[i + 2] = t; v[i + 3] = 255; }
            using (Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppRgb)) { BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, b.PixelFormat); Marshal.Copy(v, 0, d.Scan0, v.Length); b.UnlockBits(d); b.Save(arq, ImageFormat.Png); }
        }
    }

    static class Recursos
    {
        static Stream Abrir(string nome) { Stream s = typeof(Recursos).Assembly.GetManifestResourceStream(nome); if (s == null) throw new Exception("falta o recurso " + nome); return s; }
        public static string Texto(string nome) { using (StreamReader r = new StreamReader(Abrir(nome), System.Text.Encoding.UTF8)) { char[] c = r.ReadToEnd().ToCharArray(); for (int i = 0; i < c.Length; i++) if (c[i] > 126) c[i] = '?'; return new string(c); } }
        public static byte[] Imagem(string nome, out int w, out int h)
        {
            using (Bitmap b = new Bitmap(Abrir(nome))) { w = b.Width; h = b.Height; BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); byte[] v = new byte[w * h * 4]; Marshal.Copy(d.Scan0, v, 0, v.Length); b.UnlockBits(d); for (int i = 0; i < v.Length; i += 4) { byte t = v[i]; v[i] = v[i + 2]; v[i + 2] = t; } return v; }
        }
    }
}

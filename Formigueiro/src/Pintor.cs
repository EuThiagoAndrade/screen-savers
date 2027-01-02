// Desenha um quadro: sombra, cena em alta faixa de luz, oclusão de canto, foco de lente e acabamento de filme.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace Formigueiro
{
    /// <summary>Anotações de uma linha de trabalho: o que ela quer desenhar. Depois todas são passadas a limpo, sempre na mesma ordem.</summary>
    sealed class Caderno
    {
        [ThreadStatic] public static Caderno Atual; Lote[] quais = new Lote[256]; float[] dados = new float[4096]; int n; public readonly List<float> manchas = new List<float>();
        public int Vaga(Lote l) { if (n == quais.Length) { Array.Resize(ref quais, n * 2); Array.Resize(ref dados, n * 32); } quais[n] = l; return n++ * 16; } public float[] Dados { get { return dados; } }
        public void Passar(Olhar o) { for (int i = 0; i < n; i++) quais[i].Por(dados, i * 16); n = 0; foreach (float m in manchas) if (o.manchas.Count < 256 || o.manchas.Count % 4 != 0) o.manchas.Add(m); manchas.Clear(); }
    }

    /// <summary>Uma malha na placa e as cópias dela neste quadro.</summary>
    sealed class Lote : IDisposable
    {
        public Recurso vb, ib; public int nOpaco, nPelo, n; public float[] inst = new float[16]; public bool sombra = true, alfa, semCor; public int material; public long visto; public long Bytes { get { return vb == null ? 0 : vb.bytes + ib.bytes; } } public Lote magro;   // magro: malha leve que projeta a sombra no lugar desta
        public Lote(Gpu g, Malha m) : this(g, new Pronta(m)) { }
        public Lote(Gpu g, Pronta m) { if (m.miudo == null) return; Subir(g, m.miudo); nOpaco = m.nOpaco; nPelo = m.nPelo; material = m.material; }
        public static int Material(int tipo) { return tipo == 3 || tipo == 4 || tipo == 7 ? 1 : tipo == 5 || tipo == 6 || tipo == 16 ? 2 : tipo == 9 ? 3 : tipo == 8 || tipo == 10 || tipo == 12 ? 4 : 0; }
        public Lote(Gpu g, Pedaco m) { if (m.ni == 0) return; m.Apertar(); Subir(g, m.miudo); nOpaco = m.ni; material = Material(m.tipo); }
        void Subir(Gpu g, Miudo q) { vb = g.Buffer(q.v, q.v.Length, 1); if (q.curto != null) { ib = g.Buffer(q.curto, q.curto.Length * 2, 2); ib.curto = true; } else ib = g.Buffer(q.longo, q.longo.Length * 4, 2); }
        public void Por(Pose p, V3 t, float semente)
        {
            if (vb == null) return; Caderno cad = Caderno.Atual; int k; float[] a; if (cad != null) { k = cad.Vaga(this); a = cad.Dados; } else { if ((n + 1) * 16 > inst.Length) Array.Resize(ref inst, inst.Length * 2); k = n++ * 16; a = inst; } a[k] = p.X.x; a[k + 1] = p.X.y; a[k + 2] = p.X.z; a[k + 3] = t.x; a[k + 4] = p.Y.x; a[k + 5] = p.Y.y; a[k + 6] = p.Y.z; a[k + 7] = t.y;
            a[k + 8] = p.Z.x; a[k + 9] = p.Z.y; a[k + 10] = p.Z.z; a[k + 11] = t.z; a[k + 12] = p.O.x; a[k + 13] = p.O.y; a[k + 14] = p.O.z; a[k + 15] = semente;
        }
        public void Por(float[] q, int ini) { if (vb == null) return; if ((n + 1) * 16 > inst.Length) Array.Resize(ref inst, inst.Length * 2); Array.Copy(q, ini, inst, n++ * 16, 16); }
        public void Dispose() { if (vb != null) vb.Dispose(); if (ib != null) ib.Dispose(); vb = ib = null; nOpaco = nPelo = n = 0; }
    }

    /// <summary>A luz de um lugar: de onde vem, de que cor é e quanto rebate.</summary>
    sealed class Luzes
    {
        public V3 luz = new V3(-.40, .66, .82), corLuz = new V3(2.9, 2.78, 2.6), ceu = new V3(.58, .56, .56), solo = new V3(.24, .135, .095), rim = new V3(.75, .45, .10), corRim = new V3(.95, .93, .93), nevoa = new V3(.012, .005, .003); public float tam = .20f, forca = 1, densidade = .008f;
        public static Luzes Mistura(Luzes a, Luzes b, float t) { return new Luzes { luz = V3.Mix(a.luz.N, b.luz.N, t).N, corLuz = V3.Mix(a.corLuz, b.corLuz, t), ceu = V3.Mix(a.ceu, b.ceu, t), solo = V3.Mix(a.solo, b.solo, t), rim = V3.Mix(a.rim.N, b.rim.N, t).N, corRim = V3.Mix(a.corRim, b.corRim, t), nevoa = V3.Mix(a.nevoa, b.nevoa, t), tam = R.L(a.tam, b.tam, t), forca = R.L(a.forca, b.forca, t), densidade = R.L(a.densidade, b.densidade, t) }; }
    }

    /// <summary>Câmera, luz e acabamento de um quadro.</summary>
    sealed class Olhar
    {
        public V3 olho, alvo; public Luzes dentro = new Luzes(), fora = new Luzes(); public float zoom, meio = .194f, areaSombra = 110, areaFora = 110, exposicao = 1, foco = 100, abertura, desfoque = 26, saturacao = 1, contraste = .3f, vinheta = .5f, tempo; public V3 centroFora; public bool temCentroFora;
        /// <summary>0 só o subsolo, 1 só a superfície, 2 as duas, separadas pela altura do chão.</summary>
        public int zona; public float zona0 = -9, zona1 = -3;
        public float molhado, chuva, agua, seca, estrelas, nuvens, mata = .05f, brilhoSol = 1, neblina = .3f, raioSol = .012f, discoSol, raioLua = .03f, fase, brilhoLua, giroLua; public V3 zenite, horizonte = new V3(.02, .02, .03), arvore, sol = new V3(0, -1, 0), corSol, lua = new V3(0, -1, 0); public readonly List<float> manchas = new List<float>();
        V3 vx, vy, vz; float lim; public float asp = 1.78f;
        /// <summary>Prepara o teste de visibilidade, depois de definir olho, alvo e proporção.</summary>
        public void Mirar(float asp) { this.asp = asp; vz = (alvo - olho).N; vx = V3.Cruz(vz, new V3(0, 1, 0)).N; vy = V3.Cruz(vx, vz); lim = meio * asp; }
        public bool Ve(float x, float y, float z, float raio) { V3 d = new V3(x - olho.x, y - olho.y, z - olho.z); float p = V3.Ponto(d, vz); return p > -raio && Math.Abs(V3.Ponto(d, vx)) < p * lim + raio * 1.4f && Math.Abs(V3.Ponto(d, vy)) < p * meio + raio * 1.2f; }
        /// <summary>Quantos pontos da tela ocupa um milímetro naquele lugar.</summary>
        public float Pontos(V3 p, int altura) { return altura * .5f / (meio * Math.Max(1, V3.Ponto(p - olho, vz))); }
        public float Dist { get { return (alvo - olho).Tam; } }
        /// <summary>O ponto do plano z visto naquele lugar da tela; u e v vão de -1 a 1.</summary>
        public V3 NoPlano(float u, float v, float z) { V3 d = vz + vx * (u * lim) + vy * (v * meio); float k = Math.Abs(d.z) < 1e-4f ? 1e4f : (z - olho.z) / d.z; if (k < 0) k = 1e4f; return olho + d * k; }
        public void Mancha(V3 c, float r) { Caderno cad = Caderno.Atual; if (cad != null) { cad.manchas.Add(c.x); cad.manchas.Add(c.y); cad.manchas.Add(c.z); cad.manchas.Add(r); return; } if (manchas.Count < 256) { manchas.Add(c.x); manchas.Add(c.y); manchas.Add(c.z); manchas.Add(r); } }
    }

    sealed class Pintor : IDisposable
    {
        public long triangulos; public readonly Gpu g; public readonly List<Lote> lotes = new List<Lote>(); public int w, h; public readonly bool economico; readonly int lado; readonly int amostras; const int Manchas = 184, NumC = Manchas + 256;
        Recurso cb, inst, mapa, mapa2, corMs, profMs, cor, oc1, oc2, meio1, meio2, pronto, anterior, saida, terra, relevo, folha, madeira, placa, texto; int capInst; float[] junto = new float[0]; readonly float[] c = new float[NumC]; public bool temAnterior; public int wTexto, hTexto;
        readonly IntPtr[] psMat = new IntPtr[5]; IntPtr vs, vsSombra, vsSombra2, vsTela, layout, ps, psPelo, psAlfa, psCeu, psOc, psBorra, psMetade, psDesf, psFim, psComp, rNormal, rSombra, pLiga, pLe, pNada, mLiga, mNao, aAniso, aComp, aLin, aPonto;
        public static readonly string[] Entradas = { "Vs", "VsSombra", "VsSombra2", "VsTela", "PsCorpo", "PsPelo", "PsAlfa", "PsCeu", "PsOclusao", "PsBorrar", "PsMetade", "PsDesfoque", "PsFinal", "PsComp", "PsSolo", "PsPlanta", "PsFungo", "PsMiudo" };
        /// <summary>Shaders por nome de entrada, já compilados quando o programa os traz.</summary>
        public static byte[] Shader(string entrada, bool eco)
        {
            string fonte = (eco ? "#define ECO\n" : "") + Recursos.Texto("Cena.hlsl"), nome = (eco ? "eco-" : "") + entrada + "-" + Marca(fonte) + ".cso"; byte[] b = Recursos.Bytes(nome); if (b != null) return b;
#if SIMULADOR
            string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shaders"), arq = Path.Combine(pasta, nome); if (File.Exists(arq)) return File.ReadAllBytes(arq); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); b = Gpu.Codigo(fonte, entrada, entrada.StartsWith("Vs") ? "vs_4_0" : "ps_4_0"); Directory.CreateDirectory(pasta); File.WriteAllBytes(arq, b); if (w.ElapsedMilliseconds > 900) Console.WriteLine("  shader " + entrada + ": " + w.ElapsedMilliseconds + " ms"); return b;
#else
            return Gpu.Codigo(fonte, entrada, entrada.StartsWith("Vs") ? "vs_4_0" : "ps_4_0");
#endif
        }
        /// <summary>Se o programa traz compilados todos os shaders do Cena.hlsl atual.</summary>
        public static bool ShadersProntos() { string f = Recursos.Texto("Cena.hlsl"); foreach (string e in Entradas) foreach (bool eco in new[] { false, true }) if (Recursos.Bytes((eco ? "eco-" : "") + e + "-" + Marca((eco ? "#define ECO\n" : "") + f) + ".cso") == null) return false; return true; }
        public static string Marca(string s) { uint a = 2166136261; foreach (char x in s) if (x != 13) a = (a ^ x) * 16777619; return a.ToString("x8"); }

        public Pintor(Gpu g, int w, int h, bool economico)
        {
            this.g = g; this.economico = economico; lado = economico ? 2048 : 3072; amostras = economico && g.semPlaca ? 1 : economico ? 2 : 4; byte[][] cod = new byte[Entradas.Length][]; System.Threading.Tasks.Parallel.For(0, cod.Length, i => { cod[i] = Shader(Entradas[i], economico); }); IntPtr nada; vs = g.ShaderV(cod[0], true, out layout); vsSombra = g.ShaderV(cod[1], false, out nada); vsSombra2 = g.ShaderV(cod[2], false, out nada); vsTela = g.ShaderV(cod[3], false, out nada);
            ps = g.ShaderP(cod[4]); psPelo = g.ShaderP(cod[5]); psAlfa = g.ShaderP(cod[6]); psCeu = g.ShaderP(cod[7]); psOc = g.ShaderP(cod[8]); psBorra = g.ShaderP(cod[9]); psMetade = g.ShaderP(cod[10]); psDesf = g.ShaderP(cod[11]); psFim = g.ShaderP(cod[12]); psComp = g.ShaderP(cod[13]); for (int i = 0; i < 4; i++) psMat[i + 1] = g.ShaderP(cod[14 + i]); psMat[0] = ps;
            rNormal = g.EstadoRaster(1, 0, 0); rSombra = g.EstadoRaster(1, 0, 1.2f); pLiga = g.EstadoProf(true, true); pLe = g.EstadoProf(true, false); pNada = g.EstadoProf(false, false); mLiga = g.EstadoMistura(true); mNao = g.EstadoMistura(false);
            aAniso = g.Amostrador(0x55, 1, 1, economico ? 2u : 4u); aComp = g.Amostrador(0x94, 4, 4, 1); aLin = g.Amostrador(0x15, 3, 1, 1); aPonto = g.Amostrador(0, 3, 1, 1); cb = g.Dinamico(NumC * 4, 4); mapa = g.Profundidade(lado, lado, 1); mapa2 = g.Profundidade(lado, lado, 1);
            string[] nomes = { "parede", "chao", "fungo", "parede_relevo", "chao_relevo", "fungo_relevo", "folha_recorte", "madeira" }; byte[][] px = new byte[8][]; int[] tw = new int[8], th = new int[8]; System.Threading.Tasks.Parallel.For(0, 8, i => { px[i] = Recursos.Imagem(nomes[i] + ".jpg", out tw[i], out th[i]); });
            terra = g.Textura(tw[0], th[0], true, px[0], px[1], px[2]); relevo = g.Textura(tw[3], th[3], false, px[3], px[4], px[5]); folha = g.Textura(tw[6], th[6], true, px[6], px[6]); madeira = g.Textura(tw[7], th[7], true, px[7], px[7]); Placa(4, 4, new byte[64]); Alvos(w, h);
        }
        void Alvos(int w, int h)
        {
            this.w = w; this.h = h; corMs = g.Alvo(w, h, Gpu.F16x4, amostras); profMs = g.Profundidade(w, h, amostras); if (amostras > 1) cor = g.Alvo(w, h, Gpu.F16x4, 1);
            int mw = Math.Max(1, w / 2), mh = Math.Max(1, h / 2); oc1 = g.Alvo(mw, mh, Gpu.R8, 1); oc2 = g.Alvo(mw, mh, Gpu.R8, 1); meio1 = g.Alvo(mw, mh, Gpu.F16x4, 1); meio2 = g.Alvo(mw, mh, Gpu.F16x4, 1); pronto = g.Alvo(w, h, Gpu.U10x3, 1); anterior = g.Alvo(w, h, Gpu.U10x3, 1); saida = g.Alvo(w, h, Gpu.U8x4, 1); temAnterior = limpou = false;
        }
        Recurso[] DaTela { get { return new[] { corMs, profMs, amostras > 1 ? cor : null, oc1, oc2, meio1, meio2, pronto, anterior, saida }; } }
        public void Redimensionar(int w, int h) { if (w == this.w && h == this.h) return; g.SemTexturas(10); foreach (Recurso r in DaTela) if (r != null) r.Dispose(); g.Redimensionar(w, h); Alvos(w, h); }
        public void Dispose() { lock (lotes) foreach (Lote l in lotes) l.Dispose(); foreach (Recurso r in DaTela) if (r != null) r.Dispose(); foreach (Recurso r in new[] { cb, inst, mapa, mapa2, terra, relevo, folha, madeira, placa, texto, espera }) if (r != null) r.Dispose(); }
#if SIMULADOR
        public int Malhas { get { lock (lotes) return lotes.Count; } }
#endif
        public Lote Novo(Malha m) { Lote l = new Lote(g, m) { visto = vez }; lock (lotes) lotes.Add(l); return l; }
        public Lote Novo(Pronta m) { Lote l = new Lote(g, m) { visto = vez }; lock (lotes) lotes.Add(l); return l; }
        public Lote Novo(Pedaco m) { Lote l = new Lote(g, m) { visto = vez }; lock (lotes) lotes.Add(l); return l; }
        public void Tirar(Lote l) { if (l == null) return; lock (lotes) lotes.Remove(l); l.Dispose(); }
        /// <summary>A gravação da plaquinha: vermelho é o fundo do sulco; verde e azul, a inclinação das bordas.</summary>
        public void Placa(int w, int h, byte[] rgba) { Recurso n = g.Textura(w, h, false, rgba, rgba); if (placa != null) placa.Dispose(); placa = n; }
        public void Texto(int w, int h, byte[] rgba) { Recurso n = g.Textura(w, h, false, rgba, rgba, true); if (texto != null) texto.Dispose(); texto = n; wTexto = w; hTexto = h; }

        void Vet(int k, V3 a, float d) { c[k] = a.x; c[k + 1] = a.y; c[k + 2] = a.z; c[k + 3] = d; }
        void Por(int k, Luzes l) { Vet(k, l.luz.N, l.tam); Vet(k + 4, l.corLuz, l.forca); Vet(k + 8, l.ceu, 0); Vet(k + 12, l.solo, 0); Vet(k + 16, l.rim.N, 0); Vet(k + 20, l.corRim, 0); Vet(k + 24, l.nevoa, l.densidade); }
        void Sombra(int k, V3 luz, V3 centro, float S, float D)
        {
            V3 lz = luz.N, lx = V3.Cruz(new V3(.13, 1, .07), lz).N, ly = V3.Cruz(lz, lx); float tex = 2 * S / lado, ax = (float)Math.Round(V3.Ponto(centro, lx) / tex) * tex, ay = (float)Math.Round(V3.Ponto(centro, ly) / tex) * tex, az = V3.Ponto(centro, lz);
            float[] m = { lx.x / S, lx.y / S, lx.z / S, -ax / S, ly.x / S, ly.y / S, ly.z / S, -ay / S, -lz.x / (2 * D), -lz.y / (2 * D), -lz.z / (2 * D), .5f + az / (2 * D), 0, 0, 0, 1 }; Array.Copy(m, 0, c, k, 16);
        }
        /// <summary>Pinta a cena inteira em um quadro intermediário. Mostrar ou Gravar vem depois.</summary>
        public long vez;   // quantos quadros já foram pintados
        bool limpou;   // sem placa de vídeo, sombras, oclusão e desfoque ficam de fora
        public static int Pula = 0;   // só para medir: 1 sombras, 2 cena, 4 oclusão, 8 desfoque, 16 formigas
        public void Quadro(Olhar o)
        {
            vez++;
            int pula = Pula | (g.semPlaca ? 13 : 0); if (g.semPlaca && !limpou) { limpou = true; g.Limpar(oc2, 1, 1, 1, 1); g.Limpar(meio2, 0, 0, 0, 0); }
            // ---- constantes
            float dist = o.Dist, zn = Math.Max(1.2f, dist * .06f), zf = dist * 2.2f + 2600; V3 cz = (o.olho - o.alvo).N, cx = V3.Cruz(new V3(0, 1, 0), cz).N, cy = V3.Cruz(cz, cx); float asp = w / (float)h, ct = 1 / o.meio; float[] v = { cx.x, cx.y, cx.z, -V3.Ponto(cx, o.olho), cy.x, cy.y, cy.z, -V3.Ponto(cy, o.olho), cz.x, cz.y, cz.z, -V3.Ponto(cz, o.olho) };
            for (int i = 0; i < 4; i++) { c[i] = v[i] * ct / asp; c[4 + i] = v[4 + i] * ct; c[8 + i] = v[8 + i] * zf / (zn - zf) + (i == 3 ? zn * zf / (zn - zf) : 0); c[12 + i] = -v[8 + i]; }
            float S = o.areaSombra, D = S * 1.6f, S2 = o.areaFora, D2 = S2 * 1.8f; Sombra(16, o.dentro.luz, o.alvo, S, D); Sombra(92, o.fora.luz, o.temCentroFora ? o.centroFora : o.alvo, S2, D2);
            Vet(32, o.olho, o.tempo); Por(36, o.dentro); Por(108, o.fora); Vet(64, new V3(0, 2 * S, h), o.meio); Vet(68, new V3(o.foco, o.abertura * h, o.desfoque * h / 1080f), o.exposicao); Vet(72, new V3(1f / w, 1f / h, asp), 2 * D); Vet(76, cx, 0); Vet(80, cy, 0); Vet(84, cz, 0); Vet(88, new V3(o.saturacao, o.contraste, o.vinheta), o.manchas.Count / 4);
            Vet(136, new V3(o.zona0, o.zona1, o.zona == 2 ? 1 : 0), o.zona == 1 ? 1 : 0); Vet(140, new V3(o.molhado, o.chuva, o.agua), o.seca); Vet(144, new V3(2 * S2, 2 * D2, o.estrelas), o.nuvens); Vet(148, o.zenite, o.mata); Vet(152, o.horizonte, o.brilhoSol); Vet(156, o.arvore, o.neblina); Vet(160, o.sol.N, o.raioSol); Vet(164, o.corSol, o.discoSol); Vet(168, o.lua.N, o.raioLua); Vet(172, new V3(o.fase, o.brilhoLua, o.giroLua), 0); Vet(176, new V3(0, 1, 0), 1);
            if (o.manchas.Count > 0) o.manchas.CopyTo(c, Manchas); g.Escrever(cb, c, NumC); g.Constantes(cb); g.Amostradores(aAniso, aComp, aLin, aPonto); g.Misturar(mNao);
            // ---- cópias de cada malha em um só buffer
            List<Lote> usa = new List<Lote>(); lock (lotes) foreach (Lote l in lotes) if (l.n > 0 && l.vb != null) usa.Add(l); else l.n = 0; int total = 0; triangulos = 0; foreach (Lote l in usa) { l.visto = vez; total += l.n; triangulos += (long)l.n * (l.nOpaco + (l.sombra ? (l.magro ?? l).nOpaco : 0) + l.nPelo) / 3; } if (total > capInst || inst == null) { if (inst != null) inst.Dispose(); capInst = total * 3 / 2 + 64; inst = g.Dinamico(capInst * 64, 1); } if (junto.Length < total * 16) junto = new float[capInst * 16]; int p = 0; foreach (Lote l in usa) { Array.Copy(l.inst, 0, junto, p, l.n * 16); p += l.n * 16; } g.Escrever(inst, junto, total * 16);
            // ---- sombras
            g.SemTexturas(10); int k; for (int z = 0; z < 2; z++) { Recurso mp = z == 0 ? mapa : mapa2; g.Alvos(null, mp, lado, lado); g.LimparProf(mp); if (o.zona == 1 - z || (pula & 1) != 0) continue; g.Estados(rSombra, pLiga); g.Shaders(z == 0 ? vsSombra : vsSombra2, IntPtr.Zero, layout); k = 0; foreach (Lote l in usa) { if (l.sombra && !l.alfa) { Lote m2 = l.magro ?? l; if (m2.vb != null) g.Desenhar(m2.vb, Miudo.Passo, m2.ib, 0, m2.nOpaco, inst, k, l.n); } k += l.n; } }
            // ---- cena
            g.Alvos(corMs, profMs, w, h); g.LimparProf(profMs); g.Texturas(0, terra, relevo, mapa, folha); g.Texturas(7, mapa2, madeira, placa); g.Estados(rNormal, pNada); g.Shaders(vsTela, psCeu, IntPtr.Zero); g.TelaCheia(); g.Estados(rNormal, pLiga); 
            // a terra passa duas vezes: primeiro só a distância, para nunca pintar o que ficará escondido
            if ((Pula & 16) == 0 && !g.semPlaca) { g.Shaders(vs, IntPtr.Zero, layout); k = 0; foreach (Lote l in usa) { if (!l.alfa && !l.semCor && l.material == 1) g.Desenhar(l.vb, Miudo.Passo, l.ib, 0, l.nOpaco, inst, k, l.n); k += l.n; } }
            for (int mt = 0; mt < 5; mt++) { if ((Pula >> 8 & 1 << mt) != 0) continue; bool ligou = false; k = 0; foreach (Lote l in usa) { if (!l.alfa && !l.semCor && l.material == mt) { if (!ligou) { g.Shaders(vs, psMat[mt], layout); ligou = true; } g.Desenhar(l.vb, Miudo.Passo, l.ib, 0, l.nOpaco, inst, k, l.n); } k += l.n; } }
            g.Estados(rNormal, pLe); g.Misturar(mLiga); g.Shaders(vs, psPelo, layout); k = 0; foreach (Lote l in usa) { if (!l.alfa && l.nPelo > 0) g.Desenhar(l.vb, Miudo.Passo, l.ib, l.nOpaco, l.nPelo, inst, k, l.n); k += l.n; }
            g.Shaders(vs, psAlfa, layout); k = 0; foreach (Lote l in usa) { if (l.alfa) g.Desenhar(l.vb, Miudo.Passo, l.ib, 0, l.nOpaco, inst, k, l.n); k += l.n; } g.Misturar(mNao); g.Estados(rNormal, pNada); Recurso q = corMs; if (amostras > 1) { g.Resolver(cor, corMs); q = cor; }
            // ---- acabamento
            if ((pula & 4) == 0) { Passo(psOc, oc1, q, null, null); Passo(psBorra, oc2, q, null, oc1); } if ((pula & 8) == 0) { Passo(psMetade, meio1, q, null, oc2); Passo(psDesf, meio2, q, meio1, oc2); } Passo(psFim, pronto, q, meio2, oc2); foreach (Lote l in usa) l.n = 0; o.manchas.Clear();
        }
#if SIMULADOR
        /// <summary>Triângulos por material: cena, sombra, pelos e cópias, em milhares.</summary>
        public string Contas() { long[,] q = new long[6, 4]; int[] nl = new int[6]; lock (lotes) foreach (Lote l in lotes) if (l.n > 0 && l.vb != null) { int m = l.alfa ? 5 : l.material; q[m, 0] += (long)l.n * l.nOpaco / 3; if (l.sombra && !l.alfa) q[m, 1] += (long)l.n * (l.magro ?? l).nOpaco / 3; q[m, 2] += (long)l.n * l.nPelo / 3; q[m, 3] += l.n; nl[m]++; } string s = ""; string[] nome = { "corpo", "solo", "planta", "fungo", "miúdo", "alfa" }; for (int m = 0; m < 6; m++) s += "   " + nome[m] + " " + q[m, 0] / 1000 + "+" + q[m, 1] / 1000 + "+" + q[m, 2] / 1000 + " (" + q[m, 3] + " em " + nl[m] + ")"; List<Lote> v = new List<Lote>(lotes); v.Sort(delegate(Lote x, Lote y) { return ((long)y.n * (y.nOpaco + y.nPelo)).CompareTo((long)x.n * (x.nOpaco + x.nPelo)); }); s += "\n   maiores:"; for (int i = 0; i < 14; i++) s += " " + v[i].material + ":" + v[i].n + "x" + v[i].nOpaco / 3 + "+" + v[i].nPelo / 3 + "/" + (v[i].magro == null ? 0 : v[i].magro.nOpaco / 3); return s; }
#endif
        /// <summary>Esquece o que foi montado, sem pintar.</summary>
        public void Descartar(Olhar o) { vez++; lock (lotes) foreach (Lote l in lotes) { if (l.n > 0) l.visto = vez; l.n = 0; } o.manchas.Clear(); }
        /// <summary>Guarda o quadro atual, para a próxima cena surgir por cima dele.</summary>
        public void GuardarAnterior() { Recurso t = anterior; anterior = pronto; pronto = t; temAnterior = true; }
        /// <summary>Leva o quadro pronto à tela ou à imagem. antigo: quanto ainda se vê da cena anterior. preto: 0 apaga tudo.</summary>
        public void Mostrar(bool naTela, float tempo, float antigo, float brilho, float textoAlfa, float preto, float x, float y)
        {
            Recurso d = naTela ? g.fundo : saida; if (!temAnterior) antigo = 0; Vet(32, new V3(0, 0, 0), tempo); Vet(176, new V3(antigo, brilho, texto == null ? 0 : textoAlfa), preto); Vet(180, new V3(x, y, wTexto / (float)w), hTexto / (float)h); g.Escrever(cb, c, NumC); g.Constantes(cb); g.Amostradores(aAniso, aComp, aLin, aPonto); g.Misturar(mNao); g.Estados(rNormal, pNada); g.SemTexturas(10); g.Alvos(d, null, w, h); g.Texturas(4, pronto, anterior, texto); g.Shaders(vsTela, psComp, IntPtr.Zero); g.TelaCheia(); g.SemTexturas(10);
        }
        /// <summary>A mesma imagem em outra janela, inteira e centrada, com o que sobrar em preto. Vale logo depois de Mostrar.</summary>
        public void Repetir(Gpu.Vidro v) { float k = Math.Min(v.fundo.w / (float)w, v.fundo.h / (float)h); int lw = (int)(w * k), lh = (int)(h * k); g.SemTexturas(10); g.Limpar(v.fundo, 0, 0, 0, 1); g.Janelinha(v.fundo, (v.fundo.w - lw) / 2, (v.fundo.h - lh) / 2, lw, lh); g.Texturas(4, pronto, anterior, texto); g.Shaders(vsTela, psComp, IntPtr.Zero); g.TelaCheia(); g.SemTexturas(10); g.Apresentar(v); }
        void Passo(IntPtr sh, Recurso destino, Recurso a, Recurso b, Recurso d) { g.SemTexturas(10); g.Alvos(destino, null, destino.w, destino.h); g.Texturas(4, a, b, d); g.Shaders(vsTela, sh, IntPtr.Zero); g.TelaCheia(); }
        /// <summary>Espera a placa terminar, lendo um alvo minúsculo.</summary>
        public void Esperar() { if (espera == null) espera = g.Alvo(4, 4, Gpu.U8x4, 1); g.Limpar(espera, 0, 0, 0, 0); g.Ler(espera); }
        Recurso espera;
        public byte[] Imagem() { byte[] v = g.Ler(saida); for (int i = 0; i < v.Length; i += 4) { byte t = v[i]; v[i] = v[i + 2]; v[i + 2] = t; v[i + 3] = 255; } return v; }
        public Bitmap Foto() { byte[] v = Imagem(); Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppRgb); BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, b.PixelFormat); Marshal.Copy(v, 0, d.Scan0, v.Length); b.UnlockBits(d); return b; }
        public void Gravar(string arq) { using (Bitmap b = Foto()) { b.Save(arq, arq.EndsWith(".jpg") ? ImageFormat.Jpeg : ImageFormat.Png); } }
    }

    static class Recursos
    {
        static Stream Abrir(string nome) { Stream s = typeof(Recursos).Assembly.GetManifestResourceStream(nome); if (s == null) throw new Exception("falta o recurso " + nome); return s; }
        public static byte[] Bytes(string nome) { using (Stream s = typeof(Recursos).Assembly.GetManifestResourceStream(nome)) { if (s == null) return null; byte[] b = new byte[s.Length]; int n = 0; while (n < b.Length) { int k = s.Read(b, n, b.Length - n); if (k <= 0) break; n += k; } return b; } }
        public static string Texto(string nome) { using (StreamReader r = new StreamReader(Abrir(nome), System.Text.Encoding.UTF8)) { char[] c = r.ReadToEnd().ToCharArray(); for (int i = 0; i < c.Length; i++) if (c[i] > 126) c[i] = '?'; return new string(c); } }
        public static byte[] Imagem(string nome, out int w, out int h)
        {
            using (Bitmap b = new Bitmap(Abrir(nome))) { w = b.Width; h = b.Height; BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); byte[] v = new byte[w * h * 4]; Marshal.Copy(d.Scan0, v, 0, v.Length); b.UnlockBits(d); for (int i = 0; i < v.Length; i += 4) { byte t = v[i]; v[i] = v[i + 2]; v[i + 2] = t; } return v; }
        }
    }
}

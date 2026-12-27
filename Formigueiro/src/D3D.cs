// Acesso ao Direct3D 11 que já vem no Windows, sem biblioteca externa.
// Cada método COM é chamado pela posição na tabela da interface; as posições estão em d3d11.h.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Formigueiro
{
    /// <summary>Um recurso de vídeo com as vistas que ele precisar.</summary>
    sealed class Recurso : IDisposable
    {
        public IntPtr res, srv, rtv, dsv; public int w, h, formato, bytes; public bool curto; public Recurso Copia() { return (Recurso)MemberwiseClone(); }
        public void Dispose() { Gpu.Soltar(ref srv); Gpu.Soltar(ref rtv); Gpu.Soltar(ref dsv); Gpu.Soltar(ref res); }
    }

    sealed class FalhaVideo : Exception { public readonly int codigo; public FalhaVideo(int c, string m) : base(m) { codigo = c; } }

    sealed unsafe class Gpu : IDisposable
    {
        // ------------------------------------------------------------ estruturas
        [StructLayout(LayoutKind.Sequential)] struct DescBuffer { public uint bytes; public int uso; public uint ligar, cpu, misc, passo; }
        [StructLayout(LayoutKind.Sequential)] struct DescTex { public uint w, h, mips, camadas; public int formato; public uint amostras, qualidade; public int uso; public uint ligar, cpu, misc; }
        [StructLayout(LayoutKind.Sequential)] struct DadosSub { public IntPtr p; public uint linha, fatia; }
        [StructLayout(LayoutKind.Sequential)] struct DescVista { public int formato, dimensao; public uint a, b, c, d; }
        [StructLayout(LayoutKind.Sequential)] struct Mapa { public IntPtr p; public uint linha, fatia; }
        [StructLayout(LayoutKind.Sequential)] struct Elemento { public IntPtr nome; public uint indice; public int formato; public uint trilho, desloca; public int classe; public uint passo; }
        [StructLayout(LayoutKind.Sequential)] struct Porta { public float x, y, w, h, min, max; }
        [StructLayout(LayoutKind.Sequential)] struct DescRaster { public int preencher, corte, frenteCcw, vies; public float viesMax, viesIncl; public int recorteZ, tesoura, multi, linha; }
        [StructLayout(LayoutKind.Sequential)] struct DescProf { public int liga, escreve, func, est; public byte r, w; public fixed int ops[8]; }
        [StructLayout(LayoutKind.Sequential)] struct DescAmostra { public int filtro, u, v, w; public float vies; public uint aniso; public int comp; public fixed float borda[4]; public float min, max; }
        [StructLayout(LayoutKind.Sequential)] struct DescMistura { public int a2c, indep; public fixed int alvos[64]; }
        [StructLayout(LayoutKind.Sequential)]
        struct DescTroca { public uint w, h, hzN, hzD; public int formato, varredura, escala; public uint amostras, qualidade; public uint uso, buffers; public IntPtr janela; public int emJanela, efeito; public uint flags; }

        // ------------------------------------------------------------ importações
        [DllImport("d3d11.dll")] static extern int D3D11CreateDevice(IntPtr a, int tipo, IntPtr sw, uint flags, int[] niveis, uint n, uint sdk, out IntPtr dev, out int nivel, out IntPtr ctx);
        [DllImport("d3d11.dll")] static extern int D3D11CreateDeviceAndSwapChain(IntPtr a, int tipo, IntPtr sw, uint flags, int[] niveis, uint n, uint sdk, ref DescTroca d, out IntPtr sc, out IntPtr dev, out int nivel, out IntPtr ctx);
        [DllImport("d3dcompiler_47.dll", CharSet = CharSet.Ansi)] static extern int D3DCompile(byte[] src, IntPtr n, string nome, IntPtr def, IntPtr inc, string entrada, string alvo, uint f1, uint f2, out IntPtr codigo, out IntPtr erro);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate uint DSolta(IntPtr t);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate IntPtr DPonteiro(IntPtr t);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DCria3(IntPtr t, void* d, void* ini, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DCriaVista(IntPtr t, IntPtr res, void* d, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DCriaLayout(IntPtr t, void* e, uint n, IntPtr cod, IntPtr tam, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DCriaShader(IntPtr t, IntPtr cod, IntPtr tam, IntPtr liga, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DCriaEstado(IntPtr t, void* d, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DConjunto(IntPtr t, uint ini, uint n, IntPtr* v);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DShader(IntPtr t, IntPtr s, IntPtr i, uint n);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DDesenha(IntPtr t, uint n, uint ini);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DDesenhaInst(IntPtr t, uint n, uint inst, uint ini, int basev, uint iniInst);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DMapa(IntPtr t, IntPtr r, uint sub, int tipo, uint flags, out Mapa m);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DDesmapa(IntPtr t, IntPtr r, uint sub);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DUm(IntPtr t, IntPtr a);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DVb(IntPtr t, uint ini, uint n, IntPtr* b, uint* passo, uint* desl);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DIb(IntPtr t, IntPtr b, int f, uint desl);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DTopo(IntPtr t, int topo);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DAlvos(IntPtr t, uint n, IntPtr* v, IntPtr d);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DMistura(IntPtr t, IntPtr b, float* f, uint m);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DProf(IntPtr t, IntPtr d, uint r);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DPortas(IntPtr t, uint n, Porta* p);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DCopia(IntPtr t, IntPtr d, IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DAtualiza(IntPtr t, IntPtr r, uint sub, IntPtr caixa, void* p, uint linha, uint fatia);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DLimpaCor(IntPtr t, IntPtr v, float* c);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DLimpaProf(IntPtr t, IntPtr v, uint f, float z, byte e);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DResolve(IntPtr t, IntPtr d, uint sd, IntPtr o, uint so, int f);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DApresenta(IntPtr t, uint sinc, uint f);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DRedimensiona(IntPtr t, uint n, uint w, uint h, int f, uint flags);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DPegaBuffer(IntPtr t, uint i, ref Guid g, out IntPtr o);

        static T Fn<T>(IntPtr obj, int posicao) where T : class { IntPtr* tabela = *(IntPtr**)obj; return (T)(object)Marshal.GetDelegateForFunctionPointer(tabela[posicao], typeof(T)); }
        public static void Soltar(ref IntPtr p) { if (p != IntPtr.Zero) { Fn<DSolta>(p, 2)(p); p = IntPtr.Zero; } }
        static void Ok(int hr, string onde) { if (hr < 0) throw new FalhaVideo(hr, "Direct3D: " + onde + " falhou (0x" + hr.ToString("X8") + ")"); }

        public const int F16x4 = 10, U10x3 = 24, F32x4 = 2, F32x3 = 6, F32x2 = 16, U8x4 = 28, U8x4Srgb = 29, F32 = 41, D32 = 40, R32Livre = 39, R8 = 61, F16x2 = 34, U32Indice = 42;

        IntPtr dev, ctx, troca; public Recurso fundo; public string placa; public bool semPlaca, perdida;
        DDesenhaInst fDesenha; DDesenha fDesenhaSimples; DMapa fMapa; DDesmapa fDesmapa; DConjunto fVsCb, fPsCb, fPsSrv, fPsSam; DShader fVs, fPs; DVb fVb; DIb fIb; DUm fLayout; DTopo fTopo; DAlvos fAlvos;
        DMistura fMistura; DProf fProf; DUm fRaster; DPortas fPortas; DLimpaCor fLimpaCor; DLimpaProf fLimpaProf; DResolve fResolve; DCopia fCopia; DApresenta fApresenta; DAtualiza fAtualiza; DUm fMips;
        readonly List<IntPtr> soltos = new List<IntPtr>();

        public Gpu(IntPtr janela, int w, int h, bool semPlaca)
        {
            int[] niveis = { 0xb000, 0xa100, 0xa000 }; int nivel = 0, hr = -1; if (Environment.GetEnvironmentVariable("FORMIGUEIRO_SEM_PLACA") == "1") semPlaca = true;
            for (int t = semPlaca ? 1 : 0; t < 2 && hr < 0; t++)
            {
                int tipo = t == 0 ? 1 : 5; this.semPlaca = t == 1; if (janela == IntPtr.Zero) { hr = D3D11CreateDevice(IntPtr.Zero, tipo, IntPtr.Zero, 0, niveis, 3, 7, out dev, out nivel, out ctx); continue; }
                foreach (int efeito in new[] { 4, 3, 0 }) { DescTroca d = new DescTroca { w = (uint)w, h = (uint)h, formato = U8x4, amostras = 1, uso = 0x20, buffers = efeito == 0 ? 1u : 2u, janela = janela, emJanela = 1, efeito = efeito }; hr = D3D11CreateDeviceAndSwapChain(IntPtr.Zero, tipo, IntPtr.Zero, 0, niveis, 3, 7, ref d, out troca, out dev, out nivel, out ctx); if (hr >= 0) break; }
            }
            Ok(hr, "criar dispositivo"); if (troca != IntPtr.Zero) { PegarTela(w, h); fApresenta = Fn<DApresenta>(troca, 8); }
            placa = "nivel 0x" + nivel.ToString("X");
            fVsCb = Fn<DConjunto>(ctx, 7); fPsSrv = Fn<DConjunto>(ctx, 8); fPs = Fn<DShader>(ctx, 9); fPsSam = Fn<DConjunto>(ctx, 10); fVs = Fn<DShader>(ctx, 11); fDesenhaSimples = Fn<DDesenha>(ctx, 13);
            fMapa = Fn<DMapa>(ctx, 14); fDesmapa = Fn<DDesmapa>(ctx, 15); fPsCb = Fn<DConjunto>(ctx, 16); fLayout = Fn<DUm>(ctx, 17); fVb = Fn<DVb>(ctx, 18); fIb = Fn<DIb>(ctx, 19); fDesenha = Fn<DDesenhaInst>(ctx, 20);
            fTopo = Fn<DTopo>(ctx, 24); fAlvos = Fn<DAlvos>(ctx, 33); fMistura = Fn<DMistura>(ctx, 35); fProf = Fn<DProf>(ctx, 36); fRaster = Fn<DUm>(ctx, 43); fPortas = Fn<DPortas>(ctx, 44); fCopia = Fn<DCopia>(ctx, 47);
            fAtualiza = Fn<DAtualiza>(ctx, 48); fLimpaCor = Fn<DLimpaCor>(ctx, 50); fLimpaProf = Fn<DLimpaProf>(ctx, 53); fMips = Fn<DUm>(ctx, 54); fResolve = Fn<DResolve>(ctx, 57);
        }
        void PegarTela(int w, int h) { Guid g = new Guid("6f15aaf2-d208-4e89-9ab4-489535d34f9c"); fundo = new Recurso { w = w, h = h, formato = U8x4 }; Ok(Fn<DPegaBuffer>(troca, 9)(troca, 0, ref g, out fundo.res), "pegar a tela"); Ok(Fn<DCriaVista>(dev, 9)(dev, fundo.res, null, out fundo.rtv), "vista da tela"); }
        public void Redimensionar(int w, int h) { if (troca == IntPtr.Zero) return; IntPtr z = IntPtr.Zero; fAlvos(ctx, 0, &z, IntPtr.Zero); fundo.Dispose(); Ok(Fn<DRedimensiona>(troca, 13)(troca, 0, (uint)w, (uint)h, 0, 0), "redimensionar"); PegarTela(w, h); }
        /// <summary>Outra janela que recebe a mesma imagem. Devolve a tela dela.</summary>
        public Vidro Outra(IntPtr janela, int w, int h)
        {
            Guid ig = new Guid("7b7166ec-21c7-44ae-b21a-c9ae321ae369"), it = new Guid("6f15aaf2-d208-4e89-9ab4-489535d34f9c"); IntPtr fab, o = IntPtr.Zero; Ok(Fn<DAcha>(troca, 6)(troca, ref ig, out fab), "fábrica"); int hr = -1; try { foreach (int efeito in new[] { 4, 3, 0 }) { DescTroca d = new DescTroca { w = (uint)w, h = (uint)h, formato = U8x4, amostras = 1, uso = 0x20, buffers = efeito == 0 ? 1u : 2u, janela = janela, emJanela = 1, efeito = efeito }; hr = Fn<DCriaTroca>(fab, 10)(fab, dev, ref d, out o); if (hr >= 0) break; } } finally { Soltar(ref fab); }
            Ok(hr, "segunda tela"); Vidro v = new Vidro { troca = o, fundo = new Recurso { w = w, h = h, formato = U8x4 } }; Ok(Fn<DPegaBuffer>(o, 9)(o, 0, ref it, out v.fundo.res), "pegar a segunda tela"); Ok(Fn<DCriaVista>(dev, 9)(dev, v.fundo.res, null, out v.fundo.rtv), "vista da segunda tela"); return v;
        }
        public void Apresentar(Vidro v) { Fn<DApresenta>(v.troca, 8)(v.troca, 0, 0); }
        /// <summary>Alt+Enter e a troca automática de modo do Windows ficam desligados: quem cuida da tela cheia é o programa.</summary>
        public void Alheia(IntPtr janela) { Guid ig = new Guid("7b7166ec-21c7-44ae-b21a-c9ae321ae369"); IntPtr fab; if (troca == IntPtr.Zero || Fn<DAcha>(troca, 6)(troca, ref ig, out fab) < 0) return; Fn<DAssocia>(fab, 8)(fab, janela, 3); Soltar(ref fab); }
        public sealed class Vidro : IDisposable { public IntPtr troca; public Recurso fundo; public void Dispose() { fundo.Dispose(); Soltar(ref troca); } }
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DAcha(IntPtr t, ref Guid g, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DAssocia(IntPtr t, IntPtr janela, uint f);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DCriaTroca(IntPtr t, IntPtr dev, ref DescTroca d, out IntPtr o);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void DSo(IntPtr t);
#if SIMULADOR
        /// <summary>Entrega à placa o que está na fila. Na tela, quem faz isso é a troca de quadro.</summary>
        public void Despejar() { Fn<DSo>(ctx, 111)(ctx); }
#endif
        public void Dispose() { if (ctx != IntPtr.Zero) { Fn<DSo>(ctx, 110)(ctx); Fn<DSo>(ctx, 111)(ctx); } foreach (IntPtr p in soltos) { IntPtr q = p; Soltar(ref q); } soltos.Clear(); if (fundo != null) fundo.Dispose(); Soltar(ref troca); Soltar(ref ctx); Soltar(ref dev); }

        // ------------------------------------------------------------ criação
        public Recurso Buffer(Array dados, int bytes, int ligar)   // 1 vértices, 2 índices
        {
            Recurso r = new Recurso { bytes = bytes }; DescBuffer d = new DescBuffer { bytes = (uint)bytes, uso = 1, ligar = (uint)ligar }; GCHandle g = GCHandle.Alloc(dados, GCHandleType.Pinned);
            try { DadosSub s = new DadosSub { p = g.AddrOfPinnedObject() }; Ok(Fn<DCria3>(dev, 3)(dev, &d, &s, out r.res), "buffer"); } finally { g.Free(); } return r;
        }
        public Recurso Dinamico(int bytes, int ligar) { Recurso r = new Recurso { bytes = bytes }; DescBuffer d = new DescBuffer { bytes = (uint)bytes, uso = 2, ligar = (uint)ligar, cpu = 0x10000 }; Ok(Fn<DCria3>(dev, 3)(dev, &d, null, out r.res), "buffer dinamico"); return r; }
        public void Escrever(Recurso r, float[] v, int n)
        {
            Mapa m; Ok(fMapa(ctx, r.res, 0, 4, 0, out m), "mapear"); Marshal.Copy(v, 0, m.p, n); fDesmapa(ctx, r.res, 0);
        }
        /// <summary>Alvo de desenho. amostras maior que 1 liga a suavização de borda da placa.</summary>
        public Recurso Alvo(int w, int h, int formato, int amostras)
        {
            Recurso r = new Recurso { w = w, h = h, formato = formato }; DescTex d = new DescTex { w = (uint)w, h = (uint)h, mips = 1, camadas = 1, formato = formato, amostras = (uint)amostras, ligar = amostras > 1 ? 0x20u : 0x28u };
            Ok(Fn<DCria3>(dev, 5)(dev, &d, null, out r.res), "alvo"); Ok(Fn<DCriaVista>(dev, 9)(dev, r.res, null, out r.rtv), "vista de alvo"); if (amostras == 1) Ok(Fn<DCriaVista>(dev, 7)(dev, r.res, null, out r.srv), "vista de leitura"); return r;
        }
        public Recurso Profundidade(int w, int h, int amostras)
        {
            Recurso r = new Recurso { w = w, h = h }; bool le = amostras == 1; DescTex d = new DescTex { w = (uint)w, h = (uint)h, mips = 1, camadas = 1, formato = le ? R32Livre : D32, amostras = (uint)amostras, ligar = le ? 0x48u : 0x40u };
            Ok(Fn<DCria3>(dev, 5)(dev, &d, null, out r.res), "profundidade"); DescVista v = new DescVista { formato = D32, dimensao = le ? 3 : 5 }; Ok(Fn<DCriaVista>(dev, 10)(dev, r.res, &v, out r.dsv), "vista de profundidade");
            if (le) { DescVista s = new DescVista { formato = F32, dimensao = 4, a = 0, b = 1 }; Ok(Fn<DCriaVista>(dev, 7)(dev, r.res, &s, out r.srv), "leitura da profundidade"); } return r;
        }
        /// <summary>Textura em camadas de mesmo tamanho, RGBA, com todas as reduções geradas pela placa.</summary>
        public Recurso Textura(int w, int h, bool srgb, params byte[][] camadas) { return Textura(w, h, srgb, camadas, false); }
        public Recurso Textura(int w, int h, bool srgb, byte[] a, byte[] b, bool simples) { return Textura(w, h, srgb, new[] { a }, simples); }
        Recurso Textura(int w, int h, bool srgb, byte[][] camadas, bool simples)
        {
            int mips = 1; while ((Math.Max(w, h) >> mips) > 0) mips++; Recurso r = new Recurso { w = w, h = h };
            DescTex d = new DescTex { w = (uint)w, h = (uint)h, mips = (uint)mips, camadas = (uint)camadas.Length, formato = srgb ? U8x4Srgb : U8x4, amostras = 1, ligar = 0x28, misc = 1 }; Ok(Fn<DCria3>(dev, 5)(dev, &d, null, out r.res), "textura");
            DescVista v = new DescVista { formato = d.formato, dimensao = simples ? 4 : 5, a = 0, b = (uint)mips, c = 0, d = (uint)camadas.Length }; Ok(Fn<DCriaVista>(dev, 7)(dev, r.res, &v, out r.srv), "leitura da textura");
            for (int i = 0; i < camadas.Length; i++) fixed (byte* p = camadas[i]) fAtualiza(ctx, r.res, (uint)(i * mips), IntPtr.Zero, p, (uint)(w * 4), 0); fMips(ctx, r.srv); return r;
        }
        /// <summary>Código pronto de um shader. O programa entregue já traz todos compilados; compilar na hora é só para o desenvolvimento.</summary>
        public static byte[] Codigo(string fonte, string entrada, string alvo)
        {
            byte[] b = Encoding.ASCII.GetBytes(fonte); IntPtr cod, erro; int hr = D3DCompile(b, (IntPtr)b.Length, "cena.hlsl", IntPtr.Zero, IntPtr.Zero, entrada, alvo, 1u << 15, 0, out cod, out erro);
            if (hr < 0) throw new Exception("shader " + entrada + ": " + (erro != IntPtr.Zero ? Marshal.PtrToStringAnsi(Fn<DPonteiro>(erro, 3)(erro)) : hr.ToString("X8"))); if (erro != IntPtr.Zero) Soltar(ref erro);
            byte[] r = new byte[(int)Fn<DPonteiro>(cod, 4)(cod)]; Marshal.Copy(Fn<DPonteiro>(cod, 3)(cod), r, 0, r.Length); Soltar(ref cod); return r;
        }
        public IntPtr ShaderV(byte[] cod, bool comLayout, out IntPtr layout)
        {
            layout = IntPtr.Zero; IntPtr o; fixed (byte* p = cod)
            {
                Ok(Fn<DCriaShader>(dev, 12)(dev, (IntPtr)p, (IntPtr)cod.Length, IntPtr.Zero, out o), "shader"); soltos.Add(o); if (!comLayout) return o;
                string[] nomes = { "P", "N", "C", "E", "I", "I", "I", "I" }; int[] ind = { 0, 0, 0, 0, 0, 1, 2, 3 }, fmt = { F32x3, F16x4, F16x4, F16x4, F32x4, F32x4, F32x4, F32x4 }, des = { 0, 12, 20, 28, 0, 16, 32, 48 };
                Elemento[] e = new Elemento[8]; for (int i = 0; i < 8; i++) e[i] = new Elemento { nome = Marshal.StringToHGlobalAnsi(nomes[i]), indice = (uint)ind[i], formato = fmt[i], trilho = i < 4 ? 0u : 1u, desloca = (uint)des[i], classe = i < 4 ? 0 : 1, passo = i < 4 ? 0u : 1u };
                fixed (Elemento* pe = e) Ok(Fn<DCriaLayout>(dev, 11)(dev, pe, 8, (IntPtr)p, (IntPtr)cod.Length, out layout), "layout"); soltos.Add(layout); foreach (Elemento x in e) Marshal.FreeHGlobal(x.nome);
            }
            return o;
        }
        public IntPtr ShaderP(byte[] cod) { IntPtr o; fixed (byte* p = cod) Ok(Fn<DCriaShader>(dev, 15)(dev, (IntPtr)p, (IntPtr)cod.Length, IntPtr.Zero, out o), "shader"); soltos.Add(o); return o; }
        public IntPtr EstadoRaster(int corte, int vies, float incl) { DescRaster d = new DescRaster { preencher = 3, corte = corte, frenteCcw = 1, vies = vies, viesIncl = incl, recorteZ = 1, multi = 1 }; IntPtr o; Ok(Fn<DCriaEstado>(dev, 22)(dev, &d, out o), "raster"); soltos.Add(o); return o; }
        public IntPtr EstadoProf(bool liga, bool escreve) { DescProf d = new DescProf { liga = liga ? 1 : 0, escreve = escreve ? 1 : 0, func = 4 }; for (int i = 0; i < 8; i++) d.ops[i] = i % 4 == 3 ? 8 : 1; IntPtr o; Ok(Fn<DCriaEstado>(dev, 21)(dev, &d, out o), "estado de profundidade"); soltos.Add(o); return o; }
        /// <summary>Mistura por transparência na cor; o canal alfa do alvo guarda a distância e não é tocado.</summary>
        public IntPtr EstadoMistura(bool liga) { DescMistura d = new DescMistura(); d.alvos[0] = liga ? 1 : 0; d.alvos[1] = 5; d.alvos[2] = 6; d.alvos[3] = 1; d.alvos[4] = 1; d.alvos[5] = 2; d.alvos[6] = 1; d.alvos[7] = 15; IntPtr o; Ok(Fn<DCriaEstado>(dev, 20)(dev, &d, out o), "mistura"); soltos.Add(o); return o; }
        public void Misturar(IntPtr m) { fMistura(ctx, m, null, 0xffffffff); }
        public IntPtr Amostrador(int filtro, int borda, int comp, uint aniso)
        {
            DescAmostra d = new DescAmostra { filtro = filtro, u = borda, v = borda, w = borda, aniso = aniso, comp = comp, max = float.MaxValue }; for (int i = 0; i < 4; i++) d.borda[i] = 1; IntPtr o; Ok(Fn<DCriaEstado>(dev, 23)(dev, &d, out o), "amostrador"); soltos.Add(o); return o;
        }

        // ------------------------------------------------------------ uso
        public void Alvos(Recurso cor, Recurso prof, int w, int h)
        {
            IntPtr c = cor == null ? IntPtr.Zero : cor.rtv; fAlvos(ctx, cor == null ? 0u : 1u, &c, prof == null ? IntPtr.Zero : prof.dsv); Porta p = new Porta { w = w, h = h, max = 1 }; fPortas(ctx, 1, &p);
        }
        public void Janelinha(Recurso cor, int x, int y, int w, int h) { IntPtr c = cor.rtv; fAlvos(ctx, 1, &c, IntPtr.Zero); Porta p = new Porta { x = x, y = y, w = w, h = h, max = 1 }; fPortas(ctx, 1, &p); }
        public void SemTexturas(int n) { IntPtr* z = stackalloc IntPtr[n]; for (int i = 0; i < n; i++) z[i] = IntPtr.Zero; fPsSrv(ctx, 0, (uint)n, z); }
        public void Limpar(Recurso r, float x, float y, float z, float w) { float* c = stackalloc float[4]; c[0] = x; c[1] = y; c[2] = z; c[3] = w; fLimpaCor(ctx, r.rtv, c); }
        public void LimparProf(Recurso r) { fLimpaProf(ctx, r.dsv, 1, 1, 0); }
        public void Estados(IntPtr raster, IntPtr prof) { fRaster(ctx, raster); fProf(ctx, prof, 0); }
        public void Shaders(IntPtr vs, IntPtr ps, IntPtr layout) { fVs(ctx, vs, IntPtr.Zero, 0); fPs(ctx, ps, IntPtr.Zero, 0); fLayout(ctx, layout); fTopo(ctx, 4); }
        public void Constantes(Recurso cb) { IntPtr b = cb.res; fVsCb(ctx, 0, 1, &b); fPsCb(ctx, 0, 1, &b); }
        public void Texturas(int ini, params Recurso[] t) { IntPtr* v = stackalloc IntPtr[t.Length]; for (int i = 0; i < t.Length; i++) v[i] = t[i] == null ? IntPtr.Zero : t[i].srv; fPsSrv(ctx, (uint)ini, (uint)t.Length, v); }
        public void Amostradores(params IntPtr[] a) { fixed (IntPtr* p = a) fPsSam(ctx, 0, (uint)a.Length, p); }
        public void Desenhar(Recurso vb, int passo, Recurso ib, int ini, int n, Recurso inst, int iniInst, int nInst)
        {
            IntPtr* b = stackalloc IntPtr[2]; uint* p = stackalloc uint[2], d = stackalloc uint[2]; b[0] = vb.res; b[1] = inst.res; p[0] = (uint)passo; p[1] = 64; d[0] = d[1] = 0;
            fVb(ctx, 0, 2, b, p, d); fIb(ctx, ib.res, ib.curto ? 57 : U32Indice, 0); fDesenha(ctx, (uint)n, (uint)nInst, (uint)ini, 0, (uint)iniInst);
        }
        public void TelaCheia() { fLayout(ctx, IntPtr.Zero); fDesenhaSimples(ctx, 3, 0); }
        public void Resolver(Recurso destino, Recurso origem) { fResolve(ctx, destino.res, 0, origem.res, 0, destino.formato); }
        public int Apresentar(int sinc) { int hr = fApresenta(troca, (uint)sinc, 0); if (hr < 0) perdida = true; return hr; }
        /// <summary>Traz a imagem para a memória comum, em RGBA.</summary>
        public byte[] Ler(Recurso r)
        {
            DescTex d = new DescTex { w = (uint)r.w, h = (uint)r.h, mips = 1, camadas = 1, formato = r.formato, amostras = 1, uso = 3, cpu = 0x20000 }; IntPtr t; Ok(Fn<DCria3>(dev, 5)(dev, &d, null, out t), "leitura"); fCopia(ctx, t, r.res);
            Mapa m; Ok(fMapa(ctx, t, 0, 1, 0, out m), "mapear leitura"); byte[] v = new byte[r.w * r.h * 4]; for (int y = 0; y < r.h; y++) Marshal.Copy(new IntPtr(m.p.ToInt64() + y * (long)m.linha), v, y * r.w * 4, r.w * 4); fDesmapa(ctx, t, 0); Soltar(ref t); return v;
        }
    }
}

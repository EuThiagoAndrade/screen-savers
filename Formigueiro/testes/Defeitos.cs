// Assiste às cenas com a câmera de verdade, no ritmo do relógio e sem janela, e conta o que uma pessoa estranharia:
// formiga enterrada pela metade, fora do vão, girando no lugar ou saltando; câmera com tranco; imagem que pisca.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace Formigueiro
{
    sealed partial class Palco
    {
        public sealed class Exame { public int vistas, metade, enterrada, fora, giro, tremor, salto, afunda, coberta, folhas, folhaDentro, vibra, pernas, pernasRuins; public readonly HashSet<int> quemFolha = new HashSet<int>(); public readonly Dictionary<string, int> onde = new Dictionary<string, int>(); public readonly HashSet<int> quemGira = new HashSet<int>(), quemMetade = new HashSet<int>(), quemFora = new HashSet<int>(); public void Nota(string k) { int n; onde.TryGetValue(k, out n); onde[k] = n + 1; } }
        sealed class Rastro { public readonly List<V3> p = new List<V3>(), f = new List<V3>(), n = new List<V3>(); public int volta; }
        readonly Dictionary<int, Rastro> rastros = new Dictionary<int, Rastro>(); int examinada = -1;
        /// <summary>Uma vez por passo da simulação, olha cada formiga grande o bastante para se notar.</summary>
        static string F2(string s, int i, float a, float b) { return s + i + "(" + a.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ";" + b.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ")"; }
        public void Examinar(Olhar o, Exame x)
        {
            if (volta == examinada) return; examinada = volta; foreach (Bicho q in ativos)
            {
                Rastro r; if (!rastros.TryGetValue(q.id, out r)) rastros[q.id] = r = new Rastro(); if (r.volta != volta - 1) { r.p.Clear(); r.f.Clear(); r.n.Clear(); } r.volta = volta; r.p.Add(q.p1); r.f.Add(q.f1); r.n.Add(q.n1); if (r.p.Count > 40) { r.p.RemoveAt(0); r.f.RemoveAt(0); r.n.RemoveAt(0); }
                float px = o.Pontos(q.p1, 1080) * q.tam; if (q.escondida || px < 30 || !o.Ve(q.p1.x, q.p1.y, q.p1.z, 0)) continue; x.vistas++; string t = (q.especie != 0 ? "especial" + q.especie : ((Tarefa)q.tarefa).ToString()) + (q.parada ? " parada" : "") + (q.fora ? " fora" : " modo " + q.modo);
                if (q.carga == (byte)Carga.Folha && !q.solta) { x.folhas++; int den = 0; Pose fo = PoseFolha(q, q.p1, q.n1, q.f1, q.rola1, q.deita1); foreach (V3 a in contornos[q.semente % 10]) if (Ar(q, fo.P(a)) < -.4f) den++; if (den >= 2) { x.folhaDentro++; x.quemFolha.Add(q.id); x.Nota("folha na terra: " + t); } }
                if (q.grau == 0 && q.corpo != null) { Formiga b = q.corpo; V3 zl = V3.Cruz(b.f, b.n).N; int ruins = 0; string qual = ""; bool cru = Environment.GetEnvironmentVariable("PERNAS") == "1"; for (int i = 0; i < 6; i++) { V3 l = (cru ? b.Pe(i) : b.Apoia(i)) - b.pos; float y = V3.Ponto(l, b.n) / b.escala, z = V3.Ponto(l, zl) / b.escala * (i % 2 == 0 ? 1 : -1); V3 jo = b.joelhos[i] - b.pos; float jz = V3.Ponto(jo, zl) / b.escala * (i % 2 == 0 ? 1 : -1), jy = V3.Ponto(jo, b.n) / b.escala; if (jz < .75f && jy > 1.7f) { ruins++; x.Nota("joelho sobre as costas: " + t); qual += F2(" J", i, jz, jy); } if (z < .3f || y > 1.9f && z < 2.6f) { ruins++; qual += " " + i + string.Format(System.Globalization.CultureInfo.InvariantCulture, "({0:0.0};{1:0.0};{2:0.0})", V3.Ponto(l, b.f) / b.escala, y, z); } } x.pernas++; if (ruins > 0) { x.pernasRuins++; x.Nota("perna nas costas ou cruzada: " + t); if (q.especie != 0 && Environment.GetEnvironmentVariable("PERNAS") == "1") Console.WriteLine("PERNA " + volta + " " + q.especie + qual); } }
                int m = r.p.Count; if (m > 2) { float pt = o.Pontos(q.p1, 1080); bool vib = false; for (int k = -1; k <= 1; k += 2) { V3 u = (r.p[m - 1] - r.p[m - 2]) + (r.f[m - 1] - r.f[m - 2]) * (k * .4f * q.tam), w = (r.p[m - 2] - r.p[m - 3]) + (r.f[m - 2] - r.f[m - 3]) * (k * .4f * q.tam); if (V3.Ponto(u, w) < 0 && Math.Min(u.Tam, w.Tam) * pt > 2.5f) vib = true; } if (vib) { x.vibra++; x.Nota("vaivém: " + t); } }
                if (m > 1 && !q.solta && (r.p[m - 1] - r.p[m - 2]).Tam > 4.5f) { x.salto++; x.Nota("salto: " + t); }
                if (m > 10) { float an = 0; for (int i = m - 10; i < m; i++) an += (r.p[i] - r.p[i - 1]).Tam; if (an > 3 && an > 4 * (r.p[m - 1] - r.p[m - 11]).Tam) { x.tremor++; x.Nota("tremor: " + t); } }
                if (m == 40) { float g = 0, longe = 0; for (int i = 1; i < m; i++) { V3 a = r.f[i - 1], b = r.f[i]; b = (b - r.n[i - 1] * V3.Ponto(b, r.n[i - 1])).N; g += (float)Math.Atan2(V3.Ponto(V3.Cruz(a, b), r.n[i - 1]), V3.Ponto(a, b)); longe = Math.Max(longe, (r.p[i] - r.p[0]).Tam); } if (Math.Abs(g) > 5.2f && longe < 12) { x.giro++; x.quemGira.Add(q.id); x.Nota("giro: " + t); } }
                if (q.fora && q.especie == 0) { V3 cab = q.p1 + q.n1 * (1.6f * Escala(q)) + q.f1 * (3.2f * Escala(q)); if (cab.y < piso.Chao.t.Altura(cab.x, cab.z) - .6f) { x.afunda++; x.Nota("cabeça no chão: " + t); } }
                if (q.especie == 3 && modoCorte) { int cob = 0; for (int i = 0; i < 5; i++) { V3 s = q.p1 + q.n1 * 3.5f + q.f1 * (Eixo[i] * q.tam), d = (o.olho - s).N; for (int j = 0; j < 20; j++) { if (dentro.Base(s) < -.6f) { cob++; break; } s = s + d; } } if (cob >= 3) { x.coberta++; x.Nota("rainha coberta"); } }
                if (q.fora || !modoCorte || q.p1.y > -10) continue; float e = Escala(q), gx, gy; V3[] c3 = { q.p1 + q.n1 * (1.9f * e) + q.f1 * (2.3f * e), q.p1 + q.n1 * (2 * e), q.p1 + q.n1 * (2.1f * e) - q.f1 * (2.5f * e) }; int some = 0; bool funda = false; foreach (V3 c0 in c3) { V3 d = (o.olho - c0).N, s = c0; bool tapa = false; for (int i = 0; i < 24 && !tapa; i++) { if (corte.t.Base(s) < -.35f) tapa = true; s = s + d * 1.1f; } if (tapa) some++; if (corte.t.Base(c0) < -.5f * e) funda = true; }
                if (some == 1 || some == 2) { x.metade++; x.quemMetade.Add(q.id); x.Nota("metade: " + t); } if (funda) { x.enterrada++; x.Nota("enterrada: " + t); } if (corte.t.c.Ler(c3[1].x, c3[1].y, out gx, out gy) < -1.2f) { x.fora++; x.quemFora.Add(q.id); x.Nota("fora do vão: " + t); }
            }
        }
    }

    static partial class Simulador
    {
        /// <summary>Três quadros seguidos e, no fim, o que o do meio tem de diferente dos vizinhos.</summary>
        static void Trio(byte[] a, byte[] b, byte[] c, int w, int h, string arq) { byte[] v = new byte[w * h * 16]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int k = 0; k < 3; k++) { int i = (y * w + x) * 4 + k; v[(y * 2 * w + x) * 4 + k] = a[i]; v[(y * 2 * w + x + w) * 4 + k] = b[i]; v[((y + h) * 2 * w + x) * 4 + k] = c[i]; int p = b[i] - a[i], n = b[i] - c[i]; v[((y + h) * 2 * w + x + w) * 4 + k] = (byte)(p * n > 0 ? Math.Min(255, 4 * Math.Min(Math.Abs(p), Math.Abs(n))) : 0); } using (System.Drawing.Bitmap m = new System.Drawing.Bitmap(w * 2, h * 2, System.Drawing.Imaging.PixelFormat.Format32bppRgb)) { System.Drawing.Imaging.BitmapData d = m.LockBits(new System.Drawing.Rectangle(0, 0, w * 2, h * 2), System.Drawing.Imaging.ImageLockMode.WriteOnly, m.PixelFormat); System.Runtime.InteropServices.Marshal.Copy(v, 0, d.Scan0, v.Length); m.UnlockBits(d); m.Save(arq); } }
        /// <summary>pe amostra segundos pasta: câmera fixa no pé da plantinha, para ver quem sobe e quem desce; grava um quadro a cada 0,3 s enquanto alguém desce perto do chão.</summary>
        static void PeDaPlanta(string[] a)
        {
            Colonia c = Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[1]); DateTime quando = new DateTime(2026, 6, 10, 10, 0, 0); Ceu ceu = Quando("2026-06-10 10:00"); Directory.CreateDirectory(a[3]); using (Gpu g = new Gpu(IntPtr.Zero, 640, 400, false)) using (Pintor p = new Pintor(g, 640, 400, false)) using (Oficina of = new Oficina(Oficina.Linhas))
            {
                Palco pal = new Palco(p, of, new Cascalho(p), c); Fonte f = c.fontes[0]; Plano q = Cenario(c, pal, false, 15, f.x, f.z); q.alvo.y -= 3; V3 pe = q.alvo; pal.Preparar(q, true); of.Terminar(); Palco.Exame x = new Palco.Exame(); int fotos = 0, cena = -99, desce = 0; HashSet<int> quem = new HashSet<int>();
                for (int i = 0; i < N(a[2]) * 10; i++) { c.Passo(quando, 1, true); Olhar o = pal.Montar(q, ceu, .1f, 1); of.Entregar(4); pal.Examinar(o, x); bool perto = false; foreach (Obreira b in c.eco.gente) if (b.lugar == 1 && b.extra == 0 && b.tarefa == (byte)Tarefa.Descer) { if (quem.Add(b.id)) desce++; V3? n = pal.NoPe(b); if (n.HasValue && n.Value.y < pe.y + 8) perto = true; } if (perto && fotos < 12 && i - cena >= 3) { cena = i; p.Quadro(o); p.Mostrar(false, 1, 0, 1, 0, 1, 0, 0); p.Gravar(Path.Combine(a[3], F("pe{0:00}.png", fotos++))); } else p.Descartar(o); }
                Console.WriteLine(F("{0}: {1} descidas; {2} olhadas, {3} com a cabeça dentro do chão, {4} saltos, {5} tremendo", a[1], desce, x.vistas, x.afunda, x.salto, x.tremor)); foreach (KeyValuePair<string, int> k in x.onde) if (k.Key.StartsWith("cabeça") || k.Key.StartsWith("tremor")) Console.WriteLine("    " + k.Value + "  " + k.Key);
            }
        }
        /// <summary>paradas amostra [minutos]: sem imagem, quanto tempo cada operária fica no lugar, fazendo o quê, e se alguma trava no meio do caminho.</summary>
        static void Paradas(string[] a)
        {
            Colonia c = Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[1]); DateTime quando = new DateTime(2026, 6, 10, 10, 0, 0); int passos = (int)(600 * (a.Length > 2 ? N(a[2]) : 10)); Dictionary<int, float[]> onde = new Dictionary<int, float[]>(); Dictionary<string, int> conta = new Dictionary<string, int>(), maior = new Dictionary<string, int>(); long total = 0; int presas = 0, mortas = 0;
            for (int i = 0; i < passos; i++)
            {
                c.Passo(quando, 1, false); if (i % 10 != 0) continue; mortas += c.mortas.Count; foreach (Obreira o in c.eco.gente)
                {
                    if (o.lugar != 0 || o.nasce > c.DiaAgora) continue; total++; float[] u; if (!onde.TryGetValue(o.id, out u)) onde[o.id] = u = new[] { o.x, o.y, 0f, o.tarefa }; if (u[3] != o.tarefa) { u[2] = -1; u[3] = o.tarefa; } if (Math.Abs(o.x - u[0]) + Math.Abs(o.y - u[1]) > 1) { u[0] = o.x; u[1] = o.y; u[2] = 0; } else u[2]++; if (u[2] < 10) continue;
                    bool camara = false; foreach (Camara m in c.mundo.camaras) { float ex = (o.x - m.cx) / (m.rx + 2f), ey = (o.y - m.cy) / (m.ry + 2f); if (ex * ex + ey * ey < 1) camara = true; } string k = ((Tarefa)o.tarefa) + (camara ? " na câmara" : " no túnel"); int n; conta.TryGetValue(k, out n); conta[k] = n + 1; maior.TryGetValue(k, out n); maior[k] = Math.Max(n, (int)u[2]); if (u[2] == 60 && o.tarefa != (byte)Tarefa.Repousar) presas++;
                }
            }
            Console.WriteLine(F("{0}: {1} operárias dentro, em média; corpos de mortas no ninho e fora: {2:0.0} em média; paradas por mais de 1 minuto sem estar em repouso: {3} vezes", a[1], total / (passos / 10), mortas / (passos / 10.0), presas)); foreach (KeyValuePair<string, int> k in conta.OrderByDescending(z => z.Value)) Console.WriteLine(F("  {0,-24} {1,5:0.0}% do tempo; a mais longa {2} s", k.Key, k.Value * 100.0 / total, maior[k.Key]));
        }
        /// <summary>defeitos amostra|nova segundos [assuntos separados por vírgula] [pasta das fotos] [sorte].</summary>
        static void Defeitos(string[] a)
        {
            Palco.semInclinar = Environment.GetEnvironmentVariable("FOLHA_RETA") == "1";
            float seg = N(a[2]), cada = N(Environment.GetEnvironmentVariable("FOTO_CADA") ?? "0"); string[] quer = a.Length > 3 && a[3] != "-" ? a[3].Split(',') : new string[0]; string fotos = a.Length > 4 && a[4] != "-" ? a[4] : null; Sala.sorte = a.Length > 5 ? long.Parse(a[5]) : 7; if (fotos != null) Directory.CreateDirectory(fotos);
            DateTime quando = new DateTime(2026, 6, 10, 10, 0, 0); Colonia c = a[1] == "nova" ? new Colonia(100, 1, "", quando) : Amostra(Environment.GetEnvironmentVariable("AMOSTRAS"), a[1]); { string pula = Environment.GetEnvironmentVariable("PULAR"); if (pula != null) for (int i = int.Parse(pula); i > 0; i--) c.Passo(quando, 1, true); } Preferencias pr = new Preferencias { cidade = "Cuiabá", resumo = false }; const int W = 960, H = 540, BX = 32, BY = 18; const float dt = 1 / 30f; MethodInfo fazer = typeof(Diretor).GetMethod("Fazer", BindingFlags.Instance | BindingFlags.NonPublic);
            using (Sala s = new Sala(IntPtr.Zero, W, H, c, pr, false, 0))
            {
                s.Relogio = quando.AddHours(4); s.comEntrada = false; s.Aquecer(); Palco.Exame x = new Palco.Exame(); string nome = ""; byte[] im0 = null, im1 = null; double fotoEm = -9; int trios = 0; List<float[]> h4 = new List<float[]>(); List<byte[]> ims = new List<byte[]>(); int estalos = 0, cortes = 0; int vez = 0, trancos = 0, piscas = 0, locais = 0, fotografadas = 0; double piorTranco = 0; List<string> diz = new List<string>(); s.dir.anotar = delegate(Tomada t) { nome = t.assunto + " " + t.classe; Console.WriteLine(F("{0,6:0.0} s  {1} {2:0.0}x a {3:0.0}x", s.dir.total, nome, t.a.zoom, t.b.zoom)); };
                float[] b0 = null, b1 = null; Plano q0 = s.ultimo, q1 = s.ultimo; int depoisDoCorte = 0; bool corte0 = s.ultimo.corte; Stopwatch rel = Stopwatch.StartNew(); long ini = c.passo; double fila = 0;
                for (int k = 0; k < seg * 30; k++)
                {
                    fila += dt; while (fila >= .1 - 1e-6) { fila -= .1; c.Passo(quando, 1, true); } Diretor d = s.dir;
                    if (quer.Length == 1 && quer[0] == "todos") { if (d.atual != null && c.abertura < 0) d.atual.dur = Math.Min(d.atual.dur, 6); } else if (quer.Length > 0 && d.atual != null && c.abertura < 0) { if (d.atual.classe == Classe.Aberto || Array.IndexOf(quer, d.atual.assunto.ToString()) < 0) d.atual.dur = Math.Min(d.atual.dur, 1); else d.atual.dur = Math.Min(d.atual.dur, 30); if (d.prox != null && !d.Viajando && Array.IndexOf(quer, d.prox.assunto.ToString()) < 0) for (int i = 0; i < quer.Length; i++) { Assunto as1 = (Assunto)Enum.Parse(typeof(Assunto), quer[(vez + i) % quer.Length]); Tomada t = (Tomada)fazer.Invoke(d, new object[] { as1, Classe.Macro }) ?? (Tomada)fazer.Invoke(d, new object[] { as1, Classe.Medio }); if (t != null) { d.prox = t; vez += i + 1; break; } } }
                    s.Quadro(dt, (float)(fila / .1)); Olhar o = s.pal.Mirar(s.ultimo); int antesM = x.metade, antesG = x.giro, antesF = x.fora; s.pal.Examinar(o, x);
                    bool corta = s.dir.antigo > .97f; if (corta && depoisDoCorte > 20) { cortes++; depoisDoCorte = 0; } else depoisDoCorte++; Plano q2 = s.ultimo; double v1 = 0;
                    if (depoisDoCorte > 3 && k > 5) { float z = q2.zoom * 2; V3 dv = (q2.alvo - q1.alvo) - (q1.alvo - q0.alvo); v1 = dv.Tam * z + Math.Abs((q2.zoom - q1.zoom) - (q1.zoom - q0.zoom)) / q2.zoom * 540; if (v1 > 2.5) { trancos++; if (v1 > piorTranco) piorTranco = v1; if (diz.Count < 14) diz.Add(F("tranco de {0:0.0} pontos aos {1:0.0} s ({2})", v1, k * dt, nome)); } } q0 = q1; q1 = q2;
                    byte[] im = s.p.Imagem(); float[] b2 = new float[BX * BY]; for (int y = 0; y < H; y += 3) for (int u = 0; u < W; u += 3) { int i = (y * W + u) * 4; b2[y * BY / H * BX + u * BX / W] += (im[i] + im[i + 1] + im[i + 2]) / 300f; }
                    if (b0 != null && k > 75) { double med = 0; int nl = 0; for (int i = 0; i < b2.Length; i++) { float p = b1[i] - b0[i], n = b1[i] - b2[i]; med += p * n > 0 ? Math.Sign(p) * Math.Min(Math.Abs(p), Math.Abs(n)) : 0; if (p * n > 0 && Math.Min(Math.Abs(p), Math.Abs(n)) > 9) nl++; } med /= b2.Length; if (Math.Abs(med) > .8) { piscas++; if (diz.Count < 14) diz.Add(F("piscada geral de {0:0.0} aos {1:0.0} s ({2})", med, k * dt, nome)); } if (nl > 2) { locais++; if (fotos != null && nl > 5 && trios < 4) { trios++; Trio(im0, im1, im, W, H, Path.Combine(fotos, F("trio{0}-{1:0.00}.png", trios, k * dt))); } if (diz.Count < 14) diz.Add(F("piscada em {0} pedaços aos {1:0.0} s ({2})", nl, k * dt, nome)); } } h4.Add(b2); if (h4.Count > 6) h4.RemoveAt(0); if (h4.Count == 6 && k > 75) { int ne = 0; double mm = 0, mv = 0; for (int i = 0; i < b2.Length; i++) { float de = h4[3][i] - h4[2][i], v = Math.Max(Math.Max(Math.Abs(h4[1][i] - h4[0][i]), Math.Abs(h4[2][i] - h4[1][i])), Math.Max(Math.Abs(h4[4][i] - h4[3][i]), Math.Abs(h4[5][i] - h4[4][i]))); mm += de; mv += v; if (Math.Abs(de) > 7 && Math.Abs(de) > 3.5f * v) ne++; } mm = Math.Abs(mm) / b2.Length; if (ne > 5 || mm > 1.5 && mm > 2.5 * mv / b2.Length) { estalos++; if (diz.Count < 14) diz.Add(F("estalo em {0} pedaços, brilho {1:0.0}, aos {2:0.00} s, {3} quadros após o corte ({4})", ne, mm, (k - 2) * dt, depoisDoCorte - 2, nome)); if (fotos != null && trios < 8) { trios++; Trio(ims[0], ims[1], ims[2], W, H, Path.Combine(fotos, F("estalo{0}-{1:0.00}.png", trios, k * dt))); } } } ims.Add(im); if (ims.Count > 4) ims.RemoveAt(0); b0 = b1; b1 = b2; im0 = im1; im1 = im;
                    if (fotos != null && fotografadas < 24 && k * dt - fotoEm > 1.5 && (x.metade > antesM || x.giro > antesG || x.fora > antesF)) { s.p.Gravar(Path.Combine(fotos, F("{0}-{1:000.0}{2}{3}{4}.jpg", a[1], k * dt, x.metade > antesM ? "-metade" : "", x.giro > antesG ? "-giro" : "", x.fora > antesF ? "-fora" : ""))); fotografadas++; fotoEm = k * dt; }
                    if (fotos != null && cada > 0 && k % Math.Max(1, (int)(cada * 30)) == 0) s.p.Gravar(Path.Combine(fotos, F("cena-{0:000.0}.jpg", k * dt))); double falta = (k + 1) * dt - rel.Elapsed.TotalSeconds; if (falta > .001) Thread.Sleep((int)(falta * 1000));
                }
                double cem = 100.0 / Math.Max(1, x.vistas); Console.WriteLine(F("{0}: {1:0} s em {2:0} s de relógio, {3} olhadas; resgates {4}", a[1], seg, rel.Elapsed.TotalSeconds, x.vistas, c.resgates)); Console.WriteLine(F("  pela metade {0:0.0}% ({1} formigas), enterrada {2:0.0}%, fora do vão {3:0.0}% ({4}), girando {5:0.0}% ({6}), tremendo {8:0.0}%, saltos {7}", x.metade * cem, x.quemMetade.Count, x.enterrada * cem, x.fora * cem, x.quemFora.Count, x.giro * cem, x.quemGira.Count, x.salto, x.tremor * cem)); Console.WriteLine(F("  folha na terra {0:0.0}% de {1} olhadas ({2} formigas); vaivém {3} olhadas; perna mal posta {4} de {5}", x.folhaDentro * 100.0 / Math.Max(1, x.folhas), x.folhas, x.quemFolha.Count, x.vibra, x.pernasRuins, x.pernas)); Console.WriteLine(F("  cabeça dentro do chão: {0} olhadas; rainha coberta: {1}", x.afunda, x.coberta)); Console.WriteLine(F("  câmera: {0} trancos, pior {1:0.0} pontos; imagem: {2} piscadas gerais, {3} em pedaços, {4} estalos; {5} cortes", trancos, piorTranco, piscas, locais, estalos, cortes));
                foreach (KeyValuePair<string, int> kv in x.onde.OrderByDescending(z => z.Value).Take(16)) Console.WriteLine("    " + kv.Value + "  " + kv.Key); foreach (string z in diz) Console.WriteLine("    " + z);
            }
        }
    }
}

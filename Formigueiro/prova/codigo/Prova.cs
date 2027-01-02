// Prova de realismo: abre uma janela comum com as duas cenas, ou grava imagens quando chamada com /imagem.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace Formigueiro
{
    static class Prova
    {
        static float N(string s) { return float.Parse(s, CultureInfo.InvariantCulture); }
        [STAThread]
        static int Main(string[] a)
        {
            try { if (a.Length > 0 && a[0] == "/imagem") return Imagem(a); if (a.Length > 0 && a[0] == "/medir") Janela.medir = true; if (a.Length > 0 && a[0] == "/andar") return Andar(a); if (a.Length > 0 && a[0] == "/ritmo") return Ritmo(a); if (a.Length > 0 && a[0] == "/travadas") return Travadas(a); if (a.Length > 0 && a[0] == "/folha") return Folhas(); } catch (Exception e) { Console.WriteLine(e); return 1; }
            Janela.Abrir(); return 0;
        }
        // /imagem cena largura altura zoom:tempo:arquivo [zoom:tempo:arquivo ...]   (tempos em ordem crescente; modelo e soldado aceitam zoom:tempo:arquivo:giro:inclinacao)
        static int Imagem(string[] a)
        {
            Stopwatch s = Stopwatch.StartNew(); int w = int.Parse(a[2]), h = int.Parse(a[3]);
            using (Gpu g = new Gpu(IntPtr.Zero, w, h, false)) using (Pintor p = new Pintor(g, w, h, null, 3072))
            {
                Cena c = Criar(a[1], p); Console.WriteLine(a[1] + " pronta em " + s.ElapsedMilliseconds + " ms"); float t = 0;
                for (int i = 4; i < a.Length; i++)
                {
                    string[] q = a[i].Split('|'); float alvo = N(q[1]); for (; t < alvo; t += 1 / 60f) c.Avancar(1 / 60f); Bancada b = c as Bancada; if (b != null) { b.giro = N(q[3]); b.incl = N(q[4]); } p.Quadro(c.Desenhar(N(q[0]), w / (float)h), false); p.Gravar(q[2]);
                }
                Console.WriteLine("tudo em " + s.ElapsedMilliseconds + " ms");
            }
            return 0;
        }
        /// <summary>Mede o andar por 30 segundos: pé apoiado não pode sair do lugar nem do chão.</summary>
        /// <summary>Confere a folha: se as mandíbulas a seguram dos dois lados, se ela atravessa o corpo e quanto da formiga ela tampa para a câmera.</summary>
        static int Folhas()
        {
            using (Gpu g = new Gpu(IntPtr.Zero, 64, 64, false)) using (Pintor p = new Pintor(g, 64, 64, null, 64))
            {
                CorpoGpu corpo = new CorpoGpu(p, 0); Noite c = new Noite(p, corpo); Peca[] ver = { Peca.Cabeca, Peca.Torax, Peca.Cintura, Peca.Gaster, Peca.Femur0, Peca.Femur1, Peca.Femur2, Peca.MandibulaE, Peca.MandibulaD }; float vao = 0, tampaMax = 0; double tampaSoma = 0; int casos = 0, soltas = 0; Dictionary<Peca, float> fura = new Dictionary<Peca, float>(); Dictionary<Peca, string> onde = new Dictionary<Peca, string>(); foreach (Peca q in ver) { fura[q] = 0; onde[q] = ""; }
                double inc = .16, gi = -.20; V3 olhar = new V3(Math.Sin(gi) * Math.Cos(inc), Math.Sin(inc), Math.Cos(gi) * Math.Cos(inc));
                for (int s = 0; s < 80; s++)
                {
                    for (int k = 0; k < 45; k++) c.Avancar(1 / 60f); foreach (Andante a in c.gente)
                    {
                        if (a.carga != 2) continue; List<KeyValuePair<Peca, Pose>> partes = new List<KeyValuePair<Peca, Pose>>(); a.f.Montar(delegate(Peca q, Pose m, V3 t, float e) { partes.Add(new KeyValuePair<Peca, Pose>(q, m)); }); Pose l = c.PoseFolha(a); float esc = a.tamFolha; Malhas.Recorte r = new Malhas.Recorte(a.folha); int vistos = 0, tapados = 0; float me = 9, md = 9; Func<V3, V3> dentro = delegate(V3 w) { V3 o = w - l.O; return new V3(V3.Ponto(o, l.X), V3.Ponto(o, l.Y), V3.Ponto(o, l.Z)) * (1 / (esc * esc)); };
                        foreach (KeyValuePair<Peca, Pose> x in partes)
                        {
                            if (Array.IndexOf(ver, x.Key) < 0) continue; Malha mm = corpo.mod.pecas[(int)x.Key]; float mais = 0, menos = 0; V3 pm = V3.Cruz(l.X, l.X), pn = pm; bool mand = x.Key == Peca.MandibulaE || x.Key == Peca.MandibulaD;
                            for (int v = 0; v < mm.NumV; v += mand ? 2 : 9) { V3 w = x.Value.P(new V3(mm.v[v * Malha.Campos], mm.v[v * Malha.Campos + 1], mm.v[v * Malha.Campos + 2])), z = dentro(w); float d; if (r.Lado(z, out d)) { d *= esc; if (d > mais) { mais = d; pm = w; } if (-d > menos) { menos = -d; pn = w; } if (x.Key == Peca.MandibulaE) me = Math.Min(me, Math.Abs(d)); if (x.Key == Peca.MandibulaD) md = Math.Min(md, Math.Abs(d)); }
                                if (!mand) { V3 z2 = dentro(w + olhar); float dz = z2.z - z.z, t = Math.Abs(dz) < 1e-6f ? -1 : -z.z / dz; vistos++; if (t > 0 && r.Lado(z + (z2 - z) * t, out d)) tapados++; } }
                            if (Math.Min(mais, menos) > fura[x.Key]) { fura[x.Key] = Math.Min(mais, menos); V3 u = (mais < menos ? pm : pn) - l.O; onde[x.Key] = string.Format(CultureInfo.InvariantCulture, "({0:0.0} atras, {1:0.0} acima da garra)", -V3.Ponto(u, a.f.f), V3.Ponto(u, a.f.n)); }
                        }
                        casos++; float solta = Math.Max(me, md); vao = Math.Max(vao, solta); if (solta > .12f) soltas++; float tp = 100f * tapados / vistos; tampaMax = Math.Max(tampaMax, tp); tampaSoma += tp;
                    }
                }
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "folha: {0} casos; mandibula mais longe da lamina {1:0.00} mm, soltas {2}; corpo tampado pela propria folha: media {3:0.0}%, pior {4:0.0}%", casos, vao, soltas, tampaSoma / casos, tampaMax)); foreach (Peca q in ver) Console.Write("  " + q + " atravessa " + fura[q].ToString("0.00") + " mm " + onde[q] + ";"); Console.WriteLine();
            } return 0;
        }
        /// <summary>Mede, segundo a segundo, quanto cada formiga avança na trilha em relação ao que deveria. Parada ou de ré conta como travada.</summary>
        static int Travadas(string[] a)
        {
            using (Gpu g = new Gpu(IntPtr.Zero, 64, 64, false)) using (Pintor p = new Pintor(g, 64, 64, null, 64))
            {
                CorpoGpu corpo = new CorpoGpu(p, 0); Cena c = a[1] == "noite" ? (Cena)new Noite(p, corpo) : new Subsolo(p, corpo); int n = c.gente.Count, seg = a.Length > 2 ? int.Parse(a[2]) : 180; V3[] p0 = new V3[n]; float[] pior = new float[n], fila = new float[n], maior = new float[n]; int[] ruins = new int[n]; string[] onde = new string[n]; for (int i = 0; i < n; i++) { pior[i] = 9; p0[i] = c.gente[i].f.pos; onde[i] = ""; }
                for (int s = 0; s < seg; s++) { for (int k = 0; k < 60; k++) c.Avancar(1 / 60f); for (int i = 0; i < n; i++) { Andante d = c.gente[i]; float dx = (d.f.pos - p0[i]).Tam; p0[i] = d.f.pos; if (dx > 40) continue; float r = dx / d.vel; pior[i] = Math.Min(pior[i], r); if (r < .35f) { ruins[i]++; fila[i]++; maior[i] = Math.Max(maior[i], fila[i]); if (onde[i].Length < 60) onde[i] += " " + (int)d.f.pos.x; } else fila[i] = 0; } }
                int tot = 0; for (int i = 0; i < n; i++) { tot += ruins[i]; if (ruins[i] > 0) Console.WriteLine("  formiga " + i + " (sentido " + c.gente[i].sentido + ", carga " + c.gente[i].carga + "): " + ruins[i] + " de " + seg + " s travada, seguidos " + maior[i] + ", pior " + pior[i].ToString("0.00") + ", x:" + onde[i]); } Console.WriteLine(a[1] + ": " + tot + " segundos travados em " + n * seg);
            } return 0;
        }
        static int Andar(string[] a)
        {
            using (Gpu g = new Gpu(IntPtr.Zero, 320, 180, false)) using (Pintor p = new Pintor(g, 320, 180, null, 512))
            {
                Cena c = Criar(a[1], p); V3[,] antes = new V3[c.gente.Count, 6]; bool[,] ar = new bool[c.gente.Count, 6]; string pior = ""; float desliza = 0, longe = 0, min = 9, max = 0; int apoios = 0, menos3 = 0, quadros = 0;
                for (int q = 0; q < 1800; q++)
                {
                    c.Avancar(1 / 60f); if (q % 3 == 0) { c.Desenhar(12, 1.78f); foreach (Lote l in p.lotes) l.n = 0; }
                    for (int k = 0; k < c.gente.Count; k++) { Formiga f = c.gente[k].f; int no = 0; for (int i = 0; i < 6; i++) { V3 x = f.Pe(i); float d = (x - antes[k, i]).Tam; if (q > 0 && !f.NoAr(i) && !ar[k, i] && d < 20) { desliza = Math.Max(desliza, d); apoios++; } if (!f.NoAr(i)) { no++; float y = Math.Abs(c.chaoDaCena.D(x)); if (y > .06f) pior += k + ":" + (int)f.pos.x + " "; longe = Math.Max(longe, y); } antes[k, i] = x; ar[k, i] = f.NoAr(i); } if (no < 3) menos3++; quadros++; }
                }
                foreach (Andante x in c.gente) { min = Math.Min(min, x.f.esticaMin); max = Math.Max(max, x.f.esticaMax); }
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: {1} formigas, {2} apoios; deslize maximo {3:0.0000} mm; pe longe do chao ate {4:0.000} mm; quadros com menos de 3 pes no chao {5:0.00}%; ultimo trecho da perna entre {6:0.00} e {7:0.00} do tamanho", a[1], c.gente.Count, apoios, desliza, longe, 100.0 * menos3 / quadros, min, max)); foreach (Andante x in c.gente) if (x.f.esticadas > 0) Console.WriteLine("  formiga " + c.gente.IndexOf(x) + ": " + x.f.esticadas + " de " + x.f.pernas + " pernas esticadas demais, por ultimo em x=" + (int)x.f.ondeEstica); if (pior.Length > 0) Console.WriteLine("onde (formiga:x): " + pior.Substring(0, Math.Min(400, pior.Length)) + " total " + pior.Split(' ').Length);
            }
            return 0;
        }
        /// <summary>Tempo por quadro em 1920 x 1080.</summary>
        static int Ritmo(string[] a)
        {
            int w = a.Length > 2 ? int.Parse(a[2]) : 1920, h = a.Length > 3 ? int.Parse(a[3]) : 1080, l = a.Length > 4 ? int.Parse(a[4]) : 3072; using (Gpu g = new Gpu(IntPtr.Zero, w, h, false)) using (Pintor p = new Pintor(g, w, h, null, l))
            {
                Cena c = Criar(a[1], p); foreach (float z in a.Length > 2 ? new float[] { 12 } : new float[] { 6, 12, 20 }) { Stopwatch s = Stopwatch.StartNew(), cpu = new Stopwatch(), mont = new Stopwatch(), env = new Stopwatch(); for (int i = 0; i < 180; i++) { cpu.Start(); c.Avancar(1 / 60f); cpu.Stop(); mont.Start(); Olhar o = c.Desenhar(z, 16 / 9f); mont.Stop(); env.Start(); p.Quadro(o, false); env.Stop(); if (i % 3 == 2) p.Esperar(); }  Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}x: {2:0.0} ms por quadro, dos quais {3:0.0} ms movendo as formigas; {4:0.0} milhoes de triangulos; montar {5:0.0} ms, enviar {6:0.0} ms", a[1], z, s.Elapsed.TotalMilliseconds / 180, cpu.Elapsed.TotalMilliseconds / 180, p.triangulos / 1e6, mont.Elapsed.TotalMilliseconds / 180, env.Elapsed.TotalMilliseconds / 180)); }
            }
            return 0;
        }
        static Cena Criar(string nome, Pintor p) { return nome == "subsolo" ? (Cena)new Subsolo(p, new CorpoGpu(p, 0)) : nome == "noite" ? (Cena)new Noite(p, new CorpoGpu(p, 0)) : new Bancada(p, nome == "soldado" ? 1 : 0, 0, .2f); }
    }
}

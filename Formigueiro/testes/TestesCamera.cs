// A câmera sem desenho: 30 minutos simulados em cada momento da colônia, com o registro das tomadas.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        /// <summary>Assiste à colônia por alguns minutos e devolve o que a câmera fez. preparo: segundos até o terreno de um plano ficar pronto.</summary>
        static string Assistir(string nome, Colonia c, double minutos, Preferencias p, bool reduzir, float asp, double preparo, bool detalhe, List<string> prob, bool faixas)
        {
            byte[] antes = null; Colonia gemea = null; if (detalhe) { antes = Cofre.Empacotar(c); gemea = Cofre.Desempacotar(antes); } List<string> diario = new List<string>(); double t = 0, sem = 0, piorSem = 0, vazio = 0, dentro = 0; Tomada ant = null; double ini = 0; int curtas = 0, longas = 0, repete = 0; float maxV = 0; string rapido = ""; Dictionary<Assunto, int> usos = new Dictionary<Assunto, int>(); bool primeira = true, comecouFundando = c.abertura >= 0;
            Dictionary<int, double> pedidos = new Dictionary<int, double>(); Func<Plano, bool, bool> prep = delegate(Plano q, bool u) { int k = (q.corte ? 1 : 0) + (int)(q.alvo.x / 40) * 2 + (int)(q.alvo.y / 40) * 1000 + (int)(Math.Log(q.zoom) * 2) * 100000; double d; if (!pedidos.TryGetValue(k, out d)) pedidos[k] = d = t; return t - d >= preparo; };
            Diretor dir = new Diretor(c, delegate(float x, float z) { return 0; }, prep, null, p, reduzir, 7 + nome.GetHashCode()); double jaFoi = 0; dir.anotar = delegate(Tomada n)
            {
                if (ant != null && ant.assunto != Assunto.Fundacao && ant.dur < 1e8) { double d = t - ini; double[] lim = { p.enquadre == Enquadre.MaisPerto ? 26 : 28, 60, 30 }, max = { 60, 120, 62 }; if (d < lim[(int)ant.classe] - .5 && jaFoi == dir.vazias) curtas++; if (d > max[(int)ant.classe] + 16) longas++; } jaFoi = dir.vazias; if (ant != null && ant.assunto == n.assunto && n.assunto != Assunto.Geral && n.assunto != Assunto.Fundacao && n.assunto != Assunto.Jardim) repete++;
                if (primeira && !comecouFundando && n.classe != Classe.Aberto) prob.Add(nome + ": a sessão não abriu no plano aberto"); primeira = false; int u; usos.TryGetValue(n.assunto, out u); usos[n.assunto] = u + 1; diario.Add(F("{0,5:0} s  {1,-7} {2,-13} {3:0.0}x a {4:0.0}x por {5:0} s", t, n.classe, n.assunto, n.a.zoom, n.b.zoom, n.dur)); ant = n; ini = t;
            };
            Plano a = new Plano(); int passos = 0; const float dt = 1 / 30f; int N = (int)(minutos * 60 / dt); DateTime q0 = Inicio; bool tem = false; for (int i = 0; i < N; i++)
            {
                t += dt; if (i % 3 == 0) { c.Passo(q0, 1, false); passos++; } bool corta; Plano b = dir.Quadro(dt, asp, out corta); if (float.IsNaN(b.alvo.x + b.alvo.y + b.alvo.z + b.zoom) || b.zoom <= 0) { prob.Add(nome + ": plano inválido aos " + (int)t + " s"); break; }
                if (tem && !corta && b.corte == a.corte) { float v = ((b.alvo - a.alvo).Tam * b.zoom * 2 + Math.Abs(b.zoom / a.zoom - 1) * 540) / dt; if (v > maxV) { maxV = v; rapido = dir.atual.assunto + (dir.Viajando ? " viajando" : "") + " aos " + (int)t + " s"; } } else if (tem && !corta) prob.Add(nome + ": trocou de lado sem fusão"); a = b; tem = true; if (b.zoom < 1.2f && b.corte) { piorSem = Math.Max(piorSem, sem); sem = 0; } else sem += dt; if (i % 15 == 0) { dentro += .5; if (dir.Contar(b) == 0) vazio += .5; }
            }
            piorSem = Math.Max(piorSem, sem); double tot = dir.gasto.Sum(); string r = F("{0,-14} aberto {1:0}%, médio {2:0}%, macro {3:0}%; {4} tomadas, {5} assuntos; placa a cada {6:0} s no máximo; vazio {7:0.0}%; até {8:0} pontos por segundo ({9})", nome, 100 * dir.gasto[0] / tot, 100 * dir.gasto[1] / tot, 100 * dir.gasto[2] / tot, diario.Count, usos.Count, piorSem, 100 * vazio / dentro, maxV, rapido);
            if (piorSem > 300 && !comecouFundando) prob.Add(nome + ": " + (int)piorSem + " s sem a plaquinha"); if (curtas > 0) prob.Add(nome + ": " + curtas + " tomadas curtas demais"); if (longas > 0) prob.Add(nome + ": " + longas + " longas demais"); if (repete > 0) prob.Add(nome + ": repetiu assunto " + repete + " vezes"); if (vazio / dentro > (c.Populacao < 80 ? .06 : .02) && !comecouFundando) prob.Add(nome + ": " + (int)(100 * vazio / dentro) + "% do tempo sem formiga no quadro");
            double[] m = p.enquadre == Enquadre.MaisPerto ? new[] { .10, .45, .45 } : new[] { .25, .45, .30 }; if (faixas) for (int k = 0; k < 3; k++) if (Math.Abs(dir.gasto[k] / tot - m[k]) > .08) prob.Add(nome + ": " + (Classe)k + " em " + (int)(100 * dir.gasto[k] / tot) + "% do tempo");
            if (gemea != null) { for (int i = 0; i < passos; i++) gemea.Passo(q0, 1, false); bool igual = Cofre.Empacotar(gemea).SequenceEqual(Cofre.Empacotar(c)); if (!igual) prob.Add(nome + ": a câmera mudou a colônia"); else r += "; colônia idêntica à que ninguém filmou"; } return detalhe ? r + "\n    " + string.Join("\n    ", diario) : r;
        }
        static void TestarCamera(double minutos, string so)
        {
            string pasta = Environment.GetEnvironmentVariable("AMOSTRAS"); List<string> prob = new List<string>(); string[] nomes = { "dia420", "dia3", "dia16", "dia60", "dia161", "dia800", "dia1500", "Aranha", "Alagamento", "Seca", "FolhaGigante", "Praga", "Forideos", "revoada", "semrainha", "fundação", "mais perto", "aberto fixo", "em pé", "sem movimento" }; if (so != null) nomes = new[] { so }; string[] r = new string[nomes.Length];
            Parallel.For(0, nomes.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 3) }, i =>
            {
                string n = nomes[i]; Preferencias p = new Preferencias(); float asp = 16 / 9f; bool red = false; string am = n; if (n == "mais perto") { p.enquadre = Enquadre.MaisPerto; am = "dia161"; } if (n == "aberto fixo") { p.enquadre = Enquadre.AbertoFixo; am = "dia161"; } if (n == "em pé") { asp = 9 / 16f; am = "dia161"; } if (n == "sem movimento") { red = true; am = "dia161"; }
                Colonia c = n == "fundação" ? new Colonia(5, 1, "", Inicio) : Amostra(pasta, am); List<string> meus = new List<string>(); r[i] = Assistir(n, c, minutos, p, red, asp, 1.2, so != null || i == 0 || n == "Aranha", meus, i == 0 || n == "dia800" || n == "mais perto"); lock (prob) prob.AddRange(meus);
            });
            foreach (string x in r) Console.WriteLine("  " + (so != null ? x : x.Split('\n')[0])); Confere(prob.Count == 0, nomes.Length + " situações filmadas por " + minutos + " min: " + prob.Count + " problemas"); foreach (string x in prob) Console.WriteLine("    " + x);
        }
    }
}

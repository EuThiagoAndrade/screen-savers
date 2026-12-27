// Testes do que não pode falhar: a colônia volta exatamente como estava, e nenhuma gravação interrompida ou arquivo estragado apaga meses de história.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        static Colonia Copia(Colonia c) { return Cofre.Desempacotar(Cofre.Empacotar(c)); }
        static bool Iguais(Colonia a, Colonia b) { return Motor.Cru(a).SequenceEqual(Motor.Cru(b)); }
        /// <summary>Leva uma colônia até certo dia, sem vigiar nada.</summary>
        static Colonia Ate(int semente, int dias, int fator) { Colonia c = new Colonia(semente, 1, "", Inicio); double h = 0; while (c.eco.dia < dias && !c.encerrada) { c.Passo(Relogio(c, h), fator, false); h += fator / 36000.0; } return c; }
        static void Andar(Colonia c, int passos, int ritmo, DateTime de, double seg) { for (int i = 0; i < passos; i++) c.Passo(de.AddSeconds(i * seg), ritmo, false); }

        static void TestarEstado()
        {
            string pasta = Path.Combine(Path.GetTempPath(), "formigueiro-teste-" + Process.GetCurrentProcess().Id); Cofre.Pasta = pasta; Directory.CreateDirectory(pasta); object tr = new object(); List<string> saida = new List<string>(); Action<bool, string> diz = delegate(bool ok, string o) { lock (tr) Confere(ok, o); };
            // ---- continuidade, em situações diferentes
            string[] nomes = { "abertura", "semana 13, em obra", "aranha", "alagamento", "folha gigante", "praga e moscas", "revoada", "sem rainha", "vários dias a 20x" }; Colonia[] bases = new Colonia[nomes.Length]; bases[0] = new Colonia(5, 1, "Teste", Inicio); Colonia[] prontas = new Colonia[3]; Parallel.For(0, 3, i => { prontas[i] = Ate(21 + i, i == 2 ? 200 : 88, 20); });
            Parallel.For(0, nomes.Length, i =>
            {
                Colonia a = i == 0 ? bases[0] : Copia(prontas[i == 6 || i == 7 ? 2 : i % 2]); DateTime q = new DateTime(2026, 11, 10, 14, 0, 0); if (i == 2) { a.eco.Comecar(TipoEvento.Aranha, q); a.IniciarEvento(TipoEvento.Aranha); } if (i == 3) { a.eco.Comecar(TipoEvento.Alagamento, q); a.IniciarEvento(TipoEvento.Alagamento); } if (i == 4) { a.eco.Comecar(TipoEvento.FolhaGigante, q); a.IniciarEvento(TipoEvento.FolhaGigante); } if (i == 5) { a.eco.Comecar(TipoEvento.Forideos, q); a.eco.praga = 0; a.doenca[0] = 1; }
                if (i == 6) { a.eco.madura = true; a.eco.revoadaAviso = a.eco.dia - 14; a.eco.Hora(q); } if (i == 7) { a.eco.rainhaViva = false; a.eco.diaMorteRainha = a.eco.dia; } int r = i == 8 ? 20 : i % 3 == 0 ? 4 : 1; double seg = i == 8 ? 40 : .1; Colonia b = Copia(a); bool igual0 = Iguais(a, b); Andar(a, 5000, r, q, seg); Colonia d = Copia(a); Andar(a, 5000, r, q.AddSeconds(5000 * seg), seg); Andar(b, 10000, r, q, seg); Andar(d, 5000, r, q.AddSeconds(5000 * seg), seg); diz(igual0 && Iguais(a, d) && Iguais(a, b), "continuidade, " + nomes[i] + ": 5.000 + salvar + 5.000 = 10.000 passos" + (a.resgates > prontas[0].resgates + 40 ? " (" + a.resgates + " resgates)" : ""));
            });
            // ---- troca de ritmo e câmera
            { Colonia a = Copia(prontas[0]); int dia = a.eco.dia, pop = a.Populacao, cav = a.mundo.cavadas; string antes = string.Join(";", a.eco.marcos.Select(m => m.dia + m.texto)); Andar(a, 100, 1, Inicio, .1); Andar(a, 100, 4, Inicio, .1); diz(a.eco.dia == dia && string.Join(";", a.eco.marcos.Select(m => m.dia + m.texto)).StartsWith(antes) && a.mundo.cavadas >= cav, "trocar o ritmo não altera o que já aconteceu"); }
            // ---- a sessão: nada retroativo, saltos limitados, limite, leitura
            DateTime relogio = Inicio; Func<DateTime> rel = delegate { return relogio; }; Preferencias pf = new Preferencias { limiteHoras = 2, nome = "Terra Nova" }; Cofre.Gravar(Cofre.Empacotar(prontas[0])); Motor mo = Motor.Abrir(pf, rel, true); diz(mo.escreve && mo.c.eco.dia == prontas[0].eco.dia, "abre a colônia salva"); for (int i = 0; i < 600; i++) { mo.Avancar(1 / 60.0); relogio = relogio.AddSeconds(1 / 60.0); } diz(mo.c.passo - prontas[0].passo == 100, "10 segundos de tela dão 100 passos (" + (mo.c.passo - prontas[0].passo) + ")"); mo.Encerrar(); byte[] saiu = Motor.Cru(mo.c);
            relogio = relogio.AddDays(3); mo = Motor.Abrir(pf, rel, true); diz(Motor.Cru(mo.c).SequenceEqual(saiu), "três dias com o PC desligado não mudam nada"); long p0 = mo.c.passo; mo.Avancar(8 * 3600); diz(mo.c.passo - p0 <= 3, "um atraso de 8 horas avança no máximo 250 ms (" + (mo.c.passo - p0) + " passos)");
            mo.sessao = mo.limite - .05; mo.Avancar(.1); p0 = mo.c.passo; byte[] arq = File.ReadAllBytes(Cofre.Principal); DateTime gr = File.GetLastWriteTimeUtc(Cofre.Principal); for (int i = 0; i < 400; i++) mo.Avancar(.1); diz(mo.noLimite && mo.c.passo == p0, "no limite da sessão a colônia para"); Motor lei = Motor.Abrir(pf, rel, false); for (int i = 0; i < 400; i++) lei.Avancar(.1); lei.GravarJa(); diz(lei.c.passo == p0 && File.GetLastWriteTimeUtc(Cofre.Principal) == gr && File.ReadAllBytes(Cofre.Principal).SequenceEqual(arq), "prévia, configurações e Visitar não avançam nem gravam"); mo.Encerrar();
            using (FileStream outro = new FileStream(Cofre.Arq("em-uso"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None)) { Motor dois = Motor.Abrir(pf, rel, true); diz(!dois.escreve && dois.c.passo == p0, "a segunda instância só lê"); } File.Delete(Cofre.Arq("em-uso"));
            // ---- arquivos estragados
            string av; byte[] bom = Cofre.Empacotar(prontas[1]); Cofre.Gravar(bom); Cofre.Gravar(Cofre.Empacotar(prontas[0])); byte[] x = File.ReadAllBytes(Cofre.Principal); File.WriteAllBytes(Cofre.Principal, x.Take(x.Length / 2).ToArray()); Colonia rec = Cofre.Abrir(true, out av); diz(rec != null && Iguais(rec, prontas[1]) && av != null && Directory.GetFiles(pasta, "colonia-estragado-*").Length == 1, "arquivo cortado ao meio: usa a cópia e guarda o ruim");
            x[x.Length / 2] ^= 64; File.WriteAllBytes(Cofre.Principal, x); rec = Cofre.Abrir(false, out av); diz(rec != null && av != null, "um só bit trocado é percebido"); byte[] fut = Cofre.Selar(new byte[] { 1, 2, 3 }, Colonia.Versao + 1); File.WriteAllBytes(Cofre.Principal, fut); mo = Motor.Abrir(pf, rel, true); mo.GravarJa(); mo.Encerrar(); diz(File.ReadAllBytes(Cofre.Principal).SequenceEqual(fut) && mo.aviso != null, "arquivo de versão mais nova não é tocado"); Cofre.Soltar();
            File.WriteAllText(Cofre.Arq("preferencias.ini"), "ritmo=99\r\naranha=\0\0lixo\r\n====\r\nlimiteHoras=abc\r\nnome=" + new string('x', 90)); byte[] pr = File.ReadAllBytes(Cofre.Principal); Preferencias v = Preferencias.Ler(); diz(v.ritmo == 1 && v.aranha == OpAranha.SoDeLonge && v.limiteHoras == 8 && v.nome.Length == 24 && File.ReadAllBytes(Cofre.Principal).SequenceEqual(pr), "preferências estragadas voltam ao padrão sem tocar na colônia");
            Preferencias g = new Preferencias { nome = "Casa da Lua", ritmo = 4, aranha = OpAranha.Sem, enquadre = Enquadre.MaisPerto, plaquinha = false, resumo = false, escurecer = Escurecer.Leve, movimento = Mov.Sim, qualidade = Qualidade.Economica, telaLigada = false, limiteHoras = 0, aoLimite = AoLimite.Parado, monitor = @"\\.\DISPLAY2", espelhar = true, cidade = "coordenadas", latitude = -15.6, longitude = -56.1 }; g.Gravar(); diz(Preferencias.Ler().EmTexto() == g.EmTexto(), "as 15 opções voltam como foram gravadas");
            // ---- diário
            foreach (string a in Directory.GetFiles(pasta, "colonia*")) File.Delete(a); Preferencias p20 = new Preferencias { ritmo = 1, limiteHoras = 0 }; DateTime t0 = Inicio; relogio = t0; mo = Motor.Abrir(p20, rel, true); mo.ritmo = 20; for (int i = 0; i < 1850 + 1800 * 40; i++) { mo.UmPasso(); relogio = relogio.AddSeconds(2 * 3.7); } mo.Encerrar(); Historia h = Historia.Ler(mo.c.numero); Colonia vi = h.Vitrine(); h.Mostrar(vi, -1, h.dias.Count - 1); int dif = 0, doDia = mo.c.mundo.doDia.Count; for (int i = 0; i < Mundo.N; i++) if ((vi.mundo.cel[i] == Mundo.Vao) != (mo.c.mundo.cel[i] == Mundo.Vao)) dif++;
            int total = h.dias.Count; diz(total == mo.c.eco.dia + 1 && total >= 40 && dif <= doDia && dif < 60, h.dias.Count + " dias no diário; o ninho refeito difere em " + dif + " células, as cavadas hoje (" + doDia + ")"); h.Mostrar(vi, h.dias.Count - 1, 0); h.Mostrar(vi, 0, h.dias.Count - 1); int d2 = 0; for (int i = 0; i < Mundo.N; i++) if ((vi.mundo.cel[i] == Mundo.Vao) != (mo.c.mundo.cel[i] == Mundo.Vao)) d2++; diz(d2 == dif, "o time-lapse volta e vai sem perder nada"); long tam = new FileInfo(Historia.Arquivo(mo.c.numero)).Length; diz(tam < 3000000, "diário de 40 dias: " + tam / 1024 + " KB"); string[] rs = Historia.Resumo(mo.c, h, relogio); diz(rs.Length > 0 && rs.Length <= 3, "resumo: " + string.Join(" ", rs));
            using (FileStream s = new FileStream(Historia.Arquivo(mo.c.numero), FileMode.Open)) s.SetLength(s.Length - 37); diz(Historia.Ler(mo.c.numero).dias.Count == total - 1, "diário cortado no fim perde só o último dia"); int num = mo.c.numero; diz(Motor.Recomecar(p20, relogio) && Cofre.Livro().Count == 1 && Cofre.Abrir(false, out av).numero == num + 1 && File.Exists(Historia.Arquivo(num)), "recomeçar guarda a colônia no Livro e funda outra");
            // ---- processo derrubado durante a gravação
            Colonia c0 = Copia(prontas[0]); string pm = Path.Combine(pasta, "queda"); Directory.CreateDirectory(pm); Cofre.Pasta = pm; Cofre.Gravar(Cofre.Empacotar(c0)); Cofre.Gravar(Cofre.Empacotar(c0)); int bons = 0, voltas = 14; Random rnd = new Random(7); int maisNovo = 0;
            for (int k = 0; k < voltas; k++) { using (Process pc = Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName, "matar \"" + pm + "\"") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })) { pc.StandardOutput.ReadLine(); Thread.Sleep(rnd.Next(15, 160)); pc.Kill(); pc.WaitForExit(); } Colonia z = Cofre.Abrir(false, out av); if (z != null && z.passo >= maisNovo) { bons++; maisNovo = (int)z.passo; } } diz(bons == voltas, bons + " de " + voltas + " quedas no meio da gravação deixaram a colônia inteira"); Cofre.Pasta = pasta; Directory.Delete(pasta, true);
        }
        static void GravarSemParar(string pasta) { Cofre.Pasta = pasta; string av; Colonia c = Cofre.Abrir(false, out av); Console.WriteLine("pronto"); Console.Out.Flush(); while (true) { c.passo++; Cofre.Gravar(Cofre.Empacotar(c)); } }

        /// <summary>Da abertura ao fim, com as formigas andando: fases, eventos, revoada, morte da rainha e a última operária.</summary>
        static void TestarCiclo(int n, string pasta)
        {
            string[] r = new string[n]; bool[] ok = new bool[n]; Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 8 }, k =>
            {
                Colonia c = new Colonia(100 + k, 1, "", Inicio.AddDays(k * 77)); double h = 0; Stopwatch sw = Stopwatch.StartNew(); int maxAl = 0, rev = 0, agua = 0, ar = 0; TipoEvento ev = TipoEvento.Nenhum; Dictionary<TipoEvento, int> cont = new Dictionary<TipoEvento, int>(); List<string> fases = new List<string>();
                while (!c.encerrada && sw.Elapsed.TotalSeconds < 400) { int f = c.eco.jardins < 12 && c.eco.dia < 600 ? 20 : 80; c.Passo(c.fundada.AddHours(h * 168 / 45), f, false); h += f / 36000.0; if (c.eco.evento != ev) { ev = c.eco.evento; int x; cont.TryGetValue(ev, out x); cont[ev] = x + 1; } maxAl = Math.Max(maxAl, c.alados.Count); if (c.revoadaPasso == 1) rev++; if (c.agua > .8f) agua++; if (c.aranha.ativa) ar++; string fa = c.Fase.ToString(); if (fases.Count == 0 || fases[fases.Count - 1] != fa) fases.Add(fa); }
                if (pasta != null) Retrato(c, Path.Combine(pasta, "fim" + (100 + k) + ".png"), 3); ok[k] = c.encerrada && c.eco.dia > 1650 && c.eco.dia < 1900 && rev >= 1 && c.resgates < 200 && c.eco.jardins == 12; r[k] = F("semente {0}: fim no dia {1}, {2} revoadas (até {3} alados), eventos {4}, {5} resgates, {6} no pico, {7} marcos, fases {8}; {9:0} s", 100 + k, c.eco.dia, rev, maxAl, string.Join(" ", cont.Where(x => x.Key != TipoEvento.Nenhum).Select(x => x.Key + ":" + x.Value)), c.resgates, c.eco.picoPop, c.eco.marcos.Count, string.Join(">", fases), sw.Elapsed.TotalSeconds);
            }); foreach (string x in r) Console.WriteLine("  " + x); Confere(ok.All(x => x), n + " ciclos completos com as formigas andando");
        }
    }
}

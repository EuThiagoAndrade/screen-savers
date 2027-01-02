// Momentos de uma vida inteira, salvos em disco para fotografar sempre as mesmas cenas.
using System;
using System.Collections.Generic;
using System.IO;

namespace Formigueiro
{
    static partial class Simulador
    {
        static void Guardar(Colonia c, string pasta, string nome) { File.WriteAllBytes(Path.Combine(pasta, nome + ".dat"), Cofre.Empacotar(c)); Console.WriteLine("  " + nome + ": dia " + c.eco.dia + ", " + c.Populacao + " operárias, " + c.eco.jardins + " jardins"); }
        static Colonia Amostra(string pasta, string nome) { return Cofre.Desempacotar(File.ReadAllBytes(Path.Combine(pasta, nome + ".dat"))); }
        static void Amostras(string pasta, long semente)
        {
            Directory.CreateDirectory(pasta); Colonia c = new Colonia(semente, 1, "", Inicio); double h = 0; HashSet<string> fez = new HashSet<string>(); int[] abre = { 100, 260, 700, 1000, 1300, 1600, 1840 }; Action<string> g = delegate(string n) { if (fez.Add(n)) Guardar(c, pasta, n); };
            while (c.abertura >= 0) { c.Passo(c.fundada, 1, false); if (Array.IndexOf(abre, c.passoAbertura) >= 0) g("abertura" + c.passoAbertura); } int[] dias = { 3, 16, 60, 161, 420, 800, 1100, 1500 }; TipoEvento visto = TipoEvento.Nenhum; int calma = 0; string espera = null; int faltam = 0;
            while (!c.encerrada)
            {
                int f = espera != null || calma > 0 ? 1 : c.eco.jardins < 12 && c.eco.dia < 600 ? 20 : 80; if (calma > 0) calma--; c.Passo(c.fundada.AddHours(h * 168 / 45), f, false); h += f / 36000.0;
                if (espera == null) foreach (int d in dias) if (c.eco.dia == d && !fez.Contains("dia" + d) && c.eco.evento == TipoEvento.Nenhum) { espera = "dia" + d; faltam = 900; break; }
                if (c.eco.evento != visto) { visto = c.eco.evento; if (visto != TipoEvento.Nenhum && !fez.Contains(visto.ToString()) && c.eco.dia > 120) { espera = visto.ToString(); faltam = visto == TipoEvento.Aranha ? 1100 : visto == TipoEvento.Alagamento ? 4200 : visto == TipoEvento.FolhaGigante ? 3000 : 1500; } }
                if (espera == null && c.eco.revoadaAviso >= 8 && !fez.Contains("alados")) { espera = "alados"; faltam = 600; } if (c.revoadaPasso == 1 && !fez.Contains("revoada")) { espera = "revoada"; faltam = 3400; } if (espera == null && !c.eco.rainhaViva && !fez.Contains("semrainha") && c.eco.dia > c.eco.diaMorteRainha + 40) { espera = "semrainha"; faltam = 900; }
                if (espera != null && --faltam <= 0) { g(espera); espera = null; }
            }
            g("fim");
        }
    }
}

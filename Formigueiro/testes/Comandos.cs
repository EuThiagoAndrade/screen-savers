namespace Formigueiro
{
    static partial class Simulador
    {
        const string Lista = "economia [colônias], planos [quantos], folhaplanos arquivo [semente] [quantos], vida [colônias] [semanas] [aceleração] [pasta], estado, matar pasta (uso interno), ciclo [sementes], texturas assets saída, amostras pasta [semente], camera [minutos] [amostra], foto (ver Fotos.cs), defeitos amostra segundos [assuntos] [pasta] [sorte], pe amostra segundos pasta, folhas amostra segundos [pasta], paradas amostra [minutos], engasgos amostra segundos [sorte] [largura altura], aberto (ver TestesTela.cs), terra semente largura altura hora arquivo, abertura, filme e perfil (ver Filmes.cs e Fotos.cs), tela, fim pasta prefixo, ceu, longa pasta minutos [real], picos pasta segundos [sorte], diario semente dias pasta [número] [nome], visitar pasta prefixo, configurar pasta prefixo, preparar pasta [amostra], bancada arquivo [soldado] [giro] [incl] [zoom]";
        static bool Comando(string c, string[] a)
        {
            if (c == "economia") { TestarEconomia(a.Length > 1 ? int.Parse(a[1]) : 200); return true; }
            if (c == "planos") { TestarPlanos(a.Length > 1 ? int.Parse(a[1]) : 60); return true; }
            if (c == "folhaplanos") { DesenharPlanos(a[1], a.Length > 2 ? int.Parse(a[2]) : 1, a.Length > 3 ? int.Parse(a[3]) : 9); return true; }
            if (c == "vida") { TestarVida(a.Length > 1 ? int.Parse(a[1]) : 6, a.Length > 2 ? int.Parse(a[2]) : 60, a.Length > 3 ? int.Parse(a[3]) : 20, a.Length > 4 ? a[4] : null); return true; }
            if (c == "estado") { TestarEstado(); return true; }
            if (c == "texturas") { Texturas.Gerar(a[1], a[2]); return true; }
            if (c == "bancada") { System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); Gpu g = new Gpu(System.IntPtr.Zero, 1920, 1080, false); Pintor p = new Pintor(g, 1920, 1080, false); System.Console.WriteLine("pintor " + w.ElapsedMilliseconds + " ms"); System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture; Bancada b = new Bancada(p, a.Length > 2 ? float.Parse(a[2], ci) : 0, a.Length > 3 ? float.Parse(a[3], ci) : .5f, a.Length > 4 ? float.Parse(a[4], ci) : .35f); System.Console.WriteLine("modelos " + w.ElapsedMilliseconds + " ms"); b.Avancar(.1f); p.Quadro(b.Desenhar(a.Length > 5 ? float.Parse(a[5], ci) : 40, 1920 / 1080f)); p.Mostrar(false, 0, 0, 1, 0, 1, 0, 0); p.Gravar(a[1]); return true; }
            if (c == "amostras") { Amostras(a[1], a.Length > 2 ? long.Parse(a[2]) : 100); return true; }
            if (c == "defeitos") { Defeitos(a); return true; } if (c == "folhas") { MedirFolhas(a); return true; } if (c == "pe") { PeDaPlanta(a); return true; } if (c == "engasgos") { Engasgos(a); return true; } if (c == "paradas") { Paradas(a); return true; }
            if (c == "foto") { Fotografar(a); return true; }
            if (c == "camera") { TestarCamera(a.Length > 1 ? double.Parse(a[1], I) : 30, a.Length > 2 ? a[2] : null); return true; }
            if (c == "preparar") { Preparar(a[1], a.Length > 2 ? a[2] : null); return true; }
            if (c == "tela") { TestarTela(); return true; }
            if (c == "terra") { System.Diagnostics.Stopwatch s = System.Diagnostics.Stopwatch.StartNew(); using (System.Drawing.Bitmap b = Extensao.Fotografar(long.Parse(a[1]), new Preferencias { cidade = "Cuiabá" }, int.Parse(a[2]), int.Parse(a[3]), 1, new System.DateTime(2026, 6, 10, int.Parse(a[4]), 0, 0, System.DateTimeKind.Utc))) { System.Console.WriteLine("terra em " + s.ElapsedMilliseconds + " ms, " + b.Width + "x" + b.Height); b.Save(a[5]); } return true; }
            if (c == "diario") { Diario(long.Parse(a[1]), int.Parse(a[2]), a[3], a.Length > 4 ? int.Parse(a[4]) : 1, a.Length > 5 ? a[5] : ""); return true; }
            if (c == "visitar") { VerVisitar(a[1], a[2]); return true; }
            if (c == "configurar") { VerConfigurar(a[1], a[2]); return true; }
            if (c == "fim") { VerFim(a[1], a[2]); return true; }
            if (c == "ceu") { TestarCeu(); return true; }
            if (c == "aberto") { Aberto(a); return true; }
            if (c == "longa") { Longa(a[1], int.Parse(a[2]), a.Length > 3 && a[3] == "real"); return true; }
            if (c == "picos") { Picos(a[1], int.Parse(a[2]), a.Length > 3 ? long.Parse(a[3]) : 1); return true; }
            if (c == "remexer") { Remexer(int.Parse(a[1]), a.Length < 3 || a[2] != "sem", a.Length > 2 && a[2] == "degraus"); return true; }
            if (c == "abertura") { MedirAbertura(); return true; }
            if (c == "filme") { Filmar(a); return true; }
            if (c == "perfil") { Perfil(a); return true; }
            if (c == "matar") { GravarSemParar(a[1]); return true; }
            if (c == "ciclo") { TestarCiclo(a.Length > 1 ? int.Parse(a[1]) : 4, a.Length > 2 ? a[2] : null); return true; }
            return false;
        }
    }
}

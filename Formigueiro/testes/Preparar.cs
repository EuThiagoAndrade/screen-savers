// Deixa prontos os shaders e a colônia de exemplo que vão embutidos no programa. O build.ps1 chama antes de compilar.
using System;
using System.IO;
using System.Threading.Tasks;

namespace Formigueiro
{
    static partial class Simulador
    {
        static void Preparar(string pasta, string exemplo)
        {
            Directory.CreateDirectory(pasta); string[] e = Pintor.Entradas; string fonte = Recursos.Texto("Cena.hlsl"); int feitos = 0; foreach (string velho in Directory.GetFiles(pasta, "*.cso")) { bool serve = velho.EndsWith("-" + Pintor.Marca(fonte) + ".cso") || velho.EndsWith("-" + Pintor.Marca("#define ECO\n" + fonte) + ".cso"); if (!serve) File.Delete(velho); }
            Parallel.For(0, e.Length * 2, i => { bool eco = i >= e.Length; string f = (eco ? "#define ECO\n" : "") + fonte, arq = Path.Combine(pasta, (eco ? "eco-" : "") + e[i % e.Length] + "-" + Pintor.Marca(f) + ".cso"); if (File.Exists(arq)) return; File.WriteAllBytes(arq, Pintor.Shader(e[i % e.Length], eco)); System.Threading.Interlocked.Increment(ref feitos); });
            if (exemplo != null) File.Copy(exemplo, Path.Combine(pasta, "exemplo.dat"), true); Console.WriteLine(feitos + " shaders novos, " + e.Length * 2 + " no total" + (File.Exists(Path.Combine(pasta, "exemplo.dat")) ? ", com a colônia de exemplo" : ""));
        }
    }
}

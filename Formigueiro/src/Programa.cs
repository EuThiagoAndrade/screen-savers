// Entrada do Formigueiro. /s mostra em tela cheia, /p <janela> é a prévia do Windows, /c abre as configurações e /visitar, o modo Visitar.
// Instalado com o nome Visitar.exe, abre direto a visita. /atalho põe a visita no menu Iniciar e /conferir testa os shaders embutidos.
// O Windows às vezes manda /c:123, usa hífen ou letras maiúsculas; tudo isso vale. Sem argumento, abre as configurações.
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using WF = System.Windows.Forms;

[assembly: AssemblyTitle("Formigueiro")]
[assembly: AssemblyDescription("Formigueiro: protetor de tela com uma colônia de saúvas que cresce com o tempo")]
[assembly: AssemblyProduct("Formigueiro")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace Formigueiro
{
    static class Programa
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "/conferir") return Pintor.ShadersProntos() ? 0 : 1;
            if (args.Length == 1 && args[0] == "/atalho") return Atalho() ? 0 : 1;
            AppDomain.CurrentDomain.UnhandledException += delegate(object o, UnhandledExceptionEventArgs e) { Exception x = e.ExceptionObject as Exception; if (x != null) Cofre.Anotar(x); };
            try
            {
                WF.Application.EnableVisualStyles(); long alca = 0; string modo = args.Length == 0 && Path.GetFileName(Assembly.GetExecutingAssembly().Location).StartsWith("visitar", StringComparison.OrdinalIgnoreCase) ? "visitar" : Argumentos.Ler(args, out alca);
                if (modo == "s") Protetor.Rodar(0, null, null, null);
                else if (modo == "p") Previa.Rodar(new IntPtr(alca));
                else if (modo == "medir") Protetor.Rodar((int)alca, Argumentos.Canto(args, "canto"), Argumentos.Canto(args, "outro"), Argumentos.Canto(args, "depois"));
                else if (modo == "visitar") Visitar.Abrir();
                else Configurar.Abrir(new IntPtr(alca)); return 0;
            }
            catch (Exception e) { Cofre.Anotar(e); return 1; }
        }
        /// <summary>Põe "Visitar a colônia" no menu Iniciar, apontando para este arquivo.</summary>
        static bool Atalho()
        {
            try
            {
                string eu = Assembly.GetExecutingAssembly().Location, pasta = Environment.GetFolderPath(Environment.SpecialFolder.Programs); Type tipo = Type.GetTypeFromProgID("WScript.Shell"); if (tipo == null || pasta == "") return false; Directory.CreateDirectory(pasta);
                object shell = Activator.CreateInstance(tipo), a = tipo.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { Path.Combine(pasta, "Visitar a colônia.lnk") }); Type q = a.GetType(); Action<string, string> por = delegate(string k, string v) { q.InvokeMember(k, BindingFlags.SetProperty, null, a, new object[] { v }); };
                por("TargetPath", eu); por("WorkingDirectory", Path.GetDirectoryName(eu)); por("Description", "Abre o formigueiro em uma janela, com o tempo parado"); q.InvokeMember("Save", BindingFlags.InvokeMethod, null, a, null); return true;
            }
            catch (Exception e) { Cofre.Anotar(e); return false; }
        }
    }
}

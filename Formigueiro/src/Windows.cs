// O que o programa pede ao Windows: energia, monitores, efeitos e um relógio fino para o ritmo dos quadros.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using WF = System.Windows.Forms;

namespace Formigueiro
{
    static class Win
    {
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr depois, int x, int y, int w, int a, uint f);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out Ret r);
        [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h, int m, IntPtr a, IntPtr b);
        [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int m, IntPtr a, IntPtr b);
        [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a, int b, out int v, int f);
        [DllImport("user32.dll", SetLastError = true)] static extern IntPtr RegisterPowerSettingNotification(IntPtr h, ref Guid g, int f);
        [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint f);
        [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateWaitableTimerEx(IntPtr seg, string nome, uint tipo, uint acesso);
        [DllImport("kernel32.dll")] static extern bool SetWaitableTimer(IntPtr h, ref long quando, int periodo, IntPtr f, IntPtr arg, bool acorda);
        [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);
        [StructLayout(LayoutKind.Sequential)] public struct Ret { public int l, t, r, b; }

        /// <summary>Chame sempre da mesma linha de execução: o pedido pertence a ela.</summary>
        public static void SegurarTela(bool sim) { SetThreadExecutionState(sim ? 0x80000003u : 0x80000000u); }
        public static bool NaBateria { get { return WF.SystemInformation.PowerStatus.PowerLineStatus == WF.PowerLineStatus.Offline; } }
        public static bool MenosMovimento { get { int v; return SystemParametersInfo(0x1042, 0, out v, 0) && v == 0; } }
        /// <summary>Pede avisos de monitor apagado e aceso. Chegam em WM_POWERBROADCAST.</summary>
        public static void AvisarMonitor(IntPtr h) { Guid g = new Guid("6fe69556-704a-47a0-8f24-c28d936fda47"); RegisterPowerSettingNotification(h, ref g, 0); }
        public static void DesligarMonitor(IntPtr h) { PostMessage(h, 0x112, new IntPtr(0xF170), new IntPtr(2)); }

        static IntPtr fino; static bool afinou;
        /// <summary>Espera fina, sem depender da resolução do relógio do Windows.</summary>
        public static void Esperar(double s) { if (s <= 0) return; if (!afinou) { afinou = true; timeBeginPeriod(1); fino = CreateWaitableTimerEx(IntPtr.Zero, null, 2, 0x1F0003); } long q = -(long)(s * 1e7); if (fino == IntPtr.Zero || !SetWaitableTimer(fino, ref q, 0, IntPtr.Zero, IntPtr.Zero, false)) Thread.Sleep(Math.Max(1, (int)(s * 1000))); else WaitForSingleObject(fino, (uint)(s * 1000 + 50)); }

        // ---- monitores
        public static WF.Screen Monitor(string nome) { foreach (WF.Screen s in WF.Screen.AllScreens) if (nome != "" && string.Equals(s.DeviceName, nome, StringComparison.OrdinalIgnoreCase)) return s; return WF.Screen.PrimaryScreen; }
        /// <summary>Nomes que uma pessoa entende: número, tamanho e posição.</summary>
        public static List<KeyValuePair<string, string>> Monitores()
        {
            List<KeyValuePair<string, string>> l = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("", "Monitor principal") }; int n = 0; foreach (WF.Screen s in WF.Screen.AllScreens) { n++; if (WF.Screen.AllScreens.Length > 1) l.Add(new KeyValuePair<string, string>(s.DeviceName, "Monitor " + n + ", " + s.Bounds.Width + " × " + s.Bounds.Height + (s.Bounds.Height > s.Bounds.Width ? ", em pé" : "") + (s.Primary ? " (principal)" : ""))); } return l;
        }
    }
}

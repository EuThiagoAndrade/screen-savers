// Entende os argumentos do Windows em todas as formas em que eles aparecem.
using System;
using System.Drawing;
using System.Globalization;

namespace Formigueiro
{
    static class Argumentos
    {
        /// <summary>Devolve s, p, c, visitar ou medir. O número é a janela do Windows ou, em medir, os segundos.</summary>
        public static string Ler(string[] a, out long numero)
        {
            numero = 0; if (a == null || a.Length == 0) return "c"; string t = (a[0] ?? "").Trim().ToLowerInvariant(); if (t.Length == 0) return "c"; if (t[0] == '/' || t[0] == '-') t = t.Substring(1); string n = null; int i = t.IndexOfAny(new[] { ':', '=' }); if (i >= 0) { n = t.Substring(i + 1); t = t.Substring(0, i); } else if (a.Length > 1) n = a[1];
            if (n != null) { n = n.Trim(); if (n.Length > 0 && !long.TryParse(n, NumberStyles.Integer, CultureInfo.InvariantCulture, out numero)) numero = 0; }
            if (t == "s") return "s"; if (t == "p" || t == "l") return numero != 0 ? "p" : "c"; if (t == "visitar") return "visitar"; if (t == "medir") { numero = numero <= 0 ? 20 : numero; return "medir"; } return "c";
        }
        /// <summary>Lugar das janelas de teste: canto=x,y,largura,altura e, para o segundo monitor, outro=x,y,largura,altura.</summary>
        public static Rectangle? Canto(string[] a, string nome) { foreach (string s in a) if (s.StartsWith(nome + "=")) { string[] q = s.Substring(nome.Length + 1).Split(','); int x, y, w, h; if (q.Length == 4 && int.TryParse(q[0], out x) && int.TryParse(q[1], out y) && int.TryParse(q[2], out w) && int.TryParse(q[3], out h)) return new Rectangle(x, y, w, h); } return null; }
    }
}

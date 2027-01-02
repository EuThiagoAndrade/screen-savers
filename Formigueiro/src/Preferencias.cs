// As preferências da pessoa, em um arquivo de texto separado da colônia. Qualquer coisa ilegível volta ao padrão.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Formigueiro
{
    enum OpAranha { Normal, SoDeLonge, Sem } enum Enquadre { Documentario, MaisPerto, AbertoFixo } enum Escurecer { Nao, Leve, Medio } enum Mov { Windows, Sim, Nao } enum Qualidade { Automatica, Alta, Economica } enum AoLimite { TelaPreta, DesligarMonitor, Parado } enum Outros { Apagar, Espelhar, Terra }

    sealed class Preferencias
    {
        public string nome = ""; public int ritmo = 1; public OpAranha aranha = OpAranha.SoDeLonge; public Enquadre enquadre; public bool plaquinha = true, resumo = true; public Escurecer escurecer = Escurecer.Medio; public Mov movimento; public Qualidade qualidade; public bool telaLigada = true; public int limiteHoras = 8; public AoLimite aoLimite; public string monitor = ""; public Outros outros; public string cidade = ""; public double latitude, longitude;
        static string Arq { get { return Cofre.Arq("preferencias.ini"); } }
        static T Um<T>(Dictionary<string, string> d, string k, T padrao) where T : struct { string v; T r; return d.TryGetValue(k, out v) && Enum.TryParse(v, true, out r) && Enum.IsDefined(typeof(T), r) ? r : padrao; }
        static bool Sim(Dictionary<string, string> d, string k, bool padrao) { string v; return !d.TryGetValue(k, out v) ? padrao : v == "sim" ? true : v == "nao" ? false : padrao; }
        static double Num(Dictionary<string, string> d, string k, double padrao, double min, double max) { string v; double r; return d.TryGetValue(k, out v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out r) && r >= min && r <= max ? r : padrao; }
        public static Preferencias Ler() { try { return File.Exists(Arq) ? DeTexto(File.ReadAllText(Arq, Encoding.UTF8)) : new Preferencias(); } catch (Exception) { return new Preferencias(); } }
        public static Preferencias DeTexto(string t)
        {
            Preferencias p = new Preferencias(); Dictionary<string, string> d = new Dictionary<string, string>(); foreach (string l in t.Split('\n')) { int i = l.IndexOf('='); if (i > 0) d[l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim(); } string v;
            if (d.TryGetValue("nome", out v)) p.nome = Limpo(v); int r = (int)Num(d, "ritmo", 1, 1, 4); p.ritmo = r == 2 || r == 4 ? r : 1; p.aranha = Um(d, "aranha", p.aranha); p.enquadre = Um(d, "enquadramento", p.enquadre); p.plaquinha = Sim(d, "plaquinha", true); p.resumo = Sim(d, "resumo", true); p.escurecer = Um(d, "escurecer", p.escurecer); p.movimento = Um(d, "reduzirMovimento", p.movimento); p.qualidade = Um(d, "qualidade", p.qualidade);
            p.telaLigada = Sim(d, "telaLigada", true); int h = (int)Num(d, "limiteHoras", 8, 0, 12); p.limiteHoras = h == 0 || h == 2 || h == 4 || h == 12 ? h : 8; p.aoLimite = Um(d, "aoLimite", p.aoLimite); if (d.TryGetValue("monitor", out v)) p.monitor = v; p.outros = Um(d, "outros", Sim(d, "espelhar", false) ? Outros.Espelhar : Outros.Apagar);   /* "espelhar" é como as versões antigas guardavam */ if (d.TryGetValue("cidade", out v)) p.cidade = v; p.latitude = Num(d, "latitude", 0, -90, 90); p.longitude = Num(d, "longitude", 0, -180, 180); return p;
        }
        public static string Limpo(string v) { StringBuilder b = new StringBuilder(); foreach (char c in v ?? "") b.Append(char.IsControl(c) || c == '|' ? ' ' : c); string s = string.Join(" ", b.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)); return s.Length > 24 ? s.Substring(0, 24).Trim() : s; }
        static string S(bool b) { return b ? "sim" : "nao"; }
        public string EmTexto()
        {
            CultureInfo i = CultureInfo.InvariantCulture; return "nome=" + Limpo(nome) + "\r\nritmo=" + ritmo + "\r\naranha=" + aranha + "\r\nenquadramento=" + enquadre + "\r\nplaquinha=" + S(plaquinha) + "\r\nresumo=" + S(resumo) + "\r\nescurecer=" + escurecer + "\r\nreduzirMovimento=" + movimento + "\r\nqualidade=" + qualidade + "\r\ntelaLigada=" + S(telaLigada) + "\r\nlimiteHoras=" + limiteHoras + "\r\naoLimite=" + aoLimite + "\r\nmonitor=" + monitor + "\r\noutros=" + outros + "\r\ncidade=" + cidade + "\r\nlatitude=" + latitude.ToString(i) + "\r\nlongitude=" + longitude.ToString(i) + "\r\n";
        }
        public void Gravar() { Cofre.Gravar(Encoding.UTF8.GetBytes(EmTexto()), Arq, Arq + ".ant"); }
        /// <summary>Quanto do brilho fica à noite.</summary>
        public float BrilhoNoite { get { return escurecer == Escurecer.Nao ? 1 : escurecer == Escurecer.Leve ? .8f : .6f; } }
        /// <summary>Latitude e longitude do lugar escolhido, ou da capital que combina com o fuso do Windows.</summary>
        public Lugar Lugar { get { return Lugar.Achar(cidade, latitude, longitude); } }
    }
}

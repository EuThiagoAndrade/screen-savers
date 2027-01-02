// O diário da colônia: um registro compacto por dia dela, de onde saem o resumo da entrada, o time-lapse e a retrospectiva.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Formigueiro
{
    /// <summary>O ninho em um dia: contagens, jardins, monte e só as células que mudaram desde a véspera.</summary>
    sealed class Registro
    {
        public int dia, pop, crias; public DateTime quando; public int[] castas = new int[5]; public byte jardins, lixeiras, fase, evento, jardim, camaraRainha, folhas; public byte[] fungo = new byte[12], lixo = new byte[2], monte = new byte[120]; public bool rainha; public float rx, ry; public readonly List<int> celulas = new List<int>(); public readonly List<string> marcos = new List<string>();
        public Registro() { }
        public Registro(Colonia c, DateTime q, int marcosAntes)
        {
            Economia e = c.eco; dia = e.dia; quando = q; pop = c.Populacao; crias = e.Crias; castas = e.PorCasta(); jardins = (byte)e.jardins; lixeiras = (byte)e.lixeiras; fase = (byte)c.Fase; evento = (byte)e.evento; jardim = (byte)e.jardim; camaraRainha = (byte)c.rainha.camara; rainha = c.rainha.corpo; rx = c.rainha.x; ry = c.rainha.y; float f = 0; foreach (float x in c.folhas) f += x; folhas = (byte)(f / c.folhas.Length * 255);
            for (int i = 0; i < 12; i++) fungo[i] = (byte)(c.Nivel(i) * 255); for (int i = 0; i < 2; i++) lixo[i] = (byte)(Math.Min(1, c.lixo[i]) * 255); for (int i = 0; i < 120; i++) monte[i] = (byte)Math.Min(255, c.mundo.monte[i * 4] * 9); celulas.AddRange(c.mundo.doDia); for (int i = marcosAntes; i < e.marcos.Count; i++) marcos.Add(e.marcos[i].texto);
        }
        public void Passar(Fita f)
        {
            f.V(ref dia); f.V(ref pop); f.V(ref crias); f.V(ref quando); f.V(ref castas); f.V(ref jardins); f.V(ref lixeiras); f.V(ref fase); f.V(ref evento); f.V(ref jardim); f.V(ref camaraRainha); f.V(ref folhas); f.V(ref fungo); f.V(ref lixo); f.V(ref monte); f.V(ref rainha); f.V(ref rx); f.V(ref ry); f.V(celulas); int n = marcos.Count; f.V(ref n); if (f.lendo) marcos.Clear(); for (int i = 0; i < n; i++) { string s = f.lendo ? null : marcos[i]; f.V(ref s); if (f.lendo) marcos.Add(s); }
        }
    }

    sealed class Historia
    {
        public static string Arquivo(int numero) { return Cofre.Arq("historia-" + numero + ".dat"); }
        public int numero; public string nome = ""; public long semente; public DateTime fundada; public Mundo inicial; public readonly List<Registro> dias = new List<Registro>();
        long fimBom; bool sobra;   // sobra: depois do último dia inteiro há bytes que não deu para ler

        static byte[] Espremer(Action<Fita> a) { MemoryStream m = new MemoryStream(); using (DeflateStream z = new DeflateStream(m, CompressionLevel.Optimal, true)) { MemoryStream t = new MemoryStream(); Fita f = new Fita(t, false); a(f); f.Fechar(); t.Position = 0; t.CopyTo(z); } return m.ToArray(); }
        static void Soltar(byte[] v, Action<Fita> a) { using (DeflateStream z = new DeflateStream(new MemoryStream(v), CompressionMode.Decompress)) { MemoryStream t = new MemoryStream(); z.CopyTo(t); t.Position = 0; a(new Fita(t, true)); } }
        static uint Soma(byte[] v) { uint a = 1, b = 0; foreach (byte x in v) { a = (a + x) % 65521; b = (b + a) % 65521; } return b << 16 | a; }
        static void Bloco(Stream s, byte[] v) { s.Write(BitConverter.GetBytes(v.Length), 0, 4); s.Write(BitConverter.GetBytes(Soma(v)), 0, 4); s.Write(v, 0, v.Length); }
        static byte[] Bloco(Stream s) { byte[] c = new byte[8]; if (Cheio(s, c) < 8) return null; int n = BitConverter.ToInt32(c, 0); if (n <= 0 || n > 40000000) return null; byte[] v = new byte[n]; return Cheio(s, v) < n || Soma(v) != BitConverter.ToUInt32(c, 4) ? null : v; }
        static int Cheio(Stream s, byte[] v) { int n = 0, k; while (n < v.Length && (k = s.Read(v, n, v.Length - n)) > 0) n += k; return n; }

        void Capa(Fita f) { f.V(ref numero); f.V(ref nome); f.V(ref semente); f.V(ref fundada); if (f.lendo) inicial = new Mundo(); inicial.Passar(f); }
        /// <summary>Começa o diário de uma colônia nova, com o terreno ainda intacto. Se já houver um arquivo com esse número, ele é guardado com outro nome.</summary>
        public static Historia Nova(Colonia c) { return Criar(CapaDe(c)); }
        /// <summary>A primeira página do diário, com o terreno de agora. Guardada, serve para criar o arquivo mais tarde, se agora não der.</summary>
        public static byte[] CapaDe(Colonia c) { return Espremer(new Historia { numero = c.numero, nome = c.nome, semente = c.semente, fundada = c.fundada, inicial = c.mundo }.Capa); }
        /// <summary>O arquivo novo nasce inteiro com outro nome e só depois toma o lugar: se algo falhar, o antigo continua onde estava, e tentar de novo não junta restos.</summary>
        public static Historia Criar(byte[] capa)
        {
            Historia h = new Historia(); Soltar(capa, h.Capa); Directory.CreateDirectory(Cofre.Pasta); string a = Arquivo(h.numero), novo = Cofre.Arq("diario-" + h.numero + ".novo"); using (FileStream s = new FileStream(novo, FileMode.Create, FileAccess.Write)) { Bloco(s, capa); s.Flush(true); } if (File.Exists(a)) File.Move(a, Cofre.Vaga(a, "guardada")); File.Move(novo, a); h.fimBom = capa.Length + 8; return h;
        }
        public static Historia Ler(int numero) { bool preso; return Ler(numero, out preso); }
        /// <summary>Lê o diário até onde estiver inteiro. preso: o arquivo existe, mas não deu para ler agora; não é hora de começar outro.</summary>
        public static Historia Ler(int numero, out bool preso)
        {
            preso = false; string a = Arquivo(numero); if (!File.Exists(a)) return null; byte[] tudo; try { tudo = Cofre.Ler(a); } catch (Exception e) { Cofre.Anotar(e); preso = !Cofre.Defeito(e); return null; }
            try { using (MemoryStream s = new MemoryStream(tudo)) { byte[] v = Bloco(s); if (v == null) return null; Historia h = new Historia(); Soltar(v, h.Capa); h.fimBom = s.Position; while ((v = Bloco(s)) != null) { Registro r = new Registro(); Soltar(v, r.Passar); h.dias.Add(r); h.fimBom = s.Position; } h.sobra = h.fimBom < tudo.Length; return h; } } catch (Exception e) { Cofre.Anotar(e); return null; }
        }
        /// <summary>Acrescenta o dia que terminou. Se a colônia voltou de uma cópia mais antiga, os registros do futuro que não aconteceu saem.</summary>
        public void Anotar(Colonia c, DateTime q)
        {
            if (sobra) { File.Copy(Arquivo(numero), Cofre.Vaga(Arquivo(numero), "guardada")); sobra = false; }   // o que vem depois do estrago seria cortado
            int m = 0; foreach (Registro r in dias) if (r.dia < c.eco.dia) m += r.marcos.Count; if (dias.Count > 0 && dias[dias.Count - 1].dia >= c.eco.dia) Refazer(dias.Where(r => r.dia < c.eco.dia).ToList()); m = dias.Sum(r => r.marcos.Count); Registro n = new Registro(c, q, Math.Min(m, c.eco.marcos.Count)); long fim; byte[] v = Espremer(n.Passar);
            using (FileStream s = new FileStream(Arquivo(numero), FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read)) { s.SetLength(fimBom); s.Position = fimBom; Bloco(s, v); s.Flush(true); fim = s.Position; }
            fimBom = fim; dias.Add(n); c.mundo.doDia.Clear();   // só agora: se a escrita falhar, as escavações de hoje vão no registro seguinte
        }
        void Refazer(List<Registro> bons) { using (FileStream s = new FileStream(Arquivo(numero), FileMode.Open, FileAccess.ReadWrite, FileShare.Read)) { byte[] v = Bloco(s); if (v == null) return; long p = s.Position; foreach (Registro r in bons) { byte[] b = Bloco(s); if (b == null) break; p = s.Position; } s.SetLength(p); fimBom = p; } dias.Clear(); dias.AddRange(bons); }

        // ==================================================================== retratos do passado
        /// <summary>Uma colônia de vitrine, sem vida própria, montada a partir do diário. Serve ao time-lapse e à retrospectiva.</summary>
        public Colonia Vitrine() { Colonia c = new Colonia(semente, numero, nome, fundada); MemoryStream m = new MemoryStream(); Fita g = new Fita(m, false); inicial.Passar(g); g.Fechar(); m.Position = 0; c.mundo = new Mundo(); c.mundo.Passar(new Fita(m, true)); c.abertura = -1; c.rainha.asas = 0; c.rainha.lugar = 0; c.rainha.altura = 0; c.vitrine = true; return c; }
        /// <summary>Leva a vitrine até um dia do diário, para a frente ou para trás.</summary>
        public void Mostrar(Colonia c, int de, int ate)
        {
            if (ate < 0 || ate >= dias.Count) return; if (de < ate) for (int i = de + 1; i <= ate; i++) foreach (int k in dias[i].celulas) { if (k >= 0) c.mundo.Abrir(k); else c.mundo.Tapar(~k); } else for (int i = de; i > ate; i--) for (int j = dias[i].celulas.Count - 1; j >= 0; j--) { int k = dias[i].celulas[j]; if (k >= 0) c.mundo.Tapar(k); else c.mundo.Abrir(~k); }
            Registro r = dias[ate]; Economia e = c.eco; e.dia = r.dia; e.jardins = r.jardins; e.lixeiras = r.lixeiras; e.jardim = (Jardim)r.jardim; for (int i = 0; i < 12; i++) e.fungo[i] = r.fungo[i] / 2.55f; for (int i = 0; i < 2; i++) c.lixo[i] = r.lixo[i] / 255f; for (int i = 0; i < Mundo.L; i++) { int q = Math.Min(118, i / 4); float t = (i - q * 4) / 4f; c.mundo.monte[i] = (r.monte[q] * (1 - t) + r.monte[q + 1] * t) / 9; } for (int i = 0; i < c.folhas.Length; i++) c.folhas[i] = r.folhas / 255f;
            e.rainhaViva = (Fase)r.fase < Fase.SemRainha; if (!e.rainhaViva) { int i = ate; while (i > 0 && dias[i - 1].fase >= (byte)Fase.SemRainha) i--; e.diaMorteRainha = dias[i].dia; } c.rainha.corpo = r.rainha; c.rainha.x = r.rx; c.rainha.y = r.ry; c.rainha.camara = r.camaraRainha; c.vitrineFase = (Fase)r.fase; c.vitrinePop = r.pop; c.vitrineMarco = ""; for (int i = ate; i >= 0 && i > ate - 40; i--) if (dias[i].marcos.Count > 0) { c.vitrineMarco = dias[i].marcos[dias[i].marcos.Count - 1]; break; } c.PovoarVitrine(r);
        }

        /// <summary>Até três frases sobre as últimas 24 horas, ou nada se a colônia não avançou.</summary>
        public static string[] Resumo(Colonia c, Historia h, DateTime agora)
        {
            if (h == null || h.dias.Count == 0 || c.abertura >= 0) return new string[0]; Registro a = null; foreach (Registro r in h.dias) if (r.quando <= agora.AddHours(-24)) a = r; bool ontem = a != null; if (a == null) a = h.dias[0]; if (ontem && c.eco.dia == a.dia) return new string[0]; int dd = c.eco.dia - a.dia; if (dd <= 0) return new string[0];
            List<string> f = new List<string>(); int dp = c.Populacao - a.pop, dc = c.eco.jardins - a.jardins; string quando = ontem ? "Desde ontem" : "Desde o começo"; string s = quando + ": " + dd + (dd == 1 ? " dia da colônia" : " dias da colônia"); if (dp != 0) s += ", " + Math.Abs(dp) + (Math.Abs(dp) == 1 ? " operária" : " operárias") + (dp > 0 ? " a mais" : " a menos"); if (dc > 0) s += ", " + (dc == 1 ? "uma câmara nova" : dc + " câmaras novas"); f.Add(s + ".");
            for (int i = c.eco.marcos.Count - 1; i >= 0 && f.Count < 3; i--) { Marco m = c.eco.marcos[i]; if (m.dia < a.dia || m.dia == a.dia && ontem) break; if (dc > 0 && m.texto.Contains("câmara")) continue; string t = char.ToUpper(m.texto[0]) + m.texto.Substring(1) + "."; if (!f.Contains(t)) f.Add(t); } return f.ToArray();
        }
    }

    sealed partial class Colonia
    {
        // ---- vitrine: só aparência, preenchida pelo diário
        public bool vitrine; public Fase vitrineFase; public int vitrinePop; public string vitrineMarco = "";
        public int PopulacaoVisivel { get { return vitrine ? vitrinePop : Populacao; } }
        public Fase FaseVisivel { get { return vitrine ? vitrineFase : Fase; } }
        /// <summary>Espalha pelo ninho a quantidade de formigas que havia naquele dia.</summary>
        public void PovoarVitrine(Registro r)
        {
            List<Obreira> g = eco.gente; Sorteio q = new Sorteio(semente + 99); int n = Math.Min(r.pop, Economia.MaxOperarias); while (g.Count > n) g.RemoveAt(g.Count - 1); while (g.Count < n) { int k = g.Count; Obreira o = new Obreira { id = k + 1, semente = (int)((k * 7919L + semente) & 0xFFFFF), nasce = -1, morre = 1e9, espera = 30000, dx = k % 2 == 0 ? 1 : -1, cel = -1 }; g.Add(o); }
            int i = 0; for (int c = 0; c < 5; c++) for (int k = 0; k < r.castas[c] && i < g.Count; k++, i++) { Obreira o = g[i]; o.casta = (Casta)c; o.tam = c == 0 ? 3 : c == 1 ? 2.6f : c == 4 ? 12 : 7.4f; } for (i = 0; i < g.Count; i++) { Obreira o = g[i]; if (o.cel >= 0 && mundo.cel[o.cel] == Mundo.Vao) continue; q.a = (ulong)(o.id * 2654435761L) + 1; q.b = (ulong)semente ^ (ulong)o.id; q.Prox(); Camara cam = mundo.camaras[q.N(Math.Max(1, eco.jardins))]; int e = -1; for (int t = 0; t < 12; t++) { int x = cam.celulas[q.N(cam.celulas.Count)]; if (mundo.cel[x] == Mundo.Vao) { e = x; break; } } if (e < 0) e = NoVao(mundo.camaras[0].celulas); if (e < 0) continue; o.cel = e; o.x = e % Mundo.L + .5f; o.y = e / Mundo.L + .5f; o.lugar = 0; o.tarefa = 0; }
        }
        // ---- texto da plaquinha
        static int Redondo(int n) { return n < 12 ? n : n < 100 ? (n + 2) / 5 * 5 : n < 1000 ? (n + 5) / 10 * 10 : (n + 25) / 50 * 50; }
        public static string NomeFase(Fase f) { return f == Fase.Fundacao ? "Fundação" : f == Fase.Crescimento ? "Crescimento" : f == Fase.Maturidade ? "Maturidade" : f == Fase.Revoada ? "Revoada se aproximando" : f == Fase.Declinio ? "Declínio" : f == Fase.SemRainha ? "Sem rainha" : "Fim"; }
        public static string Milhar(int n) { return Redondo(n).ToString("N0", new System.Globalization.CultureInfo("pt-BR")); }
        public string NomeVisivel { get { return !string.IsNullOrWhiteSpace(nome) ? nome.Trim() : numero > 1 ? "Colônia nº " + numero : ""; } }
        /// <summary>O estado em uma frase, para o alto das configurações.</summary>
        public string Situacao { get { return abertura >= 0 ? "Uma rainha está fundando o ninho" : "Semana " + eco.Semana + ", " + NomeFase(FaseVisivel).ToLower() + ", ± " + Redondo(PopulacaoVisivel).ToString("N0", new System.Globalization.CultureInfo("pt-BR")) + " operárias"; } }
        public string[] Plaquinha()
        {
            List<string> l = new List<string> { "Saúva-limão", "Atta sexdens" }; if (NomeVisivel != "") l.Add("*" + NomeVisivel); if (abertura >= 0) { l.Add("Fundação"); l.Add(passoAbertura < Atos[4] ? "uma rainha chegou" : "a rainha e os primeiros ovos"); return l.ToArray(); }
            int p = PopulacaoVisivel; l.Add(NomeFase(FaseVisivel) + ", semana " + (eco.dia / 7 + 1)); l.Add(p == 0 ? "ninho vazio" : p == 1 ? "1 operária" : (p < 12 ? "" : "± ") + Redondo(p).ToString("N0", new System.Globalization.CultureInfo("pt-BR")) + " operárias"); if (p > 0) l.Add(!eco.rainhaViva ? "jardim minguando" : eco.jardim == Jardim.Vigoroso ? "jardim vigoroso" : eco.jardim == Jardim.Estavel ? "jardim estável" : "jardim sofrendo"); string m = vitrine ? vitrineMarco : eco.marcos.Count > 0 ? eco.marcos[eco.marcos.Count - 1].texto : ""; if (m != "") l.Add(m); return l.ToArray();
        }
    }
}

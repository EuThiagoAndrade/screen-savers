// Guarda a colônia em disco sem nunca perder a anterior: grava ao lado, confere e só então troca. Também cuida do Livro das Colônias.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Formigueiro
{
    sealed class VersaoNova : Exception { public VersaoNova() : base("A colônia foi gravada por uma versão mais nova do Formigueiro.") { } }

    static class Cofre
    {
        static readonly byte[] Selo = Encoding.ASCII.GetBytes("FORMIGUEIRO\0");
        /// <summary>Pasta da colônia e das preferências. Os testes sempre apontam para outra.</summary>
        public static string Pasta = Environment.GetEnvironmentVariable("FORMIGUEIRO_DADOS") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FormigueiroDados");
        public static string Arq(string nome) { return Path.Combine(Pasta, nome); }
        public static string Principal { get { return Arq("colonia.dat"); } }

        // ---- a colônia em bytes
        public static byte[] Empacotar(Colonia c) { return Fechar(Motor.Cru(c)); }
        public static byte[] Fechar(byte[] cru) { MemoryStream m = new MemoryStream(); using (GZipStream z = new GZipStream(m, CompressionLevel.Fastest, true)) z.Write(cru, 0, cru.Length); return Selar(m.ToArray(), Colonia.Versao); }
        public static byte[] Selar(byte[] corpo, int versao) { using (SHA256 h = SHA256.Create()) { MemoryStream s = new MemoryStream(); s.Write(Selo, 0, Selo.Length); s.Write(BitConverter.GetBytes(versao), 0, 4); s.Write(h.ComputeHash(corpo), 0, 32); s.Write(corpo, 0, corpo.Length); return s.ToArray(); } }
        public static byte[] Abrir(byte[] v, int maxima, out int versao)
        {
            int n = Selo.Length; if (v.Length < n + 36) throw new InvalidDataException("arquivo curto"); for (int i = 0; i < n; i++) if (v[i] != Selo[i]) throw new InvalidDataException("não é um arquivo do Formigueiro"); versao = BitConverter.ToInt32(v, n); if (versao > maxima) throw new VersaoNova(); byte[] corpo = new byte[v.Length - n - 36]; Buffer.BlockCopy(v, n + 36, corpo, 0, corpo.Length);
            using (SHA256 h = SHA256.Create()) { byte[] q = h.ComputeHash(corpo); for (int i = 0; i < 32; i++) if (q[i] != v[n + 4 + i]) throw new InvalidDataException("conteúdo alterado"); } return corpo;
        }
        public static Colonia Desempacotar(byte[] v)
        {
            int versao; byte[] corpo = Abrir(v, Colonia.Versao, out versao); using (GZipStream z = new GZipStream(new MemoryStream(corpo), CompressionMode.Decompress)) using (BufferedStream b = new BufferedStream(z, 65536)) { Colonia c = new Colonia(); c.Passar(new Fita(b, true) { versao = versao }); return c; }
        }

        // ---- gravação segura
        /// <summary>Grava ao lado, lê de volta, compara e troca. A cópia anterior fica em colonia.ant; de cada dia, uma cópia por até três dias.</summary>
        public static void Gravar(byte[] dados) { Gravar(dados, Principal, Arq("colonia.ant")); CopiaDoDia(); }
        public static void Gravar(byte[] dados, string destino, string anterior)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destino)); string t = destino + ".novo"; using (FileStream s = new FileStream(t, FileMode.Create, FileAccess.Write, FileShare.None, 65536, FileOptions.WriteThrough)) { s.Write(dados, 0, dados.Length); s.Flush(true); } byte[] volta = File.ReadAllBytes(t); if (!volta.SequenceEqual(dados)) throw new IOException("a gravação não confere");
            for (int i = 0; ; i++) { try { if (File.Exists(destino)) File.Replace(t, destino, anterior, true); else File.Move(t, destino); return; } catch (IOException) { if (i >= 8) throw; System.Threading.Thread.Sleep(40 * (i + 1)); } catch (UnauthorizedAccessException) { if (i >= 8) throw; System.Threading.Thread.Sleep(40 * (i + 1)); } }
        }
        static void CopiaDoDia()
        {
            try { string d1 = Arq("colonia-dia1.dat"); if (File.Exists(d1) && (DateTime.UtcNow - File.GetLastWriteTimeUtc(d1)).TotalHours < 24) return; string d2 = Arq("colonia-dia2.dat"), d3 = Arq("colonia-dia3.dat"); if (File.Exists(d2)) File.Copy(d2, d3, true); if (File.Exists(d1)) File.Copy(d1, d2, true); File.Copy(Principal, d1, true); File.SetLastWriteTimeUtc(d1, DateTime.UtcNow); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        /// <summary>Abre a colônia salva. Se o arquivo principal estiver estragado, usa a cópia mais nova que servir e guarda o ruim com outro nome.</summary>
        public static Colonia Abrir(bool podeRenomear, out string aviso) { bool incerto; return Abrir(podeRenomear, out aviso, out incerto); }
        /// <summary>incerto: um arquivo mais novo existe, mas outro programa não deixou ler. A cópia devolvida serve para olhar; gravar por cima apagaria o que há de mais recente.</summary>
        public static Colonia Abrir(bool podeRenomear, out string aviso, out bool incerto)
        {
            aviso = null; incerto = false; List<string> ruins = new List<string>(); foreach (string n in Copias)
            {
                string a = Arq(n); if (!File.Exists(a)) continue; byte[] v; try { v = Ler(a); } catch (FileNotFoundException) { continue; } catch (Exception e) { if (Defeito(e)) ruins.Add(a); else { Anotar(e); incerto = true; } continue; }
                try { Colonia c = Desempacotar(v); if (incerto) aviso = Ocupado + " Esta é a cópia de " + File.GetLastWriteTime(a).ToString("dd/MM/yyyy HH:mm") + "."; else if (ruins.Count > 0) { aviso = "O arquivo da colônia estava estragado. Recuperei a cópia de " + File.GetLastWriteTime(a).ToString("dd/MM/yyyy HH:mm") + "."; if (podeRenomear) foreach (string r in ruins) Encostar(r); } return c; }
                catch (VersaoNova) { throw; } catch (Exception) { ruins.Add(a); }
            }
            if (incerto) aviso = Ocupado; else if (ruins.Count > 0) { aviso = "Nenhuma cópia da colônia pôde ser lida. Os arquivos foram guardados na pasta de dados."; if (podeRenomear) foreach (string r in ruins) Encostar(r); } return null;
        }
        static readonly string[] Copias = { "colonia.dat", "colonia.ant", "colonia-dia1.dat", "colonia-dia2.dat", "colonia-dia3.dat" };
        const string Ocupado = "Outro programa está usando o arquivo da colônia.";
        /// <summary>Setor ruim ou arquivo corrompido no próprio disco: esperar não resolve, é estrago mesmo.</summary>
        public static bool Defeito(Exception e) { int h = e.HResult & 0xFFFF; return e is IOException && (h == 23 || h == 1392); }
        /// <summary>Verdadeiro quando o arquivo mais novo da colônia já pode ser lido.</summary>
        public static bool Legivel() { foreach (string n in Copias) if (File.Exists(Arq(n))) return Solto(Arq(n)); return true; }
        /// <summary>Uma espiada rápida: o arquivo pode ser lido agora, sem esperar.</summary>
        public static bool Solto(string a) { try { using (new FileStream(a, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) return true; } catch (FileNotFoundException) { return true; } catch (IOException e) { return Defeito(e); } catch (UnauthorizedAccessException) { return false; } }
        public static byte[] Ler(string a) { for (int i = 0; ; i++) { try { using (FileStream s = new FileStream(a, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) { byte[] v = new byte[s.Length]; int n = 0, k; while (n < v.Length && (k = s.Read(v, n, v.Length - n)) > 0) n += k; if (n < v.Length) throw new IOException("leitura incompleta"); return v; } } catch (FileNotFoundException) { throw; } catch (IOException) { if (i >= 6) throw; System.Threading.Thread.Sleep(60); } catch (UnauthorizedAccessException) { if (i >= 6) throw; System.Threading.Thread.Sleep(60); } } }
        /// <summary>Um nome livre ao lado do arquivo, para guardar o antigo sem cobrir nada.</summary>
        public static string Vaga(string a, string motivo) { string b = Path.Combine(Path.GetDirectoryName(a), Path.GetFileNameWithoutExtension(a) + "-" + motivo + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)); for (int i = 1; ; i++) { string c = b + (i > 1 ? "-" + i : "") + ".dat"; if (!File.Exists(c)) return c; } }
        static void Encostar(string a) { try { if (File.Exists(a)) File.Move(a, Vaga(a, "estragado")); } catch (IOException) { } catch (UnauthorizedAccessException) { } }

        // ---- um só escritor
        static FileStream trava; public static bool Dono { get { return trava != null; } }
        /// <summary>A primeira instância que chega pode gravar; as outras só leem.</summary>
        public static bool Tomar() { if (trava != null) return true; try { Directory.CreateDirectory(Pasta); trava = new FileStream(Arq("em-uso"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose); return true; } catch (IOException) { return false; } catch (UnauthorizedAccessException) { return false; } }
        public static void Soltar() { if (trava != null) { trava.Dispose(); trava = null; } }
        public static void Anotar(Exception e) { try { Directory.CreateDirectory(Pasta); string a = Arq("erros.txt"); if (File.Exists(a) && new FileInfo(a).Length > 400000) File.Delete(a); File.AppendAllText(a, DateTime.Now + " " + e + "\r\n\r\n"); } catch (Exception) { } }

        // ---- Livro das Colônias
        public sealed class Pagina { public int numero, dias, pico, revoadas; public string nome; public DateTime inicio, fim; public string causa; }
        public static List<Pagina> Livro()
        {
            List<Pagina> l = new List<Pagina>(); try { if (File.Exists(Arq("livro.txt"))) foreach (string s in File.ReadAllLines(Arq("livro.txt"), Encoding.UTF8)) { string[] q = s.Split('|'); if (q.Length < 8) continue; try { l.Add(new Pagina { numero = int.Parse(q[0]), nome = q[1], inicio = DateTime.ParseExact(q[2], "yyyy-MM-dd", CultureInfo.InvariantCulture), fim = DateTime.ParseExact(q[3], "yyyy-MM-dd", CultureInfo.InvariantCulture), dias = int.Parse(q[4]), pico = int.Parse(q[5]), revoadas = int.Parse(q[6]), causa = q[7] }); } catch (FormatException) { } } } catch (IOException) { } return l;
        }
        /// <summary>Escreve a página de uma colônia encerrada e mantém a história completa só das três últimas.</summary>
        public static void Registrar(Colonia c, DateTime fim, string causa)
        {
            List<Pagina> l = Livro(); if (l.Any(p => p.numero == c.numero)) return; Directory.CreateDirectory(Pasta); File.AppendAllText(Arq("livro.txt"), string.Join("|", new[] { c.numero.ToString(), (c.nome ?? "").Replace('|', ' '), c.fundada.ToString("yyyy-MM-dd"), fim.ToString("yyyy-MM-dd"), c.eco.dia.ToString(), c.eco.picoPop.ToString(), c.eco.revoadas.ToString(), causa }) + "\r\n", Encoding.UTF8);
            for (int n = c.numero - 3; n > 0; n--) { string a = Historia.Arquivo(n); if (!File.Exists(a)) break; File.Delete(a); }
        }
        /// <summary>O primeiro número que nem o Livro nem um diário na pasta usam. Com o Livro vazio, o diário de uma colônia perdida ainda guarda o lugar dela.</summary>
        public static int ProximoNumero() { int m = 0, n; foreach (Pagina p in Livro()) m = Math.Max(m, p.numero); if (Directory.Exists(Pasta)) foreach (string a in Directory.GetFiles(Pasta, "historia-*.dat")) if (int.TryParse(Path.GetFileNameWithoutExtension(a).Substring(9), NumberStyles.None, CultureInfo.InvariantCulture, out n)) m = Math.Max(m, n); return m + 1; }
    }
}

// Esculpe malhas a partir de volumes, só onde há superfície. O volume liso é medido em uma grade larga; o detalhe, só na casca.
using System;
using System.Collections.Generic;
using System.IO;

namespace Formigueiro
{
    /// <summary>Vértices e triângulos em vetores simples, prontos para a placa.</summary>
    sealed class Pedaco { public Miudo miudo; public int tipo; public void Apertar() { if (miudo != null) return; if (ni == 0) { v = new float[0]; i = new int[0]; nv = 0; return; } tipo = (int)v[11]; miudo = new Miudo(v, nv, i, ni); v = null; i = null; } public float[] v; public int nv; public int[] i; public int ni; public Pedaco(int verts, int inds) { v = new float[verts * Malha.Campos]; i = new int[inds]; } public Malha ComoMalha() { Malha m = new Malha(); for (int k = 0; k < nv * Malha.Campos; k++) m.v.Add(v[k]); for (int k = 0; k < ni; k++) m.i.Add(i[k]); return m; } }

    /// <summary>Uma malha pronta para subir para a placa, que também pode ser guardada em disco.</summary>
    sealed class Pronta
    {
        public Miudo miudo; public int nOpaco, nPelo, material; public Pronta() { }
        public Pronta(Malha m) { int[] i = m.i.ToArray(); if (i.Length == 0) return; float[] v = m.v.ToArray(); miudo = new Miudo(v, m.NumV, i, i.Length); nOpaco = m.iniPelo < 0 ? i.Length : m.iniPelo; nPelo = i.Length - nOpaco; material = Lote.Material((int)v[11]); }
        // guardar o que demora a esculpir: vale só para este mesmo programa, e um arquivo estragado é ignorado
        static string Arquivo(string nome) { return Cofre.Arq("malhas-" + nome + ".bin"); }
        static ulong Soma(byte[] b, int n) { ulong a = 14695981039346656037; int i = 0; for (; i + 8 <= n; i += 8) a = (a ^ BitConverter.ToUInt64(b, i)) * 1099511628211; for (; i < n; i++) a = (a ^ b[i]) * 1099511628211; return a; }
        public static void Guardar(string nome, Pronta[] l)
        {
            string t = null; try { MemoryStream s = new MemoryStream(); BinaryWriter w = new BinaryWriter(s); w.Write(typeof(Pronta).Module.ModuleVersionId.ToByteArray()); w.Write(l.Length); foreach (Pronta x in l) { w.Write(x.miudo == null ? 0 : x.miudo.v.Length); if (x.miudo == null) continue; w.Write(x.nOpaco); w.Write(x.nPelo); w.Write(x.material); w.Write(x.miudo.v); bool c = x.miudo.curto != null; int n = c ? x.miudo.curto.Length * 2 : x.miudo.longo.Length * 4; byte[] b = new byte[n]; Buffer.BlockCopy(c ? (Array)x.miudo.curto : x.miudo.longo, 0, b, 0, n); w.Write(c); w.Write(n); w.Write(b); } w.Write(Soma(s.ToArray(), (int)s.Length)); Directory.CreateDirectory(Cofre.Pasta); Varrer(); t = Arquivo(nome) + "." + System.Diagnostics.Process.GetCurrentProcess().Id; File.WriteAllBytes(t, s.ToArray()); File.Delete(Arquivo(nome)); File.Move(t, Arquivo(nome)); } catch (Exception) { try { if (t != null) File.Delete(t); } catch (Exception) { } }
        }
        /// <summary>Se o programa foi encerrado no meio de uma gravação, sobra um pedaço que não serve para nada.</summary>
        static void Varrer() { foreach (string a in Directory.GetFiles(Cofre.Pasta, "malhas-*.bin.*")) try { if ((DateTime.UtcNow - File.GetLastWriteTimeUtc(a)).TotalHours > 1) File.Delete(a); } catch (Exception) { } }
        public static Pronta[] Ler(string nome)
        {
            try
            {
                if (!File.Exists(Arquivo(nome))) return null; byte[] v = File.ReadAllBytes(Arquivo(nome)); if (v.Length < 32) return null; byte[] id = new byte[16]; Array.Copy(v, id, 16); if (new Guid(id) != typeof(Pronta).Module.ModuleVersionId || Soma(v, v.Length - 8) != BitConverter.ToUInt64(v, v.Length - 8)) return null;
                BinaryReader r = new BinaryReader(new MemoryStream(v)); r.ReadBytes(16); Pronta[] l = new Pronta[r.ReadInt32()]; for (int i = 0; i < l.Length; i++) { Pronta x = l[i] = new Pronta(); int n = r.ReadInt32(); if (n == 0) continue; x.nOpaco = r.ReadInt32(); x.nPelo = r.ReadInt32(); x.material = r.ReadInt32(); byte[] a = r.ReadBytes(n); bool c = r.ReadBoolean(); int k = r.ReadInt32(); byte[] b = r.ReadBytes(k); ushort[] u = c ? new ushort[k / 2] : null; int[] o = c ? null : new int[k / 4]; Buffer.BlockCopy(b, 0, c ? (Array)u : o, 0, k); x.miudo = new Miudo(a, u, o); } return l;
            }
            catch (Exception) { return null; }
        }
    }

    /// <summary>A malha como a placa de vídeo a guarda: posição inteira e o resto em meia precisão, 36 bytes por vértice em vez de 56.</summary>
    sealed unsafe class Miudo
    {
        public const int Passo = 36; public readonly byte[] v; public readonly ushort[] curto; public readonly int[] longo;
        public Miudo(byte[] v, ushort[] c, int[] l) { this.v = v; curto = c; longo = l; }
        public Miudo(float[] a, int nv, int[] i, int ni)
        {
            v = new byte[Degrau(nv * Passo)]; fixed (float* pa = a) fixed (byte* pv = v) for (int k = 0; k < nv; k++) { float* o = pa + k * Malha.Campos; float* d = (float*)(pv + k * Passo); d[0] = o[0]; d[1] = o[1]; d[2] = o[2]; ushort* h = (ushort*)(d + 3); h[0] = Meio(o[3]); h[1] = Meio(o[4]); h[2] = Meio(o[5]); h[3] = 0; for (int j = 0; j < 8; j++) h[4 + j] = Meio(o[6 + j]); }
            if (nv <= 65535) { curto = new ushort[Degrau(ni * 2) / 2]; for (int k = 0; k < ni; k++) curto[k] = (ushort)i[k]; } else { longo = new int[Degrau(ni * 4) / 4]; Array.Copy(i, longo, ni); }
        }
        /// <summary>Tamanhos em degraus, com sobra no fim: a memória de uma malha solta serve para a próxima, e o driver de vídeo não precisa reservar mais.</summary>
        static int Degrau(int n) { if (n < 1 << 16) return n; int g = 1 << 16; while (g * 2L <= n) g *= 2; int p = g / 4; return (n + p - 1) / p * p; }
        /// <summary>De 32 para 16 bits, com arredondamento.</summary>
        public static ushort Meio(float f) { uint b = *(uint*)&f, s = b >> 16 & 0x8000u; int e = (int)(b >> 23 & 255) - 112; uint m = b & 0x7FFFFF; if (e >= 31) return (ushort)(s | 0x7BFF); if (e <= 0) { if (e < -10) return (ushort)s; m |= 0x800000; int d = 14 - e; return (ushort)(s | (m + (1u << d - 1) >> d)); } return (ushort)(s + ((uint)e << 10) + (m + 0x1000 >> 13)); }
    }

    sealed class Escultor
    {
        public delegate float Fino(V3 p, float liso); public delegate void Tinta(V3 p, V3 n, out V3 cor, out float brilho, ref float camada);
        float[] largo = new float[0], fino = new float[0], verts = new float[4096 * Malha.Campos]; int[] id = new int[0], inds = new int[16384]; bool[] ativo = new bool[0];
        /// <summary>Uma instância por linha de execução: os vetores de trabalho são reaproveitados.</summary>
        [ThreadStatic] static Escultor meu; public static Escultor Meu { get { return meu ?? (meu = new Escultor()); } } public static void Largar() { meu = null; }

        /// <summary>
        /// Extrai a superfície dentro da caixa. As bordas usam uma célula a mais do lado menor, de modo que dois pedaços vizinhos se encaixam sem fresta.
        /// O pedaço usa os vetores de trabalho desta linha de execução: chame Apertar antes de extrair outro.
        /// casca: até que distância do volume liso o detalhe pode deslocar a superfície.
        /// </summary>
        public Pedaco Extrair(Func<V3, float> liso, Fino detalhe, V3 min, int nx, int ny, int nz, float h, int bloco, float casca, Tinta tinta, int tipo, float u, float w)
        {
            nx++; ny++; nz++; min = min - new V3(h, h, h); int bx = (nx + bloco - 1) / bloco, by = (ny + bloco - 1) / bloco, bz = (nz + bloco - 1) / bloco, lx = bx + 1, ly = by + 1, lz = bz + 1; float H = h * bloco; const int Mar = 4; int gx = lx + 2 * Mar, gy = ly + 2 * Mar, gz = lz + 2 * Mar;
            if (largo.Length < gx * gy * gz) largo = new float[gx * gy * gz]; if (ativo.Length < bx * by * bz) ativo = new bool[bx * by * bz]; for (int z = 0; z < gz; z++) for (int y = 0; y < gy; y++) for (int x = 0; x < gx; x++) largo[(z * gy + y) * gx + x] = liso(new V3(min.x + (x - Mar) * H, min.y + (y - Mar) * H, min.z + (z - Mar) * H));
            int vx = bx * bloco + 1, vy = by * bloco + 1, vz = bz * bloco + 1, total = vx * vy * vz; if (fino.Length < total) { fino = new float[total]; id = new int[total]; } bool algum = false; float lim = casca + H * .95f;
            for (int z = 0; z < bz; z++) for (int y = 0; y < by; y++) for (int x = 0; x < bx; x++) { int o = ((z + Mar) * gy + y + Mar) * gx + x + Mar; float mi = 1e9f, ma = -1e9f; for (int k = 0; k < 8; k++) { float d = largo[o + (k & 1) + (k >> 1 & 1) * gx + (k >> 2) * gx * gy]; if (d < mi) mi = d; if (d > ma) ma = d; } bool a = mi < lim && ma > -lim; ativo[(z * by + y) * bx + x] = a; algum |= a; }
            Pedaco r = new Pedaco(0, 0); if (!algum) return r; r.v = verts; r.i = inds;
            // valores finos: cada bloco ativo escreve os seus; os nós compartilhados recebem o mesmo valor dos dois lados
            for (int z = 0; z < bz; z++) for (int y = 0; y < by; y++) for (int x = 0; x < bx; x++)
                    {
                        if (!ativo[(z * by + y) * bx + x]) continue; int o = ((z + Mar) * gy + y + Mar) * gx + x + Mar; float a = largo[o], b = largo[o + 1], c = largo[o + gx], d = largo[o + gx + 1]; o += gx * gy; float e = largo[o], f = largo[o + 1], g = largo[o + gx], q = largo[o + gx + 1]; float inv = 1f / bloco; bool viz0 = x > 0 && ativo[(z * by + y) * bx + x - 1], viz1 = y > 0 && ativo[(z * by + y - 1) * bx + x], viz2 = z > 0 && ativo[((z - 1) * by + y) * bx + x];
                        for (int k = viz2 ? 1 : 0; k <= bloco; k++) for (int j = viz1 ? 1 : 0; j <= bloco; j++) for (int i = viz0 ? 1 : 0; i <= bloco; i++)
                                {
                                    float tx = i * inv, ty = j * inv, tz = k * inv, p0 = a + (b - a) * tx, p1 = c + (d - c) * tx, p2 = e + (f - e) * tx, p3 = g + (q - g) * tx; p0 += (p1 - p0) * ty; p2 += (p3 - p2) * ty; float li = p0 + (p2 - p0) * tz; int ix = x * bloco + i, iy = y * bloco + j, iz = z * bloco + k;
                                    fino[(iz * vy + iy) * vx + ix] = Math.Abs(li) > casca ? li : detalhe(new V3(min.x + ix * h, min.y + iy * h, min.z + iz * h), li);
                                }
                    }
            int[] pulo = { 1, vx, vx * vy };
            for (int zb = 0; zb < bz; zb++) for (int yb = 0; yb < by; yb++) for (int xb = 0; xb < bx; xb++)
                    {
                        bool at = ativo[(zb * by + yb) * bx + xb]; for (int k = 0; k < bloco; k++) for (int j = 0; j < bloco; j++)
                            {
                                int o = ((zb * bloco + k) * vy + yb * bloco + j) * vx + xb * bloco; for (int i = 0; i < bloco; i++, o++)
                                {
                                    id[o] = -1; if (!at) continue; float g0 = fino[o], g1 = fino[o + 1], g2 = fino[o + vx], g3 = fino[o + vx + 1]; int o2 = o + vx * vy; float g4 = fino[o2], g5 = fino[o2 + 1], g6 = fino[o2 + vx], g7 = fino[o2 + vx + 1]; int m = (g0 < 0 ? 1 : 0) | (g1 < 0 ? 2 : 0) | (g2 < 0 ? 4 : 0) | (g3 < 0 ? 8 : 0) | (g4 < 0 ? 16 : 0) | (g5 < 0 ? 32 : 0) | (g6 < 0 ? 64 : 0) | (g7 < 0 ? 128 : 0); if (m == 0 || m == 255) continue;
                                    float sx = 0, sy = 0, sz = 0; int n = 0; for (int e = 0; e < 12; e++) { int ka = Ea[e], kb = Eb[e]; if (((m >> ka) & 1) == ((m >> kb) & 1)) continue; float va = fino[o + (ka & 1) + (ka >> 1 & 1) * vx + (ka >> 2) * pulo[2]], vb = fino[o + (kb & 1) + (kb >> 1 & 1) * vx + (kb >> 2) * pulo[2]], t = va / (va - vb); int ei = e >> 2; sx += (ka & 1) + (ei == 0 ? t : 0); sy += (ka >> 1 & 1) + (ei == 1 ? t : 0); sz += (ka >> 2) + (ei == 2 ? t : 0); n++; }
                                    sx /= n; sy /= n; sz /= n; V3 p = new V3(min.x + (xb * bloco + i + sx) * h, min.y + (yb * bloco + j + sy) * h, min.z + (zb * bloco + k + sz) * h);
                                    float ax = 1 - sx, ay = 1 - sy, az = 1 - sz; V3 nn = new V3((g1 - g0) * ay * az + (g3 - g2) * sy * az + (g5 - g4) * ay * sz + (g7 - g6) * sy * sz, (g2 - g0) * ax * az + (g3 - g1) * sx * az + (g6 - g4) * ax * sz + (g7 - g5) * sx * sz, (g4 - g0) * ax * ay + (g5 - g1) * sx * ay + (g6 - g2) * ax * sy + (g7 - g3) * sx * sy).N;
                                    float soma = 0, peso = 0, dist = H * .5f; for (int a = 0; a < 4; a++) { float w2 = 1f / (1 + a * .6f); soma += w2 * R.Cl((Amostra(p + nn * dist, min, H, gx, gy, gz, Mar) + casca * .12f) / dist, 0, 1); peso += w2; dist *= 1.75f; } V3 cor; float br, cam = u; tinta(p, nn, out cor, out br, ref cam); id[o] = r.nv; if ((r.nv + 1) * Malha.Campos > r.v.Length) Array.Resize(ref r.v, r.v.Length * 2);
                                    int q = r.nv++ * Malha.Campos; float[] V = r.v; V[q] = p.x; V[q + 1] = p.y; V[q + 2] = p.z; V[q + 3] = nn.x; V[q + 4] = nn.y; V[q + 5] = nn.z; V[q + 6] = cor.x; V[q + 7] = cor.y; V[q + 8] = cor.z; V[q + 9] = br; V[q + 10] = soma / peso; V[q + 11] = tipo; V[q + 12] = cam; V[q + 13] = w;
                                }
                            }
                    }
            for (int z = 1; z < vz - 1; z++) for (int y = 1; y < vy - 1; y++) for (int x = 1; x < vx - 1; x++)
                    {
                        if (!ativo[((z / bloco) * by + y / bloco) * bx + x / bloco]) { x += bloco - 1 - x % bloco; continue; } int b = (z * vy + y) * vx + x; float f0 = fino[b]; bool d0 = f0 < 0; if (x >= nx || y >= ny || z >= nz) continue;
                        for (int e = 0; e < 3; e++)
                        {
                            bool d1 = fino[b + pulo[e]] < 0; if (d0 == d1) continue; int uu = pulo[(e + 1) % 3], ww = pulo[(e + 2) % 3]; int a0 = id[b], a1 = id[b - uu], a2 = id[b - uu - ww], a3 = id[b - ww]; if (a0 < 0 || a1 < 0 || a2 < 0 || a3 < 0) continue; if (r.ni + 6 > r.i.Length) Array.Resize(ref r.i, r.i.Length * 2); int[] I = r.i; int q = r.ni; r.ni += 6;
                            if (d0) { I[q] = a0; I[q + 1] = a1; I[q + 2] = a2; I[q + 3] = a0; I[q + 4] = a2; I[q + 5] = a3; } else { I[q] = a0; I[q + 1] = a2; I[q + 2] = a1; I[q + 3] = a0; I[q + 4] = a3; I[q + 5] = a2; }
                        }
                    }
            verts = r.v; inds = r.i; return r;
        }
        static readonly int[] Ea = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 }, Eb = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };
        float Amostra(V3 p, V3 min, float H, int gx, int gy, int gz, int mar)
        {
            float x = R.Cl((p.x - min.x) / H + mar, 0, gx - 1.001f), y = R.Cl((p.y - min.y) / H + mar, 0, gy - 1.001f), z = R.Cl((p.z - min.z) / H + mar, 0, gz - 1.001f); int ix = (int)x, iy = (int)y, iz = (int)z; x -= ix; y -= iy; z -= iz; int o = (iz * gy + iy) * gx + ix; float[] l = largo; float a = l[o] + (l[o + 1] - l[o]) * x, b = l[o + gx] + (l[o + gx + 1] - l[o + gx]) * x; a += (b - a) * y; o += gx * gy; float c = l[o] + (l[o + 1] - l[o]) * x, d = l[o + gx] + (l[o + gx + 1] - l[o + gx]) * x; c += (d - c) * y; return a + (c - a) * z;
        }
    }
}

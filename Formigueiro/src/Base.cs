// Peças básicas do núcleo: o sorteio que pode ser salvo e a fita que grava e lê o estado pelo mesmo caminho.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Formigueiro
{
    /// <summary>Gerador de sorteio próprio, com estado que cabe em dois números. O mesmo estado dá sempre a mesma sequência.</summary>
    sealed class Sorteio
    {
        public ulong a, b;
        public Sorteio(long semente) { ulong z = (ulong)semente; a = Espalha(ref z); b = Espalha(ref z); if (a == 0 && b == 0) b = 1; }
        static ulong Espalha(ref ulong z) { z += 0x9E3779B97F4A7C15UL; ulong x = z; x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL; x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL; return x ^ (x >> 31); }
        public ulong Prox() { ulong s1 = a, s0 = b, r = s0 + s1; a = s0; s1 ^= s1 << 23; b = s1 ^ s0 ^ (s1 >> 18) ^ (s0 >> 5); return r; }
        /// <summary>De 0 (inclusive) a 1 (exclusive).</summary>
        public double D() { return (Prox() >> 11) * (1.0 / 9007199254740992.0); }
        public float F() { return (float)((Prox() >> 40) * (1.0 / 16777216.0)); }
        public float Entre(float x, float y) { return x + (y - x) * F(); }
        public int N(int n) { return n <= 1 ? 0 : (int)(D() * n); }
        public bool Chance(double p) { return D() < p; }
        public void Passar(Fita f) { f.V(ref a); f.V(ref b); }
    }

    /// <summary>Grava ou lê, conforme o modo. Como o mesmo código faz os dois, um campo nunca fica fora de ordem.</summary>
    sealed class Fita
    {
        readonly BinaryWriter w; readonly BinaryReader r; public readonly bool lendo; public int versao;
        public Fita(Stream s, bool ler) { lendo = ler; if (ler) r = new BinaryReader(s, Encoding.UTF8); else w = new BinaryWriter(s, Encoding.UTF8); }
        public void Fechar() { if (w != null) w.Flush(); }
        public void V(ref int v) { if (lendo) v = r.ReadInt32(); else w.Write(v); }
        public void V(ref long v) { if (lendo) v = r.ReadInt64(); else w.Write(v); }
        public void V(ref ulong v) { if (lendo) v = r.ReadUInt64(); else w.Write(v); }
        public void V(ref float v) { if (lendo) v = r.ReadSingle(); else w.Write(v); }
        public void V(ref double v) { if (lendo) v = r.ReadDouble(); else w.Write(v); }
        public void V(ref byte v) { if (lendo) v = r.ReadByte(); else w.Write(v); }
        public void V(ref short v) { if (lendo) v = r.ReadInt16(); else w.Write(v); }
        public void V(ref bool v) { if (lendo) v = r.ReadBoolean(); else w.Write(v); }
        public void V(ref string v) { if (lendo) v = r.ReadString(); else w.Write(v ?? ""); }
        public void V(ref DateTime v) { long t = v.Ticks; V(ref t); if (lendo) v = new DateTime(t); }
        public void V(ref byte[] v) { int n = v == null ? 0 : v.Length; V(ref n); if (lendo) { Limite(n); v = r.ReadBytes(n); if (v.Length != n) throw new EndOfStreamException(); } else if (n > 0) w.Write(v); }
        public void V(ref float[] v) { int n = v == null ? 0 : v.Length; V(ref n); if (lendo) { Limite(n); byte[] b = r.ReadBytes(n * 4); if (b.Length != n * 4) throw new EndOfStreamException(); v = new float[n]; Buffer.BlockCopy(b, 0, v, 0, b.Length); } else if (n > 0) { byte[] b = new byte[n * 4]; Buffer.BlockCopy(v, 0, b, 0, b.Length); w.Write(b); } }
        public void V(ref int[] v) { int n = v == null ? 0 : v.Length; V(ref n); if (lendo) { Limite(n); byte[] b = r.ReadBytes(n * 4); if (b.Length != n * 4) throw new EndOfStreamException(); v = new int[n]; Buffer.BlockCopy(b, 0, v, 0, b.Length); } else if (n > 0) { byte[] b = new byte[n * 4]; Buffer.BlockCopy(v, 0, b, 0, b.Length); w.Write(b); } }
        public void V(List<int> v) { int n = v.Count; V(ref n); if (lendo) { Limite(n); v.Clear(); for (int i = 0; i < n; i++) v.Add(r.ReadInt32()); } else foreach (int x in v) w.Write(x); }
        /// <summary>Percorre uma lista de objetos: na leitura cria cada um antes de preenchê-lo.</summary>
        public void Lista<T>(List<T> v, Action<T> campo) where T : new() { int n = v.Count; V(ref n); if (lendo) { Limite(n); v.Clear(); for (int i = 0; i < n; i++) { T t = new T(); campo(t); v.Add(t); } } else foreach (T t in v) campo(t); }
        static void Limite(int n) { if (n < 0 || n > 50000000) throw new InvalidDataException("tamanho impossível: " + n); }
    }
}

// O que cada formiga faz: cuidar do jardim, buscar folha, cavar, guardar a entrada, levar lixo e mortas. E os acontecimentos que mexem com todas.
using System;
using System.Collections.Generic;

namespace Formigueiro
{
    sealed partial class Colonia
    {
        const byte Dentro = 0, Fora = 1;
        static float Vel(Obreira o) { float b = o.casta == Casta.Nanitica ? .27f : o.casta == Casta.Jardineira ? .24f : o.casta == Casta.Cortadeira ? .58f : o.casta == Casta.Escavadora ? .55f : .46f; return b * (.88f + .24f * ((o.semente & 255) / 255f)) * (o.carga == (byte)Carga.Folha ? .80f : o.carga != 0 ? .88f : 1); }
        int Cel(Obreira o) { return Mundo.I(Math.Max(0, Math.Min(Mundo.L - 1, (int)o.x)), Math.Max(Mundo.Sup, Math.Min(Mundo.A - 1, (int)o.y))); }
        bool Andar(Obreira o, Mapa m) { return AndarAte(m, ref o.x, ref o.y, ref o.ax, ref o.ay, ref o.cel, ref o.dx, ref o.dy, o.faixa, Vel(o), o.id); }
        void Passar(Obreira o, Tarefa t, int espera) { o.tarefa = (byte)t; o.espera = (short)Math.Min(32000, espera); o.cel = -1; o.parada = 0; }
        /// <summary>Anda reto dentro de um vão aberto até uma célula. Verdadeiro quando chega ou quando não dá para chegar mais perto.</summary>
        bool IrCelula(Obreira o, int alvo)
        {
            float v = Vel(o), tx = alvo % Mundo.L + .5f, ty = alvo / Mundo.L + .5f, dx = o.ax - o.x, dy = o.ay - o.y; if (o.cel >= 0 && mundo.cel[o.cel] != Mundo.Vao) o.cel = -1;
            if (o.cel < 0 || dx * dx + dy * dy < v * v * 1.3f)
            {
                int c = Cel(o), x = c % Mundo.L, y = c / Mundo.L, mel = -1; if (c == alvo) { o.cel = -1; return true; } if (mundo.cel[c] != Mundo.Vao) { int p = Perto(o.x, o.y, null); if (p >= 0) { o.x = p % Mundo.L + .5f; o.y = p / Mundo.L + .5f; resgates++; } o.cel = -1; return true; }
                float md = (tx - x - .5f) * (tx - x - .5f) + (ty - y - .5f) * (ty - y - .5f) - .2f; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { if (i == 0 && j == 0 || !mundo.Livre(x + i, y + j) || i != 0 && j != 0 && (!mundo.Livre(x + i, y) || !mundo.Livre(x, y + j))) continue; float ex = tx - x - i - .5f, ey = ty - y - j - .5f, d2 = ex * ex + ey * ey; if (d2 < md) { md = d2; mel = Mundo.I(x + i, y + j); } }
                if (mel < 0) { o.cel = -1; return true; } o.cel = mel; o.ax = mel % Mundo.L + .5f + o.faixa * .3f; o.ay = mel / Mundo.L + .5f; dx = o.ax - o.x; dy = o.ay - o.y;
            }
            float d = (float)Math.Sqrt(dx * dx + dy * dy); if (d > 1e-4f) { float k = Math.Min(1, v / d); o.x += dx * k; o.y += dy * k; o.dx += (dx / d - o.dx) * .22f; o.dy += (dy / d - o.dy) * .22f; } return false;
        }
        // -------------------------------------------------------------------- superfície: x e z (distância atrás do corte)
        static int CelSup(float x, float z) { int i = (int)x, j = (int)z; return i < 0 || j < 0 || i >= Mundo.L || j >= Mundo.Prof ? -1 : j * Mundo.L + i; }
        float Cheiro(float x, float z) { int c = CelSup(x, z); return c < 0 ? 0 : cheiro[c]; }
        /// <summary>O leito da trilha: a linha que os pés foram escolhendo entre os torrões.</summary>
        public float Leito(float x)
        {
            float l = 11 + 4.6f * R.Ruido(x * .021f, semente % 977, 0) + 1.3f * R.Ruido(x * .07f, semente % 977, 4); if (obstaculos.Length >= 3) { float r = obstaculos[2], w = R.S(r + 26, r + 4, Math.Abs(x - obstaculos[0])); l = R.L(l, Math.Min(l, obstaculos[1] - r - 4.5f), w); } return l;   // contorna a pedra pela frente
        }
        bool AndarFora(ref float x, ref float z, ref float dx, ref float dz, float tx, float tz, float v, float faixa, bool trilha, float chega)
        {
            float ex = tx - x, ez = tz - z, d = (float)Math.Sqrt(ex * ex + ez * ez); if (d < chega) return true; float qx = ex / d, qz = ez / d; if (trilha && Math.Abs(ex) > 12) { float sen = Math.Sign(ex); qx = sen; qz = (Leito(x + sen * 4) + sen * 1.5f + faixa * .8f - z) * .16f; }
            float a = (float)Math.Atan2(dz, dx), e = Cheiro(x + 4 * (float)Math.Cos(a - .55), z + 4 * (float)Math.Sin(a - .55)), g = Cheiro(x + 4 * (float)Math.Cos(a + .55), z + 4 * (float)Math.Sin(a + .55)); if (trilha) { float vira = .30f * (g - e) / (g + e + .6f); float c = (float)Math.Cos(vira), s0 = (float)Math.Sin(vira), n0 = qx * c - qz * s0; qz = qx * s0 + qz * c; qx = n0; }
            for (int i = 0; i + 2 < obstaculos.Length; i += 3) { float ox = x - obstaculos[i], oz = z - obstaculos[i + 1], r = obstaculos[i + 2] + 2.2f, od = (float)Math.Sqrt(ox * ox + oz * oz); if (od < r + 3 && od > .01f) { float k = Math.Max(0, (r + 3 - od) / 3) * 1.6f; if (qx * ox + qz * oz > 0) k *= .3f; qx += ox / od * k; qz += r > 5 ? -k * 1.3f : oz / od * k - (oz <= 0 ? k * .8f : -k * .4f); } }
            float q = (float)Math.Sqrt(qx * qx + qz * qz); if (q < 1e-4f) q = 1; dx += (qx / q - dx) * .17f; dz += (qz / q - dz) * .17f; q = (float)Math.Sqrt(dx * dx + dz * dz); if (q < .05f) { dx = qx; dz = qz; q = Math.Max(.05f, (float)Math.Sqrt(dx * dx + dz * dz)); } dx /= q; dz /= q; x += dx * v; z = Math.Max(1, Math.Min(Mundo.Prof - 1.5f, z + dz * v)); return false;
        }
        bool AndarFora(Obreira o, float tx, float tz, bool trilha, float chega) { return AndarFora(ref o.x, ref o.y, ref o.dx, ref o.dy, tx, tz, Vel(o), o.faixa, trilha, chega); }
        public const float PortaZ = 4.2f;
        bool Emergir(Obreira o) { if (!Andar(o, mundo.ParaSaida())) return false; o.lugar = Fora; o.y = PortaZ + o.faixa; o.cel = -1; o.dy = 0; return true; }
        bool Entrar(Obreira o) { if (!AndarFora(o, mundo.entrada + .5f, PortaZ, true, 1.7f)) return false; o.lugar = Dentro; int c = -1; for (int x = -6; x <= 6; x++) { int q = Mundo.I(mundo.entrada + x, Mundo.Sup); if (mundo.cel[q] == Mundo.Vao && (c < 0 || Math.Abs(x) < Math.Abs(c % Mundo.L - mundo.entrada))) c = q; } if (c >= 0) o.x = c % Mundo.L + .5f; o.y = Mundo.Sup + .5f; o.cel = -1; o.dy = 1; o.dx = 0; return true; }

        // ==================================================================== decisões
        int NaTrilha { get { return conta[(int)Tarefa.Sair] + conta[(int)Tarefa.Procurar] + conta[(int)Tarefa.Escalar] + conta[(int)Tarefa.Cortar] + conta[(int)Tarefa.Descer] + conta[(int)Tarefa.Voltar] + conta[(int)Tarefa.Fora]; } }
        int VagasTrilha { get { int n = 0; foreach (Obreira o in eco.gente) if (Busca(o)) n++; float k = eco.evento == TipoEvento.Aranha ? .5f : eco.evento == TipoEvento.Seca ? .6f : 1; return (int)(k * (n <= 14 ? n : 14 + (n - 14) * .17f)); } }
        static bool Busca(Obreira o) { return o.casta == Casta.Cortadeira || o.casta == Casta.Nanitica && o.id % 3 == 0; }
        static bool Cava(Obreira o) { return o.casta == Casta.Escavadora || o.casta == Casta.Nanitica && o.id % 3 == 1; }
        int NaObra { get { return conta[(int)Tarefa.IrObra] + conta[(int)Tarefa.Cavar] + conta[(int)Tarefa.Subir] + conta[(int)Tarefa.Despejar] + conta[(int)Tarefa.Recolher]; } }
        bool TemObra { get { return frente.Count > 0 && (ObraEmCurso != null || reparos.Count > 0); } }
        int vagasTrilha; long vagasEm = -1;
        void Mudar(Obreira o, int camara) { o.extra = camara; Passar(o, Tarefa.Mudar, 0); }
        void Decidir(Obreira o)
        {
            if (vagasEm != passo / 50) { vagasEm = passo / 50; vagasTrilha = VagasTrilha; }
            if (o.lugar == Fora) { Passar(o, o.casta == Casta.Soldado ? Tarefa.Guardar : Tarefa.Recolher, 0); return; }
            if (mortas.Count > 0 && o.casta != Casta.Soldado) foreach (Morta m in mortas) if (m.levadora == 0 && m.lugar == Dentro && m.idade > 100 && Math.Abs(m.x - o.x) + Math.Abs(m.y - o.y) < 16 && s.Chance(.7)) { m.levadora = o.id; Passar(o, Tarefa.BuscarMorta, 0); return; }
            if (Cava(o) && TemObra && NaObra < VagasObra) { Passar(o, Tarefa.IrObra, 0); conta[(int)Tarefa.IrObra]++; return; }
            if (Busca(o) && NaTrilha < vagasTrilha && chuva < .35f && (aranha.estado != 2 || s.Chance(.4))) { Passar(o, Tarefa.Sair, 0); conta[(int)Tarefa.Sair]++; return; }
            if (o.casta == Casta.Soldado && conta[(int)Tarefa.Guardar] < Math.Min(14, 2 + eco.gente.Count / 160) && chuva < .5f) { conta[(int)Tarefa.Guardar]++; Passar(o, Tarefa.Guardar, 0); return; }
            if (o.casta <= Casta.Jardineira) { if (s.Chance(.004)) o.alvo = (short)Casa(o); o.extra = -1; Passar(o, Tarefa.Cuidar, 0); return; }
            if (s.Chance(.45)) Mudar(o, s.N(eco.jardins)); else Passar(o, Tarefa.Repousar, 200 + s.N(1800));
        }

        void Viver(Obreira o)
        {
            if (o.espera > 0) { o.espera--; return; }
            switch ((Tarefa)o.tarefa)
            {
                case Tarefa.Repousar: Decidir(o); break;
                case Tarefa.Mudar:
                    if (o.extra >= 1000) { if (IrCelula(o, o.extra - 1000)) Passar(o, Tarefa.Repousar, 150 + s.N(1500)); break; }
                    if (o.extra >= eco.jardins && o.extra < 12) o.extra = 0; if (Andar(o, mundo.ParaCamara(o.extra))) { int c = NoVao(mundo.camaras[o.extra].celulas); o.extra = 1000 + c; o.cel = -1; } else if (o.casta != Casta.Nanitica && s.Chance(.0035) && o.y > Mundo.Sup + 14) Passar(o, Tarefa.Repousar, 300 + s.N(2500)); break;
                case Tarefa.Cuidar: Cuidar(o); break;
                case Tarefa.Sair: if (chuva > .5f) { Mudar(o, 0); break; } if (Emergir(o)) { o.extra = EscolherFonte(); o.melhor = 0; Passar(o, Tarefa.Procurar, 0); o.dx = o.extra >= 0 ? Math.Sign(fontes[o.extra].x - o.x) : s.Chance(.5) ? 1 : -1; o.dy = 0; } break;
                case Tarefa.Procurar: Procurar(o); break;
                case Tarefa.Escalar: { int t = 90 + s.N(160); Passar(o, Tarefa.Cortar, t); o.parada = (short)t; } break;
                case Tarefa.Cortar: Cortar(o); break;
                case Tarefa.Descer: Passar(o, Tarefa.Voltar, 0); break;
                case Tarefa.Fora: { bool achou = s.Chance(.93); if (achou) { o.carga = (byte)Carga.Folha; } o.y = Math.Max(2, Math.Min(Mundo.Prof - 3, Leito(o.x) + o.faixa)); o.dx = o.x < 9 ? 1 : -1; o.dy = 0; Passar(o, Tarefa.Voltar, 0); } break;
                case Tarefa.Voltar: Voltar(o); break;
                case Tarefa.Entregar: Entregar(o); break;
                case Tarefa.IrObra: if (!TemObra) { Mudar(o, s.N(eco.jardins)); break; } if (Andar(o, mundo.ObraAtual)) { Passar(o, Tarefa.Cavar, 25 + s.N(40)); Encarar(o); } break;
                case Tarefa.Cavar:
                    if (!TemObra) { Mudar(o, s.N(eco.jardins)); break; } if (credito >= 1) { if (Tirar(o)) { o.carga = (byte)Carga.Grao; Passar(o, Tarefa.Subir, 6); } else Passar(o, Tarefa.IrObra, 0); break; }
                    Encarar(o); o.espera = (short)(8 + s.N(8)); if (++o.parada > 70) Mudar(o, s.N(eco.jardins)); break;
                case Tarefa.Subir: if (chuva > .6f && o.y < Mundo.Sup + 40) break; if (Emergir(o)) { float lado = s.Chance(.5) ? 1 : -1; o.extra = (int)((mundo.entrada + lado * (4 + 30 * s.F() * s.F() + 6 * s.F())) * 100) * 100 + 2 + s.N(17); Passar(o, Tarefa.Despejar, 0); o.dx = lado; } break;
                case Tarefa.Despejar: if (AndarFora(o, o.extra / 100 / 100f, o.extra % 100, false, 1.2f) || ++o.parada > 900) { if (o.carga == (byte)Carga.Grao) Largar(o.x, o.y); o.carga = 0; Passar(o, Tarefa.Recolher, 12); } break;
                case Tarefa.Recolher: if (Entrar(o)) { if (Cava(o) && TemObra && NaObra < VagasObra) Passar(o, Tarefa.IrObra, 0); else Mudar(o, s.N(eco.jardins)); } break;
                case Tarefa.LevarLixo: { int k = o.extra; if (k >= eco.lixeiras) { Passar(o, Tarefa.Subir, 0); break; } if (Andar(o, mundo.ParaCamara(12 + k))) { lixo[k] = Math.Min(1, lixo[k] + .00006f); o.carga = 0; Passar(o, Tarefa.Mudar, 20); o.extra = o.alvo < eco.jardins ? o.alvo : 0; } } break;
                case Tarefa.Guardar: Guardar(o); break;
                case Tarefa.Lutar: if (!aranha.ativa) { Passar(o, Tarefa.Guardar, 0); break; } { float a = (o.semente & 63) * .098f; AndarFora(o, aranha.x + 5.5f * (float)Math.Cos(a), aranha.z + 4 * (float)Math.Sin(a), false, 1.1f); o.dx += (aranha.x - o.x) * .006f; } break;
                case Tarefa.LevarCria: { int k = o.extra; if (Andar(o, mundo.ParaCamara(k))) { o.carga = 0; o.alvo = (short)k; o.extra = -1; Passar(o, Tarefa.Cuidar, 30); } } break;
                case Tarefa.BuscarMorta: { Morta m = MortaDe(o); if (m == null) { Mudar(o, 0); break; } if (IrCelula(o, Mundo.I((int)m.x, (int)m.y))) { if (Math.Abs(m.x - o.x) + Math.Abs(m.y - o.y) < 3) { o.carga = (byte)Carga.Morta; o.extra = s.N(Math.Max(1, eco.lixeiras)); Passar(o, Tarefa.LevarMorta, 15); } else { m.levadora = 0; m.idade = -400; Mudar(o, s.N(eco.jardins)); } } } break;
                case Tarefa.LevarMorta:
                    {
                        Morta m = MortaDe(o); if (m == null) { o.carga = 0; Mudar(o, 0); break; } bool chegou; if (o.lugar == Dentro && eco.lixeiras > 0) chegou = Andar(o, mundo.ParaCamara(12 + Math.Min(o.extra, eco.lixeiras - 1))); else if (o.lugar == Dentro) { if (Emergir(o)) o.dx = s.Chance(.5) ? 1 : -1; chegou = false; } else chegou = AndarFora(o, mundo.entrada + ((o.id & 1) * 2 - 1) * 55, 17, false, 2) || ++o.parada > 1200;
                        m.x = o.x; m.y = o.y; m.lugar = o.lugar; if (chegou) { mortas.Remove(m); o.carga = 0; if (o.lugar == Dentro) { lixo[Math.Min(o.extra, eco.lixeiras - 1)] += .0004f; Mudar(o, s.N(eco.jardins)); } else Passar(o, Tarefa.Recolher, 10); }
                    } break;
            }
        }
        Morta MortaDe(Obreira o) { foreach (Morta m in mortas) if (m.levadora == o.id) return m; return null; }
        void Encarar(Obreira o) { float md = 1e9f; foreach (int c in frente) { float dx = c % Mundo.L + .5f - o.x, dy = c / Mundo.L + .5f - o.y, d = dx * dx + dy * dy; if (d < md) { md = d; float q = (float)Math.Sqrt(Math.Max(.01f, d)); o.dx = dx / q; o.dy = dy / q; } } }

        void Cuidar(Obreira o)
        {
            if (o.alvo >= eco.jardins) o.alvo = 0; Mapa m = mundo.ParaCamara(o.alvo); if (m.d[Cel(o)] != 0) { Andar(o, m); o.extra = -1; return; }
            if (o.extra < 0) { if (agua > .25f && o.carga == 0 && eco.jardins > 1 && mundo.camaras[o.alvo].cy < Mundo.Sup + 62 && s.Chance(.05)) { int f = Fundo(); if (f != o.alvo) { o.carga = (byte)Carga.Cria; o.extra = f; Passar(o, Tarefa.LevarCria, 0); return; } } o.extra = NoVao(mundo.camaras[o.alvo].celulas); o.cel = -1; }
            if (!IrCelula(o, o.extra)) return; o.extra = -1; bool doente = eco.evento == TipoEvento.Praga && eco.praga == o.alvo;
            if (s.Chance(doente ? .10 : .008)) { o.carga = (byte)Carga.Lixo; o.extra = s.N(Math.Max(1, eco.lixeiras)); Passar(o, Tarefa.LevarLixo, 15); return; } if (s.Chance(.05)) Passar(o, Tarefa.Repousar, 60 + s.N(600)); else o.espera = (short)(15 + s.N(doente ? 60 : 220));
        }
        int Fundo() { int m = 0; for (int i = 1; i < eco.jardins; i++) if (mundo.camaras[i].cy > mundo.camaras[m].cy) m = i; return m; }

        // ==================================================================== folhas
        int EscolherFonte()
        {
            float t = 0; bool falta = false; for (int i = 0; i < fontes.Count; i++) { Fonte f = fontes[i]; if (!f.conhecida) { falta = true; continue; } t += Peso(f); } if (t <= 0 || falta && s.Chance(.10)) return -1; float r = s.F() * t; for (int i = 0; i < fontes.Count; i++) { if (!fontes[i].conhecida) continue; r -= Peso(fontes[i]); if (r <= 0) return i; } return -1;
        }
        float Peso(Fonte f) { if (f.tipo == 0) { float a = 0; foreach (float x in folhas) a += x; f.tem = a / folhas.Length; } return f.tem < .22f && f.tipo == 0 ? 0 : f.tem <= 0 ? 0 : (1.5f + Math.Min(f.forca, 30)) * (f.tipo == 3 ? 4 : 1) * (f.tipo == 0 ? .3f + f.tem : 1); }
        static float Alcance(Fonte f) { return f.tipo == 3 ? 24 : f.tipo == 0 ? 3.2f : 1.5f; }
        void Procurar(Obreira o)
        {
            if (chuva > .5f || ++o.parada > 3000) { Passar(o, Tarefa.Voltar, 0); return; }
            if (o.extra < 0 || o.extra >= fontes.Count)
            {   // exploradora: caminha à toa, tendendo a se afastar do ninho
                o.extra = -1; float lado = o.x > mundo.entrada ? 1 : -1; if (Math.Abs(o.x - mundo.entrada) < 6) lado = Math.Sign(o.dx + .001f); float a = 1.1f * R.Ruido(passo * .012f, o.id * 3.1f, 0); AndarFora(ref o.x, ref o.y, ref o.dx, ref o.dy, o.x + lado * 10 * (float)Math.Cos(a), Math.Max(3, Math.Min(20, o.y + 12 * (float)Math.Sin(a))), Vel(o) * .85f, 0, false, .1f);
                for (int i = 0; i < fontes.Count; i++) { Fonte f = fontes[i]; if (f.tem > .1f && Math.Abs(f.x - o.x) < Alcance(f) + 12 && Math.Abs(f.z - o.y) < 16) { o.extra = i; f.conhecida = true; break; } } return;
            }
            Fonte q = fontes[o.extra]; bool borda = q.tipo == 1 || q.tipo == 2; float tx = q.x, tz = borda ? Leito(q.x) : q.z; if (q.tipo == 3) { tx += (o.x < q.x ? -1 : 1) * 21 * q.tem; tz += o.faixa * 6; } else if (q.tipo == 0) { tx += 1.5f * o.faixa; tz += ((o.semente >> 4) & 7) * .3f - 1; }
            if (!AndarFora(o, tx, tz, true, borda ? 1.6f : 2.2f)) return; if (borda) { Passar(o, Tarefa.Fora, 400 + s.N(1200)); return; }
            if (q.tipo == 3) { int t = 120 + s.N(200); Passar(o, Tarefa.Cortar, t); o.parada = (short)t; o.dx = Math.Sign(q.x - o.x); return; }
            int m = 0; float mv = -1; for (int k = 0; k < 4; k++) { int i = s.N(folhas.Length); if (folhas[i] > mv) { mv = folhas[i]; m = i; } } if (mv < .2f) { o.extra = 1 + s.N(2); fontes[o.extra].conhecida = true; o.parada = 0; return; } o.folha = (byte)m; { int t = 110 + s.N(60); Passar(o, Tarefa.Escalar, t); o.parada = (short)t; }
        }
        void Cortar(Obreira o)
        {
            o.carga = (byte)Carga.Folha; if (!eco.jaTeveFolha) { eco.jaTeveFolha = true; eco.Marcar("primeira folha cortada", agoraVisto); } if (o.extra == 0) { folhas[o.folha] = Math.Max(.05f, folhas[o.folha] - .05f); int t = 100 + s.N(50); Passar(o, Tarefa.Descer, t); o.parada = (short)t; } else Passar(o, Tarefa.Voltar, 0);
        }
        void Voltar(Obreira o)
        {
            if (o.carga == (byte)Carga.Folha) { int c = CelSup(o.x, o.y); if (c >= 0) cheiro[c] = Math.Min(12, cheiro[c] + .35f); } if (!Entrar(o)) { if (++o.parada > 4000) { o.parada = 0; o.x = mundo.entrada + 8; o.y = 6; resgates++; } return; }
            if (o.carga == (byte)Carga.Folha) { if (o.extra >= 0 && o.extra < fontes.Count) { fontes[o.extra].forca = Math.Min(40, fontes[o.extra].forca + 1); fontes[o.extra].conhecida = true; } o.alvo = (short)MaisFaminta(); o.extra = -1; Passar(o, Tarefa.Entregar, 0); } else Mudar(o, s.N(eco.jardins));
        }
        int MaisFaminta() { float t = 0; for (int i = 0; i < eco.jardins; i++) t += 108 - Math.Min(100, eco.fungo[i]); float r = s.F() * t; for (int i = 0; i < eco.jardins; i++) { r -= 108 - Math.Min(100, eco.fungo[i]); if (r <= 0) return i; } return 0; }
        void Entregar(Obreira o)
        {
            if (o.alvo >= eco.jardins) o.alvo = 0; if (o.extra < 0) { if (!Andar(o, mundo.ParaCamara(o.alvo))) return; Camara c = mundo.camaras[o.alvo]; int k = NoVao(c.celulas); for (int t = 0; t < 6; t++) { int q = NoVao(c.celulas); if (q / Mundo.L < k / Mundo.L) k = q; } o.extra = k; o.cel = -1; return; }
            if (o.parada == 0) { if (IrCelula(o, o.extra)) { o.parada = 1; o.espera = (short)(40 + s.N(60)); } return; } o.carga = 0; if (o.casta == Casta.Nanitica) { o.extra = -1; Passar(o, Tarefa.Cuidar, 0); if (s.Chance(.8)) Passar(o, Tarefa.Repousar, 100 + s.N(500)); } else Passar(o, Tarefa.Repousar, 200 + s.N(1600));
        }
        void Guardar(Obreira o)
        {
            if (o.lugar == Dentro) { if (Emergir(o)) { o.extra = 0; o.melhor = 0; } return; } if (chuva > .5f || o.extra > 14) { Passar(o, Tarefa.Recolher, 0); return; } if (aranha.ativa && Math.Abs(aranha.x - o.x) < 90) { Passar(o, Tarefa.Lutar, 0); return; }
            if (o.melhor == 0) { o.melhor = 1 + (int)((mundo.entrada + (s.F() * 2 - 1) * 15) * 10) * 100 + 1 + s.N(13); } int m = (int)o.melhor - 1; if (AndarFora(o, m / 100 / 10f, m % 100, false, 1) || ++o.parada > 400) { o.melhor = 0; o.extra++; o.parada = 0; o.espera = (short)(150 + s.N(900)); }
        }

        // ==================================================================== acontecimentos
        public void IniciarEvento(TipoEvento t)
        {
            if (t == TipoEvento.Aranha) { float lado = s.Chance(.5) ? 1 : -1; aranha = new Aranha { ativa = true, x = lado > 0 ? Mundo.L + 12 : -12, z = 13, dx = -lado, resta = 3000 + s.N(3000), estado = 0 }; aranha.bote = 700; }
            else if (t == TipoEvento.Alagamento) { Chover(1, 6000 + s.N(6000)); desabadas = 1; }
            else if (t == TipoEvento.Seca) desabadas = 2;
            else if (t == TipoEvento.FolhaGigante) { while (fontes.Count > 3) fontes.RemoveAt(3); fontes.Add(new Fonte { tipo = 3, x = mundo.entrada - 44 - s.F() * 10, z = 12, tem = 1 }); }
        }
        void Acontecimentos(int ritmo)
        {
            if (fontes.Count > 3) { Fonte g = fontes[3]; g.tem = eco.evento == TipoEvento.FolhaGigante ? Math.Max(.02f, 1 - (float)((DiaAgora - eco.eventoInicio) / 5)) : 0; if (g.tem <= 0) fontes.RemoveAt(3); else if (passo % 400 == 0 && DiaAgora - eco.eventoInicio > .01) g.conhecida = true; }
            if (aranha.ativa) Rondar(); else if (eco.evento == TipoEvento.Forideos && eco.vitimas > 0 && passo % Math.Max(50, 4 * PassosPorHora / ritmo / 34) == 0) { List<Obreira> l = eco.gente.FindAll(delegate(Obreira o) { return o.lugar == Fora && o.tarefa == (byte)Tarefa.Voltar && o.carga == (byte)Carga.Folha; }); if (l.Count > 0) { eco.vitimas--; Morrer(l[s.N(l.Count)], true); } }
            if (desabadas == 1 && agua > .5f || desabadas == 2 && seca > .5f) Desabar(desabadas == 1 ? s.Entre(.03f, .08f) : .015f);
            if (eco.revoadaAgora) { eco.revoadaAgora = false; revoadaPasso = 0; if (alados.Count < 24) for (int i = 0; i < 6; i++) CriarAlados(); Chover(Math.Max(chuva, .32f), 1300); foreach (Alado a in alados) a.espera = 2100 + s.N(5200); } if (revoadaPasso >= 0) { revoadaPasso++; if (alados.Count == 0) revoadaPasso = -1; } for (int i = alados.Count - 1; i >= 0; i--) if (!ViverAlado(alados[i])) alados.RemoveAt(i);
        }
        /// <summary>Tapa parte das células altas, sem nunca cortar passagem nem soterrar ninguém. Elas entram na lista de reparos.</summary>
        void Desabar(float parte)
        {
            desabadas = 0; HashSet<int> gente = new HashSet<int>(); foreach (Obreira o in eco.gente) if (o.lugar == Dentro) { int c = Cel(o); gente.Add(c); if (o.cel >= 0) gente.Add(o.cel); } gente.Add(Mundo.I((int)rainha.x, Math.Max(Mundo.Sup, (int)rainha.y))); List<int> altas = new List<int>(); HashSet<int> jardins = new HashSet<int>(); foreach (Camara c in mundo.camaras) foreach (int i in c.celulas) jardins.Add(i);
            for (int y = Mundo.Sup + 3; y < Mundo.Sup + 75; y++) for (int x = 3; x < Mundo.L - 3; x++) { int c = Mundo.I(x, y); if (mundo.cel[c] == Mundo.Vao && !jardins.Contains(c) && !(y < Mundo.Sup + 14 && Math.Abs(x - mundo.entrada) < 9)) altas.Add(c);   /* a boca do ninho não se fecha */ } int quer = (int)(altas.Count * parte); for (int t = 0; t < altas.Count * 3 && quer > 0; t++) { int c = altas[s.N(altas.Count)]; if (mundo.cel[c] != Mundo.Vao || gente.Contains(c) || !mundo.Dispensavel(c)) continue; mundo.Tapar(c); reparos.Add(c); quer--; } frenteSuja = true;
        }
        void Rondar()
        {
            Aranha a = aranha; if (a.estado != 3 && --a.resta <= 0) a.estado = 3; int na = 0; foreach (Obreira o in eco.gente) if (o.tarefa == (byte)Tarefa.Lutar && Math.Abs(o.x - a.x) < 9) na++; a.ameaca += (Math.Min(1, na / 4f) - a.ameaca) * .01f; if (a.ameaca > .85f && a.resta < 2500 && s.Chance(.002)) a.estado = 3;
            if (a.estado == 3) { float b = a.x > mundo.entrada ? Mundo.L + 14 : -14; a.pausa = 0; a.x += Math.Sign(b - a.x) * .8f; a.dx += (Math.Sign(b - a.x) - a.dx) * .1f; a.dz *= .9f; if (Math.Abs(a.x - b) < 2) { a.ativa = false; eco.vitimas = 0; } return; }
            if (a.pausa > 0) { a.pausa--; a.bote--; return; } if (a.estado == 0) { float alvo = (mundo.entrada + (a.x > mundo.entrada ? 85 : -85)); if (AndarFora(ref a.x, ref a.z, ref a.dx, ref a.dz, alvo, 16, .5f, 0, false, 3)) a.estado = 1; if (s.Chance(.01)) a.pausa = 20 + s.N(60); return; }
            if (--a.bote <= 0 && eco.vitimas > 0) { a.estado = 2; Obreira m = null; float md = 26; foreach (Obreira o in eco.gente) { if (o.lugar != Fora || o.tarefa == (byte)Tarefa.Fora || !Viva(o) || o.casta == Casta.Soldado) continue; float d = Math.Abs(o.x - a.x) + Math.Abs(o.y - a.z); if (d < md) { md = d; m = o; } } if (m == null) { a.bote = 40; a.estado = 1; } else if (AndarFora(ref a.x, ref a.z, ref a.dx, ref a.dz, m.x, m.y, 1.25f, 0, false, 1.8f)) { Morrer(m, false); eco.vitimas--; a.bote = Math.Max(120, a.resta / (eco.vitimas + 2)); a.pausa = 60; a.estado = 1; } return; }
            float tx = mundo.entrada + (a.x > mundo.entrada ? 1 : -1) * (60 + 45 * R.Ruido(passo * .0021f, 7, 0)), tz = Leito(a.x) + 5 * R.Ruido(passo * .004f, 3, 1); AndarFora(ref a.x, ref a.z, ref a.dx, ref a.dz, tx, tz, .34f, 0, false, 1.5f); if (s.Chance(.012)) a.pausa = 25 + s.N(120);
        }
        void CriarAlados()
        {
            int quer = (int)(Math.Min(70, 22 + eco.gente.Count * .016f) * Math.Min(1, (eco.dia - Math.Max(0, eco.revoadaAviso) + 1) / 9f)); int k = 0; while (alados.Count < quer && k++ < 9) { int c = s.N(eco.jardins), i = NoVao(mundo.camaras[c].celulas); alados.Add(new Alado { femea = s.Chance(.4), camara = c, x = i % Mundo.L + .5f, y = i / Mundo.L + .5f, espera = s.N(300), semente = s.N(1 << 20), faixa = s.F() * 2 - 1, dx = 1 }); }
        }
        bool ViverAlado(Alado a)
        {
            if (a.espera > 0) { a.espera--; if (a.estado != 4) return true; } float v = a.femea ? .30f : .36f;
            if (a.estado == 0) { if (revoadaPasso >= 0) { a.estado = 1; a.cel = -1; return true; } Camara c = mundo.camaras[a.camara]; if (a.cel < 0) { a.cel = NoVao(c.celulas); a.ax = a.cel % Mundo.L + .5f; a.ay = a.cel / Mundo.L + .5f; } float dx = a.ax - a.x, dy = a.ay - a.y, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < .5f || !mundo.Livre((int)(a.x + dx / d), (int)(a.y + dy / d))) { a.cel = -1; a.espera = 200 + s.N(1500); return true; } a.dx += (dx / d - a.dx) * .1f; a.dy += (dy / d - a.dy) * .1f; a.x += dx / d * v * .6f; a.y += dy / d * v * .6f; return true; }
            if (a.estado == 1) { if (AndarAte(mundo.ParaSaida(), ref a.x, ref a.y, ref a.ax, ref a.ay, ref a.cel, ref a.dx, ref a.dy, a.faixa, v, a.semente)) { a.lugar = Fora; a.y = PortaZ; a.estado = 2; a.ax = mundo.entrada + a.faixa * 26; a.ay = 2 + s.F() * 17; a.dy = 0; } return true; }
            if (a.estado == 2) { if (AndarFora(ref a.x, ref a.y, ref a.dx, ref a.dy, a.ax, a.ay, v, 0, false, 1.2f)) { a.estado = 3; a.espera = 60 + s.N(260); } return true; }
            if (a.estado == 3) { a.estado = 4; a.ax = (a.faixa > 0 ? 1 : -1) * (.35f + .5f * s.F()); a.ay = .45f + .55f * s.F(); a.dx = a.ax; a.espera = 0; return true; }
            a.espera++; float t = a.espera; a.altura += a.ay * Math.Min(1, t / 30f) * 1.35f; a.x += a.ax * Math.Min(1, t / 40f) + .16f * R.Ruido(t * .06f, a.semente & 1023, 0); a.y += .10f; return a.altura < 190 && a.x > -12 && a.x < Mundo.L + 12;
        }

        // ==================================================================== a abertura
        public const int FimAbertura = 1850; public int passoAbertura;
        public static readonly int[] Atos = { 0, 170, 330, 430, 1080, 1160, 1350, 1700, FimAbertura };
        void Abertura(DateTime agora)
        {
            int t = ++passoAbertura; abertura = t / (float)FimAbertura; Rainha q = rainha; float xe = mundo.entrada + .5f; Escavacao e = mundo.obras[0];
            if (t <= 170) { float u = t / 170f, v = 1 - u; q.x = xe + 17 + 200 * v * v; q.y = 7 + 6 * v; q.altura = 95 * v * v + 16 * v * (float)Math.Sin(u * 9) * v; q.dx = -1; }
            else if (t <= 330) { q.altura = 0; q.asas = t < 230 ? 1 : t < 280 ? .5f : 0; q.x -= .008f; }
            else if (t <= 430) { float dx = xe - q.x, dz = PortaZ - q.y, d = (float)Math.Sqrt(dx * dx + dz * dz); if (d > .3f) { q.x += dx / d * .2f; q.y += dz / d * .2f; q.dx += (dx / d - q.dx) * .1f; q.dy += (dz / d - q.dy) * .1f; } }
            else if (t <= 1080)
            {
                int quer = (int)(e.total * Math.Min(1, (t - 430) / 640f)); while (e.total - e.celulas.Count < quer && e.celulas.Count > 0) { int c = e.celulas[0]; e.celulas.RemoveAt(0); mundo.Abrir(c); frente.Clear(); q.ax = c % Mundo.L + .5f; q.ay = c / Mundo.L + .5f; if (s.Chance(.5)) Largar(xe + (s.F() * 2 - 1) * 17, 2 + 9 * s.F()); } if (q.lugar == Fora) { q.lugar = Dentro; q.x = xe; q.y = Mundo.Sup + .5f; q.dy = 1; q.dx = 0; q.cel = -1; }
                List<int> um = new List<int> { Mundo.I((int)q.ax, (int)q.ay) }; mapaRainha = mapaRainha ?? new Mapa(); mapaRainha.Refazer(mundo, um); int aqui = Mundo.I((int)q.x, (int)q.y); if (mapaRainha.d[aqui] != Mapa.Longe && mapaRainha.d[aqui] > 32) AndarAte(mapaRainha, ref q.x, ref q.y, ref q.px, ref q.py, ref q.cel, ref q.dx, ref q.dy, 0, .33f, 3);
            }
            else if (t <= 1160) { /* a saúva de verdade fecha a entrada aqui; por decisão do responsável, a boca fica aberta: na tela, parecia defeito */ Mapa m = mundo.ParaCamara(0); AndarAte(m, ref q.x, ref q.y, ref q.px, ref q.py, ref q.cel, ref q.dx, ref q.dy, 0, .5f, 3); q.camara = 0; }
            else if (t <= 1700) { if (t == 1161) { q.cel = -1; q.espera = 60; } bool viva = eco.rainhaViva; MoverRainha(1); nivelAbertura = t < 1220 ? 0 : t < 1350 ? .07f * (t - 1220) / 130f : .07f + .33f * (t - 1350) / 350f; if (t == 1700) { eco.Abrir(agora); foreach (Obreira o in eco.gente) { o.nasce = 0; Colocar(o); o.espera = (short)s.N(50); o.x = o.x * .5f + (q.x + (s.F() - .5f) * 14) * .5f; int c = Perto(o.x, o.y, null); o.x = c % Mundo.L + .5f; o.y = c / Mundo.L + .5f; } } }
            else { nivelAbertura = .40f; MoverRainha(1); foreach (Obreira o in eco.gente) Viver(o); if (t > 1760 && reparos.Count > 0 && t % 2 == 0) { int c = reparos[reparos.Count - 1]; reparos.RemoveAt(reparos.Count - 1); mundo.Abrir(c); } if (t >= FimAbertura) { while (reparos.Count > 0) { mundo.Abrir(reparos[0]); reparos.RemoveAt(0); } abertura = -1; obra = 1; frenteSuja = true; mapaRainha = null; fracDia = 0; } }
        }
        Mapa mapaRainha;
    }
}

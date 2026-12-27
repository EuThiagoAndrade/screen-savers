// A luz de cada hora: posição do sol e da lua, cor do céu, chuva e noite. O corte do ninho tem uma luz própria e constante, como a de uma vitrine de museu.
using System;

namespace Formigueiro
{
    sealed class Luz
    {
        sealed class Chave
        {
            public float alt; public V3 cor, ceu, solo, rim, nev, zen, hor, arv, sol; public float dens, estrelas, disco, neblina;
            public static Chave Mix(Chave a, Chave b, float t) { return new Chave { cor = V3.Mix(a.cor, b.cor, t), ceu = V3.Mix(a.ceu, b.ceu, t), solo = V3.Mix(a.solo, b.solo, t), rim = V3.Mix(a.rim, b.rim, t), nev = V3.Mix(a.nev, b.nev, t), zen = V3.Mix(a.zen, b.zen, t), hor = V3.Mix(a.hor, b.hor, t), arv = V3.Mix(a.arv, b.arv, t), sol = V3.Mix(a.sol, b.sol, t), dens = R.L(a.dens, b.dens, t), estrelas = R.L(a.estrelas, b.estrelas, t), disco = R.L(a.disco, b.disco, t), neblina = R.L(a.neblina, b.neblina, t) }; }
        }
        // altura do sol em graus; do meio-dia para a noite fechada
        static readonly Chave[] chaves = {
            new Chave { alt = 34, cor = new V3(4.5, 4.25, 3.75), ceu = new V3(.62, .74, .92), solo = new V3(.34, .22, .14), rim = new V3(.35, .40, .46), nev = new V3(.34, .42, .50), zen = new V3(.10, .34, 1.12), hor = new V3(.86, 1.20, 1.62), arv = new V3(.075, .125, .050), sol = new V3(1.0, .95, .85), dens = .00050f, neblina = .42f },
            new Chave { alt = 12, cor = new V3(4.5, 3.75, 2.75), ceu = new V3(.52, .60, .76), solo = new V3(.32, .19, .11), rim = new V3(.50, .42, .36), nev = new V3(.40, .36, .32), zen = new V3(.10, .29, .86), hor = new V3(1.15, 1.14, 1.12), arv = new V3(.060, .080, .036), sol = new V3(1.0, .80, .55), dens = .00060f, neblina = .42f, disco = .5f },
            new Chave { alt = 2.5f, cor = new V3(4.1, 2.15, .95), ceu = new V3(.34, .33, .46), solo = new V3(.24, .12, .07), rim = new V3(.95, .48, .22), nev = new V3(.34, .16, .085), zen = new V3(.075, .135, .42), hor = new V3(1.55, .60, .16), arv = new V3(.018, .016, .012), sol = new V3(1.0, .52, .20), dens = .00070f, neblina = .28f, disco = 1 },
            new Chave { alt = -4, cor = new V3(2.6, 2.1, 1.9), ceu = new V3(.27, .30, .44), solo = new V3(.14, .080, .060), rim = new V3(.62, .52, .72), nev = new V3(.065, .045, .055), zen = new V3(.014, .028, .080), hor = new V3(.27, .115, .072), arv = new V3(.0055, .0055, .0065), sol = new V3(.5, .2, .08), dens = .0016f, estrelas = .12f, neblina = .15f },
            new Chave { alt = -12, cor = new V3(3.7, 3.55, 3.35), ceu = new V3(.23, .30, .42), solo = new V3(.120, .075, .055), rim = new V3(.72, .92, 1.25), nev = new V3(.0032, .0075, .0125), zen = new V3(.0030, .0075, .021), hor = new V3(.012, .024, .046), arv = new V3(.0016, .0026, .0036), dens = .0040f, estrelas = 1, neblina = .10f } };

        /// <summary>Preenche o olhar com a hora, a lua e o tempo que faz. u e v dizem onde a tela mostra céu, para pôr o sol e a lua no arco visível.</summary>
        public static void Acender(Olhar o, Ceu c, float chuva, float molhado, float seca, float agua, int clarao)
        {
            float alt = (float)(c.solAlt * 180 / Math.PI), la = (float)(c.luaAlt * 180 / Math.PI); Chave k = chaves[chaves.Length - 1]; if (alt >= chaves[0].alt) k = chaves[0]; else for (int i = 0; i < chaves.Length - 1; i++) if (alt < chaves[i].alt && alt >= chaves[i + 1].alt) k = Chave.Mix(chaves[i], chaves[i + 1], R.S(chaves[i].alt, chaves[i + 1].alt, alt));
            float noite = R.S(-3, -12, alt), luar = noite * R.S(-1, 12, la) * (.15f + .85f * c.iluminada), nub = R.S(.02f, .45f, chuva); Luzes f = o.fora; V3 ds = No(c.solAz, c.solAlt), dl = No(c.luaAz, c.luaAlt);
            // o sol vem de cima e um pouco da frente; de noite manda a luz de lado, como em um documentário, e a lua cheia a puxa para si
            V3 dia = new V3(ds.x * 1.0f, Math.Max(.16f, ds.y), .42).N, doc = new V3(-.42, .60, .80).N, lua = new V3(dl.x * .9f, Math.Max(.30f, dl.y * .9f), .45).N; f.luz = V3.Mix(V3.Mix(dia, doc, noite), lua, luar * .85f).N; f.corLuz = V3.Mix(k.cor, new V3(2.05, 2.55, 3.35), luar * .75f); f.ceu = V3.Mix(k.ceu, new V3(.26, .37, .56), luar * .7f); f.solo = k.solo; f.corRim = k.rim * (1 - noite * .35f * (1 - luar)); f.rim = new V3(alt > -6 ? .75 * Math.Sign(ds.x + .001f) : .50, .42, -.72); f.nevoa = k.nev; f.densidade = k.dens; f.tam = R.L(.05f, .15f, Math.Max(noite, nub)); f.forca = 1;
            o.zenite = k.zen; o.horizonte = k.hor; o.arvore = k.arv; o.corSol = k.sol; o.discoSol = k.disco * (alt > -1.2f ? 1 : 0); o.brilhoSol = alt > -9 ? 1 : 0; o.estrelas = k.estrelas * (1 - luar * .55f); o.neblina = k.neblina; o.nuvens = .09f + .08f * (float)Math.Sin(c.solAz * 3) * (1 - noite); if (noite > .5f) o.nuvens *= .35f; o.brilhoLua = la > -1 ? c.iluminada > .015f ? R.L(.42f, 1, noite) * (1 - nub) : 0 : 0; o.fase = (float)c.faseLua; o.giroLua = -.5f; o.raioLua = .0125f; o.raioSol = .0085f;
            if (nub > 0) { float claro = .26f + .10f * noite; f.corLuz = V3.Mix(f.corLuz, new V3(1, 1.02, 1.05) * ((f.corLuz.x + f.corLuz.y + f.corLuz.z) / 3 * claro), nub); f.ceu = V3.Mix(f.ceu, new V3(1, 1.03, 1.08) * ((f.ceu.x + f.ceu.y + f.ceu.z) / 3 * .95f), nub); V3 cinza = new V3(.93, 1, 1.08) * ((o.horizonte.x + o.horizonte.y + o.horizonte.z) / 3 * .62f); o.zenite = V3.Mix(o.zenite, cinza * .75f, nub); o.horizonte = V3.Mix(o.horizonte, cinza * 1.15f, nub); f.nevoa = V3.Mix(f.nevoa, cinza, nub); f.densidade = R.L(f.densidade, f.densidade * 2.6f, nub); o.nuvens = R.L(o.nuvens, 1, nub); o.estrelas *= 1 - nub; o.discoSol *= 1 - nub; o.brilhoSol *= 1 - nub; }
            if (seca > 0) o.arvore = V3.Mix(o.arvore, new V3(o.arvore.x * 1.9, o.arvore.y * 1.25, o.arvore.z * .95), seca * .8f); o.molhado = molhado; o.chuva = chuva; o.seca = seca; o.agua = agua; if (seca > 0) { f.corLuz = V3.Mix(f.corLuz, new V3(f.corLuz.x * 1.08, f.corLuz.y * 1.0, f.corLuz.z * .86), seca); o.neblina = Math.Min(.8f, o.neblina + .15f * seca); }
        }
        /// <summary>Quem olha está virado para o sul: o leste fica à esquerda.</summary>
        static V3 No(double az, double alt) { return new V3(-Math.Sin(az) * Math.Cos(alt), Math.Sin(alt), 0); }
        /// <summary>Põe o sol e a lua no pedaço de céu que a cena mostra: da esquerda, onde nascem, até a direita, onde se põem, na altura real em proporção.</summary>
        public static void Astros(Olhar o, Ceu c, float topo)
        {
            float ho = Horizonte(o); o.mata = Math.Max(.006f, .27f * (topo - ho) * o.meio); o.sol = Ponto(o, c.solAz, c.solAlt, ho, topo); o.lua = Ponto(o, c.luaAz, c.luaAlt, ho, topo);
        }
        /// <summary>Em que altura da tela, de -1 a 1, fica o horizonte.</summary>
        public static float Horizonte(Olhar o) { V3 vz = (o.alvo - o.olho).N; float plano = (float)Math.Sqrt(vz.x * vz.x + vz.z * vz.z); return R.Cl(-vz.y / plano / o.meio, -3, 3); }
        static V3 Ponto(Olhar o, double az, double alt, float ho, float topo)
        {
            float u = (float)(-Math.Sin(az) * Math.Cos(alt)) * .80f, s = (float)Math.Sin(alt), v = ho + (s >= 0 ? (topo - ho) * .84f * (float)Math.Pow(s, .62) : s * 1.2f); V3 vz = (o.alvo - o.olho).N, vx = V3.Cruz(vz, new V3(0, 1, 0)).N, vy = V3.Cruz(vx, vz); return (vz + vx * (u * o.meio * o.asp) + vy * (v * o.meio)).N;
        }
    }
}

// O roteiro completo, em ordem. Cada cena é uma função do tempo: recebe um Frame e diz o que aparece nele.
using System;
using System.Collections.Generic;

namespace WisThiago
{
    static partial class Scenes
    {
        public static Store Store = new Store(); public static DateTime Now = DateTime.Now;
        const double GY = World.GY; const uint INK = G.INK; const uint N = G.N;

        static Scene Noite(int n, string id, string name, double dur, Action<Frame> run, double tod = 3) { return new Scene { kind = Kind.Noite, night = n, id = id, name = name, dur = dur, run = run, tod = tod }; }
        static Scene Dia(string id, string name, double dur, Action<Frame> run, string slots = "012", int min = 0, bool rare = false, double tod = 1) { return new Scene { kind = Kind.Dia, id = id, name = name, dur = dur, run = run, slots = slots, minLegs = min, rare = rare, tod = tod }; }
        static Scene Esp(string id, string name, double dur, Action<Frame> run, double tod = 3) { return new Scene { kind = Kind.Especial, id = id, name = name, dur = dur, run = run, tod = tod }; }

        public static List<Scene> All()
        {
            return new List<Scene>
            {
                new Scene { kind = Kind.Abertura, id = "abertura", name = "Abertura", dur = 9, run = Abertura },
                Noite(1, "promessa", "A promessa", 76, Promessa, 2), Noite(2, "escada", "A escada", 70, Escada), Noite(3, "baloes", "Os balões", 69, Baloes),
                Noite(4, "pescaria", "A pescaria", 66, Pescaria), Noite(5, "estilingue", "O estilingue", 64, Estilingue), Noite(6, "foguete", "O foguete", 70, Foguete),
                Noite(7, "dente-de-leao", "O dente-de-leão", 84, DenteDeLeao), Noite(8, "sem-lua", "A noite sem Lua", 88, SemLua), Noite(9, "cachecol", "O cachecol", 84, Cachecol),
                Noite(10, "a-lua-desce", "A Lua desce", 119, ALuaDesce), Noite(11, "album", "O álbum", 80, Album),
                Dia("cafe", "Café da manhã", 38, Cafe, "0", 0, false, 0), Dia("regador", "O regador", 36, Regador, "01"), Dia("chapeu", "O chapéu fujão", 39, ChapeuFujao, "1"),
                Dia("aviaozinho", "O bilhete", 42, Aviaozinho, "012"), Dia("baleia", "A visita da baleia", 36, Baleia, "01"), Dia("ovni", "Os visitantes", 41, Ovni, "2", 0, false, 2),
                Dia("pescar", "Pescando nuvem", 41, PescarNuvem, "01"), Dia("barquinho", "O barquinho", 47, Barquinho, "2", 0, true, 2), Dia("danca", "A dança", 40, Danca, "2", 0, false, 2),
                Dia("esconde", "Esconde-esconde", 43, EscondeEsconde, "01"), Dia("rede", "A rede", 41, Rede, "012", 5), Dia("pipa", "A pipa", 41, Pipa, "01"),
                Dia("bolo", "O bolo", 40, Bolo, "1"), Dia("por-do-sol", "O pôr do sol", 38, PorDoSol, "2", 0, false, 2), Dia("retrato", "O retrato", 41, Retrato, "01"),
                Esp("natal", "Natal", 60, Natal), Esp("ano-novo", "Ano-Novo", 52, AnoNovo), Esp("namorados", "Dia dos Namorados", 58, f => Romance(f, false), 2), Esp("nosso-dia", "O dia do casal", 58, f => Romance(f, true), 2),
                Esp("niver-wis", "Aniversário da Wis", 48, f => Niver(f, true), 2), Esp("niver-thiago", "Aniversário do Thiago", 48, f => Niver(f, false), 2), Esp("sao-joao", "São João", 48, SaoJoao),
            };
        }

        // ------------------------------------------------------------------ ajudas
        static void Card(Frame f, string name, double x = -300)
        {
            f.Over(delegate(G g)
            {
                double a = M.In(f.t, 1.6, 6, .7); if (a <= 0) return; double y = -392 + (1 - M.S(f.t, 1.6, 2.6)) * 16;
                g.Txt("Noite " + CapNum, x, y, 34, 0xFFE9A8, 0x1A1440, 9, a, 1); g.Txt(name, x, y + 66, 62, 0xFFFFFF, 0x1A1440, 13, a, 2);
            });
        }
        static int CapNum;
        static Pup Both(Pup p, Action<Pup> a) { a(p); return p; }
        /// <summary>Boneco parado no lugar x, virado para dir.</summary>
        static Pup Put(Pup p, double x, int dir) { p.x = x; p.dir = dir; return p; }

        static void Abertura(Frame f)
        {
            double t = f.t; f.Cam(0, 0, -40, 1.0, 9, 0, 0, 1.0); f.moon.x = 640; f.moon.y = -300; f.moon.r = 96; f.moon.eye = World.Night(f.tod) > .5 ? Eye.Open : Eye.Closed;
            Pup w = Put(f.Wis(), -52, 1), h = Put(f.Thi(), 58, -1); w.look = .5; h.look = .5; w.Do(t, 3.4, 7.8, p => p.Wave()); h.dir = t > 3 ? 1 : -1; h.Do(t, 3.9, 8.2, p => p.Wave());
            f.Main(g => { w.Draw(g); h.Draw(g); }); f.Main(g => Pr.Hearts(g, 4, 20, t - 4.4, 5, 3, 40));
            f.Over(delegate(G g)
            {
                double a = M.In(t, 1.2, 8.6, .8); int hr = Now.Hour; string s = hr < 5 ? "Boa noite, Wis" : (hr < 12 ? "Bom dia, Wis" : (hr < 18 ? "Boa tarde, Wis" : "Boa noite, Wis")); if (f.deco == Deco.Natal && Now.Day >= 24) s = "Feliz Natal, Wis";
                g.Txt("Eu te dou a Lua", 0, -330 - (1 - M.S(t, 1.2, 2.4)) * 16, 92, 0xFFFFFF, 0x241A45, 16, a, 2); g.Txt(s, 0, -226, 38, 0xFFF0B8, 0x241A45, 10, M.In(t, 2.4, 8.6, .8), 0);
            });
        }
    }
}

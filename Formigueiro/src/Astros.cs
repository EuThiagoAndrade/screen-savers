// Onde estão o sol e a lua, calculado para a cidade e a hora, sem internet. Fórmulas do Astronomical Almanac, com erro de poucos minutos.
using System;

namespace Formigueiro
{
    sealed class Lugar
    {
        public string nome; public double lat, lon; public string fuso;
        public Lugar(string n, double la, double lo, string f) { nome = n; lat = la; lon = lo; fuso = f; }
        public static readonly Lugar[] Capitais = {
            new Lugar("Aracaju", -10.91, -37.07, "E"), new Lugar("Belém", -1.46, -48.50, "E"), new Lugar("Belo Horizonte", -19.92, -43.94, "E"), new Lugar("Boa Vista", 2.82, -60.67, "A"), new Lugar("Brasília", -15.79, -47.88, "E"), new Lugar("Campo Grande", -20.44, -54.65, "A"), new Lugar("Cuiabá", -15.60, -56.10, "A"), new Lugar("Curitiba", -25.43, -49.27, "E"), new Lugar("Florianópolis", -27.60, -48.55, "E"),
            new Lugar("Fortaleza", -3.73, -38.52, "E"), new Lugar("Goiânia", -16.68, -49.25, "E"), new Lugar("João Pessoa", -7.12, -34.86, "E"), new Lugar("Macapá", .03, -51.07, "E"), new Lugar("Maceió", -9.67, -35.74, "E"), new Lugar("Manaus", -3.12, -60.02, "A"), new Lugar("Natal", -5.79, -35.21, "E"), new Lugar("Palmas", -10.18, -48.33, "E"), new Lugar("Porto Alegre", -30.03, -51.23, "E"),
            new Lugar("Porto Velho", -8.76, -63.90, "A"), new Lugar("Recife", -8.05, -34.88, "E"), new Lugar("Rio Branco", -9.97, -67.81, "R"), new Lugar("Rio de Janeiro", -22.91, -43.17, "E"), new Lugar("Salvador", -12.97, -38.50, "E"), new Lugar("São Luís", -2.53, -44.30, "E"), new Lugar("São Paulo", -23.55, -46.63, "E"), new Lugar("Teresina", -5.09, -42.80, "E"), new Lugar("Vitória", -20.32, -40.34, "E") };
        public static Lugar Achar(string cidade, double la, double lo) { if (cidade == "coordenadas") return new Lugar("coordenadas", la, lo, ""); foreach (Lugar l in Capitais) if (l.nome == cidade) return l; return PeloFuso(TimeZoneInfo.Local); }
        public static Lugar PeloFuso(TimeZoneInfo z)
        {
            string c = z.Id == "Central Brazilian Standard Time" ? "Cuiabá" : z.Id == "SA Western Standard Time" ? "Manaus" : z.Id == "SA Pacific Standard Time" ? "Rio Branco" : z.Id == "Bahia Standard Time" ? "Salvador" : z.Id == "Tocantins Standard Time" ? "Palmas" : z.Id == "SA Eastern Standard Time" ? "Fortaleza" : z.Id == "E. South America Standard Time" ? "Brasília" : null; foreach (Lugar l in Capitais) if (l.nome == c) return l;
            return new Lugar("fuso", -15.8, Math.Max(-180, Math.Min(180, z.BaseUtcOffset.TotalHours * 15)), "");   // fora do Brasil: a longitude do fuso, com o céu do Cerrado
        }
    }

    /// <summary>Altura e azimute em radianos (azimute a partir do norte, para leste) e a fase da lua.</summary>
    struct Ceu
    {
        public double solAlt, solAz, luaAlt, luaAz, faseLua; public float iluminada;   // fase de 0 a 1: 0 nova, .5 cheia
        const double G = Math.PI / 180; static double M(double x) { x %= 360; return x < 0 ? x + 360 : x; }
        public static Ceu Em(DateTime utc, double lat, double lon)
        {
            double jd = utc.ToOADate() + 2415018.5, d = jd - 2451545.0; Ceu c = new Ceu(); double g = M(357.529 + .98560028 * d), q = M(280.459 + .98564736 * d), l = M(q + 1.915 * Math.Sin(g * G) + .020 * Math.Sin(2 * g * G)), e = 23.439 - .00000036 * d; Horizonte(l, 0, e, d, lat, lon, out c.solAlt, out c.solAz);
            // lua: termos principais da série de baixa precisão
            double T = d / 36525, ll = M(218.32 + 481267.881 * T), lm = ll + 6.29 * Math.Sin(M(135.0 + 477198.87 * T) * G) - 1.27 * Math.Sin(M(259.3 - 413335.36 * T) * G) + .66 * Math.Sin(M(235.7 + 890534.22 * T) * G) + .21 * Math.Sin(M(269.9 + 954397.74 * T) * G) - .19 * Math.Sin(M(357.5 + 35999.05 * T) * G) - .11 * Math.Sin(M(186.5 + 966404.03 * T) * G), bm = 5.13 * Math.Sin(M(93.3 + 483202.02 * T) * G) + .28 * Math.Sin(M(228.2 + 960400.89 * T) * G) - .28 * Math.Sin(M(318.3 + 6003.15 * T) * G) - .17 * Math.Sin(M(217.6 - 407332.21 * T) * G);
            Horizonte(M(lm), bm, e, d, lat, lon, out c.luaAlt, out c.luaAz); double par = .95 * G * Math.Cos(c.luaAlt); c.luaAlt -= par; c.faseLua = M(lm - l) / 360; c.iluminada = (float)((1 - Math.Cos(c.faseLua * 2 * Math.PI)) / 2); return c;
        }
        static void Horizonte(double l, double b, double e, double d, double lat, double lon, out double alt, out double az)
        {
            l *= G; b *= G; e *= G; double ra = Math.Atan2(Math.Sin(l) * Math.Cos(e) - Math.Tan(b) * Math.Sin(e), Math.Cos(l)), dec = Math.Asin(Math.Sin(b) * Math.Cos(e) + Math.Cos(b) * Math.Sin(e) * Math.Sin(l)), st = M(280.46061837 + 360.98564736629 * d + lon) * G, h = st - ra, la = lat * G; alt = Math.Asin(Math.Sin(la) * Math.Sin(dec) + Math.Cos(la) * Math.Cos(dec) * Math.Cos(h)); az = Math.Atan2(-Math.Sin(h), Math.Tan(dec) * Math.Cos(la) - Math.Sin(la) * Math.Cos(h)); if (az < 0) az += 2 * Math.PI;
        }
        /// <summary>Nascer e pôr em UTC no dia dado, com a refração do horizonte.</summary>
        public static void NascerPor(DateTime diaUtc, double lat, double lon, bool lua, out DateTime nasce, out DateTime poe)
        {
            nasce = poe = DateTime.MinValue; double lim = (lua ? .125 - .95 : -.833) * G; if (lua) lim = -.833 * G; double a = 0; for (int m = 0; m <= 1440; m++) { DateTime t = diaUtc.AddMinutes(m); Ceu c = Em(t, lat, lon); double h = (lua ? c.luaAlt : c.solAlt) - lim; if (m > 0) { if (a < 0 && h >= 0 && nasce == DateTime.MinValue) nasce = t; if (a >= 0 && h < 0 && poe == DateTime.MinValue) poe = t; } a = h; }
        }
    }
}

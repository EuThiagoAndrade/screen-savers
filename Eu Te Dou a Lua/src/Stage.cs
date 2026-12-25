// O palco: compõe as camadas do quadro. E o diretor: decide qual cena vem depois e guarda onde a história parou.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace WisThiago
{
    enum Kind { Abertura, Noite, Dia, Especial }

    sealed class Scene
    {
        public string id, name; public Kind kind; public double dur; public Action<Frame> run;
        public int night;                 // Noite: número do capítulo
        public string slots = "012";      // Dia: em que momentos pode acontecer (0 manhã, 1 tarde, 2 pôr do sol)
        public int minLegs;               // Dia: depende de alguma lembrança já existir na ilha
        public double tod = 1;            // hora do dia usada fora da sequência normal
        public bool rare;
    }

    sealed class Stage : FrameworkElement
    {
        readonly VisualCollection kids; readonly World world = new World();
        readonly DrawingVisual vBack = new DrawingVisual(), vMain = new DrawingVisual(), vOver = new DrawingVisual(); readonly ContainerVisual vIsle = new ContainerVisual();
        readonly DrawingVisual[] pre = new DrawingVisual[5]; readonly string[] preKey = new string[5]; readonly G gb = new G(), gm = new G(), go = new G(), gi = new G();
        public Stage()
        {
            kids = new VisualCollection(this); kids.Add(vBack); kids.Add(vIsle); kids.Add(vMain); kids.Add(vOver);
            for (int i = 0; i < 5; i++) { pre[i] = new DrawingVisual(); vIsle.Children.Add(pre[i]); }
            ClipToBounds = true;
        }
        protected override int VisualChildrenCount { get { return kids.Count; } }
        protected override Visual GetVisualChild(int i) { return kids[i]; }
        protected override Size MeasureOverride(Size a) { return new Size(double.IsInfinity(a.Width) ? 1920 : a.Width, double.IsInfinity(a.Height) ? 1080 : a.Height); }

        static MatrixTransform Mt(double w, double h, double k, double tx, double ty) { Matrix m = new Matrix(k, 0, 0, k, w / 2 + tx * k, h / 2 + ty * k); MatrixTransform t = new MatrixTransform(m); t.Freeze(); return t; }

        public double PixelScale = 1;    // pixels físicos por unidade WPF
        public World World { get { return world; } }

        public void Compose(Frame f, double w, double h, double wipe, int wipeDir, double wipeTod, bool bare)
        {
            double u = h / 1080, k = u * f.zoom; f.w = world; f.W = w / u; double bob = Math.Sin(f.T * .5) * 4;
            double lift = .38 * World.Night(f.tod);
            Rect full = new Rect(0, 0, w, h);
            using (gb.dc = vBack.RenderOpen())
            {
                gb.dc.PushClip(new RectangleGeometry(full)); f.g = gb;
                double zs = 1 + (f.zoom - 1) * .3; gb.dc.PushTransform(Mt(w, h, u * zs, 0, 0)); World.AmbientFor(gb, f.tod, f.dark, 0); world.Sky(gb, f, w / (u * zs), h / (u * zs)); gb.dc.Pop();
                if (!bare)
                {
                    gb.dc.PushTransform(Mt(w, h, k, -f.cx, -f.cy)); World.AmbientFor(gb, f.tod, f.dark, lift); world.DrawMoon(gb, f.moon, f.T, f.tod); foreach (Action<G> a in f.back) a(gb); gb.dc.Pop();
                }
                if (f.sea) { zs = 1 + (f.zoom - 1) * .55; gb.dc.PushTransform(Mt(w, h, u * zs, 0, 0)); world.SeaBack(gb, f, w / (u * zs)); gb.dc.Pop(); }
                gb.dc.Pop();
            }
            // ilha: até duas versões de luz sobrepostas, cada uma guardada como textura
            double tod = M.Mod(f.tod, 4); int p0 = (int)tod, p1 = (p0 + 1) % 4; double fr = tod - p0; double[] op = new double[5]; bool isle = f.isle && !bare;
            if (isle) { op[p0] = 1; if (fr > .004) op[p1] = fr; if (f.dark > .01) op[4] = f.dark; }
            for (int i = 0; i < 5; i++)
            {
                pre[i].Opacity = op[i]; if (op[i] <= 0) continue;
                string key = f.legs + "|" + f.deco + "|" + Math.Round(k0(u), 2); if (preKey[i] == key) continue; preKey[i] = key;
                using (gi.dc = pre[i].RenderOpen()) { gi.Raw = false; if (i == 4) gi.Ambient(.2, .22, .4); else World.AmbientFor(gi, i, 0, 0); world.Isle(gi, i == 4 ? 1 : i, f.legs, f.deco); }
                BitmapCache bc = new BitmapCache(k0(u)); bc.EnableClearType = false; pre[i].CacheMode = bc;
            }
            // p1 só fica por cima de p0 se vier depois na lista; quando não vier (3 -> 0), inverte os pesos
            if (isle && p1 < p0 && fr > .004) { op[p1] = 1; op[p0] = 1 - fr; pre[p1].Opacity = 1; pre[p0].Opacity = 1 - fr; }
            vIsle.Transform = Mt(w, h, k, -f.cx + f.isleX, -f.cy + bob + f.isleY); vIsle.Clip = null;

            using (gm.dc = vMain.RenderOpen())
            {
                gm.dc.PushClip(new RectangleGeometry(full)); f.g = gm; World.AmbientFor(gm, f.tod, f.dark * .8, lift);
                if (!bare)
                {
                    if (isle) { gm.dc.PushTransform(Mt(w, h, k, -f.cx + f.isleX, -f.cy + bob + f.isleY)); world.Live(gm, f); gm.dc.Pop(); }
                    gm.dc.PushTransform(Mt(w, h, k, -f.cx, -f.cy + bob)); foreach (Action<G> a in f.mid) a(gm); foreach (Action<G> a in f.main) a(gm); gm.dc.Pop();
                }
                if (f.sea) { double zs = 1 + (f.zoom - 1) * .9; gm.dc.PushTransform(Mt(w, h, u * zs, 0, 0)); world.SeaFront(gm, f, w / (u * zs)); gm.dc.Pop(); }
                if (!bare) { gm.dc.PushTransform(Mt(w, h, k, -f.cx, -f.cy + bob)); foreach (Action<G> a in f.front) a(gm); gm.dc.Pop(); }
                gm.dc.PushTransform(Mt(w, h, u, 0, 0)); world.Weather(gm, f, f.W); gm.dc.Pop();
                gm.dc.Pop();
            }
            using (go.dc = vOver.RenderOpen())
            {
                go.dc.PushClip(new RectangleGeometry(full)); f.g = go; go.Ambient(1, 1, 1); go.dc.PushTransform(Mt(w, h, u, 0, 0));
                if (!bare) foreach (Action<G> a in f.over) a(go);
                world.Wipe(go, wipe, wipeDir, f.W, wipeTod, f.T);
                if (!bare) foreach (Cap c in f.caps)
                    {
                        double a = M.In(f.t, c.t0, c.t1, .5); if (a <= .01) continue;
                        go.Txt(c.s, 0, 446 + (1 - M.S(f.t, c.t0, c.t0 + .5)) * 10, 36, 0xFFFFFF, 0x241A45, 11, a, 0, 0, Math.Min(1420, f.W * .86));
                    }
                go.dc.Pop(); go.dc.Pop();
            }
        }
        double k0(double u) { return Math.Min(2.4, Math.Max(.2, u * PixelScale * 1.3)); }
    }

    /// <summary>Preferências e ponto da história, em %APPDATA%\WisEThiago.</summary>
    sealed class Store
    {
        public static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WisEThiago");
        static string File1 { get { return Path.Combine(Dir, "historia.txt"); } }
        public int night = 1, slot, cycle; public List<string> recent = new List<string>();
        public string nWis = "", nThi = "", nNos = "", nNam = ""; public string[] notes = Default;
        public static readonly string[] Default = {
            "Com você, qualquer lugar é casa.", "Hoje eu te escolheria de novo.", "Meu plano preferido é você.",
            "Te amo daqui até a Lua. Ida e volta.", "Se eu me perder, me procura do seu lado.", "Obrigado por rir das minhas ideias.", "Guardei o último pedaço para você." };
        public static Store Load()
        {
            Store s = new Store();
            try
            {
                if (!File.Exists(File1)) return s; List<string> notes = new List<string>();
                foreach (string l in File.ReadAllLines(File1, Encoding.UTF8))
                {
                    int i = l.IndexOf('='); if (i < 0) continue; string k = l.Substring(0, i), v = l.Substring(i + 1).Trim(); int n; int.TryParse(v, out n);
                    if (k == "noite") s.night = Math.Max(1, Math.Min(11, n)); else if (k == "momento") s.slot = Math.Max(0, Math.Min(3, n)); else if (k == "volta") s.cycle = Math.Max(0, n);
                    else if (k == "recentes") s.recent = v.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    else if (k == "aniversario_wis") s.nWis = v; else if (k == "aniversario_thiago") s.nThi = v; else if (k == "nosso_dia") s.nNos = v; else if (k == "recado" && v.Length > 0) notes.Add(v);
                }
                if (notes.Count > 0) s.notes = notes.ToArray();
            }
            catch { }
            return s;
        }
        public static bool Dry;                // ensaio: não grava nada
        public void Save()
        {
            if (Dry) return;
            try
            {
                Directory.CreateDirectory(Dir); List<string> l = new List<string> { "noite=" + night, "momento=" + slot, "volta=" + cycle, "recentes=" + string.Join(",", recent), "aniversario_wis=" + nWis, "aniversario_thiago=" + nThi, "nosso_dia=" + nNos };
                foreach (string n in notes) l.Add("recado=" + n); string tmp = File1 + ".tmp"; File.WriteAllLines(tmp, l, Encoding.UTF8); File.Copy(tmp, File1, true); File.Delete(tmp);
            }
            catch { }
        }
        /// <summary>"dd/mm" ou "dd/mm/aaaa". Devolve false se não der para entender.</summary>
        public static bool ParseDate(string s, out int d, out int m, out int y)
        {
            d = m = y = 0; if (string.IsNullOrEmpty(s)) return false; string[] p = s.Trim().Split('/', '-', '.'); if (p.Length < 2) return false;
            if (!int.TryParse(p[0], out d) || !int.TryParse(p[1], out m)) return false; if (p.Length > 2) int.TryParse(p[2], out y);
            return m >= 1 && m <= 12 && d >= 1 && d <= DateTime.DaysInMonth(2024, m);
        }
        public static bool Is(string s, DateTime t) { int d, m, y; return ParseDate(s, out d, out m, out y) && d == t.Day && m == t.Month; }
        public static int Years(string s, DateTime t) { int d, m, y; if (!ParseDate(s, out d, out m, out y) || y < 1900) return 0; return Math.Max(0, t.Year - y); }
    }

    sealed class Director
    {
        public readonly List<Scene> all = Scenes.All(); public Store st; public Scene cur; public double t; public Func<DateTime> now = delegate { return DateTime.Now; };
        public string only;                    // toca só esta cena (menu "Assistir")
        public bool preview;                   // miniatura do Windows: não mexe na história salva
        double tod = 1, lastTod = 1, T; int count, sinceSpecial = 99, seed; bool story; Random rnd = new Random();
        public Deco deco;
        public const double COVER = 1.15, HOLD = .55, OPEN = 1.25;

        public Director(Store s) { st = s; T = rnd.Next(1000); deco = DecoFor(now()); }
        public Scene Find(string id) { return all.FirstOrDefault(s => s.id == id); }

        public static DateTime Easter(int y) { int a = y % 19, b = y / 100, c = y % 100, d = b / 4, e = b % 4, f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - d - g + 15) % 30, i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7, m = (a + 11 * h + 22 * l) / 451, mo = (h + l - 7 * m + 114) / 31, da = (h + l - 7 * m + 114) % 31 + 1; return new DateTime(y, mo, da); }
        public Deco DecoFor(DateTime d)
        {
            if (Store.Is(st.nNos, d) || (d.Month == 6 && d.Day == 12) || (d.Month == 2 && d.Day == 14)) return Deco.Amor;
            if (Store.Is(st.nWis, d) || Store.Is(st.nThi, d)) return Deco.Niver;
            if (d.Month == 12 && d.Day <= 25) return Deco.Natal; if (d.Month == 12 || (d.Month == 1 && d.Day <= 1)) return Deco.AnoNovo; if (d.Month == 1 && d.Day <= 6) return Deco.Natal;
            if (d.Month == 6 && d.Day >= 13) return Deco.SaoJoao; if (d.Month == 10 && d.Day >= 25) return Deco.Halloween;
            double e = (d.Date - Easter(d.Year)).TotalDays; if (e >= -50 && e <= -47) return Deco.Carnaval; if (e >= -7 && e <= 1) return Deco.Pascoa; return Deco.None;
        }
        public string SpecialFor(DateTime d)
        {
            if (Store.Is(st.nNos, d)) return "nosso-dia"; if (Store.Is(st.nWis, d)) return "niver-wis"; if (Store.Is(st.nThi, d)) return "niver-thiago";
            if (d.Month == 12 && (d.Day == 24 || d.Day == 25)) return "natal"; if ((d.Month == 12 && d.Day == 31) || (d.Month == 1 && d.Day == 1)) return "ano-novo";
            if ((d.Month == 6 && d.Day == 12) || (d.Month == 2 && d.Day == 14)) return "namorados"; if (d.Month == 6 && (d.Day == 23 || d.Day == 24)) return "sao-joao"; return null;
        }

        void Pick()
        {
            // terminou uma cena da história? então avança o ponto salvo
            if (cur != null && story && !preview)
            {
                if (cur.kind == Kind.Dia) st.slot++;
                else if (cur.kind == Kind.Noite) { st.slot = 0; st.night++; if (st.night > 11) { st.night = 1; st.cycle++; } }
                st.Save();
            }
            lastTod = tod; t = 0; seed = rnd.Next(1, 100000); story = false; deco = DecoFor(now()); sinceSpecial++;
            if (only != null) { cur = Find(only); tod = cur.tod; return; }
            if (count++ == 0) { cur = Find("abertura"); tod = HourTod(now().Hour); return; }
            string sp = SpecialFor(now()); if (sp != null && sinceSpecial > 5) { sinceSpecial = 0; cur = Find(sp); tod = cur.tod; return; }
            story = true;
            if (st.night == 1 || st.slot >= 3 || st.night == 11) { cur = all.First(s => s.kind == Kind.Noite && s.night == st.night); tod = cur.tod; return; }
            List<Scene> c = all.Where(s => s.kind == Kind.Dia && s.slots.Contains(st.slot.ToString()) && s.minLegs <= st.night - 1 && !st.recent.Contains(s.id)).ToList();
            c = c.Where(s => !s.rare || rnd.NextDouble() < .6).ToList(); if (c.Count == 0) { st.recent.Clear(); c = all.Where(s => s.kind == Kind.Dia && s.slots.Contains(st.slot.ToString()) && s.minLegs <= st.night - 1).ToList(); }
            cur = c[rnd.Next(c.Count)]; st.recent.Add(cur.id); while (st.recent.Count > 9) st.recent.RemoveAt(0); tod = st.slot;
        }
        public static double HourTod(int h) { return h < 5 ? 3 : (h < 10 ? 0 : (h < 17 ? 1 : (h < 19 ? 2 : 3))); }

        public void Skip() { t = cur == null ? 0 : cur.dur; }
        public void Tick(double dt) { T += dt; if (cur == null) Pick(); t += dt; if (t >= cur.dur) Pick(); }

        public Frame Build(out double wipe, out int dir, out double wtod)
        {
            Frame f = MakeFrame(cur, t, T, tod, seed);
            wipe = 0; dir = 1; wtod = f.tod;
            if (t > cur.dur - COVER) wipe = M.P(t, cur.dur - COVER, cur.dur);
            else if (t < HOLD + OPEN && count > 1) { wipe = 1 - M.P(t, HOLD, HOLD + OPEN); dir = -1; wtod = M.L(lastTod, Math.Abs(f.tod - lastTod) > 2 ? f.tod : f.tod, M.S(t, 0, HOLD)); }
            else if (count <= 1 && t < 1.2) { double a = 1 - M.S(t, 0, 1.2); f.over.Insert(0, delegate(G g) { g.Rect(-3000, -600, 6000, 1200, 0x05061A, G.N, 0, 0, a); }); }
            return f;
        }
        public Frame MakeFrame(Scene s, double t, double T, double tod, int seed)
        {
            Frame f = new Frame { t = t, T = T, W = 1920, tod = tod, seed = seed, night = st.night, cycle = st.cycle, deco = deco };
            if (s.kind == Kind.Dia) f.tod = tod + .22 * t / s.dur;
            f.legs = s.kind == Kind.Noite ? s.night - 1 : Math.Max(st.night - 1, only != null ? 9 : 0); if (only != null && s.kind != Kind.Noite) f.legs = Math.Max(f.legs, s.minLegs);
            if (s.kind == Kind.Noite && s.night > 10) f.legs = 10;
            double prog = (f.legs + (s.kind == Kind.Dia && only == null ? st.slot / 4.0 : (s.kind == Kind.Noite ? .8 : 0))) / 10.0; f.snail = M.Cl(prog);
            f.moon.scarf = f.legs >= 9 ? 1 : 0; Pup.Xmas = deco == Deco.Natal; Scenes.Store = st; Scenes.Now = now();
            s.run(f); return f;
        }
    }
}

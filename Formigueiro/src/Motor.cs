// Uma sessão da colônia: faz o tempo andar em passos fixos, para no limite e decide quando gravar. Não conhece janela nem placa de vídeo.
using System;
using System.IO;
using System.Threading;

namespace Formigueiro
{
    sealed class Motor
    {
        public const double Passo = .1, MaximoPorQuadro = .25; const int EntreGravacoes = 5 * 60 * Colonia.PassosPorSegundo;
        public Colonia c; public Historia h; public Func<DateTime> relogio; public string aviso; public bool pausado, noLimite; public double limite; int desdeGravacao; double acumulado; bool abrindo;
        public int ritmo = 1; public bool semAranha;
        /// <summary>Só a primeira instância em tela cheia grava. As outras, a prévia, as configurações e o Visitar apenas leem.</summary>
        public bool escreve;
        /// <summary>Quanto falta para o próximo passo, de 0 a 1. Serve para o desenho deslizar entre dois passos.</summary>
        public float Fracao { get { return (float)Math.Min(1, acumulado / Passo); } }

        public static Colonia NovaColonia(string nome, DateTime agora) { return new Colonia(BitConverter.ToInt64(Guid.NewGuid().ToByteArray(), 0) & 0x7FFFFFFFFFFF, Cofre.ProximoNumero(), nome, agora); }
        /// <summary>Abre a colônia salva, ou funda uma. Se a anterior já terminou e a retrospectiva foi vista, pousa outra rainha.</summary>
        public static Motor Abrir(Preferencias p, Func<DateTime> relogio, bool podeGravar)
        {
            Motor m = new Motor { relogio = relogio, ritmo = p.ritmo, semAranha = p.aranha == OpAranha.Sem, limite = p.limiteHoras * 3600.0 }; m.escreve = podeGravar && Cofre.Tomar(); Colonia c = null; try { c = Cofre.Abrir(m.escreve, out m.aviso); } catch (VersaoNova e) { m.escreve = false; m.aviso = e.Message + " Atualize o programa para continuar a história."; }
            if (c != null && c.encerrada && c.retrospectiva && m.escreve) { Cofre.Registrar(c, relogio(), "a rainha morreu"); c = null; }
            bool nova = c == null; if (nova) c = NovaColonia(p.nome, relogio()); m.c = c; if (p.nome != "") c.nome = p.nome; if (m.escreve) { try { m.h = nova ? null : Historia.Ler(c.numero); if (m.h == null || m.h.semente != c.semente) m.h = Historia.Nova(c); if (nova) Cofre.Gravar(Cofre.Empacotar(c)); } catch (Exception e) { Cofre.Anotar(e); } } else m.h = nova ? null : Historia.Ler(c.numero); m.Ligar(); return m;
        }
        void Ligar() { abrindo = c.abertura >= 0; c.aoFecharDia = delegate(Colonia x, DateTime q) { if (h != null && escreve) try { h.Anotar(x, q); } catch (Exception e) { Cofre.Anotar(e); } desdeGravacao = EntreGravacoes; }; c.aoMarcar = delegate(Colonia x) { desdeGravacao = Math.Max(desdeGravacao, EntreGravacoes - 50); }; }

        /// <summary>Avança conforme o tempo que passou na tela. Um atraso grande, como o da suspensão do PC, conta no máximo 250 ms.</summary>
        public int Avancar(double dt)
        {
            if (pausado || noLimite || !escreve) return 0; if (dt < 0) dt = 0; if (dt > MaximoPorQuadro) dt = MaximoPorQuadro; sessao += dt; if (limite > 0 && sessao >= limite) { noLimite = true; acumulado = 0; GravarJa(); return 0; }
            acumulado += dt; int n = 0; while (acumulado >= Passo - 1e-9) { acumulado -= Passo; if (acumulado < 0) acumulado = 0; UmPasso(); n++; } return n;
        }
        public double sessao;
        public void UmPasso()
        {
            c.Passo(relogio(), ritmo, semAranha); if (abrindo && c.abertura < 0) { abrindo = false; if (h != null && escreve) try { h.Anotar(c, relogio()); } catch (Exception e) { Cofre.Anotar(e); } desdeGravacao = EntreGravacoes; } if (++desdeGravacao >= EntreGravacoes) { desdeGravacao = 0; GravarDepois(); }
        }

        // ---- gravação: os bytes saem na hora, entre dois passos; comprimir e escrever fica para outra linha de execução
        readonly object fila = new object(); byte[] espera; bool gravando; readonly ManualResetEvent livre = new ManualResetEvent(true);
        public Exception falha;
        public void GravarDepois()
        {
            if (!escreve) return; byte[] cru = Cru(c); lock (fila) { espera = cru; if (gravando) return; gravando = true; livre.Reset(); } ThreadPool.QueueUserWorkItem(delegate { while (true) { byte[] v; lock (fila) { v = espera; espera = null; if (v == null) { gravando = false; livre.Set(); return; } } try { Cofre.Gravar(Cofre.Fechar(v)); falha = null; } catch (Exception e) { falha = e; Cofre.Anotar(e); } } });
        }
        /// <summary>Grava e só volta quando estiver no disco.</summary>
        public void GravarJa() { if (!escreve) return; desdeGravacao = 0; GravarDepois(); livre.WaitOne(20000); }
        public static byte[] Cru(Colonia c) { MemoryStream m = new MemoryStream(1 << 20); Fita f = new Fita(m, false) { versao = Colonia.Versao }; c.Passar(f); f.Fechar(); return m.ToArray(); }
        public void Encerrar() { GravarJa(); if (escreve) Cofre.Soltar(); escreve = false; }

        /// <summary>Guarda a colônia atual no Livro e deixa outra pronta para a próxima sessão. Preferências ficam como estão.</summary>
        public static bool Recomecar(Preferencias p, DateTime agora)
        {
            if (!Cofre.Tomar()) return false; try { string av; Colonia c = Cofre.Abrir(true, out av); if (c != null) Cofre.Registrar(c, agora, c.encerrada ? "a rainha morreu" : "recomeçada"); Colonia n = NovaColonia(p.nome, agora); Historia.Nova(n); Cofre.Gravar(Cofre.Empacotar(n)); foreach (string a in new[] { "colonia.ant", "colonia-dia1.dat", "colonia-dia2.dat", "colonia-dia3.dat" }) if (File.Exists(Cofre.Arq(a))) File.Delete(Cofre.Arq(a)); return true; } finally { Cofre.Soltar(); }
        }
    }
}

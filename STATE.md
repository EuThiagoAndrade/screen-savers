# Onde estamos

Atualizado em 02/01/2027. O histórico detalhado dos testes está na versão anterior deste arquivo: `git show b304893:STATE.md`.

## Situação

- **Eu Te Dou a Lua:** pronto.
- **Formigueiro:** pronto e publicado na `main` em 02/01/2027, pelo PR nº 1, com aprovação do responsável.
- **Governança:** níveis de risco, travas e verificação automática valendo na `main`. No GitHub, a `main` só bloqueia exclusão e reescrita do histórico.

## O que foi verificado no Formigueiro

- **Tela cheia, em casa, com o responsável:** instalação, abertura automática, fundação, closes, **Espelhar** e **Continuar a terra** em dois monitores. Exibições de até cerca de 10 minutos.
- **60 minutos numa janela pequena, em casa, em 01/01:** 60 quadros por segundo, 22 atrasados em 211373, memória média de 146 MB e maior de 239, sem crescer.
- **Três rodadas de revisão pelo Codex:** todos os achados respondidos. As correções da terceira só passaram pelos testes.
- **Último código (`4a1a29d`):** passou `scripts/verificar.ps1` e `tela`, em casa, e a verificação do GitHub.

Uma hora em tela cheia nunca foi testada.

## O que se sabe e não está resolvido

- **Queda em 29/12, no trabalho:** erro `c0000005`, aparentemente ao fechar. Sem causa provada. O fechamento foi corrigido depois, e em casa a queda nunca se repetiu. Só um teste no trabalho, com a liberação da TI, dirá se resolveu.
- **Programa de segurança do trabalho:** bloqueou o `rundll32` que o instalador antigo chamava e registrou o `Formigueiro.scr`. Até a TI liberar, não gerar, abrir nem instalar `.scr` lá, o que inclui `scripts/verificar.ps1` e o **Instalar** do botão direito. A verificação roda no GitHub.
- **Sobras visuais:** na curva da fundação, a rainha fica coberta por cerca de 1 segundo; no ninho cheio, algumas formigas em repouso ficam em parte na terra; riscos verticais muito leves no meio do solo.
- **Monitor ligado no meio da sessão:** testado só com uma janela simulando a chegada.

## Próximos passos

1. **No computador do trabalho:** `git switch main` e `git pull` antes de continuar.
2. **Apagar a branch `formigueiro`** no GitHub. Antes é preciso retirar a regra que a protege. Depende do responsável.

## Melhorias futuras

- **Menos alarmes falsos de antivírus,** só por caminhos legítimos, como assinatura digital e envio do arquivo para análise do fabricante.
- **Picos de memória:** 468 MB em 2 horas, contra a meta de 400, com 22 segundos acima. O responsável aceitou. Vêm de lixo do .NET na troca de cena; não há vazamento. Depois de uma correção, repetir o teste de 2 horas.
- **Computador mais simples,** com 8 GB ou vídeo integrado: o mínimo do `LEIA-ME.md` é estimativa.

## Teste de memória

Não abre janela. Rode um por vez, sem programas pesados. No PowerShell, a partir da raiz:

```powershell
powershell -ExecutionPolicy Bypass -File Formigueiro\testes\build-testes.ps1
$pasta = Join-Path $env:TEMP ('formigueiro-' + (Get-Date -Format HHmmss)); Copy-Item Formigueiro\testes\bin\apoio\colonia-de-teste $pasta -Recurse
$sim = Get-ChildItem Formigueiro\testes\bin\Simulador-*.exe | Sort-Object LastWriteTime | Select-Object -Last 1
& $sim.FullName picos $pasta 7200 5
```

7200 é a duração em segundos; 5, o sorteio da câmera. A colônia de teste fica fora do Git; sem ela, o simulador começa uma nova, e o teste vale menos.

| | Trabalho (GTX 1660 SUPER) | Casa (RTX 3060) |
| --- | --- | --- |
| Duração | 2 horas | 32 minutos, interrompido |
| Uso médio | 255 MB | 183 MB |
| Maior uso | 468 MB | 434 MB |
| Acima de 400 MB | 22 s | não registrado |

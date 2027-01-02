# Onde estamos

Atualizado em 02/01/2027.

## Situação

- **Eu Te Dou a Lua:** pronto.
- **Formigueiro:** programa completo, na branch `formigueiro`. O responsável reviu as cenas em 02/01 e considera pronto para produção. Falta ele aprovar o merge. A `main` ainda não tem o Formigueiro.
- **Governança:** níveis de risco, travas e verificação automática prontos na branch `formigueiro` desde 28/12. No GitHub, a `main` só bloqueia exclusão e reescrita do histórico, para todos. PR, aprovação e análise deixaram de ser obrigatórios, por decisão do responsável.

## Segunda revisão em tela cheia, em 02/01, em casa

Ele recomeçou a colônia, assistiu à versão `dc60a7f` e achou bem melhor. **Espelhar** funcionou nos dois monitores. Pediu três coisas, feitas no mesmo dia e medidas sem janela:

- **Buraco que se fechava na fundação:** era de propósito, como na natureza. Agora a boca fica aberta, e o desabamento também não a fecha mais. Só aparece em colônia nova.
- **Perna nas costas da rainha:** com o apoio no teto ou embaixo do corpo, o joelho dobrava sobre as costas. Valia para todas as formigas. Agora cada perna abre para o seu lado. Nos closes da rainha em seis situações, de até 98% das olhadas para 0; em outras cenas, 3 em cerca de 6 mil.
- **Outros monitores, opção nova "Continuar a terra":** uma paisagem parada, sem ninho, refeita a cada 10 minutos com a luz da hora (`src/Extensao.cs`). Não atrasou quadros; o uso de memória logo após a foto foi de 305 MB, contra 194 sem ela. As preferências antigas de quem espelhava continuam valendo.

Passaram a verificação completa, `tela`, `camera` e `configurar`. **A opção nova só foi vista em janelas pequenas, não em dois monitores em tela cheia.**

## Primeira revisão em tela cheia, em 02/01, em casa

Instalado com `Instalar.cmd` (código `0ea883e`), ligou sozinho depois de 1 minuto. Três exibições, a maior de 9 minutos: nenhuma queda, memória média de 189 MB e maior uso de 263. `powercfg /requests` mostrou o pedido de tela ligada só enquanto o protetor estava aberto. Win+L sem problema relatado.

Ele fez seis observações. Corrigido e medido sem janela, com a versão anterior ao lado, em sete colônias e na fundação:

- **Folhas atravessando a terra** na entrada, no túnel e na trilha: agora a folha se inclina para caber. Na colônia de 60 dias, na entrada, de 15,5% para 0; no pior caso das quatro colônias medidas, 0,9%.
- **Rainha sumindo na curva do túnel:** curva mais larga, corpo no meio do vão e mais claro. No trecho da curva, coberta pela terra em 92 olhadas antes e 12 agora. Só muda em colônias novas; as salvas guardam o próprio mapa.
- **Piscadas sobre o fungo:** a rainha girava aos saltos. Agora gira com inércia, e as piscadas dessa cena acabaram. O mesmo valia para as operárias, que também davam um passo sim, outro não.
- **Boca do ninho:** achado na conferência. Quem saía caía até o fundo do buraco num passo só. Agora sobe pela parede, e quem passa perto dá a volta.
- **Segundo monitor:** ficar apagado é o padrão do programa; **Espelhar** está na janela de configuração.
- **Rejeito da escavação:** as operárias levam a terra para fora. A rainha, na fundação, não sobe com ela: a cena resume horas em cerca de um minuto. Mudar isso é decisão dele.

O medidor novo é o comando `folhas`.

## Pente fino das cenas, em 01/01, em casa

O responsável apontou piscadas de câmera, formigas girando e formigas aparecendo pela metade ou fora do buraco. Corrigido e medido sem janela, com a versão anterior ao lado:

- **Giro e tremor:** a formiga corria em volta de um ponto que não alcançava. Agora para ou contorna. No ninho de 1100 dias, as que giravam caíram de 4,0% para 0,2%, e as que tremiam, de 8,6% para 0,6%.
- **Piscadas:** a luz mudava de uma vez quando um bloco de terra saía da tela; a terra trocava de detalhe sem transição; folhas e crias trocavam de lugar no jardim. Nesse ninho, de 57 para 10.
- **Fundação:** a rainha cava da beirada, entra quando cabe e segue o túnel como um trem, sem travar na curva.
- **Sobra:** ao entrar no poço, o abdômen da rainha some atrás da beirada por uns 2 segundos. No ninho cheio, 2,4% das formigas vistas, quase todas em repouso, ainda ficam em parte na terra (eram 4,8%).

Depois disso, o responsável assistiu a 8 minutos numa janela pequena e fez três observações:

- **A rainha sumia atrás do fungo que crescia.** Agora ela fica por cima dele, e o fungo cresce em passos menores.
- **Quem descia do caule com folha afundava no chão.** Agora faz a curva e sai andando. Cabeças dentro da terra no pé da planta: de 130 para 0.
- **Formigas paradas nos túneis:** estão em repouso, não travadas nem mortas. Perto de metade da colônia adulta repousa a cada momento. Em 10 minutos simulados em dois ninhos, nenhuma travou.

Nessa exibição, o ninho cheio teve 35 quadros atrasados em 5 minutos. A causa mais provável, medida depois: o protetor rodava com prioridade abaixo do normal e perdia a vez quando outro programa usava o processador em rajadas (havia um gerando vídeo). Agora o desenho tem prioridade, e só as tarefas de fundo cedem a vez. Na mesma execução, alternando as duas formas, os atrasos caíram de 65 para 4.

No mesmo dia, ele aprovou a rainha sobre o fungo e a descida do caule.

Os medidores são os comandos `defeitos`, `pe`, `paradas` e `engasgos` do simulador. Passaram a verificação completa, `tela` e `camera`.

## Teste de 60 minutos, em 01/01, em casa

Programa de verdade (`0ea883e`), no ninho de 1100 dias, numa janela de 720x405 atrás das outras, com o computador em uso. Não é tela cheia.

- **Fluidez:** 60 quadros por segundo em todas as medidas. De 211373 quadros, 22 atrasaram; o pior levou 182 ms. Não foi registrado em que momento, então não se sabe se foi na troca de cena.
- **Memória:** média de 146 MB e maior uso de 239, medidos a cada 10 segundos, sem crescer ao longo da hora. Picos mais curtos que isso podem ter escapado.
- **Fechar e reabrir:** fechou sem erro nas duas vezes. A colônia continuou do passo exato em que parou, sem arquivo estragado nem erro anotado. No minuto depois de reabrir, nenhum quadro atrasou.

## Instaladores e programas de segurança, em 29/12

No computador do trabalho, o programa de segurança encerrou o `rundll32` que o `Instalar.cmd` chamava e avisou a TI. Os dois instaladores deixaram de chamar esse comando: agora só copiam e abrem a pasta da cópia. É mudança de nível 2 e vai no PR do Formigueiro.

- O **Instalar** do botão direito usa o mesmo comando, chamado pelo próprio Windows. No trabalho, não instalar nem repetir o comando sem a liberação da TI.
- O programa de segurança também anotou o próprio `Formigueiro.scr`, às 13:47 e às 13:53, sempre no fechamento. O arquivo sumiu da pasta do projeto por volta das 13:54, sem registro de quem o removeu. Até a TI responder, não gerar nem abrir `.scr` no trabalho, o que inclui `scripts/verificar.ps1`: a verificação roda no GitHub.
- A instalação completa foi testada em casa em 02/01, sem aviso do antivírus relatado.

## Teste em tela cheia, em 29/12, no trabalho

Aberto com dois cliques, sem instalar: 3 minutos e depois 6. Memória média de 222 MB nas duas vezes, maior 332.

- **O programa caiu às 13:47,** com o erro `c0000005`, cerca de 6 segundos depois de gravar a colônia. Parece ter sido no fechamento. Não se sabe se a causa é o programa ou a interferência do programa de segurança. Na segunda vez não houve registro de queda.
- **Em 01/01, em casa, a queda não se repetiu:** 33 fechamentos com a versão antiga, um deles depois de 200 segundos, com a janela fora da área visível e sem foco. A causa continua sem prova.
- **O fechamento foi corrigido no mesmo dia.** O programa saía sem encerrar as tarefas de fundo nem liberar a placa de vídeo. Agora grava a colônia, libera tudo e só então sai. Passou em 17 fechamentos, um deles depois de 200 segundos e 8 com a imagem repetida em duas janelas. Só um teste no trabalho, com a liberação da TI, dirá se resolve a queda de lá.

## Próximos passos, em ordem

Em 01/01 o responsável inverteu a ordem: primeiro a revisão, depois o teste longo, que assim já roda com o que a revisão corrigir.

1. **Revisão do PR nº 1 por outra IA: feita em 01/01, pelo Codex (GPT-6).** Quatro achados, todos aceitos e corrigidos: diário íntegro que podia ser apagado, arquivo bloqueado tratado como estragado, trava solta antes da última gravação e falha do atalho sem aviso. **Conferência das correções: feita no mesmo dia.** Mais três achados, sobre o diário, todos aceitos e corrigidos: escavações perdidas quando a escrita falhava, sessão inteira sem registro quando só o diário estava preso, e um teste fraco. **Terceira rodada: feita em 02/01,** sobre tudo o que veio depois. Três achados, aceitos e corrigidos: diário que não era criado de novo na mesma sessão, monitor ligado no meio da sessão (também em **Espelhar**) e uma divisão por zero no simulador. Essas três correções só passaram pelos testes, sem nova revisão.
2. **Rever em tela cheia, com o responsável: feito em 02/01.** Falta só ver a opção "Continuar a terra" nos dois monitores.
3. **Merge na `main`,** com a verificação passando no GitHub e a aprovação do responsável. As regras novas entram nesse mesmo PR. Depois, apagar a branch `formigueiro` exige retirar no GitHub a regra que a protege.
4. **No computador do trabalho:** `git pull` antes de continuar. As travas do Git já estão ligadas nos dois.

## Melhoria futura

- **Reduzir os picos de memória.** O teste de 2 horas de 28/12 chegou a 468 MB, contra a meta de 400 MB, com 22 segundos acima dela em 7200. O responsável aceitou o resultado: os picos são raros e curtos, e não impedem a publicação. Depois de uma correção, repetir o teste de 2 horas.
- **Testar em computador mais simples,** com 8 GB de memória ou vídeo integrado. O mínimo recomendado no `LEIA-ME.md` é estimativa.

## Teste de memória

Não abre janela. Rode um teste por vez, sem programas pesados: medições simultâneas distorcem o resultado. No PowerShell, a partir da raiz do repositório:

```powershell
powershell -ExecutionPolicy Bypass -File Formigueiro\testes\build-testes.ps1
$pasta = Join-Path $env:TEMP ('formigueiro-' + (Get-Date -Format HHmmss)); Copy-Item Formigueiro\testes\bin\apoio\colonia-de-teste $pasta -Recurse
$sim = Get-ChildItem Formigueiro\testes\bin\Simulador-*.exe | Sort-Object LastWriteTime | Select-Object -Last 1
& $sim.FullName picos $pasta 7200 5
```

O número 7200 é a duração em segundos; o 5 é o sorteio da câmera, que se repete igual. O programa mede a cada segundo, mostra uma linha a cada 5 e, no fim, diz se ficou dentro dos 400 MB.

A colônia de teste fica em `Formigueiro/testes/bin/apoio`, fora do Git: só existe em quem copiou a pasta inteira. Sem ela, o simulador começa uma colônia nova, e o teste vale menos.

## Resultados por computador

O responsável desenvolve em dois computadores. Anote sempre em qual deles o teste rodou.

| | Trabalho | Casa |
|---|---|---|
| Placa de vídeo | GTX 1660 SUPER | RTX 3060 |
| Duração | 2 horas, completo | 32 minutos, interrompido |
| Uso médio | 255 MB | 183 MB |
| Maior uso | 468 MB | 434 MB |
| Tempo acima de 400 MB | 22 s | não registrado |

No trabalho: i7-12700, 16 GB de memória, só 2,7 GB livres antes do teste. Nessa situação o Windows pode recolher memória do programa e baixar o uso medido. A memória reservada chegou a 1114 MB. De 215909 quadros, 906 passaram de 33 ms; o pior levou 166 ms.

## O que já se sabe da memória

- Não há vazamento: em 2 horas, o uso em repouso ficou perto de 305 MB do início ao fim (versão anterior à correção).
- Os picos, de até 830 MB, vinham de lixo do .NET ao esculpir o terreno na troca de cena. O commit `fa32ff8` reduziu os picos, mas não acabou com eles.
- Medições a cada 10 minutos escondem os picos.
- No teste de 28/12, os picos continuam depois do `fa32ff8`. O registro mostra quatro momentos acima da meta. Em três (375, 715 e 6825 s), o .NET ocupava de 152 a 258 MB, contra cerca de 30 a 40 MB logo antes; no outro (5390 s), só 75 MB. Todos passaram em segundos. A causa ainda não foi investigada.
- Em 29/12, no trabalho, 8 minutos com a versão corrigida: média de 305 MB, maior 426, 4 s acima da meta. A terra guardada na memória custa cerca de 9 MB, medidos contra a versão anterior nas mesmas condições.
- Também em 29/12, no trabalho, 60 minutos sem janela e com o computador travado (Win+L): média de 326 MB, maior 449, 14 s acima da meta, sem crescer ao longo da hora. De 107909 quadros, só 1 passou de 33 ms (51 ms). Não substitui o teste em tela cheia.
- Os números dependem da placa de vídeo. Os dois primeiros itens são de uma RTX 3060.

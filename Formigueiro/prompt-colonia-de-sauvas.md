# Formigueiro: plano de implementação

Versão 3, de 26/12/2026. Quem implementa é o Claude, neste repositório, na pasta `Formigueiro`.
O briefing está em `colonia-de-sauvas.md` e define comportamento, números, visual e critérios de aceitação. Leia-o inteiro antes de escrever código. Este arquivo define como trabalhar.

## Como a entrega acontece

São dois momentos, com **uma única parada** entre eles:

1. **Prova de realismo.** Uma cena curta, em movimento, para o Thiago aprovar.
2. **Implementação em one shot.** Aprovada a prova, tudo o que falta é construído até o fim, sem parar para perguntar.

O motivo: realismo é o maior risco do projeto. Se a formiga parecer cartoon, economia, estado salvo e instalador não salvam o resultado.

## Prioridade em caso de conflito

1. As regras invioláveis do briefing (seção 2).
2. O resto do briefing.
3. O padrão do repositório, para pastas, nomes, build, instalação e documentação.

Fora da parada combinada, escolha a opção mais simples que respeite essa ordem e registre a escolha no relatório final.

## O que já se sabe deste ambiente

Verificado em 26/12/2026. Não precisa investigar de novo.

| Assunto | Situação |
|---|---|
| Compilador | `csc.exe` do .NET Framework 4.8, que aceita só C# 5. Não há SDK do .NET, e não é preciso instalar |
| Direct3D 11 e compilador de shaders | Funcionam a partir desse `csc.exe`, com placa de vídeo e também pelo processador (WARP) |
| Padrão do repositório | `src\*.cs`, `build.ps1`, `Instalar.cmd`, `LEIA-ME.md`, `app.manifest`, imagens embutidas como recurso |
| Antivírus (McAfee) | Mantém o `.scr` aberto para leitura. Compile em arquivo temporário e copie, como já faz o `build.ps1` existente. **Em 26/12/2026 ele pôs em quarentena o primeiro executável da prova, duas vezes, ao ser aberto** (detecção `ti!…`, suspeita genérica, sem vírus conhecido). Não contorne nem desligue a proteção: combine com o Thiago. Como o programa é para qualquer pessoa, isso precisa estar resolvido antes da entrega. **No mesmo dia, o `Prova.exe` com nome, descrição, versão, ícone e manifesto, compilado na pasta do projeto, abriu dezenas de vezes sem bloqueio.** Dê a mesma identidade ao `.scr` e teste de novo |
| Monitores | 1920 × 1080 a 143 Hz, principal, e 1080 × 1920 em pé |
| Energia | O monitor nunca apaga e o PC nunca suspende sozinho. Não há bateria |
| Fuso | Cuiabá (UTC−4) |
| Screensaver ativo | "Eu Te Dou a Lua", presente do Thiago para a esposa. **Não troque a configuração do Windows**; quem escolhe é ele |

O que este PC **não permite testar**: vídeo integrado (só a RTX 3060 aparece no Windows), bateria, tela OLED e Windows 10. Declare isso no relatório.

## Arquitetura

| Parte | Responsabilidade | Restrição |
|---|---|---|
| Núcleo | Economia, grade, plano, agentes, eventos, estado | Sem Windows, sem desenho, sem ler o relógio direto |
| Desenho | Transforma o estado em imagem; modelos, luz e shaders | Nunca altera o estado |
| Câmera | Escolhe assunto e enquadramento | Só lê o estado; sorteio próprio, separado do da colônia |
| Programa | `/s`, `/p`, `/c`, Visitar, energia, monitores | Só ele fala com o Windows |
| Simulador | Linha de comando sem tela, com folha de imagens e medição | Usa o mesmo núcleo e o mesmo desenho |
| Testes | Automatizados | Rodam sem tela |

- O núcleo recebe data, hora, semente e configuração de fora.
- Economia e agentes são camadas separadas. A economia decide quanto; os agentes mostram e cavam. A capacidade do jardim só cresce quando a câmara termina de ser cavada na grade.
- **A câmera nunca influencia a colônia.** Mudar o enquadramento não pode mudar a história.
- Use gerador de sorteio próprio, com estado que possa ser salvo. `System.Random` não serve.
- Sem biblioteca externa. As chamadas ao Direct3D são declaradas no próprio código.

### Pastas

```
Formigueiro\
  colonia-de-sauvas.md            briefing
  prompt-colonia-de-sauvas.md     este plano
  LEIA-ME.md  build.ps1  Instalar.cmd  Visitar.cmd
  assets\                         imagens de referência, intocadas
  src\                            código, shaders, texturas preparadas, ícone, manifesto
  testes\                         testes e simulador
```

## Etapa 0: prova de realismo

### O que construir

- O modelo 3D da **cortadeira**, com a anatomia da seção 5 do briefing. As outras castas nascem dele, mudando proporções. Referência de forma, material e luz: `assets\Soldado.jpeg`.
- O andar: passo em trípodes, pés que não deslizam, antenas em movimento, corpo alinhado ao chão.
- Terra com relevo, luz, sombra e textura tirada das imagens aprovadas.
- Duas cenas de 30 segundos em laço:
  - **Subsolo:** um túnel em macro, três a cinco formigas, uma com um grão nas mandíbulas. Referência: `assets\escavacao.jpeg`.
  - **Noite:** a trilha, com pedaços de folha, grama e céu estrelado. Referência: `assets\trilha a noite.jpeg`.

### O que entregar

- `Prova.exe`, que abre em janela comum, troca de cena com uma tecla e não fecha com o mouse.
- Quatro imagens em 1920 × 1080: cada cena em 6× e em 12×.
- Uma folha com cada imagem ao lado da referência.

### Quando passa

Antes de mostrar ao Thiago, a prova precisa vencer esta lista. Faça pelo menos três rodadas de olhar e corrigir.

- [ ] Vista de perfil, a formiga tem dois nós na cintura, espinho no lobo da cabeça e espinhos aos pares no tórax.
- [ ] Superfície fosca, com pelos visíveis em 12×. Nenhum brilho de plástico.
- [ ] Seis pernas, com articulação crível, e nenhum pé escorregando.
- [ ] Sombra de contato em cada pé apoiado.
- [ ] Nenhuma borda poligonal visível em 12×.
- [ ] À noite, as formigas são nítidas com o brilho em 60%.
- [ ] Ao lado da referência, parece do mesmo documentário.

Depois da aprovação, siga sem parar. Se ele pedir ajustes, faça e mostre de novo.

### Resultado em 26/12/2026 (aprovado pelo Thiago)

O código da prova está em `prova\codigo`; as imagens e a comparação, em `prova`. Medido na RTX 3060, em 1920 × 1080:

| O que | Resultado |
|---|---|
| Pés | Nenhum escorrega em 172 mil apoios. Distância máxima do chão: 0,05 mm |
| Pernas | No subsolo, 24 poses, de 4 das 12 formigas, pedem uma perna longa demais (no máximo 0,3% das poses de cada uma). O pé é encurtado e, por um instante, pode não tocar o chão |
| Tempo por quadro | 10 a 14 ms. O limite para 60 quadros por segundo é 16,7 ms |
| Janela | 61 quadros por segundo, mesmo atrás de outras janelas, desde a troca de `Sleep` por um temporizador de alta precisão. Antes, algumas medições davam 49 |
| Folha | Em 720 casos, nenhuma mandíbula solta e nenhuma folha atravessando tórax, abdome ou pernas. A folha encosta na boca. Ela tampa em média 5,5% do corpo, e no pior caso 16,6% |
| Formigas travadas | Nenhuma em 5 minutos simulados de cada cena. Antes, uma fresta da galeria de baixo prendia as que passavam |
| Preparo | 8 a 9 segundos até a primeira imagem |

Pontos para o one shot:

- **Macro até 20× (proposta):** em 12× a formiga ocupa cerca de 170 px, bem menos que nas referências. Elas equivalem a cerca de 20×.
- **Subsolo em 6×:** as formigas quase somem na terra. A câmera deve ficar pouco tempo nessa distância, ou a luz precisa separá-las do fundo.
- **Sombra de contato:** clara à noite, fraca no subsolo. Reforçar.
- **Placas mais simples:** o tempo por quadro foi medido só na RTX 3060. O modo econômico precisa ser testado em placa integrada.
- **Corpo e pés:** o corpo anda sobre o chão alisado (`Base`) e só os pés sentem frestas e degraus. Mantenha isso na escavação, ou as formigas voltam a cair em buracos menores que elas.
- **Testes prontos:** `Prova.exe` aceita `/folha`, `/travadas cena segundos`, `/andar cena`, `/ritmo cena` e `/medir`. Rode-os a cada mudança nas formigas.
- **Janelas de teste:** o Thiago usa o computador enquanto o trabalho acontece. Prefira os testes sem janela.

## Ordem de trabalho do one shot

Só avance quando a verificação da etapa passar.

1. **Economia.** Implemente o Anexo A. *Verificação:* 200 colônias dentro das faixas, também com ritmo 2× e 4×, sem aranha e com uso só de madrugada.
2. **Mundo e formigas.** Grade, plano de crescimento, escavação, navegação, trilhas e castas. *Verificação:* 60 semanas aceleradas com agentes, sem formiga presa por mais de 60 segundos, com ritmo de escavação e limite de 18% respeitados.
3. **Estado salvo.** Gravação segura, cópias, versão e recuperação. *Verificação:* os testes de continuidade e de corrupção.
4. **Desenho completo.** Castas, rainha, crias, jardim de fungo, grama, plantinha, céu, lua, chuva, plaquinha. *Verificação:* a revisão visual.
5. **Câmera.** Planos, escolha de assunto, transições, tela larga e tela em pé. *Verificação:* 30 minutos simulados, com o registro dos planos dentro das proporções do briefing e nenhum enquadramento vazio.
6. **Programa Windows.** Argumentos, saída, energia, limite da sessão, monitores, DPI e instância única.
7. **Configurações.** As 15 opções, cada uma com efeito real e testado.
8. **História.** Abertura, fases, eventos, revoada, declínio, fim e recomeço. *Verificação:* um ciclo completo acelerado, da abertura à segunda colônia.
9. **Recompensa.** Resumo, miniaturas, Visitar, time-lapse e Livro das Colônias.
10. **Instalação e documentação.** `build.ps1`, `Instalar.cmd`, `LEIA-ME.md` e a linha no catálogo do `README.md` da raiz. Use o instalador e o LEIA-ME do "Eu Te Dou a Lua" como modelo: o Thiago gostou muito dos dois.

### Modo acelerado

Serve para testar fases avançadas. Fica no simulador, usa pasta de estado separada e não existe no `.scr` final.

- Acelera a biologia e a cota de escavação, não o andar das formigas.
- Use no máximo o fator em que as formigas ainda cumprem a cota de escavação. Meça e registre qual é.
- Para saltar direto a uma fase, gere o ninho rodando a colônia até lá, sem desenhar. Nunca desenhe túneis à mão: isso esconderia defeitos da escavação.

## Armadilhas conhecidas

**Tempo e energia**

- **Contador:** o de alta precisão do Windows inclui o período em suspensão. Passo fixo de 100 ms, com no máximo 250 ms acumulados por quadro.
- **Tela apagada:** acompanhe pelos avisos de energia (`GUID_CONSOLE_DISPLAY_STATE`) e pause a colônia quando ela apagar.
- **Tela ligada:** `SetThreadExecutionState` com `ES_CONTINUOUS`, `ES_SYSTEM_REQUIRED` e `ES_DISPLAY_REQUIRED`, uma vez, não a cada quadro. Libere na bateria, no limite da sessão e ao sair.
- **Limite da sessão:** soltar o pedido não basta. Em PC cujo monitor nunca apaga, a colônia continuaria. Pause a colônia e execute a ação configurada.
- **Desligar o monitor:** em alguns PCs, isso muda janelas de lugar. Por isso não é o padrão.

**Desenho**

- **Dispositivo perdido:** suspensão e atualização de driver derrubam o Direct3D. Recrie tudo e siga, sem fechar.
- **Taxa do monitor:** a tela aqui é de 143 Hz. Limite a 60 quadros por segundo.
- **Tela cheia:** use janela sem borda, não o modo exclusivo, que falha com vários monitores.
- **Declaração das interfaces:** um método fora de ordem derruba o processo sem mensagem. Teste cada interface com o modo de depuração quando houver.
- **Shaders:** compile no build e embuta o resultado, para abrir rápido.
- **Terreno em 12×:** não cabe em uma imagem só. Calcule o detalhe para o trecho visível.
- **Noite inteira:** libere recursos de vídeo e evite criar objetos a cada quadro.

**Windows**

- **Visitar:** o Windows costuma abrir `.scr` por atalho sempre com `/S`, descartando outros argumentos. Entregue o modo Visitar como `.exe`, que pode ser o mesmo programa com outro nome.
- **Saída:** esconda a janela antes de gravar o estado.
- **Encerramento:** trate o aviso de fim de sessão e o de suspensão para salvar.
- **Prévia:** o Windows abre e fecha `/p` várias vezes. Ela deve iniciar rápido, nunca gravar e fechar junto com a janela que a hospeda.
- **Pasta de dados nos testes:** aponte sempre para uma pasta de teste. Nunca use a colônia real.

## Verificações obrigatórias

### Automatizadas

- **Continuidade:** rodar 5.000 passos, salvar, carregar e rodar mais 5.000 produz exatamente o mesmo estado que rodar 10.000 seguidos.
- **Sem retroativo:** salvar, avançar o relógio em 3 dias e carregar não muda idade, população nem túneis.
- **Salto de tempo:** um quadro com atraso de 8 horas avança no máximo 250 ms.
- **Limite da sessão:** depois dele, nenhum avanço, nas três ações possíveis.
- **Tela apagada, `/p`, `/c` e Visitar:** nenhum avanço e nenhuma gravação do estado da colônia.
- **Câmera isolada:** a mesma colônia, com enquadramentos diferentes, chega ao mesmo estado.
- **Troca de ritmo:** passar de natural para 4× no meio não altera o que já aconteceu.
- **Corrupção:** com o arquivo principal truncado, a cópia é usada e o arquivo ruim é preservado. Preferências corrompidas voltam ao padrão sem tocar na colônia.
- **Interrupção na gravação:** encerrar o processo durante a escrita deixa um estado válido.
- **Argumentos:** todas as formas de `/s`, `/p` e `/c` listadas no briefing.
- **Sol e lua:** horários conferidos para Cuiabá, Porto Alegre e Manaus, com o fuso de cada uma.
- **Equilíbrio:** as faixas de aceitação do Anexo A.

### Visuais

Gere imagens em 1920 × 1080 destas cenas, olhe cada uma e corrija o que não atender aos critérios do briefing. Faça pelo menos duas rodadas.

| Cena | Plano |
|---|---|
| 1. Abertura, com a rainha cavando | Médio |
| 2. Semana 3, meio-dia | Aberto |
| 3. Semana 23, pôr do sol | Aberto |
| 4. Trilha em noite de lua | Médio |
| 5. Trilha em noite sem lua | Macro |
| 6. Rainha no jardim | Médio |
| 7. Jardineiras e crias no fungo | Macro |
| 8. Soldado na entrada | Macro |
| 9. Maturidade, noite | Aberto |
| 10. Alagamento | Médio |
| 11. Revoada, à tarde e à noite | Aberto |
| 12. Ninho sem rainha | Aberto |

Confira também a cena 9 em 3440 × 1440, em 3840 × 2160 e em 1080 × 1920. As cenas noturnas são julgadas com o brilho em 60%.

**Reprove a imagem se:**

- a formiga parecer desenho, brinquedo ou plástico;
- faltar algum item da anatomia nos planos médio e macro;
- a grade ou os polígonos aparecerem;
- o fungo parecer coral, pedra-pomes ou espuma branca;
- a plaquinha estiver ilegível no plano aberto ou parecer um painel;
- os túneis parecerem buracos aleatórios;
- a noite estiver escura demais para ver as formigas.

### No Windows

Tela cheia atrapalha quem está usando o computador. Combine com o Thiago um período de cerca de 2 horas com o PC livre e faça tudo de uma vez.

- Abrir, deixar 10 minutos, anotar passo, idade e células cavadas, sair, esperar 2 minutos e reabrir. Os valores devem ser os da saída.
- Repetir encerrando o processo à força. A perda deve ser de até 5 minutos.
- Rodar 60 minutos e registrar quadros por segundo, CPU, memória do programa e memória de vídeo no início e no fim.
- Testar o limite da sessão com um valor curto, só na versão de desenvolvimento, nas três ações.
- Conferir os dois monitores, inclusive a colônia no que fica em pé.

**Dependem do Thiago:**

- Instalar com o `Instalar.cmd`, escolher o protetor no Windows e testar prévia e configurações.
- Rodar `powercfg /requests` como administrador, para ver o pedido de tela ligada aparecer e sumir.
- Bloquear com Win+L e conferir se o screensaver abre. O resultado vai para o `LEIA-ME.md`.
- Medir em um notebook com vídeo integrado, se houver um à mão.

## Definição de pronto

- Tudo do briefing implementado, exceto a seção "Fora do escopo". Sem funções vazias, `TODO` ou opções que não fazem nada.
- Compila com `build.ps1` sem erros nem avisos, em um Windows sem nada instalado.
- Testes automatizados passando e imagens revisadas.
- O "Eu Te Dou a Lua" continua intacto, no código e na configuração do Windows.
- O `LEIA-ME.md` serve a quem nunca viu o projeto: instalar, configurar, visitar, trocar de PC, desinstalar e o que fazer se o Windows alertar.

Se algo não puder ser concluído ou testado, entregue o restante e diga exatamente o que faltou e por quê. Não apresente como testado o que não foi executado.

## Relatório final

1. Estrutura de pastas criada.
2. Como compilar, instalar, visitar a colônia e desinstalar.
3. Resultado de cada verificação, com os números medidos.
4. As imagens das cenas.
5. Decisões tomadas onde o briefing não definia ou conflitava com o repositório.
6. O que não foi testado neste ambiente e como testar.

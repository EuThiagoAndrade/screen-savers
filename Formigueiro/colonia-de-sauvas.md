# Formigueiro: briefing do screensaver

Protetor de tela para Windows 10/11 (`.scr`), parte da coleção `screen-savers`.
Versão 3 do briefing, de 26/12/2026. Substitui a versão 2 (`Downloads\colonia-de-sauvas.md`).
Entrega única: tudo o que está aqui entra na mesma versão, exceto a seção "Fora do escopo".
O modo de trabalhar está em `prompt-colonia-de-sauvas.md`.

## 1. A ideia

Um formigueiro vivo de saúvas, filmado como um **documentário de natureza**: ora de longe, em corte lateral, ora de perto, com as formigas grandes na tela. A colônia cava, corta folhas, cultiva fungo, cria as filhas, envelhece e um dia acaba. Depois, outra rainha funda outra colônia, com outro desenho de túneis.

Dois compromissos definem o projeto:

- **Realismo.** As formigas, a terra, o fungo e a luz devem parecer reais. Nada de cartoon.
- **Continuidade.** Ele não recomeça a cada vez que a tela dorme. Tem passado, tem história e pode ser visitado.

Serve para qualquer pessoa e qualquer PC. O que varia de uma casa para outra é configurável (seção 11), e o padrão funciona sem configurar nada.

## 2. Regras invioláveis

1. **Só avança com o screensaver na tela.** Nada de cálculo retroativo.
2. **O tempo da colônia segue o tempo de tela, em proporção fixa.** No ritmo natural, que é o padrão, 1 hora de tela = 1 dia da colônia. As formigas andam sempre em velocidade natural.
3. **A colônia tem limites.** Espaço, comida e idade freiam o crescimento.
4. **São saúvas.** Elas cortam folhas, as folhas alimentam o fungo e o fungo alimenta a colônia. Não há migalhas, despensa nem outra comida.
5. **Nada surge do nada.** Túnel e câmara só existem depois de cavados, grão a grão.
6. **O trabalho de uma noite nunca se perde.** O estado é salvo durante a execução, não só ao sair.
7. **Realismo acima de enfeite.** Se um efeito bonito denuncia desenho, ele sai.

### Quando o tempo corre

| Situação | A colônia avança? |
|---|---|
| Screensaver em tela cheia (`/s`), com a tela ligada | Sim |
| Limite da sessão atingido (seção 10) | Não |
| Tela apagada pelo Windows, com o programa ainda aberto | Não |
| PC suspenso, hibernado ou desligado | Não |
| Prévia (`/p`), configurações (`/c`) e modo Visitar | Não |
| Sessão bloqueada com Win+L antes de o screensaver abrir | Provavelmente não: há relato de que o Windows apaga a tela sem abri-lo. Conferir nos testes e documentar no `LEIA-ME.md` |

Com a opção do Windows de pedir senha ao voltar, o screensaver abre e a colônia avança normalmente.

## 3. Os dois relógios

- **Relógio do PC:** comanda céu, sol, lua, chuva e estações. É a janela de quem olha.
- **Relógio da colônia:** comanda idade, ovos, fungo, crescimento e velhice. É o que a plaquinha mostra.

Só a biologia corre mais rápido. Por isso, a economia da colônia não é contada por viagem de formiga desenhada: ela é calculada no relógio da colônia, e as formigas na tela a representam.

### Quanto dura uma colônia

Uma colônia dura de 244 a 260 semanas dela, ou 1.700 a 1.820 horas de tela no ritmo natural. O uso varia muito de pessoa para pessoa, e é por isso que existe a opção **Ritmo**:

| Horas de tela por semana | Natural (1 h = 1 dia) | Rápido (1 h = 2 dias) | Muito rápido (1 h = 4 dias) |
|---|---|---|---|
| 10 | 3 anos e 4 meses | 1 ano e 8 meses | 10 meses |
| 20 | 1 ano e 8 meses | 10 meses | 5 meses |
| 45 | 9 meses | 4,5 meses | 2 meses |
| 118 | 3,4 meses | 1,7 mês | 1 mês |

Trocar o ritmo vale dali em diante e nunca altera o que já aconteceu. O ritmo de escavação acompanha. Durações em dias, semanas e idades são sempre da colônia; durações em minutos são sempre de tela.

## 4. O que se vê

### Escala física

Tudo parte de uma medida só: **1 célula = 2 mm**. O mundo tem 96 cm de largura, 12 cm de superfície e 42 cm de subsolo. Grama, folha, pedra, túnel e formiga seguem essa escala.

| Formiga | Comprimento | Em células |
|---|---|---|
| Jardineira | 2 a 3 mm | 1 a 1,5 |
| Cortadeira e escavadora | 6 a 9 mm | 3 a 4,5 |
| Soldado | 11 a 13 mm | 5,5 a 6,5 |
| Rainha | cerca de 22 mm | 11 |

Galerias têm de 4 a 6 células de largura, o poço de 7 a 10 e cada câmara de jardim cerca de 40 × 20, para que tudo caiba de verdade.

### Câmera de documentário

É a mudança central desta versão. De longe, a formiga é um risquinho; de perto, é um bicho.

| Plano | Aproximação | Cortadeira em 1080p | O que mostra | Parte do tempo |
|---|---|---|---|---|
| Aberto | 1× | 14 px | O ninho inteiro, o céu e a plaquinha | cerca de 25% |
| Médio | 4 a 6× | 56 a 84 px | Um trecho de trilha, túnel ou câmara | cerca de 45% |
| Macro | 8 a 20× | 112 a 280 px | Uma ou poucas formigas, com textura e pelos | cerca de 30% |

- **Duração:** aberto de 40 a 60 s, médio de 60 a 120 s, macro de 30 a 60 s.
- **Movimento:** deslocamento e aproximação lentos, de 6 a 10 s, sem tranco. Entre pontos distantes, fusão suave. Nunca corte seco.
- **Assunto:** a câmera escolhe pelo interesse: evento em curso, rainha pondo ovo, folha grande chegando, frente de escavação, jardineiras no fungo, soldado na entrada, lixeira. Não repete o assunto logo em seguida. Às vezes acompanha uma formiga pelo caminho.
- **Abertura da sessão:** sempre no plano aberto, com o resumo. A plaquinha volta a aparecer pelo menos a cada 5 minutos.
- **Foco:** no macro, o fundo desfoca de leve, como em lente de macrofotografia.

### Composição do plano aberto

- **Superfície**, no quinto superior: relevo suave, grama, uma plantinha que é cortada e rebrota, uma pedra, o montinho de terra na entrada e a plaquinha à direita.
- **Subsolo:** camada fina de terra escura em cima, pela matéria orgânica, e terra vermelha abaixo, mais úmida e escura com a profundidade. Pedrinhas e raízes finas. As formigas contornam pedras.
- **Formigueiro:** entrada, poço, galerias, câmaras de jardim e lixeiras. Os túneis são escavados em profundidade, com parede de fundo, teto, piso e sombra. As formigas andam no piso, no teto e na parede do fundo.

### Luz

- O céu segue o relógio do PC, com nascer e pôr do sol calculados para a cidade configurada, sem internet.
- **A noite é a cena principal**, porque é quando o screensaver mais roda. Ela precisa ser a mais bonita.
- **Noite com lua:** lua na fase e na posição reais, luz fria e sombra definida.
- **Noite sem lua**, que é metade delas: céu estrelado e luz suave de lado, como em `trilha a noite.jpeg`. As formigas continuam nítidas.
- **Subsolo:** luz difusa de macrofotografia, neutra e levemente quente, vinda de cima, como em `escavacao.jpeg`. O fungo é claro porque é claro, não porque brilha.

### Plaquinha de madeira

Fincada na superfície, à direita, como em jardim botânico. Aparece nos planos abertos. Tábuas envelhecidas com uma demão de cal, gasta nas bordas, e letras escuras pintadas por cima. Recebe a mesma luz da cena. Letra simples, legível a cerca de 2 metros. Texto só gravado na madeira não se lia bem: foi trocado em 29/12/2026, a pedido do Thiago.

```
Saúva-limão
Atta sexdens
Crescimento, semana 23
± 300 operárias
jardim vigoroso
primeiros soldados nasceram
```

- **Fase:** Fundação, Crescimento, Maturidade, Revoada se aproximando, Declínio ou Sem rainha.
- **População:** arredondada, para não piscar a cada nascimento.
- **Jardim:** vigoroso, estável ou sofrendo.
- **Marco recente:** o último acontecimento importante.
- **Primeiras linhas:** o nome popular e o nome científico da espécie, como em placa de jardim botânico. Ideia do Thiago.
- **Nome da colônia:** opcional. Se a pessoa der um, ele aparece abaixo da espécie. Sem nome, a partir da segunda aparece "Colônia nº 2".

### Cuidado com a tela

- A câmera em movimento já evita imagem parada. No enquadramento fixo, a cena inteira se desloca cerca de 12 pixels em 1080p, em ciclos de uns 20 minutos, sem revelar bordas.
- À noite, depois de 10 minutos, o brilho cai suavemente para o nível configurado. **As imagens de teste da noite são julgadas já com o brilho reduzido.**
- Entrada gradual a partir do preto, em cerca de 2 segundos.

## 5. O realismo

### Referências visuais

As imagens em `assets` foram geradas pelo Nano Banana e comparadas com fotos de espécimes reais.

| Imagem | Serve para | Não copiar |
|---|---|---|
| `escavacao.jpeg` | **Referência principal** de terra, luz do subsolo, postura e enquadramento | Abdome preto com manchas amarelas; cabeça lisa, sem espinhos |
| `Soldado.jpeg` | **Referência principal da formiga**: cabeça em dois lobos, espinhos aos pares, dois nós na cintura, superfície fosca com pelos claros, abdome na cor do corpo, pernas com espinhos. Também a boca do ninho e o desfoque de lente | Usar as proporções da cabeça só nos soldados; na cortadeira ela é menor e tem espinho nos lobos |
| `Fungo.jpeg` | **Referência principal do jardim de fungo**, também para uso direto como textura: creme-amarelado, esfarelado, cavidades desiguais, restos de folha | Nada a evitar |
| `trilha a noite.jpeg` | Luz da noite, solo, grama, escala da folha | Tufo amarelo na ponta do abdome; folha quase inteira, com borda serrilhada |
| `rainha no jardim.jpeg` | Enquadramento da câmara, tórax da rainha, ovos e larvas | Fungo branco; jardineiras cor de âmbar e vítreas; abdome da rainha em anéis |
| `plano aberto.jpeg` | Composição, camadas do solo, montinho, plaquinha | Vidro do terrário; fungo em forma de coral; formigas todas do mesmo tamanho |
| `materiais, em três imagens separadas.jpeg` | Textura da terra e da madeira, para uso direto | A faixa do fungo, que parece coral |

### Anatomia da saúva-limão (*Atta sexdens*)

Conferida em fotos de espécimes do AntWeb (Anexo B). É o que separa uma saúva de uma formiga genérica:

- **Cabeça** em forma de coração vista de frente, com dois lobos atrás e **um espinho em cada lobo**. Nos soldados, os lobos são muito maiores e o espinho quase some. Olhos pequenos, na lateral. Mandíbulas largas, serrilhadas e escuras na ponta.
- **Antenas** em cotovelo: um segmento longo e depois o flagelo.
- **Tórax** com espinhos aos pares: um alto e reto na frente, um pequeno no meio e um inclinado para trás.
- **Cintura** com dois nós bem separados.
- **Abdome** curto, em forma de coração arredondado, da mesma cor do corpo.
- **Superfície fosca**, granulada, com pelos curtos e claros. Nada de verniz.
- **Pernas** longas e finas, com espinhos pequenos e garras na ponta. Seis, sempre.
- **Rainha:** tórax alto e maciço, com as cicatrizes das asas, e abdome grande e globoso, dominado por um único segmento. De 2,5 a 3 vezes o comprimento de uma cortadeira.

### Folhas e jardim

- **Como a folha é carregada:** presa pela borda, entre as duas mandíbulas, e erguida acima da cabeça e do corpo, como uma vela. Ela acompanha o movimento da cabeça e nunca tampa a formiga nem desce ao lado dela. Exigência do Thiago ao ver a prova.

- **Pedaço de folha:** corte em arco, borda lisa no corte, maior que a formiga, erguido sobre a cabeça. Balança ao andar. Às vezes uma operária minúscula vai de carona em cima.
- **Jardim de fungo:** massa irregular e esfarelada, com paredes finas e cavidades desiguais, como pão muito aerado. Cor creme a amarelada, salpicada de restos de folha verde-escuros em cima e mais clara embaixo. Não é branco, não é liso e não tem furos redondos regulares. Referência: `Fungo.jpeg`.

### Paleta de partida

Medida nas imagens aprovadas e nas fotos reais. É ponto de partida, não valor final.

| Elemento | Cor |
|---|---|
| Terra vermelha iluminada / na sombra do túnel | `#AB694D` / `#1D0B04` |
| Terra escura de cima | `#453628` |
| Chão à noite / céu estrelado | `#654234` / `#132C48` |
| Operária / soldado / rainha | `#935F42` / `#75514B` / `#382C23` |
| Fungo na foto real, embaixo / em cima | `#9F8B5D` / `#8F794B` |
| Fungo em `Fungo.jpeg`, embaixo / em cima | `#C2A276` / `#C7A779` |
| Folha / madeira | `#2D4310` / `#958A7F` |

### Critérios visuais

- Bordas dos túneis orgânicas. A grade de células nunca aparece, nem a 20×.
- Formigas com volume, sombra própria e sombra de contato no chão. Pés que não deslizam. Passo em trípodes alternados: três pernas apoiadas enquanto as outras três avançam.
- Corpo alinhado à superfície em que anda. Sem tremer, sem atravessar parede nem outra formiga em plano macro.
- Indivíduos com pequenas diferenças de tamanho, cor e ritmo. Nada de fileira de clones.
- As castas se distinguem pelo tamanho e pela silhueta.
- Paleta terrosa. Nada de contorno escuro, cor chapada, olho expressivo, neon, vidro ou aparência de painel.
- **O teste que decide:** ao lado da imagem de referência, um quadro do screensaver deve parecer do mesmo documentário.

O resultado esperado é um 3D convincente em tempo real, não uma filmagem.

## 6. A espécie

- **O jardim de fungo é o centro de tudo.** A rainha, os ovos, as larvas e as pupas ficam dentro das câmaras de fungo, não em um berçário separado.
- **A primeira câmara é rasa**, de 8 a 15 cm. Com o ninho crescido, a rainha passa para uma câmara central mais funda. Essa mudança é licença narrativa e aparece em cena.
- **As lixeiras ficam longe dos jardins** e recebem fungo gasto e formigas mortas.

| Casta | Parte da população | Função |
|---|---|---|
| Jardineiras, minúsculas | 45% | Cuidam do fungo e das crias |
| Cortadeiras, médias | 35% | Trilha, corte e transporte de folhas |
| Escavadoras, médias | 15% | Cavam, retiram terra e mantêm o ninho |
| Soldados, de cabeça grande | 5%, após 300 operárias | Guardam a entrada e enfrentam predadores |

Nas primeiras semanas só há naníticas, operárias miúdas que fazem de tudo. A população é artística: um sauveiro real chega a milhões de formigas, este a cerca de 3 mil.

## 7. O ciclo de vida

### A abertura

Toda colônia começa com uma cena de cerca de 3 minutos, que também serve de fundação:

1. A tanajura chega voando, pousa e arranca as asas.
2. Cava o poço e a primeira câmara. Na natureza ela fecha a entrada atrás de si; aqui a boca fica aberta, por decisão do responsável em 02/01/2027, porque na tela parecia defeito.
3. No escuro, cospe o pedacinho de fungo que trouxe e põe os primeiros ovos.
4. Uma passagem de tempo suave. Doze naníticas nascem e saem.

A idade começa a contar **quando o ninho se abre**. A passagem de tempo da abertura é a única exceção narrativa ao relógio. Se o screensaver fechar no meio, a cena continua de onde parou.

### As fases

As semanas são medianas de colônias simuladas (Anexo A), não datas fixas: a colônia chega lá conforme sua população.

| Fase ou marco | Quando | Semana típica |
|---|---|---|
| Fundação | Do ninho aberto até 40 operárias | 1 a 8 |
| Primeira folha cortada | Primeira expedição | 1 |
| Crescimento; nascem as médias | 40 operárias | 8 |
| Começa a obra da segunda câmara | 80 operárias | 12 |
| Segunda câmara pronta | Escavação concluída | 15 |
| Primeiros soldados | 300 operárias | 24 |
| Rainha muda de câmara | Sexta câmara de jardim pronta | 42 |
| Maturidade | 2.000 operárias | 53 |
| Espaço esgotado | 12 câmaras de jardim | 63 |
| Primeira revoada possível | Colônia madura e bem alimentada | a partir de 60 |
| Declínio | A rainha envelhece e põe menos | 200 |
| Morte da rainha | Sorteada para cada colônia | 232 a 248 |
| Fim | Restam menos de 5 operárias ou passam 12 semanas | até 260 |

### A revoada

Içás e bitus saem em massa em uma tarde quente, depois da chuva. O padrão é acontecer **de setembro a dezembro**, como na natureza. Mas uma colônia madura pode não cruzar com esses meses, então há uma garantia: se não houve revoada até a semana 110, ou por 50 semanas desde a última, ela pode acontecer em qualquer mês. O intervalo mínimo é de 45 semanas.

**Horário:** ela espera uma sessão entre 12 h e 18 h. Muita gente só usa o screensaver à noite, e nesse caso nunca haveria revoada. Por isso, depois de 14 dias da colônia esperando, ela acontece na sessão que estiver aberta, em qualquer horário. Outras espécies do gênero voam antes do amanhecer, então a cena noturna é plausível. O programa provoca uma chuva leve antes.

A plaquinha avisa duas semanas antes, e os alados aparecem no ninho.

### O fim e o recomeço

Morta a rainha, não há ovos novos, o jardim adoece e a colônia se apaga em até 12 semanas. No fim, o screensaver exibe a **retrospectiva daquela colônia**. O ninho vazio é tomado pela grama e, na sessão seguinte, outra tanajura pousa. A nova colônia tem outra semente, outro terreno e outros túneis. A antiga fica registrada no Livro das Colônias (seção 9).

## 8. A vida lá dentro

### Como o ninho ganha forma

Regras puramente locais tendem a virar um queijo suíço. A escavação tem duas camadas:

- **Plano de crescimento:** gerado por semente, decide onde virão poço, galerias e câmaras, com curvas orgânicas, desvio de pedras e distância mínima entre câmaras. Só revela a próxima obra quando a colônia precisa dela.
- **Execução pelas formigas:** elas cavam célula por célula, carregam o grão, sobem e despejam. O contorno final sai irregular, porque depende do trabalho delas.

Ritmo natural: 10 a 20 células por hora com as naníticas e 30 a 60 com uma câmara em obra. No ninho pronto, 2 a 5, só em manutenção. Uma câmara com sua galeria soma cerca de 1.100 células e leva de 18 a 28 dias da colônia. Uma obra por vez.

O espaço escavado nunca passa de 18% do solo. Só um em cada dez grãos fica no montinho, que tem tamanho máximo e sofre erosão com a chuva.

### Como as formigas se orientam

- Na superfície, por **feromônio**: a trilha se reforça com o sucesso, evapora e forma a fila indiana.
- Dentro do ninho, por **mapas de distância** até a entrada, os jardins, as lixeiras e a obra atual.
- Uma formiga sem progresso por 20 segundos recalcula o caminho. Se continuar presa, vai ao ponto livre mais próximo fora do quadro da câmera. Trilhas em círculo são detectadas e apagadas.

### Quantas aparecem

**Cada operária da colônia é uma formiga na tela**, até 4.000. Com a câmera de perto, um jardim vazio denunciaria o truque, e a placa de vídeo dá conta. Se a medição de desempenho mostrar que não dá em PC modesto, reduz-se o detalhe das distantes antes de reduzir a quantidade.

### Os freios

- **Espaço:** no máximo 12 câmaras de jardim e 2 lixeiras. Cheio o ninho, as escavadoras passam a manter.
- **Comida:** o freio principal. Mais formigas consomem mais fungo, e a oferta de folhas é limitada e varia com a estação.
- **Idade:** cada operária vive de 90 a 150 dias da colônia.

O resultado é equilíbrio com oscilação: nas simulações, a colônia madura ficou entre cerca de 1.500 e 3.500 operárias.

### Eventos

Começam na semana 6, com um evento por vez e intervalo mínimo de 3 semanas da colônia. São cerca de 26 por ciclo.

| Evento | O que se vê | Efeito |
|---|---|---|
| Aranha | Ronda a trilha por 5 a 10 minutos; os soldados reagem e vencem | Perde até 5% das operárias, no máximo 60; coleta pela metade por 3 dias |
| Alagamento (outubro a abril) | Chuva de 10 a 20 minutos, água nos túneis altos, crias levadas para o fundo | Perde 25% das crias e 15% do fungo; de 3% a 8% dos túneis altos desabam |
| Seca (maio a setembro) | Plantinha amarelada, trilha rala | Folhas caem a 45% e a coleta a 60% por 10 dias; galerias sem uso podem desabar |
| Folha gigante | Uma folha enorme cai e vira obra coletiva | Oferta de folhas 40% maior por 5 dias |

- **Nenhum evento mata a rainha nem destrói uma câmara de jardim.** Enquanto ela viver, a colônia nunca fica com menos de 12 operárias. O único fim é a velhice da rainha.
- Chuvas leves, sem alagamento, também fazem parte da paisagem.
- A aranha também é realista. Por padrão ela só aparece de longe, e quem tem aflição pode tirá-la (seção 11).

## 9. A recompensa: ver o que aconteceu

A colônia trabalha de madrugada, e o primeiro toque no mouse fecha a tela. Por isso:

- **Resumo na entrada:** por 10 segundos, até três frases sobre as últimas 24 horas, como "Desde ontem: 7 dias da colônia, 38 operárias a mais, uma câmara nova". Só aparece se houve avanço.
- **Miniatura por dia da colônia:** um registro compacto do ninho, no máximo 30 MB por colônia.
- **Visitar a colônia:** um atalho no menu Iniciar abre o formigueiro em janela, **com o tempo parado**. Grama, céu e antenas se mexem, mas nada avança e nada é gravado no estado. Permite aproximar até 12×, arrastar, ler o resumo e salvar uma imagem.
- **Time-lapse:** dentro de Visitar, a história da colônia em cerca de 1 minuto, com pausa e barra de tempo.
- **Livro das Colônias:** nome, número, duração, pico de população e imagem final de cada colônia encerrada. As três últimas mantêm o time-lapse completo.

O lugar principal da recompensa é o modo Visitar.

## 10. Comportamento como screensaver

- **Argumentos:** `/s`, `/p <janela>` e `/c`, também nas formas `/c:123`, com hífen e em maiúsculas. Sem argumento, abre as configurações.
- **Saída:** tecla, clique, roda, toque ou movimento acima de 10 pixels, ignorando o primeiro segundo. A janela some em até 200 ms e só depois o estado é gravado.
- **Bloqueio por senha:** quem cuida é o Windows. O programa não interfere.
- **Prévia:** só lê o estado. Sem colônia salva, mostra uma cena de demonstração.
- **Vários monitores:** a colônia fica no monitor escolhido. Os outros ficam pretos, espelham ou continuam a terra, conforme a configuração. A terra é uma paisagem parada, sem ninho, refeita a cada 10 minutos com a luz da hora.
- **Formatos de tela:** o mundo tem tamanho fixo. Em tela larga, o que sobra vira paisagem decorativa. **Em tela em pé, o plano aberto usa a altura inteira e passeia na horizontal.** Trocar de monitor nunca altera a colônia.
- **Um protetor por vez:** o Windows só mantém um screensaver ativo. A colônia avança apenas enquanto o Formigueiro for o escolhido, e espera se a pessoa trocar.

### Energia e limite da sessão

Cada PC tem um plano de energia: uns apagam o monitor em 5 minutos, outros nunca. O programa não pode depender disso.

- **Na tomada:** pede ao Windows que não apague a tela, até o limite da sessão.
- **Ao atingir o limite:** solta o pedido, **pausa a colônia** e faz o que estiver configurado: tela preta (padrão), desligar o monitor, ou continuar mostrando a cena com o tempo parado. Assim o limite vale também em PC cujo monitor nunca apaga.
- **Na bateria:** nunca segura a tela ligada, e o desenho cai para 15 quadros por segundo.
- Suspender o PC pelo botão, pela tampa ou pelo menu Iniciar continua funcionando.

## 11. Configurações

Uma janela simples, no estilo do "Eu Te Dou a Lua", em quatro grupos. No topo, uma linha diz onde a colônia está: "Semana 23, crescimento, ± 300 operárias". O padrão serve à maioria; ninguém precisa abrir esta janela para usar.

| Grupo | Opção | Valores | Padrão |
|---|---|---|---|
| **Colônia** | Nome da colônia | Texto livre, até 24 letras | Vazio |
| | Ritmo | Natural, Rápido (2×), Muito rápido (4×) | Natural |
| | Aranha | Normal, Só de longe, Sem aranha | Só de longe |
| **Imagem** | Enquadramento | Documentário, Mais perto, Plano aberto fixo | Documentário |
| | Mostrar a plaquinha | Sim, Não | Sim |
| | Resumo na entrada | Sim, Não | Sim |
| | Escurecer à noite | Não, Leve (80%), Médio (60%) | Médio |
| | Reduzir movimento | Segue o Windows, Sim, Não | Segue o Windows |
| | Qualidade | Automática, Alta, Econômica | Automática |
| **Tela e energia** | Manter a tela ligada na tomada | Sim, Não | Sim |
| | Limite por sessão | 2 h, 4 h, 8 h, 12 h, Sem limite | 8 h |
| | Ao atingir o limite | Tela preta, Desligar o monitor, Mostrar com o tempo parado | Tela preta |
| | Mostrar a colônia em | Monitor principal ou outro da lista | Principal |
| | Outros monitores | Apagar, Espelhar, Continuar a terra | Apagar |
| **Lugar** | Cidade | Capitais brasileiras ou latitude e longitude | Pelo fuso do Windows |

Botões: **Visitar a colônia** e **Recomeçar colônia**, este com confirmação e com a colônia atual guardada no Livro.

Regras das opções:

- **Configuração separada do estado.** Recomeçar a colônia não apaga preferências, e arquivo de preferências estragado volta ao padrão sem tocar na colônia.
- **Mudar uma opção nunca reescreve o passado** da colônia.
- **Cidade** só muda a hora do sol e da lua. O clima e as estações são sempre os do Cerrado, onde a colônia vive.
- **Mais perto** troca as proporções para 10% aberto, 45% médio e 45% macro.
- **Reduzir movimento** troca os deslocamentos de câmera por fusões lentas.
- **Sem aranha** tira o evento do sorteio; os outros continuam.
- **Qualidade automática** mede os primeiros segundos e ajusta detalhe, sombra e desfoque.

### Exemplo: PC com monitor sempre aceso

É o caso do computador do Thiago: monitor que nunca apaga, PC que nunca suspende, dois monitores, sendo um em pé.

| Opção | Sugestão |
|---|---|
| Limite por sessão | 8 h |
| Ao atingir o limite | Tela preta, ou Desligar o monitor para poupar energia |
| Mostrar a colônia em | Principal (1920 × 1080) |
| Outros monitores | Apagar |
| Cidade | Cuiabá, reconhecida pelo fuso |

## 12. Bases técnicas

### Arquitetura

C#, no padrão do repositório. O **núcleo da simulação não depende de Windows nem de desenho**, o que permite testá-lo sem tela e, no futuro, levá-lo ao Android.

- **.NET Framework 4.8**, com o compilador que já vem no Windows, como no "Eu Te Dou a Lua". Ninguém instala nada, nem para usar nem para compilar. O arquivo fica pequeno e abre rápido.
- **Desenho em Direct3D 11**, que também já vem no Windows. As formigas são **modelos 3D** articulados, com luz e sombra calculadas. O SkiaSharp saiu do plano.
- **Janelas de configuração e Visitar:** WPF, como no outro projeto.
- **Texturas:** terra e madeira saem das imagens em `assets`, embutidas no `.scr`.
- **Placa antiga ou ausente:** qualidade Econômica e, em último caso, desenho pelo processador a 15 quadros por segundo e resolução menor. Nunca uma tela de erro.
- **Mundo:** grade de 480 × 270 células, com 60 linhas de superfície.
- **Passo fixo:** 10 passos por segundo, com desenho interpolado. Cada quadro acumula no máximo 250 ms. PC lento deixa a colônia mais lenta, nunca a faz saltar.
- **Sorteio determinístico:** gerador próprio, com estado salvo. Mesma semente, mesmos passos e mesmo calendário dão a mesma colônia.

### Estado salvo

- **Pastas:** programa em `%LOCALAPPDATA%\Formigueiro`; colônia e preferências em `%LOCALAPPDATA%\FormigueiroDados`. Separadas, para que desinstalar não apague meses de história.
- Cada usuário do Windows tem a própria colônia.
- Contém tudo: grade, plano, agentes, feromônio, crias, jardim, rainha, eventos em curso, sorteio, abertura e história.
- **Quando:** a cada 5 minutos de tela, nos marcos, no limite da sessão, ao sair, ao suspender e ao encerrar o Windows.
- **Como:** grava em arquivo temporário, confere e só então troca. Mantém a cópia anterior e três cópias diárias.
- **Se corromper:** tenta as cópias, da mais nova para a mais antiga. O arquivo ruim é renomeado, nunca apagado. A colônia não recomeça em silêncio.
- **Versão do formato:** atualizações migram a colônia. Um arquivo de versão mais nova não é sobrescrito.
- **Um só escritor:** se houver duas instâncias, a segunda só lê.
- **Trocar de PC:** o `LEIA-ME.md` explica como copiar a pasta de dados.

### Desempenho

Referência: notebook comum, vídeo integrado, 1080p.

| Item | Meta |
|---|---|
| Quadros por segundo | 30 estáveis; até 60 se sobrar folga na tomada |
| CPU | Até 10% em média |
| Memória | Até 400 MB, sem crescer mais de 20 MB após a primeira hora |
| Abertura até a primeira imagem | Até 2 segundos |

O detalhe do terreno é calculado para o trecho visível. Guardar o mundo inteiro pronto na resolução do plano macro não cabe na memória.

### Privacidade e distribuição

- Sem internet, sem telemetria e sem som.
- O `LEIA-ME.md` avisa que o Windows pode alertar sobre programa sem assinatura e que políticas de TI podem bloquear `.scr` ou impor outro protetor.
- Atualizar ou desinstalar não apaga a colônia, salvo pedido explícito.

## 13. Fora do escopo

- **Android:** é outro aplicativo. Fica para depois, aproveitando o núcleo.
- Sincronizar a colônia entre computadores.
- Som, controle da colônia pelo usuário e exportação em vídeo.
- Outros idiomas e outras espécies.

## 14. O que mudou da versão 2

| Assunto | Versão 2 | Versão 3 |
|---|---|---|
| Visual | Ilustração terrosa | Realismo, com referências e anatomia conferidas |
| Câmera | Mundo inteiro, closes de até 2,5× | Documentário, de 1× a 20× |
| Plaquinha | Sempre visível | Nos planos abertos |
| Desenho | SkiaSharp, 2D | Direct3D 11, formigas em 3D |
| Solo | Claro em cima, escuro embaixo | Escuro em cima, vermelho embaixo |
| Fungo | Brilho claro e discreto | Creme-amarelado, sem brilho |
| Agentes | Até 400, representando a população | Um por operária |
| Revoada | Só no fim da tarde | À tarde ou, após 14 dias de espera, em qualquer hora |
| Limite da sessão | Só soltava a tela | Pausa a colônia e escurece |
| Configurações | 8 opções | 15 opções em quatro grupos |
| Tempo por câmara | Imediato no modelo | 24 dias de escavação, com tabela recalculada |

### Decisões registradas

- 25/12/2026: colônia de formigas escolhida entre 12 projetos.
- 26/12/2026: só avança com o screensaver ativo; limites por espaço, comida e idade; saúvas com jardim de fungo; abertura curta com a rainha; entrega única.
- 26/12/2026, versão 3: visual realista; quem implementa é o Claude; recomendações da revisão aceitas; serve a qualquer pessoa, com parâmetros; imagens do Nano Banana como referência.
- 26/12/2026: `Soldado.jpeg` e `Fungo.jpeg` incluídas como referências principais da formiga e do jardim; prova de realismo autorizada.
- 26/12/2026: prova de realismo pronta, em `Prova.exe` e na pasta `prova`.
- 26/12/2026: o Thiago aprovou o realismo e pediu duas correções, já feitas: o jeito de carregar a folha e as formigas travadas. Nome confirmado: "Formigueiro". A plaquinha mostra a espécie. A aranha fica, porque a colônia precisa de percalços, e quem quiser pode tirá-la.

- 26/12/2026: com o "pode começar" do Thiago, ficaram confirmados: opção de ritmo, com o natural como padrão; um agente por operária; a praga no jardim de fungo (*Escovopsis*) e as moscas forídeas que atacam as carregadeiras, com operárias pequenas de guarda sobre as folhas; e macro até 20×, em vez de 12×, para a formiga ficar do tamanho das referências.

O protótipo animado citado na versão 2 não foi encontrado. As imagens de `assets` ocupam o lugar dele.

## Anexo A: modelo da colônia

Modelo de jogo inspirado na biologia, não um modelo científico. Foi reproduzido do zero nesta revisão e bateu com a tabela da versão 2. Depois foi recalculado com 1.000 colônias, contando 24 dias de escavação por câmara e a nova regra da revoada. O movimento dos agentes não faz parte do teste.

Um passo por dia da colônia. `A` = operárias, `L` = larvas, `F` = fungo, `C` = câmaras de jardim.

```
início         A = 12, F = 40, C = 1
necessidade    N = 0,01·A + 0,02·L
folhas         H = min(A · 0,35 · 0,12 · coleta, oferta)
oferta         95 · estação · fatorEvento
estação        1 + 0,15 · cos(2π · (diaDoAno − 15) / 365)
fungo          F += 0,5·H·(1 − F / (100·C)) − 0,005·F − N     (mínimo 0)
reserva        R = F / N, em dias
fartura        f = limitar((R − 2) / 8, 0, 1)
postura        ovos = min(34 · vigor, 1 + 0,045·A) · f
vigor          1 até a semana 200; cai em linha reta até 0,15 na semana 240
crias          ovo 7 dias, larva 16, pupa 12
vida adulta    sorteio uniforme de 90 a 150 dias
fome           se F = 0, cada operária envelhece 1 dia a mais por dia
nova câmara    a obra começa se A ≥ 80 + 200·(C − 1), a partir da semana 3,
               uma por vez, até C = 12; C só aumenta quando a obra termina
sem rainha     sem ovos, envelhecimento 3×, perda natural do fungo 6×
```

- **Coleta:** 1 normalmente, 0,5 com aranha e 0,6 na seca.
- **Fator de evento na oferta:** 0,45 na seca e 1,4 com a folha gigante.
- **Eventos:** passados 21 dias do último, chance de 1/42 por dia, com peso igual entre os permitidos na estação e na configuração.
- **Revoada:** exige reserva acima de 8 dias, entre as semanas 60 e 200.
- **Calendário no simulador:** começa em um dia sorteado do ano e avança no ritmo de 45 horas de tela por semana.
- **Escavação no simulador:** 24 dias por câmara. No programa, é o tempo que as formigas levarem.
- **Jardim na plaquinha:** vigoroso com 6 dias de reserva ou mais, estável de 3 a 6, sofrendo abaixo de 3. Usar margem para não alternar a toda hora.

### Resultado de referência

| Semana | População (5% / mediana / 95%) | Câmaras |
|---|---|---|
| 8 | 43 / 44 / 44 | 1 |
| 12 | 80 / 93 / 93 | 1 |
| 20 | 198 / 227 / 235 | 2 |
| 30 | 431 / 499 / 541 | 3 |
| 40 | 896 / 1.055 / 1.173 | 5 |
| 60 | 2.294 / 2.544 / 2.717 | 11 |
| 100 | 2.233 / 2.798 / 3.209 | 12 |
| 150 | 2.308 / 2.768 / 3.177 | 12 |
| 220 | 2.051 / 2.496 / 2.898 | 12 |

### Variações testadas

Com 600 colônias em cada caso, nenhuma se extinguiu antes da rainha, nenhuma saiu da faixa de 1.000 a 4.000 operárias entre as semanas 60 e 200, e as medianas ficaram a até 12% da tabela da versão 2.

| Variação | Colônias com ao menos uma revoada |
|---|---|
| Padrão | 100% |
| Uso só de madrugada | 100% (era 0% com a regra antiga) |
| Uso de 3 horas por semana | 100% |
| Ritmo 2× | 100% |
| Ritmo 4×, uso leve / pesado | 99,8% / 99,7% |
| Sem aranha | 100% |

### Faixas de aceitação

Em pelo menos 200 colônias, com sementes diferentes:

- mediana da população a até 20% da tabela acima;
- entre as semanas 60 e 200, sempre de 1.000 a 4.000 operárias;
- nenhuma colônia extinta antes da morte da rainha;
- pelo menos uma revoada em 98% das colônias, inclusive com uso só de madrugada;
- ciclo completo entre 1.650 e 1.900 dias da colônia;
- os mesmos limites nos ritmos 2× e 4× e sem aranha.

## Anexo B: fontes

**Fotos usadas para conferir a anatomia**, só como referência de observação, sem uso no programa:
- *Atta sexdens*, operária, perfil e cabeça (AntWeb, CASENT0173816, foto de April Nobile, CC BY 4.0): https://commons.wikimedia.org/wiki/File:Atta_sexdens_casent0173816_profile_1.jpg
- *Atta sexdens*, operária grande, perfil (CASENT0173817, mesma autoria e licença): https://commons.wikimedia.org/wiki/File:Atta_sexdens_casent0173817_profile_1.jpg
- *Atta sexdens*, soldado, perfil (CASENT0173815, mesma autoria e licença): https://commons.wikimedia.org/wiki/File:Atta_sexdens_casent0173815_profile_1.jpg
- Rainha, operárias e jardim de fungo (Bianogr, CC BY-SA 4.0). O arquivo diz *Atta sexdens* e a descrição diz *Atta laevigata*; usada só para o aspecto geral do jardim e da rainha: https://commons.wikimedia.org/wiki/File:Col%C3%B4nia_de_Atta_sexdens.jpg

**Biologia**
- Rainha e crias no jardim de fungo: https://www.pubmed.gov/17757227/
- Profundidade da primeira câmara, 8 a 15 cm: https://biologico.agricultura.sp.gov.br/uploads/files/pdf/prosaf/apostilas/formigas_cortadeiras.pdf
- Maturidade do sauveiro real aos 38 meses: https://www.scielo.br/j/aseb/a/YLyZtpQ4vvpbCzsG38S9JZz/?lang=pt&format=html
- Revoada de setembro a dezembro: https://bio.ufpr.br/pragasplantas/wp-content/uploads/sites/12/2013/11/Treinamento-SENAR_-CombateFormigasCortadeiras.pdf
- Horário da revoada (*A. sexdens* a partir do meio-dia, por várias horas; *A. texana* antes do amanhecer), Moser e colegas, 2004: https://research.fs.usda.gov/treesearch/9853

**Windows**
- Tela e suspensão: https://github.com/MicrosoftDocs/win32/blob/docs/desktop-src/Power/system-sleep-criteria.md
- Contador inclui o tempo suspenso: https://github.com/MicrosoftDocs/win32/blob/docs/desktop-src/SysInfo/acquiring-high-resolution-time-stamps.md
- Relato sobre a tela bloqueada: https://www.elevenforum.com/t/impossible-to-use-your-own-screensaver-on-the-lock-screen.20919/post-389553

As fontes de biologia foram consultadas por resumos de busca, não pela leitura integral. Os comprimentos das castas combinam as escalas das fotos do AntWeb (operária grande e soldado) com proporções estimadas para jardineira e rainha.

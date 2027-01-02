# Formigueiro

Protetor de tela com uma colônia de saúvas-limão (*Atta sexdens*) em 3D. Ela cava, corta folhas, cultiva fungo, cria as filhas, envelhece e um dia acaba. A cada vez que o protetor liga, a colônia continua de onde parou.

![O ninho em corte, com os jardins de fungo](imagens/ninho.jpg)

![A trilha das cortadeiras, de perto](imagens/trilha.jpg)

## Visitar a colônia, sem instalar

Dê dois cliques em `Visitar.cmd`. Abre uma janela com o tempo parado, e ali o mouse não fecha nada:

- a roda do mouse aproxima, até uma formiga ficar grande na tela, e arrastar muda o lugar;
- **Ver a história** passa a vida da colônia em cerca de um minuto;
- **Livro das Colônias** guarda uma página de cada colônia que já viveu no computador;
- **Salvar imagem** grava a cena atual.

Antes de o protetor rodar pela primeira vez, a visita mostra uma colônia de exemplo.

## O que o computador precisa

| | Mínimo recomendado | Onde foi testado |
| --- | --- | --- |
| Windows | 11, ou 10 de 64 bits (versão 1903 ou mais nova) | 11 |
| Memória | 8 GB | 16 GB |
| Placa de vídeo | Compatível com DirectX 10 | GTX 1660 SUPER e RTX 3060 |

O mínimo é uma estimativa: ainda não testei em computador com 8 GB nem com vídeo integrado. Se a imagem ficar lenta, use a qualidade **Econômica**.

Num teste de 2 horas em Full HD, sem abrir janela, o programa usou em média 255 MB de memória, com picos curtos de até 468 MB.

## Instalar

1. Dê dois cliques em `Instalar.cmd`. Ele copia o programa e abre a pasta da cópia.
2. Nessa pasta, clique com o botão direito em `Formigueiro` e escolha **Instalar**. No Windows 11, pode estar em **Mostrar mais opções**.
3. Na janela que o Windows abrir, ajuste o tempo em **Aguardar** e clique em **OK**.

O instalador também põe **Visitar a colônia** no menu Iniciar.

Não precisa instalar mais nada. Em outro computador, copie `Instalar.cmd`, `Visitar.cmd` e `Formigueiro.scr` juntos.

Se o Windows mostrar "O Windows protegeu o seu PC", é porque o programa não tem assinatura digital: **Mais informações > Executar assim mesmo**. Em computador de empresa, fale com a equipe de TI antes de instalar: o programa de segurança pode bloquear a instalação e registrar um alerta.

## Como a colônia vive

- Ela só avança com o protetor na tela: 1 hora de tela vale 1 dia da colônia. É um raro caso em que deixar o computador parado rende trabalho.
- Com 45 horas de tela por semana, uma colônia dura uns 9 meses. Na semana 20 dela são umas 230 operárias; na 60, umas 2.500, cada uma com o próprio caminho.
- Tudo começa com uma rainha que pousa, perde as asas e cava. Os túneis e as câmaras só existem depois que as formigas tiram a terra, grão a grão, e cada colônia faz um desenho diferente.
- Chuva, seca, praga no fungo, moscas e uma aranha atrapalham de vez em quando. Uma folha enorme ajuda.
- Quando a rainha morre de velha, a colônia vai minguando. No fim, o protetor conta a história inteira, e na vez seguinte outra rainha chega.
- O sol e a lua seguem a hora da sua cidade, com a fase certa da lua. À noite a tela escurece aos poucos.

Tecla, clique ou movimento do mouse fecha o protetor.

## Personalizar

Na janela de proteção de tela do Windows, clique em **Configurações**. O padrão funciona sem mexer em nada, mas dá para:

- dar um nome à colônia, que aparece na plaquinha do jardim;
- acelerar o ritmo em 2 ou 4 vezes (a colônia vive mais depressa; o passo das formigas não muda);
- deixar a aranha de perto, só de longe ou fora da história;
- escolher entre a câmera de documentário, uma mais próxima e o plano aberto fixo;
- escolher a cidade e o quanto a tela escurece à noite;
- escolher o monitor da colônia e o que os outros mostram: nada, a mesma imagem ou a continuação da terra, sem o ninho;
- reduzir os movimentos da câmera;
- recomeçar a colônia. A atual vai para o Livro e não dá para voltar atrás.

### Se o seu monitor nunca apaga

Na tomada, o protetor mantém a tela ligada por até 8 horas. Depois a colônia para e a tela fica preta. O tempo e o que acontece no fim se mudam em **Tela e energia**. Na bateria, ele não segura a tela.

## Levar a colônia para outro computador

A colônia, as preferências e o Livro ficam em `%LOCALAPPDATA%\FormigueiroDados`. Com o protetor fechado, copie essa pasta para o mesmo lugar no outro computador. Cada usuário do Windows tem a sua.

O programa grava a cada 5 minutos e guarda cópias dos últimos dias. Se o arquivo principal estragar, ele usa a cópia mais nova que estiver inteira. O arquivo estragado não é apagado: fica na mesma pasta, com `estragado` ou `guardada` no nome.

## Se algo não funcionar

- **Imagem lenta ou ventoinha alta:** em **Configurações**, troque a **Qualidade** para **Econômica**. No automático, o programa já faz isso sozinho quando a placa de vídeo não acompanha.
- **"Outro programa está usando o arquivo da colônia":** um antivírus ou programa de cópia pode segurar o arquivo por um tempo. A colônia fica parada, sem gravar nada, e volta sozinha quando ele for solto.
- **O protetor não abriu ou fechou sozinho:** o motivo fica em `%LOCALAPPDATA%\FormigueiroDados\erros.txt`.
- **A colônia não cresce:** o Windows usa um protetor de tela por vez. Se outro estiver escolhido, ela espera.

O programa funciona sem internet, não envia dados e não tem som.

## Desinstalar

1. Escolha outro protetor de tela no Windows.
2. Apague a pasta `%LOCALAPPDATA%\Formigueiro` e o atalho **Visitar a colônia** do menu Iniciar.

A colônia continua guardada, e reinstalar o programa retoma do mesmo ponto. Para apagar também a história, exclua `%LOCALAPPDATA%\FormigueiroDados`. Não dá para recuperar depois.

## Mudar o código

O código está em `src`. Para gerar o `.scr` de novo, com o compilador que já vem no Windows:

    powershell -ExecutionPolicy Bypass -File build.ps1

Os testes rodam sem abrir janela. `testes\build-testes.ps1` gera o simulador em `testes\bin`, e ele mostra os comandos quando é aberto sem nada. Se `src\Cena.hlsl` mudar, o `build.ps1` avisa como preparar os shaders outra vez.

# Eu te dou a Lua

Protetor de tela do Thiago para a Wis. Numa ilhota que flutua no céu, ele promete a Lua de presente e passa dez noites tentando cumprir. Nenhum plano funciona, mas cada um deixa alguma coisa na ilha.

## Assistir cena a cena, sem instalar

Dê dois cliques em `Assistir cena a cena.cmd`. Abre uma janela com a lista de todas as cenas, um resumo de cada uma, pausa e tela cheia. Ali o mouse não fecha nada, e assistir não muda o ponto em que a história está.

Já os dois cliques em `Eu Te Dou a Lua.scr` mostram o protetor como ele vai aparecer: qualquer movimento do mouse fecha, e a história avança.

## Instalar

1. Dê dois cliques em `Instalar.cmd`. Ele copia o programa e abre a pasta da cópia.
2. Nessa pasta, clique com o botão direito em `Eu Te Dou a Lua` e escolha **Instalar**. No Windows 11, pode estar em **Mostrar mais opções**.
3. Na janela que o Windows abrir, ajuste o tempo em **Aguardar** e clique em **OK**.

Em computador de empresa, fale com a equipe de TI antes de instalar: o programa de segurança pode bloquear a instalação e registrar um alerta.

Funciona no Windows 10 (versão 1903 ou mais nova) e no Windows 11, sem instalar mais nada. Em outro computador, copie `Instalar.cmd` e `Eu Te Dou a Lua.scr` juntos. Se o Windows mostrar "O Windows protegeu o seu PC", é porque o programa não tem assinatura digital: **Mais informações > Executar assim mesmo**.

## Personalizar

Na janela de proteção de tela, clique em **Configurações**. Dá para:

- informar os aniversários e o dia do casal (com o ano, a ilha conta o tempo juntos);
- escrever os recados que chegam para a Wis de aviãozinho de papel;
- escolher uma cena e assistir com pausa;
- recomeçar a história.

## Como a história anda

- São 10 noites e um álbum final. Entre uma noite e outra há três cenas do dia a dia, sorteadas entre 15.
- Ela continua de onde parou. Uma cena interrompida recomeça do início na próxima vez.
- Depois do álbum, tudo recomeça e surge mais uma ilhota no céu.
- Têm cena própria: Natal (24 e 25/12), Ano-Novo (31/12 e 1º/1), Dia dos Namorados (12/6 e 14/2), São João (23 e 24/6), os dois aniversários e o dia do casal.
- Carnaval, Páscoa e Halloween mudam a decoração da ilha.

Qualquer tecla, clique ou movimento do mouse fecha o protetor.

## Desinstalar

Escolha outro protetor de tela no Windows e apague as pastas `%LOCALAPPDATA%\WisEThiago` (programa) e `%APPDATA%\WisEThiago` (datas, recados e ponto da história).

## Mudar o código

O código está em `src`. Para gerar o `.scr` de novo, sem instalar nada:

    powershell -ExecutionPolicy Bypass -File build.ps1

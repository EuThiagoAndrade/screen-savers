# screen-savers

Protetores de tela que eu fiz para Windows. Cada um tem história própria e continua de onde parou na próxima vez que a tela descansa.

![O ninho do Formigueiro em corte, com os túneis e os jardins de fungo](Formigueiro/imagens/ninho.jpg)

## Catálogo

| Protetor | O que aparece na tela | Como ver sem instalar | Situação |
| --- | --- | --- | --- |
| [Formigueiro](Formigueiro/LEIA-ME.md) | Uma colônia de saúvas em 3D. Ela cava, corta folhas, cultiva fungo, envelhece e, meses depois, dá lugar a outra. Só avança com o protetor na tela. | `Visitar.cmd` | Programa completo. Instalei e vi em tela cheia em 02/01/2027; só não revi assim os últimos ajustes do mesmo dia |
| [Eu Te Dou a Lua](Eu%20Te%20Dou%20a%20Lua/LEIA-ME.md) | Um presente meu para a Wis. Numa ilhota no céu, eu prometo a Lua e passo dez noites tentando cumprir. Tem álbum no final e cenas para datas especiais. | `Assistir cena a cena.cmd` | Pronto |

O nome de cada um leva ao guia completo: personalizar, resolver problemas e desinstalar.

## Como usar

O repositório guarda o código, e o programa (`.scr`) você gera no seu computador. O compilador já vem no Windows.

1. Nesta página, clique em **Code > Download ZIP** e extraia tudo.
2. Abra a pasta do protetor que você quer.
3. Clique com o botão direito num espaço vazio da pasta, escolha **Abrir no Terminal** (no Windows 10, segure Shift ao clicar e escolha a opção do PowerShell) e rode:

   ```powershell
   powershell -ExecutionPolicy Bypass -File build.ps1
   ```

   No fim aparece `Pronto:` e o caminho do `.scr`.
4. Para ver antes de instalar, abra o arquivo indicado no catálogo.
5. Para instalar, abra `Instalar.cmd`. Ele copia o programa e abre a pasta da cópia. Nessa pasta, clique com o botão direito no protetor, escolha **Instalar**, ajuste o tempo em **Aguardar** e clique em **OK**. Em computador de empresa, fale antes com a equipe de TI.

Se o Windows mostrar "O Windows protegeu o seu PC", é porque o programa não tem assinatura digital. Para continuar, clique em **Mais informações > Executar assim mesmo**.

O Windows usa um protetor de cada vez. Para trocar, instale o outro ou escolha na janela de proteção de tela.

## O que precisa

Windows 11, ou Windows 10 de 64 bits na versão 1903 ou mais nova.

Para o Formigueiro, que é em 3D, recomendo no mínimo 8 GB de memória e placa de vídeo compatível com DirectX 10. É uma estimativa: só testei no Windows 11, com placas GTX 1660 SUPER e RTX 3060. Os detalhes estão no [guia dele](Formigueiro/LEIA-ME.md#o-que-o-computador-precisa).

## Como o repositório está organizado

Cada protetor fica na própria pasta:

- `LEIA-ME.md`: o guia de quem usa;
- `Instalar.cmd`: copia o programa e abre a pasta da cópia;
- `build.ps1`: gera o `.scr`;
- `src`: o código;
- `assets`: as imagens de referência.

Na raiz, `scripts/verificar.ps1` gera os protetores e roda os testes sem abrir janela. O GitHub faz o mesmo a cada envio.

As regras para agentes de código estão em [AGENTS.md](AGENTS.md).

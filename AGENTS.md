# screen-savers: regras para agentes

Este arquivo é a única fonte de regras para qualquer agente de código: Claude Code, Codex, Gemini, Antigravity ou outro. `CLAUDE.md` e `GEMINI.md` só apontam para cá. Regras ou memória próprias de uma ferramenta não valem contra este arquivo. A instrução mais recente do responsável vale acima de tudo.

## O projeto

Coleção pública de protetores de tela para Windows, um por pasta. Cada pasta tem o guia de quem usa (`LEIA-ME.md`), o código (`src`), o `build.ps1` e o `Instalar.cmd`.

O briefing do Formigueiro está em `Formigueiro/colonia-de-sauvas.md`, e o plano, em `Formigueiro/prompt-colonia-de-sauvas.md`. Leia os dois antes de mexer nele.

## Começo e fim de sessão

- Ao começar, leia `STATE.md`: onde estamos e qual é o próximo passo. Confira o estado real (`git status`, branch atual) antes de alterar qualquer coisa.
- Ao terminar, atualize o `STATE.md`, em uma página no máximo.

## README em todo commit

O `README.md` da raiz é, na prática, o único arquivo que um visitante lê. Antes de **todo** commit, releia-o inteiro, não só a linha do que mudou, e confira:

1. **Catálogo:** todo protetor está lá, com descrição, forma de ver sem instalar e situação verdadeiras hoje.
2. **Como usar:** os passos funcionam para quem acabou de baixar o repositório, que não traz o `.scr`. Se `build.ps1`, `Instalar.cmd` ou o modo de ver mudou, teste os passos numa cópia limpa.
3. **O que não faz mais sentido:** corrija ou apague. Não deixe promessa do que não existe.
4. **O que dá para melhorar:** melhore no mesmo commit.

Se nada precisar mudar, diga isso ao entregar o commit. O texto é do Thiago, em primeira pessoa: frases curtas, fatos conferidos e nenhum tom de propaganda.

O GitHub mostra o README da `main`. Se o commit ficou em outra branch, avise que a página inicial ainda não mudou.

## Comandos

- Gerar um protetor, dentro da pasta dele: `powershell -ExecutionPolicy Bypass -File build.ps1`
- Gerar o simulador do Formigueiro, que testa sem abrir janela: `powershell -ExecutionPolicy Bypass -File Formigueiro/testes/build-testes.ps1`. O programa sai em `Formigueiro/testes/bin` e lista os comandos quando aberto sem argumentos.

## Cuidados

- Não versione `.scr` nem `.exe`.
- Não troque o protetor ativo no Windows: quem escolhe é o responsável.
- Teste em tela cheia atrapalha quem usa o computador. Prefira os testes sem janela e combine antes os outros.
- Não contorne nem desligue o antivírus.
- Não declare testado o que não foi executado.

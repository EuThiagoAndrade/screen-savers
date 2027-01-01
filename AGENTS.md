# screen-savers: regras para agentes

Este arquivo é a única fonte de regras para qualquer agente de código: Claude Code, Codex, Gemini, Antigravity ou outro. `CLAUDE.md` e `GEMINI.md` só apontam para cá. Regras ou memória próprias de uma ferramenta não valem contra este arquivo. A instrução mais recente do responsável vale acima de tudo.

## O projeto

Coleção pública de protetores de tela para Windows, um por pasta. Cada pasta tem o guia de quem usa (`LEIA-ME.md`), o código (`src`), o `build.ps1` e o `Instalar.cmd`.

O briefing do Formigueiro está em `Formigueiro/colonia-de-sauvas.md`, e o plano, em `Formigueiro/prompt-colonia-de-sauvas.md`. Leia os dois antes de mexer nele.

## Começo e fim de sessão

- Ao começar, leia `STATE.md`: onde estamos e qual é o próximo passo. O responsável alterna entre dois computadores: rode `git fetch` e confira o estado real (`git status`, branch atual) antes de alterar qualquer coisa.
- Em cada cópia nova do repositório, ligue as travas uma vez: `git config core.hooksPath .githooks`.
- Ao terminar, atualize o `STATE.md`, em uma página no máximo.

## Níveis de risco

Governança adaptada do `terra-sinal` e do `minhas-skills`, para quem trabalha sozinho num repositório público. Diga o nível ao começar. Na dúvida, suba um nível e explique por quê.

| Nível | O que entra | Como vai para a `main` | Aprovação do responsável |
| --- | --- | --- | --- |
| 0 | Textos, guias, imagens de documentação, `STATE.md` | Commit direto | Não |
| 1 | Cena, visual, correção, desempenho, teste novo | Branch curta e `git merge --no-ff`, com a verificação completa passando | Não |
| 2 | Lista abaixo | PR, com revisão de outra IA e a verificação passando no GitHub | Sim, antes do merge |

Sempre nível 2:

- instalador e tudo que mexe no Windows de quem usa: registro, energia, atalhos, arquivos fora da pasta do protetor;
- formato da colônia salva e das preferências: um erro pode apagar meses de história;
- acesso à internet ou dependência externa;
- primeira publicação de um protetor na `main` e distribuição de `.scr` pronto;
- estas regras, `.githooks`, `.github`, `.gitleaks.toml` e `scripts/verificar.ps1`;
- PR de outra pessoa. Leia o código antes de executar qualquer coisa dele.

Na revisão do nível 2, outra ferramenta ou outro modelo, em sessão nova, lê o PR e comenta nele, sem alterar código. O autor responde a cada ponto: corrige ou recusa com motivo. Uma rodada basta; o que ficar sem acordo, o responsável decide.

### Quando o pedido for "revise"

Vale também para "continue a revisão". Não pergunte qual é o PR nem o foco: o repositório diz.

1. Ache o PR com `gh pr list`. Se houver mais de um aberto, siga o que o `STATE.md` aponta como próximo passo. Se não houver nenhum, avise e pare.
2. Se foi a sua ferramenta com o seu modelo que escreveu o PR, avise e pare: ninguém revisa o próprio trabalho.
3. Leia a descrição, os comentários que já existem e `git diff origin/main...origin/<branch>`. Não altere arquivos, não faça commit nem troque de branch, e não abra nem instale protetor.
4. Publique um único comentário no PR, em português, assinado com a ferramenta e o modelo. Cada achado traz gravidade (crítico, importante ou menor), arquivo e linha, como o erro acontece e a correção sugerida. Separe o que foi confirmado no código do que é suspeita. Se nada grave aparecer, diga isso.

## Git e como desfazer

- A `main` nunca é reescrita: nada de `push --force`, nem de `rebase` ou `--amend` do que já foi enviado. O GitHub e o hook `pre-push` bloqueiam. Não contorne as travas com `--no-verify`.
- Desfazer é `git revert <commit>`. Para um merge inteiro, `git revert -m 1 <commit-do-merge>`.
- Envie ao GitHub depois de cada commit ou merge na `main`: é a cópia de segurança e o caminho até o outro computador.
- Se a verificação falhar no GitHub depois de um envio à `main`, corrija ou reverta antes de seguir.
- Branch que já entrou na `main` é apagada com `git branch -d`, nunca com `-D`.
- Mensagens no formato `tipo(escopo): resumo`, com `tipo` entre `feat`, `fix`, `docs`, `test`, `refactor`, `chore` e `sec`.
- O repositório é público: nada de senha, chave, `.env` real, dado pessoal ou caminho pessoal de computador em arquivos, commits ou PRs.

## README em todo commit

O `README.md` da raiz é, na prática, o único arquivo que um visitante lê. Antes de **todo** commit, releia-o inteiro, não só a linha do que mudou, e confira:

1. **Catálogo:** todo protetor está lá, com descrição, forma de ver sem instalar e situação verdadeiras hoje.
2. **Como usar:** os passos funcionam para quem acabou de baixar o repositório, que não traz o `.scr`. Se `build.ps1`, `Instalar.cmd` ou o modo de ver mudou, teste os passos numa cópia limpa.
3. **O que não faz mais sentido:** corrija ou apague. Não deixe promessa do que não existe.
4. **O que dá para melhorar:** melhore no mesmo commit.

Se nada precisar mudar, diga isso ao entregar o commit. O texto é do Thiago, em primeira pessoa: frases curtas, fatos conferidos e nenhum tom de propaganda.

O GitHub mostra o README da `main`. Se o commit ficou em outra branch, avise que a página inicial ainda não mudou.

## Comandos

- Verificação completa, que gera os protetores e roda os testes sem janela: `powershell -ExecutionPolicy Bypass -File scripts/verificar.ps1`
- Gerar um protetor, dentro da pasta dele: `powershell -ExecutionPolicy Bypass -File build.ps1`
- Gerar o simulador do Formigueiro, que testa sem abrir janela: `powershell -ExecutionPolicy Bypass -File Formigueiro/testes/build-testes.ps1`. O programa sai em `Formigueiro/testes/bin` e lista os comandos quando aberto sem argumentos.

## Cuidados

- Não versione `.scr` nem `.exe`.
- Não troque o protetor ativo no Windows: quem escolhe é o responsável.
- Teste em tela cheia atrapalha quem usa o computador. Prefira os testes sem janela e combine antes os outros.
- Não contorne nem desligue o antivírus.
- Não declare testado o que não foi executado.

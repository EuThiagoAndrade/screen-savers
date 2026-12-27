# screen-savers

Coleção pessoal de protetores de tela (screensavers) para Windows.

## Catálogo

| Pasta | Descrição | Status |
| --- | --- | --- |
| [`Eu Te Dou a Lua`](./Eu%20Te%20Dou%20a%20Lua) | Protetor de tela do Thiago para a Wis — uma história em 10 noites + álbum final em uma ilhota flutuante, com datas especiais. | Pronto |
| [`Formigueiro`](./Formigueiro) | Colônia de saúvas em 3D que cresce só enquanto o protetor está na tela: cava, cultiva fungo, envelhece e, meses depois, dá lugar a outra. | Pronto |

## Como usar

Os binários compilados (`*.scr`) não são versionados no Git. Para gerar o `.scr` de um screensaver que usa PowerShell, entre na pasta do projeto e rode:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Consulte o `LEIA-ME.md` dentro de cada subpasta para instruções específicas de instalação, personalização e compilação.

## Organização

- Cada screensaver fica em sua própria subpasta na raiz.
- Versões prontas para instalação (`.scr` + `Instalar.cmd`) podem ser anexadas como **Releases** neste repositório.
- Sugestão para mensagens de commit: `feat(nome-do-screensaver): descrição`.

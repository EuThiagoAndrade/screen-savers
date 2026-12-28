# Onde estamos

Atualizado em 27/12/2026, à noite.

## Situação

- **Eu Te Dou a Lua:** pronto.
- **Formigueiro:** programa completo, na branch `formigueiro`. Falta terminar os testes abaixo. A `main` ainda não tem o Formigueiro.

## Próximos passos, em ordem

1. **Repetir o teste de memória de 2 horas.** Foi parado aos 32 minutos, a pedido do responsável. Comandos na seção seguinte.
2. **Decidir sobre a memória.** A meta é 400 MB. No trecho feito, a média foi 183 MB, com uma medição de 434 MB aos 155 s. Se o teste completo mostrar mais picos, corrigir antes de instalar.
3. **Testar no Windows, com o responsável e o computador livre (cerca de 2 horas):** instalar com `Instalar.cmd`, 60 minutos em tela cheia, fechar e reabrir para ver se a colônia continua, `powercfg /requests` como administrador e Win+L.
4. **Levar para a `main` por PR.** O GitHub exige uma aprovação de outra conta e a análise `Analyze (csharp)`. O responsável precisa decidir se mantém a exigência de aprovação.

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

## O que já se sabe da memória

- Não há vazamento: em 2 horas, o uso em repouso ficou perto de 305 MB do início ao fim (versão anterior à correção).
- Os picos, de até 830 MB, vinham de lixo do .NET ao esculpir o terreno na troca de cena. O commit `fa32ff8` corrigiu a causa.
- Medições a cada 10 minutos escondem os picos.
- Os números dependem da placa de vídeo. Os daqui são de uma RTX 3060.

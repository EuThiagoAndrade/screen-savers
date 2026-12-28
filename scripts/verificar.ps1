# Gera os protetores e roda os testes sem janela. Leva cerca de um minuto. Não instala nada nem troca os .scr das pastas.
# O GitHub roda este mesmo arquivo a cada envio e a cada PR.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
$temp = Join-Path ([IO.Path]::GetTempPath()) ('verificar-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $temp | Out-Null
$falhas = @()
try {
  foreach ($build in Get-ChildItem $raiz -Directory | ForEach-Object { Join-Path $_.FullName 'build.ps1' } | Where-Object { Test-Path $_ }) {
    $nome = Split-Path (Split-Path $build -Parent) -Leaf
    Write-Output "== Gerar $nome"
    & powershell -NoProfile -ExecutionPolicy Bypass -File $build (Join-Path $temp "$nome.scr")
    if ($LASTEXITCODE -ne 0) { $falhas += "gerar $nome" }
  }

  Write-Output '== Gerar o simulador do Formigueiro'
  $saida = & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $raiz 'Formigueiro\testes\build-testes.ps1')
  $gerou = $LASTEXITCODE -eq 0; $saida
  if (-not $gerou) { $falhas += 'gerar o simulador' } else {
    $sim = ($saida | Where-Object { $_ -like 'Pronto: *' } | Select-Object -Last 1).Substring(8)
    # Independentes entre si, por isso rodam ao mesmo tempo.
    $testes = foreach ($t in 'estado', 'economia 200', 'planos 60', 'ceu') {
      $log = Join-Path $temp ($t.Replace(' ', '-') + '.txt')
      $p = Start-Process $sim -ArgumentList $t -PassThru -NoNewWindow -RedirectStandardOutput $log -RedirectStandardError "$log.erro"
      $null = $p.Handle # sem isto, o PowerShell 5.1 perde o código de saída
      [pscustomobject]@{ Nome = $t; Processo = $p; Log = $log }
    }
    foreach ($t in $testes) {
      if (-not $t.Processo.WaitForExit(300000)) { $t.Processo.Kill(); $t.Processo.WaitForExit(); $falhas += "$($t.Nome) (passou de 5 minutos)" }
      elseif ($t.Processo.ExitCode -ne 0) { $falhas += $t.Nome }
      Write-Output "== $($t.Nome)"
      Get-Content $t.Log, "$($t.Log).erro" -Encoding UTF8
    }
  }
} finally { Remove-Item $temp -Recurse -Force -ErrorAction SilentlyContinue }
if ($falhas) { Write-Output "FALHOU: $($falhas -join '; ')"; exit 1 }
Write-Output 'Tudo certo.'

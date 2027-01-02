# Compila o Simulador.exe, que testa a colônia e grava imagens sem abrir janela. Não instala nada.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
# Cada compilacao grava um arquivo novo em testes/bin: o antivirus pode ainda estar lendo o anterior, e nao vale a pena esperar.
$bin = Join-Path $PSScriptRoot 'bin'; New-Item -ItemType Directory -Force $bin | Out-Null
Get-ChildItem $bin -Filter 'Simulador-*.exe' | Sort-Object LastWriteTime -Descending | Select-Object -Skip 1 | Remove-Item -Force -ErrorAction SilentlyContinue
$saida = Join-Path $bin ('Simulador-' + (Get-Date -Format 'HHmmssff') + '.exe')
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$opcoes = @('-nologo', '-target:exe', '-unsafe', '-optimize+', '-codepage:65001', '-platform:x64', '-define:SIMULADOR', "-out:$saida", "-lib:$fw\WPF",
  '-r:PresentationCore.dll', '-r:PresentationFramework.dll', '-r:WindowsBase.dll', '-r:System.Xaml.dll', '-r:WindowsFormsIntegration.dll', '-r:System.Drawing.dll', '-r:System.Windows.Forms.dll',
  "-win32manifest:$raiz\src\app.manifest", "-win32icon:$raiz\src\icone.ico")
foreach ($pasta in 'texturas', 'preparado') { Get-ChildItem "$raiz\src\$pasta" -File -ErrorAction SilentlyContinue | ForEach-Object { $opcoes += "-resource:$($_.FullName),$($_.Name)" } }
$opcoes += "-resource:$raiz\src\Cena.hlsl,Cena.hlsl", "-resource:$raiz\src\icone.ico,icone.ico"
$fontes = @(Get-ChildItem "$raiz\src" -Filter *.cs | Where-Object { $_.Name -ne 'Programa.cs' } | ForEach-Object { $_.FullName }) + @(Get-ChildItem "$raiz\testes" -Filter *.cs | ForEach-Object { $_.FullName })
& "$fw\csc.exe" $opcoes $fontes
if ($LASTEXITCODE -ne 0) { throw 'A compilacao falhou.' }
Write-Output "Pronto: $saida"

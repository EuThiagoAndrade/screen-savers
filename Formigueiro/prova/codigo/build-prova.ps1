# Compila a prova de realismo com o compilador C# que já vem no Windows. Não instala nada.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$opcoes = @('-nologo', '-target:winexe', '-unsafe', '-optimize+', '-codepage:65001', '-platform:x64', "-out:$raiz\Prova.exe", '-r:System.Drawing.dll', '-r:System.Windows.Forms.dll',
  "-win32manifest:$raiz\src\app.manifest", "-win32icon:$raiz\src\icone.ico", "-resource:$raiz\src\Cena.hlsl,Cena.hlsl")
Get-ChildItem "$raiz\src\texturas" -Filter *.jpg | ForEach-Object { $opcoes += "-resource:$($_.FullName),$($_.Name)" }
$fontes = @(Get-ChildItem "$raiz\src" -Filter *.cs | ForEach-Object { $_.FullName }) + "$raiz\testes\Prova.cs" + "$raiz\testes\Janela.cs" + "$raiz\testes\Identidade.cs"
& "$fw\csc.exe" $opcoes $fontes
if ($LASTEXITCODE -ne 0) { throw 'A compilacao falhou.' }
Write-Output "Pronto: $raiz\Prova.exe"

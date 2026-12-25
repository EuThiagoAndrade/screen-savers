# Compila o protetor de tela com o compilador C# que já vem no Windows. Não instala nada.
$ErrorActionPreference = 'Stop'
$raiz = $PSScriptRoot
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path $fw)) { $fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$saida = if ($args.Count -gt 0) { $args[0] } else { Join-Path $raiz 'Eu Te Dou a Lua.scr' }
# compila num temporário: o compilador exige acesso exclusivo e o antivírus costuma manter o arquivo final aberto para leitura
$temp = Join-Path ([IO.Path]::GetTempPath()) ("wis-thiago-{0}.exe" -f [Guid]::NewGuid().ToString('N'))
$fontes = Get-ChildItem (Join-Path $raiz 'src') -Filter *.cs | ForEach-Object { $_.FullName }
$opcoes = @('-nologo', '-target:winexe', '-optimize+', '-codepage:65001', '-platform:anycpu', '-nowarn:0649', "-out:$temp", "-lib:$fw\WPF",
  '-r:PresentationCore.dll', '-r:PresentationFramework.dll', '-r:WindowsBase.dll', '-r:System.Xaml.dll', '-r:System.Windows.Forms.dll', '-r:System.Drawing.dll',
  "-win32manifest:$raiz\src\app.manifest")
if (Test-Path "$raiz\src\icone.ico") { $opcoes += "-win32icon:$raiz\src\icone.ico" }
Get-ChildItem (Join-Path $raiz 'src\album') -Filter *.jpg -ErrorAction SilentlyContinue | ForEach-Object { $opcoes += "-resource:$($_.FullName),$($_.Name)" }
& "$fw\csc.exe" $opcoes $fontes
if ($LASTEXITCODE -ne 0) { throw 'A compilacao falhou.' }
try {
  $bytes = [IO.File]::ReadAllBytes($temp)
  $destino = [IO.File]::Open($saida, 'OpenOrCreate', 'Write', 'ReadWrite')
  try { $destino.SetLength(0); $destino.Write($bytes, 0, $bytes.Length) } finally { $destino.Close() }
} finally { Remove-Item $temp -Force -ErrorAction SilentlyContinue }
Write-Output "Pronto: $saida ($($bytes.Length) bytes)"

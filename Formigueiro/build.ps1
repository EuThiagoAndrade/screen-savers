# Compila o protetor de tela com o compilador C# que já vem no Windows. Não instala nada.
$ErrorActionPreference = 'Stop'
$raiz = $PSScriptRoot
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path "$fw\csc.exe")) { throw 'Falta o compilador do .NET Framework 4.8 de 64 bits, que vem com o Windows 10 e 11.' }
$saida = if ($args.Count -gt 0) { $args[0] } else { Join-Path $raiz 'Formigueiro.scr' }
# compila num temporário: o compilador exige acesso exclusivo e o antivírus costuma manter o arquivo final aberto para leitura
$temp = Join-Path ([IO.Path]::GetTempPath()) ("formigueiro-{0}.exe" -f [Guid]::NewGuid().ToString('N'))
$fontes = Get-ChildItem (Join-Path $raiz 'src') -Filter *.cs | ForEach-Object { $_.FullName }
$opcoes = @('-nologo', '-target:winexe', '-unsafe', '-optimize+', '-codepage:65001', '-platform:x64', '-nowarn:0649', "-out:$temp", "-lib:$fw\WPF",
  '-r:PresentationCore.dll', '-r:PresentationFramework.dll', '-r:WindowsBase.dll', '-r:System.Xaml.dll', '-r:WindowsFormsIntegration.dll', '-r:System.Windows.Forms.dll', '-r:System.Drawing.dll',
  '-r:UIAutomationProvider.dll', '-r:UIAutomationTypes.dll', "-win32manifest:$raiz\src\app.manifest", "-win32icon:$raiz\src\icone.ico", "-resource:$raiz\src\icone.ico,icone.ico", "-resource:$raiz\src\Cena.hlsl,Cena.hlsl")
foreach ($pasta in 'texturas', 'preparado') { Get-ChildItem (Join-Path $raiz "src\$pasta") -File | ForEach-Object { $opcoes += "-resource:$($_.FullName),$($_.Name)" } }
& "$fw\csc.exe" $opcoes $fontes
if ($LASTEXITCODE -ne 0) { throw 'A compilacao falhou.' }
try {
  # os shaders embutidos precisam ser do Cena.hlsl atual; sem isso o programa funciona, mas demora a abrir
  $confere = Start-Process $temp -ArgumentList '/conferir' -Wait -PassThru -WindowStyle Hidden
  if ($confere.ExitCode -ne 0) { throw 'Os shaders de src\preparado estao velhos. Rode testes\build-testes.ps1 e depois o Simulador com: preparar src\preparado' }
  $bytes = [IO.File]::ReadAllBytes($temp)
  $destino = [IO.File]::Open($saida, 'OpenOrCreate', 'Write', 'ReadWrite')
  try { $destino.SetLength(0); $destino.Write($bytes, 0, $bytes.Length) } finally { $destino.Close() }
} finally { Remove-Item $temp -Force -ErrorAction SilentlyContinue }
Write-Output "Pronto: $saida ($([math]::Round($bytes.Length / 1MB, 1)) MB)"

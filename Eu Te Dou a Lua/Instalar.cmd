@echo off
title Wis ^& Thiago - Eu te dou a Lua
set "ORIGEM=%~dp0Eu Te Dou a Lua.scr"
set "PASTA=%LOCALAPPDATA%\WisEThiago"
set "DESTINO=%PASTA%\Eu Te Dou a Lua.scr"

if not exist "%ORIGEM%" goto falta
if not exist "%PASTA%" mkdir "%PASTA%"
copy /y "%ORIGEM%" "%DESTINO%" >nul
if errorlevel 1 goto falhou

echo Pronto. O Windows vai abrir a janela do protetor de tela, com ele escolhido.
echo Ajuste o tempo em "Aguardar" e clique em OK.
rem O caminho vai sem aspas de proposito: o Windows espera assim, mesmo com espacos.
start "" "%SystemRoot%\System32\rundll32.exe" desk.cpl,InstallScreenSaver %DESTINO%
exit /b 0

:falta
echo Falta o arquivo Eu Te Dou a Lua.scr ao lado deste instalador.
pause
exit /b 1

:falhou
echo A copia para "%PASTA%" falhou. Feche o protetor de tela e tente de novo.
pause
exit /b 1

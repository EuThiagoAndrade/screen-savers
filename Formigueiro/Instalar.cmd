@echo off
title Formigueiro
set "ORIGEM=%~dp0Formigueiro.scr"
set "PASTA=%LOCALAPPDATA%\Formigueiro"
set "DESTINO=%PASTA%\Formigueiro.scr"

if not exist "%ORIGEM%" goto falta
if not exist "%PASTA%" mkdir "%PASTA%"
copy /y "%ORIGEM%" "%DESTINO%" >nul
if errorlevel 1 goto falhou
rem O mesmo programa, com outro nome, abre a visita. Um atalho para .scr perderia o argumento.
copy /y "%ORIGEM%" "%PASTA%\Visitar.exe" >nul
if errorlevel 1 goto falhou
"%PASTA%\Visitar.exe" /atalho

echo Pronto. O Windows vai abrir a janela do protetor de tela, com o Formigueiro escolhido.
echo Ajuste o tempo em "Aguardar" e clique em OK.
rem O caminho vai sem aspas de proposito: o Windows espera assim, mesmo com espacos.
start "" "%SystemRoot%\System32\rundll32.exe" desk.cpl,InstallScreenSaver %DESTINO%
exit /b 0

:falta
echo Falta o arquivo Formigueiro.scr ao lado deste instalador.
pause
exit /b 1

:falhou
echo A copia para "%PASTA%" falhou. Feche o protetor de tela e a janela da visita e tente de novo.
pause
exit /b 1

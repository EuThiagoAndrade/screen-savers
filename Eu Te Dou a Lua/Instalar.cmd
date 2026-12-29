@echo off
title Wis ^& Thiago - Eu te dou a Lua
set "ORIGEM=%~dp0Eu Te Dou a Lua.scr"
set "PASTA=%LOCALAPPDATA%\WisEThiago"
set "DESTINO=%PASTA%\Eu Te Dou a Lua.scr"

if not exist "%ORIGEM%" goto falta
if not exist "%PASTA%" mkdir "%PASTA%"
copy /y "%ORIGEM%" "%DESTINO%" >nul
if errorlevel 1 goto falhou

rem O instalador so copia. A escolha do protetor fica com a pessoa, pelo menu do Windows:
rem se ele abrir a janela sozinho, programas de seguranca podem trata-lo como ataque.
echo Pronto, o programa foi copiado. Falta escolher o protetor no Windows:
echo.
echo   1. Na pasta que vai abrir, clique com o botao direito em "Eu Te Dou a Lua".
echo   2. Escolha Instalar. No Windows 11, pode estar em "Mostrar mais opcoes".
echo   3. Ajuste o tempo em "Aguardar" e clique em OK.
echo.
echo Em computador de empresa, fale antes com a equipe de TI.
start "" "%PASTA%"
pause
exit /b 0

:falta
echo Falta o arquivo Eu Te Dou a Lua.scr ao lado deste instalador.
pause
exit /b 1

:falhou
echo A copia para "%PASTA%" falhou. Feche o protetor de tela e tente de novo.
pause
exit /b 1

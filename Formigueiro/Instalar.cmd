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
set "ATALHO=sim"
start "" /wait "%PASTA%\Visitar.exe" /atalho
if not "%errorlevel%"=="0" set "ATALHO=nao"

rem O instalador so copia. A escolha do protetor fica com a pessoa, pelo menu do Windows:
rem se ele abrir a janela sozinho, programas de seguranca podem trata-lo como ataque.
echo Pronto, o programa foi copiado. Falta escolher o protetor no Windows:
echo.
echo   1. Na pasta que vai abrir, clique com o botao direito em "Formigueiro".
echo   2. Escolha Instalar. No Windows 11, pode estar em "Mostrar mais opcoes".
echo   3. Ajuste o tempo em "Aguardar" e clique em OK.
echo.
if "%ATALHO%"=="sim" goto pronto
echo O atalho "Visitar a colonia" nao entrou no menu Iniciar. O protetor funciona mesmo assim.
echo Para visitar, abra o arquivo Visitar na pasta que vai abrir.
echo.
:pronto
echo Em computador de empresa, fale antes com a equipe de TI.
start "" "%PASTA%"
pause
exit /b 0

:falta
echo Falta o arquivo Formigueiro.scr ao lado deste instalador.
pause
exit /b 1

:falhou
echo A copia para "%PASTA%" falhou. Feche o protetor de tela e a janela da visita e tente de novo.
pause
exit /b 1

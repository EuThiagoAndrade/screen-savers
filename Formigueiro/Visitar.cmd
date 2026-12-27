@echo off
if not exist "%~dp0Formigueiro.scr" (
  echo Falta o arquivo Formigueiro.scr ao lado deste.
  pause
  exit /b 1
)
start "" "%~dp0Formigueiro.scr" /visitar

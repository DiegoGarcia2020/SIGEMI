@echo off
rem Cambia la contrasena del Administrador de SIGEMI si se perdio (A5, DA-08).
rem Pide permiso de administrador de Windows.
powershell -NoProfile -Command "Start-Process -FilePath '%~dp0SIGEMI.exe' -ArgumentList '--recuperar-administrador' -Verb RunAs"

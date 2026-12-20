@echo off
setlocal
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /out:Tests.exe CoreAudio.cs Model.cs Switch.cs Preferences.cs Language.cs Colors.cs Draw.cs Menu.cs Tests.cs || exit /b 1
Tests.exe || exit /b 1
Tests.exe read || exit /b 1

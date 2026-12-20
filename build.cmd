@echo off
setlocal
cd /d "%~dp0"
set "cs=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%cs%" /nologo /out:MakeIcon.exe MakeIcon.cs || exit /b 1
MakeIcon.exe || exit /b 1
"%cs%" /nologo /target:winexe /optimize+ /win32manifest:app.manifest /win32icon:cyberoutlect.ico /resource:cyberoutlect.ico,cyberoutlect.ico /out:cyberoutlect.exe CoreAudio.cs Model.cs Switch.cs Preferences.cs Language.cs Colors.cs Draw.cs Menu.cs Program.cs || exit /b 1

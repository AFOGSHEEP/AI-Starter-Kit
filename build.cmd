@echo off
cd /d "%~dp0"
if not exist dist mkdir dist
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /optimize+ /out:dist\AI-Starter-Kit.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll src\Lab.cs src\Desk.cs src\Intro.cs
exit /b %errorlevel%

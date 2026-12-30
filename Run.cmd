@echo off
cd /d "%~dp0.."
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /target:exe /out:Checks.exe /main:Checks /r:System.Web.Extensions.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Core.dll *.cs Tests\Checks.cs
if errorlevel 1 exit /b 1
Checks.exe
pause

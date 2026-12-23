@echo off
setlocal
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "md=%SystemRoot%\System32\WinMetadata"
set "options=/target:winexe /out:..\ClickBadge.exe"
if /I "%~1"=="test" set "options=/define:TEST /target:exe /out:..\tests\SortTests.exe /main:SortTests ..\tests\SortTests.cs ..\tests\OcrTests.cs"
"%fx%\csc.exe" /nologo /platform:x64 /optimize+ /codepage:65001 /win32manifest:app.manifest /win32icon:ClickBadge.ico /resource:ClickBadge.ico,ClickBadge.ico /resource:..\LICENSE,ClickBadge.License %options% /r:"%fx%\System.Security.dll" /r:"%fx%\System.Runtime.dll" /r:"%fx%\System.Runtime.WindowsRuntime.dll" /r:"%fx%\System.Runtime.InteropServices.WindowsRuntime.dll" /r:"%fx%\WPF\UIAutomationClient.dll" /r:"%fx%\WPF\UIAutomationTypes.dll" /r:"%fx%\WPF\WindowsBase.dll" /r:"%md%\Windows.Security.winmd" /r:"%md%\Windows.Media.winmd" /r:"%md%\Windows.Globalization.winmd" /r:"%md%\Windows.Graphics.winmd" /r:"%md%\Windows.Foundation.winmd" /r:"%md%\Windows.Storage.winmd" /r:"%md%\Windows.System.winmd" *.cs
exit /b %errorlevel%

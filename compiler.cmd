@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "res=%TEMP%\FrameGeneration-%RANDOM%-%RANDOM%.resources"
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $r=New-Object System.Resources.ResourceWriter($env:res); try {foreach($f in 'art/EncreFR.ttf','art/paper.png','art/OFL.txt'){$r.AddResource($f.ToLowerInvariant(),[IO.File]::OpenRead((Join-Path $pwd $f)),$true)}} finally {$r.Dispose()}"
if errorlevel 1 goto done
"%fx%\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /debug- ^
 /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Management.dll ^
 /r:System.Xaml.dll /r:"%fx%\WPF\WindowsBase.dll" /r:"%fx%\WPF\PresentationFramework.dll" /r:"%fx%\WPF\PresentationCore.dll" ^
 /resource:"%res%","frame generation but better.g.resources" /resource:Interface.xaml,Interface.xaml ^
 /win32icon:frames.ico /out:"frame generation but better.exe" Setup.cs Interface.cs Language.cs
:done
set "result=%ERRORLEVEL%"
if exist "%res%" del /q "%res%"
popd
exit /b %result%

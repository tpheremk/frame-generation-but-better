@echo off
setlocal
set "archives="
if not "%~1"=="" set "archives=%~f1"
pushd "%~dp0.." || exit /b 1
set "test=%TEMP%\profile-tests-%RANDOM%-%RANDOM%.exe"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /out:"%test%" Setup.cs Language.cs tests\Profiles.cs
if errorlevel 1 goto done
if defined archives ("%test%" "%archives%") else ("%test%")
:done
set "result=%ERRORLEVEL%"
if exist "%test%" del /q "%test%"
popd
exit /b %result%

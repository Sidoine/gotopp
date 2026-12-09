@echo off
dotnet run --project "%~dp0GotoSharp\GotoSharp.csproj" --verbosity quiet --no-launch-profile -- %*
exit /b %ERRORLEVEL%

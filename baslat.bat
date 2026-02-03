@echo off
cd /d "%~dp0"
dotnet restore >nul 2>&1
start http://localhost:5044
dotnet run

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
dotnet run --project .\Lab11_DatasetAnalysis\Lab11_DatasetAnalysis.csproj

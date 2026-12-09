$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
dotnet run --project .\Lab15_DatasetAnalysis\Lab15_DatasetAnalysis.csproj

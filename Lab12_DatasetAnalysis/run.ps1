$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
dotnet run --project .\Lab12_DatasetAnalysis\Lab12_DatasetAnalysis.csproj

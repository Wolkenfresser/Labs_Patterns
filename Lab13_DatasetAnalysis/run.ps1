$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
dotnet run --project .\Lab13_DatasetAnalysis\Lab13_DatasetAnalysis.csproj

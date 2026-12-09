$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
dotnet run --project .\Lab14_DatasetAnalysis\Lab14_DatasetAnalysis.csproj

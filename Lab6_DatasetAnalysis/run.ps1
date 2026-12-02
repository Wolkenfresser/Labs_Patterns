$ErrorActionPreference = 'Stop'
dotnet run --project "$PSScriptRoot/Lab6_DatasetAnalysis.csproj"
if ($LASTEXITCODE -ne 0) {
    throw "Программа завершилась с кодом $LASTEXITCODE"
}

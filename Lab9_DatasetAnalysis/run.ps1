$ErrorActionPreference = 'Stop'
dotnet run --project "$PSScriptRoot/Lab9_DatasetAnalysis.csproj"
if ($LASTEXITCODE -ne 0) {
    throw "Программа завершилась с кодом $LASTEXITCODE"
}

$ErrorActionPreference = 'Stop'
dotnet run --project "$PSScriptRoot/Lab8_DatasetAnalysis.csproj"
if ($LASTEXITCODE -ne 0) {
    throw "Программа завершилась с кодом $LASTEXITCODE"
}

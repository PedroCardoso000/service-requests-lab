param([switch]$Coverage)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $projetos = @('ServiceRequests.UnitTests', 'ServiceRequests.IntegrationTests')
    foreach ($projeto in $projetos) {
        $argumentos = @('test', "tests/$projeto/$projeto.csproj", '--logger', "trx;LogFileName=$projeto.trx", '--results-directory', 'artifacts/test-results')
        if ($Coverage) {
            $argumentos += @('/p:CollectCoverage=true', "/p:CoverletOutput=../../artifacts/coverage/$projeto/", '/p:CoverletOutputFormat=opencover', '/p:ExcludeByFile=**/Persistencia/Migracoes/*.cs')
        }
        & dotnet @argumentos
        if ($LASTEXITCODE -ne 0) { throw "Testes falharam: $projeto. Consulte artifacts/test-results." }
    }
} finally { Pop-Location }

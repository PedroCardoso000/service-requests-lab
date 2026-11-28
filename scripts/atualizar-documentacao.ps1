# Copia apenas arquivos C# das quatro camadas para o guia offline.
# Os textos explicativos e os cenários continuam sendo revisados em docs/assets/fluxos.js.
$ErrorActionPreference = 'Stop'
$raizProjeto = Split-Path $PSScriptRoot -Parent
$fontes = [ordered]@{}
$projetos = @('ServiceRequests.Core', 'ServiceRequests.UseCases', 'ServiceRequests.Infrastructure', 'ServiceRequests.Api')
foreach ($projeto in $projetos) {
    $pastaProjeto = Join-Path $raizProjeto "src/$projeto"
    $arquivos = Get-ChildItem -LiteralPath $pastaProjeto -Recurse -File -Filter '*.cs' |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|Migracoes)\\' } |
        Sort-Object FullName
    foreach ($arquivo in $arquivos) {
        $caminhoRelativo = [System.IO.Path]::GetRelativePath($raizProjeto, $arquivo.FullName).Replace('\', '/')
        $fontes[$caminhoRelativo] = [System.IO.File]::ReadAllText($arquivo.FullName)
    }
}
$copia = [ordered]@{ geradoEmUtc = [DateTime]::UtcNow.ToString('o'); arquivos = $fontes }
$destino = Join-Path $raizProjeto 'docs/assets/codigo.js'
$conteudo = "// Gerado por scripts/atualizar-documentacao.ps1. Nao editar manualmente.`nwindow.CODIGO_PROJETO = " + ($copia | ConvertTo-Json -Depth 5) + ";`n"
[System.IO.File]::WriteAllText($destino, $conteudo, [System.Text.UTF8Encoding]::new($false))
Write-Output "Documentação atualizada: $($fontes.Count) arquivos C# copiados para docs/assets/codigo.js."

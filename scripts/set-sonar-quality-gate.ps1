param(
    [Parameter(Mandatory)][hashtable]$Headers,
    [string]$SonarUrl = 'http://localhost:9000',
    [string]$ProjectKey = 'service-requests-lab'
)
$ErrorActionPreference = 'Stop'
$definicao = Get-Content (Join-Path $PSScriptRoot '../quality/quality-gate.json') -Raw | ConvertFrom-Json
$gates = Invoke-RestMethod "$SonarUrl/api/qualitygates/list" -Headers $Headers -TimeoutSec 30
if ($definicao.name -notin $gates.qualitygates.name) {
    Invoke-RestMethod "$SonarUrl/api/qualitygates/create" -Method Post -Headers $Headers -Body @{name=$definicao.name} -TimeoutSec 30 | Out-Null
}
$nome = [Uri]::EscapeDataString($definicao.name)
$gate = Invoke-RestMethod "$SonarUrl/api/qualitygates/show?name=$nome" -Headers $Headers -TimeoutSec 30
foreach ($condicao in $definicao.conditions) {
    $existente = $gate.conditions | Where-Object metric -eq $condicao.metric
    $corpo = @{metric=$condicao.metric; op=$condicao.op; error=$condicao.error}
    if ($existente) {
        if ($existente.op -eq $condicao.op -and $existente.error -eq $condicao.error) { continue }
        $corpo.id = $existente.id
        $acao = 'update_condition'
    } else {
        $corpo.gateName = $definicao.name
        $acao = 'create_condition'
    }
    Invoke-RestMethod "$SonarUrl/api/qualitygates/$acao" -Method Post -Headers $Headers -Body $corpo -TimeoutSec 30 | Out-Null
}
Invoke-RestMethod "$SonarUrl/api/qualitygates/select" -Method Post -Headers $Headers -Body @{gateName=$definicao.name; projectKey=$ProjectKey} -TimeoutSec 30 | Out-Null
Write-Host "Quality Gate configurado: $($definicao.name)."

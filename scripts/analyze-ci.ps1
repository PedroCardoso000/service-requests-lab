param([string]$SonarUrl = 'http://localhost:9000')
$ErrorActionPreference = 'Stop'
$destino = [Uri]$SonarUrl
if (!$destino.IsLoopback -or $destino.Scheme -ne 'http') {
    throw 'Este script inicializa somente uma instância descartável de SonarQube no loopback.'
}
$tokenAnterior = $env:SONAR_TOKEN
$githubActions = $env:GITHUB_ACTIONS
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $prazo = (Get-Date).AddMinutes(5)
    do {
        try { $estado = (Invoke-RestMethod "$SonarUrl/api/system/status" -TimeoutSec 5).status }
        catch { $estado = 'STARTING' }
        if ($estado -eq 'UP') { break }
        if ((Get-Date) -ge $prazo) { throw 'SonarQube não ficou UP em cinco minutos.' }
        Start-Sleep -Seconds 5
    } while ($true)

    $headers = @{Authorization='Basic ' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('admin:admin'))}
    if (!(Invoke-RestMethod "$SonarUrl/api/authentication/validate" -Headers $headers -TimeoutSec 30).valid) {
        throw 'A instância não é nova. Use analyze.ps1 para o servidor local já configurado.'
    }
    $senha = 'Ci!' + [Convert]::ToHexString([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
    if ($githubActions -eq 'true') { Write-Output "::add-mask::$senha" }
    Invoke-RestMethod "$SonarUrl/api/users/change_password" -Method Post -Headers $headers -Body @{login='admin'; previousPassword='admin'; password=$senha} -TimeoutSec 30 | Out-Null
    $headers = @{Authorization='Basic ' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("admin:$senha"))}
    Invoke-RestMethod "$SonarUrl/api/projects/create" -Method Post -Headers $headers -Body @{project='service-requests-lab'; name='Service Requests Lab'; visibility='private'} -TimeoutSec 30 | Out-Null
    & ./scripts/set-sonar-quality-gate.ps1 -Headers $headers -SonarUrl $SonarUrl
    $token = Invoke-RestMethod "$SonarUrl/api/user_tokens/generate" -Method Post -Headers $headers -Body @{name='ci-analysis'; type='PROJECT_ANALYSIS_TOKEN'; projectKey='service-requests-lab'; expirationDate=[DateTime]::UtcNow.AddDays(1).ToString('yyyy-MM-dd')} -TimeoutSec 30
    if ($githubActions -eq 'true') { Write-Output "::add-mask::$($token.token)" }
    $env:SONAR_TOKEN = $token.token

    # Community Build analisa um snapshot completo por job; não suporta análise nativa de PR.
    # O evento e o check do GitHub continuam sendo os do PR; só a autodetecção do scanner é desativada.
    $env:GITHUB_ACTIONS = $null
    New-Item -ItemType Directory -Force artifacts/sonar | Out-Null
    $falha = $null
    try { & ./scripts/analyze.ps1 -SonarUrl $SonarUrl | Tee-Object -FilePath artifacts/sonar/analysis.log }
    catch { $falha = $_ }

    $metricas = 'coverage,line_coverage,branch_coverage,uncovered_lines,uncovered_conditions,tests,test_failures,test_errors,violations,security_hotspots,duplicated_lines_density'
    $medidas = Invoke-RestMethod "$SonarUrl/api/measures/component?component=service-requests-lab&metricKeys=$metricas" -Headers $headers -TimeoutSec 30
    $gate = Invoke-RestMethod "$SonarUrl/api/qualitygates/project_status?projectKey=service-requests-lab" -Headers $headers -TimeoutSec 30
    $resultado = [ordered]@{project='service-requests-lab'; qualityGate=$gate.projectStatus; measures=$medidas.component.measures}
    $resultado | ConvertTo-Json -Depth 8 | Set-Content artifacts/sonar/summary.json
    $resumo = @('## Sonar Quality Gate', '', "Resultado: **$($gate.projectStatus.status)**", '', '| Métrica | Valor |', '| --- | --- |')
    foreach ($medida in $medidas.component.measures) { $resumo += "| $($medida.metric) | $($medida.value) |" }
    $resumo | Set-Content artifacts/sonar/summary.md
    if ($env:GITHUB_STEP_SUMMARY) { $resumo | Add-Content $env:GITHUB_STEP_SUMMARY }
    if ($falha) { throw $falha }
    if ($gate.projectStatus.status -ne 'OK') { throw 'Quality Gate reprovado ou sem resultado.' }
    Write-Host 'Análise de CI aprovada e relatórios exportados em artifacts/sonar.'
} finally {
    $env:SONAR_TOKEN = $tokenAnterior
    $env:GITHUB_ACTIONS = $githubActions
    $senha = $null
    $token = $null
    $headers = $null
    Pop-Location
}

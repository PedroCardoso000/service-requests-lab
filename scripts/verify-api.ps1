param([string]$BaseUrl = 'http://localhost:5080')
$ErrorActionPreference = 'Stop'

function Invoke-RequisicaoHttp([string]$Metodo, [string]$Caminho, $Corpo, [int]$StatusEsperado) {
    $parametros = @{ Uri = "$BaseUrl$Caminho"; Method = $Metodo; SkipHttpErrorCheck = $true }
    if ($null -ne $Corpo) {
        $parametros.Body = $Corpo | ConvertTo-Json
        $parametros.ContentType = 'application/json'
    }
    $resposta = Invoke-WebRequest @parametros
    if ([int]$resposta.StatusCode -ne $StatusEsperado) {
        throw "$Metodo $Caminho esperado=$StatusEsperado recebido=$($resposta.StatusCode)"
    }
    Write-Host "OK $Metodo $Caminho -> $StatusEsperado"
    return $resposta
}

# Criar.
$entrada = @{ nome = 'Ana'; email = 'ana@example.com' }
$criacao = Invoke-RequisicaoHttp POST /pessoas $entrada 201
$pessoa = $criacao.Content | ConvertFrom-Json
$caminho = "/pessoas/$($pessoa.id)"

# Buscar e listar.
$null = Invoke-RequisicaoHttp GET $caminho $null 200
$listagem = Invoke-RequisicaoHttp GET /pessoas $null 200
$pessoas = @($listagem.Content | ConvertFrom-Json)
if ($pessoa.id -notin $pessoas.id) { throw 'Cadastro ausente da listagem.' }

# Alterar.
$entrada.nome = 'Beatriz'
$null = Invoke-RequisicaoHttp PUT $caminho $entrada 204
$alteracao = Invoke-RequisicaoHttp GET $caminho $null 200
if (($alteracao.Content | ConvertFrom-Json).nome -ne 'Beatriz') { throw 'Alteração incorreta.' }

# Remover e confirmar que não existe mais.
$null = Invoke-RequisicaoHttp DELETE $caminho $null 204
$null = Invoke-RequisicaoHttp GET $caminho $null 404
Write-Host 'CRUD de Pessoa verificado.'

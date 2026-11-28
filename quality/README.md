# SonarQube local e CI

## Análise local

Requer Docker Compose, PowerShell 7 e o SDK exato de `global.json`.

```powershell
docker compose -f quality/compose.yml up -d
# Somente para uma instância nova:
./scripts/initialize-sonar.ps1
./scripts/analyze.ps1
```

Painel: <http://localhost:9000/component_measures?id=service-requests-lab&metric=coverage&view=list>.
O scanner compila, executa testes unitários e de integração, importa TRX/OpenCover e espera o Quality Gate.
Migrações permanecem excluídas como na configuração original; nenhuma exclusão foi adicionada para atingir 100%.

## GitHub Actions

O workflow `Sonar` roda em pull requests para `main`, pushes em `main`, fila de merge e disparos manuais.
O job tem o nome fixo **Sonar Quality Gate**, usado na proteção de `main` como verificação obrigatória.
Falhas de compilação, testes, análise ou Quality Gate fazem o job falhar.

Cada job sobe uma instância descartável de SonarQube Community Build no próprio runner, com a mesma imagem fixada por digest do ambiente local.
O bootstrap troca a senha inicial, cria o projeto privado, gera um token temporário e aplica `quality-gate.json`.
As credenciais ficam apenas no processo; os valores são mascarados no GitHub Actions e não são publicados nos artefatos.
Não são necessários secrets de Sonar, uma assinatura de SonarCloud ou um servidor acessível pela internet.

Community Build não oferece análise nativa de branches/PRs. O CI analisa o snapshot completo do commit de merge do PR como projeto isolado.
Por isso a autodetecção de GitHub Actions é removida somente do processo do scanner; o job continua associado ao PR no GitHub.
Não há decoração nativa de PR nem histórico central do Sonar entre jobs. O histórico de execução e os relatórios ficam no GitHub Actions.

O gate usa métricas **do código inteiro**, inclusive na primeira análise:

- Cobertura geral, de linhas e de condições: 100%.
- Issues: zero; security hotspots: 100% revisados, quando houver.
- Duplicação: no máximo 3%.

Os relatórios TRX, OpenCover, resumo JSON/Markdown e logs são publicados como `sonar-quality-results`, mesmo em caso de reprovação, por 14 dias.
O resumo da execução exibe as métricas recebidas do servidor. O container e seus volumes são removidos ao final do job.

## Reproduzir o CI sem alterar o servidor local

Use um nome de projeto Compose e uma porta exclusivos:

```powershell
$env:SONAR_PORT = '9001'
docker compose -p service-requests-ci-validation -f quality/compose.yml up -d
./scripts/analyze-ci.ps1 -SonarUrl http://localhost:9001
docker compose -p service-requests-ci-validation -f quality/compose.yml down -v
Remove-Item Env:SONAR_PORT
```

`analyze-ci.ps1` só aceita loopback e uma instalação nova com credenciais iniciais.
Para configurar o mesmo gate no servidor local existente, use `set-sonar-quality-gate.ps1` com cabeçalhos de autenticação administrativa.
O script preserva os outros gates e apenas cria/atualiza as condições do gate nomeado em `quality-gate.json`.

## Proteção da branch

Em Settings → Branches, a proteção de `main` deve exigir pull request e o status **Sonar Quality Gate**, produzido pelo GitHub Actions.
Ative a aplicação das regras também a administradores e a exigência de branch atualizada; mantenha force-push e exclusão da branch desabilitados.
O workflow sozinho sinaliza falhas; a proteção de branch é o que impede o merge de um PR reprovado.

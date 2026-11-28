# CRUD de Pessoa — simples e didático

API ASP.NET Core (.NET 10), Entity Framework Core e SQLite, focada em **criar, buscar, alterar e remover pessoas**. A listagem complementa a busca.

## Guia visual e interativo

Abra [docs/index.html](docs/index.html) no navegador. Cada capítulo tem sua própria página HTML, acessível pelo menu lateral e pelos links de anterior/próximo. O guia funciona offline, sem instalar dependências e sem iniciar a API; mantenha a pasta `docs` inteira.

- No [simulador animado](docs/simulador.html), escolha **Criar, Listar, Buscar por ID, Alterar ou Remover** e um cenário (sucesso, ausência, dados inválidos, lista vazia ou valores iguais, conforme a operação).
- Use **Iniciar, Pausar, Continuar, Reiniciar**, velocidade e avanço/retorno manual. O pacote percorre os componentes de API, Mediator, UseCases, Core, Infrastructure e SQLite, incluindo os caminhos de volta até a resposta HTTP.
- Ative **Ver código da etapa** para acompanhar o arquivo, a linha destacada e o breakpoint junto do diagrama. Clique em um componente ou na linha do tempo para inspecionar sua participação. Entrada, saída e explicação acompanham a mesma etapa.
- Explore os diagramas de dependências e execução, os tempos de vida da injeção de dependência e os capítulos de Clean Architecture, DDD, SOLID, Mediator, contratos, persistência e testes.

O simulador usa exemplos fixos: não chama a API, não executa C# e não altera o banco. Os passos de EF e SQLite são uma decomposição didática; o SQL exibido é ilustrativo. Para a execução real, siga o roteiro do Visual Studio e utilize o Swagger.

Depois de alterar o código C#, atualize os trechos com:

```powershell
./scripts/atualizar-documentacao.ps1
```

O script gera `docs/assets/codigo.js` a partir dos arquivos C# das quatro camadas, excluindo migrações e saídas de build. Mudanças de comportamento exigem revisar também os roteiros em `docs/assets/fluxos.js` e o texto do guia. Os números de linha refletem essa cópia.

Páginas: `index.html`, `simulador.html`, `arquitetura.html`, `dominio.html`, `value-objects.html`, `mediator.html`, `dependencias.html`, `contratos.html`, `persistencia.html`, `pratica.html` e `referencias.html`.

Os arquivos compartilhados ficam em `docs/assets`: `documentacao.css` e `documentacao.js` cuidam do guia; `simulador.css`, `simulador.js` e `diagrama.js` cuidam da representação visual e do relógio de execução. `fluxos.js` descreve os cenários, e `codigo.js` contém a cópia gerada das fontes. Pausar preserva a posição do pacote; mudar de operação/cenário reinicia a execução. A preferência do sistema por redução de movimento elimina o deslocamento animado.

## Executar

Requisitos: SDK .NET 10.0.401 e PowerShell 7 para os scripts. Na raiz do projeto:

```powershell
# Restaura os pacotes da API e dos testes.
dotnet restore tests/ServiceRequests.UnitTests/ServiceRequests.UnitTests.csproj
dotnet restore tests/ServiceRequests.IntegrationTests/ServiceRequests.IntegrationTests.csproj

# Cria ou atualiza as tabelas e encerra.
dotnet run --project src/ServiceRequests.Api/ServiceRequests.Api.csproj --no-launch-profile -- --Database:MigrateOnly=true

# Inicia a API em http://localhost:5080 e aplica migrações pendentes.
dotnet run --project src/ServiceRequests.Api/ServiceRequests.Api.csproj --launch-profile http
```

Por padrão, o startup não aplica migrações automaticamente. O banco fica em `src/ServiceRequests.Api/data/requests.db`; o caminho foi mantido para aproveitar os cadastros existentes. Para usar outro arquivo, configure `Database__Path`. Caminhos relativos partem da raiz de conteúdo da API. Com `Database__ApplyMigrations=true`, a aplicação executa as migrações pendentes antes de atender requisições. `Database:MigrateOnly=true` continua aplicando as migrações e encerrando o processo.

Os nomes da solução, projetos e namespace `ServiceRequests` são históricos. Os comandos usam os projetos explicitamente porque a solução também contém integração Docker/Visual Studio.

Para executar localmente pelo Visual Studio, defina **ServiceRequests.Api** como projeto de inicialização, selecione o perfil **http** e pressione **F5**. Esse perfil aplica as migrações pendentes no banco local e abre o Swagger em http://localhost:5080/swagger. Para executar em containers, selecione **docker-compose** como projeto de inicialização e o perfil **Docker Compose**. Cada modo utiliza seu próprio banco.

## Swagger

Ao executar com o perfil `http` em Development, acesse [Swagger UI](http://localhost:5080/swagger) para consultar e testar o CRUD de Pessoa. O documento OpenAPI fica em `/swagger/v1/swagger.json`. Ambos ficam disponíveis somente em Development.

`Api/Configuracoes/ConfiguracaoSwagger.cs` concentra o registro dos serviços (`ConfigurarSwagger`) e a ativação da interface e do documento (`UsarSwagger`). O `Program` apenas chama esses métodos. A integração usa [Swashbuckle.AspNetCore](https://github.com/domaindrivendev/Swashbuckle.AspNetCore).

## Como o código está organizado

As camadas ficam em projetos separados, com referências que apontam para o núcleo:

```text
src/
├── ServiceRequests.Core/
│   ├── Aggregates/
│   │   └── PessoaAggregate/
│   │       ├── Pessoa.cs
│   │       ├── DomainObjects/
│   │       │   ├── Nome.cs
│   │       │   └── Email.cs
│   │       └── Events/
│   │           ├── PessoaCriada.cs
│   │           └── DadosPessoaAlterados.cs
│   ├── Common/
│   │   ├── Events/IEventoDominio.cs
│   │   └── Exceptions/ValorInvalidoException.cs
│   └── Interfaces/
│       ├── IAggregateRoot.cs
│       └── IPessoaRepositorio.cs
├── ServiceRequests.UseCases/
│   └── Pessoas/
│       ├── PessoaDto.cs
│       ├── PessoaResumoDto.cs
│       ├── Criar/       # CriarPessoaCommand e seu handler
│       ├── Alterar/     # AlterarPessoaCommand e seu handler
│       ├── Remover/     # RemoverPessoaCommand e seu handler
│       ├── Buscar/      # BuscarPessoaQuery e seu handler
│       └── Listar/      # ListarPessoasQuery e seu handler
├── ServiceRequests.Infrastructure/
│   ├── Persistencia/
│   │   ├── PessoasDbContext.cs
│   │   ├── PessoaRepositorio.cs
│   │   └── Migracoes/
│   └── Configuracoes/
│       └── ConfiguracaoBancoDeDados.cs
└── ServiceRequests.Api/
    ├── Endpoints/
    │   ├── MapeamentoEndpoints.cs
    │   └── Pessoas/
    │       ├── PessoaResposta.cs
    │       ├── PessoaMapeamento.cs
    │       ├── Criar/
    │       │   ├── CriarPessoaEndpoint.cs
    │       │   ├── CriarPessoaHandler.cs
    │       │   ├── CriarPessoaRequest.cs
    │       │   └── CriarPessoaResposta.cs
    │       ├── Buscar/
    │       │   ├── BuscarPessoaEndpoint.cs
    │       │   └── BuscarPessoaHandler.cs
    │       ├── Listar/
    │       │   ├── ListarPessoasEndpoint.cs
    │       │   ├── ListarPessoasHandler.cs
    │       │   └── PessoaResumoResposta.cs
    │       ├── Alterar/
    │       │   ├── AlterarPessoaEndpoint.cs
    │       │   ├── AlterarPessoaHandler.cs
    │       │   └── AlterarPessoaRequest.cs
    │       └── Remover/
    │           ├── RemoverPessoaEndpoint.cs
    │           └── RemoverPessoaHandler.cs
    ├── Erros/
    │   └── TratamentoExcecoes.cs
    ├── Configuracoes/
    │   ├── ConfiguracaoHttp.cs
    │   ├── ConfiguracaoSwagger.cs
    │   ├── ConfiguracaoBancoDeDados.cs
    │   └── ConfiguracaoMediator.cs
    └── Program.cs

tests/
├── ServiceRequests.UnitTests/
│   ├── Core/PessoaTests.cs
│   └── UseCases/PessoaHandlersTests.cs
└── ServiceRequests.IntegrationTests/
    ├── PessoasApiTests.cs
    ├── MigracaoTests.cs
    └── Suporte/AplicacaoDeTeste.cs
```

| Arquivo | Responsabilidade |
|---|---|
| `Core/Aggregates/PessoaAggregate/Pessoa.cs` | Raiz do agregado; controla criação, alteração do estado e registro de eventos |
| `Core/Aggregates/PessoaAggregate/DomainObjects/` | `Nome` e `Email`, imutáveis e comparados pelo valor |
| `Core/Aggregates/PessoaAggregate/Events/` | Fatos de criação e alteração, com os dados daquele momento |
| `Core/Common/` | Contrato de evento e exceção compartilhados pelo domínio |
| `Core/Interfaces/IAggregateRoot.cs` | Identifica a raiz do agregado, sem dependência de bibliotecas externas |
| `Core/Interfaces/IPessoaRepositorio.cs` | Define as operações de persistência necessárias ao agregado |
| `UseCases/Pessoas/{Operacao}` | Command ou Query e handler que orquestra a operação |
| `UseCases/Pessoas/PessoaDto.cs` e `PessoaResumoDto.cs` | Resultados internos, sem expor o agregado |
| `Infrastructure/Persistencia/PessoaRepositorio.cs` | Implementa o contrato usando EF Core |
| `Infrastructure/Persistencia/PessoasDbContext.cs` | Representa o acesso à tabela `Pessoas` pelo EF Core |
| `Infrastructure/Configuracoes/ConfiguracaoBancoDeDados.cs` | Configura caminho, SQLite, contexto e aplicação das migrações |
| `Api/Endpoints/Pessoas/Criar` e `Alterar` | Request, mapeamento da rota e handler de cada operação |
| `Api/Endpoints/Pessoas/Buscar`, `Listar` e `Remover` | Mapeamento da rota e handler de cada operação |
| `Api/Endpoints/Pessoas/PessoaResposta.cs` | Dados públicos devolvidos: ID, nome e e-mail |
| `Api/Endpoints/Pessoas/PessoaMapeamento.cs` | Conversão do agregado em resposta HTTP |
| `Api/Endpoints/MapeamentoEndpoints.cs` | Agrupa as rotas de Pessoa e registra os endpoints |
| `Api/Erros/TratamentoExcecoes.cs` | Traduz rejeições do domínio para Problem Details |
| `Api/Configuracoes/ConfiguracaoHttp.cs` | Registra os serviços e as opções HTTP |
| `Api/Program.cs` | Inicializa a aplicação e conecta suas dependências |

Na tabela, `Core`, `UseCases`, `Infrastructure` e `Api` abreviam os nomes dos projetos `ServiceRequests.*`.

O Core segue a organização por agregado do Chassi: objetos e eventos específicos ficam próximos de `Pessoa`; contratos ficam em `Interfaces`, e elementos compartilhados em `Common`. Os nomes das pastas seguem a referência, enquanto os conceitos do cadastro mantêm nomes simples em português. `IAggregateRoot` é apenas uma identificação: os comportamentos continuam em `Pessoa`. Specifications e serviços de domínio poderão ser introduzidos quando houver regras que precisem deles.

Dependências permitidas: `Core` não referencia outros projetos; `UseCases` e `Infrastructure` referenciam somente `Core`; `Api` referencia as três camadas para compor a aplicação. Os endpoints chamam os casos de uso, e somente a inicialização conecta a infraestrutura.

`Core` é uma biblioteca .NET sem pacotes externos. `UseCases` referencia Core e usa `Mediator.Abstractions` para seus contratos de mensagens; não depende de ASP.NET, EF ou SQLite. `Infrastructure` concentra o provedor SQLite; `Api` usa o SDK Web e gera a implementação de Mediator. O pacote EF Design permanece na API como suporte à ferramenta de migração, cujo projeto de startup é a API. O código de persistência e todas as migrações ficam na Infrastructure.

Essa organização adapta as camadas do [template Ardalis Clean Architecture](https://ardalis.github.io/CleanArchitecture/) ao CRUD existente. O padrão de comandos e consultas usa a mesma biblioteca Mediator encontrada no projeto Chassi de referência.

Comece por `Pessoa`, depois leia `CriarPessoaCommandHandler` em UseCases. Na API, abra `Endpoints/Pessoas/Criar`: `CriarPessoaEndpoint` mostra a rota e seu contrato; `CriarPessoaHandler` constrói o comando e o envia pelo `IMediator`.

### Mediator e contratos entre camadas

Usamos `Mediator.Abstractions` e `Mediator.SourceGenerator` na versão 3.0.2, como no Chassi. Mediator é uma biblioteca do ecossistema .NET, não um componente embutido do framework. O SourceGenerator fica somente na API; as abstrações ficam nos projetos que definem ou enviam mensagens. `ConfigurarMediator()` registra mediator e handlers com `ServiceLifetime.Scoped`, compatível com o contexto de banco por requisição. Referência: [repositório oficial do Mediator](https://github.com/martinothamar/Mediator).

O fluxo é explícito:

```text
Request HTTP → handler HTTP → IMediator.Send(Command/Query)
                                      ↓
                                handler de UseCases
                                      ↓
                                agregado/repositório
                                      ↓
                           ID, bool ou DTO de resultado
                                      ↓
                            Response HTTP com campos definidos
```

Commands (`Criar`, `Alterar`, `Remover`) expressam operações de escrita; Queries (`Buscar`, `Listar`) expressam leitura. Cada mensagem tem um handler em UseCases, que recebe `IPessoaRepositorio`. `Handle` retorna `ValueTask`, conforme o contrato do Mediator. Os testes unitários podem chamar esses handlers diretamente; os testes HTTP percorrem o Mediator real.

Os Requests pertencem à API e aceitam somente nome/e-mail. Na alteração, o ID do Command vem da rota. Propriedades JSON desconhecidas são rejeitadas com 400 por `JsonUnmappedMemberHandling.Disallow`, aplicado aos Requests. Isso inclui tentativas de enviar `id`, `eventos` ou qualquer campo adicional.

Os contratos de UseCases não têm atributos de JSON ou tipos de ASP.NET. `PessoaDto` contém ID, nome e e-mail; `PessoaResumoDto` contém somente ID e nome. Commands devolvem somente o resultado necessário: criar devolve ID; alterar/remover devolvem um booleano indicando se o cadastro foi encontrado. Queries devolvem DTOs, nunca o agregado. `PessoaMapeamento` converte DTOs em respostas públicas explicitamente.

Essa separação limita os campos aceitos e expostos, mas não implementa autorização. Fontes: [Microsoft — rejeição de membros JSON desconhecidos](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members) e [OWASP — Mass Assignment](https://cheatsheetseries.owasp.org/cheatsheets/Mass_Assignment_Cheat_Sheet.html).

### Organização da API baseada no Chassi

O projeto de referência `ChassiMicroservices` organiza os endpoints REST por recurso e operação, com arquivos separados para rota, handler, request, response e mapeamento. Aqui adotamos essa organização somente onde cada arquivo tem uma função:

- **Endpoint:** declara método e caminho, nome, resumo e status de resposta esperados.
- **Handler HTTP:** recebe os parâmetros, chama UseCases e monta a resposta. Não é outro caso de uso.
- **Request:** contrato específico de criação ou alteração, contendo somente dados de transporte.
- **Resposta e mapeamento:** criação devolve apenas ID, listagem devolve ID/nome e busca individual devolve ID/nome/e-mail. O mapeamento parte dos DTOs de UseCases.
- **Tratamento de exceções:** centralizado na borda HTTP, sem repetir `try/catch` em cada operação.

Essa é uma adaptação simples da organização REPR (Request–Endpoint–Response). A configuração das rotas fica em `MapeamentoEndpoints`; `Program.cs` faz apenas a chamada `MapearEndpoints()`. A API declara metadados de nome, resumo e respostas, mas não instala Swagger ou gerador OpenAPI nesta etapa. As rotas continuam `/pessoas`; não foi acrescentado um prefixo de versão.

As regras de nome e e-mail pertencem aos Value Objects e não são repetidas em validadores HTTP. Os handlers HTTP enviam mensagens pelo Mediator; os handlers de UseCases executam o domínio. O Chassi possui outras capacidades próprias do seu contexto, como autorização, rate limiting e idempotência; elas não foram transferidas automaticamente para este laboratório.

Erros 400, 404, 415 e 500 usam Problem Details por meio dos recursos nativos do ASP.NET. `TratamentoExcecoes` transforma `ValorInvalidoException` em 400 com `errors`; falhas inesperadas permanecem 500. `UseStatusCodePages` preenche respostas sem corpo, incluindo rotas inexistentes e erros de binding. A serialização é feita pelo framework, sem envelope ou JSON manual. Referência: [tratamento de erros em APIs ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0).

### O percurso de uma criação

1. O cliente envia nome e e-mail para `POST /pessoas`.
2. O ASP.NET converte o JSON em `CriarPessoaRequest`.
3. O handler HTTP monta `CriarPessoaCommand` e chama `mediator.Send(comando, cancelamento)`.
4. A aplicação converte os textos presentes em `Nome` e `Email` e chama `Pessoa.Criar(nome, email)`; o agregado gera o ID, define seu estado inicial e registra `PessoaCriada`.
5. A aplicação chama `repositorio.AdicionarAsync(pessoa, cancelamento)`. Na implementação `PessoaRepositorio`, `banco.Pessoas.Add(pessoa)` prepara a inclusão e `SaveChangesAsync` grava no SQLite.
6. O handler de UseCases devolve o ID. A API retorna 201, somente o ID no corpo e o endereço do cadastro no cabeçalho `Location`.

Para alterar, a aplicação busca a pessoa pela interface, constrói os objetos de valor e chama `pessoa.AlterarDados(...)`. O agregado compara os valores; se forem iguais, retorna `false` e a aplicação não solicita gravação. Se forem diferentes, altera os dados, registra um único `DadosPessoaAlterados` e retorna `true`. A aplicação então solicita `AtualizarAsync`.

Para remover, a aplicação busca a pessoa e solicita `RemoverAsync`. O repositório executa o `Remove` do EF e salva. A entidade não apaga a si mesma do banco.

O ID permanece o mesmo durante a alteração. A aplicação retorna `null` ou `false` quando o registro não existe; o endpoint traduz isso para 404. São guardas de fluxo, não validações adicionais dos campos.

`Pessoa` tem construtor privado: o código que cria um cadastro usa `Pessoa.Criar(...)`. Os setters também são privados; o agregado oferece `AlterarNome`, `AlterarEmail` e `AlterarDados`. Cada comportamento preserva o ID e registra uma alteração somente se houver mudança. O PUT usa `AlterarDados`, gerando um evento para a alteração conjunta. Neste CRUD, mudança de estado significa a alteração desses dados, sem necessidade de uma propriedade de status. Buscar e executar a exclusão física continuam sendo tarefas do repositório.

### Nome e Email como Value Objects

Os nomes dos tipos são somente `Nome` e `Email`. Cada um é um `record` com um atributo `Valor` somente para leitura, construtor privado e uma fábrica `Criar`. A fábrica protege as regras do atributo antes de permitir sua existência. A igualdade considera o valor armazenado, sem permitir atribuir outro `Valor` por setter ou `with`:

```csharp
var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

pessoa.AlterarNome(Nome.Criar("Beatriz"));
pessoa.AlterarEmail(Email.Criar("beatriz@example.com"));

// Novas instâncias com valores iguais não representam outra alteração.
var alterou = pessoa.AlterarDados(Nome.Criar("Beatriz"), Email.Criar("beatriz@example.com"));
// alterou == false
```

Um campo ausente é representado por um objeto de valor nulo (`Nome?` ou `Email?`). A aplicação faz essa conversão; a API continua recebendo e devolvendo strings ou `null`. O EF usa conversores para guardar os valores nas mesmas colunas de texto. O modelo não exigiu nova migração.

`Nome.Criar` rejeita `null`, texto vazio e texto composto somente de espaços; remove espaços nas extremidades. Não exige sobrenome nem restringe acentos. `Email.Criar` também rejeita vazio, remove espaços nas extremidades e valida a sintaxe de um único endereço com `MailAddress.TryCreate`, da biblioteca padrão do .NET. Nomes de exibição, listas de endereços e quebras de linha não são aceitos. A grafia é preservada, inclusive maiúsculas. Não há consulta DNS, comprovação de entrega ou exigência adicional de domínio público. Consulte a [documentação do parser .NET](https://learn.microsoft.com/en-us/dotnet/api/system.net.mail.mailaddress.trycreate?view=net-10.0).

As fábricas lançam `ValorInvalidoException`, com campo e mensagem. UseCases constrói os dois valores antes de alterar a pessoa: se um deles falhar, o estado e os eventos do agregado permanecem intactos e nenhuma gravação é solicitada. O tratamento central de exceções da API traduz essa rejeição para 400 com os erros dos campos. Valores que diferem apenas por espaços nas extremidades ficam iguais após a normalização e não geram outra alteração.

### Eventos registrados pelo agregado

`PessoaCriada` e `DadosPessoaAlterados` guardam ID, nome e e-mail do momento da operação. Esses eventos são imutáveis: uma alteração posterior não modifica os dados de um evento anterior. A coleção `Pessoa.Eventos` é exposta somente para leitura e ignorada pelo EF. Recuperar uma pessoa do banco usa o construtor privado e não registra uma criação.

Nesta etapa, os eventos são registrados somente em memória no agregado. Não são despachados, persistidos como histórico ou usados para enviar notificações. Mediator está sendo usado para Commands e Queries; ele não publica automaticamente os eventos do Core. Um evento registrado não comprova sucesso da gravação; se o banco falhar, ele continua representando a mudança em memória. O processamento e suas garantias serão definidos quando existir uma reação de negócio concreta, como outro comportamento que deva ser executado. Essa distinção evita confundir eventos de domínio com mensagens publicadas para outros sistemas.

Referências: [Value Objects na documentação Microsoft](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/implement-value-objects) e [eventos de domínio](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation).

Nome e e-mail continuam opcionais: campos omitidos ou `null` representam ausência. Porém, se enviados como texto, precisam cumprir as regras de seus Value Objects. Assim, `null` é aceito, mas `""`, `"   "` e um e-mail malformado retornam 400. Não foram introduzidos limites de tamanho. JSON malformado ou um corpo inteiro `null` são rejeitados pelo ASP.NET. ID e quaisquer campos extras no JSON são rejeitados com 400; na alteração, somente o ID da rota é utilizado.

A configuração SQLite fica na classe estática da Infrastructure, chamada por `construtor.Services.ConfigurarSqlite(...)` no `Program.cs`. Ela recebe o diretório-base e o caminho opcional, sem depender de `WebApplicationBuilder`. Nela, `AddScoped<IPessoaRepositorio, PessoaRepositorio>()` conecta o contrato à implementação. O ASP.NET injeta `IMediator` nos handlers HTTP, `IPessoaRepositorio` nos handlers de UseCases e `PessoasDbContext` na implementação do repositório.

O domínio usa somente tipos padrão do .NET e tipos próprios. UseCases utiliza também as abstrações do Mediator; não referencia EF Core, SQLite ou ASP.NET. O Core define a interface, UseCases a consome e Infrastructure a implementa. `IPessoaRepositorio` não expõe `DbContext`, `DbSet` ou `IQueryable`.

Há uma única interface específica para Pessoa, sem repositório genérico ou unidade de trabalho adicional. Cada gravação do repositório já salva seus dados. A separação em projetos permite verificar as dependências durante a compilação.

`async`/`await` permite aguardar as operações de banco. `CancellationToken` comunica cancelamento. `AsNoTracking` é usado em buscas que apenas leem dados. Os setters privados de `Pessoa` mantêm a alteração explícita pelo método `AlterarDados`.

## Contrato HTTP

| Método | Rota | Método C# | Sucesso |
|---|---|---|---|
| POST | `/pessoas` | `CriarPessoaAsync` | 201 |
| GET | `/pessoas/{id}` | `BuscarPessoaPorIdAsync` | 200 |
| GET | `/pessoas` | `ListarPessoasAsync` | 200 |
| PUT | `/pessoas/{id}` | `AlterarPessoaAsync` | 204 |
| DELETE | `/pessoas/{id}` | `RemoverPessoaAsync` | 204 |
| GET | `/health` | Resposta do processo | 200 |

POST e PUT recebem:

```json
{ "nome": "Ana", "email": "ana@example.com" }
```

PUT substitui nome e e-mail; campos omitidos ficam `null`. POST retorna somente `{ "id": "..." }`; GET individual retorna ID, nome e e-mail; GET de listagem retorna um array de ID/nome, sem e-mail, ordenado por nome e ID. Quando vazia, a lista retorna `[]`. PUT e DELETE retornam 204 sem corpo. Buscar, alterar ou remover um ID inexistente retorna 404. O ID na rota deve ser um UUID. Campos extras no corpo retornam 400 sem alterar o cadastro. Essas respostas mínimas e a rejeição de campos extras alteram o contrato anterior da API.

Não há paginação, versão, ETag ou `If-Match`. Uma alteração posterior substitui os dados anteriores, sem detectar edições antigas. `/health` verifica o processo, sem consultar o banco. A API não possui autenticação e os perfis locais usam loopback.

## Experimentar

Com a API em execução, abra outro terminal PowerShell:

```powershell
$base = 'http://localhost:5080'

# Criar.
$entrada = @{nome='Ana'; email='ana@example.com'} | ConvertTo-Json
$pessoa = Invoke-RestMethod "$base/pessoas" -Method Post -ContentType application/json -Body $entrada

# Buscar e listar.
Invoke-RestMethod "$base/pessoas/$($pessoa.id)"
Invoke-RestMethod "$base/pessoas"

# Alterar.
$entrada = @{nome='Beatriz'; email='beatriz@example.com'} | ConvertTo-Json
Invoke-RestMethod "$base/pessoas/$($pessoa.id)" -Method Put -ContentType application/json -Body $entrada

# Remover.
Invoke-WebRequest "$base/pessoas/$($pessoa.id)" -Method Delete
```

O roteiro `pwsh -NoProfile -File scripts/verify-api.ps1` executa esse ciclo e remove seu cadastro ao terminar com sucesso. Use `-BaseUrl` para outra porta.

## Testes e banco existente

```powershell
pwsh -NoProfile -File scripts/test.ps1
# Opcional: gerar cobertura.
pwsh -NoProfile -File scripts/test.ps1 -Coverage
```

`ServiceRequests.UnitTests` referencia somente Core e UseCases. `PessoaTests` verifica mudanças de estado, preservação do ID e eventos; `ObjetosDeValorTests` verifica fábricas, rejeições, normalização e igualdade; `PessoaHandlersTests` verifica handlers diretamente, sem servidor ou banco. `ServiceRequests.IntegrationTests` verifica o CRUD com o Mediator real, campos extras rejeitados, respostas com apenas os campos permitidos, erros 400, campos opcionais, reconstrução dos valores e persistência. Também confirma que ler do banco não gera evento de criação e que dados antigos inválidos não são corrigidos silenciosamente. Os testes HTTP usam uma aplicação em memória e um SQLite temporário independente do banco local.

O script executa os dois projetos. Os relatórios TRX usam nomes diferentes em `artifacts/test-results`; a cobertura opcional fica em `artifacts/coverage/ServiceRequests.UnitTests` e `artifacts/coverage/ServiceRequests.IntegrationTests`. O scanner Sonar foi ajustado para esses dois relatórios.

`MigracaoTests` verifica que as migrações preservam ID, nome e e-mail dos cadastros antigos, assim como as solicitações legadas. A nova migração `SimplificarCrudPessoa` remove `Versao`, `DataCriacao` e seu índice, e permite nome/e-mail nulos. Os valores removidos de versão e data não são recuperados ao reverter essa migração; a reversão usa valores padrão. A tabela antiga `Requests` permanece sem uso pela aplicação.

Aplique a migração antes de usar a API com um banco existente, utilizando o comando `Database:MigrateOnly` mostrado no início. Não apague o arquivo para atualizar as tabelas. O contrato também mudou: a listagem agora retorna um array, e as respostas não incluem data de criação.

A separação das camadas não criou outra migração: o histórico e seus IDs foram mantidos na Infrastructure. Para usar a CLI do EF:

```powershell
dotnet tool restore
dotnet ef database update --project src/ServiceRequests.Infrastructure/ServiceRequests.Infrastructure.csproj --startup-project src/ServiceRequests.Api/ServiceRequests.Api.csproj
```

Ao criar futuras migrações, use esses mesmos projetos e acrescente `--output-dir Persistencia/Migracoes` ao comando `dotnet ef migrations add NomeDaMigracao`.

As regras dos Value Objects também não alteram o schema, mas restringem os valores aceitos. Antes de utilizar um banco antigo, revise nomes vazios e e-mails malformados criados pela versão permissiva. Nulos continuam válidos como ausência de atributo. Os conversores do EF passam pelas fábricas; um registro antigo inválido produz um erro de dados armazenados, tratado como 500, e não um falso 400 atribuído ao cliente. Nenhum registro é corrigido, apagado ou substituído automaticamente. A remoção de espaços durante a leitura não regrava o banco por si só.

## Docker e análise opcionais

```powershell
docker compose build
docker compose run --rm servicerequests.api --Database:MigrateOnly=true
docker compose up -d
```

API em http://localhost:8080, com volume persistente `people-data`. O volume tem dados independentes do banco local do host. `docker compose down` preserva o volume; `docker compose down -v` apaga seus dados.

No Visual Studio, selecione o perfil **Docker Compose** e pressione F5. O `docker-compose.override.yml` define `Database__Path=/app/data/requests.db` e `Database__ApplyMigrations=true`: o banco é preparado antes de a API atender requisições, inclusive no Fast Mode, em que o Visual Studio inicia a DLL com o depurador. Migrações já aplicadas não são repetidas e os cadastros são preservados. O Swagger fica em http://localhost:8080/swagger. A integração com a configuração da Infrastructure e a inicialização do banco ficam em `Api/Configuracoes/ConfiguracaoBancoDeDados.cs`.

A integração SonarQube continua disponível em `quality/compose.yml`, `scripts/initialize-sonar.ps1` e `scripts/analyze.ps1`. O inicializador é para uma instância nova local; guarda credenciais com DPAPI em `.local/`. O token dura 30 dias e pode ser substituído por `SONAR_TOKEN`. A análise compila, executa testes e importa cobertura; resultados antigos não representam esta versão do código.

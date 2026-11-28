/* Roteiros didáticos. As etapas de EF/SQLite decompõem uma chamada assíncrona;
   não representam métodos adicionais. SQL e dados de exemplo são ilustrativos. */
(() => {
  "use strict";
  const api = "src/ServiceRequests.Api/";
  const usecases = "src/ServiceRequests.UseCases/Pessoas/";
  const core = "src/ServiceRequests.Core/";
  const infra = "src/ServiceRequests.Infrastructure/";
  const repositorio = infra + "Persistencia/PessoaRepositorio.cs";
  const pessoa = core + "Aggregates/PessoaAggregate/Pessoa.cs";
  const id = "7e1ec580-708e-4b57-934c-e2e3cd76b201";
  const nome = "Ana";
  const email = "ana@example.com";
  const cadastro = { id, nome, email };
  const json = (valor) => JSON.stringify(valor, null, 2);
  const fonte = (arquivo, marcador, linhas = 10) => ({
    arquivo,
    marcador,
    linhas,
  });
  const etapa = (
    camada,
    titulo,
    explicacao,
    motivo,
    entrada,
    saida,
    codigo,
    observar,
  ) => ({
    camada,
    titulo,
    explicacao,
    motivo,
    entrada,
    saida,
    ...codigo,
    observar,
  });

  const operacoes = {
    criar: {
      nome: "Criar",
      pasta: "Criar",
      verbo: "POST",
      rota: "/pessoas",
      mensagem: "CriarPessoaCommand",
      retorno: "Guid",
      tipo: "Command",
      metodo: "AdicionarAsync",
      marcadorBanco: "banco.Pessoas.Add(pessoa);",
      cenarios: {
        sucesso: "Cadastro criado",
        invalido: "Email inválido · 400",
        extra: "Campo extra no JSON · 400",
      },
    },
    listar: {
      nome: "Listar",
      pasta: "Listar",
      verbo: "GET",
      rota: "/pessoas",
      mensagem: "ListarPessoasQuery",
      retorno: "List<PessoaResumoDto>",
      tipo: "Query",
      metodo: "ListarAsync",
      marcadorBanco: "return await banco.Pessoas.AsNoTracking()",
      cenarios: {
        sucesso: "Pessoas cadastradas · 200",
        vazio: "Nenhum cadastro · 200",
      },
    },
    buscar: {
      nome: "Buscar",
      pasta: "Buscar",
      verbo: "GET",
      rota: "/pessoas/{id}",
      mensagem: "BuscarPessoaQuery",
      retorno: "PessoaDto?",
      tipo: "Query",
      metodo: "BuscarPorIdAsync",
      marcadorBanco: ".SingleOrDefaultAsync",
      cenarios: {
        sucesso: "Pessoa encontrada · 200",
        ausente: "ID inexistente · 404",
      },
    },
    alterar: {
      nome: "Alterar",
      pasta: "Alterar",
      verbo: "PUT",
      rota: "/pessoas/{id}",
      mensagem: "AlterarPessoaCommand",
      retorno: "bool",
      tipo: "Command",
      metodo: "AtualizarAsync",
      marcadorBanco: "banco.Pessoas.Update(pessoa);",
      cenarios: {
        sucesso: "Dados alterados · 204",
        iguais: "Mesmos dados · 204",
        ausente: "ID inexistente · 404",
        invalido: "Email inválido · 400",
        extra: "Campo extra no JSON · 400",
      },
    },
    remover: {
      nome: "Remover",
      pasta: "Remover",
      verbo: "DELETE",
      rota: "/pessoas/{id}",
      mensagem: "RemoverPessoaCommand",
      retorno: "bool",
      tipo: "Command",
      metodo: "RemoverAsync",
      marcadorBanco: "banco.Pessoas.Remove(pessoa);",
      cenarios: {
        sucesso: "Pessoa removida · 204",
        ausente: "ID inexistente · 404",
      },
    },
  };

  function construirFluxo(chave, cenario) {
    const op = operacoes[chave];
    if (!op || !Object.hasOwn(op.cenarios, cenario))
      throw new Error("Operação ou cenário desconhecido.");
    const handlerNome =
      op.nome + (chave === "listar" ? "Pessoas" : "Pessoa") + "Handler";
    const handlerApi = api + `Endpoints/Pessoas/${op.pasta}/${handlerNome}.cs`;
    const handlerUc = usecases + `${op.pasta}/${op.mensagem}Handler.cs`;
    const alteracao = chave === "alterar";
    const escrita = chave === "criar" || alteracao;
    const ausente = cenario === "ausente";
    const vazio = cenario === "vazio";
    const invalido = cenario === "invalido";
    const iguais = cenario === "iguais";
    const entradaDados = {
      nome: alteracao && !iguais ? "Beatriz" : nome,
      email: invalido ? "email-invalido" : email,
    };
    if (cenario === "extra") entradaDados.isAdmin = true;
    const request = `${op.verbo} ${op.rota.replace("{id}", "ID_DA_PESSOA")} HTTP/1.1\nHost: localhost:5080${escrita ? "\nContent-Type: application/json\n\n" + json(entradaDados) : ""}`;
    const dadosMensagem = escrita
      ? json(alteracao ? { id, ...entradaDados } : entradaDados)
      : chave === "listar"
        ? "Sem parâmetros."
        : json({ id });
    const passos = [];
    const adicionar = (...args) => passos.push(etapa(...args));

    if (cenario === "extra") {
      adicionar(
        "api",
        "O contrato rejeita o campo extra",
        "O corpo contém isAdmin. O Request permite apenas Nome e Email e proíbe membros JSON desconhecidos. O binding do ASP.NET interrompe a requisição antes de chamar o handler da API.",
        "A borda HTTP define quais informações externas são aceitas.",
        request,
        "Falha de binding. O Command não é criado.",
        fonte(
          api + `Endpoints/Pessoas/${op.pasta}/${op.pasta}PessoaRequest.cs`,
          "[JsonUnmappedMemberHandling",
          5,
        ),
        "O breakpoint no handler não será atingido. Observe o status no cliente e o log do ASP.NET.",
      );
      adicionar(
        "api",
        "400 · nenhuma gravação",
        "O ASP.NET responde Bad Request. Não há chamada ao Mediator, ao domínio ou ao repositório. O formato detalhado do corpo é responsabilidade da configuração HTTP do framework.",
        "Rejeitar campos desconhecidos impede que atributos imprevistos entrem no caso de uso.",
        "Campo não aceito: isAdmin",
        "HTTP 400 Bad Request\nSem criação ou alteração de Pessoa.",
        fonte(
          api + `Endpoints/Pessoas/${op.pasta}/${op.pasta}PessoaRequest.cs`,
          "[JsonUnmappedMemberHandling",
          5,
        ),
        "Compare a requisição com o caso de sucesso removendo isAdmin.",
      );
      return { passos, request, op };
    }

    adicionar(
      "api",
      "A API recebe a requisição",
      escrita
        ? "O ASP.NET lê o JSON no Request. O handler da API cria o Command. Na alteração, o ID vem da rota; na criação, o cliente não escolhe o ID."
        : "O roteamento já foi configurado na inicialização. Agora o ASP.NET chama o handler da API e fornece IMediator e o token de cancelamento da requisição.",
      "A API traduz o contrato HTTP em uma solicitação da aplicação.",
      request,
      `${op.mensagem}\n${dadosMensagem}`,
      fonte(
        handlerApi,
        escrita
          ? "var comando ="
          : "var " +
              (chave === "remover"
                ? "removeu"
                : chave === "buscar"
                  ? "pessoa"
                  : "pessoas") +
              " = await mediator.Send",
        9,
      ),
      "Inspecione a entrada, o ID da rota quando houver, e o argumento mediator. F9 marca esta linha; F5 dispara o percurso.",
    );
    adicionar(
      "mediator",
      "A mensagem encontra seu handler",
      `O tipo ${op.mensagem} é associado ao handler pela interface I${op.tipo}Handler<${op.mensagem}, ${op.retorno}>. O encaminhamento é gerado na compilação pela biblioteca Mediator.`,
      "O Mediator encaminha; o handler do UseCase executa. A configuração do assembly é feita na inicialização.",
      op.mensagem,
      `${op.mensagem}Handler.Handle(...)`,
      fonte(handlerUc, `: I${op.tipo}Handler`, 9),
      "Coloque o próximo breakpoint em Handle e use F5. Assim você atravessa o código gerado sem precisar percorrê-lo com F11.",
    );

    if (chave === "criar") {
      adicionar(
        "usecases",
        "O caso de uso organiza a criação",
        "O handler recebe o comando e coordena a construção de Nome, Email e Pessoa. Ele decide quais operações chamar; as validações permanecem nos objetos do domínio.",
        "Orquestrar o caso de uso não exige conhecer HTTP, EF ou SQLite.",
        dadosMensagem,
        "Chamadas às fábricas Nome.Criar e Email.Criar.",
        fonte(handlerUc, "var nome =", 10),
        "Observe comando.Nome e comando.Email. Se forem null, o handler não chama a fábrica correspondente.",
      );
    } else {
      adicionar(
        "usecases",
        chave === "listar"
          ? "O caso de uso solicita a lista"
          : "O caso de uso solicita a pessoa",
        "O handler chama o contrato IPessoaRepositorio. A injeção de dependência entregou uma instância de PessoaRepositorio, registrada na Infrastructure.",
        "O UseCase conhece o contrato do Core e não precisa conhecer o banco utilizado.",
        dadosMensagem,
        `repositorio.${chave === "listar" ? "ListarAsync" : "BuscarPorIdAsync"}(...)`,
        fonte(
          handlerUc,
          "var pessoa" +
            (chave === "listar" ? "s" : "") +
            " = await repositorio.",
          9,
        ),
        "No painel Locals, confira o tipo concreto de repositorio: PessoaRepositorio.",
      );
      adicionar(
        "infra",
        "O repositório prepara a consulta",
        chave === "listar"
          ? "AsNoTracking configura leitura sem rastreamento. OrderBy e ThenBy definem a ordem por nome e ID. ToListAsync executa a consulta e materializa a lista."
          : "O repositório procura pelo ID usando AsNoTracking e SingleOrDefaultAsync. A operação aguarda o banco e retorna uma Pessoa ou null.",
        "A implementação de acesso aos dados pertence à Infrastructure.",
        chave === "listar" ? "Pedido de listagem." : json({ id }),
        chave === "listar"
          ? "Consulta EF com ordenação e ToListAsync."
          : "Consulta EF filtrada pelo ID.",
        fonte(
          repositorio,
          chave === "listar"
            ? "public async Task<List<Pessoa>> ListarAsync"
            : "public async Task<Pessoa?> BuscarPorIdAsync",
          8,
        ),
        "Pare antes do await. Ao avançar com F10, a operação aguardará o banco. Consulte a saída de logs do EF para ver o SQL real.",
      );
      adicionar(
        "sqlite",
        "O SQLite devolve os registros",
        "Este passo separa didaticamente o acesso ao banco da materialização feita pelo EF. O SQL abaixo é equivalente e ilustrativo; os comandos efetivamente emitidos aparecem nos logs.",
        "SQLite armazena colunas e registros. Ele não executa os métodos de negócio da classe Pessoa.",
        chave === "listar"
          ? "SELECT Id, Nome, Email FROM Pessoas\nORDER BY Nome, Id;"
          : "SELECT Id, Nome, Email FROM Pessoas\nWHERE Id = @id LIMIT 2;",
        ausente || vazio ? "Nenhum registro." : json(cadastro),
        fonte(
          repositorio,
          chave === "listar"
            ? ".ToListAsync(cancelamento);"
            : ".SingleOrDefaultAsync",
          4,
        ),
        "Não há um método C# adicional para este passo. A execução está dentro da operação assíncrona do EF.",
      );
      if (!ausente && !vazio) {
        adicionar(
          "core",
          "O EF reconstrói o modelo",
          "O EF usa o construtor privado de Pessoa e os conversores do DbContext. Para valores não nulos, RestaurarNome e RestaurarEmail chamam as fábricas do Core. Nenhum PessoaCriada é registrado nessa leitura.",
          "A Infra conhece o domínio para reconstruí-lo; o domínio não conhece o EF. A validação continua nas fábricas.",
          json(cadastro),
          'Pessoa existente\nNome { Valor = "Ana" }\nEmail { Valor = "ana@example.com" }\nEventos: []',
          fonte(
            core + "Aggregates/PessoaAggregate/DomainObjects/Nome.cs",
            "public static Nome Criar",
            12,
          ),
          "Para entrar na fábrica, coloque um breakpoint em Nome.Criar ou Email.Criar. Se o atributo do banco for null, seu conversor não chama a fábrica.",
        );
        // Esta chamada veio dos conversores do EF, e devolve o valor à Infra.
        passos.at(-1).retornoPara = "infra";
      }
      if (ausente) {
        const retorno = chave === "buscar" ? "null" : "false";
        adicionar(
          "usecases",
          "O cadastro não foi encontrado",
          "O repositório retornou null. O handler encerra o caso de uso sem chamar mudanças no agregado nem solicitar gravação.",
          "A ausência do cadastro é tratada pelo caso de uso; o status HTTP é escolhido pela API.",
          "pessoa = null",
          `Retorno do handler: ${retorno}`,
          fonte(handlerUc, "if (pessoa is null)", 7),
          "Observe a condição e o retorno. Nenhuma validação dos novos atributos é executada na alteração com ID inexistente.",
        );
        adicionar(
          "api",
          "404 · pessoa não encontrada",
          "O resultado retorna pelo Mediator. A API converte a ausência em uma resposta Problem Details com status 404.",
          "O UseCase não precisa conhecer HTTP para indicar ausência.",
          `Resultado: ${retorno}`,
          'HTTP 404 Not Found\n{ "title": "Pessoa não encontrada.", "status": 404 }',
          fonte(
            handlerApi,
            chave === "buscar"
              ? "if (pessoa is null)"
              : chave === "alterar"
                ? "if (!encontrou)"
                : "if (!removeu)",
            7,
          ),
          "Confira que o resultado de Send é null ou false e que a resposta é construída na API.",
        );
        return { passos, request, op };
      }
    }

    if (escrita) {
      adicionar(
        "core",
        invalido
          ? "Email interrompe o fluxo"
          : "As fábricas constroem valores válidos",
        invalido
          ? "Email.Criar recebe email-invalido, rejeita o formato e lança ValorInvalidoException. Nenhum novo estado é aplicado ao agregado e nenhuma gravação é solicitada."
          : "Nome.Criar rejeita texto vazio e normaliza as pontas. Email.Criar verifica a representação aceita pelo domínio. Os dois objetos são construídos antes de alterar o estado da Pessoa.",
        "Cada Value Object protege o significado e as condições do seu próprio valor.",
        json(entradaDados),
        invalido
          ? 'ValorInvalidoException\nCampo: "email"'
          : `Nome { Valor = "${entradaDados.nome}" }\nEmail { Valor = "${email}" }`,
        fonte(
          core + "Aggregates/PessoaAggregate/DomainObjects/Email.cs",
          invalido ? "if (email.Contains" : "public static Email Criar",
          18,
        ),
        "Entre em Email.Criar com F11. Em uma falha de domínio, o fluxo seguirá para o tratamento de exceções da API.",
      );
      if (invalido) {
        adicionar(
          "api",
          "400 · a API traduz a exceção",
          "TratamentoExcecoes reconhece ValorInvalidoException e produz ValidationProblem. O erro de domínio é convertido em um contrato HTTP nesta borda.",
          "Nome e Email não precisam saber o que é status 400 ou Problem Details.",
          'ValorInvalidoException\nCampo: "email"',
          'HTTP 400 Bad Request\n{ "status": 400, "errors": { "email": ["Informe um endereço de e-mail válido."] } }',
          fonte(
            api + "Erros/TratamentoExcecoes.cs",
            "if (excecao is not ValorInvalidoException",
            20,
          ),
          "Coloque um breakpoint em TryHandleAsync. Confira que AdicionarAsync/AtualizarAsync não foram chamados.",
        );
        return { passos, request, op };
      }
      adicionar(
        "core",
        chave === "criar"
          ? "Pessoa cria sua identidade e seu estado"
          : iguais
            ? "Pessoa reconhece que nada mudou"
            : "Pessoa altera seu próprio estado",
        chave === "criar"
          ? "Pessoa.Criar usa os valores válidos, gera um novo Guid e registra PessoaCriada em memória. O evento ainda não comprova que o banco foi gravado."
          : iguais
            ? "AlterarDados compara os Value Objects por valor. Como Nome e Email são iguais aos atuais, retorna false e não registra DadosPessoaAlterados."
            : "AlterarDados substitui Nome e Email, preserva o Id e registra DadosPessoaAlterados. O evento guarda os valores daquele momento.",
        "O agregado controla a mudança do estado que ele protege.",
        chave === "criar"
          ? "Nome e Email válidos."
          : `Pessoa existente: ${json(cadastro)}\nNovos valores: ${json(entradaDados)}`,
        chave === "criar"
          ? `${json(cadastro)}\nEventos: [PessoaCriada]\nID ilustrativo; o real é gerado.`
          : iguais
            ? "AlterarDados: false\nEventos: []\nID preservado."
            : `${json({ id, ...entradaDados })}\nEventos: [DadosPessoaAlterados]`,
        fonte(
          pessoa,
          chave === "criar"
            ? "public static Pessoa Criar"
            : "public bool AlterarDados",
          17,
        ),
        "Inspecione Id, Nome, Email e Eventos. A interface IAggregateRoot apenas identifica o papel da classe.",
      );
      adicionar(
        "usecases",
        iguais
          ? "O caso de uso evita uma gravação"
          : "O caso de uso solicita a gravação",
        iguais
          ? "O false de AlterarDados indica que o estado não mudou. O handler pula AtualizarAsync e retorna true porque a pessoa foi encontrada. O retorno do handler tem significado diferente do retorno do agregado."
          : `Depois da ação do domínio, o handler chama ${op.metodo}. A persistência continua atrás de IPessoaRepositorio.`,
        "Cabe à orquestração decidir quando solicitar a persistência e qual resultado devolver.",
        iguais
          ? "Pessoa encontrada; AlterarDados = false."
          : "Pessoa pronta para persistir.",
        iguais
          ? "Handler retorna true.\nSem Update e sem SaveChangesAsync."
          : `Aguarda repositorio.${op.metodo}(pessoa, cancelamento).`,
        fonte(
          handlerUc,
          chave === "criar"
            ? "await repositorio.AdicionarAsync"
            : "if (pessoa.AlterarDados",
          9,
        ),
        "Na alteração, compare o bool devolvido por AlterarDados com o bool retornado pelo handler.",
      );
      if (!iguais) {
        adicionar(
          "infra",
          "O EF prepara e salva a mudança",
          `PessoaRepositorio chama ${chave === "criar" ? "Add" : "Update"} e aguarda SaveChangesAsync. Os conversores de Nome e Email extraem Valor para as colunas de texto.`,
          "Somente a Infra conhece as operações do EF e a representação do SQLite.",
          "Pessoa com Value Objects.",
          "SaveChangesAsync em execução.\nEventos ignorados no mapeamento.",
          fonte(repositorio, op.marcadorBanco, 5),
          "O breakpoint antes de SaveChangesAsync é o ponto para observar a entidade antes da gravação.",
        );
        adicionar(
          "sqlite",
          "O banco confirma a gravação",
          "O SQLite executa a instrução gerada pelo EF. Só depois de SaveChangesAsync terminar sem erro o caso de uso devolve sucesso.",
          "Persistir é diferente de apenas mudar o objeto em memória.",
          chave === "criar"
            ? "INSERT INTO Pessoas (Id, Nome, Email)\nVALUES (@id, @nome, @email);"
            : "UPDATE Pessoas SET Nome = @nome, Email = @email\nWHERE Id = @id;\n-- SQL equivalente, ilustrativo.",
          "Operação concluída no banco.",
          fonte(repositorio, `public async Task ${op.metodo}`, 7),
          "Avance o await e observe os logs do EF. Exceções de persistência impedem o retorno de sucesso.",
        );
      }
    } else if (chave === "remover") {
      adicionar(
        "usecases",
        "O caso de uso solicita a exclusão",
        "A pessoa foi encontrada. O handler solicita RemoverAsync pelo contrato. Não há regra adicional de exclusão nem estado de exclusão lógica neste domínio.",
        "Uma exclusão física não exige inventar um método vazio Pessoa.Remover.",
        "Pessoa existente.",
        "repositorio.RemoverAsync(pessoa, cancelamento)",
        fonte(handlerUc, "await repositorio.RemoverAsync", 5),
        "Veja que o handler verifica a existência antes de solicitar a exclusão.",
      );
      adicionar(
        "infra",
        "O EF remove e persiste",
        "O repositório marca a Pessoa como removida e aguarda SaveChangesAsync. Nenhum evento de remoção é criado nesta solução.",
        "A exclusão física do registro é executada pelo mecanismo de persistência.",
        "Pessoa existente.",
        "SaveChangesAsync em execução.",
        fonte(repositorio, "banco.Pessoas.Remove(pessoa);", 5),
        "Inspecione o estado da entidade no contexto antes de SaveChangesAsync.",
      );
      adicionar(
        "sqlite",
        "O registro é excluído",
        "O banco executa a exclusão. Após a confirmação, o handler retorna true e a API pode responder sucesso.",
        "O registro sai do banco; não há atributo Excluida na Pessoa.",
        "DELETE FROM Pessoas WHERE Id = @id;\n-- SQL equivalente, ilustrativo.",
        "Registro removido.",
        fonte(repositorio, "public async Task RemoverAsync", 7),
        "Depois do retorno, buscar o mesmo ID deverá responder 404.",
      );
    } else {
      adicionar(
        "usecases",
        "O resultado vira um DTO",
        chave === "listar"
          ? "O handler projeta cada Pessoa para PessoaResumoDto, com ID e nome. Uma lista sem registros gera uma lista vazia, sem erro."
          : "O handler projeta a entidade para PessoaDto, com ID, nome e e-mail. Os atributos voltam a ser valores simples para transportar o resultado.",
        "DTOs permitem devolver o resultado sem expor o agregado e sua coleção de eventos.",
        vazio ? "List<Pessoa>: []" : json(cadastro),
        chave === "listar"
          ? `List<PessoaResumoDto>\n${json(vazio ? [] : [{ id, nome }])}`
          : `PessoaDto\n${json(cadastro)}`,
        fonte(
          handlerUc,
          chave === "listar" ? "return pessoas.Select" : "return new PessoaDto",
          4,
        ),
        "Inspecione pessoas antes e depois da projeção. A listagem não inclui Email no DTO.",
      );
      if (!vazio) {
        adicionar(
          "api",
          "O DTO vira o contrato externo",
          "PessoaMapeamento converte o resultado interno em um Response da API. Na listagem, Select executa o mapeamento para cada item quando ToList materializa a lista.",
          "O resultado do UseCase e a representação pública podem evoluir separadamente.",
          chave === "listar"
            ? "PessoaResumoDto: Id e Nome."
            : "PessoaDto: Id, Nome e Email.",
          chave === "listar"
            ? "PessoaResumoResposta: Id e Nome."
            : "PessoaResposta: Id, Nome e Email.",
          fonte(
            api + "Endpoints/Pessoas/PessoaMapeamento.cs",
            chave === "listar"
              ? "internal static PessoaResumoResposta"
              : "internal static PessoaResposta",
            5,
          ),
          "Coloque o breakpoint em ParaResposta. Ele será atingido por item; com lista vazia não é chamado.",
        );
      }
    }

    const resposta =
      chave === "criar"
        ? `HTTP 201 Created\nLocation: /pessoas/${id}\n${json({ id })}`
        : chave === "listar"
          ? `HTTP 200 OK\n${json(vazio ? [] : [{ id, nome }])}`
          : chave === "buscar"
            ? `HTTP 200 OK\n${json(cadastro)}`
            : "HTTP 204 No Content\nSem corpo de resposta.";
    adicionar(
      "api",
      chave === "criar"
        ? "201 · pessoa criada"
        : chave === "listar"
          ? vazio
            ? "200 · uma lista vazia"
            : "200 · lista de resumos"
          : chave === "buscar"
            ? "200 · detalhe da pessoa"
            : "204 · operação concluída",
      "O resultado voltou pelo Mediator. A API escolhe o status e o corpo. O ASP.NET executa o IResult e serializa o conteúdo em JSON quando há corpo.",
      "A representação HTTP pertence à borda da aplicação.",
      chave === "criar"
        ? "Guid retornado pelo handler."
        : escrita || chave === "remover"
          ? "true: pessoa encontrada e operação concluída."
          : vazio
            ? "Lista vazia."
            : "Resultado mapeado para Response.",
      resposta,
      fonte(
        handlerApi,
        chave === "criar"
          ? "return Results.Created"
          : chave === "listar" || chave === "buscar"
            ? "return Results.Ok"
            : "return Results.NoContent",
        4,
      ),
      "Confira o status no Swagger ou cliente HTTP. Após retornar IResult, a escrita da resposta é executada pelo ASP.NET.",
    );
    return { passos, request, op };
  }
  window.GUIA_FLUXOS = { operacoes, construirFluxo };
})();

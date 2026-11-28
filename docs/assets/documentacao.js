(() => {
  "use strict";
  const $ = (s) => document.querySelector(s);
  const $$ = (s) => [...document.querySelectorAll(s)];
  const descricoes = {
    api: {
      titulo: "API · a comunicação com o mundo externo",
      texto:
        "Recebe HTTP, aplica o contrato do Request, envia a mensagem pelo Mediator, converte o resultado para Response e escolhe o status. Na inicialização, conecta as implementações de infraestrutura.",
      caminho: "src/ServiceRequests.Api/Endpoints/Pessoas/",
      limite:
        "A regra que define um Email válido permanece no Core. A API transforma uma rejeição dessa regra em uma resposta HTTP.",
    },
    usecases: {
      titulo: "UseCases · a coordenação da ação",
      texto:
        "Contém Commands, Queries, handlers e DTOs. Um handler reúne os passos necessários para concluir a ação: carregar, chamar o domínio e solicitar persistência pelo contrato.",
      caminho: "src/ServiceRequests.UseCases/Pessoas/",
      limite:
        "Referencia Core e Mediator.Abstractions. Não referencia Infrastructure, ASP.NET ou EF. Interfaces diretas também poderiam representar os casos de uso.",
    },
    core: {
      titulo: "Core · o significado e as regras",
      texto:
        "Pessoa controla a criação e a alteração de seu estado. Nome e Email protegem seus valores. O contrato IPessoaRepositorio define as operações de persistência necessárias ao cadastro.",
      caminho: "src/ServiceRequests.Core/Aggregates/PessoaAggregate/",
      limite:
        "Não referencia as outras camadas e não possui pacotes externos. IAggregateRoot é um marcador; os comportamentos estão implementados em Pessoa.",
    },
    infra: {
      titulo: "Infrastructure · os mecanismos concretos",
      texto:
        "PessoaRepositorio implementa IPessoaRepositorio. PessoasDbContext mapeia Pessoa e seus valores para SQLite; as migrações evoluem o schema do banco. Conhecer tipos do Core faz parte dessa responsabilidade.",
      caminho: "src/ServiceRequests.Infrastructure/Persistencia/",
      limite:
        "Referencia Core e usa EF Core/SQLite. Os conversores reutilizam as fábricas do domínio, sem redefinir as regras de Nome e Email.",
    },
  };
  function mostrarCamada(chave) {
    const info = descricoes[chave];
    const artigo = $("#camada-detalhe");
    const titulo = document.createElement("h3");
    titulo.textContent = info.titulo;
    const texto = document.createElement("p");
    texto.textContent = info.texto;
    const caminho = document.createElement("code");
    caminho.textContent = info.caminho;
    const limite = document.createElement("p");
    limite.className = "boundary";
    limite.textContent = info.limite;
    artigo.replaceChildren(titulo, texto, caminho, limite);
    $$("[data-camada]").forEach((botao) =>
      botao.setAttribute(
        "aria-pressed",
        String(botao.dataset.camada === chave),
      ),
    );
  }
  $$("[data-camada]").forEach((botao) =>
    botao.addEventListener("click", () => mostrarCamada(botao.dataset.camada)),
  );
  if ($("#camada-detalhe")) mostrarCamada("api");
  $$("[data-diagrama]").forEach((botao) =>
    botao.addEventListener("click", () => {
      const dependencias = botao.dataset.diagrama === "dependencias";
      $("#diagrama-dependencias").hidden = !dependencias;
      $("#diagrama-execucao").hidden = dependencias;
      $$("[data-diagrama]").forEach((outro) =>
        outro.setAttribute("aria-pressed", String(outro === botao)),
      );
    }),
  );
  const tempos = {
    scoped: {
      objetos: ["A1", "A1", "B1"],
      texto:
        "Scoped: as duas resoluções do mesmo serviço no escopo A recebem a mesma instância A1. No escopo B, recebem outra instância B1. No ASP.NET, normalmente cada requisição cria um escopo.",
    },
    transient: {
      objetos: ["A1", "A2", "B1"],
      texto:
        "Transient: cada resolução cria uma instância. Mesmo dentro da requisição A, a primeira resolução recebe A1 e a segunda recebe A2.",
    },
    singleton: {
      objetos: ["S1", "S1", "S1"],
      texto:
        "Singleton: todas essas resoluções compartilham S1 durante a vida do mesmo container. As requisições A e B acessam o mesmo objeto. Isso exige cuidados com estado compartilhado e concorrência.",
    },
  };
  function mostrarTempo() {
    const tempo = tempos[$("#tempo-vida").value];
    ["#instancia-a1", "#instancia-a2", "#instancia-b1"].forEach(
      (seletor, i) => {
        $(seletor).textContent = tempo.objetos[i];
      },
    );
    $("#tempo-explicacao").textContent = tempo.texto;
  }
  if ($("#tempo-vida")) {
    $("#tempo-vida").addEventListener("change", mostrarTempo);
    mostrarTempo();
  }

  if ($("#snapshot-info") && window.CODIGO_PROJETO) {
    const copia = window.CODIGO_PROJETO;
    const data = new Date(copia.geradoEmUtc).toLocaleDateString("pt-BR", {
      timeZone: "America/Fortaleza",
    });
    $("#snapshot-info").textContent =
      `Cópia gerada em ${data}, com ${Object.keys(copia.arquivos).length} arquivos C#. Os números de linha correspondem a essa cópia.`;
  }
})();

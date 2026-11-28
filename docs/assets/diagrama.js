/* Desenha conexões a partir das posições reais dos componentes HTML.
   O simulador controla o relógio; esta classe só representa seu estado visual. */
(() => {
  "use strict";
  const nomes = {
    cliente: "Cliente",
    api: "API",
    mediator: "Mediator",
    usecases: "UseCases",
    core: "Core",
    infra: "Infrastructure",
    sqlite: "SQLite",
  };
  const pares = [
    ["cliente", "api"],
    ["api", "mediator"],
    ["mediator", "usecases"],
    ["usecases", "core"],
    ["usecases", "infra"],
    ["infra", "core"],
    ["infra", "sqlite"],
  ];
  const acoes = {
    "cliente:api": "requisição HTTP",
    "api:cliente": "resposta HTTP entregue",
    "api:mediator": "envio do Command ou Query",
    "mediator:usecases": "handler selecionado",
    "usecases:core": "execução das fábricas ou do agregado",
    "core:usecases": "retorno do domínio",
    "usecases:infra": "chamada por IPessoaRepositorio",
    "infra:sqlite": "operação de banco pelo EF",
    "sqlite:infra": "resultado do banco",
    "infra:core": "reconstrução dos Value Objects",
    "core:infra": "valor reconstruído devolvido ao EF",
    "infra:usecases": "retorno do repositório",
    "usecases:mediator": "resultado do caso de uso",
    "mediator:api": "resultado de Send",
  };
  class DiagramaExecucao {
    constructor(aoSelecionar) {
      this.board = document.querySelector("#execution-board");
      this.svg = document.querySelector("#execution-wires");
      this.path = document.querySelector("#conexao-ativa");
      this.packet = document.querySelector("#pacote");
      this.caption = document.querySelector("#transicao");
      this.nos = Object.fromEntries(
        [...this.board.querySelectorAll("[data-no]")].map((no) => [
          no.dataset.no,
          no,
        ]),
      );
      this.atual = "cliente";
      this.movimento = null;
      Object.entries(this.nos).forEach(([chave, no]) =>
        no.addEventListener("click", () => aoSelecionar(chave)),
      );
      this.resize = new ResizeObserver(() => this.redesenhar());
      this.resize.observe(this.board);
      this.redesenhar();
    }
    pontos(chave) {
      const box = this.nos[chave].getBoundingClientRect();
      const board = this.board.getBoundingClientRect();
      return {
        x: box.left - board.left + box.width / 2,
        y: box.top - board.top + box.height / 2,
        top: box.top - board.top,
        bottom: box.bottom - board.top,
        left: box.left - board.left,
        right: box.right - board.left,
      };
    }
    caminho(de, para) {
      const a = this.pontos(de),
        b = this.pontos(para);
      if (Math.abs(a.y - b.y) < 10) {
        const x1 = b.x > a.x ? a.right : a.left;
        const x2 = b.x > a.x ? b.left : b.right;
        return `M ${x1} ${a.y} L ${x2} ${b.y}`;
      }
      const y1 = b.y > a.y ? a.bottom : a.top;
      const y2 = b.y > a.y ? b.top : b.bottom;
      const meio = (y1 + y2) / 2;
      return `M ${a.x} ${y1} C ${a.x} ${meio}, ${b.x} ${meio}, ${b.x} ${y2}`;
    }
    redesenhar() {
      this.svg.setAttribute(
        "viewBox",
        `0 0 ${this.board.clientWidth} ${this.board.clientHeight}`,
      );
      const linhas = document.createDocumentFragment();
      pares.forEach(([de, para]) => {
        const path = document.createElementNS(
          "http://www.w3.org/2000/svg",
          "path",
        );
        path.setAttribute("d", this.caminho(de, para));
        path.setAttribute("class", "base-wire");
        linhas.append(path);
      });
      document.querySelector("#conexoes").replaceChildren(linhas);
      if (this.movimento)
        this.mover(
          this.movimento.de,
          this.movimento.para,
          this.movimento.fracao,
          this.movimento.erro,
        );
      else this.posicionar(this.atual);
    }
    preparar(passos, op) {
      const contagens = {};
      passos.forEach(
        (p) => (contagens[p.camada] = (contagens[p.camada] || 0) + 1),
      );
      Object.entries(this.nos).forEach(([chave, no]) => {
        const habilitado = chave === "cliente" || !!contagens[chave];
        no.disabled = !habilitado;
        no.classList.toggle("is-unused", !habilitado);
        no.classList.remove("is-active", "is-visited");
        no.querySelector(".node-count").textContent = contagens[chave] || 0;
        no.setAttribute(
          "aria-label",
          `${nomes[chave]} · ${habilitado ? "inspecionar participação" : "não participa deste cenário"}`,
        );
      });
      document.querySelector("#componente-api").textContent =
        `${op.nome}${op.nome === "Listar" ? "Pessoas" : "Pessoa"}Handler`;
      document.querySelector("#componente-mediator").textContent = op.mensagem;
      document.querySelector("#componente-usecases").textContent =
        `${op.mensagem}Handler`;
      this.ativar("cliente");
      this.posicionar("cliente");
      this.path.setAttribute("d", "");
      this.svg.classList.remove("is-error");
      this.caption.textContent = "Pronto. A requisição começa no cliente HTTP.";
    }
    ativar(chave) {
      this.atual = chave;
      Object.entries(this.nos).forEach(([nome, no]) => {
        no.classList.toggle("is-active", nome === chave);
        if (nome === chave) no.classList.add("is-visited");
      });
    }
    posicionar(chave) {
      this.movimento = null;
      const ponto = this.pontos(chave);
      this.packet.removeAttribute("hidden");
      // Entre deslocamentos, o pacote fica junto à borda do componente.
      this.packet.setAttribute(
        "transform",
        `translate(${ponto.x},${ponto.bottom + 9})`,
      );
    }
    mover(de, para, fracao, erro = false) {
      this.movimento = { de, para, fracao, erro };
      this.path.setAttribute("d", this.caminho(de, para));
      this.svg.classList.toggle("is-error", erro);
      const p = this.path.getPointAtLength(this.path.getTotalLength() * fracao);
      this.packet.removeAttribute("hidden");
      this.packet.setAttribute("transform", `translate(${p.x},${p.y})`);
    }
    chegada(chave) {
      this.ativar(chave);
      this.posicionar(chave);
    }
    pausar(pausado) {
      this.board.classList.toggle("is-paused", pausado);
    }
    descrever(de, para, erro) {
      const acao =
        erro && ["core", "usecases", "mediator"].includes(de)
          ? "propagação da exceção até a API"
          : acoes[de + ":" + para];
      const texto = `${nomes[de]} → ${nomes[para]} · ${acao || "retorno do controle"}`;
      this.caption.textContent = texto;
      return texto;
    }
    rota(de, para, anterior) {
      // Na leitura, o valor volta ao EF; só depois o await retorna ao UseCase.
      if (de === "core" && anterior?.retornoPara === "infra") {
        if (para === "usecases") return ["core", "infra", "usecases"];
        if (para === "core") return ["core", "infra", "usecases", "core"];
      }
      // Fábricas de valores e comportamento do agregado são chamadas distintas do UseCase.
      if (de === "core" && para === "core") return ["core", "usecases", "core"];
      if (de === para) return [de];
      const fila = [[de]],
        visitados = new Set([de]);
      while (fila.length) {
        const rota = fila.shift(),
          ultimo = rota.at(-1);
        for (const par of pares) {
          const vizinho =
            par[0] === ultimo ? par[1] : par[1] === ultimo ? par[0] : null;
          if (!vizinho || visitados.has(vizinho)) continue;
          if (vizinho === para) return [...rota, vizinho];
          visitados.add(vizinho);
          fila.push([...rota, vizinho]);
        }
      }
      throw new Error(`Não existe conexão entre ${de} e ${para}.`);
    }
  }
  window.DiagramaExecucao = DiagramaExecucao;
})();

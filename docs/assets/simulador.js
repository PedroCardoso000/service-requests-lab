/* Relógio único para animação, pausa e navegação. O código exibido é uma cópia
   do projeto; o simulador não interpreta C# e não faz chamadas à aplicação. */
(() => {
  "use strict";
  const $ = (seletor) => document.querySelector(seletor);
  const $$ = (seletor) => [...document.querySelectorAll(seletor)];
  const nomes = {
    api: "API",
    mediator: "Mediator",
    usecases: "UseCases",
    core: "Core",
    infra: "Infrastructure",
    sqlite: "SQLite",
  };
  const movimentoReduzido = matchMedia("(prefers-reduced-motion: reduce)");
  let operacao = "listar",
    cenario = "sucesso",
    indice = 0,
    fluxo,
    diagrama;
  let fila = [],
    quadro = null,
    ultimoTempo = null,
    rodando = false,
    iniciou = false,
    entregue = false;
  const visitadas = new Set();

  function trecho(etapa) {
    const texto = window.CODIGO_PROJETO?.arquivos[etapa.arquivo];
    if (typeof texto !== "string")
      throw new Error(
        `Fonte não encontrada: ${etapa.arquivo}. Execute scripts/atualizar-documentacao.ps1.`,
      );
    const linhas = texto.split(/\r?\n/),
      alvo = linhas.findIndex((l) => l.includes(etapa.marcador));
    if (alvo < 0)
      throw new Error(
        `Revise fluxos.js: marcador não encontrado em ${etapa.arquivo}: ${etapa.marcador}`,
      );
    const inicio = Math.max(0, alvo - 2);
    return { linhas: linhas.slice(inicio, alvo + etapa.linhas), inicio, alvo };
  }
  function mostrarCodigo(etapa) {
    const { linhas, inicio, alvo } = trecho(etapa);
    const fragmento = document.createDocumentFragment();
    linhas.forEach((texto, deslocamento) => {
      const linha = document.createElement("span");
      linha.className =
        "code-line" + (inicio + deslocamento === alvo ? " highlight" : "");
      const numero = document.createElement("span");
      numero.className = "line-number";
      numero.setAttribute("aria-hidden", "true");
      numero.textContent = inicio + deslocamento + 1;
      linha.append(numero, document.createTextNode(texto));
      fragmento.append(linha);
    });
    $("#etapa-codigo").replaceChildren(fragmento);
    $("#codigo-caminho").textContent = etapa.arquivo;
    $("#codigo-link").href = "../" + etapa.arquivo;
    $("#etapa-breakpoint").textContent =
      `${etapa.arquivo.split("/").pop()}, linha ${alvo + 1}: ${etapa.marcador.trim()}`;
    $("#etapa-observar").textContent = etapa.observar;
    $(".source-code").scrollTop = 0;
  }
  function controles(estado) {
    const status = {
      pronto: "Pronto para iniciar",
      executando: "Em execução",
      pausado: "Execução pausada",
      concluido: "Resposta entregue",
      inspecao: "Inspeção de etapa",
    };
    $("#estado-execucao").textContent = status[estado];
    $("#estado-execucao").dataset.estado = estado;
    $("#reproduzir").disabled = rodando;
    $("#reproduzir").textContent = entregue
      ? "↺ Reproduzir"
      : iniciou || fila.length
        ? "▶ Continuar"
        : "▶ Iniciar";
    $("#pausar").disabled = !rodando;
    $("#anterior").disabled = indice === 0;
    $("#proximo").disabled = indice === fluxo.passos.length - 1 && entregue;
    diagrama.pausar(!rodando);
  }
  function renderizarEtapa() {
    const atual = fluxo.passos[indice];
    $("#etapa-camada").className = "badge " + atual.camada;
    $("#etapa-camada").textContent = nomes[atual.camada];
    $("#etapa-contador").textContent =
      `${String(indice + 1).padStart(2, "0")} / ${String(fluxo.passos.length).padStart(2, "0")}`;
    $("#controle-etapa").textContent =
      `${indice + 1} de ${fluxo.passos.length}`;
    $("#passo-acao").textContent = iniciou
      ? "ETAPA EM INSPEÇÃO"
      : "PRÉVIA DA PRIMEIRA ETAPA";
    $("#etapa-titulo").textContent = atual.titulo;
    $("#etapa-explicacao").textContent = atual.explicacao;
    $("#etapa-motivo").textContent = atual.motivo;
    $("#etapa-entrada").textContent = atual.entrada;
    $("#etapa-saida").textContent = atual.saida;
    mostrarCodigo(atual);
    $$("#lista-etapas button").forEach((botao, i) => {
      if (i === indice) botao.setAttribute("aria-current", "step");
      else botao.removeAttribute("aria-current");
      botao.classList.toggle("done", visitadas.has(i));
    });
    $("#progresso").setAttribute("aria-valuemax", fluxo.passos.length);
    $("#progresso").setAttribute("aria-valuenow", indice + 1);
    $("#progresso span").style.width =
      `${((indice + 1) / fluxo.passos.length) * 100}%`;
    $("#simulador-status").textContent =
      `${fluxo.op.nome}. ${fluxo.op.cenarios[cenario]}. Etapa ${indice + 1} de ${fluxo.passos.length}: ${atual.titulo}. ${nomes[atual.camada]}.`;
  }
  function registrarConexao(texto) {
    const lista = $("#historico-conexoes");
    if (lista.dataset.iniciada !== "true") {
      lista.replaceChildren();
      lista.dataset.iniciada = "true";
    }
    const li = document.createElement("li");
    li.textContent = texto;
    lista.append(li);
    lista.scrollTop = lista.scrollHeight;
  }
  function cancelar() {
    rodando = false;
    if (quadro !== null) cancelAnimationFrame(quadro);
    quadro = null;
    ultimoTempo = null;
    fila = [];
  }
  function pausar() {
    rodando = false;
    if (quadro !== null) cancelAnimationFrame(quadro);
    quadro = null;
    ultimoTempo = null;
    controles(entregue ? "concluido" : "pausado");
  }
  function tarefa(
    duracao,
    iniciar = () => {},
    atualizar = () => {},
    concluir = () => {},
  ) {
    return {
      duracao,
      iniciar,
      atualizar,
      concluir,
      decorrido: 0,
      iniciada: false,
    };
  }
  function programarConexao(de, para, erro) {
    let descricao = "";
    fila.push(
      tarefa(
        movimentoReduzido.matches ? 0 : 900,
        () => {
          descricao = diagrama.descrever(de, para, erro);
        },
        (fracao) => diagrama.mover(de, para, fracao, erro),
        () => {
          diagrama.chegada(para);
          registrarConexao(descricao);
        },
      ),
    );
  }
  function programarEtapa(alvo, origem, anterior, permanencia = 3600) {
    const etapa = fluxo.passos[alvo];
    const erro = cenario === "invalido" && etapa.camada === "api";
    const rota = diagrama.rota(origem, etapa.camada, anterior);
    for (let i = 1; i < rota.length; i++)
      programarConexao(rota[i - 1], rota[i], erro);
    fila.push(
      tarefa(0, () => {
        indice = alvo;
        iniciou = true;
        visitadas.add(alvo);
        diagrama.chegada(etapa.camada);
        diagrama.caption.textContent = `${nomes[etapa.camada]} · ${etapa.titulo}`;
        renderizarEtapa();
        controles("executando");
      }),
    );
    if (permanencia) fila.push(tarefa(permanencia));
  }
  function programarResposta() {
    programarConexao(
      "api",
      "cliente",
      /HTTP 4\d\d/.test(fluxo.passos.at(-1).saida),
    );
    fila.push(
      tarefa(0, () => {
        entregue = true;
        $("#simulador-status").textContent =
          `Execução concluída: ${fluxo.passos.at(-1).titulo}. A resposta chegou ao cliente HTTP.`;
      }),
    );
  }
  function avancarRelogio(tempo) {
    if (!rodando) return;
    const delta = ultimoTempo === null ? 0 : Math.max(0, tempo - ultimoTempo);
    ultimoTempo = tempo;
    const fase = fila[0];
    if (!fase) {
      rodando = false;
      quadro = null;
      ultimoTempo = null;
      controles(entregue ? "concluido" : "inspecao");
      return;
    }
    if (!fase.iniciada) {
      fase.iniciada = true;
      fase.iniciar();
    }
    fase.decorrido += delta * Number($("#velocidade").value);
    const fracao = fase.duracao
      ? Math.min(1, fase.decorrido / fase.duracao)
      : 1;
    fase.atualizar(fracao);
    if (fracao === 1) {
      fase.concluir();
      fila.shift();
    }
    quadro = requestAnimationFrame(avancarRelogio);
  }
  function tocar() {
    if (rodando) return;
    rodando = true;
    ultimoTempo = null;
    controles("executando");
    quadro = requestAnimationFrame(avancarRelogio);
  }
  function reproduzir() {
    if (entregue) reiniciar();
    if (!fila.length) {
      if (!iniciou) programarEtapa(0, "cliente", null);
      else fila.push(tarefa(1800));
      for (let i = indice + 1; i < fluxo.passos.length; i++)
        programarEtapa(i, fluxo.passos[i - 1].camada, fluxo.passos[i - 1]);
      programarResposta();
    }
    tocar();
  }
  function irParaEtapa(alvo) {
    if (alvo < 0 || alvo >= fluxo.passos.length) return;
    cancelar();
    entregue = false;
    if (iniciou && alvo < indice) {
      // Voltar é uma inspeção: não simula desfazer INSERT, UPDATE ou DELETE.
      indice = alvo;
      diagrama.chegada(fluxo.passos[alvo].camada);
      diagrama.caption.textContent = `Inspeção da etapa ${alvo + 1} · sem executar uma operação inversa.`;
      registrarConexao(`Inspeção: voltou à etapa ${alvo + 1}`);
      renderizarEtapa();
      controles("inspecao");
      return;
    }
    const inicio = iniciou ? indice + 1 : 0;
    diagrama.chegada(iniciou ? fluxo.passos[indice].camada : "cliente");
    // Selecionar uma etapa futura percorre todas as conexões intermediárias reais.
    for (let i = inicio; i <= alvo; i++) {
      programarEtapa(
        i,
        i === 0 ? "cliente" : fluxo.passos[i - 1].camada,
        fluxo.passos[i - 1],
        0,
      );
    }
    if (alvo === fluxo.passos.length - 1) programarResposta();
    tocar();
  }
  function reiniciar() {
    cancelar();
    indice = 0;
    iniciou = false;
    entregue = false;
    visitadas.clear();
    diagrama.preparar(fluxo.passos, fluxo.op);
    const historico = $("#historico-conexoes");
    historico.dataset.iniciada = "false";
    const li = document.createElement("li");
    li.textContent = "Aguardando início.";
    historico.replaceChildren(li);
    renderizarEtapa();
    controles("pronto");
  }
  function inspecionarComponente(chave) {
    if (chave === "cliente") {
      irParaEtapa(fluxo.passos.length - 1);
      return;
    }
    const posteriores = fluxo.passos
      .map((p, i) => (p.camada === chave ? i : -1))
      .filter((i) => i >= 0);
    if (!posteriores.length) return;
    irParaEtapa(posteriores.find((i) => i > indice) ?? posteriores[0]);
  }
  function carregarFluxo() {
    cancelar();
    fluxo = window.GUIA_FLUXOS.construirFluxo(operacao, cenario);
    $("#http-metodo").textContent = fluxo.op.verbo;
    $("#http-metodo").className = "verb " + fluxo.op.verbo.toLowerCase();
    $("#http-rota").textContent = fluxo.op.rota;
    $("#copiar-request").textContent = "Copiar exemplo HTTP";
    $("#request-manual")?.remove();
    const lista = document.createDocumentFragment();
    fluxo.passos.forEach((etapa, i) => {
      const li = document.createElement("li"),
        button = document.createElement("button"),
        numero = document.createElement("span"),
        texto = document.createElement("span"),
        camada = document.createElement("small");
      button.type = "button";
      numero.className = "step-index";
      numero.textContent = String(i + 1).padStart(2, "0");
      texto.textContent = etapa.titulo;
      camada.textContent = nomes[etapa.camada];
      texto.append(camada);
      button.append(numero, texto);
      button.addEventListener("click", () => irParaEtapa(i));
      li.append(button);
      lista.append(li);
    });
    $("#lista-etapas").replaceChildren(lista);
    reiniciar();
  }
  function escolherOperacao(chave, caso = "sucesso") {
    operacao = chave;
    cenario = caso;
    $$("[data-operacao]").forEach((b) =>
      b.setAttribute("aria-pressed", String(b.dataset.operacao === chave)),
    );
    const opcoes = document.createDocumentFragment();
    Object.entries(window.GUIA_FLUXOS.operacoes[chave].cenarios).forEach(
      ([valor, titulo]) => {
        const option = document.createElement("option");
        option.value = valor;
        option.textContent = titulo;
        opcoes.append(option);
      },
    );
    $("#cenario").replaceChildren(opcoes);
    $("#cenario").value = caso;
    carregarFluxo();
  }
  async function copiarRequest() {
    try {
      if (!navigator.clipboard?.writeText)
        throw new Error("Clipboard indisponível");
      await navigator.clipboard.writeText(fluxo.request);
      $("#copiar-request").textContent = "Exemplo copiado ✓";
    } catch {
      let campo = $("#request-manual");
      if (!campo) {
        campo = document.createElement("textarea");
        campo.id = "request-manual";
        campo.readOnly = true;
        campo.setAttribute(
          "aria-label",
          "Exemplo HTTP para copiar manualmente",
        );
        campo.style.cssText =
          "display:block;width:calc(100% - 40px);margin:15px 20px;min-height:140px;font-family:monospace;font-size:12px";
        $(".scenario-bar").after(campo);
      }
      campo.value = fluxo.request;
      campo.focus();
      campo.select();
      $("#copiar-request").textContent = "Exemplo selecionado · use Ctrl+C";
    }
  }
  try {
    if (
      !window.GUIA_FLUXOS ||
      !window.CODIGO_PROJETO ||
      !window.DiagramaExecucao
    )
      throw new Error(
        "Mantenha todos os arquivos da pasta assets junto das páginas HTML.",
      );
    Object.entries(window.GUIA_FLUXOS.operacoes).forEach(([chave, op]) => {
      Object.keys(op.cenarios).forEach((caso) =>
        window.GUIA_FLUXOS.construirFluxo(chave, caso).passos.forEach(trecho),
      );
    });
    diagrama = new window.DiagramaExecucao(inspecionarComponente);
    $$("[data-operacao]").forEach((b) =>
      b.addEventListener("click", () => escolherOperacao(b.dataset.operacao)),
    );
    $("#cenario").addEventListener("change", (e) => {
      cenario = e.target.value;
      carregarFluxo();
    });
    $("#reproduzir").addEventListener("click", reproduzir);
    $("#pausar").addEventListener("click", pausar);
    $("#reiniciar").addEventListener("click", reiniciar);
    $("#anterior").addEventListener("click", () => irParaEtapa(indice - 1));
    $("#proximo").addEventListener("click", () => {
      if (indice < fluxo.passos.length - 1) irParaEtapa(indice + 1);
      else if (!entregue) {
        cancelar();
        programarResposta();
        tocar();
      }
    });
    $("#mostrar-codigo").addEventListener("change", (e) => {
      $("#painel-codigo").hidden = !e.target.checked;
      $(".execution-workspace").classList.toggle(
        "code-visible",
        e.target.checked,
      );
    });
    $("#copiar-request").addEventListener("click", copiarRequest);
    document.addEventListener("visibilitychange", () => {
      if (document.hidden && rodando) pausar();
    });
    window.addEventListener("pagehide", cancelar);
    const params = new URLSearchParams(location.search),
      chave = params.get("operacao"),
      caso = params.get("cenario");
    const op = Object.hasOwn(window.GUIA_FLUXOS.operacoes, chave)
      ? chave
      : "listar";
    const opcao = Object.hasOwn(window.GUIA_FLUXOS.operacoes[op].cenarios, caso)
      ? caso
      : "sucesso";
    escolherOperacao(op, opcao);
  } catch (erro) {
    cancelar();
    $("#erro-simulador").hidden = false;
    $("#erro-simulador").textContent =
      "O simulador precisa de revisão: " + erro.message;
    $("#simulador-card").hidden = true;
    console.error(erro);
  }
})();

// Carregado antes dos estilos para restaurar o tema antes da primeira pintura.
(() => {
  "use strict";
  const chave = "laboratorio-pessoa-tema";
  const valido = (tema) => tema === "claro" || tema === "escuro";
  const parametro = new URLSearchParams(location.search).get("tema");
  let salvo;
  try {
    salvo = localStorage.getItem(chave);
  } catch {
    /* O navegador pode restringir armazenamento local. */
  }
  let tema = valido(parametro) ? parametro : valido(salvo) ? salvo : "claro";
  document.documentElement.dataset.tema = tema;

  function atualizarInterface() {
    const escuro = tema === "escuro";
    const botao = document.querySelector("#alternar-tema");
    botao.setAttribute(
      "aria-label",
      escuro ? "Ativar tema diurno" : "Ativar tema noturno",
    );
    botao.title = escuro ? "Ativar tema diurno" : "Ativar tema noturno";
    botao.querySelector("[data-tema-icone]").textContent = escuro ? "☀" : "☾";
    botao.querySelector("[data-tema-texto]").textContent = escuro
      ? "Diurno"
      : "Noturno";

    // Preserva a escolha entre arquivos HTML mesmo quando o localStorage de file://
    // é isolado por página. Os parâmetros dos exemplos e as âncoras são mantidos.
    const pasta = new URL(".", location.href).pathname;
    document.querySelectorAll("a[href]").forEach((link) => {
      if (link.getAttribute("href").startsWith("#")) return;
      const destino = new URL(link.getAttribute("href"), location.href);
      if (
        destino.origin !== location.origin ||
        !destino.pathname.endsWith(".html") ||
        new URL(".", destino).pathname !== pasta
      )
        return;
      destino.searchParams.set("tema", tema);
      link.href = destino.href;
    });
  }
  document.addEventListener("DOMContentLoaded", () => {
    const botao = document.querySelector("#alternar-tema");
    if (!botao) return;
    atualizarInterface();
    botao.addEventListener("click", () => {
      tema = tema === "claro" ? "escuro" : "claro";
      document.documentElement.dataset.tema = tema;
      try {
        localStorage.setItem(chave, tema);
      } catch {
        /* Os links também preservam a preferência. */
      }
      // Atualiza também a página atual para que recarregar mantenha a seleção.
      try {
        const atual = new URL(location.href);
        atual.searchParams.set("tema", tema);
        history.replaceState(null, "", atual);
      } catch {
        /* A mudança visual funciona mesmo com histórico restrito. */
      }
      atualizarInterface();
    });
  });
})();

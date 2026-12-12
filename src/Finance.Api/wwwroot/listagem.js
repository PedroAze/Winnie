const el = id => document.getElementById(id);

// A lista tem ciclo de leitura próprio; nunca confirma a seleção financeira.
export function criarListagem(abrir) {
  let busca = "", proxima = null, versao = 0, cancelamento = null;
  let ocupada = false, escrita = false, contas = [];
  function botoes() {
    el("lista-proxima").disabled = escrita || ocupada || !proxima;
    for (const id of ["lista-buscar", "lista-limpar", "lista-atualizar", "lista-busca"]) el(id).disabled = escrita;
    el("lista-contas").querySelectorAll("button").forEach(b => b.disabled = escrita);
  }
  function renderizar() {
    el("lista-contas").replaceChildren();
    for (const conta of contas) {
      const item = document.createElement("li");
      const nome = document.createElement("strong");
      nome.textContent = conta.holder;
      const saldo = document.createElement("span");
      saldo.dataset.saldoConta = conta.id;
      saldo.textContent = conta.balance;
      const identificacao = document.createElement("details");
      const resumo = document.createElement("summary");
      const sufixo = conta.id.slice(-8);
      resumo.textContent = "Identificador: " + (contas.filter(c => c.id.slice(-8) === sufixo).length > 1 ? conta.id : sufixo);
      const completo = document.createElement("span");
      completo.textContent = conta.id;
      identificacao.append(resumo, completo);
      const button = document.createElement("button");
      button.type = "button";
      button.textContent = "Abrir";
      button.dataset.abrirConta = conta.id;
      button.addEventListener("click", () => { if (!escrita) abrir(conta.id); });
      item.append(nome, document.createTextNode("BRL "), saldo, identificacao, button);
      el("lista-contas").append(item);
    }
    botoes();
  }
  function invalidar() {
    versao++;
    cancelamento?.abort();
    ocupada = false;
    el("lista-status").textContent = "Saldos observados na última consulta. Use Atualizar para consultar novamente.";
    botoes();
  }
  async function carregar(url, verificarId) {
    cancelamento?.abort();
    const atual = ++versao;
    cancelamento = new AbortController();
    ocupada = true; botoes();
    el("lista-status").textContent = "Carregando contas…";
    try {
      const response = await fetch(url, { cache: "no-store", signal: cancelamento.signal });
      const data = await response.json();
      if (atual !== versao) return;
      if (!response.ok) throw new Error(data?.detail || "Consulta indisponível.");
      if (!Array.isArray(data.accounts) || typeof data.search !== "string" ||
          data.accounts.some(c => [c.id,c.holder,c.balance].some(v => typeof v !== "string")) ||
          (data.nextPage !== null && (typeof data.nextPage !== "string" || !data.nextPage.startsWith("/api/accounts?"))))
        throw new Error("Resposta inválida.");
      contas = data.accounts; busca = data.search; proxima = data.nextPage;
      renderizar();
      el("lista-status").textContent = !contas.length ?
        (busca ? "Nenhuma conta encontrada para esta busca." : "Nenhuma conta cadastrada nesta página. Use Criar conta para começar.") :
        "Página " + data.page + ". Saldos observados nesta consulta." + (proxima ? " Há mais contas." : " Fim da lista.");
      if (verificarId && data.verification?.id === verificarId) {
        if (!data.verification.matchesSearch) el("lista-status").textContent += " A conta criada está fora do filtro atual e permanece selecionada.";
        else if (!contas.some(c => c.id === verificarId)) el("lista-status").textContent += " A conta criada corresponde à busca e está em outra página.";
      }
    } catch (error) {
      if (atual !== versao) return;
      contas = []; proxima = null; renderizar();
      el("lista-status").textContent = "Não foi possível consultar a lista. " + error.message + " Use Atualizar para tentar novamente.";
    } finally {
      if (atual === versao) { ocupada = false; botoes(); }
    }
  }
  function atualizar(verificarId) {
    const query = new URLSearchParams({ search: busca, page: "1" });
    if (verificarId) query.set("verifyId", verificarId);
    return carregar("/api/accounts?" + query, verificarId);
  }
  el("lista-form").addEventListener("submit", event => {
    event.preventDefault();
    if (escrita) return;
    busca = el("lista-busca").value.trim(); atualizar();
  });
  el("lista-limpar").addEventListener("click", () => {
    busca = ""; el("lista-busca").value = ""; atualizar();
  });
  el("lista-atualizar").addEventListener("click", () => atualizar());
  el("lista-proxima").addEventListener("click", () => { if (proxima) carregar(proxima); });
  return {
    atualizar, invalidar,
    bloquear(valor) { escrita = valor; botoes(); },
    sincronizar(conta) {
      contas = contas.map(c => c.id === conta.id ? conta : c);
      renderizar();
    }
  };
}

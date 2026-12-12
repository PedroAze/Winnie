const el = id => document.getElementById(id);

// The list has its own read cycle; it never confirms the financial selection.
export function createAccountList(open) {
  let search = "", next = null, version = 0, controller = null;
  let loading = false, writing = false, accounts = [];
  function updateButtons() {
    el("list-next").disabled = writing || loading || !next;
    for (const id of ["list-search-submit", "list-clear", "list-refresh", "list-search"]) el(id).disabled = writing;
    el("list-accounts").querySelectorAll("button").forEach(b => b.disabled = writing);
  }
  function render() {
    el("list-accounts").replaceChildren();
    for (const account of accounts) {
      const item = document.createElement("li");
      const name = document.createElement("strong");
      name.textContent = account.holder;
      const balance = document.createElement("span");
      balance.dataset.accountBalance = account.id;
      balance.textContent = account.balance;
      const idDetails = document.createElement("details");
      const summary = document.createElement("summary");
      const suffix = account.id.slice(-8);
      summary.textContent = "Identificador: " + (accounts.filter(c => c.id.slice(-8) === suffix).length > 1 ? account.id : suffix);
      const fullId = document.createElement("span");
      fullId.textContent = account.id;
      idDetails.append(summary, fullId);
      const button = document.createElement("button");
      button.type = "button";
      button.textContent = "Abrir";
      button.dataset.openAccount = account.id;
      button.addEventListener("click", () => { if (!writing) open(account.id); });
      item.append(name, document.createTextNode("BRL "), balance, idDetails, button);
      el("list-accounts").append(item);
    }
    updateButtons();
  }
  function invalidate() {
    version++;
    controller?.abort();
    loading = false;
    el("list-status").textContent = "Saldos observados na última consulta. Use Atualizar para consultar novamente.";
    updateButtons();
  }
  async function load(url, verifyId) {
    controller?.abort();
    const requestVersion = ++version;
    controller = new AbortController();
    loading = true; updateButtons();
    el("list-status").textContent = "Carregando contas…";
    try {
      const response = await fetch(url, { cache: "no-store", signal: controller.signal });
      const data = await response.json();
      if (requestVersion !== version) return;
      if (!response.ok) throw new Error(data?.detail || "Consulta indisponível.");
      if (!Array.isArray(data.accounts) || typeof data.search !== "string" ||
          data.accounts.some(c => [c.id,c.holder,c.balance].some(v => typeof v !== "string")) ||
          (data.nextPage !== null && (typeof data.nextPage !== "string" || !data.nextPage.startsWith("/api/accounts?"))))
        throw new Error("Resposta inválida.");
      accounts = data.accounts; search = data.search; next = data.nextPage;
      render();
      el("list-status").textContent = !accounts.length ?
        (search ? "Nenhuma conta encontrada para esta busca." : "Nenhuma conta cadastrada nesta página. Use Criar conta para começar.") :
        "Página " + data.page + ". Saldos observados nesta consulta." + (next ? " Há mais contas." : " Fim da lista.");
      if (verifyId && data.verification?.id === verifyId) {
        if (!data.verification.matchesSearch) el("list-status").textContent += " A conta criada está fora do filtro atual e permanece selecionada.";
        else if (!accounts.some(c => c.id === verifyId)) el("list-status").textContent += " A conta criada corresponde à busca e está em outra página.";
      }
    } catch (error) {
      if (requestVersion !== version) return;
      accounts = []; next = null; render();
      el("list-status").textContent = "Não foi possível consultar a lista. " + error.message + " Use Atualizar para tentar novamente.";
    } finally {
      if (requestVersion === version) { loading = false; updateButtons(); }
    }
  }
  function refresh(verifyId) {
    const query = new URLSearchParams({ search, page: "1" });
    if (verifyId) query.set("verifyId", verifyId);
    return load("/api/accounts?" + query, verifyId);
  }
  el("list-form").addEventListener("submit", event => {
    event.preventDefault();
    if (writing) return;
    search = el("list-search").value.trim(); refresh();
  });
  el("list-clear").addEventListener("click", () => {
    search = ""; el("list-search").value = ""; refresh();
  });
  el("list-refresh").addEventListener("click", () => refresh());
  el("list-next").addEventListener("click", () => { if (next) load(next); });
  return {
    refresh, invalidate,
    lock(value) { writing = value; updateButtons(); },
    sync(account) {
      accounts = accounts.map(c => c.id === account.id ? account : c);
      render();
    }
  };
}

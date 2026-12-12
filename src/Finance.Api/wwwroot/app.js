"use strict";
import { createAccountList } from "./account-list.js";
const byId = id => document.getElementById(id);
let accountBusy = false;
let confirmed = false;
let selectionVersion = 0;
let selectionController = null;
const accountList = createAccountList(openAccount);

function clearBalance() {
  confirmed = false;
  byId("balance").textContent = "—";
  byId("account-name").textContent = "Consulte a conta para confirmar o estado.";
}
function showAccount(account, expectedId) {
  if ([account?.id, account?.holder, account?.balance].some(v => typeof v !== "string") ||
      (expectedId && account.id.toLowerCase() !== expectedId.toLowerCase()))
    throw new Error("Resposta de consulta inválida.");
  byId("account-id").value = account.id;
  byId("balance").textContent = account.balance;
  byId("account-name").textContent = account.holder;
  confirmed = true;
  accountList.sync(account);
}
function invalidateSelection() {
  selectionVersion++;
  selectionController?.abort();
  clearBalance();
  invalidateStatement();
}
async function openAccount(id) {
  if (accountBusy) return;
  invalidateSelection();
  byId("account-id").value = id;
  const version = selectionVersion;
  selectionController = new AbortController();
  byId("status").textContent = "Consultando…";
  byId("message").textContent = "Consultando a conta selecionada.";
  byId("response").textContent = "";
  const isCurrent = () => version === selectionVersion && byId("account-id").value.trim().toLowerCase() === id.toLowerCase();
  try {
    const response = await fetch("/api/accounts/" + encodeURIComponent(id), { cache: "no-store", signal: selectionController.signal });
    const data = await response.json();
    if (!isCurrent()) return;
    byId("status").textContent = "HTTP " + response.status;
    byId("response").textContent = JSON.stringify(data, null, 2);
    if (!response.ok) throw new Error(data?.detail || "Não foi possível consultar o saldo.");
    showAccount(data, id);
    byId("message").textContent = "Conta selecionada. Saldo atualizado por consulta.";
    await loadStatement("/api/accounts/" + encodeURIComponent(data.id) + "/statement");
  } catch (error) {
    if (!isCurrent()) return;
    clearBalance();
    byId("message").textContent = error.message;
  } finally {
    if (isCurrent()) updateButtons();
  }
}
async function send(path, body, findPath) {
  if (accountBusy) return;
  accountBusy = true;
  accountList.invalidate();
  invalidateSelection();
  updateButtons();
  byId("status").textContent = "Enviando…";
  byId("message").textContent = "Aguardando resposta da API.";
  byId("response").textContent = "";
  try {
    const response = await fetch(path, {
      method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(body)
    });
    const text = await response.text();
    let data;
    try { data = JSON.parse(text); } catch { data = null; }
    byId("status").textContent = "HTTP " + response.status;
    byId("response").textContent = data ? JSON.stringify(data, null, 2) : text;
    if (response.ok) {
      showAccount(data, findPath ? decodeURIComponent(findPath.split("/").pop()) : null);
      byId("message").textContent = "Operação concluída. Estado salvo no banco de dados.";
      if (!findPath) {
        await Promise.all([
          loadStatement("/api/accounts/" + encodeURIComponent(data.id) + "/statement"),
          accountList.refresh(data.id)
        ]);
      }
    } else {
      byId("message").textContent = data?.detail || "A solicitação não pôde ser concluída.";
      if (findPath && isMovementRejection(response.status, data?.code))
        await refreshBalanceAfterRejection(findPath);
    }
  } catch {
    byId("status").textContent = "Falha de conexão";
    byId("message").textContent = "Não foi possível obter a resposta. Consulte o saldo antes de tentar novamente: a operação pode ter sido processada.";
    byId("response").textContent = "A solicitação não será repetida automaticamente.";
  } finally {
    accountBusy = false; updateButtons();
  }
}
function isMovementRejection(status, code) {
  return (status === 409 && code === "insufficient_balance") ||
    (status === 400 && code === "invalid_amount") ||
    (status === 422 && ["capacity_exceeded", "insufficient_precision"].includes(code));
}
async function refreshBalanceAfterRejection(path) {
  try {
    const response = await fetch(path, { method: "GET", cache: "no-store" });
    if (!response.ok) throw new Error("Consulta indisponível");
    showAccount(await response.json(), decodeURIComponent(path.split("/").pop()));
    byId("message").textContent += " Saldo atualizado por consulta.";
  } catch {
    byId("message").textContent += " Não foi possível atualizar o saldo. Use Consultar conta para confirmar.";
  }
}
function accountPath() {
  const id = byId("account-id").value.trim();
  if (!id) {
    byId("message").textContent = "Crie uma conta ou informe seu identificador.";
    byId("account-id").focus();
    return null;
  }
  return "/api/accounts/" + encodeURIComponent(id);
}
byId("create-form").addEventListener("submit", event => {
  event.preventDefault();
  send("/api/accounts", { holder: byId("holder").value });
});
byId("find").addEventListener("click", () => {
  const id = byId("account-id").value.trim();
  if (id) openAccount(id); else accountPath();
});
for (const [button, operation] of [["deposit", "deposits"], ["withdraw", "withdrawals"]]) {
  byId(button).addEventListener("click", () => {
    if (!confirmed || accountBusy || statementBusy) return;
    const path = accountPath();
    if (path) send(path + "/" + operation, { amount: byId("amount").value }, path);
  });
}
let statementBusy = false;
let statementVersion = 0;
let statementController = null;
let nextPage = null;
function updateButtons() {
  byId("create").disabled = accountBusy;
  byId("find").disabled = accountBusy;
  byId("account-id").disabled = accountBusy;
  for (const id of ["deposit", "withdraw", "statement-refresh"])
    byId(id).disabled = accountBusy || !confirmed || statementBusy;
  byId("statement-next").disabled = accountBusy || !confirmed || statementBusy || !nextPage;
  accountList.lock(accountBusy);
}
function clearStatement() {
  byId("statement-items").replaceChildren();
  byId("statement-summary").hidden = true;
  nextPage = null;
}
function invalidateStatement() {
  statementVersion++;
  statementController?.abort();
  statementBusy = false;
  clearStatement();
  byId("statement-status").textContent = "Consulte o extrato da conta selecionada.";
  updateButtons();
}
async function loadStatement(path) {
  if (!path) return;
  statementController?.abort();
  const version = ++statementVersion;
  const id = byId("account-id").value.trim().toLowerCase();
  statementController = new AbortController();
  clearStatement();
  statementBusy = true;
  updateButtons();
  byId("statement-status").textContent = "Consultando extrato…";
  try {
    const response = await fetch(path, { cache: "no-store", signal: statementController.signal });
    if (!response.ok) throw new Error("Consulta indisponível");
    const data = await response.json();
    if (version !== statementVersion || byId("account-id").value.trim().toLowerCase() !== id) return;
    if (data.accountId !== id || !Array.isArray(data.movements) ||
        typeof data.referenceBalance !== "string" || typeof data.positionBalance !== "string" ||
        typeof data.trackingStartedAt !== "string" || typeof data.partialHistory !== "boolean" ||
        (data.nextPage !== null && (typeof data.nextPage !== "string" ||
          !data.nextPage.startsWith("/api/accounts/" + id + "/statement?"))) ||
        data.movements.some(m => !["deposit", "withdrawal"].includes(m.type) ||
          [m.amount, m.occurredAt, m.resultingBalance].some(v => typeof v !== "string"))) {
      throw new Error("Resposta inválida");
    }
    byId("statement-position").textContent = data.positionBalance;
    byId("statement-reference").textContent = data.referenceBalance;
    byId("statement-start").textContent = data.trackingStartedAt;
    byId("statement-partial").hidden = !data.partialHistory;
    byId("statement-summary").hidden = false;
    for (const m of data.movements) {
      const row = document.createElement("tr");
      for (const text of [m.type === "deposit" ? "Depósito" : "Saque", m.amount, m.occurredAt, m.resultingBalance]) {
        const cell = document.createElement("td");
        cell.textContent = text;
        row.append(cell);
      }
      byId("statement-items").append(row);
    }
    nextPage = data.nextPage;
    byId("statement-status").textContent = !data.movements.length ? "Sem movimentações nesta posição." :
      nextPage ? "Página consultada. Há mais movimentos na próxima página." : "Página consultada. Fim do extrato desta posição.";
  } catch (error) {
    if (version !== statementVersion) return;
    clearStatement();
    byId("statement-status").textContent = "Não foi possível consultar o extrato. Use Consultar/Atualizar extrato para tentar novamente.";
  } finally {
    if (version === statementVersion) { statementBusy = false; updateButtons(); }
  }
}
byId("account-id").addEventListener("input", invalidateSelection);
byId("statement-refresh").addEventListener("click", () => {
  const path = accountPath();
  if (path) loadStatement(path + "/statement");
});
byId("statement-next").addEventListener("click", () => loadStatement(nextPage));
updateButtons();

accountList.refresh();

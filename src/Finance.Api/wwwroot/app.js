"use strict";
import { criarListagem } from "./listagem.js";
const byId = id => document.getElementById(id);
let contaOcupada = false;
let confirmada = false;
let versaoSelecao = 0;
let cancelamentoSelecao = null;
const lista = criarListagem(abrirConta);

function limparSaldo() {
  confirmada = false;
  byId("saldo").textContent = "—";
  byId("nome-conta").textContent = "Consulte a conta para confirmar o estado.";
}
function confirmar(conta, esperado) {
  if ([conta?.id, conta?.titular, conta?.saldo].some(v => typeof v !== "string") ||
      (esperado && conta.id.toLowerCase() !== esperado.toLowerCase()))
    throw new Error("Resposta de consulta inválida.");
  byId("conta-id").value = conta.id;
  byId("saldo").textContent = conta.saldo;
  byId("nome-conta").textContent = conta.titular;
  confirmada = true;
  lista.sincronizar(conta);
}
function invalidarSelecao() {
  versaoSelecao++;
  cancelamentoSelecao?.abort();
  limparSaldo();
  invalidarExtrato();
}
async function abrirConta(id) {
  if (contaOcupada) return;
  invalidarSelecao();
  byId("conta-id").value = id;
  const versao = versaoSelecao;
  cancelamentoSelecao = new AbortController();
  byId("status").textContent = "Consultando…";
  byId("mensagem").textContent = "Consultando a conta selecionada.";
  byId("resposta").textContent = "";
  const atual = () => versao === versaoSelecao && byId("conta-id").value.trim().toLowerCase() === id.toLowerCase();
  try {
    const response = await fetch("/api/contas/" + encodeURIComponent(id), { cache: "no-store", signal: cancelamentoSelecao.signal });
    const data = await response.json();
    if (!atual()) return;
    byId("status").textContent = "HTTP " + response.status;
    byId("resposta").textContent = JSON.stringify(data, null, 2);
    if (!response.ok) throw new Error(data?.detail || "Não foi possível consultar o saldo.");
    confirmar(data, id);
    byId("mensagem").textContent = "Conta selecionada. Saldo atualizado por consulta.";
    await consultarExtrato("/api/contas/" + encodeURIComponent(data.id) + "/extrato");
  } catch (error) {
    if (!atual()) return;
    limparSaldo();
    byId("mensagem").textContent = error.message;
  } finally {
    if (atual()) atualizarBotoes();
  }
}
async function enviar(path, body, consultaPath) {
  if (contaOcupada) return;
  contaOcupada = true;
  lista.invalidar();
  invalidarSelecao();
  atualizarBotoes();
  byId("status").textContent = "Enviando…";
  byId("mensagem").textContent = "Aguardando resposta da API.";
  byId("resposta").textContent = "";
  try {
    const response = await fetch(path, {
      method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(body)
    });
    const text = await response.text();
    let data;
    try { data = JSON.parse(text); } catch { data = null; }
    byId("status").textContent = "HTTP " + response.status;
    byId("resposta").textContent = data ? JSON.stringify(data, null, 2) : text;
    if (response.ok) {
      confirmar(data, consultaPath ? decodeURIComponent(consultaPath.split("/").pop()) : null);
      byId("mensagem").textContent = "Operação concluída. Estado salvo no banco de dados.";
      if (!consultaPath) {
        await Promise.all([
          consultarExtrato("/api/contas/" + encodeURIComponent(data.id) + "/extrato"),
          lista.atualizar(data.id)
        ]);
      }
    } else {
      byId("mensagem").textContent = data?.detail || "A solicitação não pôde ser concluída.";
      if (consultaPath && rejeicaoDeMovimento(response.status, data?.codigo))
        await atualizarSaldoAposRejeicao(consultaPath);
    }
  } catch {
    byId("status").textContent = "Falha de conexão";
    byId("mensagem").textContent = "Não foi possível obter a resposta. Consulte o saldo antes de tentar novamente: a operação pode ter sido processada.";
    byId("resposta").textContent = "A solicitação não será repetida automaticamente.";
  } finally {
    contaOcupada = false; atualizarBotoes();
  }
}
function rejeicaoDeMovimento(status, codigo) {
  return (status === 409 && codigo === "saldo_insuficiente") ||
    (status === 400 && codigo === "valor_invalido") ||
    (status === 422 && ["capacidade_excedida", "precisao_insuficiente"].includes(codigo));
}
async function atualizarSaldoAposRejeicao(path) {
  try {
    const response = await fetch(path, { method: "GET", cache: "no-store" });
    if (!response.ok) throw new Error("Consulta indisponível");
    confirmar(await response.json(), decodeURIComponent(path.split("/").pop()));
    byId("mensagem").textContent += " Saldo atualizado por consulta.";
  } catch {
    byId("mensagem").textContent += " Não foi possível atualizar o saldo. Use Consultar conta para confirmar.";
  }
}
function contaPath() {
  const id = byId("conta-id").value.trim();
  if (!id) {
    byId("mensagem").textContent = "Crie uma conta ou informe seu identificador.";
    byId("conta-id").focus();
    return null;
  }
  return "/api/contas/" + encodeURIComponent(id);
}
byId("criar-form").addEventListener("submit", event => {
  event.preventDefault();
  enviar("/api/contas", { titular: byId("titular").value });
});
byId("consultar").addEventListener("click", () => {
  const id = byId("conta-id").value.trim();
  if (id) abrirConta(id); else contaPath();
});
for (const [button, operation] of [["depositar", "depositos"], ["sacar", "saques"]]) {
  byId(button).addEventListener("click", () => {
    if (!confirmada || contaOcupada || extratoOcupado) return;
    const path = contaPath();
    if (path) enviar(path + "/" + operation, { valor: byId("valor").value }, path);
  });
}
let extratoOcupado = false;
let versaoExtrato = 0;
let cancelamentoExtrato = null;
let proximaPagina = null;
function atualizarBotoes() {
  byId("criar").disabled = contaOcupada;
  byId("consultar").disabled = contaOcupada;
  byId("conta-id").disabled = contaOcupada;
  for (const id of ["depositar", "sacar", "extrato-consultar"])
    byId(id).disabled = contaOcupada || !confirmada || extratoOcupado;
  byId("extrato-proxima").disabled = contaOcupada || !confirmada || extratoOcupado || !proximaPagina;
  lista.bloquear(contaOcupada);
}
function limparExtrato() {
  byId("extrato-itens").replaceChildren();
  byId("extrato-resumo").hidden = true;
  proximaPagina = null;
}
function invalidarExtrato() {
  versaoExtrato++;
  cancelamentoExtrato?.abort();
  extratoOcupado = false;
  limparExtrato();
  byId("extrato-status").textContent = "Consulte o extrato da conta selecionada.";
  atualizarBotoes();
}
async function consultarExtrato(path) {
  if (!path) return;
  cancelamentoExtrato?.abort();
  const versao = ++versaoExtrato;
  const id = byId("conta-id").value.trim().toLowerCase();
  cancelamentoExtrato = new AbortController();
  limparExtrato();
  extratoOcupado = true;
  atualizarBotoes();
  byId("extrato-status").textContent = "Consultando extrato…";
  try {
    const response = await fetch(path, { cache: "no-store", signal: cancelamentoExtrato.signal });
    if (!response.ok) throw new Error("Consulta indisponível");
    const data = await response.json();
    if (versao !== versaoExtrato || byId("conta-id").value.trim().toLowerCase() !== id) return;
    if (data.contaId !== id || !Array.isArray(data.movimentos) ||
        typeof data.saldoReferencia !== "string" || typeof data.saldoPosicao !== "string" ||
        typeof data.inicioAcompanhamento !== "string" || typeof data.historicoParcial !== "boolean" ||
        (data.proximaPagina !== null && (typeof data.proximaPagina !== "string" ||
          !data.proximaPagina.startsWith("/api/contas/" + id + "/extrato?"))) ||
        data.movimentos.some(m => !["deposito", "saque"].includes(m.tipo) ||
          [m.valor, m.ocorridaEm, m.saldoResultante].some(v => typeof v !== "string"))) {
      throw new Error("Resposta inválida");
    }
    byId("extrato-posicao").textContent = data.saldoPosicao;
    byId("extrato-referencia").textContent = data.saldoReferencia;
    byId("extrato-inicio").textContent = data.inicioAcompanhamento;
    byId("extrato-parcial").hidden = !data.historicoParcial;
    byId("extrato-resumo").hidden = false;
    for (const m of data.movimentos) {
      const row = document.createElement("tr");
      for (const text of [m.tipo === "deposito" ? "Depósito" : "Saque", m.valor, m.ocorridaEm, m.saldoResultante]) {
        const cell = document.createElement("td");
        cell.textContent = text;
        row.append(cell);
      }
      byId("extrato-itens").append(row);
    }
    proximaPagina = data.proximaPagina;
    byId("extrato-status").textContent = !data.movimentos.length ? "Sem movimentações nesta posição." :
      proximaPagina ? "Página consultada. Há mais movimentos na próxima página." : "Página consultada. Fim do extrato desta posição.";
  } catch (error) {
    if (versao !== versaoExtrato) return;
    limparExtrato();
    byId("extrato-status").textContent = "Não foi possível consultar o extrato. Use Consultar/Atualizar extrato para tentar novamente.";
  } finally {
    if (versao === versaoExtrato) { extratoOcupado = false; atualizarBotoes(); }
  }
}
byId("conta-id").addEventListener("input", invalidarSelecao);
byId("extrato-consultar").addEventListener("click", () => {
  const path = contaPath();
  if (path) consultarExtrato(path + "/extrato");
});
byId("extrato-proxima").addEventListener("click", () => consultarExtrato(proximaPagina));
atualizarBotoes();

lista.atualizar();

"""Regressão visual. Requer Python, Playwright e Edge; não acessa banco."""
import json
import sys
from pathlib import Path
from urllib.parse import urlparse
root = Path(__file__).resolve().parents[3]
local_tools = root / "TestResults/browser-tools"
if local_tools.exists():
    sys.path.insert(0, str(local_tools))
from playwright.sync_api import sync_playwright, expect

account = "98c081ed-1f25-43dc-ae81-928b2c07b1ee"
cases = [
    (409, "saldo_insuficiente", "ok", True),
    (400, "valor_invalido", "ok", True),
    (422, "capacidade_excedida", "ok", True),
    (422, "precisao_insuficiente", "ok", True),
    (409, "saldo_insuficiente", "abort", True),
    (409, "saldo_insuficiente", "invalid", True),
    (503, "persistencia_indisponivel", "ok", False),
    (500, "erro_interno", "ok", False),
    (404, "conta_nao_encontrada", "ok", False),
]
with sync_playwright() as p:
    browser = p.chromium.launch(channel="msedge", headless=True)
    for status, code, refresh, expected_get in cases:
        context = browser.new_context()
        page = context.new_page()
        requests = []
        ready = {"value": False}
        def route_request(route):
            path = urlparse(route.request.url).path
            if path.startswith("/api/"):
                data = {"id":account,"titular":"Ana","saldo":"50.00","moeda":"BRL"}
                if path == "/api/contas":
                    route.fulfill(status=200,content_type="application/json",body=json.dumps({
                        "busca":"","pagina":1,"contas":[data],"proximaPagina":None,"verificacao":None})); return
                if not ready["value"]:
                    if path.endswith("/extrato"):
                        data={"contaId":account,"saldoReferencia":"0.00","saldoPosicao":"50.00",
                            "inicioAcompanhamento":"2026-10-02T12:00:00Z","historicoParcial":False,
                            "movimentos":[],"proximaPagina":None}
                    route.fulfill(status=200,content_type="application/json",body=json.dumps(data)); return
                requests.append((route.request.method, path))
                assert page.locator("#conta-id").is_disabled()
                assert page.locator("#depositar").is_disabled()
                assert page.locator("#criar").is_disabled()
                assert page.locator("[data-abrir-conta]").is_disabled()
                if route.request.method == "POST":
                    route.fulfill(status=status, content_type="application/problem+json",
                        body=json.dumps({"codigo":code,"detail":"Mensagem original de rejeição."}))
                elif refresh == "abort":
                    route.abort()
                elif refresh == "invalid":
                    route.fulfill(status=200, content_type="application/json", body="{}")
                else:
                    route.fulfill(status=200, content_type="application/json",
                        body=json.dumps({"id":account,"titular":"Ana","saldo":"60.00","moeda":"BRL"}))
            else:
                filename = "index.html" if path == "/" else path.lstrip("/")
                file = root / "src/Finance.Api/wwwroot" / filename
                kind = "text/html" if filename.endswith(".html") else "text/javascript" if filename.endswith(".js") else "text/css"
                route.fulfill(status=200, content_type=kind, body=file.read_text(encoding="utf-8-sig"))
        page.route("http://finance.test/**", route_request)
        page.goto("http://finance.test/")
        page.locator("[data-abrir-conta]").click()
        expect(page.locator("#sacar")).to_be_enabled()
        ready["value"] = True
        page.locator("#valor").fill("100")
        page.get_by_role("button", name="Sacar", exact=True).click()
        expect(page.locator("#consultar")).to_be_enabled()
        if expected_get and refresh == "ok":
            expect(page.locator("#sacar")).to_be_enabled()
        else:
            expect(page.locator("#sacar")).to_be_disabled()
        expect(page.locator("[data-saldo-conta]")).to_have_text("60.00" if expected_get and refresh == "ok" else "50.00")
        expect(page.locator("#status")).to_have_text("HTTP " + str(status))
        expect(page.locator("#mensagem")).to_contain_text("Mensagem original de rejeição.")
        expect(page.locator("#resposta")).to_contain_text(code)
        expect(page.locator("#saldo")).to_have_text("60.00" if expected_get and refresh == "ok" else "—")
        assert requests == [("POST", "/api/contas/" + account + "/saques")] + (
            [("GET", "/api/contas/" + account)] if expected_get else [])
        if expected_get and refresh != "ok":
            expect(page.locator("#mensagem")).to_contain_text("Não foi possível atualizar")
        context.close()
    print(str(len(cases)) + " cenários visuais aprovados: erro preservado, consulta única, sem repetir saque.")
    browser.close()

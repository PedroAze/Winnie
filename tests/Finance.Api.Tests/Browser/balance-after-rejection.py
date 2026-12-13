"""Visual regression. Needs Python, Playwright and Edge; never touches a database."""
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
    (409, "insufficient_balance", "ok", True),
    (400, "invalid_amount", "ok", True),
    (422, "capacity_exceeded", "ok", True),
    (422, "insufficient_precision", "ok", True),
    (409, "insufficient_balance", "abort", True),
    (409, "insufficient_balance", "invalid", True),
    (503, "persistence_unavailable", "ok", False),
    (500, "internal_error", "ok", False),
    (404, "account_not_found", "ok", False),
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
                data = {"id":account,"holder":"Ana","balance":"50.00","currency":"BRL"}
                if path == "/api/accounts":
                    route.fulfill(status=200,content_type="application/json",body=json.dumps({
                        "search":"","page":1,"accounts":[data],"nextPage":None,"verification":None})); return
                if not ready["value"]:
                    if path.endswith("/statement"):
                        data={"accountId":account,"referenceBalance":"0.00","positionBalance":"50.00",
                            "trackingStartedAt":"2026-10-02T12:00:00Z","partialHistory":False,
                            "movements":[],"nextPage":None}
                    route.fulfill(status=200,content_type="application/json",body=json.dumps(data)); return
                requests.append((route.request.method, path))
                assert page.locator("#account-id").is_disabled()
                assert page.locator("#deposit").is_disabled()
                assert page.locator("#create").is_disabled()
                assert page.locator("[data-open-account]").is_disabled()
                if route.request.method == "POST":
                    route.fulfill(status=status, content_type="application/problem+json",
                        body=json.dumps({"code":code,"detail":"Mensagem original de rejeição."}))
                elif refresh == "abort":
                    route.abort()
                elif refresh == "invalid":
                    route.fulfill(status=200, content_type="application/json", body="{}")
                else:
                    route.fulfill(status=200, content_type="application/json",
                        body=json.dumps({"id":account,"holder":"Ana","balance":"60.00","currency":"BRL"}))
            else:
                filename = "index.html" if path == "/" else path.lstrip("/")
                file = root / "src/Finance.Api/wwwroot" / filename
                kind = "text/html" if filename.endswith(".html") else "text/javascript" if filename.endswith(".js") else "text/css"
                route.fulfill(status=200, content_type=kind, body=file.read_text(encoding="utf-8-sig"))
        page.route("http://finance.test/**", route_request)
        page.goto("http://finance.test/")
        page.locator("[data-open-account]").click()
        expect(page.locator("#withdraw")).to_be_enabled()
        ready["value"] = True
        page.locator("#amount").fill("100")
        page.get_by_role("button", name="Sacar", exact=True).click()
        expect(page.locator("#find")).to_be_enabled()
        if expected_get and refresh == "ok":
            expect(page.locator("#withdraw")).to_be_enabled()
        else:
            expect(page.locator("#withdraw")).to_be_disabled()
        expect(page.locator("[data-account-balance]")).to_have_text("60.00" if expected_get and refresh == "ok" else "50.00")
        expect(page.locator("#status")).to_have_text("HTTP " + str(status))
        expect(page.locator("#message")).to_contain_text("Mensagem original de rejeição.")
        expect(page.locator("#response")).to_contain_text(code)
        expect(page.locator("#balance")).to_have_text("60.00" if expected_get and refresh == "ok" else "—")
        assert requests == [("POST", "/api/accounts/" + account + "/withdrawals")] + (
            [("GET", "/api/accounts/" + account)] if expected_get else [])
        if expected_get and refresh != "ok":
            expect(page.locator("#message")).to_contain_text("Não foi possível atualizar")
        context.close()
    print(str(len(cases)) + " visual scenarios passed: error kept, single query, no repeated withdrawal.")
    browser.close()

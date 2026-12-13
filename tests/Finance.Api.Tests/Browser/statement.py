"""Statement in the browser: mocks without SQL; --url uses a real API on a throwaway database prepared by the runner."""
import argparse
import json
import sys
from pathlib import Path
from urllib.parse import urlparse
root = Path(__file__).resolve().parents[3]
local = root / "TestResults/browser-tools"
if local.exists():
    sys.path.insert(0, str(local))
from playwright.sync_api import sync_playwright, expect
args = argparse.ArgumentParser()
args.add_argument("--url")
options = args.parse_args()
account = "98c081ed-1f25-43dc-ae81-928b2c07b1ee"
other = "34db3d52-81ce-49d6-a2e0-172b145904bc"
def statement(partial=False, count=2, next_page=None):
    return {"accountId": account, "currency":"BRL", "trackingStartedAt":"2026-10-02T12:00:00.0000000+00:00",
        "partialHistory":partial, "referenceBalance":"60.00" if partial else "0.00",
        "positionId":account, "positionBalance":"60.00", "nextPage":next_page,
        "movements":[{"id":str(i), "type":"withdrawal" if i==0 else "deposit", "amount":"40.00" if i==0 else "100.00",
        "occurredAt":"2026-10-02T12:00:00.0000000+00:00", "resultingBalance":"60.00" if i==0 else "100.00"} for i in range(count)]}
with sync_playwright() as p:
    browser = p.chromium.launch(channel="msedge", headless=True)
    page = browser.new_page()
    if options.url:
        page.goto(options.url)
        page.locator("#holder").fill("Teste visual extrato")
        page.locator("#create").click()
        expect(page.locator("#balance")).to_have_text("0.00")
        page.locator("#amount").fill("100")
        page.locator("#deposit").click()
        expect(page.locator("#balance")).to_have_text("100.00")
        page.locator("#amount").fill("40")
        page.locator("#withdraw").click()
        expect(page.locator("#balance")).to_have_text("60.00")
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        expect(page.locator("#statement-position")).to_have_text("60.00")
        page.locator("#amount").fill("100")
        page.locator("#withdraw").click()
        expect(page.locator("#message")).to_contain_text("Saldo atualizado")
        expect(page.locator("#balance")).to_have_text("60.00")
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        page.screenshot(path=str(root/"TestResults/statement-real.png"),full_page=True)
        print("Jornada visual real: criar, depositar100, sacar40, consultar e rejeitar saque100: OK")
    else:
        mode = {"value":"normal"}
        pending = []
        def handler(route):
            path=urlparse(route.request.url).path
            if path.startswith("/api/"):
                if path == "/api/accounts" and route.request.method == "GET":
                    route.fulfill(status=200,content_type="application/json",body='{"search":"","page":1,"accounts":[],"nextPage":null,"verification":null}')
                elif route.request.method == "GET" and not path.endswith("/statement"):
                    route.fulfill(status=200,content_type="application/json",body=json.dumps({"id":account,"holder":"Ana","balance":"60.00","currency":"BRL"}))
                elif route.request.method == "POST":
                    route.fulfill(status=200,content_type="application/json",body=json.dumps({"id":account,"holder":"Ana","balance":"60.00","currency":"BRL"}))
                elif mode["value"]=="delay":
                    pending.append(route)
                elif mode["value"]=="error":
                    route.fulfill(status=503,content_type="application/problem+json",body='{"detail":"Indisponível"}')
                else:
                    m=mode["value"]
                    data=statement(m=="partial",0 if m=="empty" else 20 if m=="pages" and "?" not in route.request.url else 5 if m=="pages" else 2,
                        "/api/accounts/"+account+"/statement?position="+account+"&before="+account if m=="pages" and "?" not in route.request.url else None)
                    route.fulfill(status=200,content_type="application/json",body=json.dumps(data))
            else:
                name="index.html" if path=="/" else path.lstrip("/")
                route.fulfill(status=200,content_type="text/html" if name.endswith("html") else "text/javascript" if name.endswith("js") else "text/css",
                    body=(root/"src/Finance.Api/wwwroot"/name).read_text(encoding="utf-8-sig"))
        page.route("http://finance.test/**",handler)
        page.goto("http://finance.test/")
        page.locator("#account-id").fill(account)
        page.locator("#find").click()
        expect(page.locator("#deposit")).to_be_enabled()
        expect(page.locator("#statement-refresh")).to_have_count(1)
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        expect(page.locator("#statement-position")).to_have_text("60.00")
        expect(page.locator("#statement-next")).to_be_disabled()
        mode["value"]="partial"
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-partial")).to_be_visible()
        expect(page.locator("#statement-reference")).to_have_text("60.00")
        mode["value"]="pages"
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(20)
        page.locator("#statement-next").click()
        expect(page.locator("#statement-items tr")).to_have_count(5)
        expect(page.locator("#statement-next")).to_be_disabled()
        mode["value"]="empty"
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-status")).to_contain_text("Sem movimentações")
        mode["value"]="error"
        page.evaluate("document.getElementById('message').textContent='Erro original'")
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-status")).to_contain_text("Não foi possível")
        expect(page.locator("#statement-items tr")).to_have_count(0)
        expect(page.locator("#message")).to_have_text("Erro original")
        mode["value"]="delay"
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-status")).to_contain_text("Consultando")
        page.wait_for_timeout(100)
        page.locator("#account-id").fill(other)
        for route in pending:
            try: route.fulfill(status=200,content_type="application/json",body=json.dumps(statement()))
            except Exception: pass
        expect(page.locator("#statement-items tr")).to_have_count(0)
        mode["value"]="normal"
        page.locator("#account-id").fill(account)
        page.locator("#find").click()
        expect(page.locator("#deposit")).to_be_enabled()
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        page.locator("#amount").fill("10")
        page.locator("#deposit").click()
        expect(page.locator("#balance")).to_have_text("60.00")
        expect(page.locator("#statement-items tr")).to_have_count(0)
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        page.locator("#holder").fill("Ana")
        page.locator("#create").click()
        expect(page.locator("#deposit")).to_be_enabled()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        print("Visual statement: format, partial, paging, empty, error, late response and invalidation: OK")
    browser.close()

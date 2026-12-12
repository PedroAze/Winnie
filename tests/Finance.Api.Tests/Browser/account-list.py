"""Jornadas de seleção. Mocks no navegador; --url somente para API em banco descartável."""
import argparse, json, sys, unicodedata
from pathlib import Path
from urllib.parse import urlparse, parse_qs, urlencode
root=Path(__file__).resolve().parents[3]
if (root/"TestResults/browser-tools").exists(): sys.path.insert(0,str(root/"TestResults/browser-tools"))
from playwright.sync_api import sync_playwright, expect
parser=argparse.ArgumentParser()
parser.add_argument("--url")
parser.add_argument("--scenario",default="all")
args=parser.parse_args()
A="10000000-0000-0000-0000-00000000abcd"
B="20000000-0000-0000-0000-00000000abcd"
C="30000000-0000-0000-0000-00000000abcd"
def conta(id,name="Ana",saldo="60.00"): return {"id":id,"holder":name,"balance":saldo,"currency":"BRL"}
def extrato(id):
    return {"accountId":id,"currency":"BRL","trackingStartedAt":"2026-10-02T12:00:00+00:00","partialHistory":False,
        "referenceBalance":"0.00","positionId":None,"positionBalance":"60.00","movements":[],"nextPage":None}
def normal(text): return "".join(c for c in unicodedata.normalize("NFD",text.lower()) if not unicodedata.combining(c))
with sync_playwright() as p:
    browser=p.chromium.launch(channel="msedge",headless=True)
    page=browser.new_page()
    page.set_default_timeout(6000)
    if args.url:
        page.goto(args.url)
        page.locator("#holder").fill("Jornada visual lista")
        page.locator("#create").click()
        expect(page.locator("#balance")).to_have_text("0.00")
        expect(page.locator("#list-status")).not_to_contain_text("Carregando")
        page.locator("#list-search").fill("Jornada visual lista")
        page.locator("#list-search-submit").click()
        summary=page.locator("#list-accounts summary").first
        summary.focus()
        page.keyboard.press("Enter")
        expect(page.locator("#list-accounts details").first).to_have_attribute("open","")
        page.locator("[data-open-account]").first.click()
        expect(page.locator("#deposit")).to_be_enabled()
        page.locator("#amount").fill("100")
        page.locator("#deposit").click()
        expect(page.locator("#balance")).to_have_text("100.00")
        page.locator("#amount").fill("40")
        page.locator("#withdraw").click()
        expect(page.locator("#balance")).to_have_text("60.00")
        expect(page.locator("[data-account-balance]").first).to_have_text("60.00")
        page.locator("#statement-refresh").click()
        expect(page.locator("#statement-items tr")).to_have_count(2)
        page.screenshot(path=str(root/"TestResults/account-list-real.png"),full_page=True)
        print("Jornada real sem digitar GUID: criar, buscar, abrir, 100/40, saldo60 e dois movimentos: OK")
    else:
        state={"rows":[conta(A),conta(B)],"mode":"","pending":[],"requests":[]}
        def release(status=200):
            pending=state["pending"][:]; state["pending"].clear()
            for route,data in pending:
                try: route.fulfill(status=status,content_type="application/json",body=json.dumps(data))
                except Exception: pass
        def handler(route):
            req=route.request; parsed=urlparse(req.url); path=parsed.path
            if not path.startswith("/api/"):
                name="index.html" if path=="/" else path.lstrip("/")
                file=root/"src/Finance.Api/wwwroot"/name
                route.fulfill(status=200,content_type="text/html" if name.endswith(".html") else "text/javascript" if name.endswith(".js") else "text/css",body=file.read_text(encoding="utf-8-sig")); return
            state["requests"].append((req.method,path))
            mode=state["mode"]
            if req.method=="GET" and path=="/api/accounts":
                if mode=="list-error":
                    route.fulfill(status=503,content_type="application/problem+json",body='{"detail":"Lista indisponível"}'); return
                q=parse_qs(parsed.query); term=q.get("search",[""])[0]; number=int(q.get("page",["1"])[0])
                matches=[c for c in state["rows"] if normal(term.strip()) in normal(c["holder"])]
                rows=matches[(number-1)*20:number*20]
                next_url="/api/accounts?"+urlencode({"search":term,"page":number+1}) if len(matches)>number*20 else None
                verify=q.get("verifyId",[None])[0]
                data={"search":term.strip(),"page":number,"accounts":rows,"nextPage":next_url,
                    "verification":None if verify is None else {"id":verify,"matchesSearch":any(c["id"]==verify for c in matches)}}
                if mode=="list-delay": state["pending"].append((route,data)); return
            elif req.method=="GET" and path.endswith("/statement"):
                id=path.split("/")[-2]
                if mode=="extrato-error":
                    route.fulfill(status=503,content_type="application/problem+json",body='{}'); return
                data=extrato(id)
                if mode=="a-extrato-delay" and id==A: state["pending"].append((route,data)); return
            elif req.method=="GET":
                id=path.split("/")[-1]
                if mode=="saldo-error":
                    route.fulfill(status=500,content_type="application/problem+json",body='{"detail":"Falha no saldo"}'); return
                data=next((c for c in state["rows"] if c["id"]==id),conta(id))
                if mode=="a-delay" and id==A: state["pending"].append((route,data)); return
            elif path=="/api/accounts":
                data=conta(C,req.post_data_json["holder"],"0.00"); state["rows"].append(data)
                if mode=="create-list-error": state["mode"]="list-error"
            else:
                id=path.split("/")[-2]; data=conta(id,saldo="70.00")
                state["rows"]=[data if c["id"]==id else c for c in state["rows"]]
            route.fulfill(status=201 if req.method=="POST" and path=="/api/accounts" else 200,content_type="application/json",body=json.dumps(data))
        page.route("http://finance.test/**",handler)
        page.goto("http://finance.test/")
        expect(page.locator("[data-open-account]")).to_have_count(2)
        expect(page.locator("#list-accounts")).to_contain_text(A)
        expect(page.locator("#list-accounts")).to_contain_text(B)
        page.locator("[data-open-account]").first.click()
        expect(page.locator("#deposit")).to_be_enabled()
        expect(page.locator("#account-id")).to_have_value(A)
        expect(page.locator("#balance")).to_have_text("60.00")
        assert ("GET","/api/accounts/"+A+"/statement") in state["requests"]
        page.locator("[data-open-account]").nth(1).click()
        expect(page.locator("#account-id")).to_have_value(B)
        expect(page.locator("#deposit")).to_be_enabled()
        assert not any(method=="POST" for method,path in state["requests"])
        state["rows"]=[]
        page.locator("#list-refresh").click()
        expect(page.locator("#list-status")).to_contain_text("Nenhuma conta cadastrada")
        page.locator("#holder").fill("Conta nova")
        page.locator("#create").click()
        expect(page.locator("#balance")).to_have_text("0.00")
        expect(page.locator("[data-open-account]")).to_have_count(1)
        expect(page.locator("#account-id")).to_have_value(C)
        print("US1: lista, homônimos, abrir, vazio e criação: OK")
        if args.scenario=="all":
            state["rows"]=[conta(A,"João"),conta(B,"Ana")] + [conta(f"40000000-0000-0000-0000-{i:012d}",f"Conta {i:02d}") for i in range(25)]
            page.locator("#list-search").fill("JOAO"); page.locator("#list-search-submit").click()
            expect(page.locator("[data-open-account]")).to_have_count(1)
            expect(page.locator("#list-accounts")).to_contain_text("João")
            page.locator("#list-search").fill("Conta"); page.locator("#list-search-submit").click()
            expect(page.locator("[data-open-account]")).to_have_count(20)
            page.locator("#list-next").click()
            expect(page.locator("[data-open-account]")).to_have_count(5)
            expect(page.locator("#list-next")).to_be_disabled()
            expect(page.locator("#account-id")).to_have_value(C)
            page.locator("#list-search").fill("inexistente"); page.locator("#list-search-submit").click()
            expect(page.locator("#list-status")).to_contain_text("Nenhuma conta encontrada")
            # Busca A pendente não substitui uma consulta B mais recente.
            state["mode"]="list-delay"
            page.locator("#list-search").fill("Conta"); page.locator("#list-search-submit").click()
            page.wait_for_timeout(100)
            state["mode"]=""
            page.locator("#list-search").fill("JOAO"); page.locator("#list-search-submit").click()
            expect(page.locator("[data-open-account]")).to_have_count(1)
            release()
            expect(page.locator("#list-accounts")).to_contain_text("João")
            # Nomes não são HTML; nome/identificador completo acessível por details.
            state["rows"]=[conta(A,"<img src=x onerror=alert(1)>"),conta(B)]
            page.locator("#list-clear").click()
            expect(page.locator("[data-open-account]")).to_have_count(2)
            assert page.locator("#list-accounts img").count()==0
            expect(page.locator("#list-accounts")).to_contain_text("<img")
            # Saldo A lento, B vence mesmo depois de liberar A.
            state["mode"]="a-delay"
            page.locator("[data-open-account]").first.click()
            expect(page.locator("#deposit")).to_be_disabled()
            page.wait_for_timeout(100)
            page.locator("[data-open-account]").nth(1).click()
            expect(page.locator("#account-id")).to_have_value(B)
            expect(page.locator("#deposit")).to_be_enabled()
            release()
            expect(page.locator("#account-id")).to_have_value(B)
            # Extrato A atrasado (sucesso ou erro) não limpa extrato/estado de B.
            for status in [200,503]:
                state["mode"]="a-extrato-delay"
                page.locator("[data-open-account]").first.click()
                expect(page.locator("#statement-status")).to_contain_text("Consultando")
                page.wait_for_timeout(100)
                page.locator("[data-open-account]").nth(1).click()
                expect(page.locator("#deposit")).to_be_enabled()
                release(status)
                expect(page.locator("#account-id")).to_have_value(B)
                expect(page.locator("#statement-status")).to_contain_text("Sem movimentações")
            # Falha no saldo impede movimentação; falha só no extrato não impede.
            state["mode"]="saldo-error"; page.locator("[data-open-account]").first.click()
            expect(page.locator("#message")).to_contain_text("Falha no saldo")
            expect(page.locator("#balance")).to_have_text("—")
            expect(page.locator("#deposit")).to_be_disabled()
            state["mode"]="extrato-error"; page.locator("[data-open-account]").nth(1).click()
            expect(page.locator("#statement-status")).to_contain_text("Não foi possível")
            expect(page.locator("#deposit")).to_be_enabled()
            # Lista60 pendente, POST70 confirmado, resposta antiga não regride saldo.
            state["mode"]="list-delay"; page.locator("#list-refresh").click()
            page.wait_for_timeout(100)
            page.locator("#amount").fill("10"); page.locator("#deposit").click()
            expect(page.locator("#balance")).to_have_text("70.00")
            state["mode"]=""; release()
            expect(page.locator("#balance")).to_have_text("70.00")
            expect(page.locator(f'[data-account-balance="{B}"]')).to_have_text("70.00")
            state["mode"]="list-error"; page.locator("#list-refresh").click()
            expect(page.locator("#list-status")).to_contain_text("Não foi possível")
            expect(page.locator("[data-open-account]")).to_have_count(0)
            expect(page.locator("#balance")).to_have_text("70.00")
            # Enter aplica busca; criação mantém filtro e usa verificação do servidor.
            state["mode"]=""
            state["rows"]=[conta(f"50000000-0000-0000-0000-{i:012d}",f"Ana {i}") for i in range(21)]
            page.locator("#list-search").fill("Ana")
            page.locator("#list-search").press("Enter")
            expect(page.locator("[data-open-account]")).to_have_count(20)
            page.locator("#holder").fill("Zana")
            page.locator("#create").click()
            expect(page.locator("#list-status")).to_contain_text("outra página")
            expect(page.locator("#account-id")).to_have_value(C)
            expect(page.locator("#list-search")).to_have_value("Ana")
            state["rows"]=[c for c in state["rows"] if c["id"]!=C]
            page.locator("#holder").fill("Pedro")
            page.locator("#create").click()
            expect(page.locator("#list-status")).to_contain_text("fora do filtro")
            expect(page.locator("#account-id")).to_have_value(C)
            # Atualizar reinicia a página aplicada.
            page.locator("#list-next").click()
            expect(page.locator("[data-open-account]")).to_have_count(1)
            page.locator("#list-refresh").click()
            expect(page.locator("[data-open-account]")).to_have_count(20)
            # Criação não repetida se atualizar a lista falhar.
            state["mode"]="create-list-error"
            before=len([r for r in state["requests"] if r==("POST","/api/accounts")])
            page.locator("#holder").fill("Outra"); page.locator("#create").click()
            expect(page.locator("#balance")).to_have_text("0.00")
            expect(page.locator("#list-status")).to_contain_text("Não foi possível")
            assert len([r for r in state["requests"] if r==("POST","/api/accounts")])==before+1
            print("US2/US3: busca, páginas, erros, seleção concorrente e lista60 não sobrescreve70: OK")
    browser.close()

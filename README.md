# Winnie — personal finance assistant

[![CI](https://github.com/PedroAze/Winnie/actions/workflows/ci.yml/badge.svg)](https://github.com/PedroAze/Winnie/actions/workflows/ci.yml)

*Versão em português: [README.pt-BR.md](README.pt-BR.md).*

Winnie is a C# study project: an ASP.NET Core API, an Android app and a local PostgreSQL database that help one person see their own finances, imported with their consent through Open Finance (Brazil).

It is **not a bank**: it makes no payments, moves no money, and does not present imported numbers as the institution's official balance.

> **Status (December 2026): resumed.** The Pluggy trial account expired on 2026-12-13 and the API was disabled ("Client is disabled"). Access came back on 2026-12-19 by reactivating the **Pluggy Demo App** in the Pluggy dashboard, which reads the bank connections made in Meu Pluggy for personal use. Testing the first sync after that found and fixed a real bug: removing a connection left transfer pairs pointing at deleted rows, and every later transaction sync failed (#36). In the migration to .NET MAUI Blazor Hybrid ([spec 020](specs/020-migracao-maui/tasks.md)), "Conectar banco" still needs a real end-to-end connection ([#31](https://github.com/PedroAze/Winnie/issues/31)).

## How this is built

I'm learning C#/.NET through this project, and I build it with heavy, deliberate use of Claude (Anthropic's AI coding assistant) rather than writing every line by hand. The workflow is spec-first, not prompt-and-accept: each feature starts as a written spec and a task breakdown in `specs/` (using [Spec-Kit](https://github.com/github/spec-kit)) before any code is generated, and nothing merges unless it builds clean and passes its tests in CI (see [Continuous integration](#continuous-integration)). I review every change, ask the AI to justify non-obvious decisions, and the [Design decisions](#design-decisions) below are the ones I can explain and defend, not just ones that happened to pass. Real bugs found along the way got a failing test committed first, then the fix — the two cross-platform issues under CI, and the dangling-pair bug above, are examples. Treat this repo as much as a log of me learning to direct and audit AI-assisted development as it is a finance app.

## What works today

- sign-up, email confirmation, login and profile;
- Open Finance connection through Pluggy, with authorized sync;
- imported bank accounts and cards, each connection bound to its own person;
- transaction history with search, period, institution, account/card, direction and category filters;
- monthly income, spending and result without counting the same money twice (transfers between one's own accounts and card bill payments are reconciled into pairs and left out of the totals);
- manual review, personal categories and reconciliation;
- optional merchant enrichment by CNPJ (Brazilian company ID), cached locally;
- category rules learned per merchant and spending analysis by category;
- Android app that reaches the API on the PC through the ADB bridge;
- local PostgreSQL in Docker Desktop;
- Oracle Cloud deployment prepared (`Dockerfile` + `deploy/oracle`), not run yet.

Categories and enrichment are aids: some transactions may stay uncategorized or with an incomplete description, and the person is expected to review them.

## Design decisions

**Two layers of isolation between people.** The `AssistantDbContext` has a global query filter per person on every personal entity, so even a query that forgets the person in its `Where` only sees the logged-in person's data. On top of that, `OpenFinanceOwnershipFilter` checks every route that carries an ID: it walks the local relationships up to the connection and asks Pluggy who owns the item. Knowing someone else's ID is not enough to read their data. The first layer protects against a forgotten filter in code; the second, against a link saved wrongly by an old version.

**Internal movements are pairs, and a tie pairs nothing.** A transfer between one's own accounts shows up twice (money out of one, money in to the other), and a card bill payment shows up on the account and on the card. Winnie pairs them by amount and a date gap of up to three days and leaves the pair out of the totals. When two candidates are equally likely, neither is paired: picking one would be a guess, and a wrong pair hides real spending. The person can unpair or reject a pair, and a rejected pair is never recreated by a later sync.

**Category rules are keyed by merchant, not by description.** A rule learned in review applies to the same merchant later, even when the description carries a different number. When the description only shows a payment intermediary (Mercado Pago, PicPay...), no rule is learned: the intermediary is shared by thousands of sellers, so a rule would lump them together. The limitation is that purchases through intermediaries always need manual review.

**Stored values are English codes; the app shows Portuguese labels.** Open Finance categories used to be stored as screen text ("Saúde"), so fixing a label meant changing data. Now the database and the API carry codes (`health`, `outflow`, `pending`) and the app maps them to Portuguese (`AssistantLabels`). The switch was a hand-written migration with a `Down` that goes back to the old labels, covered by a test that migrates down and up again.

**The aggregator is a port, Pluggy is one adapter.** The API and its services talk to `IOpenFinanceProvider` with Winnie's own types (connection, account, transaction); `PluggyProvider` translates Pluggy's answers and errors, and is the only Pluggy-aware class besides its HTTP client ([spec 022](specs/022-porta-open-finance/spec.md)). The obvious alternative, renaming `IPluggyClient` and keeping its types, would make the next aggregator imitate Pluggy's JSON. Who owns a connection is also resolved in the adapter (Pluggy's `clientUserId`, or the administrator's legacy list), so the ownership rule itself is neutral. The integration tests still fake the Pluggy HTTP client under the real adapter, so they ran unchanged through the refactor. What a new aggregator would still need: its own connection widget in the apps and a fresh check of the transaction sign rule (spec 019), which was measured on Pluggy data.

**PostgreSQL for the assistant, SQL Server kept for the lab.** PostgreSQL broadens what the project teaches about relational databases and runs on the Linux VM where the API will be hosted. The study lab (accounts, deposits, withdrawals) stays on SQL Server and is kept separate.

**Oracle Cloud Always Free instead of Azure.** The Azure plan (spec 013) split the free tier into App Service F1 and Azure SQL with a monthly limit and auto-pause. The Oracle plan (spec 015) is a single ARM64 VM running the API, PostgreSQL and Caddy (HTTPS) with Docker Compose, with data and protection keys surviving restarts, and with a rule never to fall back to a paid resource when free capacity is missing.

**Some names stay in Portuguese on purpose.** The code was translated to English layer by layer ([refactor guide](docs/guia-refactor-ingles.md), in Portuguese). Names already persisted somewhere outside the code did not change: the Android package, the phone's preference keys and queue table, the Data Protection purpose, and the Java names of two Android services (the notification permission and the persisted sync job are tied to them). Renaming any of these would silently lose a session, a queue or a permission after an update.

## Known limitations

- Bank data comes through the Pluggy Demo App (free, personal use): data refreshes about once a day at Pluggy, and new connections are made in Meu Pluggy. If the API logs Pluggy answering 401 "Client is disabled", the Demo App must be reactivated in the Pluggy dashboard; until then syncs answer 503. Since spec 022 the aggregator sits behind `IOpenFinanceProvider`, so moving to another one means a new adapter and its connection widget.
- The Oracle deployment is prepared but has not been run (no free capacity in the region on the first attempt).
- The Android app is built locally but not in CI; its only automated check is an instrumentation test run on a device.
- The Open Finance screen shows up to 100 transactions of an account; the history screen pages through all of them on the server.
- Docs and specs are in Portuguese, and the generated catalog in `docs/catalogo` still lists pre-refactor names.

## Start here

Docs are in Portuguese:

- [App user guide](docs/guia-de-uso.md)
- [Code guide, C# and Android](docs/guia-do-codigo.md)
- [Routes and flows](docs/rotas-e-fluxos.md)
- [Next steps](docs/proximos-passos.md)
- [Local validation of the assistant](specs/016-validacao-local/quickstart.md)

## Running locally

PostgreSQL runs in Docker. From the repository root:

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\Testar-AssistenteLocal.ps1
```

The second command validates the domain, the mobile core and the assistant against throwaway PostgreSQL databases. It never touches the personal database and writes artifacts to `.local/`, so it does not clash with F5 in VS Code.

To start the API, press F5 on the **Finance Assistente (Android - HTTPS 5081)** configuration in VS Code. The Android app calls `https://localhost:5081`; `adb reverse` (USB or wireless debugging, via `.\tools\Preparar-AndroidLocal.ps1`) carries that port from the phone to the API on the PC.

## Continuous integration

On every push and pull request, GitHub Actions ([ci.yml](.github/workflows/ci.yml)) builds the backend and runs every test on a clean Linux runner, with throwaway PostgreSQL and SQL Server service containers. The Android app is left out: the Android workload would make the run much heavier without testing anything new in the backend.

Running on Linux matters because it is the deployment OS. The first run surfaced two differences the Windows PC was hiding:

- **Keyring:** on Windows, `AssistantDataProtection` protects keys with DPAPI; on Linux it requires a certificate. CI generates a throwaway certificate on every run.
- **Database down:** `AccountsSqlServer` (then `ContasSqlServer`) recognized "server unavailable" by Windows socket error codes (10061 and others). On Linux those errors carry other codes, and the API answered 500 instead of 503. Fixed, and covered by the existing tests, which now also run on Linux.

## Layout

- `src/Finance.Domain`: business rules with no infrastructure dependency.
- `src/Finance.Infrastructure`: EF Core, PostgreSQL, Pluggy, CNPJ lookup and persistence.
- `src/Finance.Api`: HTTP routes, identity and application wiring.
- `src/Finance.Mobile.Core`: HTTP client and app logic shared outside Android.
- `src/Finance.Android`: screens and native Android integration.
- `tests/`: xUnit tests for the domain, the API and the mobile core.
- `tools/`: local scripts for PostgreSQL, diagnostics and validation.
- `specs/`: requirements, plans and tasks written with Spec-Kit.

`global.json` pins SDK 10.0.401. Backend and mobile core target `net8.0`; Android targets `net10.0-android`. `Finance.sln` is the full solution, and `Finance.Backend.slnf` loads only the backend, without the Android workload.

## Study lab

Specs 001–005 and the Lab mode keep the original exercise (accounts, deposits, withdrawals and SQL Server). It is separate from the personal assistant and not needed to use or test Winnie; the optional walkthrough is in [local validation](specs/016-validacao-local/quickstart.md).

Local settings, keys, tokens, certificates, databases and financial data must never be committed.

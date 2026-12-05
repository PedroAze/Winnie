# Implementation Plan: Conexão Open Finance pelo Meu Pluggy

**Branch**: `007-open-finance-pluggy` | **Date**: 2026-10-06 | **Spec**: [spec.md](./spec.md)

## Summary

Adicionar uma integração pessoal e somente leitura com o Meu Pluggy. O backend usará as
credenciais locais para obter uma API Key temporária, consultará conexões, contas e
transações e persistirá a origem externa com isolamento por pessoa. A entrega será
incremental: validar conexões, depois sincronizar dados paginados e somente então permitir
revisão dos candidatos importados.

## Technical Context

**Language/Version**: C# 12 / .NET 8; SDK selecionado por `global.json`.

**Primary Dependencies**: ASP.NET Core, EF Core SQL Server, HttpClientFactory e API HTTP Pluggy.

**Storage**: SQL Server do banco pessoal do Assistente.

**Testing**: xUnit, testes de domínio e contratos com HttpMessageHandler/WebApplicationFactory.

**Target Platform**: API local Windows; Android consome a API existente.

**Project Type**: Web service com cliente mobile existente.

**Performance Goals**: conexões em até 30 segundos; sincronização paginada sem carregar todo
o histórico em memória.

**Constraints**: somente leitura; segredos apenas no backend/User Secrets; isolamento por
pessoa; `decimal` para valores; falha parcial não apaga o último sucesso; sem webhooks nesta etapa.

**Scale/Scope**: uso pessoal local, até três instituições e histórico inicial de até 365 dias.

## Constitution Check

*GATE: PASS*

- O domínio continuará sem referência a ASP.NET, Pluggy ou EF; traduções ficam em
  Infrastructure/API.
- Valores externos serão convertidos e validados como `decimal`/BRL antes de entrar no domínio.
- O isolamento usará a pessoa autenticada e chaves externas compostas por pessoa/conexão/conta/transação.
- Persistência e endpoints entram no escopo porque são necessários aos requisitos FR-001–FR-016.
- Nenhuma dependência externa nova é necessária.

## Research Decisions

1. **Autenticação server-side**: `client_id` e `client_secret` chamam `POST /auth`; a API Key
   temporária fica em memória. O Android nunca recebe segredo ou API Key ampla.
2. **Item como conexão**: cada Item do Meu Pluggy será vinculado à pessoa e conservará seu
   identificador externo, estado e atualização.
3. **Sincronização manual inicial**: usar consultas paginadas; webhooks e agenda ficam fora
   desta fase. A API antiga de transações está depreciada, portanto o adaptador deve preparar
   o uso do endpoint v2 com cursor.
4. **Falha segura**: registrar tentativas e preservar o último sucesso; ausência de dados não
   significa saldo zero.
5. **Fonte e campos pessoais separados**: atualizações do provedor não sobrescrevem categoria,
   descrição ou decisão de revisão feitas pela pessoa.

## Project Structure

```text
src/
├── Finance.Domain/Assistente/
├── Finance.Infrastructure/Assistente/
│   ├── Persistence/
│   └── Pluggy/
└── Finance.Api/Assistente/

tests/
├── Finance.Domain.Tests/
└── Finance.Api.Tests/Assistente/
```

**Structure Decision**: manter regras no domínio, persistência e adaptador Pluggy em
`Finance.Infrastructure`, contratos HTTP em `Finance.Api` e testes comportamentais em
`tests`. A tela Android será planejada depois que o contrato estiver estável.

## Phase 0 — Research

- Confirmar autenticação API Key versus Connect Token.
- Confirmar Item, contas, recursos e transações v2 paginadas.
- Registrar limites do Meu Pluggy, atualização diária e ausência de garantia de tempo real.
- Comparar integração manual com SDK; manter HttpClient existente para reduzir dependências
  e permitir testes determinísticos.

## Phase 1 — Design

- Criar `data-model.md` com conexão, conta externa, transação e sincronização.
- Criar `contracts/http.md` para consulta, sincronização, estado e candidatos.
- Criar `quickstart.md` com testes fictícios, validação manual e falhas.
- Planejar migração do banco pessoal sem alterar o laboratório histórico.
- Reavaliar isolamento, precisão monetária, deduplicação e preservação de campos pessoais.

## Complexity Tracking

Nenhuma violação da constituição foi identificada; não há justificativa de complexidade adicional.

## Correção de propriedade e leitura integral — 10/10/2026

`PluggyItem.ClientUserId` alimenta `PropriedadeOpenFinance`; `PluggyOptions.ProprietariosLegados` é um mapa administrativo item→pessoa usado somente na ausência de clientUserId. O `OpenFinanceService` filtra a lista antes de calcular total. O cadastro exige validação externa, e `PropriedadeOpenFinanceFilter` revalida rotas de entidades persistidas, inclusive registros legados. O mapa não é editável por HTTP.

`LeitorTransacoesPluggy.LerTodasAsync` substitui o corte silencioso de 20 páginas. Termina apenas sem nextCursor; detecta ciclos e falha no limite defensivo de 1.000 páginas. `SaveChangesAsync` permanece após a enumeração completa da conta. Erros não incluem corpo do provedor. Não adicionar dependências ao domínio nem copiar credenciais para o Android.

Os testes usam Pluggy simulado e SQL descartável. [Evidências e limitações](validation.md). Fluxos mais amplos de sincronização e revisão previstos acima continuam pendentes onde não cobertos por estas mudanças.

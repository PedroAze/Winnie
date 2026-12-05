# Implementation Plan: Dashboard Financeiro Mobile

**Branch**: `008-dashboard-mobile` | **Date**: 2026-10-06 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/008-dashboard-mobile/spec.md`

**Note**: This template is filled in by the `$speckit-plan` command; its definition describes the execution workflow.

## Summary

Criar uma experiência Android centrada em uma visão geral financeira, com navegação por
menu lateral, cartões de resumo, ações rápidas, estados de sincronização e preferências de
privacidade. A implementação reutilizará os endpoints existentes de perfil, pendências e
Open Finance, mantendo os dados pessoais isolados e distinguindo valores importados de
saldo oficial bancário.

## Technical Context

**Language/Version**: C# 12; .NET 10 Android; backend .NET 8

**Primary Dependencies**: Android SDK nativo via .NET for Android, HttpClient existente e
controles nativos; nenhuma dependência visual nova nesta etapa

**Storage**: Preferências locais protegidas do aplicativo; dados financeiros permanecem no
backend e são consultados pelos endpoints existentes

**Testing**: Build .NET Android, testes xUnit do Mobile.Core quando houver regras extraídas,
e validação manual em dispositivo Android conectado

**Target Platform**: Android API 26+, dispositivo físico usado no desenvolvimento

**Project Type**: Aplicativo mobile Android integrado a uma API ASP.NET existente

**Performance Goals**: Primeiro conteúdo útil em até 3 segundos após respostas disponíveis;
ações de toque com feedback imediato; listas longas sem congelar a tela

**Constraints**: Não expor credenciais Pluggy; não executar operações bancárias; não
apresentar indisponibilidade como saldo zero; preservar logout e isolamento existentes;
manter a solução simples e acessível

**Scale/Scope**: Uma pessoa por sessão, até três instituições no cenário atual, uma tela
principal, menu lateral e telas secundárias existentes reorganizadas

## Constitution Check

*GATE: PASS before Phase 0 research; PASS after Phase 1 design.*

*GATE: PASS*

- O dashboard fica na apresentação Android; nenhuma regra financeira será movida para a
  camada visual.
- Valores continuarão como `decimal` no backend e serão exibidos com moeda explícita.
- As preferências locais não conterão credenciais nem dados bancários completos.
- A feature não cria operações bancárias nem altera o isolamento por pessoa.
- A implementação evitará nova biblioteca visual; controles nativos atendem ao escopo.

## Project Structure

### Documentation (this feature)

```text
specs/008-dashboard-mobile/
├── plan.md              # This file ($speckit-plan command output)
├── research.md          # Phase 0 output ($speckit-plan command)
├── data-model.md        # Phase 1 output ($speckit-plan command)
├── quickstart.md        # Phase 1 output ($speckit-plan command)
├── contracts/           # Phase 1 output ($speckit-plan command)
└── tasks.md             # Phase 2 output ($speckit-tasks command - NOT created by $speckit-plan)
```

### Source Code (repository root)

```text
src/
├── Finance.Android/
│   ├── Telas/
│   │   ├── DashboardActivity.cs
│   │   ├── MenuPrincipal.cs
│   │   └── PreferenciasActivity.cs
│   └── Preferencias/
├── Finance.Mobile.Core/
└── Finance.Api/
    └── Assistente/

tests/
├── Finance.Mobile.Core.Tests/
└── Finance.Api.Tests/
```

**Structure Decision**: manter a UI em `Finance.Android/Telas`, extrair somente formatação
e agregação pura para `Finance.Mobile.Core` quando houver necessidade de testes, e reutilizar
os endpoints atuais em `Finance.Api`. A primeira entrega reorganiza a entrada pós-login para
o dashboard e conserva as telas existentes como destinos do menu.

## Complexity Tracking

Nenhuma violação da constituição foi identificada.

## Ajuste de implementação — 10/10/2026

O coordenador `DashboardSyncService` foi colocado em `src/Finance.Mobile.Core/Apresentacao`, recebendo `ClienteAssistente` por construtor, para permitir testes com HTTP simulado sem Android. `DashboardActivity` injeta `AppServices.Api`. O serviço acumula sucesso por conta e falha por fonte; não impede contas seguintes após uma falha. O código não chama esse coordenador de serviço hospedado: ele roda por ação/carga da tela.

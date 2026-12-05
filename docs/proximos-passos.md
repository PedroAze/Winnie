# Próximos passos do Winnie

Atualizado em 05/12/2026. Este documento separa o que já está disponível do que ainda vale evoluir. A fonte de requisitos continua em `specs/`; ele serve como mapa para não misturar entregas antigas com pendências.

## Já entregue e utilizável localmente

O assistente tem cadastro, login, perfil, conexão Open Finance via Pluggy, sincronização, contas, cartões, histórico paginado, filtros, resumo mensal, revisão, categorias pessoais com regras aprendidas por estabelecimento, análise de despesas por categoria, marcação de conciliação e consulta opcional de estabelecimento por CNPJ.

O ambiente atual usa PostgreSQL no Docker Desktop. A API roda no PC e o Android chega até ela pela ponte ADB (`adb reverse`, por USB ou depuração sem fio); isso é suficiente para desenvolvimento, mas não é hospedagem pública.

A validação principal é:

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\Testar-AssistenteLocal.ps1
```

Ela executa os testes do domínio, núcleo móvel e assistente em bases PostgreSQL temporárias. O SQL Server ficou apenas no laboratório histórico e possui roteiro separado. A suíte completa (`dotnet test Finance.Backend.slnf`) precisa dos dois bancos: `FINANCE_TEST_POSTGRES` e `FINANCE_TEST_SQLSERVER`. Em 05/12/2026: 454 testes, todos aprovados.

## Limitações conhecidas

Encontradas na revisão de 05/12/2026; ficam registradas aqui até virarem tarefa em uma spec.

- **Classificador por substring.** `ClassificadorCategorias` usa `Contains` simples, sem limite de palavra. Termos curtos geram falso positivo: `"99"` casa com qualquer número que contenha 99 (ex.: `PIX 99887766` vira Transporte) e `"tim"` casa com `estimativa` (vira Moradia). O classificador também não tem testes. A correção natural é comparar por palavra inteira, com testes para esses casos.
- **Provedor padrão ainda é SqlServer.** Sem `Assistente:Banco:Provedor`, `PersistenciaAssistente` escolhe SQL Server, embora o banco pessoal hoje seja PostgreSQL. Decidir se o padrão muda ou se a configuração passa a ser obrigatória.
- **Dois históricos de migrations.** `Migrations/` (SQL Server) e `PostgreSqlMigrations/` coexistem. Enquanto o SQL Server for aceito pelo assistente, cada mudança de modelo precisa das duas; decidir se ele será aposentado.
- **`GET /contas/{id}/transacoes` sem paginação.** A tela `OpenFinanceActivity` mostra só as 100 mais recentes; o histórico (`/historico/transacoes`) já pagina.
- **Sincronização longa no cliente.** Históricos muito grandes podem passar do timeout de 30 s do app. Solução futura: sincronizar em segundo plano no servidor e consultar o progresso.

## Prioridade 1 — consolidar qualidade no uso real

- testar no aparelho os fluxos de login, reconexão, troca de conta e sincronização;
- revisar lançamentos que não receberam categoria ou chegaram com descrição curta;
- confirmar que contas, cartões e transferências internas aparecem como esperado nos dados importados;
- melhorar mensagens de carregamento, vazio, falha de rede e sessão expirada sempre que surgir um caso confuso;
- registrar uma evidência sintética de cada correção de comportamento nas specs correspondentes.

## Prioridade 2 — evoluir a análise financeira

- corrigir o classificador por substring (ver limitações) e cobrir com testes;
- evoluir as regras por estabelecimento (hoje: chave = letras da descrição) para casos em que o mesmo lugar aparece com nomes diferentes;
- melhorar a explicação de por que uma transação foi classificada ou excluída do fluxo mensal;
- criar indicadores que comparem períodos sem se passarem por saldo bancário;
- só então introduzir assistência por IA, com fatos, incertezas e sugestões claramente separados.

## Prioridade 3 — publicar com segurança

A publicação permanece adiada, mas os artefatos estão prontos: `Dockerfile` ARM64, `deploy/oracle/compose.yaml` (API, PostgreSQL e Caddy com HTTPS), `.env.example` e roteiro em `specs/015-publicacao-oracle/quickstart.md`. A spec 013 (Azure) foi abandonada em favor da 015. Antes de colocar a API fora do computador, será preciso planejar URL HTTPS, domínio, variáveis secretas, banco persistente, migrations, backup, email real, controle de gastos e configuração do Android. A tentativa de Oracle Always Free não criou uma VM porque a região não tinha capacidade para a forma gratuita escolhida.

Enquanto isso, manter o uso local evita custo e permite estudar C#, PostgreSQL, EF Core, REST e Android com segurança.

## Organização recomendada

- `README.md`: entrada rápida e estado atual.
- `docs/`: guias didáticos e de uso.
- `specs/`: requisitos, decisões e evidências Spec-Kit.
- `src/`: aplicação.
- `tests/`: validação xUnit.
- `tools/`: automações locais.
- `deploy/`: publicação (o `.env` real e `secrets/` nunca vão para o Git).

Não crie novas camadas ou projetos apenas para aumentar a arquitetura. Cada nova peça deve resolver uma necessidade concreta e ser documentada no plano da funcionalidade.

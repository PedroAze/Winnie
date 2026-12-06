# Próximos passos do Winnie

Atualizado em 05/12/2026. Este documento separa o que já funciona do que vem a seguir, em ordem. A fonte de requisitos continua em `specs/`: quando um item daqui começar, ele vira uma spec nova (ou tarefa de uma existente) e sai desta lista.

## Onde estamos

O assistente tem cadastro, login, perfil, conexão Open Finance via Pluggy, sincronização, contas, cartões, histórico paginado com filtros, resumo mensal, revisão, categorias com regras aprendidas por estabelecimento, análise de despesas por categoria, marcação de conciliação e consulta de estabelecimento por CNPJ.

A API roda no PC com PostgreSQL em Docker; o Android chega até ela pela ponte ADB (`adb reverse`, USB ou depuração sem fio). Validação do dia a dia:

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\Testar-AssistenteLocal.ps1
```

A suíte completa (`dotnet test Finance.Backend.slnf`) precisa de `FINANCE_TEST_POSTGRES` e `FINANCE_TEST_SQLSERVER`. Em 05/12/2026: **513 testes, todos aprovados** no Windows e no Linux (CI no GitHub Actions a cada push).

## Mapa

Tamanho: **P** = uma tarde, **M** = alguns dias, **G** = uma spec inteira. Cada item diz como saber que terminou.

### Fase 0 — Decisões pendentes (só você decide; destravam o resto)

| # | Decisão | Opções | Impacto |
| --- | --- | --- | --- |
| D1 | ~~Provedor padrão do banco~~ ✅ decidida em 05/12/2026 | Escolhida (a): padrão `PostgreSql` | Sem `Assistente:Banco:Provedor`, a API usa PostgreSQL; SQL Server só declarado. Efeito colateral tratado: `dotnet ef` para o histórico SQL Server agora exige `Assistente__Banco__Provedor=SqlServer`, senão geraria migration de PostgreSQL na pasta errada |
| D2 | Aposentar SQL Server no assistente? | (a) sim: remover `Migrations/` do assistente e o ramo SqlServer; (b) manter os dois | Com (b), toda mudança de modelo exige migration dupla. O laboratório (specs 001–005) continua em SQL Server de qualquer forma |
| D3 | ~~Categoria de marketplaces e PIX genéricos~~ ✅ decidida em 05/12/2026 | Intermediários de pagamento (Mercado Pago, Mercado Livre, PicPay, PagSeguro, "PAG*", "MP *"...) ficam **sem sugestão**, e não "Outros"/"Compras": atrás deles pode estar qualquer vendedor, e um balde genérico esconderia o gasto sem pedir revisão. "Pagamento" sozinho deixou de indicar Salário | Implementada no item 2.2 |

### Fase 1 — Portfólio e qualidade (alinhado ao guia de carreira)

| # | Item | Tam. | Pronto quando |
| --- | --- | --- | --- |
| 1.1 | ~~CI no GitHub Actions~~ ✅ 05/12/2026 | M | Feito: `.github/workflows/ci.yml` roda build + todos os testes em Linux com PostgreSQL e SQL Server como *service containers*; badge no README. Achou um bug real (503 virava 500 fora do Windows). Próximo degrau opcional: compilar o APK Android num job separado |
| 1.2 | **README com decisões de design** | P | Seção "Decisões" com pelo menos: por que PostgreSQL em vez de SQL Server; por que Oracle e não Azure; por que endpoints em `partial` por assunto; por que regra de categoria por "chave de estabelecimento" (e sua limitação); por que o isolamento tem duas camadas |
| 1.3 | Validação visual da spec 018 (T009) | P | Análise por categoria conferida no celular com dados reais; registro sintético em `specs/018-.../validation.md` |
| 1.4 | Explicação de 90 segundos | P | Você consegue explicar, sem olhar a tela, o caminho "Atualizar dados → sincronização → regra de categoria" e o refactor do `PluggyEndpoints` |

### Fase 2 — Dados corretos para análise

| # | Item | Tam. | Pronto quando |
| --- | --- | --- | --- |
| 2.1 | **Conciliação entre origens** | G | Transferência entre contas próprias não conta como saída + entrada, e o pagamento da fatura não duplica as compras do cartão. Testes com pares sintéticos. É o maior risco de número errado nos resumos hoje |
| 2.2 | ~~Ajustes do classificador (após D3)~~ ✅ 05/12/2026 | P | Feito: `IntermediariosPagamento` tira o nome do intermediário antes de classificar (o vendedor que vier depois ainda conta: "MP *POSTO SHELL" → Transporte) e impede regra aprendida quando a descrição é só o intermediário (senão categorizar uma compra no Mercado Pago categorizaria todas). Regras antigas com chave assim deixam de ser aplicadas, mas continuam na lista até serem excluídas. Limitação conhecida: "proventos" ainda vira Salário, mas também é o nome de dividendos de ações/FII |
| 2.3 | Regras por estabelecimento mais robustas | M | Mesmo lugar com nomes diferentes (ex.: "PAG*LOJAX" e "LOJA X LTDA") pode cair na mesma regra; usar o CNPJ enriquecido quando existir |
| 2.4 | ~~Paginar `GET /contas/{id}/transacoes`~~ ✅ 06/12/2026 | P | Feito: 50 por página com desempate estável pelo Id; `OpenFinanceActivity` navega por páginas em vez de cortar em 100 |
| 2.5 | ~~Padronizar 404 das regras de categoria~~ ✅ 06/12/2026 | P | Feito: responde `nao_encontrado` via `ProblemasAssistente`, como as demais rotas |

### Fase 3 — Robustez

| # | Item | Tam. | Pronto quando |
| --- | --- | --- | --- |
| 3.1 | Sincronização em segundo plano no servidor | G | O app dispara a sincronização e consulta o progresso; históricos grandes deixam de estourar o timeout de 30 s do cliente |
| 3.2 | Menos chamadas ao Pluggy por requisição | M | `PropriedadeOpenFinanceFilter` e `conexoes-salvas` consultam o item no Pluggy a cada chamada; um cache curto da posse (com expiração) reduz latência sem perder a revalidação |

### Fase 4 — Publicação (spec 015)

Os artefatos estão prontos: `Dockerfile` ARM64, `deploy/oracle/compose.yaml` (API, PostgreSQL e Caddy com HTTPS), `.env.example` e o roteiro em `specs/015-publicacao-oracle/quickstart.md`. A tentativa anterior não criou VM por falta de capacidade da forma gratuita na região. Antes de publicar: decidir D2, manter o CI (1.1) verde, domínio, email real (hoje é Mailpit), backup do volume do PostgreSQL e URL de produção no Android (`AppServices`).

**Pronto quando:** o app no celular funciona fora da rede de casa, sem o PC ligado.

### Fase 5 — IA

Só depois da Fase 2: com dados conciliados, a IA pode explicar gastos apontando para transações concretas, separando fato, incerteza e sugestão. Antes disso, ela explicaria números que podem estar duplicados.

## Organização recomendada

- `README.md`: entrada rápida e estado atual.
- `docs/`: guias didáticos e de uso.
- `specs/`: requisitos, decisões e evidências Spec-Kit.
- `src/`: aplicação.
- `tests/`: validação xUnit.
- `tools/`: automações locais.
- `deploy/`: publicação (o `.env` real e `secrets/` nunca vão para o Git).

Não crie novas camadas ou projetos apenas para aumentar a arquitetura. Cada nova peça deve resolver uma necessidade concreta e ser documentada no plano da funcionalidade.

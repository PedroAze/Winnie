# Finance API — Assistente financeiro pessoal

Projeto de estudo de C# e orientação a objetos: aplicativo Android para ajudar a entender
entradas e despesas observadas em notificações bancárias autorizadas.

## Comece aqui

- [Guia de uso: cadastro, captura, revisão e atualização do app](docs/guia-de-uso.md).
- [Guia do código: C#, Android e comparações com Delphi](docs/guia-do-codigo.md).
- [Próximas entregas e organização das funcionalidades](docs/proximos-passos.md).
- [Quickstart técnico: ambiente e comandos de validação](specs/006-assistente-financeiro/quickstart.md).

## Estado atual — 04/10/2026

Backend com identidade, perfil, importação inicial e revisão de registros pessoais.
Android com telas de acesso, perfil, bancos/captura e revisão, além de fila local e envio.
Acesso básico já validado em aparelho; captura real, falhas de sincronização e matriz completa
de revisão ainda precisam de validação. Nenhum formato bancário foi homologado.

Listagem geral de movimentações, resumos e IA permanecem pendentes. A configuração atual
usa API no PC, SQL Server e conexão Android por USB; não é uma aplicação hospedada.
O assistente não executa pagamentos nem informa saldo oficial dos bancos.

## Estrutura

- `src/Finance.Domain`: regras de negócio independentes de infraestrutura.
- `src/Finance.Infrastructure`: SQL Server, EF Core, email e serviços de persistência/revisão.
- `src/Finance.Api`: rotas HTTP e composição do servidor.
- `src/Finance.Mobile.Core`: sessão, cliente HTTP e lógica portátil do app.
- `src/Finance.Android`: telas e integração nativa com Android.
- `tests/`: testes de domínio, API, núcleo móvel e aparelho.
- `tools/`: scripts locais de preparação e diagnóstico.

SDK selecionado em `global.json`: 10.0.401. Destinos: backend/núcleo portátil `net8.0` e
Android `net10.0-android`. `Finance.sln` é a solução única; `Finance.Backend.slnf` permite
compilar o backend sem o workload Android.

## Desenvolvimento por especificação

A [visão do produto](specs/visao-produto.md) orienta a funcionalidade ativa
[006 — Assistente financeiro](specs/006-assistente-financeiro/spec.md).
Consulte o [plano](specs/006-assistente-financeiro/plan.md), as
[tarefas](specs/006-assistente-financeiro/tasks.md) e as
[evidências e limitações](specs/006-assistente-financeiro/validation.md).
A [constituição](.specify/memory/constitution.md) define os princípios de arquitetura e qualidade.

As especificações 001–005 e o modo Laboratório preservam o exercício histórico de contas,
depósitos/saques e extratos. Seus dados ficam separados do assistente pessoal e não representam
finanças reais. O [guia 005](specs/005-listagem-selecao-contas/quickstart.md) documenta esse exercício.

Configurações locais, certificados, tokens, bancos locais e dados financeiros não devem ser
publicados no Git. Os guias explicam o ambiente sem incluir credenciais pessoais.

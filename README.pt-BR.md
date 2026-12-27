# Winnie — assistente financeiro pessoal

[![CI](https://github.com/PedroAze/Winnie/actions/workflows/ci.yml/badge.svg)](https://github.com/PedroAze/Winnie/actions/workflows/ci.yml)

*English version: [README.md](README.md).*

O Winnie é um projeto de estudo em C#. Ele reúne uma API ASP.NET Core, um aplicativo Android e um banco PostgreSQL local para ajudar uma pessoa a visualizar os próprios dados financeiros, importados com autorização via Open Finance.

Ele **não é um banco**: não faz pagamentos, não movimenta dinheiro e não apresenta os números importados como saldo oficial da instituição.

> **Status (dezembro de 2026): retomado.** O trial da conta no Pluggy expirou em 13/12/2026 e a API foi desativada ("Client is disabled"). O acesso voltou em 19/12/2026 reativando o **Pluggy Demo App** no painel do Pluggy, que lê as conexões bancárias feitas no Meu Pluggy para uso pessoal. O teste do primeiro sync depois disso achou e corrigiu um bug real: remover uma conexão deixava pares de transferência apontando para linhas apagadas, e todo sync de transações seguinte falhava (#36). Na migração para .NET MAUI Blazor Hybrid ([spec 020](specs/020-migracao-maui/tasks.md)), "Conectar banco" ainda precisa de uma conexão real de ponta a ponta ([#31](https://github.com/PedroAze/Winnie/issues/31)).

## Como isso é construído

Estou aprendendo C#/.NET através desse projeto, e construo com uso forte e deliberado do Claude (assistente de IA da Anthropic) em vez de escrever cada linha na mão. O fluxo é spec-first, não "pede e aceita": cada funcionalidade começa como uma spec escrita e uma lista de tarefas em `specs/` (usando [Spec-Kit](https://github.com/github/spec-kit)) antes de qualquer código ser gerado, e nada entra sem compilar limpo e passar nos testes do CI (veja [Integração contínua](#integração-contínua)). Eu reviso cada mudança, peço pra IA justificar decisões não óbvias, e as [Decisões de design](#decisões-de-design) abaixo são as que eu consigo explicar e defender, não só as que passaram no build. Bug real encontrado no caminho ganhou um teste que falha, commitado antes do fix — os dois problemas de cross-platform no CI, e o bug de pares pendurados acima, são exemplos disso. Esse repositório é tanto um registro de eu aprendendo a dirigir e auditar desenvolvimento assistido por IA quanto um app financeiro.

## O que já funciona

- cadastro, confirmação de email, login e perfil pessoal;
- conexão Open Finance via Pluggy e sincronização autorizada;
- contas e cartões importados, mantendo cada conexão vinculada à própria pessoa;
- histórico de transações com busca, período, instituição, conta/cartão, sentido e categoria;
- visão mensal de entradas, saídas e resultado, sem contar duas vezes o dinheiro que só mudou de conta (transferências entre contas próprias e pagamento de fatura são conciliados em pares e ficam fora dos totais);
- revisão manual, categorias pessoais e conciliação de lançamentos;
- enriquecimento opcional de estabelecimento por CNPJ, com cache local;
- regras de categoria aprendidas por estabelecimento e análise de despesas por categoria;
- aplicativo Android que consome a API do PC pela ponte ADB;
- PostgreSQL local em Docker Desktop;
- publicação na Oracle Cloud preparada (`Dockerfile` + `deploy/oracle`), ainda não executada.

As categorias e o enriquecimento são auxiliares: alguns lançamentos podem continuar sem categoria ou com descrição incompleta e devem ser revisados pela pessoa.

## Decisões de design

**Duas camadas de isolamento entre pessoas.** O `AssistantDbContext` tem filtro global por pessoa em todas as entidades pessoais: mesmo uma consulta que esquece a pessoa no `Where` só enxerga dados de quem está logado. Por cima disso, o `OpenFinanceOwnershipFilter` verifica toda rota com ID: sobe pelos relacionamentos locais até a conexão e pergunta ao Pluggy quem é o dono do item. Conhecer o ID de outra pessoa não basta para ler os dados dela. A primeira camada protege de um filtro esquecido no código; a segunda, de um vínculo gravado errado por uma versão antiga.

**Movimentação interna vira par, e empate não pareia.** Uma transferência entre contas próprias aparece duas vezes (sai de uma, entra na outra), e o pagamento da fatura aparece na conta e no cartão. O Winnie pareia pelo valor e por uma distância de até três dias e deixa o par fora dos totais. Quando dois candidatos são igualmente prováveis, nenhum é pareado: escolher um seria chute, e um par errado esconde um gasto real. A pessoa pode desfazer ou recusar um par, e um par recusado nunca é refeito por uma sincronização seguinte.

**Regra de categoria pela chave do estabelecimento, não pela descrição.** Uma regra aprendida na revisão vale para o mesmo estabelecimento depois, mesmo com outro número na descrição. Quando a descrição só mostra um intermediário de pagamento (Mercado Pago, PicPay...), nenhuma regra é aprendida: o intermediário é o mesmo para milhares de vendedores, e uma regra juntaria todos. A limitação é que compras por intermediário sempre precisam de revisão manual.

**Valores gravados são códigos em inglês; o app mostra rótulos em português.** As categorias do Open Finance eram gravadas como texto de tela ("Saúde"), então corrigir um rótulo era mudar dado. Agora o banco e a API usam códigos (`health`, `outflow`, `pending`) e o app traduz para português (`AssistantLabels`). A troca foi uma migration escrita à mão, com `Down` que volta aos rótulos antigos, coberta por um teste que desce e sobe a migration.

**O agregador é uma porta; o Pluggy é um adaptador.** A API e os serviços falam com `IOpenFinanceProvider` usando tipos do próprio Winnie (conexão, conta, transação); o `PluggyProvider` traduz as respostas e os erros do Pluggy e é a única classe que conhece o Pluggy além do cliente HTTP dele ([spec 022](specs/022-porta-open-finance/spec.md)). A alternativa óbvia, renomear o `IPluggyClient` e manter os tipos, obrigaria o próximo agregador a imitar o JSON do Pluggy. O dono da conexão também é resolvido no adaptador (o `clientUserId` do Pluggy ou a lista legada do administrador), então a regra de dono ficou neutra. Os testes de integração continuam trocando só o cliente HTTP do Pluggy, por baixo do adaptador real, e por isso rodaram sem mudança durante o refactor. O que um agregador novo ainda exige: o widget de conexão dele nos apps e medir de novo a regra de sinal das transações (spec 019), que foi medida em dados do Pluggy.

**PostgreSQL no assistente, SQL Server mantido no laboratório.** O PostgreSQL amplia o que o projeto ensina de banco relacional e roda na VM Linux onde a API vai ser publicada. O laboratório de estudo (contas, depósitos, saques) continua em SQL Server, separado.

**Oracle Cloud Always Free em vez de Azure.** O plano na Azure (spec 013) dividia a oferta gratuita em App Service F1 e Azure SQL com limite mensal e pausa automática. O plano na Oracle (spec 015) é uma única VM ARM64 com API, PostgreSQL e Caddy (HTTPS) em Docker Compose, com dados e chaves de proteção sobrevivendo a reinícios, e com a regra de nunca cair para um recurso pago quando faltar capacidade gratuita.

**Alguns nomes continuam em português de propósito.** O código foi traduzido para inglês camada por camada ([guia do refactor](docs/guia-refactor-ingles.md)). Nomes já gravados fora do código não mudaram: o pacote do app, as chaves de preferência e a tabela da fila no celular, o propósito do Data Protection e o nome Java de dois serviços Android (a permissão de notificações e o job de envio persistido estão presos a eles). Trocar qualquer um faria o app perder, sem aviso, a sessão, a fila ou a permissão depois de uma atualização.

## Limitações conhecidas

- Os dados bancários chegam pelo Pluggy Demo App (gratuito, uso pessoal): os dados atualizam cerca de uma vez por dia no Pluggy, e conexões novas são feitas no Meu Pluggy. Se o log da API mostrar o Pluggy respondendo 401 "Client is disabled", é preciso reativar o Demo App no painel do Pluggy; até lá os syncs respondem 503. Desde a spec 022 o agregador fica atrás de `IOpenFinanceProvider`, então trocar de agregador significa um adaptador novo e o widget de conexão dele.
- A publicação na Oracle está preparada mas não foi executada (faltou capacidade gratuita na região na primeira tentativa).
- O app Android é compilado localmente, não no CI; a única verificação automatizada dele é um teste instrumentado rodado no aparelho.
- A tela Open Finance mostra até 100 transações de uma conta; a tela de histórico pagina todas no servidor.
- O catálogo gerado em `docs/catalogo` ainda lista os nomes de antes do refactor.

## Comece por aqui

- [Guia de uso do aplicativo](docs/guia-de-uso.md)
- [Guia do código, C# e Android](docs/guia-do-codigo.md)
- [Rotas e fluxos](docs/rotas-e-fluxos.md)
- [Próximos passos do projeto](docs/proximos-passos.md)
- [Validação local do assistente](specs/016-validacao-local/quickstart.md)

## Executar localmente

O PostgreSQL local roda no Docker. Na raiz do repositório:

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\Testar-AssistenteLocal.ps1
```

O segundo comando valida domínio, núcleo móvel e assistente em bancos temporários PostgreSQL. Ele não usa a sua base pessoal e grava artefatos em `.local/`, evitando conflitos com o F5 do VS Code.

Para iniciar a API, use F5 na configuração **Finance Assistente (Android - HTTPS 5081)** do VS Code. O app Android chama `https://localhost:5081`; a ponte `adb reverse` (USB ou depuração sem fio, via `.\tools\Preparar-AndroidLocal.ps1`) leva essa porta do celular até a API do PC. Detalhes no [guia de uso](docs/guia-de-uso.md).

## Integração contínua

A cada push e pull request, o GitHub Actions ([ci.yml](.github/workflows/ci.yml)) compila o backend e roda todos os testes num Linux limpo, com PostgreSQL e SQL Server descartáveis como *service containers*. O app Android fica de fora (o workload Android pesaria a execução sem testar nada novo do backend).

Rodar em Linux não é detalhe: é o sistema da publicação na Oracle. Logo na primeira execução apareceram duas diferenças que o PC com Windows escondia:

- **Keyring:** no Windows a `AssistantDataProtection` protege as chaves com DPAPI; no Linux ela exige um certificado. O CI gera um certificado descartável a cada execução.
- **Banco fora do ar:** `AccountsSqlServer` (na época `ContasSqlServer`) reconhecia "servidor indisponível" pelos códigos de erro de socket do Windows (10061 etc.). No Linux esses erros chegam com outro código, e a API respondia 500 em vez de 503. Corrigido e coberto pelos testes que já existiam, agora executados também em Linux.

## Estrutura

- `src/Finance.Domain`: regras de negócio sem dependência de infraestrutura.
- `src/Finance.Infrastructure`: EF Core, PostgreSQL, integração Pluggy, CNPJ e persistência.
- `src/Finance.Api`: rotas HTTP, identidade e composição da aplicação.
- `src/Finance.Mobile.Core`: cliente HTTP e lógica reaproveitável do app.
- `src/Finance.Android`: telas e integração nativa Android.
- `tests/`: testes xUnit de domínio, API e núcleo móvel.
- `tools/`: scripts locais para PostgreSQL, diagnóstico e validação.
- `specs/`: requisitos, planos e tarefas criados com Spec-Kit.

O SDK selecionado em `global.json` é 10.0.401. Backend e núcleo móvel usam `net8.0`; Android usa `net10.0-android`. `Finance.sln` é a solução completa e `Finance.Backend.slnf` permite trabalhar no backend sem carregar o workload Android.

## Laboratório de estudo

As specs 001–005 e o modo Laboratório preservam o exercício de Conta, depósitos, saques e SQL Server. Ele é separado do assistente pessoal e não é necessário para usar ou testar o Winnie; o roteiro opcional está em [validação local](specs/016-validacao-local/quickstart.md).

Configurações locais, chaves, tokens, certificados, bancos e dados financeiros não devem ser publicados no Git.

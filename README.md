# Finance API — Winnie, assistente financeiro pessoal

[![CI](https://github.com/PedroAze/Winnie/actions/workflows/ci.yml/badge.svg)](https://github.com/PedroAze/Winnie/actions/workflows/ci.yml)

O Winnie é um projeto de estudo em C# e orientação a objetos. Ele reúne uma API ASP.NET Core, um aplicativo Android e um banco PostgreSQL local para ajudar uma pessoa a visualizar dados financeiros importados com autorização.

Ele **não é um banco**: não faz pagamentos, não movimenta dinheiro e não apresenta os números importados como saldo oficial da instituição.

## O que já funciona

- cadastro, confirmação de email, login e perfil pessoal;
- conexão Open Finance via Pluggy e sincronização autorizada;
- contas e cartões importados, mantendo cada conexão vinculada à própria pessoa;
- histórico de transações com busca, período, instituição, conta/cartão, sentido e categoria;
- visão mensal de entradas, saídas e resultado, sem contar duas vezes o dinheiro que só mudou de conta (transferências entre contas próprias e pagamento de fatura são conciliados e ficam fora dos totais);
- revisão manual, categorias pessoais e conciliação de lançamentos;
- enriquecimento opcional de estabelecimento por CNPJ, com cache local;
- regras de categoria aprendidas por estabelecimento e análise de despesas por categoria;
- aplicativo Android que consome a API do PC pela ponte ADB;
- PostgreSQL local em Docker Desktop;
- publicação na Oracle Cloud preparada (`Dockerfile` + `deploy/oracle`), ainda não executada.

As categorias e o enriquecimento são auxiliares: alguns lançamentos podem continuar sem categoria ou com descrição incompleta e devem ser revisados pela pessoa.

## Comece por aqui

- [Guia de uso do aplicativo](docs/guia-de-uso.md)
- [Guia do código, C# e Android](docs/guia-do-codigo.md)
- [Catálogo de arquivos, classes e métodos](docs/catalogo/README.md)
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

- **Keyring:** no Windows a `ProtecaoAssistente` protege as chaves com DPAPI; no Linux ela exige um certificado. O CI gera um certificado descartável a cada execução.
- **Banco fora do ar:** `ContasSqlServer` reconhecia "servidor indisponível" pelos códigos de erro de socket do Windows (10061 etc.). No Linux esses erros chegam com outro código, e a API respondia 500 em vez de 503. Corrigido e coberto pelos testes que já existiam, agora executados também em Linux.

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

## Laboratório histórico

As specs 001–005 e o modo Laboratório preservam o exercício de Conta, depósitos, saques e SQL Server. Ele é separado do assistente pessoal. Caso queira estudá-lo, siga o roteiro opcional em [validação local](specs/016-validacao-local/quickstart.md); ele não é necessário para usar ou testar o Winnie atual.

Configurações locais, chaves, tokens, certificados, bancos e dados financeiros não devem ser publicados no Git.

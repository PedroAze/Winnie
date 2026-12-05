# Especificação: persistência do assistente em PostgreSQL

## Objetivo

Permitir que o assistente financeiro pessoal use PostgreSQL como banco principal, preservando o comportamento atual da API, os dados existentes e o isolamento entre pessoas, para ampliar o aprendizado de banco relacional e facilitar futura hospedagem em uma VM Linux.

## Requisitos confirmados

- O assistente pessoal deve continuar oferecendo as mesmas telas, rotas e regras observáveis após a migração.
- As informações existentes de usuário, conexões Open Finance, contas, transações, revisões, categorias e regras pessoais devem ser preservadas.
- O banco SQL Server atual deve permanecer intacto até a validação completa da cópia para PostgreSQL.
- Falhas de persistência não podem expor detalhes de conexão, dados bancários ou dados de outras pessoas.
- O laboratório histórico de Conta não faz parte da primeira migração; ele permanece em SQL Server para não ampliar o escopo.

## Histórias e critérios de aceite

### US1 — Usar o assistente com PostgreSQL (P1)

Como pessoa autenticada, quero continuar usando o assistente após a troca do banco para que a melhoria de infraestrutura não altere minha experiência.

1. Dado que a API foi configurada para PostgreSQL, quando entro no aplicativo, então vejo apenas meus dados e o painel carrega normalmente.
2. Dado que cadastro uma revisão ou categoria, quando consulto novamente, então a alteração permanece registrada.
3. Dado que uma operação de persistência falha, então recebo mensagem segura e meu estado anterior permanece preservado.

### US2 — Preservar os dados existentes (P1)

Como pessoa que já usa o assistente, quero encontrar meus dados depois da migração para não precisar reconectar bancos ou repetir revisões.

1. Dado o banco SQL Server local validado, quando a cópia é concluída, então a mesma pessoa pode entrar usando sua senha já cadastrada.
2. Dado o histórico existente, quando comparo os dois bancos por contagens agregadas e identidades, então os resultados correspondem.
3. Dado erro durante a cópia, então o PostgreSQL incompleto não é promovido como banco ativo e o SQL Server continua utilizável.

### US3 — Aprender a operar o banco localmente (P2)

Como estudante, quero iniciar e inspecionar um PostgreSQL local de forma reproduzível para praticar configuração, migrations, backup e consulta sem depender de serviço pago.

1. Dado um ambiente novo com os pré-requisitos documentados, quando sigo o quickstart, então consigo iniciar o banco, aplicar o esquema e executar a API.
2. Dado que o banco não está disponível, quando inicio a API, então a falha indica indisponibilidade sem exibir segredo de conexão.

## Limites e premissas

- PostgreSQL será o banco do assistente; a migração do laboratório de Conta poderá ser planejada separadamente.
- O primeiro ambiente PostgreSQL é local e voltado a desenvolvimento. Hospedagem Oracle ou outra nuvem depende da validação desta migração.
- A cópia de dados será executada explicitamente, com backup verificável, e não durante a inicialização da API.
- As migrations geradas para SQL Server não serão reutilizadas como scripts SQL no PostgreSQL; o esquema PostgreSQL terá histórico próprio.

## Critérios de sucesso

- Login, painel, histórico, sincronização e edição de categoria funcionam com PostgreSQL sem mudança no contrato HTTP público.
- A cópia de dados preserva 100% dos registros verificados por contagens agregadas e identificadores, sem exibir transações em logs de validação.
- A aplicação continua passando pelos testes de comportamento relevantes após a troca do provedor.
- Um ambiente local PostgreSQL pode ser iniciado e removido sem modificar o banco SQL Server de origem.

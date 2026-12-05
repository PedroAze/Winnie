# Plano técnico: PostgreSQL para o assistente

## Diagnóstico atual

O domínio, a API REST e o Android não dependem diretamente de SQL Server. A persistência do assistente, porém, usa EF Core com SQL Server, migrations geradas para esse provedor, `rowversion`, collation binária e restrições com sintaxe SQL Server. Há 25 arquivos de migration no contexto pessoal.

## Decisões

- Manter `Finance.Domain` e os contratos HTTP sem dependência de banco.
- Adicionar o provedor Npgsql compatível com EF Core 8 em `Finance.Infrastructure` e selecionar o provedor do assistente por configuração explícita.
- Preservar SQL Server como ambiente de origem e retorno até que PostgreSQL seja validado; não converter nem apagar o banco existente.
- Criar um histórico inicial de migrations exclusivo para PostgreSQL a partir do modelo atual, em vez de executar migrations SQL Server contra outro provedor.
- Mapear concorrência otimista para mecanismo compatível com PostgreSQL e testar conflitos de edição. `rowversion` é específico de SQL Server.
- Remover do modelo do assistente expressões específicas de SQL Server, como collation `Latin1_General_100_BIN2`, filtros com colchetes e restrições SQL Server, substituindo-as por equivalentes PostgreSQL com comportamento testado.
- Criar uma ferramenta de cópia explícita, executada somente com origem e destino informados. Ela preserva GUIDs e credenciais já protegidas pelo Identity, e valida contagens agregadas antes de tornar PostgreSQL ativo.
- Usar PostgreSQL local em contêiner para desenvolvimento. A decisão de publicar em Oracle será tomada depois de validar a API com PostgreSQL.

## Etapas

1. Criar ambiente PostgreSQL local reproduzível e configuração separada, sem segredos no Git.
2. Adaptar mapeamentos e infraestrutura do assistente ao provider PostgreSQL.
3. Criar esquema PostgreSQL novo e testes de integração do provedor.
4. Implementar ferramenta de cópia SQL Server → PostgreSQL e validação agregada.
5. Testar todos os fluxos relevantes usando PostgreSQL; só então apontar o ambiente de desenvolvimento para ele.
6. Manter documentação de retorno para SQL Server e preparar, em funcionalidade posterior, a implantação em VM Oracle.

## Verificação constitucional

- Domínio permanece independente de Npgsql, EF Core, Docker e Oracle.
- Invariantes e encapsulamento continuam sendo aplicados antes da persistência.
- Valores monetários continuam `decimal`, com precisão PostgreSQL declarada e testada.
- A mudança cria abstrações somente onde a dependência do provider exige, mantendo o restante da solução simples.
- Testes xUnit cobrirão criação, consulta, concorrência, isolamento e falha de conexão no PostgreSQL.

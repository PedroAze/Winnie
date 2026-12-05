# Evidência de validação local

Data: 23/10/2026

- PostgreSQL executado localmente em Docker e migration aplicada com sucesso.
- A cópia SQL Server → PostgreSQL foi executada após confirmação de backup.
- As contagens agregadas foram validadas dentro da transação: usuários, perfis, conexões, contas, regras e transações coincidiram entre origem e destino.
- Teste de integração PostgreSQL aprovado: cria banco temporário, aplica a migration e persiste uma movimentação; o banco temporário é removido ao final.
- `dotnet build Finance.Backend.slnf --no-restore -v:minimal`: aprovado sem avisos e sem erros.
- A API iniciou em modo Assistente com o provider PostgreSQL na porta temporária 5091.

Nenhuma credencial, e-mail, descrição, valor de transação ou conteúdo financeiro foi registrado neste arquivo.
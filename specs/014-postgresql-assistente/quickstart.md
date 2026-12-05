# Quickstart: PostgreSQL local

## O que será executado

O Docker cria um contêiner, um processo isolado que contém PostgreSQL e seus arquivos de dados. Ele expõe a porta `5432` somente neste computador. O SQL Server `FinanceAssistente` não é modificado por esta preparação.

## Banco local

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\postgres\Aplicar-Migrations-PostgreSql.ps1
```

O arquivo `tools/postgres/postgres.local.env` contém a senha local, fica ignorado pelo Git e não deve ser enviado ao repositório. Para parar o banco sem apagar seus dados:

```powershell
.\tools\postgres\Parar-PostgreSql.ps1
```

## Validar a cópia sem alterar dados

Com o Docker ligado e o SQL Server atual disponível, execute na raiz do repositório:

```powershell
.\tools\Migrar-SqlServer-Para-PostgreSql.ps1
```

Esse é o modo de simulação. Ele lê somente contagens agregadas das 16 tabelas do assistente e não grava no PostgreSQL.

## Copiar os dados

Primeiro faça um backup no SQL Server Management Studio. Depois, com o PostgreSQL ainda vazio, execute:

```powershell
.\tools\Migrar-SqlServer-Para-PostgreSql.ps1 -Aplicar -BackupConfirmado
```

A ferramenta exige os dois parâmetros, recusa um destino que já tenha dados, preserva identificadores, compara as contagens da origem e do destino e desfaz toda a transação se houver falha. Ela não escreve valores financeiros, descrições, e-mails ou connection strings no terminal.

Depois de uma cópia validada, o próximo passo é apontar a API local para PostgreSQL nos User Secrets e testar o login e a sincronização antes de desativar qualquer uso do SQL Server.
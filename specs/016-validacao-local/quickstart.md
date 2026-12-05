# Quickstart: validação local

## Validar o assistente atual

1. Abra o Docker Desktop.
2. No terminal, na raiz do projeto, execute:

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\Testar-AssistenteLocal.ps1
```

O segundo comando cria bancos temporários e os remove ao fim. Ele não usa sua base pessoal.

## Quando o script avisar que falta configuração

- **Arquivo PostgreSQL ausente**: crie-o uma única vez com `.\tools\postgres\Iniciar-PostgreSql.ps1 -CriarConfiguracao`, troque a senha de exemplo e execute o comando novamente.
- **Docker desligado**: abra Docker Desktop e espere aparecer “Engine running”.
- **F5 aberto**: o script já usa `.local/` para não disputar os DLLs da API; não é necessário fechar o VS Code.

## Validar o laboratório histórico, se quiser estudá-lo

```powershell
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True'
.\tools\Testar-LaboratorioSqlServer.ps1
```

Este roteiro é separado do assistente e é opcional.

# Evidências de validação — 016

**Data**: 23/10/2026  
**Ambiente**: Windows, .NET SDK 10.0.401, Docker Desktop e contêiner local `winnie-postgres`.

## Roteiro principal do assistente

Comando executado:

```powershell
.\tools\Testar-AssistenteLocal.ps1
```

Resultado aprovado:

| Grupo | Resultado |
|---|---:|
| `Finance.Domain.Tests` | 110 aprovados |
| `Finance.Mobile.Core.Tests` | 39 aprovados |
| `Finance.Api.Tests` no namespace `Assistente` | 56 aprovados |

O roteiro usou bancos `finance_tests_<guid>` descartáveis. O banco pessoal não foi usado nem exibido na saída.

## Compilação

```powershell
dotnet build Finance.Backend.slnf --no-restore --artifacts-path .local/backend-validation --verbosity minimal
```

Resultado: compilação concluída com 0 avisos e 0 erros.

## Perfil opcional do laboratório SQL Server

Com `FINANCE_TEST_SQLSERVER` ausente, `tools/Testar-LaboratorioSqlServer.ps1` encerrou antes de compilar e informou uma única ação: configurar conexão administrativa para o catálogo `master`. O perfil não foi executado porque o laboratório é opcional para o assistente.

## Limitações conhecidas

- A validação não substitui o teste visual no Android nem uma sincronização real com dados pessoais.
- A publicação externa continua fora do escopo; API e Android permanecem no uso local pela rede Wi-Fi.

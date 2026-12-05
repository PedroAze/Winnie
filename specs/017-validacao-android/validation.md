# Evidências — 017

- `dotnet test tests/Finance.Mobile.Core.Tests/Finance.Mobile.Core.Tests.csproj --artifacts-path .local/android-validation`: 42 aprovados.
- `dotnet restore` e `dotnet build src/Finance.Android/Finance.Android.csproj` com os mesmos artefatos: concluídos sem erro.
- A validação visual no aparelho segue o roteiro em `docs/validacao-android.md` e requer execução manual por Pedro, pois depende da rede do celular.

# Quickstart: app novo (MAUI Blazor Hybrid)

## Uma vez por máquina

```powershell
dotnet workload install maui-android
```

Instala o MAUI para Android. Em 13/12/2026 isso também atualizou o workload `android` (36.1.69 → 36.1.135); o `Finance.Android` continuou compilando sem avisos.

## Testes das telas (sem aparelho)

```powershell
dotnet test tests/Finance.App.Ui.Tests
```

Os componentes ficam em `src/Finance.App.Ui` e não precisam do workload: é o mesmo comando que o CI roda.

## Instalar no celular

Com o celular conectado e autorizado no `adb`:

```powershell
dotnet build src/Finance.App/Finance.App.csproj -c Debug --artifacts-path .local/app-check
adb -s <serial> install --no-streaming -r .local/app-check/bin/Finance.App/debug/br.com.finance.winnie-Signed.apk
adb -s <serial> shell monkey -p br.com.finance.winnie -c android.intent.category.LAUNCHER 1
```

O app novo (`br.com.finance.winnie`, ícone verde com "W") fica ao lado do antigo (`br.com.finance.assistente`); instalar um não mexe no outro.

## API local

Igual ao app antigo: PostgreSQL (`tools/postgres/Iniciar-PostgreSql.ps1`), API com `dotnet run --project src/Finance.Api --launch-profile Assistente` e a ponte `adb reverse tcp:5081 tcp:5081`. Em Debug, o build inclui o certificado de `.local/https_local.cer` quando ele existe.

## Problemas conhecidos

- **"Renaming temporary file failed: Permission denied"** no build do Android: arquivo travado no Windows (antivírus ou outro build ao mesmo tempo). Rodar o build de novo, sozinho.
- **`SecurityException ... user 150`** ao abrir pelo `monkey`: o Samsung tenta abrir também na Pasta Segura; o app abre normalmente no usuário principal.

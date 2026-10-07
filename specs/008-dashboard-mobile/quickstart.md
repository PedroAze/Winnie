# Quickstart: Dashboard Financeiro Mobile

## Pré-requisitos

- .NET SDK compatível com o repositório.
- Android SDK com API mínima 26.
- Platform-Tools instalado e `adb` no `PATH`.
- API local executando em `https://localhost:5081`.
- Uma sessão de pessoa e, para o cenário completo, pelo menos uma conexão Open Finance
  com contas sincronizadas.

## Compilar

```powershell
dotnet build .\src\Finance.Android\Finance.Android.csproj `
  -c Debug -f net10.0-android /p:UseSharedCompilation=false
```

## Instalar e abrir

```powershell
adb devices
adb install -r .\src\Finance.Android\bin\Debug\net10.0-android\br.com.finance.assistente-Signed.apk
```

Abra o aplicativo, autentique-se e confirme que a primeira tela é o dashboard.

## Cenários manuais

1. **Overview com dados**: confirme patrimônio disponível, visão rápida, contas, cartões,
   pendências, última atualização e indicação de que os valores são importados.
2. **Navegação**: use as ações rápidas e a navegação inferior para acessar conectar banco,
   atualizar dados, contas, pendências e perfil; abra os três riscos para configurações e sair.
3. **Atualização**: execute atualizar dados; valide estado de carregamento e resultado.
4. **Falha parcial**: interrompa a API ou uma fonte; confirme que dados anteriores continuam
   visíveis e que o cartão informa indisponibilidade.
5. **Privacidade**: em Preferências, ative ocultar valores, volte ao overview e confirme que
   saldos aparecem como marcadores. Saia e valide que nenhum valor fica visível na tela de autenticação.
6. **Sem dados**: use uma pessoa sem conexões; confirme uma mensagem orientando conectar banco,
   sem exibir saldo zero como se fosse oficial.

## Contratos reutilizados

Os dados atuais de Open Finance estão documentados em
[contracts/open-finance.md](contracts/open-finance.md). O modelo visual está em
[data-model.md](data-model.md).

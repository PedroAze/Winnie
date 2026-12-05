# Plano técnico

**Funcionalidade**: 017-validacao-android  
**Especificação**: [spec.md](spec.md)

## Resumo

Centralizar mensagens de falha do cliente móvel, melhorar o estado textual do dashboard e documentar uma validação manual no aparelho. A API e o modelo de dados não mudam.

## Contexto técnico

- C# 12, SDK 10.0.401; núcleo móvel `net8.0` e Android `net10.0-android`.
- xUnit cobre a conversão de falhas para mensagens.
- Android consome a API local já autenticada.
- Nenhuma dependência nova, endpoint, migration ou dado pessoal será introduzido.

## Constituição

A mudança fica na apresentação, preserva domínio independente e usa a menor abstração: uma função pura no núcleo móvel, testável sem Android. Não há cálculos monetários novos.

## Estrutura

```text
src/Finance.Mobile.Core/Apresentacao/MensagemDeFalha.cs
tests/Finance.Mobile.Core.Tests/MensagemDeFalhaTests.cs
src/Finance.Android/Telas/TelaBase.cs
src/Finance.Android/Telas/DashboardActivity.cs
docs/validacao-android.md
```

## Decisões

- `401 Unauthorized` vira orientação de sessão expirada; demais erros HTTP preservam sua mensagem segura já existente.
- Erros de transporte e timeout viram orientação única de rede/API local.
- O dashboard mostra o carregamento antes da requisição e preserva o último snapshot em falhas.

# Validação rápida: Histórico financeiro filtrável

## Pré-requisitos

- SDK definido em `global.json`.
- SQL Server local e configuração de assistente já utilizada pelo projeto.
- Pessoa autenticada com pelo menos uma instituição conectada e movimentações previamente importadas.
- Para o Android local: aparelho conectado, `adb reverse tcp:5081 tcp:5081` e certificado de desenvolvimento já instalado conforme a documentação existente.

## Compilar e testar

Na raiz do repositório:

```powershell
dotnet test tests/Finance.Api.Tests/Finance.Api.Tests.csproj
dotnet build src/Finance.Api/Finance.Api.csproj
dotnet build src/Finance.Android/Finance.Android.csproj
```

## Cenários de validação da API

1. Autentique-se na aplicação e abra `GET /api/assistente/open-finance/historico/transacoes` sem parâmetros. Confirme página 1, 25 itens no máximo, período padrão de 30 dias e metadados de paginação.
2. Peça a página seguinte. Confirme que nenhum identificador de transação se repete em relação à página anterior.
3. Informe um período conhecido, uma busca presente e `sentido=saida`. Confirme que cada resultado obedece aos três critérios.
4. Informe uma data inicial posterior à final e confirme o problema `dados_invalidos` sem mudança nos dados.
5. Tente usar o identificador de produto de outra pessoa em uma massa de teste e confirme ausência de dados ou resposta de não encontrado, sem vazamento.
6. Consulte um período sem transações e confirme resposta bem-sucedida, total zero e coleção vazia.

Veja o formato completo em [contracts/historico-transacoes.md](contracts/historico-transacoes.md) e as regras em [data-model.md](data-model.md).

## Cenário no Android

1. Inicie a API no modo Assistente e abra o aplicativo autenticado.
2. No dashboard, abra **Movimentações**.
3. Confirme que a tela informa o período e o total, mostra até 25 lançamentos e permite ir à próxima página quando houver mais resultados.
4. Aplique busca, período e sentido; confirme a indicação dos filtros ativos e o resultado correspondente.
5. Limpe filtros; confirme retorno à primeira página e ao período padrão.
6. Desligue temporariamente a API ou simule indisponibilidade e confirme mensagem compreensível, sem apresentar saldo ou lista vazia como se fossem dados válidos.

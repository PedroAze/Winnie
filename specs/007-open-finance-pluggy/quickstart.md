# Quickstart de validação: Open Finance pelo Meu Pluggy

## Pré-requisitos

- .NET SDK de `global.json` e SQL Server pessoal configurado.
- `ModoAplicacao=Assistente`.
- `Pluggy:ClientId` e `Pluggy:ClientSecret` em User Secrets.
- Aplicação Pluggy autorizada para o conector MeuPluggy.
- Uma conexão autorizada; para o cenário completo, Nubank, Itaú e Bradesco.
- O backend usa `X-API-KEY` nas chamadas à Pluggy; o Postman usa `Authorization: Bearer`
  somente com o `accessToken` do Winnie.

Para aplicar a tabela de conexões no banco pessoal, configure temporariamente
`ConnectionStrings__Assistente` apontando para o catálogo pessoal e execute:

```powershell
dotnet ef database update --context AssistenteDbContext `
  --project .\src\Finance.Infrastructure `
  --startup-project .\src\Finance.Api
```

## Validação automatizada

```powershell
dotnet build .\src\Finance.Api\Finance.Api.csproj
dotnet test .\tests\Finance.Api.Tests\Finance.Api.Tests.csproj --filter FullyQualifiedName~Pluggy
```

Os testes de contrato devem usar respostas fictícias para autenticação, itens, contas e
transações. Nenhum dado bancário real pode aparecer nos fixtures.

## Validação manual

1. Inicie o perfil `Finance Assistente (Android - HTTPS 5081)`.
2. Entre com uma pessoa cadastrada.
3. Consulte `GET /api/assistente/open-finance/conexoes`.
4. Confirme isolamento, origem, estado e ausência de segredos.
5. Confirme `total: 0` para uma pessoa sem conexões.
6. Simule falha/expiração e confirme `503` sem apagar dados anteriores.
7. Solicite sincronização e verifique conta, transação externa, estado e origem.
8. Repita a sincronização e confirme ausência de duplicidade.
9. Edite categoria/descrição e confirme preservação após atualização.
10. Use fixtures de pendente, estorno, transferência e compra/pagamento de fatura; relações
ambíguas devem exigir revisão.

## Vínculos antigos e correção de 10/10/2026

Novos itens criados pelo Connect Token do Winnie carregam `clientUserId`. Itens antigos sem esse campo precisam de vínculo administrativo por item. Identifique o ID do seu perfil em `GET /api/assistente/perfil` autenticado e confira o item no seu ambiente Pluggy. Não use ID de outro usuário nem vincule automaticamente todos os itens disponíveis.

```powershell
# Substitua os dois exemplos após conferir o dono. Não publique esses dados no Git.
dotnet user-secrets set "Pluggy:ProprietariosLegados:ID-DO-ITEM" "GUID-DO-PERFIL" --project .\src\Finance.Api
```

O mapa só funciona para item sem clientUserId; nunca substitui um dono diferente no provedor. Reinicie a API depois de configurar. Nenhum dado bancário é apagado por ficar sem vínculo autorizado.

Os testes Pluggy agora incluem integração com SQL temporário:

```powershell
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet test .\tests\Finance.Api.Tests\Finance.Api.Tests.csproj --filter FullyQualifiedName~Pluggy
```

[Resultados da revisão](validation.md). [Guia para estudar a aplicação](../../docs/entenda-o-winnie.md).

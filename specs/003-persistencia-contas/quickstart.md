# Executar e testar o Finance API com SQL Server

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Status**: implementação validada em 2026-10-01. Evidências em [validation.md](validation.md).
A API salva contas no SQL Server; fechar o navegador ou reiniciar a API não apaga os dados.

## O que está pronto neste computador

- SQL Server Express existente: servidor `.\SQLEXPRESS`.
- Banco manual: `FinanceEstudos`; tabela `dbo.Contas`.
- Conexão por autenticação do Windows, salva em user-secrets de Finance.Api, fora do Git.
- SDK10.0.401 para compilar; projetos destinados a net8.0, C#12. São configurações diferentes.
- Uma solução: Finance.sln, incluindo Domain, Infrastructure, Api e os dois projetos de testes.
- Entity Framework Core8.0.31 e ferramenta dotnet-ef local na mesma versão.

## Abrir e usar pela tela

1. Se houver uma API antiga no terminal ou em depuração, pare-a com Ctrl+C ou o botão de parar depuração. Fechar o navegador não encerra o servidor.
2. No VS Code, abra src/Finance.Api/Program.cs, inicie a depuração C# do projeto Finance.Api pelo perfil Finance.Api (Development). A conexão de user-secrets será carregada.
3. Abra http://localhost:5080. O aviso deve informar que as contas permanecem após reiniciar.
4. Digite o titular e clique **Criar conta**. Copie o identificador que aparece.
5. Informe `100.00` e clique **Depositar**. Depois informe `40.00` e clique **Sacar**. Saldo esperado: `60.00`.
6. Pare e inicie a API novamente. Cole o mesmo ID e clique **Consultar conta**: o saldo continua `60.00`.

Se aparecer “address already in use”, outra execução já usa a porta5080. Pare essa execução antes de iniciar novamente. A versão antiga em memória não ganha persistência sem ser reiniciada com o código novo; suas contas temporárias não são importadas.

A página é uma interface de experimentação da API. Não há login, extrato ou aplicativo Android nesta etapa. As quatro rotas e os erros estão no [contrato de persistência](contracts/persistencia.md).

## Preparar em outro computador

Instale o SDK especificado em global.json, o runtime .NET8 e um SQL Server acessível. No terminal PowerShell, na raiz do repositório:

```powershell
dotnet tool restore
dotnet restore Finance.sln
dotnet build Finance.sln -c Release
dotnet user-secrets set "ConnectionStrings:Finance" "Server=.\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True;Encrypt=True;TrustServerCertificate=True" --project src/Finance.Api
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/Finance.Infrastructure --startup-project src/Finance.Api --configuration Release
dotnet run --project src/Finance.Api -c Release --no-build --launch-profile Finance.Api
```

Ajuste o servidor conforme sua instalação. Não sobrescreva uma conexão já válida sem conferir seu destino. O exemplo não contém senha; usa seu usuário do Windows. TrustServerCertificate=True é específico ao certificado local de desenvolvimento, não uma decisão para futura hospedagem.

A migration versionada cria o banco/tabela quando o usuário possui permissão. Não crie tabelas manualmente. Reaplicar `database update` não apaga nem duplica as contas. A API não executa migrations durante o startup. Execute um migrador de cada vez.

Para evoluir o esquema futuramente, gerar uma migration cria arquivos; aplicar `database update` altera o banco. Não usar `database drop` ou `database update 0` para reiniciar o aplicativo.

## Ver as tabelas no SQL Server Management Studio

SSMS é opcional. Na conexão, informe servidor `.\SQLEXPRESS` e autenticação do Windows. No explorador, atualize **Databases → FinanceEstudos → Tables → dbo.Contas**.

Use **Select Top 1000 Rows** para consultar os registros. O saldo é armazenado como parte inteira e centavos para preservar toda a capacidade da Conta. Exemplo: inteiro60 e centavos25 representam60,25. A API apresenta um único saldo.

Use a página para movimentar dinheiro de demonstração, não edição direta da tabela. Dados inválidos gravados externamente são recusados pela API.

## Testes automatizados

Somente domínio, sem precisar do SQL Server:

```powershell
dotnet test tests/Finance.Domain.Tests -c Release
```

Suite completa, incluindo SQL real:

```powershell
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet test Finance.sln -c Release --logger trx --results-directory TestResults
```

O usuário de teste precisa criar e excluir suas bases. A fixture cria um banco `FinanceTests_<GUID>` por cenário, aplica migrations e remove somente o banco que ela criou. Nunca aponte essa variável para FinanceEstudos. A conexão manual e a conexão dos testes são separadas; os testes falham claramente se faltar SQL/configuração.

No VS Code com C# Dev Kit, os testes aparecem no painel Testing. Os testes de domínio podem ser executados ali diretamente. Para a integração, o processo do VS Code precisa ter herdado FINANCE_TEST_SQLSERVER; executar pelo terminal acima é a forma documentada de garantir a configuração.

Resultado validado: **71 testes de domínio +170 testes da API =241**, sem falhas ou testes ignorados. Inclui N01–N13, restauração inválida, falhas antes/depois do commit, concorrência real entre hosts e reaplicação de migrations.

## Validações operacionais

A página foi validada em navegador Edge, incluindo reinício real da API e saldo60 preservado. A aplicação foi executada na porta5091 durante a validação para não interromper a execução antiga na5080.

Para abrir duas instâncias sobre o mesmo banco em terminais separados, mantenha ASPNETCORE_ENVIRONMENT=Development em ambos e use `--no-launch-profile --urls http://localhost:5081` no primeiro e porta5082 no segundo, junto de `dotnet run --project src/Finance.Api -c Release --no-build`.

Reinício do mecanismo SQL foi comprovado numa instância LocalDB17 exclusiva de validação, com os mesmos dados reabertos e saldo60.25 preservado. A instância temporária foi removida; o serviço SQLEXPRESS compartilhado não foi interrompido. LocalDB não é requisito para executar a API ou a suite regular.

Em falha de resposta, consulte antes de reenviar: a gravação pode já ter ocorrido. A página não repete movimentos automaticamente. Não parar a instância compartilhada para simular indisponibilidade; os testes usam destino separado.

## Saldo após uma rejeição

Ao rejeitar um saque por saldo insuficiente, a página agora consulta a mesma conta automaticamente e mostra o saldo junto da mensagem de erro. O saque não é repetido. Se a consulta falhar, use Consultar conta; erros operacionais não confirmam se houve gravação. Atualize a página para carregar o JavaScript novo.

Regressão visual isolada (Python, Playwright e Edge): python tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py. Esse script simula respostas para testar a interface, não substitui testes da persistência.

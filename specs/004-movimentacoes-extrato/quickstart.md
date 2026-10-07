# Como experimentar o extrato

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

Funcionalidade implementada em C#12/net8.0, usando SDK10.0.401. SQL Server Express e user-secrets da etapa003 são mantidos.

## Abrir a página

Depois da migração, inicie a API **uma única vez** pelo F5 do VS Code ou pelo terminal:

```powershell
dotnet run --project src/Finance.Api --launch-profile Finance.Api
```

Abra http://localhost:5080. Se a porta estiver ocupada, pare a execução anterior (Shift+F5 na depuração ou Ctrl+C no terminal) antes de iniciar outra. Pare a API antes de recompilar se houver DLL bloqueada.

1. Crie uma conta de teste.
2. Deposite100 e saque40.
3. Clique **Consultar/Atualizar extrato**: aparecem saque40/saldo60 e depósito100/saldo100.
4. Tente sacar100: a mensagem de erro permanece e o saldo é recuperado. Nenhum movimento é acrescentado.
5. Atualize o extrato para conferir. Depois de movimentar, a seção é invalidada até nova consulta.
6. Use **Próxima página** quando houver mais de20 registros. Atualizar inicia uma posição nova.
7. Reinicie a API e consulte o mesmo identificador: os registros permanecem.

Contas anteriores à adoção mostram **Histórico parcial**: seu saldo foi preservado como referência, sem depósito fictício. Não use contas existentes para testes que mudem saldo se quiser conservar seus dados.

O **saldo da conta** vem da última operação/consulta. O **saldo da posição** fica congelado durante a navegação do extrato. O **saldo de referência** é o ponto inicial do acompanhamento e não muda com novos movimentos. Datas são exibidas em UTC.

## Consultar por HTTP

```powershell
$contaId = 'SUBSTITUA-PELO-ID-DA-CONTA'
$extrato = Invoke-RestMethod "http://localhost:5080/api/contas/$contaId/extrato"
$extrato
$extrato.movimentos
if ($extrato.proximaPagina) {
    Invoke-RestMethod ("http://localhost:5080" + $extrato.proximaPagina)
}
```

Não monte cursores manualmente: siga proximaPagina. Valores monetários são strings com duas casas para manter todos os dígitos. Contrato completo em [contracts/extrato.md](contracts/extrato.md).

Se uma resposta de depósito/saque for perdida, a operação pode ter sido confirmada. Consulte saldo/extrato antes de decidir repetir; não há reenvio automático ou deduplicação entre pedidos intencionais.

## Atualizar um ambiente ainda na003

Primeiro execute os testes abaixo. Pare **todas** as execuções antigas da Finance.Api que usam o banco, inclusive F5/terminais e máquinas remotas, se existirem. Não pare o SQL Server. Fechar o navegador não para a API.

```powershell
dotnet tool restore
dotnet restore Finance.sln
dotnet build Finance.sln -c Release
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/Finance.Infrastructure --startup-project src/Finance.Api --configuration Release --no-build
```

A migration AdicionarMovimentacoesEReferencia copia os componentes monetários atuais, estabelece uma data UTC comum e cria o histórico vazio. Só inicie a versão nova após concluir a atualização. Reaplicar database update preserva referências e movimentos. A API não migra no startup. Não volte a executar binário003 nem use Down para desfazer o acompanhamento; corrija para frente.

Reutilize a conexão em user-secrets; veja o [guia003](../003-persistencia-contas/quickstart.md). Não grave credenciais no repositório.

## Testes reproduzíveis

```powershell
dotnet test tests/Finance.Domain.Tests -c Release
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet test Finance.sln -c Release --logger trx --results-directory TestResults
python tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py
python tests/Finance.Api.Tests/Browser/extrato.py
.\tests\Finance.Api.Tests\Browser\extrato-real.ps1
```

Os testes xUnit criam e removem somente bases FinanceTests_ próprias. O domínio funciona sem SQL. Scripts visuais exigem Python/Playwright/Edge disponíveis como na003. O script extrato-real.ps1 exige sqlcmd e SQL Express local: cria sua própria base, aplica a migration, inicia uma API em porta livre, executa a jornada visual e encerra/limpa apenas os recursos criados. Compile Release antes dele.

Os cenários cobrem falhas após UPDATE, no INSERT, antes/depois do commit, rollback falho, dois hosts concorrentes, N01–N13, migração de saldos0/60/máximo e consulta de25 movimentos: são20 registros na primeira página e5 na segunda. Um26º registro não desloca a posição já iniciada.

No SSMS, dbo.Contas contém referência e última sequência; dbo.Movimentacoes contém os registros. Use as rotas da API para movimentar; consultas de leitura no SSMS são opcionais.

Resultados e rastreabilidade em [validation.md](validation.md).

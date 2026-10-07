# Guia de validação — Listagem e seleção de contas

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Status**: implementado e validado em03/10/2026.316 testes aprovados; resultados em [validation.md](validation.md).

## Preparar e executar

Manter SDK10.0.401, destino net8.0 e conexão local em user-secrets. Ambiente deve estar atualizado até004. Esta funcionalidade não prevê migration.

```powershell
dotnet restore Finance.sln
dotnet build Finance.sln -c Release
dotnet run --project src/Finance.Api -c Release --no-build --launch-profile Finance.Api
```

Para testar visualmente, inicie pelo F5, abra a página e use **Contas → Buscar → Abrir**. Saldo e extrato serão consultados automaticamente. Não precisa copiar o código da conta. Use uma execução por vez. Abra http://localhost:5080. Pare a execução anterior antes de recompilar se houver DLL bloqueada.

## Jornada visual

1. Abrir a página: seção Contas carrega sem pedir identificador.
2. Buscar titular e clicar Abrir: saldo e extrato carregam para aquela conta.
3. Usar contas homônimas: conferir identificação expandível e selecionar cada uma.
4. Buscar JOAO para encontrar João; pesquisar parte do nome e limpar o filtro.
5. Com25 contas de teste, conferir20+5 sem duplicações quando não há novos cadastros.
6. Abrir outra conta durante leitura lenta: a resposta antiga nunca volta à tela.
7. Criar conta de teste, depositar100, sacar40 e conferir saldo60/dois movimentos; nenhum identificador precisa ser copiado.
8. Testar filtro que exclui a conta recém-criada: ela continua selecionada, sem ser inserida indevidamente nos resultados.

Criar/movimentar somente contas destinadas ao teste. Nos dados manuais existentes, validar lista/abertura com leituras.

## Consulta HTTP

```powershell
$lista = Invoke-RestMethod 'http://localhost:5080/api/contas?busca=ana&pagina=1'
$lista.contas
if ($lista.proximaPagina) {
    Invoke-RestMethod ('http://localhost:5080' + $lista.proximaPagina)
}
```

A busca é literal e ignora caixa/acentos. O termo aceita até4000 unidades UTF-16 após remover espaços nas pontas; excesso ou caractere nulo gera400. O transporte pode rejeitar uma URL muito grande antes da aplicação. Saldos são strings exatas. Navegar não congela a lista: novos cadastros podem deslocar páginas; Atualizar reinicia. Contrato completo em [contracts/listagem.md](contracts/listagem.md).

## Testes

```powershell
dotnet test tests/Finance.Domain.Tests -c Release
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet test Finance.sln -c Release --logger trx --results-directory TestResults
python tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py
python tests/Finance.Api.Tests/Browser/extrato.py
python tests/Finance.Api.Tests/Browser/listagem.py
.\tests\Finance.Api.Tests\Browser\listagem-real.ps1
```

Requisitos visuais: Python/Playwright/Edge; os scripts reconhecem a instalação local em TestResults/browser-tools. A jornada real também usa sqlcmd e base descartável própria. Os mocks já incluem lista automática e seleção confirmada, preservando a recuperação após rejeição.

Validar12 aceites/10 casos-limite/14 FR/7 SC; incluir queries inválidas, percentuais e colchetes literais, homônimos, capacidade monetária máxima, corrupção500 e indisponibilidade503. Comparar dados antes/depois das consultas para provar ausência de escrita. Limites de termo devem ser testados no leitor/SQL sem depender de URL gigante aceita pelo servidor.

Os resultados executados e a matriz dos critérios estão em [validation.md](validation.md). A validação no banco manual existente foi somente leitura; as jornadas com movimentos usaram bancos descartáveis.

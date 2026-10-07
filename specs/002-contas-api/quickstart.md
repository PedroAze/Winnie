> **Etapa atual:** a funcionalidade 003 adicionou persistência em SQL Server. Consulte o [guia/contrato atualizado](../003-persistencia-contas/quickstart.md). As referências abaixo à memória e à perda de dados após reinício descrevem a etapa histórica anterior.

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

# Como executar e experimentar a API de contas

**Status**: Implementada e validada em 2026-10-01.
Agora existe uma página com campos e botões para criar contas, consultar, depositar e sacar.
Abra **http://localhost:5080/** depois de iniciar o projeto Finance.Api.

## Pelo VS Code, sem comandos de terminal

1. Abra a pasta G:/Projetos/Winnie e aguarde o carregamento de Finance.sln.
2. Abra [Program.cs](../../src/Finance.Api/Program.cs).
3. Use **Executar → Iniciar Depuração** (F5).
4. Se aparecer uma seleção, escolha C# e o projeto **Finance.Api**; use o perfil
   **Finance.Api** de launchSettings.json.
5. O navegador deve abrir a página. Se não abrir, acesse http://localhost:5080/.
6. Para encerrar a execução, clique no botão quadrado de parar a depuração.

Com C# Dev Kit, também é possível clicar com o botão direito em Finance.Api no
Solution Explorer e usar o menu de depuração.
Esses caminhos seguem a [documentação oficial do VS Code](https://code.visualstudio.com/docs/csharp/debugging).
C# Dev Kit foi encontrado no ambiente; a extensão C# (ms-dotnettools.csharp) não apareceu
na listagem consultada. Se o VS Code não oferecer depuração C#, abra Extensões
(Ctrl+Shift+X), localize **C# da Microsoft** e instale/habilite a dependência.

Limite da validação: o perfil foi executado e o navegador foi testado de verdade,
mas os cliques na interface do VS Code não foram automatizados. Não foram alteradas
as extensões da sua IDE.

## Pelo Visual Studio

1. Abra Finance.sln.
2. Clique com o botão direito em Finance.Api e escolha definir como projeto de inicialização.
3. Selecione o perfil Finance.Api e clique no botão de iniciar/F5.
4. Acesse http://localhost:5080/ se o navegador não abrir.

Esse é um caminho alternativo; a interface do Visual Studio não foi exercitada neste ambiente.

## Seu primeiro teste na página

1. Em **Titular**, digite seu nome e clique em **Criar conta**.
2. O identificador será preenchido automaticamente e o saldo será **0.00**.
3. Em **Valor em reais**, digite **100.00** e clique em **Depositar**.
4. Troque o valor para **40.00** e clique em **Sacar**.
5. Clique em **Consultar conta**. O saldo será **60.00**.
6. Tente sacar **100.00**. A resposta será **HTTP 409 / saldo_insuficiente**.
7. Consulte novamente: o saldo continua **60.00**.
8. Tente depositar **10.005**. A API rejeita frações de centavo com **HTTP 400**.

Use **ponto**, sem separador de milhar. O painel mostra a resposta real da API.
Você pode copiar o identificador para consultar outra conta criada na mesma execução.

**Os dados ficam somente na memória. Parar/reiniciar o serviço apaga todas as contas.**
Consultar um identificador da execução anterior retorna HTTP 404. Não existe banco
de dados, autenticação ou aplicativo Android nesta entrega.

## Entendendo as respostas

| Status | Significado |
| --- | --- |
| 201 | Conta criada |
| 200 | Consulta ou movimentação concluída |
| 400 | Entrada inválida, incluindo frações de centavo |
| 404 | Conta não encontrada |
| 409 | Saldo insuficiente |
| 422 | Resultado excede capacidade ou precisão monetária |
| 415 | Conteúdo enviado não é JSON compatível |
| 500 | Falha interna inesperada |

O motivo está no campo codigo. Uma falha de conexão não garante que a operação deixou
de acontecer: consulte a conta antes de repetir. A página não repete operações sozinha.

## Testes automatizados e compilação

Pré-requisitos: SDK **10.0.401** selecionado por global.json; framework dos projetos
**net8.0**, C# 12; runtimes .NET e ASP.NET Core 8 disponíveis.
O SDK compila o projeto, enquanto o framework define onde ele roda.

Na IDE, abra o painel de testes e execute todos. No terminal, a alternativa é:

```powershell
Set-Location G:/Projetos/Winnie
dotnet restore Finance.sln
dotnet build Finance.sln --configuration Release --no-restore
dotnet test Finance.sln --configuration Release --no-build --logger "trx;LogFilePrefix=contas-api-final" --results-directory TestResults
dotnet run --project src/Finance.Api/Finance.Api.csproj --launch-profile Finance.Api
```

O prefixo TRX evita que os resultados dos dois projetos de testes sobrescrevam um ao outro.
Para testar durante o desenvolvimento, basta dotnet test Finance.sln.
A compilação e os testes não precisam de um servidor já iniciado.
Apenas o comando de execução inicia a página. Se localhost:5080 estiver ocupado,
encerre sua execução anterior antes de iniciar outra.

## Organização

| Projeto | Responsabilidade |
| --- | --- |
| Finance.Domain | Regras e invariantes da Conta |
| Finance.Api | HTTP, identificação, memória e página |
| Finance.Domain.Tests | Testes unitários do domínio |
| Finance.Api.Tests | Testes de integração HTTP |

Os valores viajam como strings JSON (por exemplo, "100.00"), preservando os dígitos
no navegador. Dentro da Conta, dinheiro continua sendo decimal.
Rotas detalhadas em [contracts/http.md](./contracts/http.md).

## Evidências de validação — 2026-10-01

- SDK 10.0.401; .NET/ASP.NET Core 8.0.31.
- Restore e compilação Release concluídos; zero avisos e zero erros.
- **190 testes aprovados: 60 de domínio e 130 de integração. Zero falhas e zero ignorados.**
- TRX finais locais: TestResults/contas-api-final_net8.0_20261001172433.trx (domínio)
  e TestResults/contas-api-final_net8.0_20261001172434.trx (API).
- Quatro projetos na única solução Finance.sln; o domínio continua sem referência à API.
- Testes HTTP incluem criação, consulta, depósitos, saques, entradas inválidas, erros,
  isolamento de hosts, sobreposição de movimentos e N01–N13.
- Jornada real no Edge 154.0.4258.48, automatizada com Playwright em modo headless:
  saldo final 60.00, erros 400/409, máximo decimal, teclado, layout estreito,
  botões desabilitados durante requisição, falha de rede sem retentativa e reinício real.
- Resultados visuais: TestResults/browser-results.json.
  Capturas: TestResults/api-page-final.png, api-page-max.png, api-page-mobile.png
  e api-page-restart.png.
- Scripts de verificação: TestResults/browser-us1.py, browser-final.py e browser-restart.py.
  Playwright instalado somente em TestResults/browser-tools para essa validação;
  não é dependência de produção nem pré-requisito para abrir a página.
- TestResults é ignorado pelo Git. Cobertura declarada é de comportamento, sem medição
  de percentual de linhas.
- Servidores usados na validação foram encerrados; inicie a API para experimentar.

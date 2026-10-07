# Plano de implementação: Listagem e seleção de contas

**Funcionalidade**:005-listagem-selecao-contas | **Data**:2026-10-02 | **Spec**:[spec.md](spec.md).
**Branch real**: master, mantida. O identificador devolvido pelo script Spec-Kit é o da funcionalidade, não uma branch criada.
**Status**: implementação concluída;316 testes e jornadas visuais aprovados; ver validation.md.

## Resumo

Adicionar GET de listagem paginada à API existente e seção Contas à página. Abrir uma linha seleciona sua identidade completa e consulta saldo/extrato, sem digitação. Separar estado de busca, seleção e escrita para impedir respostas antigas de sobrescrever a escolha atual.

## Contexto técnico

- C#12, nullable/implicit usings; destino net8.0; SDK10.0.401 separado do framework.
- ASP.NET Core e EF Core.SqlServer/Design8.0.31 existentes, pacotes centralizados em Directory.Packages.props.
- Finance.sln e cinco projetos existentes; sem pacote, projeto ou abstração genérica adicional.
- SQL Server Express existente; ler dbo.Contas sem modificar esquema, collation do banco ou migration004.
- Titular permanece nvarchar(max), sem redução do tamanho aceito. Valores monetários conservam decomposição exata e respostas string F2/BRL.
- Interface HTML/CSS/JavaScript existente, com módulos próprios apenas para organizar responsabilidades.
- Testes xUnit, WebApplicationFactory, SQL real em bases FinanceTests_ próprias, Python/Playwright/Edge.
- Plataforma de estudo local; sem autenticação, Mobile ou hospedagem.
- Materializar no máximo21 linhas por página e retornar20. Não há SLA de latência nem promessa de busca indexada: substring/ordenação podem varrer dados; offset custa mais nas páginas avançadas. Escala atual é de estudo, sem garantia para volume irrestrito.

## Verificação constitucional

| Princípio | Gate antes da pesquisa | Gate após desenho |
| --- | --- | --- |
| I — domínio independente | Preservar Domain sem infraestrutura | Aprovado: consulta em Infrastructure; nenhuma referência nova no domínio |
| II — encapsulamento | Não abrir setters de Conta | Aprovado: resultados de leitura usam contratos, sem mutações |
| III — invariantes | Listar/abrir não movimenta | Aprovado: consultas sem rastreamento; validação de estado persistido reaproveitada |
| IV — decimal | Manter exatidão e BRL | Aprovado: mapper atual e ContaResponse; sem Number/parseFloat para dinheiro |
| V — simplicidade | Justificar peças novas | Aprovado: um serviço de consulta, leitor/DTO/rota e organização de estado da página; sem cursor assinado ou nova tabela |
| VI — testes por comportamento | Cobrir jornadas e regressões | Aprovado: SQL real, HTTP e navegador; testes de domínio existentes seguem sem SQL |

Gates de desenho aprovados; não equivalem a execução de testes. Nenhuma violação constitucional.

## Estrutura do projeto

Documentos em specs/005-listagem-selecao-contas: spec.md, plan.md, research.md, data-model.md, contracts/listagem.md e quickstart.md. tasks.md foi gerado por speckit-tasks; execução concluída; evidências em validation.md.

Arquivos da implementação:

- src/Finance.Infrastructure/Contracts/ConsultaContas.cs: busca/página/verificação opcional.
- src/Finance.Infrastructure/Contracts/PaginaContasArmazenada.cs: até20 ContaArmazenada, indicador de continuação e verificação opcional.
- src/Finance.Infrastructure/Services/ListagemContasSqlServer.cs: filtro, ordenação, página e correspondência de conta selecionada.
- src/Finance.Api/Serialization/LeitorListagemContas.cs: validação contratual.
- src/Finance.Api/Contracts/ListagemContasResponse.cs: envelope com ContaResponse reutilizada.
- src/Finance.Api/Endpoints/ListagemContasEndpoints.cs e Program.cs: GET /api/contas e DI.
- src/Finance.Api/wwwroot/index.html e styles.css: seção Contas e estados visuais.
- src/Finance.Api/wwwroot/listagem.js: listagem, busca, navegação e rótulos de identidade.
- src/Finance.Api/wwwroot/app.js: orquestração da seleção, escrita e integração com extrato existente; carregar como módulo e importar listagem.js.
- tests/Finance.Api.Tests/ListagemHttpTests.cs, ListagemBuscaTests.cs, ListagemPaginacaoTests.cs, ListagemEstadoTests.cs.
- tests/Finance.Api.Tests/Browser/listagem.py e listagem-real.ps1; adaptar saldo-apos-rejeicao.py/extrato.py/extrato-real.ps1 preservando suas asserções de negócio.

Não modificar Domain, ContaRegistro, snapshot ou migrations. Reutilizar ContaRegistroMapper.Restaurar, ContaResponse.De e classificação de falhas de ContasSqlServer.Executar.

## Fase 0 — Pesquisa

[research.md](research.md) registra decisões e fontes oficiais, incluindo pesquisa delegada conforme a skill. A especificação permite lista viva e estabilidade somente sem novas inclusões; isso permite paginação por número, distinta da posição congelada do extrato004.

## Fase 1 — Desenho

### Consulta SQL e literalidade

Usar contexto curto por requisição e AsNoTracking. Sem filtro, consultar DbSet normalmente. Com busca, usar FromSqlInterpolated com SELECT de dbo.Contas e CHARINDEX do parâmetro contra Titular sob Latin1_General_100_CI_AI_SC; parâmetro nunca concatenado ao SQL. A collation é constante do código. Compor OrderBy do titular sob a mesma collation, ThenBy(Id), Skip e Take(21) pelo EF antes de materializar.

CHARINDEX evita que porcentagem, sublinhado, colchete e barra sejam interpretados como curingas e evita o limite menor de padrão LIKE escapado. Validar termo Trim com até4000 unidades UTF-16 e sem U+0000; não truncar. Este é limite técnico do filtro, não novo teto do titular. Transporte HTTP ainda pode rejeitar URL grande antes do endpoint; documentar ambos. Termo vazio remove filtro. Caixa/acentos e ordenação seguem explicitamente a collation escolhida; não simular equivalência SQL com toLowerCase ou normalização JavaScript.

Ordenação alfabética conforme collation SQL, com GUID como desempate único. Página1 por padrão, tamanho20 fixo, offset calculado com verificação de capacidade. Página válida além do fim retorna lista vazia. Novos cadastros podem deslocar páginas; Atualizar reinicia, conforme EC-04. Não manter transação ou fotografia entre páginas.

Restaurar/validar cada registro materializado pelo mapper atual, inclusive a21ª linha, antes de criar resposta; corrupção causa500 em vez de lista parcial ou arredondamento. Não somar saldos da lista.

### Confirmação de correspondência após criação

Uma conta que não aparece na primeira página pode corresponder ao filtro e estar em outra página. Não concluir “fora do filtro” pela ausência da linha.

A consulta aceita verificarId opcional: executar AnyAsync com identidade e o mesmo predicado SQL, retornando id/correspondeBusca em metadado separado; não inserir a conta no resultado paginado. Usar após criação confirmada ao atualizar a lista. Isso evita reproduzir a collation no navegador ou acrescentar outra rota. Identificador válido inexistente corresponde=false, sem erro404 da listagem. Se a atualização falhar, manter criação/seleção confirmadas e mostrar erro da lista; não afirmar correspondência nem repetir criação.

### Estado da página

Manter três responsabilidades:

1. Lista: termo aplicado, página, URLs de navegação, geração/AbortController próprios, estado carregando/pronto/vazio/erro.
2. Seleção: id completo, versão monotônica, estado vazia/carregando/pronta/erro, cancelamento de leituras de saldo e extrato.
3. Escrita: criação/movimento pendente e eventual GET de recuperação; nunca cancelada ou repetida pela troca de lista.

Abrir(A) preenche ID, incrementa versão, aborta leituras anteriores e limpa saldo/extrato. Consultar GET da conta; em sucesso ainda vigente, confirmar seleção, mostrar saldo e iniciar primeira consulta do extrato. Se usuário escolher B durante a leitura, B vence, inclusive contra catch/finally de A. Falha do saldo deixa seleção não pronta e depósito/saque bloqueados. Falha apenas do extrato mantém conta pronta. Consulta manual por ID usa o mesmo fluxo; editar ID invalida confirmação anterior.

Permitir Abrir outra linha durante leituras de seleção/extrato; bloquear depósito/saque até confirmar saldo. Durante criação/movimento e recuperação após rejeição, bloquear mudança de seleção, edição de ID e demais escritas. Bloquear ações financeiras também durante leitura pendente do extrato da mesma seleção para não disputar atualização. Buscar/navegar não muda seleção e pode permanecer disponível fora da escrita.

A fotografia atual de buttons é estática e não inclui linhas dinâmicas; substituir por atualização por responsabilidade ou consulta dinâmica. Revisar também o finally global de enviar: somente a versão correspondente pode liberar/alterar estados de leitura. Extrato não deve desabilitar Abrir outra conta. AbortController isolado não basta; verificar versão e ID em sucesso, erro e finally.

Antes de POST, cancelar/inutilizar lista pendente: resposta de listagem iniciada antes da escrita não pode sobrescrever o saldo que acabou de retornar. Em sucesso, atualizar detalhes e linha visível por ID sem converter dinheiro; em rejeição, manter mensagem original e recuperar saldo uma única vez como004, atualizando a linha somente se recuperação for válida. Não limpar o termo nem disparar reenvio. Após criação, selecionar resultado confirmado, consultar extrato vazio e atualizar lista na página1 com filtro vigente e verificarId.

Renderizar textContent, manter nomes completos disponíveis por controle acessível de expansão. Exibir sufixo de8 caracteres com opção de identificação completa em cada linha; se houver colisão entre linhas visíveis, exibir ID completo nas envolvidas. Identidade de ação sempre GUID completo. A identificação completa disponível também distingue colisões entre páginas. Não usar apenas title/hover para revelar nome/ID.

### Contrato e erros

Detalhes em [contracts/listagem.md](contracts/listagem.md). Novo GET compartilha /api/contas com POST existente por método HTTP. Demais rotas/DTOs de conta e extrato permanecem.

Erros400 de parâmetro,503 operacional e500 de corrupção/inesperado usam ProblemDetails e códigos existentes quando aplicável, sem exposição de SQL/conexão. Não instalar cache de lista; frontend usa cache:no-store, endpoint envia Cache-Control:no-store.

### Testes e validação planejados

Escrever cenários antes da implementação correspondente, demonstrando falha executável e aprovação posterior. Preservar as291 verificações xUnit e comportamentos visuais004; contagens podem crescer.

| Cobertura | Prova |
| --- | --- |
| US1-AC01/02/04; FR-001/002/004/008 | Lista inicial, abrir saldo/extrato, vazio/criação e seleção sem digitar ID |
| US1-AC03; FR-003 | Homônimos, saldo igual, colisão de sufixos e ID completo acessível |
| US2-AC01/02; FR-005 | Ana/Mariana, João/JOAO, espaços, %, _, [, barra e nomes longos; buscar sem filtro |
| US2-AC03; FR-006 |25 contas20+5, homônimos em limite de página, repetição estável e alémfim vazio |
| US2-AC04; FR-007 | Termo/atualização reinicia página; busca atrasada ignorada; seleção preservada |
| US3-AC01; FR-008 | Linha atualizada em sucesso e rejeição recuperada; extrato invalidado; lista antiga não sobrescreve POST |
| US3-AC02/03; FR-009/010 | Erros independentes, criação não repetida, movimento bloqueado enquanto seleção não confirmada |
| US3-AC04; FR-010/011 | Abrir A→B com respostas invertidas, nenhuma escrita e nenhuma retomada por finally antigo |
| FR-011/012/013/014; EC-01–10 | Dinheiro máximo, nomes como texto, ambiente rotulado, queries inválidas, ausência de mutações |

SQL real: validar shape da consulta parametrizada, materialização limitada, offset e collation; não usar InMemory para provar busca. Conferir saldos/referências/movimentos antes e depois de todas as leituras. Testar verificarId para conta fora do filtro, correspondente fora da primeira página e inexistente.

Testar fronteira de busca4000/4001 diretamente no leitor com IQueryCollection e integração no SQL; testes HTTP comuns respeitam limites do servidor. Testar NUL, pagina0/negativa/fração/sinal/overflow/vazia e parâmetros extras/duplicados. Nenhum teste longo deve aumentar limite global de URL da aplicação só para passar.

Navegador: refatorar mocks antigos para atender GET automático da lista e confirmar conta antes de movimentar; preservar asserções anteriores de precisão, mensagem, uma consulta de recuperação e nenhum retry. O antigo “todos os botões desabilitados durante qualquer leitura” deixa de ser regra geral; usar as regras de habilitação acima. Jornadas reais em base própria, nunca movimentar contas manuais para teste.

## Controle de complexidade

Sem violação a justificar. Offset escolhido pelo escopo de lista viva; não substituir paginação congelada do extrato. CHARINDEX parametrizado resolve busca literal e titulares longos sem nova coluna. Verificação opcional usa a mesma regra no servidor e resolve ausência ambígua na primeira página. O banco manual não exige alteração de esquema nesta funcionalidade.

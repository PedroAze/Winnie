# Tarefas: Listagem e seleção de contas

**Entrada**: documentos de `specs/005-listagem-selecao-contas/`.
**Pré-requisitos**: [spec.md](spec.md), [plan.md](plan.md), [research.md](research.md), [data-model.md](data-model.md), [contrato](contracts/listagem.md), [quickstart.md](quickstart.md) e constituição.
**Status**: 39 tarefas concluídas; evidências em validation.md.

Os testes são exigidos pelo plano e pelos critérios de aceite. Antes de implementar cada comportamento, escrever seu teste e demonstrar falha executável por comportamento ausente, usando assinaturas mínimas quando necessário. Registrar aprovação posterior; falha de compilação isolada não é prova suficiente.

## Formato e caminhos

- IDs sequenciais; `[P]` indica arquivos independentes após os pré-requisitos da fase.
- `[US1]`, `[US2]`, `[US3]` identificam as histórias. Caminhos relativos à raiz.
- Manter Finance.sln, os cinco projetos, SDK10.0.401, C#12/net8.0 e pacotes existentes.
- Não criar migration nem alterar Domain ou esquema. Testes usam bases próprias; validação manual será somente leitura.
- Os incrementos internos podem implementar partes do contrato; a entrega completa depende das três histórias. Não anunciar busca/paginação como disponíveis antes de US2.

## Fase 1: Preparação

**Objetivo**: confirmar a base004 e preparar evidências.

- [X] T001 Conferir `global.json`, `Finance.sln`, `Directory.Packages.props` e `.gitignore`; restaurar dependências existentes, verificar SDK/framework separados e registrar ambiente em `specs/005-listagem-selecao-contas/validation.md`, sem adicionar projetos ou pacotes.
- [X] T002 Executar a base xUnit e os scripts `tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py` e `tests/Finance.Api.Tests/Browser/extrato.py`; registrar resultados em `specs/005-listagem-selecao-contas/validation.md` comparados à base004 de291 testes, identificando processos desta API antes de resolver eventual bloqueio de DLL.

## Fase 2: Fundação compartilhada

**Objetivo**: preparar dados e simulações reutilizáveis sem antecipar comportamento do produto.

- [X] T003 Preparar utilitários de cenários em `tests/Finance.Api.Tests/ListagemTestSupport.cs`, reutilizando `tests/Finance.Api.Tests/SqlServerFixture.cs`: contas homônimas, GUIDs com sufixos iguais, nomes longos, saldos0/centavos/máximo e fotografia de dados para comparação somente leitura; usar bases próprias e preservar limpeza restrita à fixture.
- [X] T004 Adaptar o atendimento de arquivos estáticos/módulos e a preparação de seleção nos scripts `tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py` e `tests/Finance.Api.Tests/Browser/extrato.py`: disponibilizar resposta ao futuro GET /api/contas sem contar esse GET como recuperação após rejeição; separar asserções por leitura/escrita e manter a regra de uma recuperação e nenhum retry. Manter executável a regressão atual durante a transição e completar seleção confirmada quando T014 estiver disponível.

**Checkpoint**: dados e mocks reutilizáveis preparados; nenhum esquema ou dado manual alterado.

## Fase 3: US1 — Encontrar e abrir uma conta (P1)

**Objetivo**: lista inicial, identificação inequívoca e abertura automática de saldo/extrato.
**Validação independente**: duas contas e uma conta recém-criada podem ser abertas com um clique, sem digitar GUID; homônimos continuam distintos.

### Testes antes da implementação

- [X] T005 [P] [US1] Escrever `tests/Finance.Api.Tests/ListagemHttpTests.cs` para GET sem parâmetros: vazio, titular/saldo/BRL, envelope, GUIDs, Cache-Control:no-store, até20 itens, ordenação inicial e coexistência com POST; demonstrar falha antes de T009–T011.
- [X] T006 [P] [US1] Escrever `tests/Finance.Api.Tests/ListagemEstadoTests.cs` para saldos exatos0/centavos/decimal.MaxValue, nomes completos, corrupção500 inclusive na21ª linha, indisponibilidade503 sanitizada e fotografia antes/depois comprovando que listar/abrir não escreve em contas ou movimentos.
- [X] T007 [P] [US1] Criar `tests/Finance.Api.Tests/Browser/listagem.py` com US1-AC01–04: carregamento inicial, vazio, Abrir acionando GET de conta/extrato corretos, troca sequencial, homônimos com saldo/sufixo iguais, criação que atualiza lista e nenhuma escrita ao selecionar; conferir nomes/IDs completos por teclado e conteúdo especial como texto, demonstrando falha visual inicial.

### Implementação

- [X] T008 [US1] Criar `src/Finance.Infrastructure/Contracts/ConsultaContas.cs` e `src/Finance.Infrastructure/Contracts/PaginaContasArmazenada.cs` conforme modelo: Busca “Trim; vazio significa sem filtro; até4000 unidades UTF-16; sem U+0000”; Pagina “De1 a107374183; tamanho fixo20; offset=(pagina-1)*20 verificado”; VerificarId “Se informado, formatoD não vazio; inexistente produz corresponde=false”; Contas “Lista de0 a20 ContaArmazenada; IDs distintos, titular completo e dinheiro exato”; TemProxima “Derivado da21ª linha; sem totalização”; Verificacao “Nula sem VerificarId; caso contrário id e correspondeBusca booleano calculado pelo mesmo filtro”; Busca/Pagina “Eco dos valores normalizados utilizados”. Implementação de filtro/validação completa segue em US2.
- [X] T009 [US1] Implementar a consulta inicial sem filtro em `src/Finance.Infrastructure/Services/ListagemContasSqlServer.cs`, usando contexto curto, AsNoTracking, ordenação Titular sob Latin1_General_100_CI_AI_SC e depois Id, Take(21), mapper existente para validar todas as linhas materializadas e classificação de falhas atual; não carregar histórico ou calcular total de saldos.
- [X] T010 [US1] Criar `src/Finance.Api/Contracts/ListagemContasResponse.cs` reutilizando ContaResponse.De para dinheiro stringF2/BRL e nome completo, envelope busca/pagina/contas/proximaPagina/verificacao; na consulta inicial usar busca vazia, pagina1 e verificacao null, sem incluir metadados novos nos DTOs anteriores.
- [X] T011 [US1] Registrar GET /api/contas em `src/Finance.Api/Endpoints/ListagemContasEndpoints.cs` e DI em `src/Finance.Api/Program.cs`, retornando Cache-Control:no-store e erros500/503 padronizados; manter POST na mesma rota e todos os contratos004. Completar parâmetros públicos em T022/T023 antes da entrega final.
- [X] T012 [US1] Adicionar seção Contas e apresentação em `src/Finance.Api/wwwroot/index.html` e `src/Finance.Api/wwwroot/styles.css`: carregando/vazio, titular, saldo, Abrir, ambiente de estudo, nomes/IDs completos acessíveis sem depender de hover; carregar app.js como módulo.
- [X] T013 [US1] Criar `src/Finance.Api/wwwroot/listagem.js` e importar por `src/Finance.Api/wwwroot/app.js`: GET inicial no-store, renderização com textContent, ações vinculadas ao GUID completo, sufixo de8 caracteres e IDs completos nas colisões visíveis; atualizar botões dinâmicos sem depender da fotografia estática atual.
- [X] T014 [US1] Integrar Abrir e consulta manual em `src/Finance.Api/wwwroot/app.js`: preencher ID, limpar saldo/extrato anteriores, confirmar seleção por GET da conta e então consultar primeira página do extrato; estado da seleção “vazia/carregando/pronta/erro”, escrita “nenhuma/criação/movimento/recuperação”, sem persistência no navegador. Criar mantém conta confirmada e atualiza a primeira lista sem filtro; preservar identificação/operações existentes.
- [X] T015 [US1] Completar os ajustes de preparação dos scripts `tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py` e `tests/Finance.Api.Tests/Browser/extrato.py` para seleção confirmada e GET automático, preservando asserções de mensagem original, precisão, uma recuperação e nenhum POST repetido; validar scripts contra o módulo da página.
- [X] T016 [US1] Executar T005–T007 e regressões T015; registrar resultados de US1-AC01–04, FR-001/002/003, EC-01/02/06/09 e SC-001 em `specs/005-listagem-selecao-contas/validation.md`.

**Checkpoint**: MVP navegável pela primeira lista sem filtro, com abertura por clique. Busca e navegação completa seguem em US2; entrega final aguarda tratamento de falhas US3.

## Fase 4: US2 — Buscar e navegar pelas contas (P2)

**Objetivo**: filtro literal e navegação ordenada sem trocar a seleção.
**Validação independente**: conjunto conhecido de nomes e25 contas produz correspondências corretas e páginas20+5.

### Testes antes da implementação

- [X] T017 [P] [US2] Escrever `tests/Finance.Api.Tests/ListagemBuscaTests.cs` com SQL real: ana→Ana/Mariana, JOAO→João, Trim, espaços internos, vazio, inexistente, %, _, colchetes, barra e texto semelhante a SQL tratados literalmente; preservar nome de mais de5000 caracteres, provar busca com termo longo aceito e verificarId correspondente fora da primeira página, fora do filtro e inexistente.
- [X] T018 [P] [US2] Escrever `tests/Finance.Api.Tests/ListagemPaginacaoTests.cs`:25 contas20+5 sem repetição/perda, desempate SQL de homônimos/variações de caixa/acento, repetição estável sem inclusões, alémfim vazio e URLs codificadas preservando busca/verificarId; comprovar materialização de no máximo21 registros sem totalização.
- [X] T019 [P] [US2] Criar `tests/Finance.Api.Tests/LeitorListagemContasTests.cs` e complementar contrato em `tests/Finance.Api.Tests/ListagemParametrosHttpTests.cs`: ausências/defaults, zeros iniciais, somente dígitos ASCII, intervalo1..107374183, página vazia/0/negativa/fracionária/sinal/overflow, GUID inválido/vazio, nomes de query extras/duplicados, NUL e limite4000/4001 após Trim; provar400 antes de SQL. Exercitar limite do termo diretamente no leitor e fronteira máxima de continuação no montador de resposta, com acesso interno de teste se necessário, sem criar bilhões de contas nem alterar limite global de URL.
- [X] T020 [P] [US2] Estender `tests/Finance.Api.Tests/Browser/listagem.py` para US2-AC01–04: Buscar/Enter, Limpar, Atualizar, próxima página/fim, filtro sem correspondências, busca lenta A substituída por B e seleção preservada ao buscar/navegar; demonstrar falhas antes de T024.

### Implementação

- [X] T021 [US2] Completar `src/Finance.Infrastructure/Services/ListagemContasSqlServer.cs`: filtro CHARINDEX parametrizado por FromSqlInterpolated sob collation constante, sem concatenação de entrada; mesmo predicado no AnyAsync de verificarId; ordenar antes de Skip/Take21 e calcular offset verificado, sem migration nem normalização de dados armazenados.
- [X] T022 [US2] Implementar `src/Finance.Api/Serialization/LeitorListagemContas.cs` conforme T019 e integrar em `src/Finance.Api/Endpoints/ListagemContasEndpoints.cs`; validar toda query antes de consultar, retornar400 parametro_listagem_invalido sem truncar termo ou trocar busca silenciosamente.
- [X] T023 [US2] Completar `src/Finance.Api/Contracts/ListagemContasResponse.cs` e integração em `src/Finance.Api/Endpoints/ListagemContasEndpoints.cs`: proximaPagina relativa preserva busca/verificarId codificados; verificacao contém id/correspondeBusca ou null; não injetar conta verificada nos itens; alémfim retorna200 vazio e página máxima com21ª linha retorna400, sem link fora da faixa.
- [X] T024 [US2] Implementar busca explícita, Limpar, Atualizar e próxima página em `src/Finance.Api/wwwroot/listagem.js` e controles em `src/Finance.Api/wwwroot/index.html`; controlar termo aplicado/página/versão/AbortController, reiniciar em1 ao buscar/atualizar, ignorar sucesso/erro/finally antigos e manter seleção independente.
- [X] T025 [US2] Integrar atualização pós-criação sob filtro em `src/Finance.Api/wwwroot/app.js` e `src/Finance.Api/wwwroot/listagem.js`: conservar termo, solicitar página1 com verificarId e manter conta criada selecionada; somente correspondeBusca=false informa fora do filtro, true com ausência na primeira página não significa exclusão; não reproduzir collation no JavaScript.
- [X] T026 [US2] Executar T017–T020 e regressões de US1; registrar US2-AC01–04, FR-005/006/007/014, EC-04/05/08, SC-003/004 e limites técnicos em `specs/005-listagem-selecao-contas/validation.md`.

**Checkpoint**: busca literal, paginação e verificação do filtro disponíveis; nenhuma alteração financeira pela listagem.

## Fase 5: US3 — Manter seleção e informações compreensíveis (P2)

**Objetivo**: separar falhas/concorrência visual e sincronizar somente a conta correta.
**Validação independente**: injetar respostas lentas/erros e executar movimentos na seleção confirmada.

### Testes antes da implementação correspondente

- [X] T027 [P] [US3] Estender `tests/Finance.Api.Tests/Browser/listagem.py` para US3-AC01–04: Abrir A→B com respostas invertidas de saldo/extrato, erros/catch/finally antigos, saldo falho bloqueando movimento, extrato falho preservando conta pronta, indisponibilidade da lista isolada e criação confirmada cuja atualização da lista falha sem repetir POST; incluir lista atrasada com saldo60 liberada após depósito confirmar70, que não pode substituir70; demonstrar falhas ainda presentes.
- [X] T028 [P] [US3] Completar `tests/Finance.Api.Tests/ListagemEstadoTests.cs` com leitura de lista seguida de movimento por outro host e abertura mostrando saldo novo; comparar saldos/referências/versões/movimentos antes/depois de consultas. Complementar `tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py` com linha visível atualizada apenas após recuperação válida e bloqueio de troca/edição de ID durante escrita/recuperação.

### Implementação

- [X] T029 [US3] Completar controle de seleção em `src/Finance.Api/wwwroot/app.js`: versão e cancelamento para saldo/extrato, conferir ID/versão em sucesso/erro/finally, edição de ID invalida confirmação; permitir Abrir B durante leitura de A, mas nunca movimentar seleção não confirmada ou restaurar A por resposta tardia.
- [X] T030 [US3] Substituir bloqueios globais em `src/Finance.Api/wwwroot/app.js` e `src/Finance.Api/wwwroot/listagem.js` por regras por ação: durante criação/movimento/recuperação bloquear seleção, edição de ID e demais escritas; durante leitura permitir nova seleção; movimentação aguarda saldo confirmado e fim da leitura do extrato; atualizar também botões dinâmicos.
- [X] T031 [US3] Sincronizar saldos por ID em `src/Finance.Api/wwwroot/app.js` e `src/Finance.Api/wwwroot/listagem.js`: invalidar lista pendente antes de POST, atualizar detalhes/linha após sucesso ou GET de recuperação válido, preservar mensagem original e filtro, invalidar extrato conforme004, nunca reenviar escrita nem deixar lista anterior sobrescrever saldo novo.
- [X] T032 [US3] Completar estados e mensagens independentes em `src/Finance.Api/wwwroot/listagem.js`, `src/Finance.Api/wwwroot/app.js` e `src/Finance.Api/wwwroot/index.html`: falha da lista limpa sua apresentação antiga sem apagar detalhes confirmados; saldo falho limpa detalhes da escolha anterior; extrato falho mantém conta utilizável; nova tentativa manual e aviso de saldo observado/posição congelada/ambiente de estudo.
- [X] T033 [US3] Criar `tests/Finance.Api.Tests/Browser/listagem-real.ps1`, reutilizando o padrão seguro de `tests/Finance.Api.Tests/Browser/extrato-real.ps1`: base própria, host temporário em porta livre, jornada real de `tests/Finance.Api.Tests/Browser/listagem.py` com criar/localizar/abrir/depositar100/sacar40 e consultar60/dois registros, limpeza somente dos recursos pertencentes ao cenário.
- [X] T034 [US3] Executar T027/T028/T033 e regressões visuais004, incluindo scripts reais existentes; registrar US3-AC01–04, FR-008/009/010/012, EC-03/07/10 e SC-005/007 em `specs/005-listagem-selecao-contas/validation.md`.

**Checkpoint**: as três histórias completas e verificadas; entrega ainda exige revisão final.

## Fase 6: Validação e documentação final

- [X] T035 Conferir implementação contra14 FR,12 AC,10 EC e7 SC de `specs/005-listagem-selecao-contas/spec.md`; atualizar matriz e gates constitucionais em `specs/005-listagem-selecao-contas/validation.md`, verificando Domain sem referência nova, ausência de migration, precisão, parametrização e somente leitura.
- [X] T036 Compilar `Finance.sln` em Release, executar `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj` sem SQL e suíte completa com SQL real, além das verificações visuais ainda pendentes; conferir ausência de alteração no modelo EF e registrar números reais em `specs/005-listagem-selecao-contas/validation.md`, corrigindo falhas antes da entrega.
- [X] T037 Atualizar `specs/005-listagem-selecao-contas/quickstart.md` e `specs/005-listagem-selecao-contas/contracts/listagem.md` com comandos/contratos efetivamente validados, uso por clique, limites do filtro/transporte, páginas vivas e distinção dos saldos; atualizar status de `specs/005-listagem-selecao-contas/spec.md` e `specs/005-listagem-selecao-contas/plan.md` somente conforme evidências.
- [X] T038 Validar apenas leitura da lista, busca e abertura das contas existentes pelo roteiro de `specs/005-listagem-selecao-contas/quickstart.md`; não aplicar migration nem criar/movimentar dados manuais para demonstração. Identificar execução existente antes de iniciar outra, encerrar host temporário próprio e registrar resultado em `specs/005-listagem-selecao-contas/validation.md`.
- [X] T039 Conferir arquivos alterados e evidências de `specs/005-listagem-selecao-contas/validation.md`, marcar em `specs/005-listagem-selecao-contas/tasks.md` somente tarefas concluídas e relatar ao usuário como abrir contas sem GUID, testes executados e limitações restantes.

## Dependências e ordem

`Preparação → Fundação → US1 → US2 → US3 → Validação final`.

- T001/T002 precedem preparação compartilhada T003/T004. T003 não pode inserir dados em FinanceEstudos.
- T005/T006/T007 podem ser escritos em paralelo após a fundação; T008–T014 são sequenciais pelas dependências de contrato/serviço/página. T015 termina a adaptação iniciada em T004.
- US1 é MVP sem filtro; T016 não declara US2/US3 concluídas. Estados básicos da seleção existem em T014; T029–T032 completam suas provas e tratamento de concorrência/falhas.
- US2 depende de US1. T017–T020 usam arquivos distintos e podem ser preparados em paralelo. T021–T025 são sequenciais; T019 inclui prova direta de fronteira que não exige volume artificial de bilhões de linhas.
- US3 depende de US1/US2. T027 e T028 podem avançar em paralelo; T029–T032 compartilham app.js/listagem.js e não devem ser editadas simultaneamente.
- Testes de cada comportamento antecedem implementação; quando comportamento já estiver coberto por incremento anterior, registrar regressão verde sem fabricar ciclo vermelho.
- T035–T039 dependem das três histórias. Não executar atualização de esquema nesta entrega.

## Exemplos de paralelismo

- **US1**: T005 (HTTP), T006 (estado SQL) e T007 (navegador) após T004, em arquivos/bases próprios.
- **US2**: T017 (busca), T018 (paginação), T019 (parâmetros) e T020 (navegador) após T016.
- **US3**: T027 (seleção/falhas em listagem.py) e T028 (SQL e recuperação no script anterior) após T026.
- `[P]` não permite compartilhar banco entre cenários ou editar simultaneamente o mesmo arquivo.

## Rastreabilidade

| Requisitos/aceites | Tarefas principais |
| --- | --- |
| FR-001/002; US1-AC01/02; SC-001 | T005, T007, T009–T016 |
| FR-003/013; US1-AC03; EC-01/06 | T006, T007, T012, T013 |
| FR-004; US1-AC04, US2-AC02, US3-AC02 | T005, T007, T014, T020, T024, T027, T032 |
| FR-005; US2-AC01/02; SC-004 | T017, T019, T021, T022 |
| FR-006; US2-AC03; EC-04; SC-003 | T018, T021, T023, T024 |
| FR-007; US2-AC04 | T020, T024 |
| FR-008; US1-AC04, US3-AC01; EC-05 | T017, T025, T027, T028, T031 |
| FR-009; US3-AC02/03; EC-10 | T027, T030, T032 |
| FR-010; US3-AC03/04; EC-07; SC-005 | T027–T031 |
| FR-011; EC-02/08; SC-006 | T006, T028, T035 |
| FR-012; EC-03/09 | T012, T028, T032, T037 |
| FR-014; EC-08 | T019, T022, T023 |
| SC-002 (todos os12 aceites) | T016, T026, T034–T036 |
| SC-007 | T033, T034 |

## Estratégia de implementação

Entregar primeiro US1 para resolver a necessidade imediata de abrir a conta sem copiar código. Acrescentar US2 para localizar contas fora da primeira página. Completar US3 para que falhas e respostas concorrentes não confundam conta/saldo. Finalizar com regressão completa e conferência somente leitura no ambiente manual.

Execução concluída após a geração; os resultados constam em validation.md. Os pontos de verificação orientam validação; não criam pedidos automáticos de aprovação.

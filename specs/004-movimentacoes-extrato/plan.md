# Plano de implementação: Movimentações e extrato

**Funcionalidade**: 004-movimentacoes-extrato | **Data**: 2026-10-02 | **Spec**: [spec.md](spec.md)
**Branch verificada**: master; nenhuma branch criada.
**Status**: implementação, testes e transição local concluídos; evidências em validation.md.

## Resumo

Registrar cada movimento junto da alteração do saldo em uma transação, consultar extrato paginado e disponibilizá-lo na página existente. Preservar contas antigas mediante saldo de referência, sem gerar depósitos fictícios. Datas serão informativas; sequência por conta determina ordem. Consulta captura posição estável, sem deslocamento por novos registros.

## Contexto técnico

- C#12, nullable e implicit usings; framework net8.0 em todos os projetos.
- SDK10.0.401 em global.json continua distinto do framework de destino.
- ASP.NET Core e EF Core.SqlServer/Design8.0.31 existentes; dotnet-ef8.0.31 local. Sem novo pacote de produção. Manter Directory.Packages.props.
- SQL Server Express local existente, banco FinanceEstudos; testes usam bases FinanceTests_<GUID> próprias. Não alterar conexão manual nem instalar servidor.
- TimeProvider.System por DI e DateTimeOffset em UTC; testes substituem relógio sem pacote novo.
- xUnit/SQL real/WebApplicationFactory e regressão visual Python/Playwright já disponíveis.
- Uma solução Finance.sln e os cinco projetos existentes; sem camada/projeto adicional.
- Serviço HTTP e página para estudo local; autenticação, Android, cloud e estornos fora do escopo.
- Sem SLA de latência contratado. Consultar no máximo21 movimentos por página, com índice por conta/sequência e sem carregar todo o histórico.
- Manter representação decimal exata e rejeições N01–N13. Não calcular totais monetários acumulando todo o histórico em decimal: a soma bruta de entradas pode exceder sua capacidade mesmo com saldo válido.

## Verificação constitucional

| Princípio | Gate inicial | Gate após desenho |
| --- | --- | --- |
| I — independência | Domain sem infraestrutura | Aprovado: Movimentacao é domínio puro; EF permanece em Infrastructure |
| II — encapsulamento | Estado protegido | Aprovado: Conta mantém setters privados; movimento com propriedades somente leitura |
| III — invariantes | Validar antes de confirmar | Aprovado: domínio valida valores; transação engloba saldo/registro; rollback em falha |
| IV — decimal | Não reduzir limites | Aprovado: decomposição exata reutilizada para valor, referência e saldo resultante |
| V — simplicidade | Justificar novas peças | Aprovado: duas tabelas relacionadas; serviço de leitura e DTOs; sem event sourcing, mediator ou repositório genérico |
| VI — testes por comportamento | Cobrir regras e integração | Aprovado: xUnit público no domínio, SQL real para transação/concorrência/migration e navegador para página |

Nenhum desvio constitucional. Gates de desenho não equivalem a testes aprovados.

## Estrutura do projeto

### Documentação

specs/004-movimentacoes-extrato contém spec.md, plan.md, research.md, data-model.md, contracts/extrato.md e quickstart.md. tasks.md foi gerado e analisado; execução acompanhada pelo checklist.

### Código previsto

- src/Finance.Domain/Entities/Movimentacao.cs e TipoMovimentacao.cs: objeto imutável de negócio.
- src/Finance.Infrastructure/Persistence/ContaRegistro.cs e configuração: referência histórica, data, indicador parcial e última sequência.
- src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs e MovimentacaoRegistroConfiguration.cs.
- src/Finance.Infrastructure/Persistence/ValorMonetarioPersistido.cs: decomposição/recomposição compartilhada; adaptar ContaRegistroMapper.
- src/Finance.Infrastructure/Persistence/FinanceDbContext.cs: novo conjunto e mapeamento.
- src/Finance.Infrastructure/Services/ContasSqlServer.cs: gravar movimentos atomicamente.
- src/Finance.Infrastructure/Services/ExtratosSqlServer.cs: consulta estável, validação de âncoras e valores recuperados.
- src/Finance.Infrastructure/Contracts/ExtratoArmazenado.cs e ContinuacaoExtrato.cs: resultados sem HTTP.
- src/Finance.Infrastructure/Exceptions/ContinuacaoExtratoInvalidaException.cs.
- src/Finance.Infrastructure/Migrations/: AdicionarMovimentacoesEReferencia e snapshot.
- src/Finance.Api/Services/ContasService.cs: fornecer tipo e conversão exata do valor.
- src/Finance.Api/Contracts/ExtratoResponse.cs; Endpoints/ExtratosEndpoints.cs; Serialization/LeitorExtrato.cs.
- src/Finance.Api/Program.cs: DI de TimeProvider e ExtratosSqlServer, rota nova e mapeamento do erro de continuação.
- src/Finance.Api/wwwroot/index.html, app.js e styles.css: extrato, navegação e estados visuais.
- tests/Finance.Domain.Tests/MovimentacaoTests.cs.
- tests/Finance.Api.Tests/ExtratoHttpTests.cs, ExtratoPaginacaoTests.cs, ExtratoConcorrenciaTests.cs, ExtratoFalhasTests.cs e ExtratoMigracaoTests.cs; adaptar testes monetários, fixture e interceptores existentes.
- tests/Finance.Api.Tests/Browser/: preservar saldo-apos-rejeicao.py e acrescentar jornada do extrato.

## Fase 0 — Pesquisa

Concluída em [research.md](research.md), incluindo paginação, conflitos de versão, atomicidade, limites monetários e transição. As suposições da spec são adotadas para o desenho; não são apresentadas como respostas adicionais do usuário. Nenhuma decisão técnica ficou aberta.

## Fase 1 — Desenho

### Domínio e orquestração

Movimentacao é sealed, somente leitura, com TipoMovimentacao (Deposito/Saque), Valor decimal positivo em centavos, SaldoResultante decimal não negativo em centavos e OcorridaEm DateTimeOffset. Validar enum, valores e data diferente de default; normalizar offset para UTC sem alterar o instante. Exceções ArgumentOutOfRangeException para tipo/valor/saldo/data inválidos. Não consultar relógio nem banco dentro da entidade; receber data pelo construtor.

Conta continua responsável por Depositar/Sacar; a criação da conta não é movimentação. IDs externos, sequência e mapeamento ficam em Infrastructure, como a identidade persistida de Conta já existente.

Trocar o callback Action<Conta> de MovimentarAsync por parâmetros TipoMovimentacao e Func<decimal> obterValor. A função executa somente a conversão exata já existente, após localizar a conta, preservando precedência404 antes do parse. Infrastructure chama o método correto do domínio e cria o registro correspondente a partir do mesmo valor e saldo resultante. Não inferir tipo/valor pela diferença entre saldos.

### Gravação e concorrência

Para cada tentativa, criar contexto novo, localizar/restaurar conta, converter entrada e executar regra. Calcular próxima sequência com checked. Iniciar transação explícita antes de enviar alterações:

1. Atualizar saldo e UltimaSequencia condicionados ao rowversion; primeiro SaveChangesAsync, sem movimento Added ainda.
2. Capturar hora UTC por TimeProvider, construir movimento válido, adicionar registro com Guid novo e sequência reservada; segundo SaveChangesAsync.
3. CommitAsync; só então devolver a resposta de sucesso atual, sem modificar seu formato.

Separar os salvamentos dentro da mesma transação evita que um INSERT com índice único seja enviado antes da verificação de versão. Falha entre os passos desfaz ambos. AutoTransactionBehavior.Always existente permanece; MARS não será habilitado.

Somente DbUpdateConcurrencyException do primeiro salvamento permite nova tentativa, depois de descartar transação/contexto. Manter cinco tentativas totais e503 concorrencia_persistente. Não repetir falha de INSERT, transporte ou commit incerto. Falha de rollback também impede retry automático. Overflow da sequência técnica produz500 genérico sem alterações; não confundir com capacidade monetária422.

Não criar registros para tentativas rejeitadas. Conflito com rollback não consome posição confirmada. Valores retornados são snapshots da operação, como no contrato atual.

### Leitura estável

Primeira página lê a conta uma vez, capturando UltimaSequencia. Se zero, devolver referência como saldo da posição e itens vazios, sem continuação. Se positiva, buscar o movimento dessa sequência na mesma conta como âncora; ausência representa corrupção500.

Na continuação, resolver GUIDs posicao e antes sempre filtrando ContaId; ambos devem existir e antes.Sequencia <= posicao.Sequencia. O saldo da posição vem da âncora, nunca do saldo atual lido depois. Consultar movimentos com sequência <= âncora e, na continuação, < antes; ordenar desc e buscar21 para devolver20 e indicar próxima página.

Dados históricos e referência são imutáveis no produto; portanto novos movimentos não alteram páginas já iniciadas e não é necessária transação aberta entre requisições. Não usar NOLOCK. Validar os componentes monetários e domínio na leitura, sem arredondar corrupção. Não recalcular o extrato inteiro a cada página.

### Migração e transição

Janela controlada local: identificar e encerrar todas as execuções antigas da Finance.Api que usam esse banco, inclusive terminais/depuração, antes de aplicar a migration. Não parar SQL Server nem outros produtos. Nenhum host antigo pode continuar ou voltar após a atualização; se houver hosts remotos, também precisam estar parados. Essa exclusão é operacional, não bloqueio criptográfico ou proteção contra administrador.

Adicionar colunas inicialmente preenchíveis, copiar saldo exato para referência, definir uma data UTC comum de início, HistoricoParcial=true e UltimaSequencia=0 para contas existentes. Tornar colunas obrigatórias; criar tabela de movimentos vazia. Contas novas recebem referência0, data de criação, parcial=false e sequência0 explicitamente pela aplicação.

Reaplicação usa histórico EF e não atualiza referências já estabelecidas. Aplicação não migra automaticamente no startup. Não usar downgrade destrutivo para voltar à versão antiga; corrigir para frente. Testar migração da última versão003 com dados antes de aplicar ao banco manual.

### Interface

Seção independente com Consultar/Atualizar extrato e Próxima página;20 registros por vez. Mostrar saldo de referência, início do acompanhamento, aviso de histórico parcial e saldo da posição consultada separado do saldo atual da conta. Datas da tabela em UTC com rótulo explícito “Data/hora (UTC)”.

Limpar extrato ao editar identificação ou trocar/criar conta. Invalidar a consulta antiga depois de movimento concluído; usuário pode atualizar. Manter correção de saldo após rejeição: ela não repete saque nem troca mensagem original. Erros do extrato usam área própria e não apagam o erro do movimento.

Usar versão local da requisição ou AbortController para impedir resposta atrasada de outra conta de repopular a tela. Estados vazios, carregamento, falha e fim da navegação explícitos. Montar texto com textContent; dinheiro permanece string, sem Number/parseFloat.

### Validação planejada

| Cobertura | Prova exigida |
| --- | --- |
| US1-AC01/02/05; FR-001/003/013/014 | Valores/tipos/datas, rejeições sem linhas, reinício e repetição intencional |
| US1-AC03; FR-002 | Falha após primeiro SaveChanges, falha no INSERT e falha pré-commit: saldo/contador/linhas intactos por leitura externa |
| US1-AC04; FR-005 | Dois hosts disputando: dois depósitos com seq1/2; saque concorrente deixa apenas um registro |
| US2-AC01/02; FR-006/007 | Conta vazia/inexistente/homônimos; datas iguais e relógio retrocedendo sem mudar ordem |
| US2-AC03/04; FR-008/009 |25 registros,20+5, inserir26 entre páginas e verificar âncora/saldo imutáveis; cursores inválidos/cruzados |
| US3-AC01/02; FR-010/011 | Migrar dados003 com saldo60 e máximo; nenhuma linha fictícia; referência preservada na reaplicação |
| US3-AC03; FR-012 | Navegador: jornada100/40, duas linhas/saldo60, erros, troca de conta e respostas atrasadas |
| EC-01–08; FR-004 | N01–N13 via SQL e HTTP, confirmação incerta sem retry, corrupção500 e registro sem operações de edição |

Reutilizar fixture protegida. Testes de domínio não usam SQL. Guardar evidências de falha antes da implementação correspondente e de aprovação posterior. Adaptar FalhasPersistenciaTests: dois salvamentos não significam dois commits; injetar falha na transação externa. Confirmar, inclusive no conflito do primeiro salvamento, que não sobra INSERT ou alteração de referência. Não criar endpoints de teste na produção.

## Controle de complexidade

Sem violações a justificar. Sequência/index e transação explícita atendem consistência; âncoras GUID verificadas evitam um serviço de cursores/chaves. Não guardar lista de todo o histórico dentro de Conta e não reconstruir saldo por event sourcing.

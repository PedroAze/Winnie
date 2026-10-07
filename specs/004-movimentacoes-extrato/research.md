# Pesquisa — Movimentações e extrato

**Data**: 2026-10-02. Decisões de desenho, não evidências de execução.

## R1 — Dois salvamentos, uma transação

**Decisão**: atualizar conta/seq com rowversion antes de adicionar movimento, usando transação explícita para os dois SaveChanges e commit único.
**Motivo**: não depender da ordem de INSERT/UPDATE escolhida pelo EF. Conflito de inserção por índice único não é o mesmo que DbUpdateConcurrencyException.
**Alternativas**: um SaveChanges com ambas entidades é atômico, mas pode disputar pelo INSERT antes de validar versão; dois salvamentos sem transação externa violam atomicidade.
**Fontes**: [transações EF](https://learn.microsoft.com/en-us/ef/core/saving/transactions), [concorrência EF](https://learn.microsoft.com/en-us/ef/core/saving/concurrency).
A escolha do fluxo é inferência para esta arquitetura, preservando cinco tentativas apenas em conflitos comprovados.

## R2 — Ordem e paginação

**Decisão**: sequência por conta protegida pela versão, ordem desc e keyset de20; GUIDs de movimentos como âncoras verificadas por ContaId.
**Motivo**: datas podem empatar; sequência resolve ordenação. Posição fixa separa consulta de movimentos posteriores. Referências GUID da conta rejeitam continuação copiada de outro extrato.
**Alternativas**: offset desloca páginas; números de sequência sozinhos não identificam a conta de origem; cursor assinado exigiria gerenciamento de chaves sem necessidade contratual.
**Fonte**: [paginação EF](https://learn.microsoft.com/en-us/ef/core/querying/pagination).
Cabeçalho do extrato usa saldo da âncora imutável. Não manter transação entre requisições.

## R3 — Dinheiro

**Decisão**: reutilizar dois componentes numéricos da003 em referência, valor e saldo resultante.
**Motivo**: preservar decimal.MaxValue e N01–N13, já validados pelo projeto. Reconciliação por movimentos sequenciais, não somas brutas potencialmente maiores que decimal.
**Alternativa**: decimal(18,2) ou leitura direta decimal(31,2) reduziriam o conjunto já suportado.
**Base**: specs/003-persistencia-contas/research.md e validation.md.

## R4 — Relógio

**Decisão**: TimeProvider por DI; DateTimeOffset UTC recebido pelo movimento. Ordem por sequência.
**Motivo**: testar datas iguais/retrocedendo sem relógio global; domínio sem chamada à infraestrutura.
**Alternativas**: DateTime.Now fixa dependência de fuso e torna testes dependentes do relógio.
**Fonte**: [TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider?view=net-8.0).

## R5 — Transição e memória histórica

**Decisão**: janela sem escritores antigos, copiar saldo como referência e marcar histórico parcial; tabela inicia vazia.
**Motivo**: o saldo atual não contém informação para reconstruir operações passadas. Preparação só pode ocorrer com todas as execuções que escrevem no destino paradas.
**Alternativas**: inventar depósito inicial distorce histórico; manter versão003 escrevendo após a migração cria saldo sem registro. Não suportar implantação simultânea entre versões nesta fase.
**Base**: spec US3-AC01/02 e EC-04. A política é operacional; não pretende bloquear SQL administrativo.

## R6 — Estrutura e testes

**Decisão**: preservar os cinco projetos, acrescentar entidade imutável de movimento, serviço de leitura e DTOs. Reutilizar SQL de teste isolado e suite visual.
**Motivo**: atende domínio independente sem camada genérica adicional. Inserir falha entre os salvamentos e testar leitura externa do rollback prova o requisito principal.
**Alternativas**: event sourcing/histórico em memória da Conta ampliam escopo e carregamento sem necessidade.

Todas as decisões técnicas resolvidas; nenhuma instalação, migration aplicada ou implementação de extrato foi feita nesta etapa.

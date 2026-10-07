# Pesquisa — Listagem e seleção de contas

**Data**:2026-10-02. Pesquisa concluída; implementação validada, com correção empírica do limite Unicode registrada ao final. Fontes oficiais consultadas e revisão delegada conforme speckit-plan. Decisões são inferências para este projeto.

## R1 — Paginação

**Decisão**: página numérica,20 itens, ordenação Titular sob collation explícita +Id, Skip/Take21.
**Motivo**: spec garante estabilidade apenas sem novas inclusões; não exige a posição congelada004. Retornar link seguinte preservando termo.
**Alternativas**: keyset/cursor melhora páginas avançadas e inclusões concorrentes, mas adiciona comparação de chaves/âncoras desnecessária ao escopo atual. Offset tem custo crescente e pode deslocar resultados sob inclusão; isso será documentado, não ocultado.
**Fonte**: [paginação EF](https://learn.microsoft.com/en-us/ef/core/querying/pagination).

## R2 — Busca literal, collation e titulares longos

**Decisão**: CHARINDEX parametrizado via FromSqlInterpolated; Latin1_General_100_CI_AI_SC somente na consulta, inclusive ordenação. Trim no termo, sem mexer nos espaços internos ou dados armazenados.
**Motivo**: literalidade de pontuação e equivalência de caixa/acentos, mantendo nvarchar(max).
**Alternativas**: Contains parametrizado no EF8.0.31 escapa curingas corretamente, mas traduz para LIKE; o padrão escapado encontra limite de8000bytes antes do limite de caracteres escolhido. Lower/normalização em memória pode divergir da comparação SQL ou exigir carregar todas as contas. Alterar collation de coluna/banco ou criar coluna de busca exigiria mudança persistente injustificada aqui.
**Limites técnicos**: O ensaio local com CHARINDEX em nvarchar(max) produziu erro8152 para5001 unidades UTF-16;4000 passaram. Portanto o limite efetivo Unicode validado é4000 unidades UTF-16, sem NUL. Validar conservadoramente até4000 unidades UTF-16 após Trim, sem NUL; não truncar. Transporte HTTP pode impor teto de URL menor. Titular não ganha limite novo.
**Fontes**: [CHARINDEX](https://learn.microsoft.com/en-us/sql/t-sql/functions/charindex-transact-sql), [collations EF](https://learn.microsoft.com/en-us/ef/core/miscellaneous/collations-and-case-sensitivity), [SQL parametrizado EF](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries), [tradutor EF8.0.31](https://raw.githubusercontent.com/dotnet/efcore/v8.0.31/src/EFCore.SqlServer/Query/Internal/SqlServerSqlTranslatingExpressionVisitor.cs).

## R3 — Correspondência depois de criar

**Decisão**: verificarId opcional na mesma consulta; metadado de correspondência calculado pelo mesmo filtro SQL.
**Motivo**: ausência da conta na primeira página não prova que ela está fora do filtro. O navegador não deve replicar semântica de collation.
**Alternativas**: adicionar endpoint exclusivo é dispensável; incluir conta fora da página viola ordenação/tamanho; limpar filtro viola EC-05.
**Base**: spec US1-AC04 e EC-05; uma consulta extra AnyAsync somente quando solicitada, sem contar todas as contas.

## R4 — Estado visual independente

**Decisão**: versões/cancelamento independentes de lista e seleção; escrita não cancelável por navegação. Bloqueios por ação, em lugar da fotografia global de botões.
**Motivo**: app.js atual bloqueia todos os botões durante extrato e enviar não possui proteção de versão para saldo. Abrir A→B exige tratar também catch/finally e botões dinâmicos.
**Alternativas**: somente abortar fetch não elimina respostas já resolvidas; bloquear toda seleção até terminar leitura impede o cenário solicitado.
**Base**: inspeção de app.js004, US2-AC04, US3-AC03/04 e EC-07.

## R5 — Reuso e testes

**Decisão**: serviço de consulta em Infrastructure e DTOs na API, sem domínio/migration/pacotes novos; dinheiro usa os conversores existentes. Preservar291 testes e ajustar preparação dos mocks visuais ao GET inicial/seleção confirmada.
**Motivo**: capacidade nova é descoberta de contas, não nova regra financeira. Testes SQL e navegador comprovam os comportamentos que domínio isolado não cobre.
**Base**: constituição e implementação004. Não há pendências de desenho.

## Correção empírica durante implementação

A documentação de CHARINDEX menciona8000 caracteres, mas o ensaio com REPLICATE(CAST(N'ç' AS nvarchar(max)),5001) falhou com SQL8152;4000 foram aceitos. O planejamento original confundia o limite divulgado com a capacidade Unicode observada. Contrato e leitor foram corrigidos para4000 unidades UTF-16 após Trim, retornando400 acima da faixa. Nomes com mais de5000 caracteres continuam integrais e localizáveis por trechos de até4000; não há truncamento de entrada nem migration. Optou-se por limite explícito em vez de busca segmentada complexa.

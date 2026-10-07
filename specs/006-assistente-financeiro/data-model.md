# Modelo de dados — Assistente financeiro pessoal

**Estado**: modelo inicial implementado; migrations pessoais aplicadas e validadas conforme validation.md. Domínio novo, sem herança de Conta.

## Entidades e armazenamento

| Entidade | Campos e regras principais |
| --- | --- |
| UsuarioIdentity | Guid, email único normalizado, hash/stamp geridos pelo Identity; sem senha em domínio ou DTO |
| Pessoa | Id igual ao UserId, NomeExibicao1..100 após Trim; perfil criado ao concluir cadastro |
| Instalacao | Id Guid gerado no celular, PessoaId, ativa, origens autorizadas e instante de consentimento; ID do aparelho não autentica sozinho |
| Observacao | PessoaId, InstalacaoId, EventoId, banco/pacote, primeiroRecebimento DateTimeOffset, dataLocalRecebimento DateOnly, offset, parser/versão, HMAC do conteúdo, estado e motivo |
| MovimentacaoPessoal | Id Guid, PessoaId, ObservacaoId, entrada/saida, Valor decimal, BRL, Data DateOnly, ProcedenciaData, Confirmacao, Situacao, Categoria, Fonte, Descricao, rowversion |
| AutorizacaoAnalise | PessoaId, habilitada, versão da finalidade, data de concessão/revogação |
| FilaLocal | PessoaId, InstalacaoId, EventoId, payload cifrado, status, tentativas/próxima tentativa e primeiroRecebimento imutável |

Observacao pode produzir no máximo uma MovimentacaoPessoal. FK composta inclui PessoaId para
impedir vínculo cruzado. Chave única de observação (PessoaId,InstalacaoId,EventoId).
Dados monetários incompletos ficam no candidato/observação; não criar entidade confirmada inválida.

Categoria inicialmente é código fixo: alimentacao, moradia, transporte, saude, lazer, educacao,
compras, servicos, remuneracao, outras, nao_identificada. Fonte é texto opcional1..200;
Fonte é normalizada por Trim; agrupamento e filtro usam igualdade ordinal, preservando caixa/acentos.
Ausência de fonte é representada por null e consultada por semFonte=true.
descrição até500. Não confundir fonte declarada na mensagem com titularidade bancária autenticada.
Categoria não identificada não impede inclusão automática de valor/direção/data válidos.

## Invariantes

- Toda mutação exige pessoa autenticada e proprietária; PessoaId não é aceito como autoridade em payload.
- Valor >0, BRL, múltiplo exato de0.01 representável em decimal; sem saldo agregado mutável.
- Persistência ValorInteiro decimal(29,0) e ValorCentavos tinyint0..99, com reconstrução exata.
- Data existente inválida/ambígua mantém pendência. Ausência usa data local do primeiro recebimento;
  estimada é procedência, não erro. Upload/reenvio não muda data.
- Confirmacao=automatica ou pessoa. ProcedenciaData=notificacao, estimada_recebimento ou pessoa.
- Corrigir valida todos os campos antes de mudar estado; altera apenas registro existente e sua versão.
- rowversion no armazenamento vira ETag; ausência de If-Match428, versão antiga412.
- Registro excluído não é contado; tombstone de evento impede reimportação pelo mesmo EventoId.
- Soma que excede capacidade ou perde precisão retorna erro, nunca total arredondado.

## Estados e transições

Observacao: recebida → ignorada (não financeira) / pendente. Resolução persiste o estado
confirmada, descartada, expirada ou excluida conforme o contrato HTTP; não há um valor literal resolvida.
Movimentacao: confirmada automaticamente ou por revisão; correção mantém confirmada;
exclusão remove dados descritivos/financeiros, preservando apenas tombstone separado.
Pendente → confirmada após validação humana; pendente → descartada; pendente → expirada após30dias.
Reprocessar parser não altera automaticamente registros já confirmados, corrigidos ou descartados.
Mudança de conteúdo da mesma notificação Android produz revisão vinculada, não crédito/débito extra automático.

Fila: pendente → enviando → reconhecida; falha transitória volta a pendente.
Falha definitiva → erro visível. Logout pausa a fila original; login de outra pessoa não a envia.
Reconhecimento só remove payload local após commit confirmado do servidor.

## Retenção e consistência

Texto bruto necessário à revisão permanece cifrado no servidor até resolver ou expirar em30dias;
em resolução é apagado na mesma transação, mantendo apenas campos necessários e versão do parser.
No cliente, apagar após reconhecimento. Backups privados e logs não devem reter esse texto.
HMAC usa chave de aplicação persistida fora do banco; não imprimir hashes/tokens/textos em logs.
Tombstone mínimo guarda identidade da importação e HMAC, sem valor/nome/texto de compra.
Expiração é manutenção server-side e também validada ao abrir/revisar candidato.

Correção de data muda participação em resumos; consulta é calculada a partir do estado atual.
Não persistir histórico de prompts/análises no MVP. Resposta de análise carrega generatedAt e
referências/versões; app invalida ao editar registros e servidor detecta mudança durante geração.

## Migração planejada

AssistenteDbContext inclui Identity/perfil e entidades pessoais em catálogo FinanceAssistente.
Migrations próprias em Infrastructure/Assistente/Migrations. FinanceDbContext e suas migrations
permanecem para o laboratório. Testes provam que migrar catálogo novo não altera FinanceEstudos.
Não aplicar migration na abertura automática do app; comando explícito com contexto e conexão corretos.

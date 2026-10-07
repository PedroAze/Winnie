# Contrato HTTP e visual — Listagem de contas

**Status**: implementado e validado; ver ../validation.md.

## GET /api/contas

Coexiste com POST /api/contas. Não muda rotas existentes.

Parâmetros opcionais, nomes exatos e no máximo uma ocorrência cada:

| Parâmetro | Regra |
| --- | --- |
| busca | Ausente/vazio/espaços: sem filtro. Aplicar Trim. Até4000 unidades UTF-16 depois de Trim; rejeitar NUL e excesso sem truncar |
| pagina | Ausente:1. Se presente, somente dígitos ASCII, valor1..107374183; zeros à esquerda aceitos e normalizados. Vazio, sinal, negativo, fração ou overflow inválidos |
| verificarId | GUID formatoD não vazio; opcional, para informar se uma conta corresponde à busca, mesmo fora desta página |

Parâmetros desconhecidos, duplicados ou inválidos →400 parametro_listagem_invalido. Validar toda query antes de consultar banco. Não aceitar tamanho, cursor ou parâmetros do extrato. Página válida além do fim →200 com lista vazia; não404. Paginação é independente do termo: pagina2 com outra busca significa segunda página dessa nova busca.

Busca literal de trecho sob Latin1_General_100_CI_AI_SC: “ana” encontra Ana/Mariana, “JOAO” encontra João; espaços internos permanecem, %, _, [ e barra não são curingas. Termo é parâmetro SQL. HTTP pode rejeitar URL excessiva antes da aplicação; não ampliar limite de servidor nesta entrega.

## Resposta200

- busca: termo após Trim, ou string vazia.
- pagina: inteiro solicitado normalizado.
- contas:0..20 objetos ContaResponse existentes {id,titular,saldo,moeda}; GUID minúsculo, nome completo, saldo stringF2 e moeda BRL.
- proximaPagina: URL relativa ou null. Preservar busca e verificarId, quando presentes, por codificação apropriada; incrementar página. Sem total obrigatório.
- verificacao: null se não solicitada; caso contrário {id,correspondeBusca}. Conta inexistente →false. Não acrescentar essa conta à lista.

Ordem: titular sob collation citada, depois Id em ordem SQL Server ascendente. Até21 linhas consultadas para decidir continuidade. Não prometer ordem lexical de GUID no navegador. Página máxima com21ª linha →400 parametro_listagem_invalido, sem link fora da faixa.

Listagem não lê extrato, não grava e não constitui fotografia entre requisições. Cache-Control:no-store. Uma atualização do saldo em outra execução pode ser percebida ao abrir a conta ou atualizar a lista.

## Falhas

ProblemDetails usa type=about:blank, status, title, detail e codigo.
-400 parametro_listagem_invalido: query inválida ou limite de navegação.
-503 persistencia_indisponivel: falha operacional classificada como nas etapas anteriores.
-500 erro_interno: corrupção ou falha inesperada; sem retornar parcial nem revelar dados internos.

Falha não equivale a nenhuma conta encontrada. IDs retornados ou verificarId não conferem autenticação.

## Interface

Seção “Contas”, rótulo de ambiente de estudo, campo de busca, Buscar, Limpar, Atualizar e Próxima página (apenas com continuação); listagem inicial automática. Atualizar volta à página1 conservando busca. Limpar remove filtro e volta à página1. Não há navegação anterior obrigatória nesta versão.

Cada linha: titular completo consultável, saldo BRL, identificação abreviada/expandível e botão Abrir. Colisões visíveis de sufixo usam ID completo. Não depender de hover; permitir teclado. Renderizar texto sem interpretação HTML.

Abrir usa ID completo, limpa detalhes antigos e consulta conta e, em seguida ao sucesso, primeira página do extrato automaticamente. A seleção não depende de o item continuar visível na busca. Manual por ID permanece opcional, com a mesma confirmação de seleção.

Durante leitura, permitir escolher outra conta; bloquear movimento até confirmação. Durante escrita/recuperação, bloquear troca/edição de ID e outras escritas. Manter erros de lista, conta e extrato separados. Não repetir escrita em falha parcial.

Após criar: selecionar resultado, atualizar lista página1 com busca vigente e verificarId da conta criada. correspondeBusca=false permite informar que não pertence ao filtro. true com ausência na primeira página significa apenas que está em outra página. Falha não desfaz nem reenvia criação.

Após movimento ou recuperação bem-sucedida: atualizar por ID a linha visível e os detalhes, mantendo a mensagem original em rejeição. Invalidar lista pendente anterior à escrita para impedir saldo antigo sobreposto. Extrato continua seguindo a política004.

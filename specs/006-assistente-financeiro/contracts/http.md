# Contratos HTTP planejados

**Base**: /api/assistente. Implementados: identidade, perfil, pendencias e detalhe/edicao/exclusao de movimentacoes.
Implementacao inicial adicional: instalacoes/origens e observacoes (somente revisao manual).
Planejados: parsers homologados, listagem geral, resumo e IA.
A migration pessoal manual e o envio SMTP exigem configuracao; ver quickstart.md.
JSON UTF-8; nomes camelCase; datas ISO8601; dinheiro string decimal invariável, saída F2.
Todas as rotas pessoais exigem bearer do Identity e stamp vigente. PessoaId vem das claims.
Cache-Control:no-store. Sem cookies no cliente Android. HTTPS para dados pessoais.

## Identidade

Mapear Identity sob /api/assistente/auth: register, login?useCookies=false, refresh,
confirmEmail, resendConfirmationEmail, forgotPassword, resetPassword e manage conforme Identity8.
Request register {email,password}; perfil por PUT /perfil {nomeExibicao}, obrigatório antes de capturar.
Tokens proprietários: tokenType, accessToken, expiresIn, refreshToken; não prometer JWT.
Logout: POST /auth/logout,204 após atualizar stamp; validação adicional em todas as rotas
nega tokens antigos. Comportamento online encerra todas as sessões. Offline encerra acesso local,
pausa coleta/envio e informa que revogação remota ainda não foi confirmada.
Credenciais inválidas não revelam existência de email. Rate limit5 tentativas/min/IP/rota de identidade e lockout
Identity após5 falhas/5min, verificados em teste. Recuperação nunca retorna código no corpo.

## Recursos

| Método/rota | Entrada | Resultado |
| --- | --- | --- |
| GET /perfil | — | Perfil próprio200; sem perfil404 |
| PUT /perfil | nomeExibicao |200 perfil;400 inválido |
| PUT /instalacoes/{id} | origens habilitadas, capturaAtiva |200;409 se ID já pertence a outra pessoa, sem revelar proprietário |
| GET /origens | — | Banco, formatos/versões homologados e status; não anunciar suporte não validado |
| POST /observacoes | Envelope abaixo |201 nova;200 reentrega idêntica;409 identidade reutilizada com payload diferente |
| GET /pendencias | pagina=1 |20 itens e proximaPagina; inclui motivo, dados extraídos e evidência própria necessária |
| GET /pendencias/{id} | — |200+ETag;404 alheia/inexistente;410 expirada |
| POST /pendencias/{id}/confirmacao | Campos financeiros completos; If-Match |200 movimentação;412 conflito;422 valores inválidos |
| DELETE /pendencias/{id} | If-Match |204 descartar/apagar texto, manter tombstone |
| GET /movimentacoes | inicio,fim,categoria?,fonte?,semFonte?,banco?,pagina=1 |20 itens, proximaPagina, ordenação data desc/Id; filtros preservados |
| GET /movimentacoes/{id} | — |200+ETag ou404 |
| PUT /movimentacoes/{id} | Valor/direção/data/categoria/fonte/descrição; If-Match |200 novo estado+ETag; não muda origem nem pessoa |
| DELETE /movimentacoes/{id} | If-Match |204, fora dos totais e sem ressurreição por retry |
| GET /resumo | inicio,fim | Totais, grupos, quantidade, datasEstimadas e coberturaParcial=true |
| PUT /preferencias/analise | habilitada,versaoFinalidade |200; revogação impede novas chamadas |
| POST /analises | inicio,fim,pergunta=maiores_gastos ou origem_entradas |200 análise fundamentada;403 sem consentimento;503 indisponível |
| POST /movimentacoes/{id}/sugestao-categoria | If-Match |200 sugestão+versão sem alterar registro; aplicar por PUT explícito |

Listas vazias200. Intervalo inclusivo inicio<=fim, até366dias por consulta como limite técnico
explícito; pedir janelas menores acima do limite, sem truncar. Página positiva,20 itens,
offset verificado, além-fim vazio; parâmetros desconhecidos/duplicados400.
Filtro fonte: correspondência exata ordinal após Trim, preservando maiúsculas e acentos;1..200 caracteres.
O grupo sem fonte usa semFonte=true, mutuamente exclusivo com fonte. Ambos filtram a listagem
para permitir conferir os registros de cada grupo do resumo; fonte vazia ou combinação inválida retorna400.

Formato monetário recebido é string com ponto, sem expoente/milhar; valor negativo/zero422.
A data corrigida sempre passa a procedência pessoa, mesmo quando igual à estimada anterior.

## Envelope de observação

Campos: eventoId Guid, instalacaoId Guid, banco (nubank/itau/bradesco), pacote,
chaveNotificacao, postTime, primeiroRecebimento (offset ISO8601),
dataLocalRecebimento (YYYY-MM-DD), titulo, texto e eventual eventoRelacionadoId.
Data local deve corresponder ao primeiroRecebimento/offset fornecidos, nunca ao relógio do servidor.
Campo obrigatório ausente ou inconsistente400. Evento relacionado só pode pertencer à mesma pessoa
e instalação. Body32KiB; titulo256 e texto12000 unidades UTF-16; ultrapassagem413, sem truncar.
Mensagem reconhecidamente não financeira é ignorada e seu texto eliminado.

A resposta contém eventoId, estado (ignorada/pendente/confirmada/descartada/expirada/excluida),
movimentacaoId quando aplicável, modoConfirmacao, procedenciaData e motivos de pendência.
Banco/pacote precisa pertencer ao catálogo validado e autorizado na instalação.
Cliente não escolhe estado confirmado ou versão do parser. O servidor revalida os dados.
Idempotência transacional pela chave composta; igualdade pelo HMAC do envelope normalizado
sem campos transitórios de transporte. Falha antes do commit permite repetir; após commit retorna
o resultado já existente. Conflito de unicidade é tratado como reentrega, não500.

## Representação e erros

Movimentação: id, banco, tipo, valor, moeda, data, procedenciaData, modoConfirmacao,
categoria, fonte, descricao, versao. Pendências não fingem possuir valor/direção conhecidos.
Resumo: entradas, despesas, diferenca (strings), grupos com IDs consultáveis,
quantidade e datasEstimadas. Não usar propriedade saldo.

ProblemDetails para rotas próprias: status,title,detail,codigo,correlationId; sem SQL/texto bruto.
400 entrada_invalida;401 autenticação;403 analise_nao_autorizada;
404 recurso_nao_encontrado;409 evento_conflitante;410 pendencia_expirada;
412 versao_desatualizada;413 observacao_excessiva;422 valor_invalido/precisao_invalida/capacidade_excedida;
428 versao_obrigatoria;429 limite_solicitacoes com Retry-After;503 dependencia_indisponivel.
Identity mantém seu formato nativo de validação, adaptado na UI; não alegar que todas suas rotas
já devolvem o mesmo codigo das rotas próprias.

## Análise com IA

Servidor obtém snapshot próprio e calcula totais exatos. Saída do provedor tem schema fechado:
IDs de grupos/registros autorizados, códigos de observação e categoria sugerida opcional.
Rejeitar IDs fora do conjunto, campos extras e sugestões fora das categorias.
Não publicar números gerados pelo modelo; servidor os lê dos grupos calculados.
Resposta pública: pergunta, periodo, generatedAt, observacoes com referências,
resumo exato, avisoCobertura e versoes. Sem dados suficientes,200 com estado insuficiente.
Recusa/timeout/schema inválido503, sem substituir por narrativa inventada.
Se dados mudarem durante geração,409 dados_alterados e pedir nova consulta.
Limite de projeção100 registros para sugestões contextuais e50 grupos para análise; acima disso,
retornar422 periodo_amplo solicitando reduzir período, nunca omitir registros silenciosamente.

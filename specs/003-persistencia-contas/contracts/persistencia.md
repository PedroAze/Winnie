# Contrato — Contas persistentes

Complementa [contrato HTTP anterior](../../002-contas-api/contracts/http.md). Mantém rotas, corpos, Location, strings monetárias, status de sucesso e erros de negócio. Substitui a perda ao reiniciar por recuperação do mesmo banco.

## Operações e precedência

POST /api/contas; GET /api/contas/{id}; POST /api/contas/{id}/depositos; POST /api/contas/{id}/saques.

Ordem: mídia/JSON/campos/gramática → formato ID → buscar e validar estado armazenado → conversão exata do valor → regras → gravação confirmada → resposta. Criação valida titular antes de acessar banco. Falha ao buscar impede concluir inexistência ou regra de saldo: retorna erro operacional, nunca404 presumido.

## Erros adicionais

Mesmo application/problem+json com type=about:blank, title, status, detail e codigo.

| HTTP | codigo | Uso |
| --- | --- | --- |
| 503 | persistencia_indisponivel | Falha de conexão, timeout ou operação SQL que não pôde ser concluída normalmente |
| 503 | concorrencia_persistente | Cinco tentativas com conflitos de rowversion comprovados |
| 500 | erro_interno | Estado armazenado inválido, mapeamento incorreto, estrutura ausente/incompatível ou falha inesperada |

Classificar indisponibilidade por tipos/códigos conhecidos, sem tratar todo DbUpdateException como503. Erros de integridade/mapeamento inesperados permanecem500. Nunca transformar falha operacional em saldo_insuficiente.

Detail de falha operacional: “Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.” Não afirmar que nada foi gravado quando confirmação for incerta. Sem Retry-After incentivando reenvio de POST, sem retry automático da página.

Configuração ausente/inválida impede inicialização com diagnóstico local sem segredos. Startup não executa migrations. Configuração válida com banco indisponível permite página abrir; operações falham claramente. Log não inclui connection string nem parâmetros com dados sensíveis.

## Persistência e página

Conta criada é consultável após reinício e em outra instância ligada ao mesmo banco. Homônimos continuam independentes por ID. A resposta representa o estado confirmado pela operação; outra operação posterior pode mudá-lo antes do próximo GET.

Página mantém entradas e botões, substitui aviso temporário por “As contas são salvas no banco de dados e permanecem após reiniciar a API.” Exibe erro503/500, limpa informação antiga ao iniciar solicitação e mantém botões desabilitados enquanto aguarda. Não coloca senha, servidor ou detalhes SQL na interface.

Atualizar quickstart001 com ponte para003 e guia002 com indicação de etapa histórica. Nos contratos antigos, registrar substituição com link sem apagar o histórico.

## Ajuste da interface — 2026-10-02

Após rejeição de movimento por valor inválido (400), saldo insuficiente (409) ou capacidade/precisão (422), a página realiza uma única consulta da conta originalmente solicitada. Preserva status, detalhe e resposta da rejeição e exibe saldo/titular recuperados. Botões permanecem desabilitados até a consulta terminar. Se essa consulta falhar ou retornar conteúdo inválido, o saldo fica indisponível e a mensagem original recebe orientação de consulta manual. Falhas500/503, conta inexistente e falhas de transporte não provocam consulta automática nem repetição de movimento. A limpeza no início da solicitação continua impedindo exibição de saldo antigo como confirmado.

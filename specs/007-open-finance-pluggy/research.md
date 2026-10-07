# Pesquisa: Open Finance pelo Meu Pluggy

## Decisões

### Autenticação server-side por API Key temporária

**Decisão**: usar `client_id` e `client_secret` somente no backend para chamar `POST /auth`
e obter uma API Key temporária mantida em memória.

**Racional**: a Pluggy separa API Key, destinada a chamadas server-side, de Connect Token,
destinado ao widget cliente. O Android não deve receber segredo ou chave de acesso amplo.

**Alternativas**: enviar a API Key ao Android (rejeitada por exposição); Connect Token
(rejeitado porque esta etapa consulta autorizações já existentes).

### Item como conexão externa

**Decisão**: representar cada Item retornado pela Pluggy como conexão de uma pessoa,
preservando identificador externo, instituição, estado e atualização.

**Racional**: a documentação define Item como a conexão com um conector e a entrada dos
produtos coletados. Isso permite rastrear reconexão e deduplicar sem usar valor/data.

### Sincronização inicial sem webhook

**Decisão**: sincronização manual e paginada; webhooks e agenda ficam para fase posterior.

**Racional**: reduz o escopo e permite testar contratos e deduplicação. A documentação
indica que o endpoint antigo de transações está depreciado em favor do v2 com cursor.

### Falha parcial e campos pessoais

**Decisão**: registrar resultado/horários de cada tentativa, preservar último sucesso e
separar campos vindos da fonte de categoria, descrição e revisão editadas pela pessoa.

**Racional**: disponibilidade e dados variam por instituição; ausência não é saldo zero e
uma nova sincronização não deve apagar decisões pessoais.

## Fontes consultadas

- Documentação Pluggy sobre autenticação, API Key e Connect Token.
- Documentação Pluggy sobre Item e produtos coletados.
- Documentação Pluggy sobre contas e transações v2 paginadas.
- `docs/avaliacao-open-finance.md` e código atual do Assistente.

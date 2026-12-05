# Especificação: enriquecimento opcional por CNPJ

## Objetivo

Melhorar a identificação e a sugestão de categoria de movimentações importadas quando a descrição já contém um CNPJ válido, sem enviar descrições, valores, contas ou dados pessoais a serviços externos.

## Requisitos confirmados

- A pessoa pode solicitar o enriquecimento das suas movimentações ainda sem identificação de estabelecimento.
- O sistema extrai somente CNPJ válido presente na descrição importada.
- Para cada CNPJ, consulta dados cadastrais públicos e usa nome empresarial e atividade econômica apenas como sugestão de identificação e categoria.
- A escolha manual de categoria da pessoa nunca é substituída.
- Falha, indisponibilidade ou ausência de CNPJ não pode impedir a consulta do histórico nem alterar dados financeiros importados.
- O resultado deve indicar que é uma sugestão, revisável no detalhe.

## Histórias e critérios de aceite

### US1 — Identificar estabelecimento (P1)

Como pessoa autenticada, quero enriquecer uma movimentação que contenha CNPJ para reconhecer melhor o estabelecimento.

1. Dado um lançamento com CNPJ válido na descrição, quando solicito enriquecimento, então vejo o nome público do estabelecimento quando a consulta for bem-sucedida.
2. Dado um lançamento sem CNPJ válido, quando solicito enriquecimento, então ele permanece inalterado e o processamento continua para os demais lançamentos.
3. Dado CNPJ inválido, inexistente ou serviço indisponível, então não há gravação parcial e a tela continua utilizável.

### US2 — Receber categoria sugerida (P1)

Como pessoa autenticada, quero receber uma sugestão baseada na atividade pública do estabelecimento para revisar gastos mais rapidamente.

1. Dado um estabelecimento enriquecido com atividade conhecida, quando houver mapeamento seguro, então o sistema propõe categoria e permite revisão.
2. Dado categoria definida manualmente, quando uma sugestão posterior for processada, então a categoria manual é preservada.

## Limites e premissas

- A primeira versão consulta apenas CNPJ que esteja explicitamente presente na descrição; não tenta adivinhar CNPJ pelo nome.
- A fonte inicial é a BrasilAPI, que fornece consulta pública de CNPJ; indisponibilidade é comportamento esperado.
- Não há classificação garantida: CNAE não determina necessariamente o item comprado.

## Critérios de sucesso

- Movimentações com CNPJ válido e consulta bem-sucedida exibem identificação sem expor informações bancárias à fonte externa.
- 100% das categorias manuais permanecem inalteradas após enriquecimento.
- Indisponibilidade externa resulta em mensagem clara e não bloqueia o histórico.

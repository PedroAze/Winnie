# Especificação: Conexão Open Finance pelo Meu Pluggy

**Branch**: master mantida; diretório da funcionalidade independente da branch.
**Criada em**: 2026-10-06.
**Status**: Draft
**Entrada**: conectar as autorizações pessoais do Meu Pluggy ao assistente financeiro,
consultar Nubank, Itaú e Bradesco e importar informações somente para leitura.

## Escopo

Esta funcionalidade permite que a pessoa use as conexões que já autorizou no Meu Pluggy
dentro do assistente. A primeira versão consulta contas e transações disponibilizadas pelo
provedor e registra sua procedência para futura revisão. Ela não movimenta dinheiro, não
altera dados no banco e não promete atualização em tempo real.

Ficam fora desta etapa: investimentos, empréstimos, pagamentos, transferências, criação de
conexões bancárias fora do Meu Pluggy, uso por terceiros, publicação na internet e resumos
financeiros completos.

## Cenários de usuário e validação

### US1 — Consultar minhas conexões autorizadas (P1)

Como pessoa autenticada, quero ver as conexões do Meu Pluggy disponíveis para o assistente,
para confirmar quais bancos podem ser consultados.

**Por que essa prioridade**: sem confirmar a autorização e a origem, nenhuma sincronização
deve começar.

**Validação independente**: uma pessoa com conexões de teste ou reais no Meu Pluggy consulta
a tela e confere que Nubank, Itaú e Bradesco aparecem com estado e última atualização, sem
expor credenciais ou dados de outra pessoa.

**Critérios de aceite**:

1. Dada uma pessoa autenticada com conexões autorizadas, ao consultar suas conexões, o
   assistente mostra cada conexão disponível, seu banco/provedor, estado e última atualização
   conhecida.
2. Dada uma pessoa sem conexão disponível, o assistente informa que nenhuma conexão foi
   encontrada e orienta a concluir a autorização no Meu Pluggy.
3. Dadas duas pessoas com conexões diferentes, cada pessoa vê somente suas próprias conexões.
4. Quando o provedor estiver indisponível ou a autorização expirar, o assistente informa que
   a consulta não foi concluída e preserva os dados locais já existentes.

### US2 — Sincronizar contas e transações em modo somente leitura (P1)

Como pessoa, quero solicitar a atualização das informações autorizadas, para trazer ao
assistente um histórico bancário sem executar qualquer operação na instituição financeira.

**Por que essa prioridade**: transforma a autorização já concedida em dados úteis para
conferência, sem misturar o recurso com operações bancárias.

**Validação independente**: uma conexão autorizada com dados de exemplo é sincronizada e a
pessoa consegue conferir as contas, transações, período e origem informados.

**Critérios de aceite**:

1. Dada uma conexão autorizada, ao solicitar sincronização, o assistente importa somente
   dados de consulta que o provedor disponibiliza e informa o horário da tentativa e do
   último sucesso.
2. A sincronização não cria pagamentos, transferências, alterações de limite, alterações de
   cadastro ou qualquer outra operação na instituição financeira.
3. Se o provedor retornar contas ou transações incompletas, a sincronização informa o estado
   parcial e não transforma ausência de dados em saldo zero.
4. Se uma conexão falhar, outras conexões autorizadas continuam disponíveis e os dados
   previamente importados da conexão com falha não são apagados.
5. A pessoa consegue identificar que os dados vieram do Open Finance, qual instituição os
   forneceu e quando foram atualizados.

### US3 — Evitar duplicidade e preservar a origem (P1)

Como pessoa, quero sincronizar mais de uma vez sem duplicar transações ou perder correções
feitas no assistente.

**Por que essa prioridade**: atualizações repetidas são esperadas e duplicidades distorcem
qualquer análise financeira.

**Validação independente**: sincronizar o mesmo período duas vezes mantém a mesma quantidade
de transações; uma nova transação é adicionada uma única vez e uma atualização do provedor
não apaga uma categoria ou descrição editada pela pessoa.

**Critérios de aceite**:

1. Repetir uma sincronização com a mesma transação externa não cria uma segunda transação
   local.
2. Duas transações externas diferentes com o mesmo valor, data e descrição não são fundidas
   apenas por semelhança.
3. A transação local mantém o identificador da conexão, da conta e da transação externa
   necessários para rastrear sua origem.
4. Atualizações do provedor alteram somente campos de origem que ainda não foram editados
   pela pessoa; campos pessoais, como categoria e descrição, são preservados.
5. Uma transação de cartão e um pagamento da respectiva fatura não são somados como duas
   despesas automaticamente quando a relação for identificável; casos não identificáveis
   ficam sinalizados para revisão.

### US4 — Revisar o que foi importado antes de usar nos resumos (P2)

Como pessoa, quero revisar dados importados e distinguir registros bancários de observações
de notificações, para evitar totais duplicados ou interpretações indevidas.

**Por que essa prioridade**: dados externos podem ter estados, estornos e relacionamentos
que não devem ser tratados como uma despesa simples.

**Validação independente**: uma sincronização com entradas, saídas, transferências e
estornos permite conferir estado, origem e ação de revisão de cada registro.

**Critérios de aceite**:

1. Registros importados ficam identificados como candidatos de origem Open Finance até a
   regra de confirmação definida pelo assistente ser aplicada.
2. Transferências entre contas próprias não são apresentadas automaticamente como receita
   ou despesa.
3. Estornos, transações pendentes e transações removidas pelo provedor são apresentados
   com estado explícito e não são tratados como confirmação simples sem revisão.
4. Uma transação importada e uma observação de notificação sobre o mesmo fato não aumentam
   os totais duas vezes sem uma decisão de conciliação.
5. Totais do assistente continuam sendo totais dos registros disponíveis e confirmados, não
   saldo oficial da instituição financeira.

## Casos de borda

- A conta do Meu Pluggy existe, mas nenhuma conexão foi vinculada à aplicação.
- Uma das três instituições está autorizada, mas temporariamente indisponível.
- A conexão exige nova autorização ou foi revogada.
- O provedor retorna paginação, histórico vazio, transação pendente, estorno ou valor
  incompatível com a precisão monetária aceita pelo assistente.
- A mesma transação aparece em uma sincronização repetida ou em duas fontes diferentes.
- A sincronização é interrompida depois de importar parte dos dados.
- A pessoa troca de usuário no aparelho enquanto há sincronização ou dados pendentes.
- O provedor altera ou deixa de fornecer o identificador externo de uma transação.
- A instituição fornece cartão e conta corrente relacionados, criando risco de duplicidade
  entre compra e pagamento de fatura.
- A API do provedor responde lentamente, retorna erro de autorização ou fica indisponível.

## Requisitos

### Requisitos funcionais

- **FR-001**: O sistema DEVE permitir que uma pessoa autenticada consulte apenas as
  conexões Open Finance autorizadas para sua própria identidade.
- **FR-002**: O sistema DEVE apresentar instituição, estado, conexão e última atualização
  conhecida sem exibir segredos do provedor.
- **FR-003**: O sistema DEVE permitir solicitar sincronização somente de dados de consulta
  disponibilizados pelo Meu Pluggy.
- **FR-004**: O sistema NÃO DEVE executar operações financeiras ou alterar dados na
  instituição conectada.
- **FR-005**: O sistema DEVE registrar a tentativa, o resultado, o período consultado e a
  última sincronização bem-sucedida de cada conexão.
- **FR-006**: O sistema DEVE preservar dados locais anteriores quando uma sincronização
  falhar ou retornar dados parciais.
- **FR-007**: O sistema DEVE identificar instituição, conexão, conta, transação externa e
  origem Open Finance dos dados importados.
- **FR-008**: O sistema DEVE impedir duplicidade usando identificadores externos estáveis e
  contexto da conexão, sem fundir registros apenas por valor, data ou descrição.
- **FR-009**: O sistema DEVE preservar campos editados pela pessoa durante atualizações
  posteriores do provedor.
- **FR-010**: O sistema DEVE distinguir transações pendentes, efetivadas, estornadas,
  removidas e transferências quando essa informação estiver disponível.
- **FR-011**: O sistema DEVE manter separados os dados importados do Open Finance e as
  observações capturadas de notificações, permitindo conciliação posterior.
- **FR-012**: O sistema DEVE exigir revisão para relações ambíguas entre compra, pagamento de
  fatura, transferência própria, estorno ou observação duplicada.
- **FR-013**: O sistema DEVE comunicar indisponibilidade, autorização expirada e ausência
  de conexões com mensagens acionáveis, sem expor detalhes sensíveis do fornecedor.
- **FR-014**: O sistema DEVE manter o isolamento de dados entre pessoas em consultas,
  sincronizações, erros e registros persistidos.
- **FR-015**: O sistema DEVE informar que os totais do assistente não representam saldo
  oficial nem atualização em tempo real da instituição.
- **FR-016**: O sistema DEVE manter credenciais e tokens de integração fora do aplicativo
  cliente, fora do controle de versão e fora das mensagens exibidas à pessoa.

### Entidades principais

- **Conexão Open Finance**: autorização de uma pessoa para consultar uma instituição por
  meio do Meu Pluggy; possui provedor, identificador externo, estado e atualização.
- **Conta externa**: conta ou cartão disponibilizado por uma conexão; possui identificador
  externo, instituição, tipo e metadados de atualização.
- **Transação externa**: movimentação fornecida para consulta; possui identificador externo,
  conta, valor decimal, moeda, data, estado, descrição e origem.
- **Sincronização**: tentativa de consulta de uma conexão; registra início, término,
  resultado, período e falhas sem apagar o último sucesso.
- **Campo pessoal**: categoria, descrição ou decisão de revisão atribuída pela pessoa e
  preservada contra sobrescrita automática da fonte externa.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: Em uma conexão disponível, a pessoa consegue visualizar instituição, estado e
  última atualização em até 30 segundos após solicitar a consulta.
- **SC-002**: Em uma sincronização repetida do mesmo conjunto de dados, 100% das transações
  externas permanecem representadas uma única vez.
- **SC-003**: Em um teste com três instituições autorizadas, pelo menos 95% das conexões
  disponíveis são exibidas com origem e estado corretos; indisponibilidades são sinalizadas.
- **SC-004**: Nenhuma operação de escrita financeira é realizada nas instituições durante
  os testes de sincronização somente leitura.
- **SC-005**: Em 100% dos testes com duas pessoas, uma pessoa não consegue visualizar ou
  alterar conexões, contas ou transações da outra.
- **SC-006**: Em 100% dos testes de atualização, categorias e descrições editadas pela
  pessoa permanecem intactas após nova sincronização.
- **SC-007**: Em 100% dos testes com falha parcial, os dados do último sucesso permanecem
  consultáveis e a falha é comunicada sem apagar registros.
- **SC-008**: Uma pessoa consegue distinguir, em até dois minutos, registros Open Finance,
  observações de notificação e registros conciliados em uma revisão guiada.

## Suposições

- A pessoa já criou uma conta no Meu Pluggy e autorizou Nubank, Itaú e Bradesco, quando
  disponíveis para seu perfil.
- A aplicação de desenvolvimento possui autorização do conector MeuPluggy para cada banco
  que será consultado.
- A autenticação existente do assistente será reutilizada; não haverá login bancário dentro
  do aplicativo.
- A primeira versão será pessoal, local e somente para leitura, sem suporte a terceiros.
- O provedor pode atualizar dados diariamente ou em outro intervalo próprio; o produto
  exibirá a última atualização conhecida em vez de prometer tempo real.
- O histórico e os estados retornados podem variar por instituição e produto financeiro.
- A precisão monetária seguirá as regras já definidas para o assistente, rejeitando valores
  que não possam ser representados com segurança.
- Testes automatizados usarão respostas fictícias e não conterão dados bancários reais.
- A sincronização inicial será acionada pela pessoa; webhooks, sincronização agendada e
  resumos completos ficam para etapas posteriores.

## Dependências e limites

- Depende de credenciais de desenvolvimento configuradas somente no ambiente local seguro.
- Depende da disponibilidade e dos contratos atuais do Meu Pluggy/Pluggy.
- Depende do modelo existente de pessoa autenticada e isolamento por pessoa.
- Não altera automaticamente o escopo das funcionalidades históricas 001–005.

## Esclarecimento de segurança e completude — 10/10/2026

- A pessoa só pode listar, cadastrar, consultar, sincronizar ou revisar dados de conexões cuja propriedade foi comprovada pelo servidor. Um identificador externo conhecido não é autorização, inclusive quando já havia um vínculo local em versão anterior.
- Conexões antigas sem referência de usuário exigem vínculo administrativo explícito por item. Não presumir que todos os itens das credenciais de integração pertencem ao usuário que fez login.
- Se a comprovação externa estiver indisponível, rejeitar sem cadastrar nem alterar o estado persistido.
- A importação só declara aquela conta completa depois da última página. Falha ou ciclo na paginação preserva os dados persistidos antes da tentativa.
- Critérios adicionais: duas pessoas não compartilham itens; histórico com 25 páginas importa integralmente; repetir não duplica; falhar depois de uma página não grava aquela tentativa.

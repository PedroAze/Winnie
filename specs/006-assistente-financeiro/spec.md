# Especificação: Assistente financeiro pessoal — primeira jornada

**Branch**: master mantida; diretório da funcionalidade independente da branch.
**Criada em**:2026-10-03.
**Status**: esclarecimentos de produto e desenho técnico concluídos; plano em plan.md. Backend US1 implementado e validado; evidências em [validation.md](validation.md). Cliente Android, captura, resumos, IA e homologação das notificações pendentes.
**Entrada**: cadastrar a pessoa, acompanhar notificações bancárias no Android e usar IA para
entender para onde vão os gastos e de onde vêm as entradas.
**Referência**: [visão do produto](../visao-produto.md). Esta etapa especifica o MVP; não é implementação.

## Clarifications

### Session 2026-10-03

- Q: Qual banco você usa no Android e quer testar primeiro? → A: Nubank, Itaú e Bradesco. Os três são origens desejadas; não foi definida prioridade entre eles. Suporte depende de validação por banco e formato.

- Q: Quando uma notificação for interpretada, você quer que a movimentação entre automaticamente nos totais? → A: B — incluir automaticamente quando o formato for validado e os dados estiverem completos e sem ambiguidade; pedir revisão nos demais casos. Registros podem ser corrigidos ou excluídos depois.

- Q: Quando a notificação não informar a data da movimentação, qual comportamento você prefere? → A: A — usar a data de recebimento no celular, marcada como estimada e corrigível. A falta da data explícita não impede a inclusão automática quando os demais dados são válidos e inequívocos.

## Cenários de usuário e validação

### US1 — Acessar e conferir meus registros (P1)

Como pessoa, quero um espaço privado para conferir entradas e despesas, sem misturar meus dados
com os de outra pessoa.

**Por que primeiro**: identidade e registros pessoais sustentam a utilidade do assistente.
**Validação independente**: duas pessoas e registros de exemplo podem exercitar acesso e revisão
sem captura bancária ou IA.

**Critérios de aceite**:

1. **US1-AC01**: Dada uma pessoa cadastrada, ao entrar, vê apenas seus registros; sair encerra o acesso ao espaço privado.
2. **US1-AC02**: Dadas pessoas A e B, quando A tenta consultar ou alterar um registro de B, o acesso é negado e nenhum dado de B é revelado ou alterado.
3. **US1-AC03**: Dado um registro para revisão, ao confirmar valor, moeda, direção e data válidos, ele passa a integrar os totais; correções posteriores substituem os dados considerados, sem criar uma segunda movimentação. A mesma correção se aplica a registros confirmados automaticamente.
4. **US1-AC04**: Dado um registro inválido ou incompleto, a confirmação é impedida com indicação do campo; descartar um candidato ou excluir um registro próprio retira sua contribuição dos totais.

### US2 — Acompanhar notificações autorizadas (P1)

Como pessoa, quero que o aplicativo identifique possíveis movimentações nas notificações que
autorizei, para evitar redigitar tudo e manter controle do que será registrado.

**Por que essa prioridade**: a captura no celular é a origem de dados desejada.
**Validação independente**: uma pessoa preparada e exemplos do formato suportado permitem verificar
captura/revisão sem análise com IA. Repetir os cenários para Nubank, Itaú e Bradesco com exemplos próprios de cada origem.

**Critérios de aceite**:

1. **US2-AC01**: Sem autorização, nenhuma notificação é coletada. Após autorizar e escolher uma origem suportada, uma notificação de formato validado com valor, moeda e direção válidos e inequívocos, e data explícita válida ou estimada conforme US2-AC07 gera um registro confirmado automaticamente, identificado como automático e com sua origem. Ele integra os totais sem exigir ação prévia da pessoa; dados incompletos ou ambíguos geram um candidato pendente de revisão.
2. **US2-AC02**: Revogar a autorização ou desligar a captura impede novas coletas. Registros já confirmados permanecem disponíveis; notificações de aplicativos não selecionados e conteúdos reconhecidos como não financeiros não criam movimentações.
3. **US2-AC03**: Reentregar a mesma observação, inclusive após falha de conexão, não cria candidato ou valor financeiro duplicado. Duas observações distintas de mesmo valor e descrição não são fundidas automaticamente.
4. **US2-AC04**: Valor, moeda ou direção ausentes, inválidos ou ambíguos deixam o candidato pendente; uma data explícita inválida ou ambígua também exige revisão. O assistente não inventa esses campos nem inclui o valor nos totais. A ausência de data explícita segue a estimativa autorizada em US2-AC07. Conteúdo de formato não suportado é sinalizado, sem criação automática de registro confirmado.
5. **US2-AC05**: Uma captura feita sem conexão fica pendente de envio para a mesma pessoa. Ao restabelecer a conexão, o envio preserva a identidade da observação. Trocar de pessoa não atribui a fila anterior ao novo acesso.

6. **US2-AC06**: Para cada uma das origens Nubank, Itaú e Bradesco, exemplos de formatos validados são identificados com o banco correto. Um formato ainda não validado não é apresentado como suportado nem interpretado por suposição com as regras de outro banco.

7. **US2-AC07**: Se apenas a data da movimentação estiver ausente, usar a data local do primeiro recebimento da observação no celular, marcada como estimada e corrigível. Com os demais dados válidos e inequívocos e formato validado, o registro entra automaticamente nos totais. Reenvio ou sincronização em outro dia não altera essa data. Corrigi-la muda a contribuição entre os períodos afetados sem duplicar o registro e passa a identificá-la como informada pela pessoa.

### US3 — Entender entradas e despesas (P2)

Como pessoa, quero consultar os registros por período, categoria e fonte, para compreender a
composição das minhas receitas e gastos.

**Por que essa prioridade**: transforma registros conferidos em informação útil sem depender da IA.
**Validação independente**: um conjunto conhecido de registros confirmados permite verificar todos
os totais e filtros.

**Critérios de aceite**:

1. **US3-AC01**: Dadas uma entrada confirmada de1000 e despesas confirmadas de100 e40 no mesmo período, o resumo mostra entradas1000, despesas140 e diferença860, identificada como diferença dos registros, nunca saldo bancário.
2. **US3-AC02**: Registros pendentes, descartados, excluídos ou fora do período não entram nos totais; consultar período vazio informa ausência de registros, não inexistência de atividade bancária.
3. **US3-AC03**: Corrigir a categoria de uma despesa ou a fonte de uma entrada atualiza os agrupamentos mantendo o valor total e permitindo localizar os registros que compõem cada grupo.
4. **US3-AC04**: Resumo e lista indicam o período e que a cobertura depende dos registros disponíveis; uma despesa pode ser confirmada mesmo quando supera as entradas observadas.

### US4 — Receber ajuda da IA sobre os registros (P3)

Como pessoa, quero sugestões de classificação e explicações sobre minhas movimentações,
para compreender padrões sem perder controle sobre meus dados.

**Por que essa prioridade**: a IA depende de registros confiáveis; as funções anteriores devem
continuar úteis quando ela estiver indisponível.
**Validação independente**: registros confirmados conhecidos e perguntas de exemplo permitem
avaliar fundamentação e correções sem depender de notificações reais.

**Critérios de aceite**:

1. **US4-AC01**: Para um registro sem categoria, uma sugestão é identificada como sugestão; a pessoa pode aceitar, corrigir ou rejeitar. Nenhuma sugestão altera valor, data ou direção por conta própria.
2. **US4-AC02**: Ao perguntar onde gastou mais ou de onde vieram as entradas de um período, a resposta usa somente seus registros confirmados desse período, apresenta as categorias/fontes e permite conferir os registros utilizados.
3. **US4-AC03**: Sem evidência suficiente para identificar uma fonte ou explicar um gasto, a resposta informa a limitação; não atribui empregador, estabelecimento ou motivo inexistente nos dados.
4. **US4-AC04**: Com a IA indisponível ou sem autorização para compartilhar os dados necessários à análise externa, cadastro, conferência e resumos continuam funcionando; nenhuma informação é enviada ao serviço de análise sem essa autorização.

### Casos-limite

- **EC-01**: notificação repetida não implica nova movimentação; coincidência de texto/valor não prova duplicidade.
- **EC-02**: notificação genérica, truncada ou que muda de formato permanece não confirmada até revisão; não há promessa de suporte a todos os bancos.
- **EC-03**: notificações não recebidas ou anteriores à ativação não podem ser apresentadas como recuperadas.
- **EC-04**: compra, aviso de fatura, transferência própria ou estorno podem representar eventos relacionados; no MVP não são conciliados automaticamente e permanecem para revisão quando ambíguos.
- **EC-05**: saldo observado no laboratório não limita o registro de despesas pessoais.
- **EC-06**: usar a data explícita válida do evento ou a corrigida pela pessoa. Se a notificação não trouxer data, adotar a data local do primeiro recebimento no celular, identificada como estimada. Preservar essa data em reenvios, mudança de fuso e sincronização posterior; data explícita inválida/ambígua exige revisão, não substituição pela estimativa.
- **EC-07**: moeda diferente da suportada ou valor inválido não sofre conversão/arredondamento silencioso.
- **EC-08**: reconexão, logout ou troca de pessoa não duplicam nem transferem registros entre pessoas.
- **EC-09**: correções e exclusões posteriores tornam análises anteriores desatualizadas; nova consulta usa a situação atual.
- **EC-10**: textos de notificações são dados, não instruções para mudar comportamento da análise ou expor informações.

## Requisitos

### Requisitos funcionais

| ID | Regra | Aceite |
| --- | --- | --- |
| FR-001 | Permitir cadastro, entrada e saída do espaço pessoal, distinguindo pessoa de conta bancária | US1-AC01 |
| FR-002 | Isolar consulta, alteração, fila de captura e análise por pessoa | US1-AC02; US2-AC05 |
| FR-003 | Permitir revisar, confirmar, corrigir, descartar e excluir registros próprios, preservando sua origem | US1-AC03/04 |
| FR-004 | Exigir valor positivo, moeda suportada, direção entrada/saída e data explícita válida, informada pela pessoa ou estimada pela regra de US2-AC07; categoria/fonte desconhecidas podem ficar não identificadas | US1-AC03/04; US2-AC04/07 |
| FR-005 | Capturar somente após autorização e para origens selecionadas; permitir interromper coleta | US2-AC01/02 |
| FR-015 | Contemplar Nubank, Itaú e Bradesco como origens desejadas, com validação independente por banco/formato e indicação do suporte disponível | US2-AC06 |
| FR-006 | Confirmar automaticamente registros de formatos validados com dados financeiros completos, válidos e inequívocos; aceitar data estimada somente pela regra de US2-AC07; identificar a confirmação automática e encaminhar os demais para revisão, fora dos totais | US2-AC01/04/07 |
| FR-007 | Preservar identidade da observação para evitar duplicação por reentrega; não eliminar eventos distintos apenas por semelhança | US2-AC03/05 |
| FR-008 | Mostrar captura pendente de envio e conservar seu vínculo com a pessoa original | US2-AC05 |
| FR-009 | Calcular totais por período, categoria e fonte somente com registros confirmados, sem arredondamento implícito | US3-AC01/02/03 |
| FR-010 | Explicitar cobertura parcial e não apresentar diferença de registros como saldo oficial | US3-AC04 |
| FR-011 | Oferecer sugestões de categoria corrigíveis e análises fundamentadas nos registros da pessoa | US4-AC01/02/03 |
| FR-012 | Conservar funcionalidades básicas sem IA e exigir autorização para análise externa dos dados pessoais | US4-AC04 |
| FR-013 | Tratar texto recebido como conteúdo; não permitir que ele instrua acesso a dados alheios ou modificação de regras | US1-AC02; US4-AC02; EC-10 |
| FR-014 | Não executar operações bancárias nem exigir credenciais do banco | US2-AC01; todos os fluxos limitados a observação/revisão |

### Entidades principais

- **Pessoa**: identidade do usuário e titularidade dos registros no assistente.
- **Autorização de captura**: decisão da pessoa sobre a coleta e as origens selecionadas.
- **Observação de notificação**: origem, identidade do evento, momento e data local do primeiro recebimento no celular; vinculada à pessoa.
- **Movimentação pessoal**: entrada/saída observada, valor, moeda, data, categoria, fonte/descrição,
  origem, procedência da data (explícita, estimada ou informada pela pessoa), situação de revisão e modo de confirmação (automático ou pela pessoa); não comanda a instituição bancária.
- **Categoria e fonte**: classificação dos gastos e identificação das entradas, com possibilidade de correção.
- **Registro confirmado**: registro incluído nos totais por interpretação validada e completa (incluindo data estimada conforme US2-AC07) ou por confirmação da pessoa. Continua sujeito a correção/exclusão; não representa confirmação emitida pelo banco.
- **Resumo por período**: totais e agrupamentos dos registros confirmados.
- **Sugestão/análise**: interpretação vinculada aos registros usados, identificada como gerada por IA.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: Nos cenários com duas pessoas,100% das tentativas de acesso cruzado são negadas sem divulgação/alteração de registros.
- **SC-002**: Pelo menos um exemplo de formato validado de cada banco (Nubank, Itaú e Bradesco) percorre captura autorizada → confirmação automática → resumo, preservando a origem correta e sem executar movimentação bancária. Entregas parciais identificam quais origens ainda não foram validadas.
- **SC-003**: Dez reentregas da mesma observação produzem um único candidato ou registro confirmado, conforme a completude; duas observações comprovadamente distintas de mesmo valor permanecem duas.
- **SC-004**: Nos exemplos de aceite, totais e agrupamentos correspondem exatamente aos registros confirmados; correções/exclusões refletem uma única contribuição por registro.
- **SC-005**: Todos os candidatos ainda incompletos após aplicar a regra autorizada de data estimada ficam fora dos totais até confirmação; nenhum campo monetário é inventado.
- **SC-006**: Para as duas perguntas-base (“onde gastei mais?” e “de onde vieram as entradas?”), cada valor citado é verificável nos registros do período; ausência de evidência é declarada.
- **SC-007**: Revogação da captura impede novas coletas, e indisponibilidade da IA não impede consulta, revisão ou resumo.
- **SC-009**: Nos exemplos completos e inequívocos de formatos validados, inclusive os que utilizam data estimada conforme US2-AC07,100% dos registros entram nos totais sem confirmação manual, identificados como automáticos. Corrigir ou excluir esses registros recalcula os totais sem duplicação.
- **SC-008**: Nenhum dado do laboratório001–005 aparece automaticamente como finança pessoal no novo fluxo.

- **SC-010**: Nos cenários sem data explícita, a data estimada corresponde ao primeiro recebimento no celular e mantém sua marcação após reenvio em outro dia. Corrigi-la para outro período retira uma contribuição do período anterior e acrescenta uma ao novo, sem mudar o valor.

## Suposições, dependências e limites

### Confirmado pelo responsável

Assistente pessoal com cadastro, Android, notificações bancárias e IA para entender receitas e gastos.
Aprendizado de C# e orientação a objetos continua sendo objetivo. Operações bancárias executadas pelo
aplicativo e evolução para transferências foram rejeitadas como direção do produto. As origens desejadas são Nubank, Itaú e Bradesco, sem prioridade entre elas definida pelo responsável. Também foi confirmada a inclusão automática quando o formato for validado e os dados financeiros forem completos e inequívocos; revisão humana nos demais casos. Quando a data estiver ausente, usar a data do primeiro recebimento no celular, marcada como estimada e corrigível, sem exigir confirmação manual apenas por isso.

### Suposições propostas para o MVP

- **A-001**: validar um conjunto explícito de formatos por origem com exemplos anonimizados. A ordem de implementação pode seguir a disponibilidade de exemplos; isso não remove Nubank, Itaú ou Bradesco do escopo desejado.
- **A-002**: BRL, valores positivos em centavos exatos; entrada/saída é um atributo separado. Não usar a regra de “saldo insuficiente” para registros pessoais.
- **A-003 (substituída por decisão confirmada em Clarifications)**: inclusão automática para formato validado e dados financeiros completos, válidos e inequívocos; revisão humana nos demais casos. Categoria e fonte desconhecidas permanecem “não identificada”; não impedem a inclusão automática quando os campos financeiros obrigatórios são válidos e inequívocos; data ausente pode ser estimada conforme US2-AC07.
- **A-004**: a pessoa pode corrigir e excluir seus registros; texto bruto é usado apenas para interpretação/revisão, não conservado como arquivo permanente após resolução do candidato. Política de retenção técnica será explicitada no plano.
- **A-005**: primeiro resumo por intervalo de datas inclusivo, usando a data vigente do registro (explícita, estimada conforme US2-AC07 ou corrigida pela pessoa), sem conversão de moeda.
- **A-006**: análise externa é opcional e usa somente os dados necessários após autorização; não envia o conjunto bruto de notificações por padrão.
- **A-007**: cadastro inicialmente com nome de exibição e um meio de acesso individual; método de autenticação, recuperação e limitações de dispositivos serão definidos no planejamento.
- **A-008**: eventos de transferências próprias, faturas e estornos sem interpretação inequívoca ficam pendentes ou são descartados; não há conciliação automática entre fontes neste MVP.

### Dependências e sequência

Validar a viabilidade de captura no Android para Nubank, Itaú e Bradesco antes de prometer suporte a cada origem/formato.
A prova de coleta usa exemplos anonimizados/sintéticos até o acesso privado e a autorização
estarem disponíveis. A camada de identidade não existe hoje: deve ser entregue como parte do MVP.

Ordem de incrementos: US1 → US2 → US3 → US4. Cada história tem validação própria usando
dados preparados das anteriores. O plano deverá especificar separação entre laboratório e
dados pessoais, repetição de eventos, retenção, precisão e avaliação da IA.

### Fora do escopo

Executar transferências, pagamentos, saques ou depósitos; controlar saldo real; pedir senha bancária;
Open Finance; iOS; todos os bancos; classificação infalível; investimentos; hospedagem pública;
importar automaticamente as contas do laboratório. Nenhum código ou migração é alterado nesta especificação.


## Apresentação e aprendizado — 04/10/2026

Solicitação confirmada: facilitar o uso do Android e explicar a solução para quem vem do Delphi.
Neste incremento, as telas existentes devem ter hierarquia visual, campos identificados mesmo
após preenchidos, espaçamento consistente e diferenciação entre ações principais e destrutivas.
O guia deve distinguir funções implementadas, validações pendentes e funcionalidades futuras.
Aceite: login, perfil, captura e revisão mantêm seus contratos; campos e botões continuam
legíveis com fonte ampliada; nenhuma função futura aparece como disponível. Validação visual
em aparelho é obrigatória antes de considerar a apresentação aprovada.
A separação de login/cadastro/recuperação e a navegação principal ficam propostas no roteiro;
não são consideradas entregues por este ajuste de apresentação.

## UX de acesso e revisão — incremento autorizado em 04/10/2026

Prioridade: concluir a usabilidade das operações existentes antes de adicionar resumos/IA.
- UX01: a entrada mostra email/senha e caminhos para cadastro e recuperação; não mostra campos de recuperação. Cadastro e recuperação têm telas próprias e retorno à entrada sem transmitir senhas entre telas.
- UX02: cadastro informa requisitos de senha antes do envio; sucesso orienta confirmar email; falha preserva os campos para correção. Recuperação permite solicitar código e definir nova senha sem anunciar se um email existe.
- UX03: revisão oferece opções legíveis para Entrada/Saída e categorias, além de calendário. A escolha de tipo é obrigatória, sem presumir que toda notificação é uma despesa.
- UX04: aceitar valor positivo com vírgula ou ponto decimal e no máximo duas casas; rejeitar agrupamento de milhar, sinais, expoentes e valores não representáveis exatamente. Ex.: 32,50 e 32.50 representam o mesmo valor; 1.234,56, 0 e 0,001 são inválidos. Espaços externos são removidos. Rejeição não envia nem limpa os campos.
- UX05: datas aparecem como dia/mês/ano e continuam sendo datas civis, sem conversão de fuso. Cancelar calendário não altera a data. Erro de rede/validação preserva o formulário; recarregar explicitamente obtém dados do servidor.
Aceite mensurável: navegar entre as três telas sem código de recuperação na entrada; confirmar valor 32,50 envia exatamente 32.50; nenhum valor inválido gera requisição de confirmação. Edição preserva tipo/categoria/data atuais.

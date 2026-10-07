# Especificação da funcionalidade: Persistência das contas

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Branch da funcionalidade**: Não criada; diretório independente da branch.
**Criada em**: 2026-10-01
**Status**: Implementada e validada em 2026-10-01; evidências em [validation.md](validation.md).
**Entrada**: Adotar SQL Server e Entity Framework Core para persistir as contas do
Finance API, como próxima etapa do portfólio de estudos de C#.

## Contexto

O estudante já pode criar, consultar e movimentar contas pela API e pela página.
Atualmente, parar o serviço elimina esses dados. Esta funcionalidade permite continuar
os estudos após reiniciar, preservando identidade, titular e saldo, sem alterar as
regras monetárias existentes.

SQL Server e Entity Framework Core são restrições técnicas confirmadas pelo usuário.
Versões, instalação, estrutura de tabelas, migrations, mapeamentos e organização dos
projetos pertencem ao plano técnico; esta especificação define resultados observáveis.

## Cenários de usuário e validação

### US1 — Recuperar contas após reiniciar (Prioridade: P1)

Como estudante, quero reencontrar uma conta criada anteriormente pelo mesmo identificador,
para continuar usando a aplicação sem refazer meu cadastro de teste.

**Justificativa**: É o benefício central da persistência.
**Validação independente**: Criar contas, encerrar a API e abrir nova execução usando
o mesmo armazenamento, sem precisar depositar ou sacar.

**Cenários de aceite**:

1. **US1-AC01**: Dado armazenamento preparado, quando criar a conta de "  Ana  Cláudia  ",
   então receberá identificador válido, titular "Ana  Cláudia", saldo zero e moeda BRL.
   Após encerrar e iniciar a API, consultar o mesmo ID retornará os mesmos dados.
2. **US1-AC02**: Dadas duas contas criadas com o mesmo nome, após reiniciar ambas serão
   consultáveis por IDs distintos, com estados independentes.
3. **US1-AC03**: Dado titular inválido, quando solicitar criação, então receberá a
   rejeição contratual; nenhuma conta será gravada, inclusive após reiniciar.
4. **US1-AC04**: Dado ID válido nunca cadastrado, consultar continuará retornando conta
   não encontrada; a consulta não criará um registro.
5. **US1-AC05**: Dadas duas execuções da API conectadas ao mesmo armazenamento,
   uma conta criada por uma será consultável pela outra, sem reiniciá-las.

### US2 — Preservar movimentações e rejeições (Prioridade: P1)

Como titular de uma conta de estudo, quero que depósitos e saques confirmados sejam
mantidos, para que o saldo consultado represente as operações concluídas.

**Justificativa**: Persistir apenas o cadastro não preserva os recursos da conta.
**Validação independente**: Criar conta nova, movimentar pela API e verificar o estado
em outra execução conectada ao mesmo armazenamento.

**Cenários de aceite**:

1. **US2-AC01**: Dada conta zerada, depositar 100,00 e 25,50, rejeitar saque de 200,00 e
   sacar 40,00 produzirá saldos sucessivos 100,00, 125,50, 125,50 e 85,50.
   Após reiniciar, o saldo será 85,50 e titular/ID serão preservados.
2. **US2-AC02**: Dados saldos zero e 100,00, depósitos e saques de zero, -10,00, 0,001
   e 10,005 serão rejeitados sem alterar o estado gravado. Verificar cada combinação
   e confirmar por consulta após reiniciar.
3. **US2-AC03**: Dado um saldo válido, sacar exatamente esse saldo manterá a conta
   consultável com saldo zero após reiniciar.
4. **US2-AC04**: Dados os exemplos de fronteira N01–N13 do contrato da Conta, as mesmas
   aceitações, rejeições e valores exatos serão preservados na gravação e leitura.
   Inclui o maior saldo atualmente aceito, sem teto artificial menor.
5. **US2-AC05**: Dada falha de gravação comprovadamente anterior à confirmação durável,
   a operação não retornará sucesso nem deixará estado parcial. Após restabelecer o
   armazenamento, a consulta retornará o estado anterior; criação malsucedida não
   deixará conta parcialmente cadastrada.

### US3 — Movimentar sem perder atualizações (Prioridade: P2)

Como estudante, quero que solicitações sobrepostas respeitem o saldo compartilhado,
para não haver saldo negativo ou alterações sobrescritas.

**Justificativa**: Com dados compartilhados, proteger somente uma execução do serviço
não é suficiente para demonstrar consistência.
**Validação independente**: Duas execuções da API, com armazenamento compartilhado,
operam sobre contas preparadas para cada cenário.

**Cenários de aceite**:

1. **US3-AC01**: Dado saldo 100,00, duas solicitações simultâneas de saque de 80,00,
   enviadas a execuções diferentes, produzirão um sucesso e uma rejeição por saldo
   insuficiente; o saldo consultado por ambas e após reiniciar será 20,00.
2. **US3-AC02**: Dado saldo zero, dois depósitos simultâneos de 10,00 produzirão dois
   sucessos e saldo final 20,00, também após reiniciar, sem atualização perdida.
3. **US3-AC03**: Dadas duas contas distintas com o mesmo titular, movimentar uma não
   alterará a outra; o isolamento será mantido em consultas por execuções diferentes.
4. **US3-AC04**: Dado depósito de 10,00 enviado duas vezes intencionalmente, haverá
   duas operações e saldo 20,00. O armazenamento não introduzirá deduplicação implícita.

### US4 — Reproduzir o projeto e experimentar a persistência (Prioridade: P2)

Como visitante do repositório, quero preparar o armazenamento e executar a jornada
documentada, para compreender e validar o projeto no meu ambiente.

**Justificativa**: A entrega faz parte de um portfólio que outras pessoas devem conseguir executar.
**Validação independente**: Usar ambiente de desenvolvimento novo e seguir as instruções
com dados de demonstração, sem acesso a segredos do autor.

**Cenários de aceite**:

1. **US4-AC01**: Em ambiente novo com os pré-requisitos instalados, seguir o guia de
   configuração e preparação permitirá criar uma conta pela página, movimentá-la,
   reiniciar a API e consultar seu saldo preservado.
2. **US4-AC02**: Aplicar novamente a preparação em um ambiente já atualizado, contendo
   contas, não apagará nem duplicará seus dados.
3. **US4-AC03**: Sem configuração obrigatória ou com armazenamento indisponível, o
   sistema indicará a impossibilidade de usar persistência, sem confirmar operações
   ou continuar silenciosamente com contas temporárias; não revelará credenciais.
4. **US4-AC04**: A página e o guia explicarão que as contas persistem entre execuções,
   substituindo o aviso antigo de perda ao reiniciar. Exemplos de configuração e
   evidências de testes não incluirão credenciais reais no repositório.

### Casos-limite

- **EC-01 — Precisão e capacidade**: O armazenamento não poderá aceitar silenciosamente
  arredondamentos nem reduzir o conjunto de saldos válidos definido nas etapas anteriores.
  Valores recuperados devem continuar sujeitos às invariantes existentes.
- **EC-02 — Confirmação incerta**: Se a gravação tiver sido concluída, mas a resposta
  não chegar ao cliente, a conta pode já ter mudado. Não prometer desfazer a operação
  nem reenviar automaticamente uma movimentação de resultado incerto. Orientar consulta
  antes de nova tentativa; não introduzir garantia de execução única.
- **EC-03 — Conteúdo persistido inválido**: Estado incompatível com as regras de titular
  ou saldo não deve ser servido como conta válida, corrigido silenciosamente ou movimentado.
  Rejeitar a operação com falha interna genérica e registrar diagnóstico sem segredos.
- **EC-04 — Falha durante concorrência**: Nos cenários controlados US3-AC01/02, sem falha
  externa, resolver a disputa produzindo os resultados de negócio especificados.
  Se o sistema não conseguir concluir por indisponibilidade ou disputa persistente,
  comunicar falha operacional distinta de saldo insuficiente e não afirmar sucesso.
- **EC-05 — Reinício e armazenamento**: Reiniciar a API ou o serviço de armazenamento
  preservará os dados confirmados quando os mesmos dados duráveis forem reabertos.
  Apagar banco, arquivos ou volumes de dados não equivale a reiniciar e fica fora da garantia.
- **EC-06 — Isolamento dos testes**: Testes de persistência devem usar dados e destino
  separados do ambiente de uso manual; preparação e limpeza de testes não podem apagar
  as contas criadas pelo estudante.
- **EC-07 — Titular existente**: Preservar acentos, capitalização e espaços internos na
  gravação e leitura, sem truncamento e sem introduzir unicidade ou limite comercial
  de tamanho que não existe nas regras atuais.

## Requisitos

### Requisitos funcionais

| ID | Regra verificável | Origem | Aceite |
| --- | --- | --- | --- |
| FR-001 | Guardar de forma durável identificação, titular e saldo de toda conta criada com sucesso. | Confirmado pelo objetivo de persistência | US1-AC01 |
| FR-002 | Reabrir contas pelo mesmo identificador após reinício, sem recriar ou renumerar registros. | Derivado da persistência | US1-AC01,02; EC-05 |
| FR-003 | Preservar regras de criação, normalização e independência entre homônimos. | Herdado das funcionalidades 001 e 002 | US1-AC01–04; US3-AC03; EC-07 |
| FR-004 | Confirmar sucesso de criação e movimentação somente após gravação durável concluída. | Derivado da persistência | US2-AC01,05 |
| FR-005 | Preservar estado anterior diante de rejeição de entrada/negócio e falha de gravação confirmadamente não concluída, sem estado parcial. | Constituição III | US1-AC03; US2-AC02,05 |
| FR-006 | Preservar BRL, centavos inteiros e valores exatos, inclusive limites existentes, ao gravar e recuperar dados. | Constituição IV; requisito herdado | US2-AC03,04; EC-01 |
| FR-007 | Compartilhar o estado confirmado entre execuções da API conectadas ao mesmo armazenamento. | Premissa A-003 | US1-AC05; US3-AC01–03 |
| FR-008 | Impedir saldo negativo e atualizações perdidas em solicitações simultâneas, mesmo entre execuções diferentes. | Derivado da consistência com persistência | US3-AC01,02; EC-04 |
| FR-009 | Preservar as quatro operações, entradas e respostas de sucesso atuais, além dos motivos existentes de erro de negócio. | Continuidade do produto | US1-AC01–04; US2-AC01–04; US4-AC01 |
| FR-010 | Distinguir indisponibilidade/falha operacional de entrada inválida e saldo insuficiente, sem expor detalhes internos ou segredos. | Premissa A-004 | US2-AC05; US4-AC03; EC-03,04 |
| FR-011 | Não substituir o armazenamento configurado por memória quando ocorrer falha de configuração ou disponibilidade. | Derivado da promessa de persistência | US4-AC03 |
| FR-012 | Atualizar a página e o guia para demonstrar continuidade do saldo após reinício. | Confirmado pelo fluxo de aprendizado | US4-AC01,04 |
| FR-013 | Fornecer preparação reproduzível e evolução versionada da estrutura, sem apagar ou duplicar dados ao reaplicar mudanças já concluídas. | Proposta aceita para portfólio | US4-AC01,02 |
| FR-014 | Manter configurações sensíveis fora dos arquivos versionados e fornecer exemplos sem credenciais reais. | Proposta aceita para portfólio | US4-AC04 |
| FR-015 | Validar gravação, leitura, precisão e concorrência com armazenamento real, mantendo testes de regras independentes dele. | Proposta aceita; constituição I e VI | US1–US3; EC-06 |
| FR-016 | Preservar o tratamento de repetições: nova solicitação intencional é nova operação; não repetir automaticamente resultado incerto. | Contrato herdado | US3-AC04; EC-02 |
| FR-017 | Não carregar como conta válida um estado persistido incompatível com as invariantes. | Constituição III | EC-03 |
| FR-018 | Isolar criação e limpeza de dados de testes do ambiente manual do estudante. | Premissa A-005 | EC-06 |

Novos status/códigos operacionais e sua precedência serão definidos no contrato do plano.
A representação monetária externa e os erros de negócio atuais permanecem.
Não exigir que um erro de transporte prove ausência de gravação: observar EC-02.

### Entidades principais

- **Conta persistida**: Mesma conta de negócio, com referência externa estável, titular
  normalizado e saldo em BRL mantidos entre execuções. Não é um cadastro de usuário.
- **Estado confirmado**: Estado durável que uma consulta posterior pode recuperar;
  uma confirmação não pode depender exclusivamente da memória da API.
- **Resultado da operação**: Sucesso confirmado, rejeição de negócio ou falha operacional.
  Não corresponde a extrato ou histórico contábil nesta etapa.

### Continuidade e substituições das etapas anteriores

Esta entrega substitui, no modo persistente, a perda de contas ao reiniciar da funcionalidade
002: US1-AC07, FR-009, SC-006, A-001 e os avisos correspondentes da página/guia/contrato.
Os testes que esperavam host novo vazio devem passar a distinguir **mesmo armazenamento**
(dados preservados) de **armazenamentos isolados de teste** (dados independentes).

Os artefatos anteriores registram a entrega em memória; seu histórico não deve ser apagado.
Ao implementar, atualizar referências operacionais e documentação de uso para a entrega
persistente. Demais regras da Conta e contratos de movimentação continuam vigentes.

### Limites de escopo

Inclui contas persistidas, preparação/evolução do armazenamento, tratamento de falhas,
concorrência, testes reais e atualização da página e do guia.

Exclui extrato, tabela de histórico por exigência de produto, transferências, autenticação,
Android, publicação em cloud, backup/restauração operacional, múltiplas moedas, exclusão
de contas, sincronização offline e migração automática das contas temporárias hoje em memória.
Infraestrutura deve depender do domínio, sem introduzir dependência de banco no domínio.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: Nos 18 cenários de aceite, as contas e movimentações confirmadas mantêm
  os dados esperados após as reinicializações previstas.
- **SC-002**: Todas as rejeições de negócio testadas e falhas comprovadamente anteriores
  à gravação preservam o estado confirmado, verificado por leitura independente.
- **SC-003**: Os 13 casos monetários N01–N13 mantêm os resultados definidos, sem perda
  de dígitos ou mudança do limite permitido na gravação e leitura.
- **SC-004**: Os dois cenários de solicitações simultâneas entre execuções diferentes
  terminam com saldo 20,00 e as respostas especificadas, sem atualizações perdidas.
- **SC-005**: Uma pessoa com os pré-requisitos instalados consegue seguir o guia,
  criar e movimentar uma conta pela página, reiniciar a API e recuperar saldo 60,00,
  sem criar tabelas manualmente nem obter segredos do autor.
- **SC-006**: Reaplicar a preparação no ambiente atualizado preserva 100% das contas
  e saldos usados no cenário de validação, sem duplicações.
- **SC-007**: Testes reais de persistência não alteram dados do ambiente manual;
  o repositório e as evidências publicáveis não contêm credenciais reais.

Resultados verificados durante a implementação estão registrados em [validation.md](validation.md).

## Suposições e dependências

- **Confirmado**: SQL Server + Entity Framework Core; objetivo de aprender C#/.NET,
  publicar o código de estudo no GitHub e posteriormente evoluir para cloud e Android.
- **A-001 — Desenvolvimento local**: Primeira validação com SQL Server de desenvolvimento,
  antes de cloud. Edição, versão e instalação serão definidas no plano com base no ambiente.
- **A-002 — Dados anteriores**: Contas hoje em memória são dados descartáveis de
  demonstração; começar a persistência não exige importá-las. Isso não autoriza apagar
  bancos existentes ou encerrar execuções do usuário sem necessidade.
- **A-003 — Compartilhamento**: Duas execuções sobre o mesmo armazenamento devem
  observar a mesma conta; não há isolamento por sessão ou por processo.
- **A-004 — Falhas**: Erros operacionais terão resposta própria; recuperação automática
  somente quando não houver risco de duplicar gravação já concluída.
- **A-005 — Testes**: Ambiente separado e descartável para testes de integração;
  dados do estudante nunca são usados como destino de limpeza automática.
- **A-006 — Retenção**: Sem expiração ou exclusão automática de contas nesta fase.
  Não inclui garantia de recuperação após destruição do armazenamento.
- **Dependências**: Constituição v1.0.0, funcionalidades 001-conta-financeira e
  002-contas-api, seus testes e [contrato monetário](../001-conta-financeira/contracts/conta.md).
- **Planejamento**: Preservar SDK/framework e gerenciamento central existentes salvo
  justificativa explícita; registrar o desenho de restauração de entidades, precisão,
  concorrência e testes reais sem antecipar implementação nesta especificação.

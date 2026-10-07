# Especificação da funcionalidade: Listagem e seleção de contas

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Branch**: master, mantida; nenhuma branch criada.
**Criada em**: 2026-10-02.
**Status**: implementado e validado em03/10/2026; ver validation.md.
**Entrada**: usuário aceitou a próxima etapa proposta para abrir contas sem memorizar ou copiar o identificador: listagem com titular e saldo, busca pelo nome e seleção para carregar saldo e extrato.

## Cenários de usuário e validação

### US1 — Encontrar e abrir uma conta (Prioridade: P1)

Como estudante, quero ver as contas existentes e abrir uma delas pela página, para consultar e movimentar sem digitar seu identificador.

**Justificativa**: remove a dificuldade relatada e entrega uma jornada utilizável sem conhecimento técnico.
**Validação independente**: preparar duas contas, abrir a página e selecionar cada uma conferindo seus dados.

**Cenários de aceite**:

1. **US1-AC01**: Dadas contas Ana com saldo60 e Pedro com saldo150, ao abrir a página a primeira página da listagem é carregada, exibindo titular, saldo em BRL e ação Abrir para cada conta, sem exigir identificador.
2. **US1-AC02**: Ao abrir Ana, o identificador é preenchido automaticamente e são consultados saldo e primeira página do extrato de Ana. Selecionar Pedro limpa os detalhes anteriores e apresenta somente os dados de Pedro.
3. **US1-AC03**: Dadas contas homônimas e com saldos iguais, cada linha possui um rótulo identificador distinto e sua própria ação Abrir. Mesmo quando trechos abreviados coincidem, é possível distingui-las sem adivinhar; a seleção nunca usa somente nome ou saldo.
4. **US1-AC04**: Sem contas cadastradas, a listagem informa que está vazia e orienta a criar uma conta. Após criar, a conta permanece selecionada para uso e a listagem é atualizada; criar não gera movimento financeiro.

### US2 — Buscar e navegar pelas contas (Prioridade: P2)

Como estudante, quero localizar contas por parte do titular e navegar pelos resultados, para encontrar a conta desejada conforme a quantidade aumenta.

**Justificativa**: mantém a seleção utilizável quando a primeira página não contém a conta.
**Validação independente**: usar um conjunto conhecido de nomes e mais de20 contas para comparar os resultados esperados.

**Cenários de aceite**:

1. **US2-AC01**: Dadas Ana Silva, Mariana e Pedro, buscar por “ana” retorna as duas primeiras. Para titular “João”, buscar “JOAO” encontra a conta. Espaços nas extremidades da busca são ignorados; espaços internos e caracteres de pontuação são tratados literalmente, sem curingas.
2. **US2-AC02**: Busca vazia ou composta apenas por espaços retorna a lista sem filtro. Busca sem correspondência informa “Nenhuma conta encontrada”, sem sugerir que houve erro; limpar a busca restaura a primeira página sem filtro.
3. **US2-AC03**: Dadas25 contas que atendem à busca e sem inclusão de novas contas durante a navegação, percorrer os resultados apresenta20 contas e depois5, cada uma exatamente uma vez, em ordem alfabética de titular com desempate estável. O fim da lista não oferece continuação.
4. **US2-AC04**: Ao mudar o termo ou atualizar a lista, a navegação reinicia na primeira página com o termo vigente. Uma resposta atrasada da busca anterior não substitui os resultados atuais. Buscar ou mudar de página não troca a conta já selecionada.

### US3 — Manter seleção e informações compreensíveis (Prioridade: P2)

Como estudante, quero entender quando os dados foram consultados e quando uma leitura falhou, para não operar sobre uma conta diferente da escolhida nem confundir saldos antigos com novos.

**Justificativa**: a seleção deve preservar o comportamento já entregue e tratar falhas parciais.
**Validação independente**: selecionar contas, provocar falhas de consulta e realizar movimentos já suportados.

**Cenários de aceite**:

1. **US3-AC01**: Após depósito ou saque confirmado na conta selecionada, o saldo retornado atualiza seus detalhes e a linha correspondente, se ela estiver visível. A posição antiga do extrato é invalidada conforme a etapa004. Um movimento rejeitado não cria histórico; a mensagem original e a recuperação de saldo existentes continuam funcionando, atualizando também a linha visível quando a recuperação tiver sucesso.
2. **US3-AC02**: Se carregar ou atualizar a lista falhar, a área da lista informa a falha, não apresenta resultados antigos como uma consulta nova bem-sucedida e oferece nova tentativa manual. Os detalhes de uma conta já consultada permanecem separados; a falha da lista não dispara movimentos.
3. **US3-AC03**: Ao abrir uma conta, falha no saldo não permite mostrar o saldo da conta anterior como se fosse da nova, nem habilitar depósito/saque para a seleção ainda não confirmada. Se somente o extrato falhar, os dados da conta consultada com sucesso permanecem utilizáveis e o extrato mostra seu próprio erro. Se a conta não for encontrada, informar isso e permitir atualizar a lista.
4. **US3-AC04**: Ao abrir Ana e depois Pedro enquanto a consulta de Ana ainda estiver em andamento, somente Pedro pode preencher a seleção atual, o saldo e o extrato. Respostas antigas não podem reverter a escolha. Selecionar conta não envia depósitos ou saques.

### Casos-limite

- **EC-01 — Abreviações**: trecho final de identificador não é garantia de unicidade. Em colisão, ampliar ou exibir identificação completa para distinguir as linhas; o identificador completo continua disponível para consulta técnica.
- **EC-02 — Precisão**: saldos zero, centavos e capacidade monetária máxima continuam exatos em BRL, sem arredondamento ou teto menor na lista.
- **EC-03 — Atualidade**: a listagem representa valores observados na consulta, não atualização contínua. Abrir uma conta consulta novamente seus detalhes. Uma movimentação externa entre listagem e abertura pode produzir saldo diferente, legitimamente.
- **EC-04 — Novos cadastros durante navegação**: a lista não promete uma fotografia congelada entre páginas. Atualizar reinicia a navegação e permite encontrar contas recém-criadas. Para conjunto sem novas inclusões, nenhuma conta pode ser repetida ou omitida.
- **EC-05 — Filtro após criação**: conservar a busca vigente. Se a conta criada não corresponder ao termo, mantê-la selecionada e informar que não pertence ao filtro atual; não inserir resultado que viole a busca.
- **EC-06 — Nomes**: titulares longos, acentos e caracteres especiais não podem quebrar a página ou virar conteúdo executável. Se abreviado visualmente, o nome completo deve continuar consultável.
- **EC-07 — Resultados atrasados**: proteger lista e detalhes separadamente. Alterar a busca não altera seleção; alterar seleção invalida respostas da escolha anterior. Durante depósito/saque ou sua recuperação de saldo, impedir troca de seleção até finalizar a solicitação.
- **EC-08 — Operação de leitura**: listar, buscar, paginar e abrir não alteram titulares, saldos, referências ou movimentos. Referência de navegação inválida deve produzir erro explícito, sem escolher outra busca silenciosamente.
- **EC-09 — Ambiente de estudo**: a lista abrange as contas do ambiente atual, sem login e sem afirmar propriedade por usuário. A seção se chama “Contas”, não “Minhas contas”. Listar não concede isolamento de acesso.
- **EC-10 — Falha parcial**: falha de atualização da lista após criação não desfaz nem repete a criação confirmada. Falha de leitura ou resposta perdida não provoca reenvio automático de operações de escrita.

## Requisitos

### Requisitos funcionais

| ID | Regra verificável | Aceite |
| --- | --- | --- |
| FR-001 | Carregar a primeira página de contas ao abrir a página, mostrando titular, saldo BRL e ação Abrir. | US1-AC01 |
| FR-002 | Abrir uma conta pela seleção, preencher sua identificação e consultar seu saldo e primeira página do extrato sem digitação do identificador. | US1-AC02 |
| FR-003 | Distinguir contas homônimas mesmo com saldos e abreviações iguais; conservar identificação completa consultável. | US1-AC03; EC-01 |
| FR-004 | Distinguir ausência de cadastros, ausência de correspondência, carregamento e falha. | US1-AC04; US2-AC02; US3-AC02 |
| FR-005 | Buscar trecho literal do titular sem distinguir maiúsculas/minúsculas ou acentos, ignorando espaços somente nas extremidades. | US2-AC01/02 |
| FR-006 | Exibir até20 contas por página em ordem alfabética e desempate estável, com navegação sem perdas/duplicações quando o conjunto permanece inalterado. | US2-AC03; EC-04 |
| FR-007 | Reiniciar navegação ao mudar busca ou atualizar; respostas antigas não substituem a busca atual e navegação não troca seleção. | US2-AC04 |
| FR-008 | Atualizar lista após criar conta e sincronizar saldo visível após movimento confirmado ou recuperação bem-sucedida de saldo, respeitando o filtro. | US1-AC04; US3-AC01; EC-05/10 |
| FR-009 | Separar erros da lista, da conta e do extrato, com nova tentativa de leitura manual e sem reenvio de escrita. | US3-AC02/03; EC-10 |
| FR-010 | Garantir que respostas atrasadas não restaurem conta anterior e impedir movimentação sobre uma seleção ainda não confirmada. | US3-AC03/04; EC-07 |
| FR-011 | Preservar dados e regras monetárias existentes; operações de descoberta e abertura são somente leitura. | US3-AC04; EC-02/08 |
| FR-012 | Informar que o conjunto é do ambiente de estudo e distinguir saldo da lista, saldo consultado e posição do extrato sem prometer atualização contínua. | EC-03/09 |
| FR-013 | Manter nomes completos acessíveis e caracteres especiais como texto, inclusive nas mensagens da busca. | EC-06 |
| FR-014 | Rejeitar navegação inválida explicitamente sem alterar silenciosamente o termo escolhido. | EC-08 |

### Entidades principais

- **Conta**: titular, identificação e saldo já existentes; não recebe novas regras financeiras nesta etapa.
- **Resultado de busca**: subconjunto das contas do ambiente correspondente ao termo, apresentado em páginas.
- **Seleção atual**: conta escolhida para consultar e movimentar; distinta do filtro e da página da lista.
- **Resumo da conta**: identificação, titular e saldo observado na leitura da lista.
- **Extrato**: posição consultada da conta selecionada, conforme a etapa004.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: Abrir uma conta visível exige um clique em Abrir e nenhuma cópia ou digitação de identificador; saldo e extrato são solicitados para a conta escolhida.
- **SC-002**: Os12 cenários de aceite produzem os resultados especificados, incluindo seleção com falhas parciais.
- **SC-003**: Para25 contas sem novas inclusões, duas páginas apresentam20 e5 identificações distintas, sem perda ou repetição.
- **SC-004**: A busca encontra exatamente as correspondências nos exemplos de trecho, caixa, acentos, espaços e pontuação; termo inexistente retorna zero contas.
- **SC-005**: Em todos os testes de resposta atrasada, nenhuma resposta da escolha anterior preenche a escolha atual; nenhuma ação de seleção gera movimento.
- **SC-006**: Saldos zero, fracionários e máximos conservam os valores existentes; listar/buscar/abrir mantém inalterados os dados financeiros.
- **SC-007**: A jornada criar conta, localizar, abrir, depositar100, sacar40 e consultar extrato termina com saldo60 e dois movimentos, sem manipular identificadores ou consultar armazenamento diretamente.

## Suposições, dependências e limites

**Confirmado pelo usuário**: seguir com a proposta de listagem, busca pelo titular e seleção para remover a necessidade de usar o identificador manualmente antes do Mobile. Titular/saldo e abertura de saldo/extrato fazem parte da proposta aceita.

**Suposições adotadas para a primeira versão**:

- A-001: carregar a primeira página automaticamente, com20 resultados, ordem alfabética e desempate determinístico. Sem ordenação escolhida pelo usuário nem total obrigatório.
- A-002: buscar por trecho literal, ignorando caixa e acentos; aplicar a busca por ação explícita de Buscar/Enter, sem exigir busca a cada tecla. Limpar a busca retorna ao início.
- A-003: ação Atualizar renova a lista; não haverá atualização contínua, fotografia congelada entre páginas ou persistência da seleção após recarregar o navegador.
- A-004: manter a consulta manual por identificador disponível para estudo, mas opcional. Falhas de seleção nova não reutilizam a seleção antiga para movimentar.
- A-005: exibir um trecho identificador e ampliar quando necessário, sem criar número de conta bancária ou apelidos neste escopo.
- A-006: implementar a jornada na página existente e disponibilizar a capacidade de consulta para uso futuro pelo aplicativo; contratos e arquitetura pertencem ao plano técnico.

**Dependências**: constituição e funcionalidades001–004. Preservar invariantes, precisão e testes por comportamento; novas decisões técnicas serão registradas no plano.

**Fora de escopo**: login, autorização por usuário, transferências, filtros/descrições adicionais no extrato, edição/exclusão de contas, apelidos, favoritos, totalizador de patrimônio, exportação, Android e hospedagem. Essas melhorias propostas permanecem etapas futuras; a autorização desta funcionalidade não as inclui automaticamente.

# Research: Dashboard Financeiro Mobile

## Decisão 1: Usar componentes nativos existentes

**Decision**: Construir o dashboard com controles nativos já usados por `TelaBase`, sem
introduzir uma biblioteca visual externa.

**Rationale**: O projeto já tem um padrão de telas, cores, botões, campos e tratamento de
erro. Reutilizá-lo reduz dependências, risco de build Android e esforço de manutenção.

**Alternatives considered**: Uma biblioteca de componentes ou uma camada web inspirada
diretamente na imagem de referência. Foram descartadas para a primeira versão porque
aumentariam o escopo e não são necessárias para validar a navegação.

## Decisão 2: Dashboard como nova entrada pós-login

**Decision**: Após autenticação ou restauração de sessão, abrir `DashboardActivity`; o perfil,
Open Finance e revisão continuam como destinos acessíveis pelo menu.

**Rationale**: A tela atual de perfil mistura configuração, conexão e sessão. Separar o
resumo da administração reduz a carga cognitiva sem remover funções existentes.

**Alternatives considered**: Transformar o perfil atual em dashboard. Foi descartado porque
manteria responsabilidades demais na mesma tela.

## Decisão 3: Agregação no backend existente

**Decision**: A primeira versão compõe o overview a partir de conexões, contas e transações
já persistidas, sem criar um novo agregado financeiro ou alterar o banco.

**Rationale**: O produto já possui contratos funcionais de Open Finance e a feature é de
experiência. Evita duplicação e mantém a origem dos dados explícita.

**Alternatives considered**: Criar uma tabela de snapshots ou um novo endpoint agregado.
Pode ser feito posteriormente se o tempo de carregamento real exigir.

## Decisão 4: Preferências locais sem dados sensíveis

**Decision**: Persistir somente preferências como valores ocultos, tema e última seção,
usando armazenamento local do aplicativo; limpar o estado visual no logout.

**Rationale**: A preferência deve sobreviver a reaberturas, mas não deve carregar dados
financeiros nem credenciais fora dos mecanismos existentes.

**Alternatives considered**: Salvar preferências no servidor. Foi descartado para evitar
alteração de contrato e porque as preferências são específicas do dispositivo.

## Decisão 5: Estados explícitos

**Decision**: Cada cartão exibirá carregando, disponível, desatualizado, vazio ou indisponível.

**Rationale**: A constituição proíbe interpretar ausência ou falha como saldo zero e a
especificação exige preservar dados anteriores em falhas parciais.

**Alternatives considered**: Esconder cartões sem dados. Foi descartado porque reduz a
descoberta de ações necessárias, como conectar banco ou sincronizar.

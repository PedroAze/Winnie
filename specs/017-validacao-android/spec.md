# Especificação: validação guiada no Android

**Funcionalidade**: 017-validacao-android  
**Criada em**: 24/10/2026  
**Status**: pronta para planejamento

## Objetivo

Permitir que Pedro confirme, no próprio celular, que o Winnie informa com clareza o carregamento, a ausência de dados, falhas de rede e a expiração da sessão, sem perder a informação que já estava visível.

## Histórias de usuário

### US1 — Entender o estado da tela inicial (P1)

Como pessoa que abre o aplicativo, quero ver uma mensagem clara enquanto os dados carregam e saber se não há contas conectadas, para não confundir demora ou lista vazia com defeito.

**Cenários de aceite**:

1. Dado que ainda não há contas importadas, quando a tela inicial termina de carregar, então a pessoa recebe uma orientação para conectar um banco.
2. Dado que existem dados, quando uma atualização está em andamento, então a pessoa vê que a atualização está acontecendo.
3. Dado que a atualização falha e havia dados exibidos, quando a falha é informada, então os dados anteriores continuam disponíveis e são identificados como desatualizados.

### US2 — Recuperar-se de uma falha de conexão (P1)

Como pessoa que usa o celular fora do cenário ideal, quero receber instrução concreta quando a API não puder ser acessada, para conseguir verificar a rede e tentar novamente.

**Cenários de aceite**:

1. Dado que o celular não alcança a API, quando uma ação depende dela, então a tela informa que não há conexão e indica a verificação da rede/API.
2. Dado que a conexão volta, quando a pessoa tenta a ação novamente, então o aplicativo pode continuar sem precisar reinstalar ou perder a sessão local.

### US3 — Identificar sessão expirada (P2)

Como pessoa autenticada, quero saber quando preciso entrar novamente, para não interpretar uma resposta de autorização como erro genérico.

**Cenários de aceite**:

1. Dado que a sessão não é mais válida, quando a pessoa abre uma tela protegida ou atualiza os dados, então recebe orientação para entrar novamente.
2. Dado que a pessoa entra novamente, quando retorna à tela principal, então pode carregar os dados normais.

## Casos-limite

- Uma atualização é iniciada enquanto outra ainda está em execução.
- Não há contas, cartões ou transações após uma conexão nova.
- A API está ligada, mas o celular está em outra rede Wi-Fi.
- Uma falha ocorre depois que dados já foram renderizados.

## Requisitos funcionais

- **FR-001**: A tela inicial deve comunicar carregamento, vazio, atualização parcial e dados desatualizados em linguagem simples.
- **FR-002**: Uma atualização não deve apagar dados já mostrados quando falhar.
- **FR-003**: Mensagens de falha de conexão devem orientar uma próxima ação compreensível.
- **FR-004**: Respostas de sessão inválida devem ser diferenciadas de falha de rede.
- **FR-005**: O projeto deve fornecer roteiro manual reproduzível para validar os cenários no Android.

## Resultados mensuráveis

- **SC-001**: Em até 10 segundos após uma falha simulada, a pessoa identifica se deve verificar rede/API ou entrar novamente.
- **SC-002**: Em todos os cenários de atualização com dados prévios, os dados antigos permanecem visíveis após uma falha.
- **SC-003**: O roteiro manual permite validar os cinco cenários principais sem depender de dados financeiros reais.

## Premissas

- A API e o PostgreSQL continuarão locais durante esta etapa.
- A validação no aparelho complementa, mas não substitui, os testes xUnit.
- Nenhuma notificação bancária ou transação real será registrada como evidência.

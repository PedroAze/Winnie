# Especificação: validação local e documentação atualizada

**Funcionalidade**: 016-validacao-local  
**Criada em**: 23/10/2026  
**Status**: pronta para planejamento

## Objetivo

Permitir que Pedro valide o Finance API no computador local sem depender de configuração escondida, distinguir o laboratório histórico do assistente financeiro pessoal e encontrar documentação compatível com o produto que existe hoje.

## Histórias de usuário e testes

### US1 — Executar a validação principal localmente (P1)

Como pessoa que está aprendendo C#, quero executar uma validação principal do assistente no computador e entender imediatamente se ela foi aprovada ou o que falta preparar, sem colocar em risco meus dados financeiros pessoais.

**Por que é prioridade**: testes compreensíveis tornam as mudanças no aplicativo mais seguras e ajudam Pedro a aprender pelo comportamento observado.

**Teste independente**: com o PostgreSQL local disponível, executar o roteiro principal e confirmar que ele mostra as verificações concluídas ou um pré-requisito concreto ausente.

**Cenários de aceite**:

1. **Dado** o ambiente local preparado, **quando** Pedro executa a validação principal, **então** recebe um resultado consolidado de aprovação ou falha por grupo de comportamento.
2. **Dado** que um pré-requisito local não está disponível, **quando** Pedro executa a validação principal, **então** recebe instrução objetiva para prepará-lo, sem uma sequência extensa de falhas secundárias.
3. **Dado** que a validação é executada, **quando** ela cria dados de teste, **então** os dados pessoais existentes não são consultados, modificados nem removidos.

---

### US2 — Distinguir testes do laboratório histórico (P2)

Como pessoa que mantém o exercício de Conta e o assistente financeiro no mesmo repositório, quero saber quais validações pertencem a cada contexto e executar o laboratório somente quando quiser estudá-lo.

**Por que é prioridade**: evita que uma ausência do SQL Server antigo pare a validação do assistente baseado em PostgreSQL.

**Teste independente**: executar o roteiro do assistente sem exigir configuração do laboratório; executar o roteiro opcional do laboratório recebendo instruções explícitas sobre seu banco isolado.

**Cenários de aceite**:

1. **Dado** que o ambiente de laboratório não está configurado, **quando** Pedro executa a validação do assistente, **então** ela não depende do banco do laboratório.
2. **Dado** que Pedro escolhe validar o laboratório, **quando** falta sua configuração isolada, **então** recebe orientação de preparação sem tocar no banco pessoal do assistente.

---

### US3 — Consultar documentação fiel ao produto atual (P3)

Como iniciante no projeto, quero ler uma porta de entrada que descreva as telas, dados, integrações e limitações que realmente existem, para decidir o próximo estudo sem me perder em roteiros antigos.

**Por que é prioridade**: o produto evoluiu rapidamente e os documentos principais ainda apresentam funcionalidades entregues como pendentes.

**Teste independente**: comparar a documentação de entrada com as funcionalidades disponíveis no aplicativo e com os roteiros de validação local.

**Cenários de aceite**:

1. **Dado** que Pedro abre a documentação inicial, **quando** procura as funcionalidades atuais, **então** encontra Open Finance, histórico, filtros, resumo mensal, categorias, CNPJ e PostgreSQL local descritos como implementados ou com sua limitação explícita.
2. **Dado** que uma funcionalidade é apenas futura, **quando** Pedro consulta o roteiro, **então** ela aparece separada do que já pode testar.

## Casos-limite

- Docker ou o PostgreSQL local pode estar desligado.
- A configuração opcional do laboratório SQL Server pode não existir.
- Uma execução anterior pode ter sido interrompida e deixado somente dados de teste descartáveis.
- O F5 do VS Code pode manter arquivos da API bloqueados durante a validação.
- A documentação não deve copiar tokens, chaves, endereços de banco ou transações pessoais.

## Requisitos funcionais

- **FR-001**: O projeto deve oferecer um roteiro principal de validação local do assistente que informe pré-requisitos, resultados e próximo passo em linguagem compreensível.
- **FR-002**: A validação principal do assistente não deve exigir o banco do laboratório histórico.
- **FR-003**: As validações que criam ou removem dados devem operar somente em bases descartáveis identificadas para teste.
- **FR-004**: O laboratório histórico deve permanecer validável por roteiro separado e opcional.
- **FR-005**: A documentação de entrada deve refletir as funcionalidades implementadas, as limitações locais e o que permanece futuro.
- **FR-006**: Mensagens de falha devem indicar a causa imediata e a ação de correção, sem expor credenciais ou dados financeiros.
- **FR-007**: A validação deve continuar utilizável quando o F5 mantém artefatos de compilação em uso.

## Resultados mensuráveis

- **SC-001**: Pedro identifica em até 2 minutos qual comando usar para validar o assistente local.
- **SC-002**: Quando um pré-requisito falta, a execução termina com uma única causa principal e uma ação de correção clara.
- **SC-003**: A validação principal do assistente termina sem exigir configuração do laboratório histórico.
- **SC-004**: A documentação inicial lista todas as seis capacidades atuais: conexão Open Finance, histórico, filtros, resumo mensal, categorias e consulta de estabelecimento.

## Premissas

- O PostgreSQL do assistente continuará sendo executado localmente por Docker Desktop.
- SQL Server continuará disponível apenas como laboratório histórico e cópia de retorno, não como dependência normal do assistente.
- A publicação externa continuará fora do escopo; a prioridade é o uso local no computador e no Android na mesma rede.
- As credenciais e dados reais existentes não serão usados como dados de teste.

# Roteiro de evolução do assistente

Revisado em 05/10/2026 a partir das telas, endpoints e tarefas da funcionalidade 006.
A fonte de acompanhamento continua sendo [tasks.md](../specs/006-assistente-financeiro/tasks.md).
Este roteiro organiza a prioridade; não cria outro checklist concorrente.

## 1. Tornar as telas atuais fáceis de usar

**Agora:** base visual com espaçamento em dp, rótulos persistentes, contraste, seções e
botões principais/destrutivos distintos. Compilação e aprovação visual são verificações diferentes.
Ajuste registrado em T075; guias em T076.

**Implementado no incremento UX01–UX05, com validação nativa pendente:** telas separadas
para Entrar, Criar cadastro e Recuperar senha; seleção de tipo/categoria; calendário e
conversão exata de vírgula/ponto. T077 cobre os testes do conversor; T078 foi validada no aparelho (navegação); T079 continua
aberta até validar a revisão autenticada.

**Próximo refinamento:** mensagens próximas da ação, distinção entre carregando, vazio,
sem conexão, sessão expirada e erro de campo; preservar edição também em recriação da
Activity e testar fonte ampliada/teclado/rolagem. Não considerar o fluxo homologado pelo build.

Cada mudança de comportamento deve atualizar a spec e os cenários antes do código. Relaciona-se
a T024–T027 e T041; não considerar essas tarefas encerradas apenas pela troca de cores.

Navegação pretendida, ainda não entregue como menu:

| Área | O que a pessoa procura | Dependência |
| --- | --- | --- |
| Início | Visão do período e pendências a revisar | Resumos da US3 |
| Movimentações | Histórico confirmado e filtros | Listagem da US3 |
| Revisão | Notificações que precisam de conferência | Completar UX e validação da revisão |
| Configurações | Perfil, bancos, captura e acesso | Reorganizar telas atuais |

## 2. Fechar a confiabilidade da captura

Concluir a matriz T028–T042: receber, guardar, enviar e revisar; ficar offline; reiniciar app
ou aparelho; reconectar; repetir entrega; atualizar notificação; revogar permissão; sair e
trocar de pessoa. Confirmar que não há perda silenciosa nem mistura entre pessoas.

Depois homologar Nubank, Itaú e Bradesco separadamente, com exemplos reais anonimizados,
conforme T043–T050. O banco estar instalado não prova que seu texto já é interpretado.
Formatos desconhecidos devem continuar na revisão manual.

**Pronto quando:** cenários têm evidências reproduzíveis, inclusive falhas, e cada banco tem
status próprio. Sem amostras suficientes, manter interpretação automática pendente.

## 3. Entregar histórico e visão financeira útil

Executar T051–T058: lista de movimentações confirmadas, filtros por período/banco/categoria/fonte,
detalhe acessível pela lista e resumo de entradas/despesas/diferença. Correções e exclusões
precisam refletir nos totais. Pendências não entram no cálculo.

**Pronto quando:** uma entrada de 1.000 e despesas de 100 e 40 produzem entradas 1.000,
despesas 140 e diferença 860, com cobertura parcial identificada. Não chamar diferença de
saldo bancário. A pessoa encontra registros sem decorar GUIDs e entende períodos sem dados.

## 4. Acrescentar IA sobre dados conferidos

Executar T059–T068 depois dos resumos: sugestões de categoria e explicações sobre maiores
gastos e origem das entradas, com referências aos registros. Consentimento explícito e
funcionamento do produto sem IA são parte do plano. O plano prevê adaptador local Ollama;
a integração e a avaliação real ainda não estão implementadas.

**Pronto quando:** números conferem com o resumo, sugestões não alteram registros sozinhas e
falhas do modelo não impedem consultar/revisar dados. Não inventar explicações quando faltam informações.

## 5. Preparar uso fora do cabo e organização para GitHub

T069–T074 cobrem validação e documentação da entrega: builds, testes, migrations e limites.
Hospedagem pública é uma etapa posterior, fora do escopo atual da 006. Ela precisa de
planejamento próprio para URL HTTPS, banco persistente, email real, segredos, backup e
configuração do aplicativo. Não basta trocar localhost por um endereço qualquer.

Para organizar o repositório: manter README como porta de entrada, docs/ para aprendizado,
specs/ para requisitos e evidências, src/ para aplicação e tests/ para validação. Preservar
uma única solução Finance.sln e o filtro de backend. Não criar novas camadas só para aumentar
a arquitetura. A documentação deve identificar claramente o laboratório histórico e o produto.

A prioridade imediata é usabilidade da revisão + captura verificável; em seguida, histórico
e resumos. Isso aproxima o projeto de um assistente financeiro útil antes de acrescentar IA.

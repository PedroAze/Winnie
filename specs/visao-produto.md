# Visão do produto — Assistente financeiro pessoal

**Data**:2026-10-03. **Origem**: correção explícita do responsável pelo projeto.
**Estado**: direção do produto definida; MVP descrito em [006](006-assistente-financeiro/spec.md).

## Problema e propósito

A pessoa recebe informações financeiras dispersas e quer compreender receitas e despesas:
quanto entrou, quanto saiu, quais categorias concentram gastos e quais fontes geram entradas.
O assistente organiza essas observações e oferece explicações apoiadas nelas.

Finance API permanece o nome técnico do projeto educacional. O objetivo de aprender C#,
orientação a objetos e testes é preservado. A evolução deve entregar esse assistente,
sem transformar o exercício inicial de Conta em uma instituição financeira.

## Jornada desejada

1. A pessoa se cadastra e acessa seu espaço privado.
2. Usa o aplicativo Android e autoriza a leitura das notificações dos aplicativos bancários escolhidos.
3. O assistente inclui automaticamente movimentações de formatos validados com dados financeiros completos e inequívocos, identificando a inclusão automática; quando faltar somente a data, usa a data do primeiro recebimento no celular, marcada como estimada e corrigível. Encaminha os demais casos incompletos ou ambíguos para revisão.
4. A pessoa confirma os pendentes e pode corrigir ou excluir registros, inclusive os automáticos; eventos repetidos não duplicam valores.
5. Consulta entradas, despesas, categorias e fontes no período escolhido.
6. A IA ajuda a categorizar e explicar os padrões com referência aos registros consultados.

Notificação é evidência parcial, não extrato completo. Ausência de notificação não significa
ausência de movimentação. A diferença entre entradas e saídas observadas não é saldo oficial.

## Confirmado e ainda proposto

**Confirmado pelo responsável**: cadastro da pessoa, Android, leitura de notificações bancárias,
compreensão de entradas/despesas e IA de apoio à análise. Origens desejadas: Nubank, Itaú e Bradesco, sem prioridade definida entre eles. O aplicativo não deve movimentar dinheiro. Inclusão automática está confirmada para formatos validados com dados financeiros completos e inequívocos; os demais exigem revisão. Na ausência de data explícita, usa-se a data do primeiro recebimento no celular, marcada como estimada e corrigível; reenvio não muda essa data.

**Propostas para limitar o primeiro MVP**: formatos validados separadamente por banco, BRL, categorias corrigíveis, análise por período e somente dados
da pessoa autenticada. Essas escolhas são suposições registradas na006, não respostas já dadas
pelo responsável. Exemplos anonimizados por banco e estratégia de acesso serão refinados antes do plano.

## Vocabulário

| Conceito | Significado no assistente |
| --- | --- |
| Pessoa/usuário | Quem usa o assistente e controla seus próprios registros; não é o titular livre da Conta do laboratório |
| Origem bancária | Instituição/aplicativo de onde veio a observação; não concede acesso ao dinheiro |
| Notificação observada | Sinal recebido com autorização; pode ser incompleto, repetido ou não financeiro |
| Movimentação pessoal | Registro de uma entrada ou saída ocorrida fora do assistente, com origem e situação de revisão |
| Categoria | Agrupamento de despesas ou receitas que a pessoa pode corrigir |
| Resumo | Totais dos registros confirmados de um período, com indicação da cobertura |
| Análise com IA | Sugestão/explicação fundamentada nesses registros; não cria fatos financeiros |

Uma despesa não deve ser rejeitada por “saldo insuficiente” no assistente: ele pode ter recebido
apenas parte das receitas. Uma transferência já ocorrida pode aparecer numa notificação;
classificá-la é diferente de disponibilizar um comando de transferência.

## O que reaproveitar e o que revisar

| Base atual | Destino |
| --- | --- |
| Solução C#/.NET, API, SQL Server e organização de testes | Reaproveitar como base técnica, após plano da006 |
| Princípios de encapsulamento, invariantes e precisão decimal | Preservar e aplicar ao novo domínio |
| Testes HTTP/SQL e experiência com paginação | Reutilizar técnicas, adaptando contratos ao assistente |
| Conta com saldo zero, Depositar e Sacar | Laboratório001–005; não mapear automaticamente para pessoa ou registro importado |
| Histórico de movimentos do laboratório | Evidência do exercício; não misturar com finanças pessoais |
| Página atual | Demonstração técnica; não anunciar como aplicativo Android ou assistente pronto |
| Proposta de006-transferencias-contas | Descartada como direção; não chegou a ser implementada |

Especificações001–005 continuam registrando o que foi construído. Avisos de contexto direcionam
novos trabalhos para esta visão. Não reescrever seus testes/aceites como se tivessem implementado
captura, cadastro ou IA. Não atribuir contas de laboratório a pessoas automaticamente.
O plano006 deverá separar o novo domínio e impedir que as rotas abertas do laboratório exponham
dados pessoais na futura aplicação.

## Ordem de entrega

| Incremento | Resultado verificável |
| --- | --- |
| 1. Pessoa e registros pessoais | Duas pessoas acessam somente seus dados; revisão de registros funciona com exemplos sintéticos |
| 2. Primeira captura Android | Uma notificação autorizada de formato validado entra nos totais quando completa e inequívoca; os demais casos vão para revisão, sem duplicar no reenvio |
| 3. Organização e resumo | Entradas/despesas confirmadas somam corretamente por período, categoria e fonte |
| 4. Assistência com IA | Sugestões corrigíveis e explicações ligadas aos registros; funcionamento básico continua sem IA |

Esses incrementos pertencem ao MVP006 e serão detalhados em plano/tarefas; não representam
funcionalidades já prontas nem autorização para escolher fornecedores pagos ou publicar dados.
A avaliação técnica deve comprovar o que o Android e o aplicativo bancário escolhido permitem
capturar, sem prometer cobertura universal ou recuperação de notificações passadas.

## Fora do MVP

Executar pagamentos, saques, depósitos ou transferências; simular conta bancária; obter credenciais
bancárias; integração Open Finance; investimentos; cobertura de todos os bancos; iOS; hospedagem
pública e migração automática do laboratório. Tratar transferências próprias, estornos e faturas
complexas automaticamente também fica para evolução; no MVP, ficam para revisão/exclusão dos totais.

## Próximo trabalho

Esclarecimentos registrados na [especificação006](006-assistente-financeiro/spec.md) e desenho concluído no [plano técnico](006-assistente-financeiro/plan.md). Próximo passo: speckit-tasks → speckit-analyze → speckit-implement. A homologação de notificações por banco permanece como gate de implementação, dependente de exemplos anonimizados e teste no aparelho.

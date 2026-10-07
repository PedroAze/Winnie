<!--
Relatório de impacto da sincronização
- Versão: 1.0.0 -> 1.1.0; ampliação das diretrizes de produto autorizada pelo responsável.
- Princípios I–VI preservados; III contextualiza Conta como exercício histórico;
  IV aplica precisão a registros/análises, sem pressupor movimentação de dinheiro.
- Contexto ampliado: assistente pessoal, captura autorizada, isolamento de pessoas,
  observações incompletas e IA fundamentada. Nenhuma seção removida.
- Impacto: especificações futuras devem seguir a visão corrigida;001–005 permanecem
  histórico do laboratório, sem migração automática de seus dados.
- Templates não modificados: consultam esta constituição em tempo de execução.
- Sem placeholders pendentes; relatório temporário a remover antes do commit.
-->
# Constituição do Finance API

## Princípios fundamentais

### I. Domínio independente de infraestrutura

As regras de negócio DEVEM pertencer ao domínio e ser executáveis em memória,
sem banco de dados, servidor HTTP, sistema de arquivos ou serviços externos.
O projeto de domínio NÃO DEVE depender de projetos de infraestrutura, apresentação,
ASP.NET Core ou frameworks de persistência. As integrações DEVEM depender do domínio,
preservando essa direção de dependência.

Essa separação permite estudar e testar os conceitos de negócio sem configurar serviços
externos. A revisão DEVE conferir as referências do projeto de domínio.

### II. Encapsulamento

Objetos de domínio DEVEM controlar as alterações do próprio estado por construtores,
fábricas ou métodos de negócio com intenção explícita. Propriedades que representem
estado protegido NÃO DEVEM oferecer setters públicos; setters privados ou propriedades
somente de leitura DEVEM ser usados conforme a necessidade.

Coleções internas, quando existirem, NÃO DEVEM permitir mutação externa que contorne
as regras. A API pública DEVE expor somente as operações necessárias aos comportamentos
especificados. Isso torna responsabilidade e controle de estado parte do desenho dos objetos.

### III. Invariantes protegidas

Toda instância criada com sucesso e toda operação concluída DEVEM preservar as invariantes
especificadas. Entradas inválidas DEVEM ser rejeitadas antes de qualquer alteração de estado.
Operações rejeitadas DEVEM preservar o estado anterior e comunicar o motivo pelo contrato
de erro definido no plano técnico.

Validação em uma camada externa NÃO DEVE substituir a proteção das invariantes no domínio.
Os testes DEVEM demonstrar limites, rejeições e preservação de estado. No exercício histórico Conta (001–005), saldo
inicial zero e impedimento de saque superior ao saldo permanecem regras daquele exercício; não são invariantes universais dos registros de receitas e despesas do assistente.

### IV. Valores monetários decimais

Valores monetários e cálculos correspondentes DEVEM utilizar `decimal` em C# de ponta
a ponta dentro do domínio. `float`, `double` e conversões intermediárias para esses tipos
NÃO DEVEM ser usados para representar ou calcular dinheiro.

Cada funcionalidade que registra ou analisa valores DEVE explicitar sua unidade monetária,
política de precisão e eventual arredondamento antes da implementação. Arredondamento
silencioso NÃO É permitido. Resultados fora da capacidade numérica suportada DEVEM
ser rejeitados sem alterar parcialmente o estado. Usar `decimal` não substitui a definição
das regras de precisão e dos limites do negócio.

### V. Simplicidade orientada ao aprendizado

A solução DEVE usar a menor estrutura que atenda aos requisitos e permita verificar
as regras de negócio. Novas interfaces, camadas, padrões, bibliotecas ou hierarquias
DEVEM ter uma necessidade concreta registrada no plano técnico.

Herança NÃO DEVE ser introduzida apenas para demonstrar um recurso da linguagem;
seu uso DEVE representar uma relação de substituição válida no domínio. Nomes e métodos
DEVEM expressar responsabilidades claras. A documentação DEVE explicar decisões
relevantes para o aprendizado de C# e orientação a objetos, sem repetir a sintaxe do código.

### VI. Testes xUnit por comportamento

Regras de negócio DEVEM possuir testes unitários xUnit que exercitem a API pública dos
objetos. Os testes DEVEM cobrir sucesso, entradas inválidas, limites e preservação de estado
em falhas, conforme os cenários da especificação. Cada teste DEVE preparar seus próprios
dados e funcionar sem depender da ordem de execução.

Os testes do domínio NÃO DEVEM exigir infraestrutura externa nem acessar membros privados
para montar estados que a API pública não permite. Asserções DEVEM verificar resultados
observáveis e contratos de erro, sem reproduzir o algoritmo da implementação.
Correções de defeitos DEVEM incluir um teste que reproduza o comportamento incorreto.

## Contexto e limites técnicos

O Finance API é a base de um assistente financeiro pessoal, desenvolvido para consolidar
C# e orientação a objetos. O produto permite cadastrar a pessoa, acompanhar entradas e
despesas identificadas em notificações bancárias autorizadas no Android e usar IA para
compreender os registros disponíveis. O assistente NÃO DEVE executar operações bancárias.

Novas funcionalidades DEVEM se justificar pela visão em `specs/visao-produto.md`.
Notificações são observações potencialmente incompletas; totais calculados NÃO DEVEM ser
apresentados como saldo oficial do banco. Dados de pessoas diferentes DEVEM permanecer
isolados. Captura de notificações DEVE depender da autorização da pessoa, com opção de
interrupção. Análises com IA DEVEM distinguir fatos dos registros de sugestões e incertezas.

As funcionalidades001–005 documentam o laboratório já implementado. Seus exemplos de
Conta/Depositar/Sacar NÃO DEVEM orientar automaticamente o novo domínio nem ser convertidos
em finanças reais de pessoas. Reaproveitamento, isolamento ou retirada desse laboratório
DEVEM ser planejados explicitamente, preservando dados existentes até decisão de migração.
A documentação de requisitos, decisões e revisão DEVE ser escrita em português,
preservando identificadores de ferramentas e termos técnicos quando necessário.

O plano de cada funcionalidade DEVE declarar a versão de C#, o framework .NET de destino
e os pré-requisitos para executar os testes. O SDK de desenvolvimento e o framework
de destino DEVEM ser tratados separadamente. A configuração atual do repositório
NÃO DEVE ser alterada por suposição; mudanças DEVEM ter justificativa no plano.

O gerenciamento central de pacotes existente em `Directory.Packages.props` DEVE ser
respeitado. Dependências externas DEVEM ser limitadas ao necessário para a funcionalidade.
Persistência, endpoints e demais integrações DEVEM entrar no escopo somente quando
requisitos concretos as exigirem.

## Fluxo de desenvolvimento e revisão

1. Definir em `spec.md` o problema, o valor esperado, as histórias, as regras e os critérios
   de aceite, distinguindo requisitos confirmados de suposições.
2. Resolver ambiguidades que alterem o comportamento antes de finalizar `plan.md`.
3. Registrar em `plan.md` as decisões técnicas e a verificação de cada princípio desta
   constituição. Toda divergência DEVE ser identificada e resolvida antes da implementação.
4. Derivar em `tasks.md` tarefas verificáveis, ordenadas por dependência e rastreáveis
   aos comportamentos da especificação, incluindo os testes necessários.
5. Implementar em incrementos pequenos por comportamento, mantendo especificação,
   plano, tarefas e código coerentes quando novas decisões forem tomadas.
6. Executar a compilação e os testes pertinentes. Uma tarefa NÃO DEVE ser marcada como
   concluída sem evidência da validação prevista; impedimentos DEVEM ser registrados.
7. Revisar a direção das dependências, a API pública, as invariantes, os cálculos monetários,
   a necessidade das abstrações e a cobertura dos critérios de aceite antes da conclusão.

## Governança

Esta constituição é a referência normativa de arquitetura e qualidade do Finance API.
Especificações, planos, tarefas e revisões DEVEM observar seus princípios. A seção de
verificação constitucional de cada plano DEVE registrar conformidade ou divergências
concretas; uma declaração genérica não substitui essa avaliação.

Alterações DEVEM registrar a motivação, os princípios afetados e o impacto nos artefatos
e no código existente. Uma mudança de princípio DEVE ser aceita pelo responsável pelo
projeto e incorporada à constituição antes de justificar uma divergência.
Decisões rotineiras que respeitem os princípios não exigem emenda constitucional.

O versionamento DEVE seguir `MAJOR.MINOR.PATCH`:

- MAJOR: remoção ou redefinição incompatível de princípios ou regras de governança.
- MINOR: inclusão de princípio ou ampliação material das obrigações existentes.
- PATCH: esclarecimento ou correção editorial sem mudança de obrigação.

A data de ratificação DEVE preservar a primeira adoção. A data da última alteração
DEVE ser atualizada a cada emenda. O relatório temporário de impacto DEVE ser revisado
e removido antes do commit, mantendo no histórico Git as alterações efetivas.

**Versão**: 1.1.0 | **Ratificada em**: 2026-09-30 | **Última alteração**: 2026-10-03

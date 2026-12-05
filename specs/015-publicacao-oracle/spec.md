# Especificação: publicação do assistente na Oracle Cloud

**Funcionalidade**: 015-publicacao-oracle  
**Data**: 23/10/2026  
**Status**: pronta para planejamento

## Objetivo

Permitir que Pedro use o assistente financeiro Android em qualquer rede, sem manter o computador ligado, preservando privacidade, login e os dados já migrados para PostgreSQL.

## Histórias de usuário

### US1 — Acessar o assistente fora de casa (P1)

Como usuário cadastrado, quero entrar pelo celular usando rede móvel ou outro Wi-Fi para consultar meu painel sem depender do computador local.

**Critérios de aceite**

1. Dado que o serviço publicado está disponível, quando entro pelo APK configurado com a URL pública, então vejo meu perfil, conexões e transações.
2. Dado que uma pessoa não está autenticada, quando solicita dados pessoais, então não recebe dados financeiros.
3. Dado indisponibilidade do serviço, quando abro o aplicativo, então recebo uma mensagem clara e posso tentar novamente.

### US2 — Preservar dados e credenciais (P1)

Como usuário atual, quero manter meus dados e conseguir entrar após a publicação, sem recriar cadastro ou conexões.

**Critérios de aceite**

1. Dados migrados e validados permanecem associados somente ao dono correto.
2. Uma reinicialização do serviço hospedado não invalida dados protegidos nem impede o uso de credenciais existentes.
3. O banco de dados não fica acessível diretamente pela internet.

### US3 — Operar sem surpresa de custo (P2)

Como responsável pelo projeto, quero saber quais recursos estão ativos e como interromper o serviço para não criar cobrança inesperada.

**Critérios de aceite**

1. O guia identifica os recursos usados e os limites relevantes da oferta gratuita.
2. O procedimento descreve como parar, atualizar e restaurar o serviço.
3. Nenhuma credencial ou dado financeiro é incluído no repositório, APK ou logs de deploy.

## Requisitos

- FR-001: O serviço deve expor somente o acesso HTTPS necessário ao aplicativo.
- FR-002: Dados pessoais devem exigir autenticação e manter isolamento por pessoa.
- FR-003: O armazenamento de dados e chaves de proteção deve sobreviver à reinicialização do serviço.
- FR-004: A publicação deve permitir backup e retorno ao ambiente local validado.
- FR-005: Configurações sensíveis devem existir apenas no ambiente hospedado.
- FR-006: A publicação não deve acrescentar operações bancárias ao produto.

## Casos-limite

- Falta temporária de capacidade gratuita na região escolhida não deve levar à contratação automática de recurso pago.
- Falha durante a transferência de dados não deve substituir o banco local funcional.
- Reinício do contêiner não deve causar perda de chaves ou banco.
- Certificado HTTPS expirado ou configuração ausente deve resultar em falha identificável, sem expor segredos.

## Resultados mensuráveis

- O usuário conclui login e carrega o painel pelo celular em uma rede diferente da rede doméstica.
- Uma reinicialização planejada preserva login subsequente e dados existentes.
- Uma verificação externa confirma que a porta do banco não está exposta publicamente.

## Premissas

- A primeira implantação usará recursos Always Free elegíveis da Oracle Cloud na região inicial da conta.
- O deploy é de instância única para uso pessoal; alta disponibilidade não faz parte desta fase.
- O banco PostgreSQL local continua como cópia de retorno até a validação externa.
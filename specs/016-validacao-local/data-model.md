# Modelo conceitual da validação

## Perfil de validação

| Campo | Descrição |
|---|---|
| Nome | Identificador humano do roteiro: `assistente-local` ou `laboratorio-sqlserver`. |
| Pré-requisito | Serviço que deve estar disponível antes de executar o perfil. |
| Variável temporária | Configuração de teste criada somente no processo do script. |
| Banco de teste | Base descartável, com nome exclusivo e prefixo controlado pela fixture. |
| Escopo | Projetos e comportamentos cobertos. |
| Resultado | Aprovação por grupo ou uma causa principal com ação de correção. |

## Regras de ciclo de vida do banco temporário

1. A fixture cria um nome com GUID e prefixo `finance_tests_`.
2. A migração é aplicada apenas nessa base.
3. Os testes usam dados sintéticos `example.test`.
4. Ao concluir, a fixture remove somente o banco que ela mesma criou.
5. O banco configurado para o aplicativo (`finance_assistente`, por exemplo) nunca é alvo do perfil de testes.

## Estados do roteiro principal

| Estado | Significado | Próxima ação |
|---|---|---|
| Pré-requisito ausente | Docker, PostgreSQL ou arquivo local não está pronto. | Seguir a única instrução exibida pelo script. |
| Em execução | Compilação e testes ocorrem em artefatos isolados. | Aguardar o resumo. |
| Aprovado | Todos os grupos selecionados passaram. | Prosseguir para mudança/estudo seguinte. |
| Falhou | Um comportamento testado regressou. | Ler o grupo que falhou e corrigir antes de prosseguir. |

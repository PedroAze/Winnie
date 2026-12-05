# Plano técnico: enriquecimento por CNPJ

## Decisões

- API e infraestrutura permanecem em `net8.0`; Android permanece em `net10.0-android`.
- Criar cliente HTTP isolado para a consulta pública de CNPJ, com tempo limite curto e sem registrar CNPJ ou respostas em logs.
- Validar dígitos verificadores do CNPJ antes de qualquer chamada externa.
- Persistir cache local por CNPJ com nome, CNAE, data de consulta e resultado; nunca persistir uma descrição para a consulta externa.
- O domínio continua proprietário da decisão: sugestões não podem sobrescrever categoria pessoal já preenchida.
- Usar migração EF Core para o cache e xUnit com cliente HTTP falso para casos de sucesso, indisponibilidade e preservação de escolha manual.

## Verificação constitucional

- Domínio não depende de HTTP nem BrasilAPI.
- Dados externos entram por infraestrutura e são tratados como sugestão revisável.
- Não há cálculo monetário novo.

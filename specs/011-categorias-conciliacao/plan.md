# Plano técnico: Categorias e conciliação de movimentações

## Contexto técnico

- SDK: .NET SDK 10.0.401 conforme `global.json`.
- Destinos: API, domínio e infraestrutura em `net8.0`; aplicativo Android em `net10.0-android`.
- Dados: `TransacaoOpenFinance` já possui categoria pessoal, descrição pessoal, estado de revisão e decisão de conciliação.
- Testes: xUnit em `tests/Finance.Api.Tests` para comportamento do endpoint e isolamento entre pessoas.

## Desenho

1. Reutilizar o método de domínio `TransacaoOpenFinance.Revisar` para preservar encapsulamento e invariantes.
2. Expor detalhe e atualização usando o identificador da movimentação, sempre filtrados por `PessoaId`.
3. Reaproveitar o contrato de revisão já existente, validando categoria contra a lista inicial no limite da API e preservando a validação do domínio.
4. Criar uma tela Android de detalhe aberta a partir do histórico, com seleção de categoria, descrição pessoal e decisão de conciliação.
5. Não alterar valores monetários: `decimal` permanece em toda leitura e agregação.

## Verificação constitucional

- Domínio: regras permanecem em `TransacaoOpenFinance`; API apenas orquestra persistência e autorização.
- Encapsulamento e invariantes: nenhuma propriedade protegida recebe setter público.
- Dinheiro: não há conversão para `float` ou `double`.
- Simplicidade: não será adicionada biblioteca ou nova camada de abstração.
- Testes: cenários de sucesso, validação, isolamento e preservação de estado serão cobertos.

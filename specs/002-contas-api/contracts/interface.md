# Contrato da página de experimentação

**Endereço**: http://localhost:5080/ após iniciar Finance.Api.
Página em português servida pelo mesmo host da API, sem login.

## Conteúdo

- Título Finance API — Experimentar contas.
- Aviso visível antes da criação: dados em memória, perdidos ao reiniciar o serviço.
- Campo Titular e botão Criar conta.
- Campo Identificador da conta (preenchido após criação, editável para testar outra conta).
- Botão Consultar conta.
- Campo Valor e botões Depositar e Sacar.
- Instrução: "Use ponto para os centavos, sem separador de milhar. Exemplo: 100.00".
- Área de resultado com status HTTP, dados retornados e erros em português.
- Exemplos para a jornada criar → depositar 100.00 → sacar 40.00 → consultar 60.00.

## Comportamento

Campos com labels acessíveis; navegação por teclado. Valor usa input textual com
inputmode decimal; nunca valueAsNumber, parseFloat ou Number.
Enviar exatamente a string digitada para o contrato validar. Exibir saldo recebido como
texto, sem cálculo ou formatação numérica JavaScript. Titular e respostas via textContent.
Guardar somente o ID selecionado e resultados de apresentação; nenhuma cópia de saldo
é fonte de negócio. Consultar sempre chama GET.

Cada botão envia uma solicitação, desabilitado enquanto ela está pendente, reabilitado
ao terminar. Não realizar retentativa automática. Falha de rede deve orientar consultar
o saldo antes de tentar novamente, porque a operação pode ter sido processada.
Após erro, mostrar resposta atual, sem apresentar um saldo antigo como nova confirmação.
ID retornado pode preencher o campo; permitir seleção/cópia convencional do texto,
sem depender da Clipboard API.

## Aceite visual

1. Abrir página; verificar aviso, labels, exemplos e quatro operações.
2. Criar "Ana"; copiar ID; depositar 100.00; sacar 40.00; consultar e ver "60.00".
3. Sacar 100.00; ver 409/saldo_insuficiente; consultar e confirmar "60.00".
4. Depositar 10.005; ver 400/valor_invalido e saldo preservado.
5. Criar outra conta; depositar M; verificar todos os dígitos exibidos sem expoente.
6. Reiniciar serviço; consultar ID anterior e ver conta_nao_encontrada.
7. Verificar que a página chama as mesmas rotas documentadas; não contém regras locais
   de saldo nem retentativas. Inspeção de rede do navegador pode confirmar os pedidos.

GET de HTML/CSS/JS por testes de integração comprova disponibilidade; a jornada
no navegador comprova interação. Registrar evidência manual ou automação real de
navegador durante implementação, sem afirmar que testes HTTP executam JavaScript.

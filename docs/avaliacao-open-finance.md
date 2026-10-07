# Avaliação de Open Finance para o Finance API

Pesquisa em 05/10/2026. Fontes oficiais públicas; sem conta criada, contrato, credenciais,
consentimento bancário ou chamada autenticada. Não representa homologação dos bancos.

## Parecer

Recomendo uma prova de viabilidade **pessoal e somente leitura pelo Meu Pluggy**, começando
por um banco. Não recomendo assumir mensalidade empresarial para este projeto de estudos.
É uma proposta de evolução: esta pesquisa não altera o escopo aprovado da funcionalidade 006.

## Acesso e custo publicados

| Caminho | Informação pública | Avaliação para este projeto |
| --- | --- | --- |
| Participação direta | BC restringe participação a instituições autorizadas | Não é uma chave de API pessoal emitida pelo governo |
| Meu Pluggy | Gratuito pessoal; até cinco conexões do mesmo titular; sincronização diária | Candidato principal para prova com contas próprias |
| Pluggy comercial — Dados | A partir de R$ 2.500/mês; teste de 15 dias | Não contratar para a prova pessoal |
| Belvo Launch | R$ 1.500/mês; exclui uso pessoal; sandbox gratuito | Serve para estudar integração fictícia, não é oferta adequada às contas pessoais |

Fontes: [participantes segundo o BC](https://www.bcb.gov.br/meubc/faqs/s/open-finance),
[Meu Pluggy](https://www.pluggy.ai/meu-pluggy),
[preços Pluggy](https://www.pluggy.ai/precos),
[condições Belvo, inclusive notas de rodapé](https://belvo.com/pt-br/planos-precos/).
Valores e condições são os anunciados na consulta, não orçamento ou garantia futura.

## Bancos e disponibilidade

Nubank, Itaú e Bradesco constam na cobertura Open Finance publicada pela Pluggy, incluindo
contexto pessoal. A tabela agrega produtos de contextos diferentes; validar o conector PF
e seus produtos antes de prometer conta, cartão ou investimento específico.
[Cobertura e ressalva da tabela](https://docs.pluggy.ai/en/docs/open-finance/institutions-coverage).

Não foi testado o consentimento de nenhuma conta do usuário. A presença em catálogo não
comprova qualidade, profundidade do histórico ou disponibilidade da conexão individual.
Para Belvo, o impedimento comercial pessoal já elimina a preferência neste cenário;
não certificamos uma matriz completa de produtos dos três bancos nessa plataforma.

## Como seria a prova

O roteiro oficial separa conectar o banco no Meu Pluggy e criar uma aplicação no Dashboard.
Depois é necessário habilitar o conector MeuPluggy e vincular as conexões à aplicação.
O repositório oficial explica a vinculação por banco e o acesso após o trial comercial.
[Passo a passo técnico do fornecedor](https://github.com/pluggyai/meu-pluggy).

Proposta de execução:

1. Criar uma especificação nova, restrita a contas próprias e consulta; preservar o trabalho atual.
2. Desenvolver o adaptador e os testes com respostas fictícias. Nada de dados pessoais no GitHub.
3. A pessoa autoriza um banco na interface oficial; segredos da aplicação ficam no backend.
4. Importar um período pequeno e comparar manualmente com o extrato correspondente.
5. Repetir a sincronização e conferir ausência de duplicação, atualização de registros e datas.
6. Testar revogação e falhas antes de conectar os demais bancos.
7. Exibir origem e última atualização; só então construir resumos sobre os dados conferidos.

Não confundir sandbox, teste comercial com dados reais e acesso pessoal: são caminhos diferentes.
Não foi comprovada elegibilidade empresarial/CNPJ para contratos comerciais; não precisamos
assumir contratação empresarial para avaliar a modalidade pessoal anunciada.

## Impacto concreto na arquitetura — análise do repositório

Inspeção de [MovimentacaoPessoal.cs](../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs)
e [ImportacaoService.cs](../src/Finance.Infrastructure/Assistente/ImportacaoService.cs):

- `MovimentacaoPessoal` exige `ObservacaoId` não vazio. A procedência de data atual contempla
  notificação, recebimento estimado e pessoa. Não existe origem Open Finance pronta.
- O envelope de importação exige instalação, pacote Android, chave da notificação e texto.
  Ele não deve ser reutilizado forçando valores fictícios para representar transações bancárias.
- O cadastro, isolamento por pessoa, precisão decimal e telas podem ser aproveitados.
  Precisaremos planejar migração de origem e mapeamento de contas externas sem perder dados.

Proponho manter HTTP do fornecedor em Infrastructure, com tradução explícita para o domínio.
O celular conversa com nossa API; não recebe o segredo do provedor. A primeira versão pode
consultar dados por uma sincronização comandada no backend, sem exigir imediatamente
webhook público. Isso é uma decisão proposta, não integração já testada.

A identidade externa precisa incluir provedor/conexão/conta/transação, com isolamento por
pessoa e tratamento de reentrega. Mudanças ou instabilidade de identificadores devem ser
verificadas com o contrato real; não deduplicar apenas por valor e data.

Dados bancários e edições pessoais precisam ser separados: atualizar uma descrição de banco
não deve apagar a categoria escolhida pela pessoa. Decidir também como representar estados
pendentes, efetivados, estornos, exclusões e reconexões.

Compra no cartão e pagamento da fatura não podem virar duas despesas da mesma compra.
Transferências entre contas próprias não devem inflar renda/despesa. Essas regras precisam
de especificação e testes antes de apresentar um resumo confiável. São riscos de modelagem,
não afirmações de que o fornecedor resolve automaticamente esses casos.

## Relação com a captura de notificações

Minha recomendação é priorizar histórico estruturado como candidato a fonte principal,
mantendo notificações como recurso complementar. Não remover a captura nesta pesquisa.
Se ambas estiverem ativas, uma transação pode aparecer nas duas origens: até haver conciliação
confiável, não somá-las automaticamente como duas movimentações confirmadas.

O fornecedor informa que transações Open Finance não são necessariamente disponibilizadas
em tempo real. [FAQ de atualização](https://docs.pluggy.ai/en/docs/get-started/faq).
O app deve diferenciar data da operação, data de coleta e última sincronização bem-sucedida.

## O que ainda precisa de comprovação

- Resultado real do consentimento em cada banco e produtos disponíveis para suas contas.
- Quantidade de conexões consumida por seus produtos e período de histórico retornado.
- Dados após cancelamento/reconexão e direitos de retenção previstos nos termos aceitos.
- Atualizações de transações, estornos e consistência dos IDs na modalidade escolhida.
- Limites aplicáveis à API pessoal e comportamento quando uma dependência fica indisponível.
- Termos para distribuir um serviço a terceiros: a prova pessoal não autoriza uma aplicação
  multiusuário comercial. Publicar código de estudo e operar um serviço são decisões distintas.

Conclusão técnica: há evidência pública suficiente para justificar a prova pessoal. Ainda não
há evidência operacional para prometer integração pronta, cobertura integral ou dados instantâneos.

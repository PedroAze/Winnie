# Validação da correção de propriedade e sincronização

Data: 10/10/2026. Escopo: falhas encontradas na revisão após continuidade com Copilot.

## Decisões implementadas

- `clientUserId` recebido do Pluggy precisa identificar a pessoa autenticada.
- Itens sem esse dado exigem mapa administrativo `Pluggy:ProprietariosLegados:<itemId> = <PessoaId>`. Nenhum endpoint permite ao usuário atribuir esse mapa a si próprio.
- Um `clientUserId` existente prevalece: mapa legado não pode sobrescrever dono externo.
- Cadastro exige consulta externa bem-sucedida; `503` não cria conexão em estado presumido.
- Listas são filtradas antes do total. Rotas por conexão/conta/transação revalidam inclusive vínculos antigos já persistidos.
- Importação de transações percorre todas as páginas, aceita página vazia com continuação e detecta cursor repetido. Limite defensivo de 1.000 páginas falha sem declarar sucesso.
- A gravação ocorre após a leitura completa daquela conta; falha intermediária preserva o estado persistido. A unidade de atomicidade não abrange todas as contas/bancos.
- Corpo de erro do provedor não integra exceções/logs da integração; respostas HTTP são descartadas após uso.
- Núcleo mobile acumula importações já concluídas, continua nas contas seguintes e não trata cursor pendente como sincronização completa.
- Mensagem do dashboard não soma duas vezes a mesma contagem inicial de falhas.

## Evidência automatizada

| Verificação | Resultado |
| --- | --- |
| `dotnet test tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj --no-restore` | 106 aprovados |
| `dotnet test tests/Finance.Mobile.Core.Tests/Finance.Mobile.Core.Tests.csproj --no-restore` | 39 aprovados |
| `dotnet test tests/Finance.Api.Tests/Finance.Api.Tests.csproj --no-restore` com SQL de teste | 291 aprovados |
| `dotnet build src/Finance.Android/Finance.Android.csproj --no-restore -c Debug -f net10.0-android` | 0 erros, 0 avisos |

Os testes SQL usam `FINANCE_TEST_SQLSERVER` com instância local e catálogo administrativo `master`. As fixtures criam e removem apenas bancos temporários próprios. Nenhuma chamada bancária real foi usada nos novos testes.

Novos cenários: duas pessoas sem acesso cruzado; tentativa de cadastrar item alheio; legado sem vínculo; falha do provedor sem gravação; vínculo incorreto antigo bloqueado na leitura; 25 páginas; reimportação sem duplicidade; falha na segunda página sem alterar a primeira transação persistida; cursor repetido; falha em uma conta sem impedir as seguintes; contagens de sucesso preservadas; resposta incompleta tratada como falha.

## Problemas adicionais detectados pelos testes

1. `MarcarDecisoesConciliacaoLegadas` tinha ID anterior à criação da tabela/coluna que acessava. Guarda de existência com SQL dinâmico evita erro de compilação/execução em banco novo. O preenchimento ocorre também após adicionar `ConciliacaoDefinidaPelaPessoa` em `PreservarDecisaoConciliacao`. IDs das migrations existentes foram preservados; não houve migration nova nem atualização do banco pessoal.
2. Fixtures do laboratório herdavam o modo Assistente da configuração local. Agora `ApiCenario` e fábricas diretas daquele conjunto explicitam `ModoAplicacao=Laboratorio`, mantendo os testes pessoais em Assistente. A suíte completa passou após essa correção.

## Limites desta evidência

Não foi feita instalação ou validação visual desta versão no aparelho, nem homologação de bancos reais. O cadastro administrativo dos itens legados depende de identificar corretamente a pessoa local. A consulta paginada de transações, sincronização longa em segundo plano, precisão nos limites externos, revisão concorrente e conciliação entre fontes continuam fora desta correção. Os checklists anteriores não foram marcados integralmente como concluídos.

A propriedade é conferida no provedor também em consultas de dados salvos. Em indisponibilidade, a API pode retornar `503`; não libera acesso com base apenas em um vínculo local antigo. A tela pode preservar o snapshot já carregado, mas isso não equivale a um cache offline persistente.

## Referência da decisão de propriedade

O vínculo externo segue o campo `clientUserId` descrito em [Item — Pluggy](https://docs.pluggy.ai/en/docs/connections/item) e nas [opções do Connect Token](https://docs.pluggy.ai/en/docs/authentication). O fallback legado é uma decisão desta aplicação, não um mecanismo de autenticação oferecido pelo provedor.

## Configuração local e verificação — 12/10/2026

Após confirmação do cadastro de teste pelo responsável, o perfil foi localizado no catálogo pessoal. Quatro vínculos legados existentes foram configurados e relidos nos User Secrets; IDs e credenciais não foram adicionados ao repositório. Não houve alteração de saldos, transações, usuários ou migrations no banco pessoal.

Foi feita consulta externa somente de metadados de propriedade dos quatro itens: quatro permitidos pela regra atual, nenhum incompatível e nenhum indisponível. Esta consulta não importou contas/transações nem substitui teste ponta a ponta autenticado no Android.

A API foi iniciada com os binários corrigidos em HTTPS localhost:5081, modo Assistente e ambiente Development. GET de perfil sem autenticação devolveu 401, resultado esperado. O APK Debug corrigido está disponível, mas adb não encontrou aparelho conectado; instalação e validação visual continuam pendentes.

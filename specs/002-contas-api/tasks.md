---
description: "Tarefas executáveis para implementar a API HTTP e a página de experimentação"
---

# Tarefas: Contas pela API

**Entrada**: [spec.md](./spec.md), [plan.md](./plan.md), [research.md](./research.md),
[data-model.md](./data-model.md), [HTTP](./contracts/http.md),
[interface](./contracts/interface.md) e [quickstart.md](./quickstart.md).
**Governança**: .specify/memory/constitution.md v1.0.0.
**Data**: 2026-10-01. **Status**: Implementado e validado; 51 tarefas concluídas, com limite de validação da IDE registrado no quickstart.
**Testes**: Integração e regressão exigidas pelos requisitos, plano e constituição.

## Formato e convenções

- Caminhos relativos a G:/Projetos/Winnie. IDs sequenciais; [P] somente em trabalhos
  de arquivos distintos que podem ser escritos juntos após seus pré-requisitos.
- Marcar [X] apenas com evidência. Escrever testes antes das regras e observar falhas
  comportamentais; contratos mínimos para compilar podem ser criados antes da execução.
  Falha de restore não é teste vermelho. Checkpoints exigem suíte verde.
- Cada teste prepara sua conta via HTTP, usa host isolado e verifica apenas resultados
  públicos. Erros exigem status, codigo, tipo de conteúdo e estado preservado.
- Valores e expectativas monetárias são strings ou decimal; nunca double. M significa
  79228162514264337593543950335. N01–N13 são os casos do contrato da funcionalidade 001.
- Prioridade da US4 não elimina dependência das movimentações: a interface nasce cedo,
  mas sua validação completa T029 ocorre após T046. Seguir o grafo, não executar
  um teste de fluxo completo antes de implementar as rotas necessárias.
- A aplicação de produção não recebe endpoints de diagnóstico para facilitar testes.
- Sem banco, Android, publicação ou commit automático neste incremento.

## Fase 1 — Configuração compartilhada

**Objetivo e validação**: Preparar os dois projetos novos, preservando SDK e domínio e acrescentando os projetos à solução existente.

- [X] T001 Conferir global.json, Finance.sln e Directory.Packages.props; verificar SDK 10.0.401 e runtimes .NET/ASP.NET Core 8 disponíveis, destinos livres e instruções locais. Registrar pré-requisitos em specs/002-contas-api/quickstart.md sem alegar implementação.
- [X] T002 [P] Criar src/Finance.Api/Finance.Api.csproj com dotnet new web -n Finance.Api -o src/Finance.Api --framework net8.0 --no-restore; manter Microsoft.NET.Sdk.Web, C# 12, nullable e implicit usings; não acrescentar pacotes de produção.
- [X] T003 [P] Criar tests/Finance.Api.Tests/Finance.Api.Tests.csproj com dotnet new xunit -n Finance.Api.Tests -o tests/Finance.Api.Tests --framework net8.0 --no-restore; configurar C# 12, nullable, IsTestProject e IsPackable false.
- [X] T004 Registrar Microsoft.AspNetCore.Mvc.Testing 8.0.31 em Directory.Packages.props; manter versões existentes de xunit, runner e Test SDK.
- [X] T005 Ajustar tests/Finance.Api.Tests/Finance.Api.Tests.csproj com PackageReference sem Version para os quatro pacotes planejados; PrivateAssets all no runner/Test SDK, remover coverlet gerado e teste de exemplo tests/Finance.Api.Tests/UnitTest1.cs se não houver trabalho preexistente.
- [X] T006 Adicionar referência de src/Finance.Api/Finance.Api.csproj para src/Finance.Domain/Finance.Domain.csproj e de tests/Finance.Api.Tests/Finance.Api.Tests.csproj para a API; incluir os dois projetos em Finance.sln sem duplicações.
- [X] T007 Preparar src/Finance.Api/Program.cs como host mínimo com Program público parcial para WebApplicationFactory, removendo somente o endpoint de exemplo gerado; não implementar regras nesta tarefa.
- [X] T008 Executar restore/build Release de Finance.sln e os testes atuais de tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj; verificar .gitignore para bin/obj/TestResults. Registrar linha de base em specs/002-contas-api/quickstart.md.

## Fase 2 — Fundação de erros e testes

**Objetivo e validação**: Bloqueia as histórias. Estabelecer teste HTTP isolado e tratamento de falhas sem acrescentar rotas de produção para testes.

- [X] T009 Escrever em tests/Finance.Api.Tests/ContratoEntradaTests.cs um teste de EC-06 usando WebApplicationFactory e falha injetada apenas no host de teste (por exemplo startup filter); exigir 500 application/problem+json com codigo erro_interno, mensagens genéricas e nenhum detalhe interno, inclusive em Development. Demonstrar falha antes do tratador.
- [X] T010 Implementar em src/Finance.Api/Errors/ProblemasHttp.cs a construção de Problem Details com type, title, status, detail e codigo, seguindo specs/002-contas-api/contracts/http.md; manter mensagens em português.
- [X] T011 Configurar em src/Finance.Api/Program.cs o tratador global de erros inesperados com diagnóstico no servidor e resposta 500 genérica; não expor DeveloperExceptionPage nem converter qualquer ArgumentException interna em erro do usuário.
- [X] T012 Executar o teste de EC-06 de tests/Finance.Api.Tests/ContratoEntradaTests.cs; comprovar isolamento do host por teste e recursos descartados. Não começar histórias com esta base falhando.

## Fase 3 — US1: Criar e consultar contas (P1; MVP técnico)

**Objetivo e validação**: Validação independente: criar e consultar contas sem movimentações; hosts diferentes não compartilham registros.

- [X] T013 [P] [US1] Escrever tests/Finance.Api.Tests/ContaCriacaoHttpTests.cs para US1-AC01, US1-AC02 e US1-AC04: 201/Location, nome normalizado, ID D não vazio, BRL, saldo string 0.00, nomes iguais com IDs distintos; nulo/ausente/tipo errado/vazio/branco rejeitados.
- [X] T014 [P] [US1] Escrever tests/Finance.Api.Tests/ContaConsultaHttpTests.cs para US1-AC03, US1-AC05 e US1-AC06: outro cliente no mesmo host consulta estado; ID inexistente 404, formato inválido/Guid vazio 400, maiúsculas aceitas e retorno minúsculo.
- [X] T015 [P] [US1] Escrever tests/Finance.Api.Tests/IsolamentoHostTests.cs para US1-AC07: criar em um host, encerrá-lo e consultar em host novo recebendo 404; não reutilizar singleton estático.
- [X] T016 [US1] Acrescentar em tests/Finance.Api.Tests/ContratoEntradaTests.cs EC-01/EC-03 de criação: corpo ausente/malformado, raiz incompatível, campos extras/protegidos, repetidos e capitalização errada; conferir 400/415 e todos os campos do erro. Executar os testes US1 e observar falhas de comportamento antes das regras.
- [X] T017 [US1] Criar src/Finance.Api/Contracts/ContaResponse.cs como snapshot imutável: id, titular, saldo textual com duas casas invariantes e moeda. Preservar restrições do modelo: "Não vazio; distinto; atribuído pela integração", "Regra do domínio, normalizado nas extremidades", "Não negativo, centavos e resultado exato" e "BRL; não armazenada como escolha do usuário".
- [X] T018 [US1] Implementar leitura de criação em src/Finance.Api/Serialization/LeitorRequisicao.cs com JsonDocument: exigir application/json (charset UTF-8 opcional), objeto, nomes exatos e somente titular string obrigatório; extras/duplicados precedem validação dos campos. Não usar defaults silenciosos.
- [X] T019 [US1] Implementar criação e consulta em src/Finance.Api/Services/ContasEmMemoria.cs: dicionário Guid → Conta e lock privados por instância, construir Conta antes de inserir, gerar Guid e repetir em colisão; copiar snapshot sob lock, nunca retornar entidade ou coleção mutável.
- [X] T020 [US1] Implementar POST /api/contas e GET /api/contas/{id} em src/Finance.Api/Endpoints/ContasEndpoints.cs: validar ID D sem route constraint guid; mapear erros de titular/ID/não encontrada, retornar 201 com Location e 200 com DTO conforme contrato.
- [X] T021 [US1] Registrar ContasEmMemoria singleton e endpoints em src/Finance.Api/Program.cs; conferir ausência de ID/HTTP/persistência em src/Finance.Domain/Entities/Conta.cs.
- [X] T022 [US1] Executar os testes US1 em tests/Finance.Api.Tests/Finance.Api.Tests.csproj e regressão do domínio; confirmar cenários US1-AC01–07 verdes, testes descobertos e sem ignorados.

## Fase 4 — US4: Experimentar visualmente (P1)

**Objetivo e validação**: Construir a interface após US1. Seu fechamento real depende de US2 e US3; executar T029 apenas após T046. Não marcar a história completa com movimentos simulados.

- [X] T023 [US4] Escrever tests/Finance.Api.Tests/PaginaTests.cs para GET /, /app.js e /styles.css, tipos de conteúdo, quatro operações, labels, aviso temporário e exemplos de US4-AC01/US4-AC04; observar falha antes de servir arquivos. Estes testes não executam JavaScript.
- [X] T024 [US4] Criar src/Finance.Api/wwwroot/index.html com titular, identificador editável, campo de valor textual/inputmode decimal, quatro botões e resultados; documentar ponto decimal e perda dos dados ao reiniciar. Garantir labels e navegação por teclado.
- [X] T025 [US4] Criar src/Finance.Api/wwwroot/styles.css para tornar formulários, foco, respostas e erros legíveis, sem framework/CDN e sem depender de cores para identificar resultado.
- [X] T026 [US4] Implementar src/Finance.Api/wwwroot/app.js com fetch às quatro rotas relativas; manter valor/saldo como strings, usar textContent e preencher ID após criação. Desabilitar botão enquanto pendente, reabilitar ao concluir, exibir status/erro atual, sem saldo calculado, Number/parseFloat ou retentativa automática. Falha de rede orienta consultar antes de repetir.
- [X] T027 [US4] Configurar UseDefaultFiles antes de UseStaticFiles em src/Finance.Api/Program.cs e perfil Finance.Api em src/Finance.Api/Properties/launchSettings.json com localhost:5080 e launchBrowser=true; não usar fallback SPA que mascare rota HTTP inexistente.
- [X] T028 [US4] Executar tests/Finance.Api.Tests/PaginaTests.cs e validar criação/consulta visual já disponíveis; registrar resultado parcial em specs/002-contas-api/quickstart.md, sem afirmar sucesso de depósitos/saques ainda não implementados.
- [X] T029 [US4] Após T046, executar no navegador todos os passos de specs/002-contas-api/contracts/interface.md: US4-AC01–04, saldo 60.00, rejeições, máximo numérico, reinício, teclado, pendência e falha de rede sem repetição. Registrar evidência real e IDE utilizada em specs/002-contas-api/quickstart.md; inspeção de HTML não substitui esta tarefa.

## Fase 5 — US2: Depositar recursos (P2)

**Objetivo e validação**: Validação independente: criar contas novas por HTTP e depositar; não requer saque nem página.

- [X] T030 [US2] Escrever testes de depósitos em tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs para US2-AC01–04, US2-AC06 e EC-05: acumulação, decimais exatos, zeros finais, homônimos, repetição e 404; combinar zero/-10/0.001/10.005 com saldo zero/100 e confirmar saldo/titular por GET após rejeição.
- [X] T031 [P] [US2] Escrever em tests/Finance.Api.Tests/PrecisaoHttpTests.cs US2-AC05 e N01, N02, N04, N05, N06, N10, N11 e depósito de N12, com expectativas textuais literais; exigir 422/capacidade_excedida ou precisao_insuficiente e GET preservado, aceitando M e N11 sem perda.
- [X] T032 [US2] Acrescentar em tests/Finance.Api.Tests/ContratoEntradaTests.cs EC-01–03 de depósito: campo valor ausente/nulo/numérico, gramática inválida, extras/duplicados, zeros à esquerda/zero negativo e entradas arredondáveis do contrato. Testar precedência: ID inexistente com texto -10 → 404, número JSON → 400. Observar testes vermelhos antes das regras.
- [X] T033 [P] [US2] Escrever em tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs dois depósitos 10.00 sobre saldo zero, liberados por barreira e aguardados com Task.WhenAll; ambos 200, saldo final 20.00, sem pressupor ordem de chegada.
- [X] T034 [US2] Implementar em src/Finance.Api/Serialization/ValorMonetarioTexto.cs a gramática e parse invariante com comparação canônica exata, removendo somente zeros insignificantes/sinal de zero. Rejeitar falha ou arredondamento como valor_invalido; preservar decimal de ponta a ponta sem teto M/100.
- [X] T035 [US2] Acrescentar leitura de movimentação em src/Finance.Api/Serialization/LeitorRequisicao.cs: "objeto com somente valor do tipo string obrigatório". Verificar forma/gramática antes do ID, deixando conversão exata após localização da conta; nunca validar usando Number/double.
- [X] T036 [US2] Acrescentar depósito em src/Finance.Api/Services/ContasEmMemoria.cs: busca, parse exato, chamada a Conta.Depositar e snapshot sob o mesmo lock; sem await na seção crítica, sem restauração manual de estado.
- [X] T037 [US2] Mapear POST /api/contas/{id}/depositos em src/Finance.Api/Endpoints/ContasEndpoints.cs e erros específicos em src/Finance.Api/Errors/ProblemasHttp.cs; respeitar ordem contratual e distinguir entrada 400, conta 404 e resultado 422.
- [X] T038 [US2] Executar testes de depósitos, precisão, entrada e concorrência em tests/Finance.Api.Tests/Finance.Api.Tests.csproj, mantendo US1 e domínio verdes; confirmar todas as rejeições por consulta independente.

## Fase 6 — US3: Sacar recursos (P3)

**Objetivo e validação**: Validação independente: preparar cada conta por criação/depósito HTTP; realizar saques sem usar estado de outros testes.

- [X] T039 [US3] Acrescentar em tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs US3-AC01–07: parcial/total, saldo insuficiente, inválidos antes do saldo em todas as combinações, jornada 85.50, centavos, zeros finais e inexistente; conferir código e estado após rejeição.
- [X] T040 [P] [US3] Acrescentar em tests/Finance.Api.Tests/PrecisaoHttpTests.cs N03, N07, N08, N09, parte saque de N12 e N13 via HTTP; verificar M menos 0.01 rejeitado por precisão, M menos 1 aceito e saque total de M.
- [X] T041 [US3] Acrescentar em tests/Finance.Api.Tests/ContratoEntradaTests.cs matriz de conteúdo/gramática/precisão de entrada também na rota de saques, protegendo titular e saldo contra campos extras; observar falhas antes de implementar Sacar na integração.
- [X] T042 [P] [US3] Acrescentar em tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs dois saques de 80.00 sobre 100.00 com barreira e Task.WhenAll; exigir um 200 e um 409/saldo_insuficiente e consulta final 20.00, sem depender da ordem de respostas.
- [X] T043 [US3] Acrescentar saque em src/Finance.Api/Services/ContasEmMemoria.cs usando o mesmo lock de consulta/depósito, Conta.Sacar e snapshot; preservar validação positiva/centavos anterior à disponibilidade e não escrever setters do domínio.
- [X] T044 [US3] Mapear POST /api/contas/{id}/saques em src/Finance.Api/Endpoints/ContasEndpoints.cs e SaldoInsuficienteException como 409 em src/Finance.Api/Errors/ProblemasHttp.cs; reutilizar leitura exata e erros de entrada/precisão/capacidade existentes.
- [X] T045 [US3] Executar a suíte de tests/Finance.Api.Tests/Finance.Api.Tests.csproj e tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj; confirmar US3, N01–N13 completos e ambas as situações de EC-04 sem regressões.
- [X] T046 [US3] Conferir as quatro rotas em src/Finance.Api/Endpoints/ContasEndpoints.cs contra specs/002-contas-api/contracts/http.md, incluindo snapshots consistentes e respostas HTTP; liberar a validação visual T029.

## Fase 7 — Revisão e conclusão

**Objetivo e validação**: Após todas as histórias e a jornada visual real, registrar resultados sem antecipar aprovação.

- [X] T047 Revisar src/Finance.Api/Finance.Api.csproj, src/Finance.Domain/Finance.Domain.csproj e src/Finance.Api/Services/ContasEmMemoria.cs contra a constituição: direção das referências, encapsulamento, ausência de estado static, banco, camadas extras e dependências monetárias indevidas.
- [X] T048 Executar restore/build Release/test de Finance.sln conforme specs/002-contas-api/quickstart.md, gerando TestResults/contas-api.trx; exigir testes descobertos, zero falhas e zero ignorados nos cenários obrigatórios.
- [X] T049 Conferir rastreabilidade dos 24 cenários, EC-01–06 e N01–N13 nos arquivos tests/Finance.Api.Tests/ e evidências visuais em specs/002-contas-api/quickstart.md; distinguir cobertura comportamental de percentual de linhas.
- [X] T050 Validar em Finance.sln quatro projetos e um único arquivo de solução; confirmar o perfil src/Finance.Api/Properties/launchSettings.json e o fluxo de iniciar/parar pela IDE no ambiente disponível. Documentar limitações reais em specs/002-contas-api/quickstart.md se a IDE não puder ser exercitada.
- [X] T051 Atualizar specs/002-contas-api/quickstart.md e specs/002-contas-api/tasks.md com comandos executados, contagem real de testes, TRX, resultado visual e impedimentos; marcar apenas tarefas efetivamente verificadas e refletir o estado implementado nos documentos da funcionalidade.

## Dependências e ordem de execução

```text
T001 → (T002 || T003) → T004 → T005 → T006 → T007 → T008
  → T009 → T010 → T011 → T012
  → US1: (T013 || T014 || T015) → T016 → T017 → T018 → T019 → T020 → T021 → T022
  → US4 parcial: T023 → T024 → T025 → T026 → T027 → T028
  → US2: (T030 || T031 || T033) → T032 → T034 → T035 → T036 → T037 → T038
  → US3: (T039 || T040 || T042) → T041 → T043 → T044 → T045 → T046
  → US4 conclusão: T029
  → T047 → T048 → T049 → T050 → T051
```

T030–T033 são escrita de testes antes das regras; executar a suíte vermelha quando o
conjunto estiver pronto. O mesmo vale para T039–T042. A ordenação gráfica entre tarefas
de teste não altera suas dependências de código.
US2 depende de US1 para preparar contas; US3 depende de US2 para preparar saldo.
US4 pode ter HTML/CSS/JS preparados após US1, mas seu aceite completo exige US2 e US3.
A validação visual pode revelar correções necessárias: implementá-las e repetir apenas
os testes afetados e o fechamento pertinente antes de declarar conclusão.

## Oportunidades de paralelismo

- Configuração: T002/T003, após T001, não fazem restore nem editam pacotes centrais.
- US1: T013/T014/T015 escrevem testes em três arquivos diferentes.
- US4: não há paralelismo recomendado no fluxo básico; HTML, seletores e script
  precisam permanecer coerentes. Seu desenvolvimento pode preceder movimentações
  conforme o grafo; não confundir renderização com história concluída.
- US2: T030/T031/T033 escrevem movimentações, precisão e concorrência em arquivos
  distintos; T032 continua depois os testes compartilhados de entrada.
- US3: T039/T040/T042 seguem a mesma divisão; todas dependem do checkpoint US2.
- Program.cs, ContasEndpoints.cs, ContasEmMemoria.cs, ProblemasHttp.cs e os testes
  compartilhados não devem receber edições concorrentes entre histórias.
- [P] indica oportunidade de trabalho, não obrigação de usar agentes paralelos.

## Rastreabilidade

| Requisito | Tarefas principais |
| --- | --- |
| FR-001 | T013, T014, T018–T022 |
| FR-002 | T013, T017, T019 |
| FR-003 | T014, T020, T026, T029 |
| FR-004 | T013, T018, T019, T020 |
| FR-005 | T030–T038, T039–T046 |
| FR-006 | T017, T020, T037, T044 |
| FR-007 | T009–T012, T016, T020, T032, T037, T041, T044 |
| FR-008 | T016, T030–T032, T036, T039–T044 |
| FR-009 | T015, T019, T021, T029 |
| FR-010 | T023–T029 |
| FR-011 | T026, T029 |
| FR-012 | T017, T026, T031–T036, T040, T041 |
| FR-013 | T019, T033, T036, T042, T043 |
| FR-014 | T024, T027–T029, T050, T051 |
| FR-015 | T009–T012, T016, T018, T032, T035, T041 |
| FR-016 | T026, T030 |

| Cenários e fronteiras | Evidência planejada |
| --- | --- |
| US1-AC01, US1-AC02, US1-AC04 | T013, T022 |
| US1-AC03, US1-AC05, US1-AC06 | T014, T022 |
| US1-AC07 | T015, T022, T029 |
| US2-AC01, US2-AC02, US2-AC03, US2-AC04, US2-AC06 | T030, T038 |
| US2-AC05 | T031, T038 |
| US3-AC01, US3-AC02, US3-AC03, US3-AC04, US3-AC05, US3-AC06, US3-AC07 | T039, T040, T045 |
| US4-AC01, US4-AC04 | T023, T028, T029 |
| US4-AC02, US4-AC03 | T029 após T046 |
| EC-01, EC-03 | T016, T032, T041 |
| EC-02 | T031, T032, T040, T041, T029 |
| EC-04 | T033, T042 |
| EC-05 | T030 |
| EC-06 | T009, T012 |
| N01, N02, N04, N05, N06, N10, N11 | T031 |
| N03, N07, N08, N09, N13 | T040 |
| N12 | T031 e T040, nos dois tipos de movimento |
| SC-001, SC-003, SC-004 | T048, T049 |
| SC-002 | T029 |
| SC-005 | T033, T042, T045 |
| SC-006 | T015, T024, T029 |

## Estratégia de entrega

1. MVP técnico: configuração, fundação e US1, com criação/consulta por HTTP demonstráveis.
2. Acrescentar interface visual P1 e validar criação/consulta; não anunciar saques antes
   das rotas. O MVP visual completo exige US2, US3 e T029.
3. Entregar depósitos e saques em incrementos, preservando testes anteriores.
4. Exercitar jornada real no navegador, revisar constituição e executar validação final.
5. Registrar evidências, deixando explícita a ausência de persistência nesta etapa.

**Resumo**: 51 tarefas; 8 de configuração, 4 de fundação, 10 de US1, 7 de US4,
9 de US2, 8 de US3 e 5 de conclusão. Nove tarefas marcadas [P].
Todos os itens foram executados; evidências de conclusão registradas abaixo.

## Evidências de implementação — 2026-10-01

- T001–T008: projetos adicionados à Finance.sln, pacotes centralizados e base de 60 testes
  do domínio aprovada; SDK e framework preservados.
- T009–T012: falha comportamental de EC-06 observada antes do tratador; após a alteração,
  api-foundation-green.trx com um teste aprovado.
- T013–T022: api-us1-red.trx com 26 falhas esperadas/um teste aprovado; após criação e
  consulta, 27 testes de API aprovados, além dos 60 do domínio.
- T023–T028: api-page-red.trx com quatro falhas esperadas/um aprovado; api-page-green.trx
  com 32 aprovados. Criação e consulta pelos botões confirmadas no Edge.
- T030–T038: api-us2-red.trx com 50 falhas esperadas/32 aprovados; api-us2-green.trx
  com 82 aprovados, incluindo parse exato e depósitos simultâneos.
- T039–T046: api-us3-red.trx com 47 falhas esperadas/83 aprovados (inclui um novo teste
  de ID de depósito já funcional); API passou a 130 testes aprovados.
- T029: jornada completa do contrato visual executada no Edge com Playwright,
  incluindo máximo numérico, erros, teclado, falha de rede e consulta após reinício real.
- T047–T049: referências e encapsulamento revisados; validação final Release sem
  avisos/erros, 190 testes aprovados (60 domínio + 130 API), zero falhas/ignorados.
  N01–N13 e cenários HTTP cobertos por testes; US4-AC02/03 cobertos também no navegador.
- T050: Finance.sln possui quatro projetos e é a única solução. Perfil Finance.Api
  iniciado/parado com sucesso. C# Dev Kit encontrado no VS Code; cliques da IDE
  não foram exercitados. Limitação e instrução para extensão C# registradas no guia.
- T051: quickstart atualizado com caminhos, comandos, contagens, capturas e limitações.
  Evidências locais em TestResults/, ignoradas pelo Git.
- ApiCenario.cs é um auxiliar de testes para criar host isolado e verificar contratos
  públicos sem repetir infraestrutura de teste; não amplia o domínio.
- Não houve implantação, banco de dados, criação de app Android ou commit.

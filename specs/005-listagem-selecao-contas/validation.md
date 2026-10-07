# Validação — Listagem e seleção de contas

**Conclusão**: implementação validada em 03/10/2026. Funcionalidade005 concluída.
**Ambiente**: Windows, SDK10.0.401, C#12, net8.0, SQL Server Express local, xUnit, Playwright/Edge. Finance.sln e cinco projetos mantidos, sem pacote novo.

## Resultados executados

| Verificação | Resultado | Evidência local |
| --- | --- | --- |
| Restore e base004 |291 testes aprovados:81 Domain+210 API; visuais004 aprovados | TestResults/005-baseline |
| Testes iniciais005 antes da rota |4 falhas pelo comportamento ausente (405) | TestResults/005-us1-red |
| Primeira rota de leitura |4 testes aprovados | TestResults/005-us1-green |
| Navegador antes da seção Contas | Falha pela ausência de data-abrir-conta | Execução listagem.py --scenario us1 |
| Busca/contrato antes da implementação |18 falhas esperadas e1 aprovação da consulta limitada | TestResults/005-us2-red |
| Testes005 completos após correção Unicode |25 aprovados | TestResults/005-green-final |
| Compilação Release |0 avisos,0 erros | dotnet build Finance.sln -c Release --no-restore |
| Domain sem FINANCE_TEST_SQLSERVER |81 aprovados | TestResults/005-domain-no-sql |
| Suíte completa Release |316 aprovados:81 Domain+235 API;0 falhas/ignorados | TestResults/005-full |
| Modelo EF | Nenhuma alteração desde a última migration | dotnet ef migrations has-pending-model-changes |
| saldo-apos-rejeicao.py |9 cenários aprovados; mensagem original, uma recuperação, nenhum retry; linha atualizada somente com recuperação válida | Script de regressão |
| extrato.py | Aprovado: posição, histórico parcial, páginas, falhas, respostas antigas e invalidação | Script de regressão |
| listagem.py | Aprovado: US1/US2/US3, identificação por teclado, busca/Enter, filtros pós-criação, páginas e concorrência | Script de regressão |
| listagem-real.ps1 | Criar/localizar/abrir/depositar100/sacar40, saldo60, dois movimentos; sem digitar GUID | TestResults/listagem-real.png |
| extrato-real.ps1 | Jornada004 e saque rejeitado preservados | TestResults/extrato-real.png |
| Ambiente manual, somente leitura |4 contas abertas; busca/limpeza; zero escrita HTTP; fotografia integral de Contas/Movimentacoes idêntica antes/depois | Executor temporário em TestResults/005-manual-read.ps1 |

Os executores reais usaram bancos FinanceTests_ próprios e encerraram seus hosts/bancos. A conferência manual usou porta livre, host próprio e somente GET; não executou migration. Nenhum host temporário foi deixado em execução. Artefatos TestResults são ignorados pelo Git.

## Correções e evidências de desenvolvimento

- C1: incluído o cenário de listagem atrasada com saldo60 liberada após depósito confirmar70. Detalhes e linha permanecem70.
- I1: status dos documentos atualizado conforme implementação e validação.
- Os testes de navegador foram preparados antes da integração; a ausência inicial da seção foi demonstrada. Os cenários adicionais de busca e concorrência foram executados como regressão sobre os estados implementados, sem alegar um ciclo vermelho individual para cada cenário.
- A primeira execução de busca encontrou1 falha real: CHARINDEX com termo Unicode de5001 unidades gerou SQL8152. O ensaio isolado com4000 passou. Corrigidos leitor, contrato e plano para **4000 unidades UTF-16 após Trim**, sem NUL.4001 é rejeitado explicitamente; nomes com mais de5000 permanecem completos, pesquisáveis por trecho. Detalhes e fonte oficial em research.md.
- Nenhum limite global de URL foi ampliado. URLs extensas podem ser rejeitadas pelo transporte antes do leitor; limites do leitor são testados diretamente.
- Leitura do SQL materializa21 registros no máximo, comprovado por interceptador, e não faz COUNT. A21ª linha também passa pela validação de estado persistido.

## Matriz de cobertura

| Aceites | Requisitos | Evidências |
| --- | --- | --- |
| US1-AC01 | FR-001 | ListagemHttpTests; carregamento automático em listagem.py |
| US1-AC02 | FR-002 | Abrir consulta conta/extrato por ID; troca sequencial e jornada real |
| US1-AC03 | FR-003/013 | Homônimos/saldo/sufixo iguais; ID completo e details acessível por teclado; nome HTML tratado como texto |
| US1-AC04 | FR-004/008 | Vazio com orientação de criação; criação selecionada e lista atualizada |
| US2-AC01 | FR-005 | ListagemBuscaTests: trecho, Trim, caixa/acento, espaços internos, %, _, [, barra, texto semelhante a SQL e nome longo |
| US2-AC02 | FR-004/005 | Vazio/espaços, sem correspondência e Limpar |
| US2-AC03 | FR-006 | ListagemPaginacaoTests:20+5, IDs únicos, desempate SQL, repetição estável, além-fim vazio e link codificado |
| US2-AC04 | FR-007 | Busca lenta substituída, Enter/Atualizar reiniciam página, navegação conserva seleção |
| US3-AC01 | FR-008 | Linha sincronizada por ID; nove cenários de rejeição; lista60 não sobrescreve70 |
| US3-AC02 | FR-004/009 | Falha da lista limpa resultados sem apagar conta confirmada |
| US3-AC03 | FR-009/010 | Saldo falho bloqueia movimentos; extrato falho libera conta confirmada; criação não repetida após erro da lista |
| US3-AC04 | FR-010/011 | Saldo/extrato de A atrasados não substituem B; sucesso/erro antigos ignorados; seleção não envia POST |
| Regras complementares | FR-011/012/013/014 | Fotografia SQL, rotulagem de saldos/ambiente, nomes como texto, leitor e parâmetros HTTP inválidos antes de conectar |

| Casos-limite | Evidência |
| --- | --- |
| EC-01/06 | Homônimos e colisões completas por teclado; nomes longos exatos; HTML sem execução |
| EC-02 | Zero,0.01 e79228162514264337593543950335.00 sem conversão monetária para Number |
| EC-03 | Outro host movimenta após listagem; GET da conta vê saldo novo |
| EC-04 |20+5 estáveis sem inclusão; documentação explica lista viva e atualização |
| EC-05 | verificarId fora do filtro, correspondente em outra página e inexistente; navegador distingue mensagens |
| EC-07 | Versões/abortos independentes e bloqueio de ID/seleção/escrita durante POST/recuperação |
| EC-08 | Fotografia antes/depois de listar/buscar/paginar/abrir/extrato; parâmetros inválidos400 |
| EC-09 | Seção Contas e aviso do ambiente de estudo, sem atribuir propriedade por usuário |
| EC-10 | Falhas independentes; criação não repetida e erro original de movimento preservado |

**SC-001**: um clique abre conta e extrato. **SC-002**:12 aceites cobertos acima.
**SC-003**:20+5 distintos comprovados. **SC-004**: correspondências literais exatas verificadas.
**SC-005**: respostas atrasadas não restauram seleção/saldo anterior.
**SC-006**: precisão e fotografia SQL preservadas.
**SC-007**: jornada real termina em60 e dois movimentos, sem copiar identificador.

## Gates constitucionais finais

- Domain permanece sem referência a Infrastructure/EF/API; encapsulamento e regras monetárias não foram modificados.
- Consulta de descoberta pertence à Infrastructure; parâmetros são enviados por FromSqlInterpolated, collation constante.
- Mapper e ContaResponse reutilizados; sem arredondamento, soma de saldos ou armazenamento novo.
- Sem migration, alteração de snapshot ou normalização de dados existentes.
- Testes por comportamento de domínio/HTTP/SQL/navegador;316 aprovações preservam a base291 e acrescentam25 verificações.
- Sem hooks de extensão: .specify/extensions.yml ausente na conferência final.

## Limitações deliberadas

Lista viva por offset, sem atualização contínua nem fotografia entre páginas. Novos cadastros podem deslocar páginas. Busca/ordenação podem varrer dados; não foi prometido SLA nem escala irrestrita. O escopo continua local e educacional, sem autenticação, Android ou hospedagem.

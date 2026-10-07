# Plano de implementação — Assistente financeiro pessoal

**Branch real**: master (mantida). **Data**:2026-10-03.
**Entrada**: [spec.md](spec.md). **Status**: desenho técnico revisado; backend US1 validado; integração Android pendente, conforme [validation.md](validation.md).
O identificador006 retornado pelo Spec-Kit aponta a pasta, não uma branch criada.

## Resumo

Entregar a jornada pessoa → captura Android autorizada → registros pessoais → resumo → IA.
Nubank, Itaú e Bradesco são origens desejadas, com suporte por formato comprovado.
Formatos validados e dados financeiros completos permitem confirmação automática; ausência de
data usa o primeiro recebimento local, marcado como estimado. Demais casos exigem revisão.

Separar o novo domínio do laboratório Conta/Depositar/Sacar. Nenhum saldo bancário será controlado.
Decisões e fontes estão em [research.md](research.md); contratos em [contracts](contracts/http.md).

## Contexto técnico

| Item | Decisão |
| --- | --- |
| Linguagem e SDK | Backend C#12/net8.0 existente; SDK10.0.401 mantido. Android C# em net10.0-android, independente do framework do servidor |
| Aplicativo | .NET for Android nativo; Activity, layouts Android e serviço NotificationListenerService em C#. Android26+ como piso inicial de teste; incluir Android36 na matriz |
| Dependências existentes | ASP.NET Core, EF Core.SqlServer8.0.31, xUnit e pacotes centrais preservados |
| Novas dependências planejadas | Identity.EntityFrameworkCore8.0.31; Microsoft.Data.Sqlite8.0.31 para fila local. Registrar versões em Directory.Packages.props na implementação |
| Persistência | SQL Server Express; AssistenteDbContext e catálogo próprio FinanceAssistente, sem migrar FinanceEstudos; SQLite privado cifrando payloads no Android |
| IA | Adaptador HTTP para Ollama local no PC, opcional e desligado até configuração/autorização. Modelo configurável e avaliado antes de habilitar; sem contratação ou download automático |
| Testes | xUnit de domínio/parsers/fila, HTTP com SQL real, instrumentação Android e jornadas reais com dados anonimizados |
| Escala inicial | Estudo local, duas pessoas de teste, até10000 registros/pessoa na validação, páginas20; não é garantia de escala de produção |
| Metas propostas de verificação | API de lista/resumo p95 até1s no conjunto local10000, excluindo rede externa; medição a executar. Callback de notificação não espera HTTP ou IA |
| Limites operacionais | Body de observação até32KiB; campos de texto limitados em contracts/http.md; fila até10000 itens, sem descarte silencioso; IA timeout30s |
| Evidência local | Workload android36.1.69 instalado. maui-windows existe, mas não maui-android. Não instalar workloads nesta etapa |
| Restrições | Sem conta bancária simulada, sem operações financeiras, sem migração automática de dados históricos, sem prometer captura completa |

## Verificação constitucional

| Princípio | Antes da pesquisa | Após desenho |
| --- | --- | --- |
| I — domínio independente | Reutilizar separação existente | Aprovado: entidades pessoais em Domain, sem Android/EF/Identity/IA |
| II — encapsulamento | Não abrir setters | Aprovado: confirmação/correção/exclusão por métodos, validar antes de mutar |
| III — invariantes | Despesa não depende de saldo | Aprovado: pendência, confirmação e origem protegidas; sem reaproveitar regra de saque |
| IV — decimal | Precisão e capacidade explícitas | Aprovado: valores decimal exatos, transporte string; somas com verificação de representabilidade |
| V — simplicidade | Evitar refazer base | Aprovado: monólito modular, um app Android; sem broker, microserviços ou repositório genérico |
| VI — testes | Testes observáveis por história | Aprovado: isolamento de pessoas, duplicidade, datas, resumos e IA fundamentada |
| Contexto de produto | Assistente com autorização e dados parciais | Aprovado: laboratório isolado, consentimento e análise limitada aos registros próprios |

Gates de desenho aprovados. Aprovação não equivale a testes executados.
Viabilidade de captura e formatos bancários são gates de implementação documentados; nenhum banco
está declarado compatível antes das evidências.

## Estrutura do projeto

### Documentação desta funcionalidade

- spec.md, plan.md, research.md, data-model.md, quickstart.md.
- contracts/http.md: identidade, ingestão, revisão, resumo e IA.
- contracts/android.md: captura, fila, conexão e interface.
- [tasks.md](tasks.md) gerado por speckit-tasks; análise revista após correções I1/I2; implementação em preparação.

### Código planejado

- src/Finance.Domain/Assistente/: MovimentacaoPessoal, origem da data, estados e regras monetárias.
- src/Finance.Infrastructure/Assistente/: contexto, Identity, persistência, parsers por banco e adaptador de IA.
- src/Finance.Api/Assistente/: endpoints, autorização e serviços de aplicação; orquestração existente continua na API.
- src/Finance.Android/: aplicativo nativo e serviço Android, fila cifrada, cliente HTTP e telas.
- src/Finance.Mobile.Core/: lógica portátil de identidade de eventos/fila, sem Android; net8.0 para testar com xUnit e consumir no appnet10.
- tests/Finance.Domain.Tests/Assistente/ e tests/Finance.Api.Tests/Assistente/: ampliar projetos existentes.
- tests/Finance.Mobile.Core.Tests/: novo xUnit para protocolo de eventos/fila.
- tests/Finance.Android.Tests/: instrumentação em emulador/aparelho.
- tests/Fixtures/Notificacoes/: somente exemplos anonimizados/sintéticos, separados por banco/formato e com origem da evidência.

Finance.sln continua a única solução. Criar filtro Finance.Backend.slnf para build/test sem workload
Android; filtro referencia a mesma solução, não é solução concorrente. Novos projetos só na implementação.

## Desenho e sequência

### 1. Identidade e fronteira com o laboratório

Configuração explícita ModoAplicacao=Laboratorio ou Assistente; ausência conserva o modo antigo
durante desenvolvimento, mas perfis do app pessoal selecionam Assistente obrigatoriamente.
No modo Assistente, não mapear /api/contas nem servir a página pública antiga.
Usar apenas ConnectionStrings:Assistente; nunca fallback para Finance.
Contexto/migrations novos, catálogo diferente validado no startup. Testes falham se ambos os
modos forem habilitados ou o catálogo pessoal coincidir com o laboratório.
Não copiar nem atribuir contas históricas a pessoas.

Identity com email/senha, nome de exibição no perfil, UserId Guid e email único normalizado.
Proposta técnica: tokens proprietários do Identity (não JWT), acesso30min e refresh7dias.
Exigir security stamp vigente em toda requisição pessoal, além da autenticação padrão.
Logout online atualiza stamp, invalidando todos os acessos da pessoa; documentar esse alcance.
Logout offline apaga credenciais locais imediatamente e pausa captura/envio; revogação remota
só é confirmada após contato autenticado com o servidor. Não afirmar revogação instantânea offline.
Confirmação/recuperação por email via IEmailSender; para desenvolvimento, caixa de testes local,
sem expor códigos pela API. Sem SMTP configurado, não apresentar recuperação como operacional.

Toda consulta/mutação inclui PessoaId obtido da identidade autenticada, nunca do corpo.
Filtro global EF como proteção adicional, não substituto de predicados e FKs compostas.
ID alheio retorna404; acesso sem autenticação401. Rotas pessoais sem cache compartilhado.
Segredos no servidor; tokens e payloads no Android protegidos por chave do Keystore.
Persistir keyring Data Protection fora do Git, protegido por DPAPI no Windows e ApplicationName
próprio do assistente; proteger também texto bruto pendente. Testar restart e perda de chave
com erro explícito, sem recuperação silenciosa nem exposição do conteúdo.

### 2. Registros e importação

Observação é evidência; MovimentacaoPessoal é seu resultado. Parser determinístico por banco/formato
produz campos ou motivos de pendência; nunca consultar IA para autorizar lançamento automático.
Banco é identificado pelo aplicativo permitido, não pelo nome escrito na mensagem.
Catálogo de pacotes e versões aceitas nasce da prova em aparelho, não de identificadores inventados.

Persistir observação e resultado na mesma transação com unicidade
(PessoaId, InstalacaoId, EventoId). Reenvio idêntico retorna resultado existente;
mesma identidade com conteúdo diferente retorna409, sem sobrescrever.
Manter tombstone após descarte/exclusão para que reenvio não ressuscite gasto.
Duas compras iguais não são duplicatas apenas por valor/texto.
Atualizações Android ambíguas vão para revisão, sem confirmação automática.

BRL; valor positivo, centavos exatos e representável em decimal. Reutilizar a técnica de
decomposição inteiro decimal(29,0)+centavos existente, com validação de ida/volta e sem alterar Conta.
Soma/diferença em decimal exige detectar perda de centavos além de OverflowException:
usar decomposição inteira exata como verificador (BigInteger somente auxiliar, não tipo monetário);
se resultado não for representável exatamente, retornar422 capacidade_excedida sem total parcial.
Não diminuir limites do laboratório implicitamente.

### 3. Datas, revisão e resumo

DateOnly para data da movimentação; DateTimeOffset para recebimento; preservar data local e offset
originais do celular. Data explícita inválida/ambígua exige revisão; só ausência permite estimativa.
Modo de confirmação e procedência da data são campos independentes.
Corrigir uma data estimada marca procedência informada; não altera evento nem primeiro recebimento.
Atualização/exclusão exige rowversion/If-Match; conflito412 pede recarregar, nunca sobrescrever.

Resumo usa registros confirmados não excluídos, intervalo inclusivo e filtros por pessoa.
Categorizações ainda não identificadas formam grupo explícito; não são omitidas.
Exibir contagem de datas estimadas e cobertura parcial. Nunca denominar diferença de “saldo”.
Categorias iniciais fixas e fontes textuais corrigíveis, sem cadastro complexo de taxonomias.
Listagem aceita fonte por igualdade ordinal após Trim, preservando caixa/acentos; semFonte=true
seleciona o grupo não identificado e não pode ser combinado com fonte. Os agrupamentos usam a mesma igualdade.
O modelo mínimo de Instalacao e seu mapeamento pertencem à US1, antes das observações e fixtures;
a autorização de captura e as rotas de instalação continuam na US2.

### 4. Android e privacidade

Detalhes em contracts/android.md. App nativo reduz dependências e mantém estudo em C#.
Captura precisa da autorização nas configurações do sistema e da seleção dentro do app.
Revogar/desligar captura impede novas coletas e pausa o envio de pendências; mostrar opção
de retomar ou descartar após nova autorização. Registros já resolvidos permanecem.

Fila persistente por pessoa, envio com o mesmo EventoId, backoff limitado;401 pausa para renovar
acesso,4xx de contrato exige intervenção,429/503/rede permitem reenvio idempotente.
Não guardar notificações de outros apps. Texto bruto local é apagado após confirmação de
recebimento pelo servidor; no servidor, apagar na resolução do candidato. Pendente expira em30dias,
remove texto e registra motivo, sem confirmar valores. Não registrar texto/tokens em logs.
Tombstones guardam IDs e HMAC de conteúdo (segredo servidor), sem texto bruto.
Excluir backups automáticos dos arquivos sensíveis do app. Desinstalação pode perder fila local:
não prometer recuperação retroativa.

### 5. IA como assistência, sem autoridade financeira

Ollama local é a primeira implementação de IAnaliseFinanceira, por HttpClient no servidor.
Modelo escolhido por configuração e ensaio de capacidade; sem acoplar domínio a fornecedor.
Consentimento por pessoa e por versão da finalidade; revogar impede novas chamadas.
Enviar apenas projeção necessária de registros próprios, sem email, tokens, texto bruto
ou outros usuários. Nunca permitir tools, SQL ou ações de escrita ao modelo.

Duas perguntas-base inicialmente (maiores gastos/origem das entradas), categoria sugerida por
registro, período obrigatório. Backend calcula totais e monta citações; saída estruturada só
seleciona IDs/grupos permitidos e códigos de observação. Texto visível e números são compostos
pelo servidor com templates; não publicar narrativa arbitrária do modelo como fato.
Categoria sugerida precisa ser aceita pela pessoa; isso não bloqueia confirmação automática
da movimentação. Usar resposta insuficiente/indisponível sem inventar justificativa.
IA não tem SLA de qualidade presumido; testes verificam schema, referências e ausência de alteração.

## Validação e entrega incremental

1. Prova Android com dados sintéticos e coleta de exemplos anonimizados dos três bancos.
   Pode ocorrer em paralelo à US1, sem tratar prova sintética como suporte real.
   A falta de dispositivo não bloqueia backend/fundação: separar o checkpoint backend
   da execução Android T003, obrigatória para validar a integração móvel.
2. US1: domínio pessoal/Identity/isolamento e revisão com fixtures; preservar regressão001–005 no modo Laboratorio.
3. US2: captura, fila, interpretação validada e testes reais por banco, incluindo data estimada.
4. US3: filtros/resumos e edição com concorrência.
5. US4: adaptador real de IA mais fake de testes; consentimento, schema, referências e falhas.
6. Matriz final:15 FR,19 aceites (4+7+4+4),10 EC e10 SC; verificar contagem ao gerar tasks.

O planejamento original não comprovou suporte bancário. Testes executados durante a implementação
estão em validation.md; não confundir testes da fundação com homologação bancária.
Sem fixtures reais anonimizadas de uma origem, sua tarefa de homologação permanece aberta.
A ausência não impede construir contratos/fila/domínio com fixtures sintéticas.

## Controle de complexidade

Nenhuma violação constitucional identificada. Contexto/banco novos isolam dados pessoais sem
reescrever o laboratório; Mobile.Core existe para testar eventos sem aparelho; adaptadores de parser
e IA representam integrações concretas. Não introduzir CQRS, event sourcing ou mensageria nesta fase.

## Ajustes tecnicos do incremento Android - 2026-10-04

- Instrumentacao usa uma pequena ponte Java InstrumentacaoNativa no APK de testes. Evita a
  falha de inicializacao de callbacks Mono no processo alvo. App e regras permanecem C#.
- Activities com nomes explicitos no manifesto e navegacao explicita, validadas em aparelho.
- Formularios iniciais montados em C# nativo por TelaBase, em vez de repetir layouts XML;
  permanece a separacao entre cliente HTTP, sessao, apresentacao e captura.
- APK Debug completo com EmbedAssembliesIntoApk=true; trimming desativado neste incremento
  para preservar serializacao dinamica dos envelopes. Publicacao Release nao homologada.
- Fila usa SQLiteOpenHelper fornecido pelo Android, sem novo pacote nativo SQLite;
  payload AES-GCM/Keystore; dominio e Mobile.Core continuam sem dependencia Android.
- tools/Preparar-AndroidLocal.ps1 exporta somente certificado publico local e configura adb reverse.
  Recurso de confianca restrito a localhost e APK Debug; Release usa configuracao padrao do sistema.
- Primeira captura faz revisao manual de todos os formatos. Pacotes observados no aparelho:
  com.nu.production, com.itau, com.bradesco. Presenca do pacote nao homologa seu conteudo.
- Importacao exige chave HMAC persistente em Assistente:Importacao:ChaveHmac (user-secrets local).
  Nao substituir essa chave a cada execucao: ela sustenta a verificacao das reentregas.


## Incremento de apresentação e documentação — 04/10/2026

Reutilizar TelaBase e componentes nativos existentes, sem nova biblioteca ou framework.
Centralizar cores, espaçamento em dp, fontes em sp, rótulos persistentes, seções e estilos
de botões. Preservar handlers, contratos HTTP, campos e identificadores usados pela instrumentação.
O tema claro explícito mantém contraste entre controles e fundos. Este incremento é visual;
não altera regras de domínio, autenticação ou sincronização. Compilar o APK e executar a
instrumentação existente quando houver aparelho; conferir manualmente fonte ampliada,
teclado, rolagem e áreas de toque. Não confundir build com aprovação visual.
Guias em docs/ explicam uso, arquitetura, comparação com Delphi e prioridades; README aponta
para eles e deve refletir o código atual. Próximas mudanças de navegação exigem cenários de UI
antes da implementação conforme T024/T026/T041/T056.

## Plano do incremento UX01–UX05

Manter Activities nativas: AcessoActivity, CadastroActivity e RecuperacaoActivity, todas auxiliares não exportadas. Não trocar framework nem adicionar pacotes. Manter tokens e contratos atuais. Senhas não passam em Intent/Bundle.
TelaBase fornece Spinner com rótulos/códigos distintos e DatePickerDialog; controles mantêm valores no formulário durante falhas. Um conversor portátil em Mobile.Core/Apresentacao valida valores textuais com cultura invariável e comparação exata após parse, evitando arredondamento por capacidade decimal. Testes xUnit primeiro; cenários nativos de navegação antes das telas. Sem aparelho, registrar instrumentação escrita/compilada como pendente de execução.
Registro financeiro continua BRL, string F2, data ISO e If-Match; nenhuma migration. Mudança de rótulo não altera códigos do servidor. Não resolver neste incremento preservação de edição após processo Android morto/rotação; essa matriz continua pendente em T024–T027.

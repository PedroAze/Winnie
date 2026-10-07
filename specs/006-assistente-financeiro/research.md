# Pesquisa e decisões — Assistente financeiro pessoal

**Data**:2026-10-03. Pesquisa documental e inspeção local; não é prova de funcionamento no aparelho.
Pesquisa Android delegada conforme speckit-plan. Decisões abaixo são escolhas para este projeto.

## R1 — Plataforma móvel

**Decisão**: .NET for Android nativo, C#, net10.0-android; backend permanece net8.0/C#12 com SDK10.0.401.
**Razão**: produto pede Android e estudo C#; workload android já instalado. O app e servidor se comunicam
por HTTP, sem exigir TFM igual. MAUI acrescentaria uma camada multiplataforma sem requisito atual.
**Alternativas**: MAUI facilita UI compartilhada futura; Kotlin acrescenta outra linguagem; adiar UI
impediria validar a origem central dos dados.
**Fontes**: [Introdução .NET for Android](https://learn.microsoft.com/en-us/dotnet/android/getting-started/),
[serviço Android](https://developer.android.com/reference/android/service/notification/NotificationListenerService).

## R2 — Captura e compatibilidade bancária

**Decisão**: NotificationListenerService nativo, autorização pelo sistema, seleção interna de origens,
checagem de pacote e formatos validados. Callbacks apenas enfileiram.
**Razão**: acesso técnico a notificações não comprova que um banco exponha valor/data suficientes.
**Alternativas**: SMS e Open Finance mudam escopo; screenshots/OCR não são a origem pedida.
**Limitação**: callbacks podem representar publicação e atualização; key não é comprovante bancário.
Reinício não recupera todas as notificações históricas. Conteúdo sensível pode ser restringido pelo
Android; alterações de banco/OS exigem nova validação.
**Fontes**: [NotificationListenerService](https://developer.android.com/reference/android/service/notification/NotificationListenerService),
[StatusBarNotification.getKey](https://developer.android.com/reference/android/service/notification/StatusBarNotification#getKey()),
[restrições Android15](https://developer.android.com/about/versions/15/behavior-changes-all#otp-redaction).

## R3 — Duplicidade e ausência de evidência

**Decisão**: UUID persistido no primeiro evento aceito pelo coletor; reenvios conservam esse UUID.
Índice único por pessoa/instalação/evento no servidor. Não deduplicar globalmente por texto/valor.
**Razão**: duas compras iguais são possíveis. Mesmo key pode ter atualizações; conteúdo mudado não
deve sobrescrever registro já confirmado. Incerteza encaminhada à revisão.
**Alternativas**: hash de texto elimina eventos legítimos; confiar em entrega única perde dados.
**Base**: US2-AC03/05 e análise da identidade Android; protocolo detalhado no contrato.

## R4 — Identidade e isolamento

**Decisão**: Identity8 com EF, tokens bearer próprios; filtrar por pessoa e validar stamp em cada
acesso pessoal. A validação adicional é decisão do projeto para logout, não comportamento
automático garantido pelo bearer padrão.
**Razão**: aproveitar senha/lockout/refresh existentes sem inventar criptografia. Logout online
invalida todos os tokens da pessoa; offline só garante encerramento local imediato.
**Alternativas**: provedor OIDC externo pode ser evolução; JWT próprio adiciona gestão de chaves.
**Fontes**: [Identity API](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-8.0),
[filtros EF](https://learn.microsoft.com/en-us/ef/core/querying/filters).

## R5 — Dinheiro, datas e concorrência

**Decisão**: decimal e decomposição persistida existente; DateOnly para dia de competência,
DateTimeOffset e dia local original para captura. rowversion impede edição perdida.
**Razão**: data estimada é escolha confirmada, não instante de upload. Despesa não exige saldo.
Soma deve detectar perda de precisão, não apenas exceção de overflow.
**Alternativas**: float/Number violam constituição; usar sempre UTC para dia altera registros perto
da meia-noite; decimal(18,2) reduziria alcance por conveniência sem necessidade.
**Fontes**: código ValorMonetarioPersistido existente e
[concorrência EF](https://learn.microsoft.com/en-us/ef/core/saving/concurrency).

## R6 — IA e fundamentação

**Decisão**: adaptador Ollama no PC, sem contratação automática, modelo configurável validado por
ensaio. Solicitar saída estruturada; validar referências contra conjunto autorizado. Totais e
frases factuais são produzidos pelo servidor. Sem texto livre não verificável nos resultados.
**Razão**: JSON bem formado não garante fatos verdadeiros. Objetivo inicial são duas perguntas
e categorias sugeridas; não exige chatbot aberto.
**Alternativas**: fornecedor hospedado envolve configuração/custos/dados; regras fixas são fallback
para resumo, mas não devem ser anunciadas como IA.
**Fontes**: [structured outputs](https://docs.ollama.com/capabilities/structured-outputs),
[chat HTTP](https://docs.ollama.com/api/chat).

## R7 — Execução local e entrega

**Decisão**: API no PC e aparelho/emulador de teste, banco pessoal separado e TLS.
Emulador usa endereço do host apropriado; aparelho físico usa rede local ou redirecionamento USB.
Certificado confiável de desenvolvimento, nunca callback global que aceite qualquer certificado.
**Alternativas**: hospedagem é etapa posterior; HTTP irrestrito com dados reais não é objetivo.
**Fonte**: [serviços locais no Android](https://learn.microsoft.com/en-us/dotnet/maui/data-cloud/local-web-services?view=net-maui-10.0).

## Evidências que a implementação ainda deve obter

- Modelos de aparelho/Android, pacotes reais selecionados e exemplos anonimizados de cada banco;
  teste de publicação, atualização, retirada, religamento e permissão revogada.
- Fixtures positivas/negativas por formato. No planejamento, Nubank/Itaú/Bradesco estão desejados,
  não homologados.
- Modelo local de IA que atende schema em português e cabe no PC; custo/latência medidos.
- Testes de logout/refresh/stamp, conflito de edição, fila offline e limpeza de dados.
Essas são tarefas de validação delimitadas; não são lacunas a preencher inventando resultados.

## R8 — Sincronização nativa

**Decisão**: JobScheduler com conectividade para retry eventual e envio com app aberto.
**Razão**: evita pacote adicional no app Android nativo; não promete horário exato.
**Alternativa**: WorkManager foi considerado na pesquisa delegada, reservado para necessidades de composição.
**Fontes**: [JobScheduler](https://developer.android.com/reference/android/app/job/JobScheduler),
[JobInfo](https://developer.android.com/reference/android/app/job/JobInfo.Builder),
[Keystore](https://developer.android.com/privacy-and-security/keystore).

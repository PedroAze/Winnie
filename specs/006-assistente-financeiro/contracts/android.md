# Contrato de captura e interface Android

**Estado**: acesso e captura inicial implementados, validacao parcial em validation.md. Pacotes constatados no aparelho; nenhum formato bancario homologado.

## Telas e fluxo

Acesso → perfil → origens e autorização → início (entradas/despesas/diferença) →
movimentações e pendências → detalhe/correção → análise.
Mostrar banco, data e rótulos “Incluído automaticamente” / “Data estimada” quando aplicáveis.
Resumo é dos registros disponíveis; nunca saldo oficial. Pendências mostram o motivo.
Dados de outra pessoa não permanecem na tela após logout/troca de acesso.
Sem IA: exibir indisponibilidade na área de análise e manter resumo/revisão acessíveis.

## Captura

Serviço C# derivado de NotificationListenerService, com declaração nativa e
BIND_NOTIFICATION_LISTENER_SERVICE; autorização pela tela de configurações do sistema.
Iniciar processamento após conexão do listener. Reavaliar autorização ao retomar app.
POST_NOTIFICATIONS não substitui o acesso às notificações de outros aplicativos.
Somente perfil pessoal inicialmente; cenários de perfil corporativo/limitação de dispositivo
precisam ser identificados como não suportados quando a captura não estiver disponível.

Selecionar bancos no app apenas após identificar pacotes reais instalados. Não aceitar o título
“Nubank” como prova da origem. Criar catálogo revisado de pacote/versão e parser com fixtures.
Descartar notificação agrupadora, propaganda e códigos de acesso reconhecidos, sem upload.
Notificação desconhecida de origem selecionada vai a revisão, sem lançar valor automaticamente.

## Identidade de evento e reenvio

No primeiro callback aceito, persistir UUID, primeiroRecebimento e data local original atomicamente
com o payload. Índice local por pessoa/instalação/key/postTime e conteúdo ajuda reconhecer repetição
técnica, mas não comprova identidade de transação bancária.
Mesmo callback inalterado dentro da mesma ocorrência conserva UUID. Remoção encerra ocorrência;
uma nova publicação posterior é evento novo. Conteúdo diferente na mesma key vira atualização
relacionada e pendente, nunca mutação automática do registro confirmado.

Se reinício, reaproveitamento de key ou postTime não permitir decidir entre repetição e nova
ocorrência, apresentar revisão por possível duplicidade; não fundir compras iguais em silêncio.
Callbacks sem alteração que representem dois eventos indistinguíveis são uma limitação de evidência:
o assistente não pode garantir que recuperou duas transações. Validar casos por banco/aparelho.
Notificações ainda ativas após reconectar podem ser reconciliadas; isso não constitui histórico.

## Fila e segurança local

SQLite no diretório privado, payload AES-GCM com chave no Android Keystore, nonces únicos;
tokens protegidos separadamente, nunca em Preferences em texto puro. Excluir arquivos de backup.
Particionar por pessoa autenticada; transferência de fila entre pessoas é proibida.
Perda de chave não autoriza upload de conteúdo indecifrável; informar perda local e permitir limpar.

Sincronização ao abrir app e JobScheduler nativo com conectividade, tarefa persistente e
permissão de boot quando necessária; sem promessa de execução imediata em segundo plano.
Backoff exponencial de30s até1h, respeitando Retry-After; timeout30s; um envio por evento.
Limite10000 itens: sinalizar fila cheia e interromper novas coletas, sem apagar pendências.
401 tenta refresh uma vez, depois pede login. Mesma pessoa pode retomar fila; outra não.
Revogação/desligamento pausa coleta e envio; descartar fila requer ação explícita da pessoa.
Logout limpa tokens/telas e pausa coleta; não apaga registros no servidor.

## Prova por banco

Para Nubank, Itaú e Bradesco, coletar exemplos anonimizados consentidos:
entrada, despesa, sem data, duas despesas iguais legítimas, atualização/repetição,
conteúdo truncado, agrupador e aviso não financeiro. Não exigir que o banco produza todos;
documentar casos ausentes e não alegar suporte a eles.
App emissor sintético valida infraestrutura; somente notificações do app real validam pacote/parser.
Fixtures registram esperado, procedência e versão. Nunca commitar dados reais identificáveis.

## Conexão com o PC

Backend pessoal em porta própria (proposta5081 HTTPS); não disputar5080 do laboratório.
Emulador: host alcançável por10.0.2.2. Aparelho físico: endereço da rede ou redirecionamento USB.
Certificado de desenvolvimento com SAN compatível e CA de teste confiável somente no perfil Debug.
Release mantém validação padrão; não aceitar certificados arbitrariamente.
Primeiros testes de transporte usam somente dados sintéticos.


## Incremento UX01–UX05 — 05/10/2026

AcessoActivity apenas entrada/navegação; CadastroActivity e RecuperacaoActivity são Activities
internas, não exportadas. Senhas/códigos não passam em Intent/Bundle. As rotas não mudam.
Revisão usa seleção de tipo/categoria e DatePickerDialog; rótulos legíveis mapeiam códigos
existentes. ValorDigitado valida vírgula/ponto sem agrupamento e sem arredondamento; contrato
permanece BRL/string F2/data ISO/If-Match. Falhas antes ou durante envio mantêm os controles
na Activity atual; recriação do processo/Activity não está homologada. T078/T079 exigem aparelho.

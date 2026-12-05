# Tarefas: publicação do assistente na Azure

- [ ] T001 Validar `dotnet build Finance.sln --no-restore` e os testes pertinentes ao backend antes de qualquer publicação.
- [ ] T002 Criar `tools/azure/` com modelos locais ignorados pelo Git para variáveis de publicação, sem valores secretos.
- [ ] T003 Preparar pacote Release de `src/Finance.Api/Finance.Api.csproj` em artefato local ignorado pelo Git.
- [ ] T004 Criar grupo de recursos e serviços Azure somente após aprovação explícita do responsável, usando somente App Service F1 e registrando região, nomes e custo estimado.
- [ ] T005 Configurar Azure SQL pela oferta gratuita com `AutoPause` ao atingir o limite, sem habilitar continuidade cobrável e sem liberar acesso público além do necessário.
- [ ] T006 Exportar backup verificável do banco local antes de copiar qualquer dado para Azure SQL.
- [ ] T007 Aplicar migrations e migrar os dados do assistente para Azure SQL; validar usuário e contagens agregadas.
- [ ] T008 Configurar App Settings do App Service com `ModoAplicacao`, conexão do assistente e credenciais Pluggy, sem versionar segredos.
- [ ] T009 Publicar o pacote da API e verificar resposta HTTPS, autenticação e logs sem dados pessoais.
- [ ] T010 Adaptar a configuração de endpoint em `src/Finance.Android/` para diferenciar URL local e URL pública.
- [ ] T011 Gerar APK de produção assinado com a URL pública e validar login/painel usando rede móvel.
- [ ] T012 Documentar operação, retorno ao ambiente local e a limitação de SMTP em `docs/` e no quickstart da funcionalidade.
- [ ] T013 Configurar alertas de orçamento e da métrica de franquia do banco, documentando que alertas não interrompem recursos.

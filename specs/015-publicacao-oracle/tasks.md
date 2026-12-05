# Tarefas: publicação Oracle Always Free

- [X] T001 Criar `Dockerfile` multi-stage ARM64 para `src/Finance.Api/Finance.Api.csproj`.
- [X] T002 Adaptar `ProtecaoAssistente` para configuração segura em Linux com key ring persistente e segredo de proteção, preservando o comportamento Windows local.
- [X] T003 Criar testes para validar falha segura quando a configuração Linux obrigatória estiver ausente.
- [X] T004 Criar `deploy/oracle/compose.yaml` com API, PostgreSQL interno, volumes persistentes e proxy HTTPS.
- [X] T005 Criar modelos `.env.example` sem segredos e adicionar os arquivos reais ao `.gitignore`.
- [X] T006 Criar endpoint de saúde sem dados pessoais e validar API no Compose local.
- [X] T007 Documentar criação manual da VM Always Free, regras de rede, DNS, backup e retorno em `specs/015-publicacao-oracle/quickstart.md`.
- [X] T008 Construir e testar imagem ARM64 localmente ou por buildx, sem publicar imagem.
- [X] T009 Preparar checklist de pré-deploy e pós-deploy, sem criar recursos Oracle automaticamente.

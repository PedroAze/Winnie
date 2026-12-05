# Plano técnico: publicação do assistente na Azure

## Decisões

- Publicar `Finance.Api` em Azure App Service com .NET 8 e HTTPS gerenciado pela plataforma.
- Criar Azure SQL Database separado para o catálogo pessoal do assistente, usando a oferta gratuita com `AutoPause` ao alcançar o limite mensal. O banco de estudos não será publicado nesta etapa.
- Usar App Service Free F1 exclusivamente para aprendizado. Nenhum plano Basic, Standard, Premium, serviço de observabilidade pago, IP dedicado ou redundância geográfica entra no primeiro deploy.
- Usar as migrations EF Core existentes para criar e atualizar o esquema. Antes da troca, exportar uma cópia do banco local e validar a restauração/migração no banco hospedado.
- Configurar `ModoAplicacao=Assistente` e as chaves de configuração por App Settings do App Service. A convenção para seções é `__`, por exemplo `ConnectionStrings__Assistente` e `Pluggy__ClientSecret`.
- Nunca gravar valores de conexão, segredo Pluggy, senha SMTP ou chaves de publicação em `appsettings*.json`, scripts ou documentação. Um arquivo local ignorado pelo Git pode servir de entrada ao procedimento.
- Manter a API em `net8.0`, mesmo com SDK 10.0.401 definido em `global.json`; SDK e framework de destino são decisões distintas.
- Após a URL HTTPS ser conhecida, gerar um APK de produção com a URL pública da API no lugar de `https://localhost:5081/api/assistente/`. A variante local continua apontando para o computador por USB.
- Não executar migrations automaticamente a cada inicialização da API. Aplicá-las como etapa explícita de publicação, para evitar alteração inesperada de dados.

## Configurações necessárias no ambiente hospedado

| Chave | Finalidade | Obrigatória na primeira publicação |
| --- | --- | --- |
| `ModoAplicacao` | Seleciona o assistente pessoal | Sim |
| `ConnectionStrings__Assistente` | Acesso ao Azure SQL | Sim |
| `Pluggy__ClientId` | Integração Open Finance | Sim |
| `Pluggy__ClientSecret` ou `Pluggy__ApiKey` | Integração Open Finance | Sim |
| `Assistente__Email__Host` e demais opções SMTP | Confirmação de e-mail e recuperação de senha | Não, somente antes de habilitar novos cadastros em produção |

## Procedimento de publicação

1. Validar build e testes do backend localmente.
2. Criar um grupo de recursos, App Service Plan, App Service, servidor Azure SQL e banco na região brasileira disponível.
3. Restringir firewall do Azure SQL para o App Service e, temporariamente, para a máquina administrativa durante a migração.
4. Exportar backup do banco local antes da migração; preservar a cópia local como plano de retorno.
5. Aplicar o esquema e migrar os dados para Azure SQL; validar usuário, conexões e totais por contagem agregada, sem expor transações em logs.
6. Definir App Settings e Connection Strings no App Service sem inserir segredos em arquivos versionados.
7. Publicar o pacote da API, testar endpoint autenticado e monitorar logs sem dados sensíveis.
8. Atualizar a URL no Android, compilar APK assinado, instalar no aparelho e validar em rede móvel.
9. Criar alertas de orçamento e de consumo para visibilidade. Eles não são uma trava de cobrança; a proteção efetiva é manter os SKUs gratuitos e o banco em `AutoPause`.

## Verificação constitucional

- Domínio: nenhuma dependência de Azure entra em `Finance.Domain`.
- Encapsulamento e invariantes: a publicação não altera regras de negócio nem permite escrita direta fora da API.
- Valores monetários: banco e API preservam os tipos monetários existentes; a migração exige validação de dados antes da troca.
- Simplicidade: App Service e Azure SQL reutilizam a API ASP.NET e SQL Server já estudados, sem introduzir contêiner ou orquestrador nesta etapa.
- Testes: o plano inclui build, testes pertinentes, verificação autenticada e teste real de acesso no Android.

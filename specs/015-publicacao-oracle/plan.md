# Plano técnico: publicação Oracle Always Free

## Decisões

- Usar uma VM Oracle Cloud Always Free ARM com Ubuntu e Docker Compose.
- Publicar API e PostgreSQL na mesma VM inicialmente; apenas o proxy HTTPS recebe tráfego público. PostgreSQL permanece em rede interna do Compose, sem mapeamento de porta externa.
- Usar proxy reverso com renovação automática de certificado TLS para encaminhar HTTPS à API.
- Construir imagem multi-arquitetura compatível com ARM64 e usar .NET 8 como framework de destino.
- Substituir a dependência exclusiva de DPAPI Windows por proteção de dados compatível com Linux, mantendo o key ring em volume persistente privado. A chave de proteção em repouso será fornecida como segredo de ambiente e nunca versionada.
- Manter migrations como etapa explícita de deploy; a API não migra automaticamente ao iniciar.
- Transferir banco após backup, usando ferramenta de dump/restauração PostgreSQL e validação por contagens agregadas.

## Segurança

- Liberar na Oracle somente TCP 80 e 443; SSH somente para IP administrativo durante a instalação.
- Não publicar porta 5432.
- Arquivo de ambiente e volumes persistentes ficam fora do Git e com permissões apenas do usuário de deploy.
- Logs não incluem connection strings, tokens Pluggy, e-mails ou conteúdo de transações.

## Verificação constitucional

- Nenhuma dependência de Oracle, Docker ou HTTP entra em `Finance.Domain`.
- O domínio e regras monetárias permanecem inalterados.
- A adaptação de proteção de dados pertence à API/infraestrutura e será coberta por testes de configuração.
- O uso de uma VM e Compose reduz serviços extras para o objetivo de aprendizado.

## Riscos conhecidos

- Capacidade Always Free pode não estar disponível imediatamente na região; não selecionar recurso pago como alternativa automática.
- Uma VM única não oferece alta disponibilidade. Backups e retorno local mitigam perda operacional, não substituem redundância.
# Publicação na Oracle Cloud Always Free

Este guia prepara uma publicação pessoal do Finance API em uma única VM Oracle Cloud. Ela mantém a API, o proxy HTTPS e o PostgreSQL em contêineres Docker. O PostgreSQL não recebe porta pública.

> Execute a criação da VM somente quando tiver disponibilidade **Always Free** confirmada no portal. Não selecione uma forma ou disco pago como substituto.

## O que existe hoje

- PostgreSQL local: cópia funcional de retorno, usada pelo desenvolvimento atual.
- `deploy/oracle/compose.yaml`: ambiente de produção a ser executado na VM.
- `deploy/oracle/.env`: arquivo local ignorado pelo Git, com senhas e chaves.
- `deploy/oracle/secrets/keyring-protection.pfx`: certificado que protege os tokens persistidos pelo ASP.NET; ele também é ignorado pelo Git.
- `GET /health`: rota pública que responde `{"status":"ok"}` e não contém dados financeiros.

O Compose da Oracle usa volumes Docker para o banco, o key ring e certificados TLS. Não remova esses volumes ao atualizar a aplicação.

## Pré-requisitos da VM

1. Criar uma instância elegível Always Free com Ubuntu ARM64, com disco de inicialização também elegível na oferta gratuita.
2. Criar uma chave SSH e guardar a chave privada em local seguro.
3. No Security List ou NSG da Oracle, liberar TCP `80` e `443` para a internet. Durante a instalação, liberar TCP `22` somente para o seu IP atual.
4. Criar um registro DNS `A`, por exemplo `api.seudominio.com`, apontando para o IP público da VM. O DNS deve estar propagado antes de solicitar HTTPS.
5. Conectar por SSH e instalar Docker Engine e o plugin Docker Compose conforme a documentação oficial do Docker para Ubuntu.

O Caddy solicitará e renovará o certificado HTTPS automaticamente depois que o domínio apontar para a VM e as portas 80/443 estiverem acessíveis. Não use um endereço IP como `FINANCE_DOMAIN` em produção.

## Preparar os arquivos no servidor

No computador local, crie um pacote sem segredos versionados e copie-o para o diretório do usuário de deploy na VM. Na VM, o diretório sugerido é `/opt/finance-api`.

1. Copie o repositório ou faça `git clone` privado na VM.
2. Entre em `deploy/oracle`.
3. Copie `.env.example` para `.env` e preencha:
   - `POSTGRES_PASSWORD`: senha longa e exclusiva do banco hospedado.
   - `KEYRING_CERTIFICATE_PASSWORD`: senha do certificado PFX.
   - `FINANCE_DOMAIN`: seu domínio HTTPS, por exemplo `api.seudominio.com`.
   - `PLUGGY__CLIENTID` e `PLUGGY__CLIENTSECRET`: as credenciais reais somente se for habilitar sincronização Pluggy.
4. Copie `keyring-protection.pfx` para `deploy/oracle/secrets/` no servidor. Nunca coloque esse arquivo no Git nem no APK.
5. Restrinja permissões dos segredos no Linux:

```bash
chmod 600 .env secrets/keyring-protection.pfx
```

## Primeira subida do banco e API

Dentro de `deploy/oracle` na VM, execute as migrations uma única vez antes de iniciar a API:

```bash
docker compose --profile migrate run --rm migrations
docker compose up -d --build
docker compose ps
curl -fsS https://api.seudominio.com/health
```

O resultado esperado de `health` é:

```json
{"status":"ok"}
```

Confira que `docker compose ps` mostra portas públicas somente no serviço `proxy` (`80` e `443`). `api` e `postgres` devem aparecer sem portas publicadas.

## Transferir dados com segurança

A primeira publicação deve manter o PostgreSQL local intacto até a validação externa.

1. Pare sincronizações e crie um dump lógico no PostgreSQL local.
2. Copie o dump para a VM por canal seguro, como `scp`.
3. Pare temporariamente a API hospedada para evitar gravações concorrentes.
4. Restaure o dump no banco da VM usando `pg_restore` ou `psql`, conforme o formato do dump.
5. Suba a API novamente e valide login, perfil, conexões, painel e sincronização pelo celular em rede móvel.
6. Só depois conserve o dump como backup e mantenha a cópia local como retorno inicial.

Não execute uma restauração sobre o banco da VM sem criar antes um dump do estado atual dela.

## Backup, atualização e retorno

Backup do banco (exemplo dentro do diretório de deploy):

```bash
docker compose exec -T postgres pg_dump -U finance -d finance_assistente -Fc > finance-$(date +%F).dump
```

Guarde o dump fora da VM. Um backup somente no mesmo disco não protege contra perda da VM.

Para atualizar o código:

```bash
git pull
docker compose --profile migrate run --rm migrations
docker compose up -d --build
docker compose ps
curl -fsS https://api.seudominio.com/health
```

Para parar a aplicação sem apagar dados:

```bash
docker compose stop
```

Para iniciar novamente:

```bash
docker compose up -d
```

Evite `docker compose down -v`, pois `-v` remove os volumes persistentes do PostgreSQL, key ring e certificados.

Se uma atualização falhar, restaure a versão anterior do código/imagem e, se necessário, o último dump validado. A cópia PostgreSQL local continua sendo a alternativa de retorno durante esta fase.

## Checklist antes de publicar

- [ ] A instância e o disco estão identificados como Always Free no portal Oracle.
- [ ] Não há recurso pago selecionado.
- [ ] Portas públicas limitadas a 80/443; SSH restrito ao IP administrativo.
- [ ] O DNS resolve para o IP público da VM.
- [ ] `.env` e o PFX existem na VM, possuem permissões restritas e não estão no Git.
- [ ] As variáveis Pluggy foram conferidas sem imprimir seus valores em terminal ou logs.
- [ ] Há um dump local recente e recuperável.
- [ ] O aplicativo Android usa a URL HTTPS final, sem `localhost` ou IP privado.

## Checklist depois de publicar

- [ ] `https://api.seudominio.com/health` retorna HTTP 200.
- [ ] Login e painel funcionam pelo celular usando dados móveis.
- [ ] O PostgreSQL não pode ser acessado pela porta 5432 a partir da internet.
- [ ] Reiniciar `api` preserva a sessão e o acesso aos dados protegidos.
- [ ] Foi criado e testado um backup PostgreSQL.
- [ ] O portal Oracle mostra somente recursos Always Free que você reconhece.

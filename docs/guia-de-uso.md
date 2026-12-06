# Guia de uso do assistente financeiro

Situação em 05/12/2026. Para entender o que acontece por dentro, leia [Entenda o Winnie](entenda-o-winnie.md); para a lista de rotas, [Rotas e fluxos](rotas-e-fluxos.md).

## 1. O que o Winnie faz hoje

O Winnie reúne, com sua autorização, contas e cartões dos seus bancos via **Open Finance (Pluggy)** e ajuda a entender entradas e gastos. Ele **não** movimenta dinheiro, não paga contas e não apresenta os números importados como saldo oficial do banco.

| Recurso | Situação |
| --- | --- |
| Cadastro, confirmação de email, login e perfil | Funcionando |
| Conectar banco pelo widget Pluggy e sincronizar | Funcionando; conexões antigas sem dono no provedor exigem vínculo administrativo ([quickstart 007](../specs/007-open-finance-pluggy/quickstart.md)) |
| Visão geral com contas, cartões e resumo mensal | Funcionando |
| Histórico com filtros (período, instituição, conta, sentido, categoria, busca) | Funcionando, 25 por página |
| Categorias: sugestão automática e regras aprendidas por estabelecimento | Funcionando; sugestões podem errar e devem ser revisadas |
| Enriquecimento por CNPJ (BrasilAPI) | Funcionando quando a descrição contém um CNPJ válido |
| Análise de despesas por categoria | Funcionando; validação visual com dados reais pendente (spec 018) |
| Captura de notificações do Android | Legado; código preservado, não é mais o caminho principal (seção 7) |
| Conciliação automática (transferência entre contas próprias, fatura do cartão) | Pendente |
| Análise com IA | Pendente |
| Uso pela internet, sem o PC | Preparado (`deploy/oracle`), mas não publicado |

## 2. O que precisa estar ligado

O celular executa as telas. O PC executa a API e o PostgreSQL. O Mailpit recebe os emails de teste. O ADB (cabo USB ou depuração sem fio) com `adb reverse` faz o `localhost:5081` do celular chegar à API do PC.

| Peça | Para que serve | Precisa ficar aberta? |
| --- | --- | --- |
| Docker Desktop + container `winnie-postgres` | Guardar os dados pessoais | Sim |
| API, iniciada pelo F5 | Receber as chamadas do app | Sim, enquanto usa o app |
| Mailpit | Confirmação e recuperação de acesso em desenvolvimento | Só para operações que enviam email |
| ADB (USB ou sem fio) com ponte 5081 | Ligar o app à API do PC | Sim |
| VS Code | Editar, compilar e depurar | É a ferramenta de trabalho, não o servidor |

No VS Code, abra a pasta `G:\Projetos\Winnie` e use o terminal PowerShell dessa pasta.

```powershell
.\tools\postgres\Iniciar-PostgreSql.ps1      # sobe o PostgreSQL (primeira vez: -CriarConfiguracao)
.\tools\Iniciar-EmailLocal.ps1 -Abrir        # Mailpit
.\tools\Preparar-AndroidLocal.ps1            # ponte adb reverse 5081, após reconectar o celular
```

Inicie a API com F5 na configuração **Finance Assistente (Android - HTTPS 5081)** e confira `Now listening on: https://localhost:5081`. No navegador do PC, `https://localhost:5081/health` deve responder `{"status":"ok"}`. Não inicie uma segunda API enquanto a primeira está rodando.

A API do assistente usa só PostgreSQL. A connection string (`ConnectionStrings:Assistente`) fica em arquivo local ignorado pelo Git; se a sua configuração antiga ainda tiver `Assistente:Banco:Provedor=SqlServer`, remova a linha (`PostgreSql` continua aceito).

## 3. Criar seu acesso

1. Na tela de entrada, toque em **Criar cadastro**.
2. Preencha **Email** e **Senha** e toque em **Cadastrar**. Use uma senha própria do Winnie (mínimo de seis caracteres, com maiúscula, minúscula, número e símbolo) — nunca a senha do banco.
3. No PC, abra o [Mailpit](http://127.0.0.1:8025) e clique no link de confirmação. Neste ambiente o email não chega ao Gmail/Outlook.
4. No celular, toque em **Voltar para entrar**, informe email e senha e toque em **Entrar**.
5. Em **Meu perfil**, preencha seu nome e toque em **Salvar perfil**.

**Continuar sessão** reutiliza o acesso guardado no aparelho. **Esqueci minha senha** envia um código para o Mailpit; preencha o código e a nova senha na mesma tela.

## 4. Conectar um banco

1. Menu → **Contas → Conectar banco**.
2. O widget da Pluggy abre dentro do app. Escolha a instituição e autorize lá. A senha do banco é digitada no widget da Pluggy, não no Winnie.
3. Ao concluir, o app envia o identificador da conexão para a API, que confirma no provedor que ela é sua antes de gravar.
4. Na visão geral, toque em **Atualizar dados**. A sincronização busca contas e todas as páginas de transações de cada conta.

Se uma conta falhar e outras não, a tela mostra **atualização parcial**: as que terminaram ficam salvas; a que falhou não grava nada pela metade. Tente de novo depois.

**Contas → Contas conectadas** lista conexões, contas e as 100 transações mais recentes de cada conta. Para ver tudo, use o Histórico.

## 5. Histórico, categorias e análise

**Movimentações → Histórico** mostra as transações importadas, 25 por página, por padrão dos últimos 30 dias. Filtre por período, instituição, conta, entrada/saída, categoria ou texto.

- **Sugerir categorias automaticamente** classifica por palavra-chave as transações ainda sem categoria (ex.: "ifood" → Alimentação).
- **Identificar estabelecimentos por CNPJ** procura CNPJ nas descrições e busca o nome do estabelecimento na BrasilAPI.
- Tocar numa transação abre o detalhe: escolha a **categoria**, escreva uma **descrição pessoal** e marque a **revisão**.

Ao escolher uma categoria, o Winnie **aprende uma regra** para aquele estabelecimento: as próximas compras no mesmo lugar já chegam com a categoria. A regra usa só as letras da descrição, então `LOJA DO ZE 0001` e `Loja do Ze 0002` contam como o mesmo lugar. Uma categoria que você escolheu nunca é trocada por sugestão automática.

**Organização → Regras de categoria** lista as regras aprendidas; dá para remover uma regra ou reaplicá-las às transações sem categoria.

**Movimentações → Análise por categoria** mostra quanto saiu em cada categoria no período, separando contas bancárias e cartões. Transferências e transações descartadas não entram no total.

Categorias disponíveis: Alimentação, Moradia, Transporte, Saúde, Educação, Lazer, Assinaturas, Salário, Transferência, Investimentos e Outros.

## 6. Sair e onde os dados ficam

**Sair** remove o acesso local e pede ao servidor que revogue suas sessões. Sem conexão, essa revogação remota não fica confirmada.

Os dados pessoais ficam no PostgreSQL do PC, em volume Docker. No celular ficam apenas credenciais protegidas pelo Android Keystore, preferências visuais e, se a captura legada estiver ativa, uma fila SQLite cifrada. Desinstalar o app não apaga seus dados do servidor.

**Remover esta conexão** (em Contas conectadas) apaga também as contas e transações importadas dela, de uma vez.

## 7. Captura de notificações (legado)

Antes do Open Finance, o Winnie capturava notificações dos apps dos bancos (spec 006). O código continua em **Organização → Capturar notificações bancárias** e **Movimentações → Pendências**: você autoriza o acesso às notificações no Android, escolhe os bancos e depois confere cada pendência manualmente. Nenhum formato de banco foi homologado e os textos expiram em 30 dias. Detalhes no [quickstart 006](../specs/006-assistente-financeiro/quickstart.md).

## 8. Instalar uma versão nova do app

F5 inicia só a API; não instala o APK novo. Com o celular conectado e autorizado:

```powershell
.\tools\Instalar-AndroidLocal.ps1               # com vários aparelhos: -Serial <id>
```

O script compila em Debug (artefatos em `.local/android-install`) e instala com `-r`, preservando os dados do app. Se falhar, leia o erro antes de desinstalar: desinstalar apaga credenciais e a fila local.

## 9. Problemas mais comuns

| Sintoma | O que verificar |
| --- | --- |
| "Sem conexão com a API" | API rodando em HTTPS 5081 e ponte ADB ativa; rode `.\tools\Testar-ConexaoAndroid.ps1` |
| API não sobe: erro de banco | Docker Desktop aberto e `winnie-postgres` saudável (`docker ps`) |
| HTTP 404 na raiz do site | Esperado: o modo Assistente não tem página na raiz; teste `/health` |
| DLL bloqueada / MSB3027 | Pare a API anterior (Shift+F5 ou Ctrl+C) e compile de novo |
| Banco conectado não aparece | Pode ser conexão antiga sem dono no provedor: veja o [quickstart 007](../specs/007-open-finance-pluggy/quickstart.md) |
| Atualização parcial | Alguma conta falhou no provedor; as demais foram salvas. Tente de novo mais tarde |
| Muitas tentativas (429) | Aguarde o período informado |
| Nova aparência não apareceu | O APK do celular também precisa ser reinstalado |

Para os testes automatizados e a configuração de outro PC, veja [Arquivos de apoio](arquivos-de-apoio.md) e o [quickstart de validação local](../specs/016-validacao-local/quickstart.md).

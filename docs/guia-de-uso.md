# Guia de uso do assistente financeiro

Situação em 05/10/2026. Novo fluxo instalado: navegação entre entrada, cadastro e recuperação validada no aparelho. Revisão autenticada ainda em validação. Comece por este guia; depois leia [como o código funciona](guia-do-codigo.md)
e [a ordem das próximas entregas](proximos-passos.md).

## 1. O que estamos construindo

Um aplicativo pessoal para organizar informações de receitas e despesas percebidas em
notificações do Android. Ele não movimenta dinheiro nem consulta o saldo oficial dos bancos.
Notificações podem faltar, estar incompletas ou representar o mesmo acontecimento; por isso,
receber um texto e confirmar uma movimentação são etapas diferentes.

Exemplo: o celular recebe uma notificação sobre uma compra de R$ 32,50. O app pode guardar
essa observação para conferência. Você verifica o texto, informa valor, data e categoria e
confirma o registro. Isso registra uma despesa no assistente; não realiza outra compra.

| Recurso | Situação atual |
| --- | --- |
| Cadastro, confirmação de email, login e perfil | Implementados; acesso básico validado anteriormente no aparelho |
| Captura, fila local e envio | Código inicial implementado; falta validar a jornada completa e falhas no aparelho |
| Revisão e confirmação de observações | Backend implementado; telas iniciais disponíveis, matriz visual completa pendente |
| Leitura automática dos formatos dos bancos | Pendente; Nubank, Itaú e Bradesco previstos, nenhum formato homologado |
| Lista geral de movimentações confirmadas e filtros | Pendente; hoje há detalhe de registro, não um histórico navegável completo |
| Resumos por mês, categoria e origem | Pendente |
| Análise com IA | Pendente |
| Uso independente do PC, pela internet | Pendente; ambiente atual é local, com USB |

## 2. O que precisa estar ligado

O celular executa as telas. O PC executa a API e o SQL Server. O Mailpit recebe os emails
de teste. A ponte USB permite que o aplicativo alcance a API deste PC.

| Peça | Para que serve | Precisa ficar aberta? |
| --- | --- | --- |
| API, iniciada pelo F5 | Receber solicitações e executar as operações | Sim, enquanto o app precisa do servidor |
| Serviço SQL Server Express | Guardar os dados pessoais | Sim; é um serviço do Windows |
| SSMS | Inspecionar o SQL Server | Não; fechar o SSMS não desliga o banco |
| Mailpit | Receber confirmação e recuperação de acesso em desenvolvimento | Para operações que enviam esses emails |
| Cabo e depuração USB | Conectar o app à API na configuração atual | Sim, para comunicação local |
| VS Code | Editar, compilar e depurar | É a ferramenta de trabalho; não é o servidor em si |

No VS Code, abra a pasta `G:\Projetos\Winnie`. Os comandos abaixo são executados no
terminal PowerShell dessa pasta. Não abra ou altere os arquivos `.targets` do SDK para
corrigir erros do projeto: eles são ferramentas de compilação.

Depois de reiniciar ou reconectar o celular:

```powershell
.\tools\Preparar-AndroidLocal.ps1
.\tools\Iniciar-EmailLocal.ps1 -Abrir
```

Inicie a API com `Program.cs` aberto e F5 na configuração local já preparada. Confira
`Now listening on: https://localhost:5081`. Se o F5 da extensão voltar a escolher outra porta,
consulte o diagnóstico da extensão no [quickstart](../specs/006-assistente-financeiro/quickstart.md).
Não inicie uma segunda API enquanto a primeira está rodando.

## 3. Criar seu acesso

1. Na tela de entrada, toque em **Criar cadastro** para abrir o formulário próprio.
2. Nessa tela, preencha **Email** e **Senha** e toque em **Cadastrar**.
3. Use senha própria do assistente, com pelo menos seis caracteres, incluindo maiúscula,
   minúscula, número e símbolo. Não use a senha do banco.
4. No PC, abra [Mailpit](http://127.0.0.1:8025). Abra a mensagem e o link de confirmação.
   Neste ambiente o email fica nessa caixa local, não chega ao Gmail ou Outlook.
5. No celular, toque em **Voltar para entrar**. Informe email e senha na tela de entrada e toque em **Entrar**.
6. Em **Meu perfil**, preencha seu nome e toque em **Salvar perfil**.

Confirmar o email habilita o acesso. Salvar o perfil cria/atualiza a identificação pessoal
usada pelo assistente. Faça isso antes de ativar a captura.

**Continuar sessão** reutiliza o acesso guardado no aparelho. Se não houver acesso válido,
entre novamente. **Reenviar confirmação** fica na tela de cadastro e usa o email informado nela.
**Esqueci minha senha** abre outra tela: informe seu email, toque **Enviar código**, consulte
o Mailpit e preencha o código recebido e a nova senha. Toque **Salvar nova senha** e volte
para entrar. As senhas não são transferidas entre as telas.

## 4. Configurar notificações

Em **Meu perfil → Configurar captura**:

1. Marque os bancos desejados que estiverem instalados.
2. Toque em **1. Autorizar acesso no Android**. O sistema abre sua tela de permissões.
3. Se concordar, autorize o assistente e volte ao app.
4. Toque em **2. Ativar bancos selecionados**.

São duas escolhas: a permissão do sistema e os bancos selecionados dentro do app.
A permissão do Android é ampla; o código do assistente filtra os pacotes selecionados antes
de armazenar o conteúdo. Desmarcar bancos e reativar atualiza a seleção. O app não busca
extratos anteriores nem notificações antigas. O código inicial precisa ser conferido com
notificações reais de cada banco antes de prometer captura confiável.

**Pausar captura e envio** interrompe a coleta/envio local. **Consultar fila** mostra os itens
ainda não enviados. **Enviar pendências agora** tenta transmiti-los, se houver autorização
e acesso válidos. O Android também agenda tentativas; não há garantia de envio instantâneo.

**Descartar fila local** apaga os textos ainda guardados localmente para a pessoa atual,
após confirmação. Isso não apaga registros que já chegaram ao servidor.

## 5. Conferir uma notificação

Abra **Revisar notificações → Carregar pendências**. Escolha um item pela origem e data.
Uma pendência ainda não é uma movimentação confirmada. Como não há formatos homologados,
a interpretação financeira é manual nesta versão.

| Campo | Como preencher hoje | Exemplo |
| --- | --- | --- |
| Valor | Positivo, vírgula ou ponto decimal, sem R$ e sem milhar | `32,50` |
| Tipo | Escolha na lista; seleção obrigatória | Saída |
| Data | Toque em Escolher data e use o calendário | `04/10/2026` |
| Categoria | Escolha uma opção na lista | Alimentação |
| Fonte | Origem/destino descritivo opcional | `Mercado do bairro` |
| Descrição | Observação opcional | `Compras do almoço` |

Categorias: Alimentação, Moradia, Transporte, Saúde, Lazer, Educação, Compras, Serviços,
Remuneração, Outras e Não identificada. Você não precisa digitar seus códigos.
A moeda é BRL. Uma saída usa valor positivo e a opção Saída, não valor negativo.
Informe no máximo duas casas decimais: `32,50` ou `32.50`. Não use `1.234,56`: digite
`1234,56`. Valores inválidos são rejeitados antes do envio, sem arredondar ou limpar o formulário.
O calendário mostra dia/mês/ano; cancelar mantém a data anterior.
A data de recebimento sugerida pode ser diferente da data real da compra: confira antes de salvar.

Toque **Confirmar movimentação**. O detalhe confirmado permite correção e exclusão.
Se outra operação alterou o registro, **Recarregar registro** obtém a versão atual antes
de salvar novamente. A confirmação remove o texto bruto da pendência. Descartar uma
pendência ou excluir um registro exige confirmação; não há desfazer.
Textos de pendências expiram em 30 dias. Eles não são um arquivo permanente de notificações.

**Limitação importante:** depois de sair desse detalhe, ainda não há uma lista geral de
movimentações confirmadas para reencontrar todos os registros. Essa é uma próxima entrega,
junto com filtros e resumos. Não confunda “Carregar pendências” com consultar todo o histórico.

## 6. Sair e entender onde os dados ficam

**Sair** pausa a captura e remove o acesso local. Com conexão, também solicita revogação
das sessões no servidor. Sem conexão, essa revogação remota não está confirmada.
**Limpar acesso deste aparelho** fica na tela de recuperação e pede confirmação; não apaga seu cadastro,
não apaga movimentações e não equivale a revogar sessões no servidor.

O SQL Server guarda os dados do assistente no catálogo pessoal, separado do exercício antigo.
No celular há credenciais protegidas e uma fila SQLite de envio com conteúdo cifrado.
Desinstalar o app não é uma forma de apagar a pessoa do servidor.

## 7. Instalar uma versão nova do app

F5 com `Program.cs` aberto inicia a API. Isso não instala automaticamente um APK atualizado.
Para receber o ajuste visual, conecte o aparelho, autorize a depuração e execute:

```powershell
.\tools\Preparar-AndroidLocal.ps1
dotnet build src/Finance.Android -c Debug
$adbFinance = 'C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe'
& $adbFinance install -r 'src/Finance.Android/bin/Debug/net10.0-android/br.com.finance.assistente-Signed.apk'
```

O `-r` atualiza a instalação compatível sem solicitar limpeza de dados. Se a instalação
falhar, leia o erro antes de desinstalar: desinstalar pode remover a fila local.
Esses comandos pressupõem um aparelho autorizado conectado; com vários, selecione o serial.

## 8. Problemas mais comuns

| Sintoma | O que verificar |
| --- | --- |
| Sem conexão com a API | API em HTTPS 5081, cabo/depuração e ponte USB; rode `tools/Testar-ConexaoAndroid.ps1` |
| HTTP 404 na raiz do site | Não há página web pessoal na raiz; isso não testa as rotas de autenticação |
| DLL bloqueada / MSB3027 | Pare a API anterior com Shift+F5 ou Ctrl+C no terminal que a iniciou; depois compile |
| Acesso negado | Email confirmado, senha correta e sessão válida |
| Muitas tentativas | Aguarde o período informado; repetir sem parar não resolve |
| Fila não envia | Perfil salvo, captura ativa, permissão concedida e servidor acessível |
| Pendências vazias | Talvez nada tenha sido recebido/enviado; notificações antigas não são importadas |
| Nova aparência não apareceu | O APK do celular também precisa ser atualizado |

Para comandos de testes e configuração detalhada de outro PC, use o
[quickstart técnico](../specs/006-assistente-financeiro/quickstart.md).

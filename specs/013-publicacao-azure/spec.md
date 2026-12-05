# Especificação: publicação do assistente na Azure

## Objetivo

Permitir que a pessoa use o assistente financeiro no Android fora da rede do computador, por meio de um serviço público protegido, sem expor credenciais, dados financeiros ou configurações locais no repositório.

## Requisitos confirmados

- A pessoa deve acessar a API pelo Android em qualquer rede com internet.
- O assistente deve continuar usando o modo pessoal, com autenticação e isolamento de dados por pessoa.
- Os dados atuais do assistente devem ser preservados na migração para o ambiente hospedado.
- Credenciais do banco, Pluggy e e-mail não podem ser incluídas no código-fonte, APK ou documentação versionada.
- A publicação deve ter um procedimento reproduzível e uma verificação de funcionamento após a implantação.

## Histórias e critérios de aceite

### US1 — Usar o assistente fora de casa (P1)

Como pessoa cadastrada, quero abrir o aplicativo usando rede móvel ou outro Wi-Fi para consultar meus dados sem depender do computador ligado na mesma rede.

1. Dado que a API está publicada e a URL pública foi configurada no aplicativo, quando faço login em uma rede diferente, então consigo carregar o perfil e o painel.
2. Dado que a API pública está indisponível, quando abro o aplicativo, então recebo mensagem clara de indisponibilidade e posso tentar novamente.
3. Dado que a pessoa não está autenticada, quando solicita dados pessoais, então seus dados não são retornados.

### US2 — Preservar dados e conexões existentes (P1)

Como pessoa que já usa o assistente, quero encontrar meus dados após a publicação para não ter de recriar cadastro, conexões e revisões.

1. Dado o banco de dados local validado, quando a migração é concluída, então o usuário existente consegue entrar no ambiente hospedado.
2. Dado uma conexão Open Finance existente, quando consulto o painel após a migração, então ela permanece associada somente ao seu dono.
3. Dado falha na etapa de migração, então o banco local não é alterado e a publicação não substitui o ambiente local funcional.

### US3 — Proteger a configuração de produção (P1)

Como responsável pelo projeto, quero manter chaves e senhas apenas no ambiente hospedado para publicar o projeto com segurança no GitHub.

1. Dado o repositório público, quando ele é inspecionado, então não contém senha de banco, chave Pluggy, senha SMTP ou token de acesso.
2. Dado que uma configuração obrigatória está ausente no ambiente hospedado, quando a API inicia, então a falha é identificável sem revelar o valor secreto.
3. Dado que é necessário alterar uma credencial, quando ela é atualizada no ambiente hospedado, então uma nova versão do APK não é necessária.

## Limites e premissas

- Esta entrega publica a API e seu banco; ela não adiciona novos recursos financeiros.
- A primeira publicação atende ao usuário já cadastrado. Cadastro, confirmação de e-mail e recuperação de senha em produção dependem de um provedor SMTP real, pois o Mailpit atual existe somente no computador de desenvolvimento.
- A URL pública definitiva só é conhecida após a criação do serviço hospedado; o APK de produção será gerado com essa URL depois da publicação da API.
- O serviço deve ser criado na assinatura Azure já habilitada do responsável pelo projeto.

## Critérios de sucesso

- A pessoa consegue entrar e consultar o painel no celular usando uma rede sem acesso ao computador de desenvolvimento.
- A verificação pós-publicação confirma que a API responde por HTTPS e exige autenticação para dados pessoais.
- Os dados disponíveis antes da migração continuam acessíveis ao usuário correspondente após a publicação.
- Nenhum segredo é incluído nos arquivos versionados ou no APK distribuído.

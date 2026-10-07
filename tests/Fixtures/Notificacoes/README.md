# Exemplos de notificacoes

Somente dados sinteticos ou exemplos anonimizados e consentidos podem entrar no Git.
Nenhum banco esta homologado neste momento.

## Organizacao

- Sinteticas/: exemplos inventados para provar transporte, fila e contratos.
- Nubank/, Itau/, Bradesco/: exemplos anonimizados obtidos do aplicativo real.
- Separar por formato e versao; nao usar exemplo de outro banco como evidencia.
- Criar as pastas de cada origem apenas quando houver amostras; pasta vazia nao prova suporte.

## Metadados exigidos por amostra

Identificador, natureza (sintetica/anonimizada), banco, pacote observado, versao do aplicativo,
versao Android/modelo do aparelho, data da coleta e procedimento de anonimiza??o/consentimento.
Registrar campos que foram substituidos, preservando estrutura, pontuacao e ambiguidades.
Resultado esperado: ignorada/pendente/confirmada; motivo; valor/moeda/direcao/data quando
presentes; procedencia da data; identidade da ocorrencia, atualizacao e repeticao relacionadas.
Indicar explicitamente formatos/casos sem evidencia.

## Privacidade e validacao

Remover nomes, documentos, contas, contatos, IDs reais e outros identificadores pessoais.
Nunca guardar tokens, codigos de acesso, senhas, capturas de tela identificaveis ou payloads brutos.
Antes de adicionar uma amostra, revisar o conteudo e seus metadados.
Amostras sinteticas nao autorizam habilitar banco/parser no catalogo real.
Dados ausentes mantem as tarefas de homologacao abertas; nao fabricar evidencia.

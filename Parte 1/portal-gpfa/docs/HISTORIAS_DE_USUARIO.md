# Histórias de usuário — Parte 1

Padrão: “Como [ator], quero [funcionalidade], para [benefício].” Cada história tem critérios de aceitação objetivos, verificados na entrega.

## HU01 — Conhecer o grupo

**Como** visitante, **quero** acessar uma página inicial que apresente o GPFA, **para** entender quem somos, o que pesquisamos e quais projetos mantemos.

- A página exibe título, chamada, indicadores de membros/projetos/verba e três pilares.
- Os indicadores são calculados a partir do estado em memória.
- Há links funcionais para membros e projetos.
- O item ativo do menu é indicado visualmente e por `aria-current`.

## HU02 — Explorar o diretório de membros

**Como** visitante, **quero** navegar por um diretório de pesquisadores, estudantes e técnicos, **para** encontrar a pessoa certa por nome, formação, tipo, situação ou bolsa.

- Sete membros fictícios são exibidos com avatar ilustrativo, nome, tipo, situação/bolsa quando aplicável e link de perfil.
- O campo de busca filtra por nome, formação, tipo, situação ou bolsa; o contador informa quantos resultados existem.
- O filtro funciona via postback e mantém o termo no ViewState do TextBox.
- O estado vazio diferencia “Nenhum membro encontrado” (busca sem resultados) de “Nenhum membro cadastrado” (diretório vazio).

## HU03 — Conhecer a trajetória de um membro

**Como** visitante, **quero** abrir o perfil individual de um membro, **para** conhecer sua formação, biografia, avatar ilustrativo, links científicos e pretensões de pesquisa.

- O perfil exibe nome, tipo, situação acadêmica/bolsa quando aplicável, formação, biografia, pretensões e avatar ilustrativo.
- Links para Lattes, ORCID e Google Scholar aparecem quando cadastrados e aceitam apenas `http/https`.
- Textos dinâmicos são codificados para evitar XSS.
- Perfil inexistente ou ID inválido retorna status 404 e mensagem amigável.

## HU04 — Ver os cinco melhores artigos

**Como** membro do grupo, **quero** que meu perfil destaque exatamente cinco artigos, **para** apresentar minha melhor produção científica.

- Cada membro da massa possui exatamente cinco artigos, sem repetição.
- O perfil lista título, veículo, ano e link de acesso.
- O domínio rejeita membro com quantidade diferente de cinco ou artigo repetido.
- O perfil não inventa artigos ausentes.

## HU05 — Consultar orientandos atuais e egressos

**Como** visitante, **quero** ver separadamente os orientandos atuais e os egressos de um pesquisador, **para** compreender sua atuação na formação de pessoas.

- O perfil do pesquisador exibe duas seções distintas: “Orientandos atuais” e “Orientandos passados”.
- Estudantes ativos aparecem na lista atual; concluídos preservam o histórico passado.
- Vínculos passados recebem o rótulo “Passado”; atuais, “Atual”.

## HU06 — Entender coorientações

**Como** visitante, **quero** identificar coorientadores internos e externos de um estudante, **para** conhecer toda a rede de orientação.

- Coorientadores internos referenciam pesquisadores cadastrados e linkam para o perfil.
- Coorientadores externos são exibidos como texto, sem exigir cadastro.
- O perfil do estudante lista seus coorientadores e a origem (interno/externo).

## HU07 — Explorar projetos de pesquisa

**Como** visitante, **quero** navegar por projetos em andamento e concluídos, **para** conhecer as pesquisas do grupo e seus resultados.

- A listagem exibe cards com título, descrição, situação e link de detalhe.
- O filtro por texto e situação funciona via postback; a ausência de resultados é distinta de uma área vazia.
- O detalhe mostra coordenação, pesquisadores, estudantes e verba.
- Projeto concluído sem financiamento exibe “Financiamento não informado”.

## HU08 — Ver a verba captada

**Como** visitante, **quero** consultar a verba captada de cada projeto, **para** entender o financiamento da pesquisa.

- O detalhe formata valores em pt-BR.
- Projetos sem financiamento não exibem zero; exibem texto informativo.
- Não há rateio ou cálculo de verba por pesquisador nesta etapa (pendência P02).

## HU09 — Observar o ciclo de vida e a Session

**Como** avaliador da disciplina, **quero** visualizar `IsPostBack`, ViewState e Session em funcionamento, **para** comprovar o domínio do ciclo de vida do Web Forms.

- A página inicial exibe `IsPostBack`, contador de cliques em ViewState, membros/projetos na Session.
- O botão “Executar postback” incrementa o contador e mantém o estado.
- O botão “Recriar dados da sessão” remove o estado e recria a carga fictícia.
- O estado é isolado por navegador e não é recriado em todo postback.

## HU10 — Navegar com acessibilidade e responsividade

**Como** visitante que usa teclado ou celular, **quero** navegar sem barreiras, **para** acessar o conteúdo em qualquer dispositivo.

- Há link “Pular para o conteúdo” e foco visível.
- O menu e os filtros funcionam por teclado.
- Não há rolagem horizontal em 1920×1080, 1366×768, 768×1024 e 390×844.
- Avatares têm texto alternativo e o contraste atende à leitura.

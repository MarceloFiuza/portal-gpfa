# Arquitetura e modelo

## Direção

Separação simples entre apresentação Web Forms, regras/casos de uso e armazenamento. “Arquitetura limpa” significa responsabilidades claras e dependências controladas; não exige implementar um catálogo de padrões. A escolha técnica foi definida em 22/11/2026: um único projeto Web (`PortalGpfa.Web`) em .NET Framework 4.8, C# 7.3 e modelo Web Application, com separação lógica em pastas. A compatibilidade do laboratório (P01b) ainda será conferida.

## Estrutura física atual

```text
PortalGpfa.sln
PortalGpfa.Web/
  SessaoPortal.cs      ponto único de acesso à Session (InProc)
  Rotulos.cs           rótulos de apresentação
  Urls.cs              validação de http/https
  Dominio/
    Artigo.cs
    Membro.cs (abstrato)
    Pesquisador.cs
    Estudante.cs (com NivelEstudante)
    Tecnico.cs
    Projeto.cs (com SituacaoProjeto)
    VinculoOrientacao.cs
    Coorientador.cs
    ParticipacaoPesquisador.cs
    VinculoEstudanteProjeto.cs
    EstadoPortal.cs (agregado e validação)
    Guarda.cs (validações de argumento)
  Aplicacao/
    ConsultasPortal.cs (consultas de leitura para as telas)
  Infraestrutura/
    CargaPortalFicticio.cs (fábrica determinística)
  Conteudo/
    Site.css
    Imagens/        avatares SVG fictícios
  Properties/       AssemblyInfo
  Site.Master       layout, navegação e ContentPlaceHolders
  Default.aspx      apresentação do portal
  Membros.aspx      diretório com Data Binding
  PerfilMembro.aspx perfil individual
  Projetos.aspx     cards de projetos
  ProjetoDetalhe.aspx detalhe do projeto
verificacoes/DominioAplicacao/ harness isolado Linux (fora da solução)
```

`Dominio`, `Aplicacao` e `Infraestrutura` não referenciam `System.Web` nem Session. A Web acessa o estado somente por `SessaoPortal.Obter()`. Não há repositório nem interface genérica nesta etapa.

## Responsabilidades

| Área lógica | Responsabilidade | Não deve conter |
| --- | --- | --- |
| Domínio | Entidades, relacionamentos e invariantes | Session, System.Web, controles ou SQL |
| Aplicação | Consultas de leitura para as telas e, no futuro, operações autorizadas | HTML, Page, acesso direto a Session |
| Infraestrutura em memória | Carga fictícia coerente; no futuro, repositórios específicos e armazenamento temporário | Regras de interface ou cálculo financeiro não definido |
| Web | Master Page, páginas, code-behind, binding e adaptação do estado da sessão | SQL ou regras acadêmicas dispersas |

Aplicação depende apenas do domínio e recebe `EstadoPortal` no construtor. Infraestrutura fornece a carga fictícia, sem repositório nesta etapa. Web compõe a instância da sessão, chama a aplicação e apresenta os resultados; somente Web conhece Session. Não criar abstrações genéricas sem uso.

## Modelo implementado

- `Membro` abstrato: identidade, nome, formação, biografia, avatar local ilustrativo, links científicos, pretensões e exatamente cinco artigos de destaque.
- `Pesquisador : Membro`: papel elegível para orientação principal e coordenação.
- `Estudante : Membro`: nível (`Graduacao` ou `PosGraduacao`), situação acadêmica (`Ativo`/`Concluido`) e condição independente de bolsista de iniciação científica; os vínculos de orientação e de projeto ficam no agregado.
- `Tecnico : Membro`: perfil público, sem função automática de pesquisador.
- `Projeto`: título, descrição, situação (`EmAndamento`/`Concluido`), verba captada opcional e um coordenador `Pesquisador`.
- `Artigo`: título, veículo, ano e link http/https obrigatório. A massa não usa DOI real; o endereço fictício de exemplo é o link de acesso.
- `VinculoOrientacao`: pesquisador orientador, estudante e indicação `Atual` ou passada.
- `Coorientador`: sempre ligado a um estudante; interno referencia `Pesquisador`, externo guarda apenas o nome. As fábricas `Interno` e `Externo` impedem duas fontes de nome.
- `ParticipacaoPesquisador` e `VinculoEstudanteProjeto`: relações N:N entre membros e projetos.

O agregado `EstadoPortal` é a única fonte das coleções de vínculos. Expõe listas somente leitura e consultas como projetos de um estudante, pesquisadores/estudantes de um projeto, orientandos atuais/passados e coorientadores. As entidades não mantêm listas paralelas dos mesmos vínculos.

Invariantes verificadas na construção do agregado:

- todo estudante tem ao menos um projeto existente e ao menos um vínculo de orientação;
- estudante ativo tem exatamente uma orientação principal atual, de pesquisador cadastrado;
- estudante concluído não tem orientação atual e pode manter somente o histórico passado;
- orientações e coorientações internas referenciam pesquisador cadastrado;
- coorientadores externos não exigem cadastro de pesquisador;
- cada projeto tem exatamente um coordenador pesquisador cadastrado — a cardinalidade é estrutural, pois `Projeto` possui uma única propriedade `Coordenador`;
- cada membro tem exatamente cinco artigos, sem repetir o mesmo artigo; cada artigo tem link http/https;
- IDs e vínculos não se repetem.

**Decisão de grupo (02/12/2026):** `Estudante.Situacao` distingue `Ativo` de `Concluido`. A decisão foi autorizada pelo grupo nesta revisão, não recebida como esclarecimento do professor. Diego e Elisa são ativos; Felipe é concluído e permanece com orientação passada. `BolsistaIniciacaoCientifica` é uma condição separada do nível acadêmico; Diego é bolsista de graduação.

Não criar subclasses sem propriedades ou regras distintas. Não inventar restrições de exclusividade de papéis, vínculo do orientador ao mesmo projeto, quantidade mínima de pesquisadores participantes ou obrigação de todo projeto estar em andamento.

## Estado da Parte 1

A massa é criada por `CargaPortalFicticio.Criar()`, uma fábrica determinística em `Infraestrutura`, e validada pelo construtor de `EstadoPortal`. A Web usa `SessaoPortal.Obter()`: consulta a `Session` pela chave `PortalGpfa.EstadoPortal`; se ausente, cria a carga e guarda a instância; se presente, reutiliza a mesma referência. O estado da sessão não é recriado em postbacks; os filtros recarregam apenas a consulta. Não há acesso a Session em `Application_Start`.

A configuração é `sessionState mode="InProc"`, com timeout de 20 minutos. O estado é isolado por sessão/navegador, não compartilhado entre visitantes e não persistente. Expiração, reinício do IIS Express ou reciclagem do processo descartam os dados; a próxima requisição recria a carga fictícia.

`ConsultasPortal` recebe o `EstadoPortal` e expõe as consultas de leitura usadas pelas telas. Páginas fazem Data Binding no carregamento inicial (`!IsPostBack`) e recarregam deliberadamente após filtros (`btnBuscar_Click`, `btnFiltrar_Click`), formatam rótulos no code-behind e não contêm consultas de domínio.

A página inicial demonstra o ciclo de vida com `IsPostBack`, contador em `ViewState`, contagem de entidades na `Session` e ações para executar postback/recriar o estado (`SessaoPortal.Redefinir()`).

## Orientação principal e P06

`ValidarOrientacoes` exige pelo menos um vínculo de orientação. Estudante `Ativo` precisa ter exatamente uma orientação atual; estudante `Concluido` não pode ter orientação atual e mantém o histórico passado. Toda orientação precisa referenciar pesquisador cadastrado. A massa mantém Diego e Elisa ativos e Felipe concluído apenas com orientação passada; a tela usa o rótulo “Passado”. A interpretação foi registrada como decisão do grupo em 02/12/2026, não como esclarecimento do professor.

## Testes do domínio e da aplicação

O domínio e a aplicação são verificados isoladamente pelo harness versionado em `verificacoes/DominioAplicacao`, compilando os arquivos reais com `LangVersion` 7.3. A evidência histórica de 01/12/2026 registra 105 verificações. A revisão de 02/12/2026 executou o harness em cópia isolada com runtime .NET 10 e aprovou 122 verificações; o alvo original `net9.0` não foi executado nesta máquina. O build Web Forms e a execução no IIS Express continuam pendentes de revalidação no Windows. O harness está fora de `PortalGpfa.sln` e não altera o alvo do produto.

## Páginas implementadas

- `Default.aspx`: apresentação e navegação.
- `Membros.aspx`: diretório com Repeater, nome, tipo, situação/bolsa, avatar ilustrativo e link para perfil.
- `PerfilMembro.aspx?id=...`: dados do membro, situação/bolsa, cinco artigos, links científicos e relações aplicáveis; orientandos atuais/passados do pesquisador e orientação/coorientadores/projetos do estudante. Coorientador interno linka para o perfil; externo é texto.
- `Projetos.aspx`: cards com situação e link para detalhe.
- `ProjetoDetalhe.aspx?id=...`: título, descrição, situação, coordenador, pesquisadores, estudantes e verba do projeto.

IDs são lidos por `int.TryParse`, exigindo valor positivo. Ausente, malformado ou inexistente gera mensagem amigável, status 404 e link de retorno. Textos dinâmicos usam `Literal Mode="Encode"` ou `<%#: %>`; links externos passam por `Urls.EhHttp` antes de virar `NavigateUrl`.

## Web Forms

Master Page concentra cabeçalho, navegação, rodapé e ContentPlaceHolders. As listagens usam `Repeater` com Data Binding real; o binding inicial ocorre sob `!IsPostBack`, filtros disparam recarga explícita e os painéis de estado vazio só aparecem quando a coleção está vazia. Não atribuir DataBind indiscriminadamente a cada Page_Load. Conferir IsPostBack, eventos, ViewState quando aplicável e atualização deliberada de dados.

## Interface

CSS simples e responsivo, navegação por teclado, foco visível, headings organizados, labels nos campos existentes, contraste e alternativas textuais. Evitar dependência de CDN para a demonstração no laboratório; biblioteca visual não é obrigatória. Não produzir aplicativo paralelo em HTML para substituir a entrega Web Forms.

## Evolução futura

Na Parte 2, trocar implementação dos repositórios sem mover regras para code-behind. SQL Server/LocalDB é o destino do enunciado; versão e ADO.NET/ORM permanecem em aberto. Não implementar essa troca antecipadamente.

# Modelagem — Parte 1

Diagramas em Mermaid compatíveis com GitHub/VS Code. Eles representam o sistema efetivamente implementado nesta entrega (dados em memória, sem banco relacional).

## 1. Casos de uso

```mermaid
flowchart LR
    V([Visitante])
    subgraph Portal GPFA — Parte 1
        UC1[Consultar página inicial]
        UC2[Navegar pelo diretório de membros]
        UC3[Buscar/filtrar membros]
        UC4[Abrir perfil individual]
        UC5[Consultar cinco artigos de destaque]
        UC6[Consultar orientandos atuais e passados]
        UC7[Consultar coorientadores internos/externos]
        UC8[Navegar pelo portfólio de projetos]
        UC9[Filtrar projetos por texto/situação]
        UC10[Abrir detalhe do projeto]
        UC11[Consultar verba captada]
        UC12[Observar ciclo de vida, ViewState e Session]
    end
    V --> UC1
    V --> UC2
    V --> UC3
    V --> UC4
    V --> UC5
    V --> UC6
    V --> UC7
    V --> UC8
    V --> UC9
    V --> UC10
    V --> UC11
    V --> UC12
    UC2 --> UC4
    UC8 --> UC10
```

## 2. Diagrama de classes

```mermaid
classDiagram
    class Membro {
        <<abstract>>
        +int Id
        +string Nome
        +string Formacao
        +string Biografia
        +string FotoUrl
        +string LattesUrl
        +string OrcidUrl
        +string ScholarUrl
        +string PretensoesPesquisa
        +IReadOnlyList~Artigo~ Artigos
    }
    class Pesquisador
    class Estudante {
        +NivelEstudante Nivel
        +SituacaoEstudante Situacao
        +bool BolsistaIniciacaoCientifica
    }
    class Tecnico
    class Artigo {
        +string Titulo
        +string Veiculo
        +int Ano
        +string Link
    }
    class Projeto {
        +int Id
        +string Titulo
        +string Descricao
        +SituacaoProjeto Situacao
        +decimal? VerbaCaptada
    }
    class VinculoOrientacao {
        +bool Atual
    }
    class Coorientador {
        +bool EhExterno
        +string Nome
    }
    class ParticipacaoPesquisador
    class VinculoEstudanteProjeto
    class EstadoPortal {
        +IReadOnlyList~Membro~ Membros
        +IReadOnlyList~Projeto~ Projetos
        +IReadOnlyList~VinculoOrientacao~ Orientacoes
        +IReadOnlyList~Coorientador~ Coorientadores
        +IReadOnlyList~ParticipacaoPesquisador~ ParticipacoesPesquisadores
        +IReadOnlyList~VinculoEstudanteProjeto~ VinculosEstudantesProjetos
        +BuscarMembro(id)
        +BuscarProjeto(id)
        +OrientandosAtuais(pesquisador)
        +OrientandosPassados(pesquisador)
    }

    Membro <|-- Pesquisador
    Membro <|-- Estudante
    Membro <|-- Tecnico
    Membro "1" o-- "5" Artigo : destaca
    Projeto --> Pesquisador : coordenador
    VinculoOrientacao --> Pesquisador : orientador
    VinculoOrientacao --> Estudante : orientando
    Coorientador --> Estudante : coorienta
    Coorientador --> Pesquisador : interno (opcional)
    ParticipacaoPesquisador --> Pesquisador
    ParticipacaoPesquisador --> Projeto
    VinculoEstudanteProjeto --> Estudante
    VinculoEstudanteProjeto --> Projeto
    EstadoPortal o-- Membro
    EstadoPortal o-- Projeto
    EstadoPortal o-- VinculoOrientacao
    EstadoPortal o-- Coorientador
    EstadoPortal o-- ParticipacaoPesquisador
    EstadoPortal o-- VinculoEstudanteProjeto
```

## 3. MER conceitual (Parte 1)

```mermaid
erDiagram
    MEMBRO ||--o{ ARTIGO : possui
    MEMBRO {
        int id PK
        string nome
        string formacao
        string biografia
        string avatar_ilustrativo
        string lattes
        string orcid
        string scholar
        string pretensoes
    }
    ESTUDANTE {
        int id PK
        string nivel
        string situacao
        boolean bolsista_ic
    }
    ARTIGO {
        string titulo
        string veiculo
        int ano
        string link
    }
    PESQUISADOR ||--o{ PROJETO : coordena
    PESQUISADOR ||--o{ ORIENTACAO : orienta
    ESTUDANTE ||--o{ ORIENTACAO : recebe
    ESTUDANTE ||--o{ ESTUDANTE_PROJETO : participa
    PROJETO ||--o{ ESTUDANTE_PROJETO : recebe
    PROJETO ||--o{ PARTICIPACAO : recebe
    PESQUISADOR ||--o{ PARTICIPACAO : atua
    ESTUDANTE ||--o{ COORIENTACAO : possui
    PESQUISADOR ||--o{ COORIENTACAO : interna
    PROJETO {
        int id PK
        string titulo
        string descricao
        string situacao
        decimal verba_captada
    }
    ORIENTACAO {
        int estudante_id FK
        int orientador_id FK
        boolean atual
    }
    ESTUDANTE_PROJETO {
        int estudante_id FK
        int projeto_id FK
    }
    PARTICIPACAO {
        int pesquisador_id FK
        int projeto_id FK
    }
    COORIENTACAO {
        int estudante_id FK
        int pesquisador_id FK
        string nome_externo
    }
```

> A Parte 2 (SQL Server, PK/FK/CHECK/triggers) é contexto separado e não integra esta entrega. Este MER é conceitual e reflete o modelo em memória da Parte 1.

## 4. Sequência — consulta a um perfil

```mermaid
sequenceDiagram
    actor V as Visitante
    participant P as PerfilMembro.aspx
    participant S as SessaoPortal
    participant E as EstadoPortal
    participant C as ConsultasPortal

    V->>P: GET /PerfilMembro.aspx?id=1
    P->>P: Page_Load (!IsPostBack)
    P->>S: Obter()
    S->>S: Session["PortalGpfa.EstadoPortal"]
    alt Estado ausente
        S->>E: CargaPortalFicticio.Criar()
        E-->>S: instância validada
        S->>S: guarda na Session
    end
    S-->>P: EstadoPortal
    P->>C: new ConsultasPortal(estado)
    P->>C: BuscarMembro(1)
    C-->>P: Membro + relações
    P->>P: Data Binding (Repeater/Literal)
    P-->>V: HTML do perfil
```

## 5. Sequência — filtro com postback

```mermaid
sequenceDiagram
    actor V as Visitante
    participant M as Membros.aspx
    participant S as SessaoPortal
    participant C as ConsultasPortal

    V->>M: GET /Membros.aspx
    M->>M: Page_Load (IsPostBack=false)
    M->>S: Obter()
    S-->>M: EstadoPortal
    M->>C: ListarMembros()
    M-->>V: diretório completo
    V->>M: preenche busca + clica Filtrar
    M->>M: btnBuscar_Click
    M->>S: Obter()
    S-->>M: mesma instância da Session
    M->>C: ListarMembros()
    M->>M: filtra por nome/formação/tipo
    M->>M: ViewState["UltimaBusca"] = termo
    M-->>V: resultados + contador
```

/*
    Portal GPFA - Parte 2
    Script 01 - schema relacional da Parte 2.

    Pré-requisito: banco novo criado pelo 00-create-database.sql.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_B2A" ^
        -i "01-schema.sql"

    Regras:
      - Não usa DROP, recriação ou limpeza.
      - Interrompe se o banco não existir ou se já houver objetos de usuário.
      - Cria tabelas, constraints, índices e triggers em uma transação.
      - Não inclui views, seed, procedures de CRUD ou conexão da aplicação.
*/

:on error exit

SET NOCOUNT ON;

IF DB_ID(N'$(DbName)') IS NULL
BEGIN
    THROW 50000, N'O banco de destino não existe. Execute primeiro o 00-create-database.sql com o mesmo DbName.', 1;
END;

USE [$(DbName)];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF EXISTS (SELECT 1 FROM sys.objects WHERE is_ms_shipped = 0)
BEGIN
    THROW 50000, N'O banco de destino não está vazio. Este script só pode ser aplicado em um banco novo e exclusivo.', 1;
END;

BEGIN TRANSACTION;
GO

/* -------------------------------------------------------------------------
   1. Membro e subtipos
   ------------------------------------------------------------------------- */

CREATE TABLE dbo.Membro
(
    MembroId              INT             IDENTITY(1,1) NOT NULL,
    TipoMembro            CHAR(1)         NOT NULL,
    Nome                  NVARCHAR(150)   NOT NULL,
    Formacao              NVARCHAR(200)   NOT NULL,
    Biografia             NVARCHAR(1000)  NOT NULL,
    PretensoesPesquisa    NVARCHAR(1000)  NOT NULL,
    FotoUrl               NVARCHAR(300)   NOT NULL,
    LattesUrl             NVARCHAR(300)   NOT NULL,
    OrcidUrl              NVARCHAR(300)   NOT NULL,
    ScholarUrl            NVARCHAR(300)   NOT NULL,
    Publicado             BIT             NOT NULL CONSTRAINT DF_Membro_Publicado DEFAULT (0),
    CONSTRAINT PK_Membro PRIMARY KEY (MembroId),
    CONSTRAINT UQ_Membro_IdTipo UNIQUE (MembroId, TipoMembro),
    CONSTRAINT CK_Membro_TipoMembro CHECK (TipoMembro IN ('P', 'E', 'T')),
    CONSTRAINT CK_Membro_Nome CHECK (LEN(LTRIM(RTRIM(Nome))) > 0),
    CONSTRAINT CK_Membro_Formacao CHECK (LEN(LTRIM(RTRIM(Formacao))) > 0),
    CONSTRAINT CK_Membro_Biografia CHECK (LEN(LTRIM(RTRIM(Biografia))) > 0),
    CONSTRAINT CK_Membro_Pretensoes CHECK (LEN(LTRIM(RTRIM(PretensoesPesquisa))) > 0),
    CONSTRAINT CK_Membro_FotoUrl CHECK (FotoUrl LIKE N'~/%' OR FotoUrl LIKE N'http://%' OR FotoUrl LIKE N'https://%'),
    CONSTRAINT CK_Membro_LattesUrl CHECK (LattesUrl LIKE N'http://%' OR LattesUrl LIKE N'https://%'),
    CONSTRAINT CK_Membro_OrcidUrl CHECK (OrcidUrl LIKE N'http://%' OR OrcidUrl LIKE N'https://%'),
    CONSTRAINT CK_Membro_ScholarUrl CHECK (ScholarUrl LIKE N'http://%' OR ScholarUrl LIKE N'https://%')
);

CREATE TABLE dbo.Pesquisador
(
    MembroId     INT      NOT NULL,
    TipoMembro   CHAR(1)  NOT NULL CONSTRAINT DF_Pesquisador_TipoMembro DEFAULT ('P'),
    CONSTRAINT PK_Pesquisador PRIMARY KEY (MembroId),
    CONSTRAINT CK_Pesquisador_TipoMembro CHECK (TipoMembro = 'P'),
    CONSTRAINT FK_Pesquisador_Membro
        FOREIGN KEY (MembroId, TipoMembro)
        REFERENCES dbo.Membro (MembroId, TipoMembro)
        ON DELETE CASCADE
);

CREATE TABLE dbo.Estudante
(
    MembroId                    INT          NOT NULL,
    TipoMembro                  CHAR(1)      NOT NULL CONSTRAINT DF_Estudante_TipoMembro DEFAULT ('E'),
    Nivel                       VARCHAR(20)  NOT NULL,
    Situacao                    VARCHAR(20)  NOT NULL,
    BolsistaIniciacaoCientifica BIT         NOT NULL CONSTRAINT DF_Estudante_Bolsista DEFAULT (0),
    EmExclusao                  BIT         NOT NULL CONSTRAINT DF_Estudante_EmExclusao DEFAULT (0),
    CONSTRAINT PK_Estudante PRIMARY KEY (MembroId),
    CONSTRAINT CK_Estudante_TipoMembro CHECK (TipoMembro = 'E'),
    CONSTRAINT CK_Estudante_Nivel CHECK (Nivel IN ('Graduacao', 'PosGraduacao')),
    CONSTRAINT CK_Estudante_Situacao CHECK (Situacao IN ('Ativo', 'Concluido')),
    CONSTRAINT FK_Estudante_Membro
        FOREIGN KEY (MembroId, TipoMembro)
        REFERENCES dbo.Membro (MembroId, TipoMembro)
        ON DELETE CASCADE
);

/* -------------------------------------------------------------------------
   2. Projetos e vínculos
   ------------------------------------------------------------------------- */

CREATE TABLE dbo.Projeto
(
    ProjetoId       INT             IDENTITY(1,1) NOT NULL,
    Titulo          NVARCHAR(200)   NOT NULL,
    Descricao       NVARCHAR(1000)  NOT NULL,
    Situacao        VARCHAR(20)     NOT NULL,
    CoordenadorId   INT             NOT NULL,
    CONSTRAINT PK_Projeto PRIMARY KEY (ProjetoId),
    CONSTRAINT CK_Projeto_Titulo CHECK (LEN(LTRIM(RTRIM(Titulo))) > 0),
    CONSTRAINT CK_Projeto_Descricao CHECK (LEN(LTRIM(RTRIM(Descricao))) > 0),
    CONSTRAINT CK_Projeto_Situacao CHECK (Situacao IN ('EmAndamento', 'Concluido')),
    CONSTRAINT FK_Projeto_Coordenador
        FOREIGN KEY (CoordenadorId) REFERENCES dbo.Pesquisador (MembroId)
);

CREATE INDEX IX_Projeto_CoordenadorId ON dbo.Projeto (CoordenadorId);

CREATE TABLE dbo.ParticipacaoProjeto
(
    ProjetoId       INT NOT NULL,
    PesquisadorId   INT NOT NULL,
    CONSTRAINT PK_ParticipacaoProjeto PRIMARY KEY (ProjetoId, PesquisadorId),
    CONSTRAINT FK_Participacao_Projeto
        FOREIGN KEY (ProjetoId) REFERENCES dbo.Projeto (ProjetoId),
    CONSTRAINT FK_Participacao_Pesquisador
        FOREIGN KEY (PesquisadorId) REFERENCES dbo.Pesquisador (MembroId)
);

CREATE INDEX IX_Participacao_PesquisadorId ON dbo.ParticipacaoProjeto (PesquisadorId);

CREATE TABLE dbo.EstudanteProjeto
(
    EstudanteId INT NOT NULL,
    ProjetoId   INT NOT NULL,
    CONSTRAINT PK_EstudanteProjeto PRIMARY KEY (EstudanteId, ProjetoId),
    CONSTRAINT FK_EstudanteProjeto_Estudante
        FOREIGN KEY (EstudanteId) REFERENCES dbo.Estudante (MembroId)
        ON DELETE CASCADE,
    CONSTRAINT FK_EstudanteProjeto_Projeto
        FOREIGN KEY (ProjetoId) REFERENCES dbo.Projeto (ProjetoId)
);

CREATE INDEX IX_EstudanteProjeto_ProjetoId ON dbo.EstudanteProjeto (ProjetoId);

CREATE TABLE dbo.Orientacao
(
    OrientacaoId INT     IDENTITY(1,1) NOT NULL,
    EstudanteId  INT     NOT NULL,
    OrientadorId INT     NOT NULL,
    Atual        BIT     NOT NULL CONSTRAINT DF_Orientacao_Atual DEFAULT (0),
    CONSTRAINT PK_Orientacao PRIMARY KEY (OrientacaoId),
    CONSTRAINT UQ_Orientacao_EstudanteOrientador UNIQUE (EstudanteId, OrientadorId),
    CONSTRAINT FK_Orientacao_Estudante
        FOREIGN KEY (EstudanteId) REFERENCES dbo.Estudante (MembroId)
        ON DELETE CASCADE,
    CONSTRAINT FK_Orientacao_Orientador
        FOREIGN KEY (OrientadorId) REFERENCES dbo.Pesquisador (MembroId)
);

CREATE UNIQUE INDEX UX_Orientacao_Atual
    ON dbo.Orientacao (EstudanteId)
    WHERE Atual = 1;

CREATE INDEX IX_Orientacao_OrientadorId ON dbo.Orientacao (OrientadorId);

CREATE TABLE dbo.Coorientacao
(
    CoorientacaoId INT             IDENTITY(1,1) NOT NULL,
    EstudanteId    INT             NOT NULL,
    PesquisadorId  INT             NULL,
    NomeExterno    NVARCHAR(200)   NULL,
    CONSTRAINT PK_Coorientacao PRIMARY KEY (CoorientacaoId),
    CONSTRAINT CK_Coorientacao_Origem CHECK
    (
        (PesquisadorId IS NOT NULL AND NomeExterno IS NULL)
        OR
        (PesquisadorId IS NULL AND NomeExterno IS NOT NULL AND LEN(LTRIM(RTRIM(NomeExterno))) > 0)
    ),
    CONSTRAINT FK_Coorientacao_Estudante
        FOREIGN KEY (EstudanteId) REFERENCES dbo.Estudante (MembroId)
        ON DELETE CASCADE,
    CONSTRAINT FK_Coorientacao_Pesquisador
        FOREIGN KEY (PesquisadorId) REFERENCES dbo.Pesquisador (MembroId)
);

CREATE UNIQUE INDEX UX_Coorientacao_Interno
    ON dbo.Coorientacao (EstudanteId, PesquisadorId)
    WHERE PesquisadorId IS NOT NULL;

CREATE UNIQUE INDEX UX_Coorientacao_Externo
    ON dbo.Coorientacao (EstudanteId, NomeExterno)
    WHERE NomeExterno IS NOT NULL;

CREATE INDEX IX_Coorientacao_PesquisadorId ON dbo.Coorientacao (PesquisadorId);

/* -------------------------------------------------------------------------
   3. Publicações, autoria e destaques
   ------------------------------------------------------------------------- */

CREATE TABLE dbo.Publicacao
(
    PublicacaoId INT             IDENTITY(1,1) NOT NULL,
    Titulo       NVARCHAR(300)   NOT NULL,
    Veiculo      NVARCHAR(200)   NOT NULL,
    Ano          SMALLINT        NOT NULL,
    LinkAcesso   NVARCHAR(400)   NOT NULL,
    CONSTRAINT PK_Publicacao PRIMARY KEY (PublicacaoId),
    CONSTRAINT CK_Publicacao_Titulo CHECK (LEN(LTRIM(RTRIM(Titulo))) > 0),
    CONSTRAINT CK_Publicacao_Veiculo CHECK (LEN(LTRIM(RTRIM(Veiculo))) > 0),
    CONSTRAINT CK_Publicacao_Ano CHECK (Ano BETWEEN 1900 AND 2100),
    CONSTRAINT CK_Publicacao_LinkAcesso CHECK (LinkAcesso LIKE N'http://%' OR LinkAcesso LIKE N'https://%')
);

CREATE TABLE dbo.PublicacaoAutor
(
    PublicacaoId INT NOT NULL,
    MembroId     INT NOT NULL,
    CONSTRAINT PK_PublicacaoAutor PRIMARY KEY (PublicacaoId, MembroId),
    CONSTRAINT UQ_PublicacaoAutor_MembroPublicacao UNIQUE (MembroId, PublicacaoId),
    CONSTRAINT FK_PublicacaoAutor_Publicacao
        FOREIGN KEY (PublicacaoId) REFERENCES dbo.Publicacao (PublicacaoId),
    CONSTRAINT FK_PublicacaoAutor_Membro
        FOREIGN KEY (MembroId) REFERENCES dbo.Membro (MembroId)
);

CREATE INDEX IX_PublicacaoAutor_MembroId ON dbo.PublicacaoAutor (MembroId);

CREATE TABLE dbo.DestaquePublicacao
(
    MembroId     INT NOT NULL,
    PublicacaoId INT NOT NULL,
    CONSTRAINT PK_DestaquePublicacao PRIMARY KEY (MembroId, PublicacaoId),
    CONSTRAINT FK_DestaquePublicacao_Autor
        FOREIGN KEY (MembroId, PublicacaoId)
        REFERENCES dbo.PublicacaoAutor (MembroId, PublicacaoId)
);

CREATE INDEX IX_DestaquePublicacao_PublicacaoId ON dbo.DestaquePublicacao (PublicacaoId);

/* -------------------------------------------------------------------------
   4. Financiamento
   ------------------------------------------------------------------------- */

CREATE TABLE dbo.Financiamento
(
    FinanciamentoId INT             IDENTITY(1,1) NOT NULL,
    ProjetoId       INT             NOT NULL,
    Fonte           NVARCHAR(120)   NOT NULL,
    Valor           DECIMAL(18,2)   NOT NULL,
    CONSTRAINT PK_Financiamento PRIMARY KEY (FinanciamentoId),
    CONSTRAINT CK_Financiamento_Fonte CHECK (LEN(LTRIM(RTRIM(Fonte))) > 0),
    CONSTRAINT CK_Financiamento_Valor CHECK (Valor > 0),
    CONSTRAINT FK_Financiamento_Projeto
        FOREIGN KEY (ProjetoId) REFERENCES dbo.Projeto (ProjetoId)
);

CREATE INDEX IX_Financiamento_ProjetoId ON dbo.Financiamento (ProjetoId);

GO

/* -------------------------------------------------------------------------
   5. Triggers de integridade multilinha
   ------------------------------------------------------------------------- */

CREATE TRIGGER dbo.TR_DestaquePublicacao_Validar
ON dbo.DestaquePublicacao
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM
        (
            SELECT MembroId FROM inserted
            UNION
            SELECT MembroId FROM deleted
        ) AS Afetados
        INNER JOIN dbo.Membro AS m ON m.MembroId = Afetados.MembroId
        GROUP BY Afetados.MembroId, m.Publicado
        HAVING COUNT_BIG(*) > 5
            OR (m.Publicado = 1 AND COUNT_BIG(*) <> 5)
    )
    BEGIN
        THROW 50001, N'Um membro em preparação pode ter no máximo cinco destaques; um membro publicado deve ter exatamente cinco.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.TR_Membro_Publicar
ON dbo.Membro
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        LEFT JOIN deleted AS d ON d.MembroId = i.MembroId
        WHERE i.Publicado = 1
          AND (d.MembroId IS NULL OR d.Publicado = 0)
          AND (SELECT COUNT_BIG(*) FROM dbo.DestaquePublicacao AS x WHERE x.MembroId = i.MembroId) <> 5
    )
    BEGIN
        THROW 50001, N'O membro só pode ser publicado com exatamente cinco destaques.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.TR_EstudanteProjeto_Ultimo
ON dbo.EstudanteProjeto
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM deleted AS d
        INNER JOIN dbo.Estudante AS e ON e.MembroId = d.EstudanteId
        WHERE e.EmExclusao = 0
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.EstudanteProjeto AS ep
              WHERE ep.EstudanteId = d.EstudanteId
          )
    )
    BEGIN
        THROW 50002, N'O estudante deve permanecer vinculado a pelo menos um projeto; a remoção do último vínculo exige substituição ou exclusão completa.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.TR_ParticipacaoProjeto_Coordenador
ON dbo.ParticipacaoProjeto
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Projeto AS p ON p.ProjetoId = i.ProjetoId
        WHERE i.PesquisadorId = p.CoordenadorId
    )
    BEGIN
        THROW 50003, N'O coordenador do projeto não pode ser registrado como participante.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.TR_Projeto_Coordenador
ON dbo.Projeto
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.ParticipacaoProjeto AS pp
            ON pp.ProjetoId = i.ProjetoId
           AND pp.PesquisadorId = i.CoordenadorId
    )
    BEGIN
        THROW 50003, N'O novo coordenador ainda está registrado como participante; remova a participação antes da troca.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.TR_Orientacao_Concluido
ON dbo.Orientacao
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Estudante AS e ON e.MembroId = i.EstudanteId
        WHERE i.Atual = 1
          AND e.Situacao = N'Concluido'
          AND e.EmExclusao = 0
    )
    BEGIN
        THROW 50004, N'Estudante concluído não pode ter orientação principal atual.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.TR_Estudante_Concluir
ON dbo.Estudante
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN deleted AS d ON d.MembroId = i.MembroId
        WHERE i.Situacao = N'Concluido'
          AND d.Situacao <> N'Concluido'
          AND i.EmExclusao = 0
          AND EXISTS
          (
              SELECT 1
              FROM dbo.Orientacao AS o
              WHERE o.EstudanteId = i.MembroId
                AND o.Atual = 1
          )
    )
    BEGIN
        THROW 50004, N'Encerre a orientação atual antes de concluir o estudante.', 1;
    END;
END;
GO

COMMIT TRANSACTION;
GO

PRINT N'Schema criado com sucesso em: $(DbName)';
PRINT N'Objetos criados: 12 tabelas, índices, constraints e 7 triggers.';
PRINT N'Este script não cria views, seed, procedures de CRUD ou conexão da aplicação.';

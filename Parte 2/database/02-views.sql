/*
    Portal GPFA - Parte 2
    Script 02 - views de leitura.

    Pré-requisito: 00-create-database.sql e 01-schema.sql aplicados no mesmo banco.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_B2A" ^
        -i "02-views.sql"

    Regras:
      - Não usa DROP, recriação ou limpeza.
      - As views não filtram Publicado: expõem as flags para a leitura pública.
      - A manutenção usa as mesmas views sem os filtros públicos.
      - Não há view de verba por pesquisador; o relatório agrega vw_ProjetoTotal
        pela coordenação atual, conforme decisão registrada pelo grupo.
*/

:on error exit

SET NOCOUNT ON;

IF DB_ID(N'$(DbName)') IS NULL
BEGIN
    THROW 50000, N'O banco de destino não existe. Execute 00-create-database.sql e 01-schema.sql primeiro.', 1;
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

IF OBJECT_ID(N'dbo.Membro', N'U') IS NULL
BEGIN
    THROW 50000, N'O schema não existe. Execute 01-schema.sql antes de 02-views.sql.', 1;
END;

IF OBJECT_ID(N'dbo.vw_ProjetoTotal', N'V') IS NOT NULL
   OR OBJECT_ID(N'dbo.vw_ProjetoPesquisadores', N'V') IS NOT NULL
   OR OBJECT_ID(N'dbo.vw_EstudanteProjeto', N'V') IS NOT NULL
   OR OBJECT_ID(N'dbo.vw_MembroDestaques', N'V') IS NOT NULL
   OR OBJECT_ID(N'dbo.vw_Orientandos', N'V') IS NOT NULL
BEGIN
    THROW 50000, N'As views já existem neste banco. Use um banco novo; nenhuma view foi alterada.', 1;
END;

BEGIN TRANSACTION;
GO

/* -------------------------------------------------------------------------
   1. Total de financiamento por projeto
   Granularidade: uma linha por projeto.
   TotalFinanciado é NULL quando não há financiamento; não é convertido em zero.
   ------------------------------------------------------------------------- */

CREATE VIEW dbo.vw_ProjetoTotal
AS
SELECT
    p.ProjetoId,
    p.Titulo,
    p.Situacao,
    p.CoordenadorId,
    cm.Nome AS CoordenadorNome,
    cm.Publicado AS CoordenadorPublicado,
    f.TotalFinanciado,
    ISNULL(f.QuantidadeFinanciamentos, 0) AS QuantidadeFinanciamentos
FROM dbo.Projeto AS p
INNER JOIN dbo.Pesquisador AS cp ON cp.MembroId = p.CoordenadorId
INNER JOIN dbo.Membro AS cm ON cm.MembroId = cp.MembroId
LEFT JOIN
(
    SELECT
        ProjetoId,
        SUM(Valor) AS TotalFinanciado,
        COUNT(*) AS QuantidadeFinanciamentos
    FROM dbo.Financiamento
    GROUP BY ProjetoId
) AS f ON f.ProjetoId = p.ProjetoId;
GO

/* -------------------------------------------------------------------------
   2. Pesquisadores do projeto
   Granularidade: uma linha por projeto/pesquisador.
   O coordenador aparece uma vez; a participação duplicada é excluída pela
   cláusula NOT EXISTS, mesmo que o trigger seja desabilitado.
   ------------------------------------------------------------------------- */

CREATE VIEW dbo.vw_ProjetoPesquisadores
AS
SELECT
    p.ProjetoId,
    p.Titulo AS ProjetoTitulo,
    p.CoordenadorId AS PesquisadorId,
    m.Nome AS PesquisadorNome,
    CAST('Coordenador' AS VARCHAR(20)) AS Papel,
    m.Publicado AS PesquisadorPublicado
FROM dbo.Projeto AS p
INNER JOIN dbo.Pesquisador AS pes ON pes.MembroId = p.CoordenadorId
INNER JOIN dbo.Membro AS m ON m.MembroId = pes.MembroId

UNION ALL

SELECT
    pp.ProjetoId,
    p.Titulo AS ProjetoTitulo,
    pp.PesquisadorId,
    m.Nome AS PesquisadorNome,
    CAST('Participante' AS VARCHAR(20)) AS Papel,
    m.Publicado AS PesquisadorPublicado
FROM dbo.ParticipacaoProjeto AS pp
INNER JOIN dbo.Projeto AS p ON p.ProjetoId = pp.ProjetoId
INNER JOIN dbo.Pesquisador AS pes ON pes.MembroId = pp.PesquisadorId
INNER JOIN dbo.Membro AS m ON m.MembroId = pes.MembroId
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Projeto AS p2
    WHERE p2.ProjetoId = pp.ProjetoId
      AND p2.CoordenadorId = pp.PesquisadorId
);
GO

/* -------------------------------------------------------------------------
   3. Estudantes e seus projetos
   Granularidade: uma linha por vínculo estudante/projeto.
   Um estudante com dois projetos aparece duas vezes; um projeto com dois
   estudantes aparece duas vezes. A flag EstudantePublicado é exposta sem filtro.
   ------------------------------------------------------------------------- */

CREATE VIEW dbo.vw_EstudanteProjeto
AS
SELECT
    e.MembroId AS EstudanteId,
    m.Nome AS EstudanteNome,
    m.Publicado AS EstudantePublicado,
    e.Nivel,
    e.Situacao,
    p.ProjetoId,
    p.Titulo AS ProjetoTitulo,
    p.Situacao AS ProjetoSituacao,
    p.CoordenadorId,
    cm.Nome AS CoordenadorNome,
    cm.Publicado AS CoordenadorPublicado
FROM dbo.Estudante AS e
INNER JOIN dbo.Membro AS m ON m.MembroId = e.MembroId
INNER JOIN dbo.EstudanteProjeto AS ep ON ep.EstudanteId = e.MembroId
INNER JOIN dbo.Projeto AS p ON p.ProjetoId = ep.ProjetoId
INNER JOIN dbo.Pesquisador AS cp ON cp.MembroId = p.CoordenadorId
INNER JOIN dbo.Membro AS cm ON cm.MembroId = cp.MembroId;
GO

/* -------------------------------------------------------------------------
   4. Destaques por membro
   Granularidade: uma linha por membro/publicação destacada.
   Um membro publicado tem cinco linhas. A publicação pode aparecer em mais de
   um membro quando houver coautoria; isso é intencional.
   ------------------------------------------------------------------------- */

CREATE VIEW dbo.vw_MembroDestaques
AS
SELECT
    m.MembroId,
    m.Nome AS MembroNome,
    m.TipoMembro,
    m.Publicado AS MembroPublicado,
    p.PublicacaoId,
    p.Titulo,
    p.Veiculo,
    p.Ano,
    p.LinkAcesso
FROM dbo.Membro AS m
INNER JOIN dbo.DestaquePublicacao AS d ON d.MembroId = m.MembroId
INNER JOIN dbo.Publicacao AS p ON p.PublicacaoId = d.PublicacaoId;
GO

/* -------------------------------------------------------------------------
   5. Orientandos e coorientações
   Granularidade: uma linha por vínculo de orientação principal ou coorientação.
   Atual é 1/0 para orientação principal e NULL para coorientação.
   TipoVinculo distingue OrientacaoPrincipal, CoorientacaoInterna e
   CoorientacaoExterna. O coorientador externo tem PesquisadorId NULL.
   ------------------------------------------------------------------------- */

CREATE VIEW dbo.vw_Orientandos
AS
SELECT
    o.OrientadorId AS PesquisadorId,
    pm.Nome AS PesquisadorNome,
    pm.Publicado AS PesquisadorPublicado,
    o.EstudanteId,
    em.Nome AS EstudanteNome,
    em.Publicado AS EstudantePublicado,
    CAST('OrientacaoPrincipal' AS VARCHAR(30)) AS TipoVinculo,
    CAST(CASE WHEN o.Atual = 1 THEN 1 ELSE 0 END AS BIT) AS Atual,
    CAST(NULL AS NVARCHAR(200)) AS NomeExterno
FROM dbo.Orientacao AS o
INNER JOIN dbo.Pesquisador AS p ON p.MembroId = o.OrientadorId
INNER JOIN dbo.Membro AS pm ON pm.MembroId = p.MembroId
INNER JOIN dbo.Estudante AS e ON e.MembroId = o.EstudanteId
INNER JOIN dbo.Membro AS em ON em.MembroId = e.MembroId

UNION ALL

SELECT
    c.PesquisadorId,
    pm.Nome AS PesquisadorNome,
    pm.Publicado AS PesquisadorPublicado,
    c.EstudanteId,
    em.Nome AS EstudanteNome,
    em.Publicado AS EstudantePublicado,
    CAST('CoorientacaoInterna' AS VARCHAR(30)) AS TipoVinculo,
    CAST(NULL AS BIT) AS Atual,
    CAST(NULL AS NVARCHAR(200)) AS NomeExterno
FROM dbo.Coorientacao AS c
INNER JOIN dbo.Pesquisador AS p ON p.MembroId = c.PesquisadorId
INNER JOIN dbo.Membro AS pm ON pm.MembroId = p.MembroId
INNER JOIN dbo.Estudante AS e ON e.MembroId = c.EstudanteId
INNER JOIN dbo.Membro AS em ON em.MembroId = e.MembroId
WHERE c.PesquisadorId IS NOT NULL

UNION ALL

SELECT
    CAST(NULL AS INT) AS PesquisadorId,
    CAST(NULL AS NVARCHAR(150)) AS PesquisadorNome,
    CAST(NULL AS BIT) AS PesquisadorPublicado,
    c.EstudanteId,
    em.Nome AS EstudanteNome,
    em.Publicado AS EstudantePublicado,
    CAST('CoorientacaoExterna' AS VARCHAR(30)) AS TipoVinculo,
    CAST(NULL AS BIT) AS Atual,
    c.NomeExterno
FROM dbo.Coorientacao AS c
INNER JOIN dbo.Estudante AS e ON e.MembroId = c.EstudanteId
INNER JOIN dbo.Membro AS em ON em.MembroId = e.MembroId
WHERE c.NomeExterno IS NOT NULL;
GO

COMMIT TRANSACTION;
GO

PRINT N'Views criadas com sucesso em: $(DbName)';
PRINT N'Views: vw_ProjetoTotal, vw_ProjetoPesquisadores, vw_EstudanteProjeto, vw_MembroDestaques, vw_Orientandos.';
PRINT N'As views não filtram Publicado; a leitura pública deve aplicar as flags explicitamente.';
PRINT N'Não há view de verba por pesquisador; o relatório usa vw_ProjetoTotal pela coordenação atual.';

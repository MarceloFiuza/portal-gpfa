/*
    Portal GPFA - Parte 2
    Script 04 - conferência de integridade, somente leitura.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_Demo" ^
        -i "04-verificar-integridade.sql"

    Este script não insere, altera ou exclui dados.
    As consultas 1 a 10 e 14 são de integridade e devem retornar zero linhas.
    As consultas 11 a 13 são informativas; a 13 lista possíveis repetições de
    financiamento, que são permitidas pela regra atual.
    Não há cálculo de verba por pesquisador.
*/

:on error exit

SET NOCOUNT ON;

IF DB_ID(N'$(DbName)') IS NULL
BEGIN
    THROW 53000, N'O banco de destino não existe.', 1;
END;

USE [$(DbName)];
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF OBJECT_ID(N'dbo.Membro', N'U') IS NULL
   OR OBJECT_ID(N'dbo.vw_ProjetoTotal', N'V') IS NULL
BEGIN
    THROW 53000, N'Schema ou views ausentes. Execute 00, 01, 02 e 03 antes da conferência.', 1;
END;

PRINT N'1. Subtipos ausentes ou incompatíveis';
SELECT
    m.MembroId,
    m.Nome,
    m.TipoMembro,
    CASE WHEN p.MembroId IS NOT NULL THEN 1 ELSE 0 END AS TemPesquisador,
    CASE WHEN e.MembroId IS NOT NULL THEN 1 ELSE 0 END AS TemEstudante
FROM dbo.Membro AS m
LEFT JOIN dbo.Pesquisador AS p ON p.MembroId = m.MembroId
LEFT JOIN dbo.Estudante AS e ON e.MembroId = m.MembroId
WHERE (m.TipoMembro = 'P' AND p.MembroId IS NULL)
   OR (m.TipoMembro = 'E' AND e.MembroId IS NULL)
   OR (m.TipoMembro = 'T' AND (p.MembroId IS NOT NULL OR e.MembroId IS NOT NULL));

PRINT N'2. Estudantes sem projeto';
SELECT
    e.MembroId,
    m.Nome
FROM dbo.Estudante AS e
INNER JOIN dbo.Membro AS m ON m.MembroId = e.MembroId
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.EstudanteProjeto AS ep
    WHERE ep.EstudanteId = e.MembroId
);

PRINT N'3. Estudantes sem orientação coerente';
SELECT
    e.MembroId,
    m.Nome,
    e.Situacao,
    COUNT(o.OrientacaoId) AS TotalOrientacoes,
    SUM(CASE WHEN o.Atual = 1 THEN 1 ELSE 0 END) AS OrientacoesAtuais
FROM dbo.Estudante AS e
INNER JOIN dbo.Membro AS m ON m.MembroId = e.MembroId
LEFT JOIN dbo.Orientacao AS o ON o.EstudanteId = e.MembroId
GROUP BY e.MembroId, m.Nome, e.Situacao
HAVING COUNT(o.OrientacaoId) = 0
    OR (e.Situacao = 'Ativo'
        AND SUM(CASE WHEN o.Atual = 1 THEN 1 ELSE 0 END) <> 1)
    OR (e.Situacao = 'Concluido'
        AND SUM(CASE WHEN o.Atual = 1 THEN 1 ELSE 0 END) <> 0);

PRINT N'4. Perfis publicados sem exatamente cinco destaques';
SELECT
    m.MembroId,
    m.Nome,
    COUNT(d.PublicacaoId) AS Destaques
FROM dbo.Membro AS m
LEFT JOIN dbo.DestaquePublicacao AS d ON d.MembroId = m.MembroId
WHERE m.Publicado = 1
GROUP BY m.MembroId, m.Nome
HAVING COUNT(d.PublicacaoId) <> 5;

PRINT N'5. Publicações sem autores';
SELECT
    p.PublicacaoId,
    p.Titulo
FROM dbo.Publicacao AS p
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.PublicacaoAutor AS pa
    WHERE pa.PublicacaoId = p.PublicacaoId
);

PRINT N'6. Destaques sem autoria correspondente';
SELECT
    d.MembroId,
    d.PublicacaoId
FROM dbo.DestaquePublicacao AS d
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.PublicacaoAutor AS pa
    WHERE pa.PublicacaoId = d.PublicacaoId
      AND pa.MembroId = d.MembroId
);

PRINT N'7. Coordenador duplicado em participação';
SELECT
    pp.ProjetoId,
    pp.PesquisadorId
FROM dbo.ParticipacaoProjeto AS pp
INNER JOIN dbo.Projeto AS p ON p.ProjetoId = pp.ProjetoId
WHERE pp.PesquisadorId = p.CoordenadorId;

PRINT N'8. Marcadores EmExclusao persistidos';
SELECT
    e.MembroId,
    m.Nome
FROM dbo.Estudante AS e
INNER JOIN dbo.Membro AS m ON m.MembroId = e.MembroId
WHERE e.EmExclusao = 1;

PRINT N'9. Coorientações com origem inválida';
SELECT
    c.CoorientacaoId,
    c.EstudanteId,
    c.PesquisadorId,
    c.NomeExterno
FROM dbo.Coorientacao AS c
WHERE (c.PesquisadorId IS NULL AND c.NomeExterno IS NULL)
   OR (c.PesquisadorId IS NOT NULL AND c.NomeExterno IS NOT NULL);

PRINT N'10. Financiamentos com valor não positivo';
SELECT
    f.FinanciamentoId,
    f.ProjetoId,
    f.Fonte,
    f.Valor
FROM dbo.Financiamento AS f
WHERE f.Valor <= 0;

PRINT N'11. Totais por projeto (ausência de financiamento = NULL)';
SELECT
    v.ProjetoId,
    v.Titulo,
    v.Situacao,
    v.CoordenadorNome,
    v.TotalFinanciado,
    v.QuantidadeFinanciamentos
FROM dbo.vw_ProjetoTotal AS v
ORDER BY v.ProjetoId;

PRINT N'12. Total financeiro global (informativo; não é total por pesquisador)';
SELECT
    SUM(f.Valor) AS TotalGeral,
    COUNT(*) AS QuantidadeFinanciamentos
FROM dbo.Financiamento AS f;

PRINT N'13. Possíveis duplicações de financiamento por projeto/fonte/valor';
SELECT
    f.ProjetoId,
    f.Fonte,
    f.Valor,
    COUNT(*) AS Ocorrencias
FROM dbo.Financiamento AS f
GROUP BY f.ProjetoId, f.Fonte, f.Valor
HAVING COUNT(*) > 1;

PRINT N'14. Divergência entre view de total e soma direta';
SELECT
    v.ProjetoId,
    v.Titulo,
    v.TotalFinanciado,
    d.TotalDireto
FROM dbo.vw_ProjetoTotal AS v
LEFT JOIN
(
    SELECT
        f.ProjetoId,
        SUM(f.Valor) AS TotalDireto
    FROM dbo.Financiamento AS f
    GROUP BY f.ProjetoId
) AS d ON d.ProjetoId = v.ProjetoId
WHERE (v.TotalFinanciado IS NULL AND d.TotalDireto IS NOT NULL)
   OR (v.TotalFinanciado IS NOT NULL AND d.TotalDireto IS NULL)
   OR (v.TotalFinanciado <> d.TotalDireto);

PRINT N'Conferência concluída. As consultas 1 a 10 e 14 devem retornar zero linhas; as consultas 11 a 13 são informativas.';

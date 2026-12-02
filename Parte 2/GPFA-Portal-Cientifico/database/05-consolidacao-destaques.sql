/* ============================================================================
   GPFA - Script 05 - Consolidação da curadoria de destaques

   Objetivo:
   - Garantir que cada pesquisador de demonstração tenha exatamente cinco
     publicações em destaque, conforme a carta de requisitos do GPFA.
   - Tornar o script idempotente para permitir atualização de bancos existentes
     sem recriar toda a base.

   Uso:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -d GPFA_Portal -i 05-consolidacao-destaques.sql
   ============================================================================ */
:setvar DbName "GPFA_Portal"
USE [$(DbName)];
GO

/* 1. Publicações adicionais usadas para completar a curadoria. */
IF NOT EXISTS (SELECT 1 FROM dbo.Publicacao WHERE PublicacaoId = 15)
BEGIN
    SET IDENTITY_INSERT dbo.Publicacao ON;
    INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, Tipo, Doi, LinkAcesso, ProjetoId)
    VALUES (15, N'Metamateriais plasmônicos para sensoriamento óptico de alta sensibilidade',
            N'Photonics Research', 2024, N'Artigo', N'10.1000/gpfa.2024.052',
            N'https://doi.org/10.1000/gpfa.2024.052', 2);
    SET IDENTITY_INSERT dbo.Publicacao OFF;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Publicacao WHERE PublicacaoId = 16)
BEGIN
    SET IDENTITY_INSERT dbo.Publicacao ON;
    INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, Tipo, Doi, LinkAcesso, ProjetoId)
    VALUES (16, N'Correlações eletrônicas em interfaces de óxidos metálicos investigadas por espectroscopia de fotoelétrons',
            N'Applied Surface Science', 2023, N'Artigo', N'10.1000/gpfa.2023.033',
            N'https://doi.org/10.1000/gpfa.2023.033', 1);
    SET IDENTITY_INSERT dbo.Publicacao OFF;
END;
GO

/* 2. Autoria das publicações adicionais. */
IF NOT EXISTS (SELECT 1 FROM dbo.PublicacaoAutor WHERE PublicacaoId = 15 AND PesquisadorId = 2)
    INSERT dbo.PublicacaoAutor (PublicacaoId, PesquisadorId, OrdemAutoria) VALUES (15, 2, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.PublicacaoAutor WHERE PublicacaoId = 15 AND PesquisadorId = 4)
    INSERT dbo.PublicacaoAutor (PublicacaoId, PesquisadorId, OrdemAutoria) VALUES (15, 4, 2);
IF NOT EXISTS (SELECT 1 FROM dbo.PublicacaoAutor WHERE PublicacaoId = 16 AND PesquisadorId = 6)
    INSERT dbo.PublicacaoAutor (PublicacaoId, PesquisadorId, OrdemAutoria) VALUES (16, 6, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.PublicacaoAutor WHERE PublicacaoId = 16 AND PesquisadorId = 5)
    INSERT dbo.PublicacaoAutor (PublicacaoId, PesquisadorId, OrdemAutoria) VALUES (16, 5, 2);
GO

/* 3. Curadoria: cinco destaques para cada pesquisador de demonstração.
      O pesquisador 1 já possui cinco; os demais são reconfigurados para
      refletir a regra "exatamente os 5 melhores artigos" da carta. */
DELETE FROM dbo.DestaquePublicacao WHERE PesquisadorId IN (2, 3, 4, 5, 6);

INSERT dbo.DestaquePublicacao (PesquisadorId, PublicacaoId, Ordem) VALUES
 (2, 2, 1), (2, 7, 2), (2, 1, 3), (2, 11, 4), (2, 15, 5),
 (3, 3, 1), (3, 1, 2), (3, 5, 3), (3, 9, 4), (3, 13, 5),
 (4, 5, 1), (4, 14, 2), (4, 7, 3), (4, 10, 4), (4, 2, 5),
 (5, 4, 1), (5, 8, 2), (5, 5, 3), (5, 10, 4), (5, 14, 5),
 (6, 6, 1), (6, 11, 2), (6, 12, 3), (6, 4, 4), (6, 16, 5);
GO

PRINT N'Curadoria de destaques consolidada: cinco artigos por pesquisador.';
GO

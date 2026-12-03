/*
    Portal GPFA - Parte 2
    Testes de fluxo da manutenção (B5).

    ATENÇÃO:
      - Executar SOMENTE em banco de teste cujo nome comece com GPFA_Portal_Parte2_Test.
      - Pré-requisito: 00-create-database.sql, 01-schema.sql, 02-views.sql e 03-seed.sql.
      - Usa os membros, projetos e publicações do seed como cenário-base.
      - Cada caso abre sua própria transação e faz ROLLBACK.
      - O script não executa COMMIT e não deixa dados de teste gravados.
      - Não depende da continuidade de contadores IDENTITY.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_Test_B5" ^
        -i "02-fluxos-manutencao.sql"
*/

:on error exit

SET NOCOUNT ON;
SET XACT_ABORT OFF;

USE [$(DbName)];

IF DB_NAME() NOT LIKE N'GPFA[_]Portal[_]Parte2[_]Test%'
BEGIN
    THROW 52000, N'Este script só pode ser executado em banco de teste cujo nome comece com GPFA_Portal_Parte2_Test.', 1;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Membro WHERE MembroId = 1)
   OR NOT EXISTS (SELECT 1 FROM dbo.Projeto WHERE ProjetoId = 101)
   OR NOT EXISTS (SELECT 1 FROM dbo.Publicacao WHERE PublicacaoId = 1)
BEGIN
    THROW 52001, N'O cenário do seed não foi encontrado. Execute 00, 01, 02 e 03 antes deste script.', 1;
END;

CREATE TABLE #Resultados
(
    Caso NVARCHAR(120) NOT NULL,
    Esperado INT NULL,
    Obtido INT NULL,
    Estado VARCHAR(20) NOT NULL,
    Detalhe NVARCHAR(4000) NULL
);

/* 1. Cadastro de pesquisador em preparação. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'P', N'Pesquisador B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    SET IDENTITY_INSERT dbo.Membro OFF;

    INSERT dbo.Pesquisador (MembroId, TipoMembro) VALUES (10, 'P');

    IF NOT EXISTS (SELECT 1 FROM dbo.Membro WHERE MembroId = 10 AND Publicado = 0)
        THROW 51999, N'FALHA: pesquisador não ficou em preparação.', 1;

    INSERT #Resultados VALUES (N'Cadastro de pesquisador em preparação', NULL, NULL, 'OK', N'Membro e subtipo criados com Publicado = 0.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Cadastro de pesquisador em preparação', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 2. Cadastro de estudante ativo com projeto e orientação. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'E', N'Estudante B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    SET IDENTITY_INSERT dbo.Membro OFF;

    INSERT dbo.Estudante (MembroId, TipoMembro, Nivel, Situacao, BolsistaIniciacaoCientifica)
    VALUES (10, 'E', 'Graduacao', 'Ativo', 1);

    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId) VALUES (10, 101);
    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual) VALUES (10, 1, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 10 AND ProjetoId = 101)
        THROW 51999, N'FALHA: projeto do estudante não foi criado.', 1;
    IF (SELECT COUNT(*) FROM dbo.Orientacao WHERE EstudanteId = 10 AND Atual = 1) <> 1
        THROW 51999, N'FALHA: estudante ativo não ficou com uma orientação atual.', 1;

    INSERT #Resultados VALUES (N'Cadastro de estudante ativo', NULL, NULL, 'OK', N'Projeto e orientação atual criados.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Cadastro de estudante ativo', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 3. Cadastro de técnico em preparação. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'T', N'Técnico B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    SET IDENTITY_INSERT dbo.Membro OFF;

    IF NOT EXISTS (SELECT 1 FROM dbo.Membro WHERE MembroId = 10 AND TipoMembro = 'T' AND Publicado = 0)
        THROW 51999, N'FALHA: técnico não ficou em preparação.', 1;

    INSERT #Resultados VALUES (N'Cadastro de técnico em preparação', NULL, NULL, 'OK', N'Técnico sem subtipo criado com Publicado = 0.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Cadastro de técnico em preparação', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 4. Preparação seguida de cinco destaques e publicação. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'P', N'Pesquisador B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    INSERT dbo.Pesquisador (MembroId, TipoMembro) VALUES (10, 'P');
    SET IDENTITY_INSERT dbo.Membro OFF;
    SET IDENTITY_INSERT dbo.Publicacao ON;

    DECLARE @PublicacaoId INT = 90;
    WHILE @PublicacaoId <= 94
    BEGIN
        INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, LinkAcesso)
        VALUES
        (
            @PublicacaoId,
            N'Publicação B5 ' + CONVERT(NVARCHAR(10), @PublicacaoId),
            N'Veículo B5', 2025,
            N'https://example.org/artigos/b5/' + CONVERT(NVARCHAR(10), @PublicacaoId)
        );
        INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId) VALUES (@PublicacaoId, 10);
        INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (10, @PublicacaoId);
        SET @PublicacaoId += 1;
    END;

    SET IDENTITY_INSERT dbo.Publicacao OFF;

    UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 10;

    IF (SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE MembroId = 10) <> 5
        THROW 51999, N'FALHA: o perfil não ficou com cinco destaques.', 1;
    IF (SELECT Publicado FROM dbo.Membro WHERE MembroId = 10) <> 1
        THROW 51999, N'FALHA: o perfil não foi publicado.', 1;

    INSERT #Resultados VALUES (N'Publicação com cinco destaques', NULL, NULL, 'OK', N'Preparação, autoria, cinco destaques e publicação.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Publicação com cinco destaques', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 5. Publicação bloqueada com quatro destaques. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'P', N'Pesquisador B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    INSERT dbo.Pesquisador (MembroId, TipoMembro) VALUES (10, 'P');
    SET IDENTITY_INSERT dbo.Membro OFF;
    SET IDENTITY_INSERT dbo.Publicacao ON;

    DECLARE @PublicacaoId INT = 90;
    WHILE @PublicacaoId <= 93
    BEGIN
        INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, LinkAcesso)
        VALUES (@PublicacaoId, N'Publicação B5', N'Veículo B5', 2025, N'https://example.org/artigos/b5/4');
        INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId) VALUES (@PublicacaoId, 10);
        INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (10, @PublicacaoId);
        SET @PublicacaoId += 1;
    END;

    SET IDENTITY_INSERT dbo.Publicacao OFF;

    BEGIN TRY
        UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 10;
        INSERT #Resultados VALUES (N'Bloqueio com quatro destaques', 50001, NULL, 'FALHOU', N'A publicação foi aceita com quatro destaques.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 50001
            INSERT #Resultados VALUES (N'Bloqueio com quatro destaques', 50001, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Bloqueio com quatro destaques', 50001, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Bloqueio com quatro destaques', 50001, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 6. Sexto destaque bloqueado em preparação. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'P', N'Pesquisador B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    INSERT dbo.Pesquisador (MembroId, TipoMembro) VALUES (10, 'P');
    SET IDENTITY_INSERT dbo.Membro OFF;
    SET IDENTITY_INSERT dbo.Publicacao ON;

    DECLARE @PublicacaoId INT = 90;
    WHILE @PublicacaoId <= 95
    BEGIN
        INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, LinkAcesso)
        VALUES (@PublicacaoId, N'Publicação B5', N'Veículo B5', 2025, N'https://example.org/artigos/b5/6');
        INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId) VALUES (@PublicacaoId, 10);
        SET @PublicacaoId += 1;
    END;

    SET IDENTITY_INSERT dbo.Publicacao OFF;

    INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES
        (10, 90), (10, 91), (10, 92), (10, 93), (10, 94);

    BEGIN TRY
        INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (10, 95);
        INSERT #Resultados VALUES (N'Bloqueio do sexto destaque', 50001, NULL, 'FALHOU', N'O sexto destaque foi aceito.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 50001
            INSERT #Resultados VALUES (N'Bloqueio do sexto destaque', 50001, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Bloqueio do sexto destaque', 50001, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Bloqueio do sexto destaque', 50001, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 7. Remoção de autoria usada em destaque é bloqueada. */
BEGIN TRY
    BEGIN TRANSACTION;

    BEGIN TRY
        DELETE FROM dbo.PublicacaoAutor WHERE PublicacaoId = 1 AND MembroId = 1;
        INSERT #Resultados VALUES (N'Bloqueio de autoria destacada', 547, NULL, 'FALHOU', N'A autoria destacada foi removida.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            INSERT #Resultados VALUES (N'Bloqueio de autoria destacada', 547, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Bloqueio de autoria destacada', 547, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Bloqueio de autoria destacada', 547, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 8. Exclusão de publicação destacada é bloqueada. */
BEGIN TRY
    BEGIN TRANSACTION;

    BEGIN TRY
        DELETE FROM dbo.Publicacao WHERE PublicacaoId = 1;
        INSERT #Resultados VALUES (N'Bloqueio de publicação destacada', 547, NULL, 'FALHOU', N'A publicação destacada foi excluída.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            INSERT #Resultados VALUES (N'Bloqueio de publicação destacada', 547, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Bloqueio de publicação destacada', 547, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Bloqueio de publicação destacada', 547, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 9. Troca de orientador preserva o vínculo anterior como passado. */
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE dbo.Orientacao SET Atual = 0 WHERE EstudanteId = 4 AND Atual = 1;
    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual) VALUES (4, 2, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Orientacao WHERE EstudanteId = 4 AND OrientadorId = 1 AND Atual = 0)
        THROW 51999, N'FALHA: orientador anterior não ficou como passado.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Orientacao WHERE EstudanteId = 4 AND OrientadorId = 2 AND Atual = 1)
        THROW 51999, N'FALHA: novo orientador não ficou atual.', 1;

    INSERT #Resultados VALUES (N'Troca de orientador', NULL, NULL, 'OK', N'Vínculo anterior preservado como passado.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Troca de orientador', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 10. Conclusão com orientação atual é bloqueada. */
BEGIN TRY
    BEGIN TRANSACTION;

    BEGIN TRY
        UPDATE dbo.Estudante SET Situacao = 'Concluido' WHERE MembroId = 4;
        INSERT #Resultados VALUES (N'Bloqueio de conclusão com orientação', 50004, NULL, 'FALHOU', N'A conclusão foi aceita com orientação atual.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 50004
            INSERT #Resultados VALUES (N'Bloqueio de conclusão com orientação', 50004, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Bloqueio de conclusão com orientação', 50004, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Bloqueio de conclusão com orientação', 50004, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 11. Conclusão válida encerra a orientação atual. */
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE dbo.Orientacao SET Atual = 0 WHERE EstudanteId = 4 AND Atual = 1;
    UPDATE dbo.Estudante SET Situacao = 'Concluido' WHERE MembroId = 4;

    IF EXISTS (SELECT 1 FROM dbo.Orientacao WHERE EstudanteId = 4 AND Atual = 1)
        THROW 51999, N'FALHA: estudante concluído continuou com orientação atual.', 1;

    INSERT #Resultados VALUES (N'Conclusão válida', NULL, NULL, 'OK', N'Orientação encerrada antes da conclusão.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Conclusão válida', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 12. Substituição do último projeto com inserção antes da exclusão. */
BEGIN TRY
    BEGIN TRANSACTION;

    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId) VALUES (6, 101);
    DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 103;

    IF NOT EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 101)
        THROW 51999, N'FALHA: novo projeto não permaneceu.', 1;
    IF EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 103)
        THROW 51999, N'FALHA: projeto antigo continuou.', 1;

    INSERT #Resultados VALUES (N'Substituição do último projeto', NULL, NULL, 'OK', N'Inserção antes da exclusão evitou o bloqueio do último vínculo.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Substituição do último projeto', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 13. Exclusão de técnico sem vínculos é permitida. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'T', N'Técnico B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    SET IDENTITY_INSERT dbo.Membro OFF;

    DELETE FROM dbo.Membro WHERE MembroId = 10;

    IF EXISTS (SELECT 1 FROM dbo.Membro WHERE MembroId = 10)
        THROW 51999, N'FALHA: técnico sem vínculos não foi excluído.', 1;

    INSERT #Resultados VALUES (N'Exclusão de técnico sem vínculos', NULL, NULL, 'OK', N'Técnico removido sem cascata de projetos ou publicações.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Exclusão de técnico sem vínculos', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 14. Exclusão de pesquisador com projeto é bloqueada. */
BEGIN TRY
    BEGIN TRANSACTION;

    BEGIN TRY
        DELETE FROM dbo.Membro WHERE MembroId = 1;
        INSERT #Resultados VALUES (N'Bloqueio de exclusão com projeto', 547, NULL, 'FALHOU', N'O pesquisador coordenador foi excluído.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            INSERT #Resultados VALUES (N'Bloqueio de exclusão com projeto', 547, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Bloqueio de exclusão com projeto', 547, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Bloqueio de exclusão com projeto', 547, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 15. Rollback de operação parcialmente executada. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Membro ON;
    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        10, 'P', N'Pesquisador B5', N'Formação B5', N'Biografia B5', N'Pesquisa B5',
        N'~/Conteudo/Imagens/teste-b5.svg',
        N'https://example.org/lattes/b5', N'https://example.org/orcid/b5',
        N'https://example.org/scholar/b5', 0
    );
    SET IDENTITY_INSERT dbo.Membro OFF;

    INSERT dbo.Pesquisador (MembroId, TipoMembro) VALUES (10, 'P');

    BEGIN TRY
        INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (10, 999999);
    END TRY
    BEGIN CATCH
        -- A falha esperada não confirma a operação.
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Membro WHERE MembroId = 10)
        THROW 51999, N'FALHA: membro parcialmente criado permaneceu após rollback.', 1;

    INSERT #Resultados VALUES (N'Rollback de operação parcial', NULL, NULL, 'OK', N'Membro e subtipo desfeitos após falha.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Rollback de operação parcial', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 16. Substituição transacional dos cinco destaques de perfil publicado. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Publicacao ON;
    DECLARE @PublicacaoId INT = 90;
    WHILE @PublicacaoId <= 94
    BEGIN
        INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, LinkAcesso)
        VALUES (@PublicacaoId, N'Publicação substituta B5', N'Veículo B5', 2025, N'https://example.org/artigos/b5/substituta');
        INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId) VALUES (@PublicacaoId, 1);
        SET @PublicacaoId += 1;
    END;
    SET IDENTITY_INSERT dbo.Publicacao OFF;

    UPDATE dbo.Membro SET Publicado = 0 WHERE MembroId = 1;
    DELETE FROM dbo.DestaquePublicacao WHERE MembroId = 1;
    INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES
        (1, 90), (1, 91), (1, 92), (1, 93), (1, 94);
    UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 1;

    IF (SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE MembroId = 1) <> 5
        THROW 51999, N'FALHA: substituição não deixou cinco destaques.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.DestaquePublicacao WHERE MembroId = 1 AND PublicacaoId = 90)
        THROW 51999, N'FALHA: novo destaque não foi gravado.', 1;
    IF (SELECT Publicado FROM dbo.Membro WHERE MembroId = 1) <> 1
        THROW 51999, N'FALHA: perfil não voltou a publicado.', 1;

    INSERT #Resultados VALUES (N'Substituição dos cinco destaques', NULL, NULL, 'OK', N'Perfil despublicado, destaques trocados e perfil republicado na mesma transação.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Substituição dos cinco destaques', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* Resumo final. */
SELECT Caso, Esperado, Obtido, Estado, Detalhe
FROM #Resultados
ORDER BY Caso;

IF EXISTS (SELECT 1 FROM #Resultados WHERE Estado <> 'OK')
BEGIN
    THROW 52999, N'Há casos de teste de manutenção com falha. Consulte a tabela de resultados.', 1;
END;

PRINT N'Todos os casos de fluxo da manutenção foram aprovados.';
PRINT N'Cada caso usou transação independente e rollback; nenhum dado de teste foi confirmado.';

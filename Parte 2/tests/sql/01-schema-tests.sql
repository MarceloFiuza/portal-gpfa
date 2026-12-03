/*
    Portal GPFA - Parte 2
    Testes do schema B2A - casos independentes.

    ATENÇÃO:
      - Executar SOMENTE em banco de teste cujo nome comece com GPFA_Portal_Parte2_Test.
      - Cada caso abre sua própria transação, prepara os dados e faz ROLLBACK.
      - O script não executa COMMIT e não deixa dados de teste gravados.
      - O schema deve ter sido criado pelo 00-create-database.sql e 01-schema.sql.
      - O script não depende da continuidade de contadores IDENTITY; usa IDs
        explícitos para membros, publicações e projetos do cenário-base.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_Test_B2A" ^
        -i "01-schema-tests.sql"
*/

:on error exit

SET NOCOUNT ON;

USE [$(DbName)];

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF DB_NAME() NOT LIKE N'GPFA[_]Portal[_]Parte2[_]Test%'
BEGIN
    THROW 51000, N'Este script só pode ser executado em banco de teste cujo nome comece com GPFA_Portal_Parte2_Test.', 1;
END;

IF
(
    SELECT COUNT(*)
    FROM sys.tables
    WHERE schema_id = SCHEMA_ID(N'dbo')
      AND name IN
      (
          N'Membro', N'Pesquisador', N'Estudante', N'Projeto',
          N'ParticipacaoProjeto', N'EstudanteProjeto', N'Orientacao',
          N'Coorientacao', N'Publicacao', N'PublicacaoAutor',
          N'DestaquePublicacao', N'Financiamento'
      )
) <> 12
BEGIN
    THROW 51001, N'O schema não está completo no banco de teste. Execute 00-create-database.sql e 01-schema.sql antes.', 1;
END;

CREATE TABLE #Resultados
(
    Caso NVARCHAR(100) NOT NULL,
    Esperado INT NULL,
    Obtido INT NULL,
    Estado VARCHAR(20) NOT NULL,
    Detalhe NVARCHAR(4000) NULL
);
GO

/* =========================================================================
   Cenário-base independente.
   IDs explícitos:
     membros 1,2,3,4,5,6,8
     publicações 1..30 (cinco por membro 1..6) e 36..41 (seis do membro 8)
     projetos 101,102,103
   Os contadores IDENTITY podem avançar após rollback; os testes não dependem
   de continuidade desses contadores.
   ========================================================================= */

CREATE PROCEDURE #SetupBase
AS
BEGIN
    SET NOCOUNT ON;

    SET IDENTITY_INSERT dbo.Membro OFF;
    SET IDENTITY_INSERT dbo.Publicacao OFF;
    SET IDENTITY_INSERT dbo.Projeto OFF;

    SET IDENTITY_INSERT dbo.Membro ON;

    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
        (1, 'P', N'Pesquisador Teste 1', N'Formação fictícia 1', N'Biografia fictícia 1', N'Pesquisa fictícia 1', N'~/Conteudo/Imagens/teste1.svg', N'https://example.org/lattes/teste1', N'https://example.org/orcid/teste1', N'https://example.org/scholar/teste1', 0),
        (2, 'P', N'Pesquisador Teste 2', N'Formação fictícia 2', N'Biografia fictícia 2', N'Pesquisa fictícia 2', N'~/Conteudo/Imagens/teste2.svg', N'https://example.org/lattes/teste2', N'https://example.org/orcid/teste2', N'https://example.org/scholar/teste2', 0),
        (3, 'P', N'Pesquisador Teste 3', N'Formação fictícia 3', N'Biografia fictícia 3', N'Pesquisa fictícia 3', N'~/Conteudo/Imagens/teste3.svg', N'https://example.org/lattes/teste3', N'https://example.org/orcid/teste3', N'https://example.org/scholar/teste3', 0),
        (4, 'E', N'Estudante Teste 1', N'Graduação fictícia 1', N'Biografia fictícia 4', N'Pesquisa fictícia 4', N'~/Conteudo/Imagens/teste4.svg', N'https://example.org/lattes/teste4', N'https://example.org/orcid/teste4', N'https://example.org/scholar/teste4', 0),
        (5, 'E', N'Estudante Teste 2', N'Mestrado fictício 2', N'Biografia fictícia 5', N'Pesquisa fictícia 5', N'~/Conteudo/Imagens/teste5.svg', N'https://example.org/lattes/teste5', N'https://example.org/orcid/teste5', N'https://example.org/scholar/teste5', 0),
        (6, 'E', N'Estudante Teste 3', N'Graduação fictícia 6', N'Biografia fictícia 6', N'Pesquisa fictícia 6', N'~/Conteudo/Imagens/teste6.svg', N'https://example.org/lattes/teste6', N'https://example.org/orcid/teste6', N'https://example.org/scholar/teste6', 0),
        (8, 'P', N'Pesquisador Rascunho', N'Formação fictícia 8', N'Biografia fictícia 8', N'Pesquisa fictícia 8', N'~/Conteudo/Imagens/teste8.svg', N'https://example.org/lattes/teste8', N'https://example.org/orcid/teste8', N'https://example.org/scholar/teste8', 0),
        (9, 'E', N'Estudante Sem Publicações', N'Graduação fictícia 9', N'Biografia fictícia 9', N'Pesquisa fictícia 9', N'~/Conteudo/Imagens/teste9.svg', N'https://example.org/lattes/teste9', N'https://example.org/orcid/teste9', N'https://example.org/scholar/teste9', 0);

    SET IDENTITY_INSERT dbo.Membro OFF;

    INSERT dbo.Pesquisador (MembroId, TipoMembro)
    VALUES (1, 'P'), (2, 'P'), (3, 'P'), (8, 'P');

    INSERT dbo.Estudante (MembroId, TipoMembro, Nivel, Situacao, BolsistaIniciacaoCientifica)
    VALUES
        (4, 'E', 'Graduacao', 'Ativo', 1),
        (5, 'E', 'PosGraduacao', 'Ativo', 0),
        (6, 'E', 'Graduacao', 'Concluido', 0),
        (9, 'E', 'Graduacao', 'Ativo', 0);

    SET IDENTITY_INSERT dbo.Publicacao ON;

    DECLARE @MembroId INT = 1;
    DECLARE @Ordem INT;
    DECLARE @PublicacaoId INT = 1;

    WHILE @MembroId <= 6
    BEGIN
        SET @Ordem = 1;

        WHILE @Ordem <= 5
        BEGIN
            INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, LinkAcesso)
            VALUES
            (
                @PublicacaoId,
                N'Publicação Teste M' + CONVERT(NVARCHAR(10), @MembroId)
                    + N'-' + CONVERT(NVARCHAR(10), @Ordem),
                N'Veículo Teste',
                2020 + @Ordem,
                N'https://example.org/artigos/teste/'
                    + CONVERT(NVARCHAR(10), @MembroId)
                    + N'/' + CONVERT(NVARCHAR(10), @Ordem)
            );

            INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId)
            VALUES (@PublicacaoId, @MembroId);

            INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId)
            VALUES (@MembroId, @PublicacaoId);

            SET @PublicacaoId += 1;
            SET @Ordem += 1;
        END;

        SET @MembroId += 1;
    END;

    /* Seis publicações do pesquisador 8, sem destaques, para os testes de 4/6. */
    INSERT dbo.Publicacao (PublicacaoId, Titulo, Veiculo, Ano, LinkAcesso)
    VALUES
        (36, N'Publicação Rascunho 1', N'Veículo Teste', 2021, N'https://example.org/artigos/rascunho/1'),
        (37, N'Publicação Rascunho 2', N'Veículo Teste', 2022, N'https://example.org/artigos/rascunho/2'),
        (38, N'Publicação Rascunho 3', N'Veículo Teste', 2023, N'https://example.org/artigos/rascunho/3'),
        (39, N'Publicação Rascunho 4', N'Veículo Teste', 2024, N'https://example.org/artigos/rascunho/4'),
        (40, N'Publicação Rascunho 5', N'Veículo Teste', 2025, N'https://example.org/artigos/rascunho/5'),
        (41, N'Publicação Rascunho 6', N'Veículo Teste', 2025, N'https://example.org/artigos/rascunho/6');

    INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId)
    VALUES
        (36, 8), (37, 8), (38, 8),
        (39, 8), (40, 8), (41, 8);

    SET IDENTITY_INSERT dbo.Publicacao OFF;

    UPDATE dbo.Membro
    SET Publicado = 1
    WHERE MembroId IN (1, 2, 3);

    SET IDENTITY_INSERT dbo.Projeto ON;

    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES
        (101, N'Projeto Teste 1', N'Projeto fictício de teste 1.', 'EmAndamento', 1),
        (102, N'Projeto Teste 2', N'Projeto fictício de teste 2.', 'EmAndamento', 2),
        (103, N'Projeto Teste 3', N'Projeto fictício de teste 3.', 'Concluido', 3);

    SET IDENTITY_INSERT dbo.Projeto OFF;

    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId)
    VALUES (101, 2), (102, 3);

    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId)
    VALUES
        (4, 101),
        (4, 102),
        (5, 102),
        (6, 103),
        (9, 103);

    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual)
    VALUES
        (4, 1, 1),
        (6, 1, 0),
        (5, 2, 1),
        (9, 1, 1);

    INSERT dbo.Coorientacao (EstudanteId, PesquisadorId, NomeExterno)
    VALUES
        (4, NULL, N'Externo Teste 1'),
        (5, 3, NULL),
        (5, NULL, N'Externo Teste 2');

    UPDATE dbo.Membro
    SET Publicado = 1
    WHERE MembroId IN (4, 5, 6);

    INSERT dbo.Financiamento (ProjetoId, Fonte, Valor)
    VALUES
        (101, N'Fonte Teste', 120000.00),
        (102, N'Fonte Teste', 85000.00);
END;
GO

/* Executa um comando negativo e devolve uma linha de resultado.
   Confirma o número do erro esperado; não aceita qualquer exceção. */
CREATE PROCEDURE #TestarNegativo
    @Caso NVARCHAR(100),
    @Esperado INT,
    @Comando NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Obtido INT = NULL;
    DECLARE @Estado VARCHAR(20);
    DECLARE @Detalhe NVARCHAR(4000) = NULL;

    BEGIN TRY
        EXEC sys.sp_executesql @Comando;
        SET @Estado = 'FALHOU';
        SET @Detalhe = N'Nenhum erro foi lançado.';
    END TRY
    BEGIN CATCH
        SET @Obtido = ERROR_NUMBER();
        SET @Detalhe = ERROR_MESSAGE();

        IF @Obtido = @Esperado
            SET @Estado = 'OK';
        ELSE
            SET @Estado = 'ERRO_INESPERADO';

        IF XACT_STATE() = -1 AND @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
    END CATCH;

    SELECT @Caso, @Esperado, @Obtido, @Estado, @Detalhe;
END;
GO

/* =========================================================================
   Caso positivo 1 - sequência de inicialização
   ========================================================================= */

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    IF (SELECT COUNT(*) FROM dbo.Membro) <> 8
        THROW 51999, N'FALHA: cenário-base deveria ter 8 membros.', 1;
    IF (SELECT COUNT(*) FROM dbo.Membro WHERE Publicado = 1) <> 6
        THROW 51999, N'FALHA: cenário-base deveria ter 6 perfis publicados.', 1;
    IF (SELECT COUNT(*) FROM dbo.Publicacao) <> 36
        THROW 51999, N'FALHA: cenário-base deveria ter 36 publicações.', 1;
    IF (SELECT COUNT(*) FROM dbo.PublicacaoAutor) <> 36
        THROW 51999, N'FALHA: cenário-base deveria ter 36 autorias.', 1;
    IF (SELECT COUNT(*) FROM dbo.DestaquePublicacao) <> 30
        THROW 51999, N'FALHA: cenário-base deveria ter 30 destaques.', 1;
    IF (SELECT COUNT(*) FROM dbo.Projeto) <> 3
        THROW 51999, N'FALHA: cenário-base deveria ter 3 projetos.', 1;
    IF (SELECT COUNT(*) FROM dbo.EstudanteProjeto) <> 5
        THROW 51999, N'FALHA: cenário-base deveria ter 5 vínculos estudante/projeto.', 1;
    IF (SELECT COUNT(*) FROM dbo.Orientacao) <> 4
        THROW 51999, N'FALHA: cenário-base deveria ter 4 orientações.', 1;
    IF (SELECT COUNT(*) FROM dbo.Coorientacao) <> 3
        THROW 51999, N'FALHA: cenário-base deveria ter 3 coorientações.', 1;
    IF (SELECT COUNT(*) FROM dbo.Financiamento) <> 2
        THROW 51999, N'FALHA: cenário-base deveria ter 2 financiamentos.', 1;

    INSERT #Resultados (Caso, Esperado, Obtido, Estado, Detalhe)
    VALUES (N'Inicialização completa', NULL, NULL, 'OK', N'Sequência criada e contagens conferidas.');

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados (Caso, Esperado, Obtido, Estado, Detalhe)
    VALUES (N'Inicialização completa', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* =========================================================================
   Casos negativos independentes
   ========================================================================= */

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Subtipo incompatível', 547,
        N'INSERT dbo.Pesquisador (MembroId, TipoMembro) VALUES (4, ''P'');';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Subtipo incompatível', 547, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Destaque de não autor', 547,
        N'INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (4, 1);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Destaque de não autor', 547, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Seis destaques multilinha', 50001,
        N'INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (8,36),(8,37),(8,38),(8,39),(8,40),(8,41);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Seis destaques multilinha', 50001, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Publicação com quatro destaques', 50001,
        N'INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (8,36),(8,37),(8,38),(8,39); UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 8;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Publicação com quatro destaques', 50001, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Sexto destaque', 50001,
        N'INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (8,36),(8,37),(8,38),(8,39),(8,40); INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId) VALUES (8,41);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Sexto destaque', 50001, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Exclusão multilinha de destaques publicados', 50001,
        N'DELETE FROM dbo.DestaquePublicacao WHERE MembroId = 1;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Exclusão multilinha de destaques publicados', 50001, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Remoção do último projeto', 50002,
        N'DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = 6;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Remoção do último projeto', 50002, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Exclusão multilinha dos dois projetos', 50002,
        N'DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = 4;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Exclusão multilinha dos dois projetos', 50002, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Segunda orientação atual', 2601,
        N'INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual) VALUES (4, 2, 1);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Segunda orientação atual', 2601, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Conclusão com orientação atual', 50004,
        N'UPDATE dbo.Estudante SET Situacao = ''Concluido'' WHERE MembroId = 4;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Conclusão com orientação atual', 50004, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Orientação atual de concluído', 50004,
        N'INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual) VALUES (6, 2, 1);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Orientação atual de concluído', 50004, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Coordenador como participante', 50003,
        N'INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId) VALUES (101, 1);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Coordenador como participante', 50003, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Troca direta para participante', 50003,
        N'UPDATE dbo.Projeto SET CoordenadorId = 2 WHERE ProjetoId = 101;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Troca direta para participante', 50003, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Financiamento zero', 547,
        N'INSERT dbo.Financiamento (ProjetoId, Fonte, Valor) VALUES (101, N''Teste'', 0);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Financiamento zero', 547, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Financiamento negativo', 547,
        N'INSERT dbo.Financiamento (ProjetoId, Fonte, Valor) VALUES (101, N''Teste'', -1.00);';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Financiamento negativo', 547, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Coorientação com duas origens', 547,
        N'INSERT dbo.Coorientacao (EstudanteId, PesquisadorId, NomeExterno) VALUES (4, 1, N''Externo'');';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Coorientação com duas origens', 547, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;
    INSERT #Resultados
    EXEC #TestarNegativo N'Publicação de rascunho sem cinco destaques', 50001,
        N'UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 8;';
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Publicação de rascunho sem cinco destaques', 50001, NULL, 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* =========================================================================
   Casos positivos independentes
   ========================================================================= */

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    DECLARE @NovasDestaques TABLE (PublicacaoId INT NOT NULL);

    INSERT dbo.Publicacao (Titulo, Veiculo, Ano, LinkAcesso)
    VALUES
        (N'Extra M1 1', N'Veículo Teste', 2025, N'https://example.org/artigos/extra/1'),
        (N'Extra M1 2', N'Veículo Teste', 2025, N'https://example.org/artigos/extra/2'),
        (N'Extra M1 3', N'Veículo Teste', 2025, N'https://example.org/artigos/extra/3'),
        (N'Extra M1 4', N'Veículo Teste', 2025, N'https://example.org/artigos/extra/4'),
        (N'Extra M1 5', N'Veículo Teste', 2025, N'https://example.org/artigos/extra/5');

    INSERT @NovasDestaques (PublicacaoId)
    SELECT PublicacaoId
    FROM dbo.Publicacao
    WHERE Titulo LIKE N'Extra M1 %';

    INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId)
    SELECT PublicacaoId, 1 FROM @NovasDestaques;

    UPDATE dbo.Membro SET Publicado = 0 WHERE MembroId = 1;
    DELETE FROM dbo.DestaquePublicacao WHERE MembroId = 1;
    INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId)
    SELECT 1, PublicacaoId FROM @NovasDestaques;
    UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 1;

    IF (SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE MembroId = 1) <> 5
        THROW 51999, N'FALHA: substituição válida não terminou com cinco destaques.', 1;

    INSERT #Resultados VALUES (N'Substituição válida dos cinco destaques', NULL, NULL, 'OK', N'Cinco destaques substituídos.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Substituição válida dos cinco destaques', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    DELETE FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 101 AND PesquisadorId = 2;
    UPDATE dbo.Projeto SET CoordenadorId = 2 WHERE ProjetoId = 101;
    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId) VALUES (101, 1);

    IF (SELECT CoordenadorId FROM dbo.Projeto WHERE ProjetoId = 101) <> 2
        THROW 51999, N'FALHA: troca de coordenador não aplicada.', 1;
    IF EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 101 AND PesquisadorId = 2)
        THROW 51999, N'FALHA: novo coordenador continuou como participante.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 101 AND PesquisadorId = 1)
        THROW 51999, N'FALHA: antigo coordenador não foi incluído como participante.', 1;

    INSERT #Resultados VALUES (N'Troca explícita de coordenador', NULL, NULL, 'OK', N'Coordenador trocado sem duplicidade.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Troca explícita de coordenador', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    UPDATE dbo.Orientacao SET Atual = 0 WHERE EstudanteId = 4 AND Atual = 1;
    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual) VALUES (4, 2, 1);

    IF (SELECT COUNT(*) FROM dbo.Orientacao WHERE EstudanteId = 4 AND Atual = 1) <> 1
        THROW 51999, N'FALHA: estudante 4 não ficou com uma orientação atual.', 1;
    IF (SELECT OrientadorId FROM dbo.Orientacao WHERE EstudanteId = 4 AND Atual = 1) <> 2
        THROW 51999, N'FALHA: novo orientador não é o esperado.', 1;

    INSERT #Resultados VALUES (N'Troca válida de orientador', NULL, NULL, 'OK', N'Orientação atual substituída.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Troca válida de orientador', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    UPDATE dbo.Orientacao SET Atual = 0 WHERE EstudanteId = 4 AND Atual = 1;
    UPDATE dbo.Estudante SET Situacao = 'Concluido' WHERE MembroId = 4;

    IF (SELECT COUNT(*) FROM dbo.Orientacao WHERE EstudanteId = 4 AND Atual = 1) <> 0
        THROW 51999, N'FALHA: estudante concluído continuou com orientação atual.', 1;

    INSERT #Resultados VALUES (N'Conclusão válida de estudante', NULL, NULL, 'OK', N'Orientação encerrada antes da conclusão.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Conclusão válida de estudante', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    UPDATE dbo.Estudante SET EmExclusao = 1 WHERE MembroId = 9;
    DELETE FROM dbo.Membro WHERE MembroId = 9;

    IF EXISTS (SELECT 1 FROM dbo.Estudante WHERE MembroId = 9)
        THROW 51999, N'FALHA: estudante 9 continuou existindo.', 1;
    IF EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 9)
        THROW 51999, N'FALHA: vínculo do estudante 9 continuou existindo.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Orientacao WHERE EstudanteId = 9)
        THROW 51999, N'FALHA: orientação do estudante 9 continuou existindo.', 1;

    INSERT #Resultados VALUES (N'Exclusão completa de estudante', NULL, NULL, 'OK', N'Estudante e vínculos removidos.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Exclusão completa de estudante', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId)
    VALUES (8, 36), (8, 37), (8, 38), (8, 39), (8, 40);
    UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = 8;

    IF (SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE MembroId = 8) <> 5
        THROW 51999, N'FALHA: rascunho não ficou com cinco destaques.', 1;
    IF (SELECT Publicado FROM dbo.Membro WHERE MembroId = 8) <> 1
        THROW 51999, N'FALHA: rascunho não foi publicado.', 1;

    INSERT #Resultados VALUES (N'Publicação válida de rascunho', NULL, NULL, 'OK', N'Rascunho publicado com cinco destaques.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Publicação válida de rascunho', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC #SetupBase;

    INSERT dbo.Financiamento (ProjetoId, Fonte, Valor)
    VALUES (103, N'Fonte Teste Positiva', 1234.56);

    IF (SELECT Valor FROM dbo.Financiamento WHERE ProjetoId = 103 AND Fonte = N'Fonte Teste Positiva') <> 1234.56
        THROW 51999, N'FALHA: financiamento positivo não foi gravado com precisão decimal.', 1;

    INSERT #Resultados VALUES (N'Financiamento positivo', NULL, NULL, 'OK', N'Valor decimal gravado.');
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Financiamento positivo', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* =========================================================================
   Resumo final
   ========================================================================= */

SELECT
    Caso,
    Esperado,
    Obtido,
    Estado,
    Detalhe
FROM #Resultados
ORDER BY Caso;

IF EXISTS (SELECT 1 FROM #Resultados WHERE Estado <> 'OK')
BEGIN
    THROW 51999, N'Há casos de teste com falha. Consulte a tabela de resultados.', 1;
END;

PRINT N'Todos os casos de teste do schema foram aprovados.';
PRINT N'Cada caso usou transação independente e rollback; nenhum dado de teste foi confirmado.';

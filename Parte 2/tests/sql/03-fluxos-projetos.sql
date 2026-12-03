/*
    Portal GPFA - Parte 2
    Testes de fluxo de projetos e financiamentos (B6).

    ATENÇÃO:
      - Executar SOMENTE em banco de teste cujo nome comece com GPFA_Portal_Parte2_Test.
      - Pré-requisito: 00, 01, 02-views.sql e 03-seed.sql.
      - Cada caso usa transação independente e ROLLBACK.
      - Não executa COMMIT e não deixa dados de teste gravados.
*/

:on error exit

SET NOCOUNT ON;
SET XACT_ABORT OFF;

USE [$(DbName)];

IF DB_NAME() NOT LIKE N'GPFA[_]Portal[_]Parte2[_]Test%'
BEGIN
    THROW 53000, N'Este script só pode ser executado em banco de teste cujo nome comece com GPFA_Portal_Parte2_Test.', 1;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Membro WHERE MembroId = 1)
   OR NOT EXISTS (SELECT 1 FROM dbo.Projeto WHERE ProjetoId = 101)
   OR NOT EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 103)
BEGIN
    THROW 53001, N'O cenário do seed não foi encontrado. Execute 00, 01, 02 e 03 antes deste script.', 1;
END;

CREATE TABLE #Resultados
(
    Caso NVARCHAR(120) NOT NULL,
    Esperado INT NULL,
    Obtido INT NULL,
    Estado VARCHAR(20) NOT NULL,
    Detalhe NVARCHAR(4000) NULL
);

/* 1. Criação de projeto com coordenador, participante e estudante. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Projeto ON;
    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES (200, N'Projeto B6 Teste', N'Projeto fictício de teste B6.', 'EmAndamento', 1);
    SET IDENTITY_INSERT dbo.Projeto OFF;

    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId) VALUES (200, 2);
    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId) VALUES (4, 200);

    IF (SELECT CoordenadorId FROM dbo.Projeto WHERE ProjetoId = 200) <> 1
        THROW 53999, N'FALHA: coordenador incorreto.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 200 AND PesquisadorId = 2)
        THROW 53999, N'FALHA: participante não foi gravado.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE ProjetoId = 200 AND EstudanteId = 4)
        THROW 53999, N'FALHA: estudante não foi vinculado.', 1;

    INSERT #Resultados VALUES (N'Criação de projeto com equipe', NULL, NULL, 'OK', N'Coordenador, participante e estudante gravados.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Criação de projeto com equipe', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 2. Troca direta para participante é bloqueada pelo trigger. */
BEGIN TRY
    BEGIN TRANSACTION;

    BEGIN TRY
        UPDATE dbo.Projeto SET CoordenadorId = 2 WHERE ProjetoId = 101;
        INSERT #Resultados VALUES (N'Troca direta para participante', 50003, NULL, 'FALHOU', N'A troca direta foi aceita.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 50003
            INSERT #Resultados VALUES (N'Troca direta para participante', 50003, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Troca direta para participante', 50003, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Troca direta para participante', 50003, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 3. Troca explícita de coordenador, removendo participação e incluindo o anterior. */
BEGIN TRY
    BEGIN TRANSACTION;

    DELETE FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 101 AND PesquisadorId = 2;
    UPDATE dbo.Projeto SET CoordenadorId = 2 WHERE ProjetoId = 101;
    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId) VALUES (101, 1);

    IF (SELECT CoordenadorId FROM dbo.Projeto WHERE ProjetoId = 101) <> 2
        THROW 53999, N'FALHA: coordenador não foi alterado.', 1;
    IF EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 101 AND PesquisadorId = 2)
        THROW 53999, N'FALHA: novo coordenador continuou como participante.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 101 AND PesquisadorId = 1)
        THROW 53999, N'FALHA: coordenador anterior não foi incluído como participante.', 1;
    IF (SELECT COUNT(*) FROM dbo.vw_ProjetoPesquisadores WHERE ProjetoId = 101) <> 2
        THROW 53999, N'FALHA: a view duplicou pesquisadores na troca.', 1;

    INSERT #Resultados VALUES (N'Troca explícita de coordenador', NULL, NULL, 'OK', N'Participação removida e coordenador anterior incluído.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Troca explícita de coordenador', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 4. Remoção do último projeto do estudante é bloqueada. */
BEGIN TRY
    BEGIN TRANSACTION;

    BEGIN TRY
        DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 103;
        INSERT #Resultados VALUES (N'Remoção do último projeto', 50002, NULL, 'FALHOU', N'O último projeto foi removido.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 50002
            INSERT #Resultados VALUES (N'Remoção do último projeto', 50002, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Remoção do último projeto', 50002, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Remoção do último projeto', 50002, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 5. Substituição do último projeto insere o novo antes de remover o antigo. */
BEGIN TRY
    BEGIN TRANSACTION;

    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId) VALUES (6, 101);
    DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 103;

    IF NOT EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 101)
        THROW 53999, N'FALHA: novo projeto do estudante não ficou.', 1;
    IF EXISTS (SELECT 1 FROM dbo.EstudanteProjeto WHERE EstudanteId = 6 AND ProjetoId = 103)
        THROW 53999, N'FALHA: projeto antigo do estudante continuou.', 1;

    INSERT #Resultados VALUES (N'Substituição de projeto do estudante', NULL, NULL, 'OK', N'Inserção antes da exclusão manteve o vínculo.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Substituição de projeto do estudante', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 6. Financiamentos com centavos, mesma fonte e total sem multiplicação. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Projeto ON;
    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES (200, N'Projeto B6 Financiamento', N'Projeto fictício de financiamento B6.', 'EmAndamento', 1);
    SET IDENTITY_INSERT dbo.Projeto OFF;

    INSERT dbo.Financiamento (ProjetoId, Fonte, Valor)
    VALUES
        (200, N'Fonte B6', 1234.56),
        (200, N'Fonte B6', 1234.56);

    IF (SELECT COUNT(*) FROM dbo.Financiamento WHERE ProjetoId = 200) <> 2
        THROW 53999, N'FALHA: financiamentos iguais não foram aceitos.', 1;
    IF (SELECT TotalFinanciado FROM dbo.vw_ProjetoTotal WHERE ProjetoId = 200) <> 2469.12
        THROW 53999, N'FALHA: total financiado incorreto ou multiplicado.', 1;

    DELETE FROM dbo.Financiamento WHERE ProjetoId = 200;
    IF (SELECT TotalFinanciado FROM dbo.vw_ProjetoTotal WHERE ProjetoId = 200) IS NOT NULL
        THROW 53999, N'FALHA: projeto sem financiamento não retornou NULL.', 1;

    INSERT #Resultados VALUES (N'Financiamentos e total do projeto', NULL, NULL, 'OK', N'Centavos, mesma fonte e NULL sem financiamento.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Financiamentos e total do projeto', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 7. Exclusão de projeto com vínculos é bloqueada. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Projeto ON;
    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES (200, N'Projeto B6 com vínculos', N'Projeto fictício com vínculos B6.', 'EmAndamento', 1);
    SET IDENTITY_INSERT dbo.Projeto OFF;

    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId) VALUES (200, 2);
    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId) VALUES (4, 200);
    INSERT dbo.Financiamento (ProjetoId, Fonte, Valor) VALUES (200, N'Fonte B6', 10.00);

    BEGIN TRY
        DELETE FROM dbo.Projeto WHERE ProjetoId = 200;
        INSERT #Resultados VALUES (N'Exclusão de projeto com vínculos', 547, NULL, 'FALHOU', N'O projeto com vínculos foi excluído.');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            INSERT #Resultados VALUES (N'Exclusão de projeto com vínculos', 547, ERROR_NUMBER(), 'OK', ERROR_MESSAGE());
        ELSE
            INSERT #Resultados VALUES (N'Exclusão de projeto com vínculos', 547, ERROR_NUMBER(), 'ERRO_INESPERADO', ERROR_MESSAGE());
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Exclusão de projeto com vínculos', 547, ERROR_NUMBER(), 'ERRO_SETUP', ERROR_MESSAGE());
END CATCH;
GO

/* 8. Projeto sem vínculos pode ser excluído. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Projeto ON;
    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES (200, N'Projeto B6 sem vínculos', N'Projeto fictício sem vínculos B6.', 'EmAndamento', 1);
    SET IDENTITY_INSERT dbo.Projeto OFF;

    DELETE FROM dbo.Projeto WHERE ProjetoId = 200;
    IF EXISTS (SELECT 1 FROM dbo.Projeto WHERE ProjetoId = 200)
        THROW 53999, N'FALHA: projeto sem vínculos não foi excluído.', 1;

    INSERT #Resultados VALUES (N'Exclusão de projeto sem vínculos', NULL, NULL, 'OK', N'Projeto sem participantes, estudantes ou financiamentos removido.');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Exclusão de projeto sem vínculos', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

/* 9. Rollback de operação parcialmente executada. */
BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Projeto ON;
    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES (200, N'Projeto B6 rollback', N'Projeto fictício de rollback B6.', 'EmAndamento', 1);
    SET IDENTITY_INSERT dbo.Projeto OFF;

    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId) VALUES (200, 2);

    BEGIN TRY
        INSERT dbo.Financiamento (ProjetoId, Fonte, Valor) VALUES (200, N'Fonte B6', 0.00);
    END TRY
    BEGIN CATCH
        -- Falha esperada de CHECK; o rollback abaixo desfaz projeto e participação.
    END CATCH;

    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Projeto WHERE ProjetoId = 200)
        THROW 53999, N'FALHA: projeto parcialmente criado permaneceu.', 1;
    IF EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto WHERE ProjetoId = 200)
        THROW 53999, N'FALHA: participação parcial permaneceu.', 1;

    INSERT #Resultados VALUES (N'Rollback de operação parcial', NULL, NULL, 'OK', N'Projeto e participação desfeitos após falha de financiamento.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT #Resultados VALUES (N'Rollback de operação parcial', NULL, ERROR_NUMBER(), 'ERRO_POSITIVO', ERROR_MESSAGE());
END CATCH;
GO

SELECT Caso, Esperado, Obtido, Estado, Detalhe
FROM #Resultados
ORDER BY Caso;

IF EXISTS (SELECT 1 FROM #Resultados WHERE Estado <> 'OK')
BEGIN
    THROW 53998, N'Há casos de teste de projetos com falha. Consulte a tabela de resultados.', 1;
END;

PRINT N'Todos os casos de fluxo de projetos foram aprovados.';
PRINT N'Cada caso usou transação independente e rollback; nenhum dado de teste foi confirmado.';

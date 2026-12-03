/*
    Portal GPFA - Parte 2
    Script 03 - carga fictícia de demonstração.

    Pré-requisito: 00-create-database.sql, 01-schema.sql e 02-views.sql aplicados.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_Demo" ^
        -i "03-seed.sql"

    Regras:
      - Só executa em banco da Parte 2, preparado e vazio.
      - Recusa execução se qualquer tabela da aplicação já tiver dados.
      - Não usa DELETE, DROP, TRUNCATE ou substituição de dados.
      - Executa em uma transação; erro desfaz toda a carga.
      - Não roda automaticamente na inicialização da aplicação.
*/

:on error exit

SET NOCOUNT ON;

IF DB_ID(N'$(DbName)') IS NULL
BEGIN
    THROW 52000, N'O banco de destino não existe. Execute 00-create-database.sql, 01-schema.sql e 02-views.sql primeiro.', 1;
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

IF DB_NAME() <> N'GPFA_Portal_Parte2'
   AND DB_NAME() NOT LIKE N'GPFA[_]Portal[_]Parte2[_]%'
BEGIN
    THROW 52000, N'Este seed só pode ser executado em um banco da Parte 2.', 1;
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
    THROW 52000, N'O schema não está completo. Execute 01-schema.sql antes do seed.', 1;
END;

IF EXISTS (SELECT 1 FROM dbo.Membro)
   OR EXISTS (SELECT 1 FROM dbo.Pesquisador)
   OR EXISTS (SELECT 1 FROM dbo.Estudante)
   OR EXISTS (SELECT 1 FROM dbo.Projeto)
   OR EXISTS (SELECT 1 FROM dbo.ParticipacaoProjeto)
   OR EXISTS (SELECT 1 FROM dbo.EstudanteProjeto)
   OR EXISTS (SELECT 1 FROM dbo.Orientacao)
   OR EXISTS (SELECT 1 FROM dbo.Coorientacao)
   OR EXISTS (SELECT 1 FROM dbo.Publicacao)
   OR EXISTS (SELECT 1 FROM dbo.PublicacaoAutor)
   OR EXISTS (SELECT 1 FROM dbo.DestaquePublicacao)
   OR EXISTS (SELECT 1 FROM dbo.Financiamento)
BEGIN
    THROW 52001, N'O banco já contém dados da aplicação. O seed não apaga nem substitui registros; use um banco novo.', 1;
END;

SET IDENTITY_INSERT dbo.Membro OFF;
SET IDENTITY_INSERT dbo.Projeto OFF;

BEGIN TRANSACTION;

BEGIN TRY

    /* ---------------------------------------------------------------------
       1. Sete membros em preparação, com os dados da Parte 1.
       IDs 1..7 preservam os links de perfil da demonstração da Parte 1.
       --------------------------------------------------------------------- */

    SET IDENTITY_INSERT dbo.Membro ON;

    INSERT dbo.Membro
    (
        MembroId, TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
        FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
    )
    VALUES
    (
        1, 'P', N'Ana Beatriz Moura',
        N'Doutorado em Ciência da Computação — Universidade Exemplo (fictícia)',
        N'Perfil fictício criado para demonstração acadêmica. Pesquisadora de sistemas distribuídos inspirados em colônias de formigas.',
        N'Sistemas distribuídos bioinspirados e formação de novos pesquisadores.',
        N'~/Conteudo/Imagens/ana-moura.svg',
        N'https://example.org/lattes/ana-beatriz',
        N'https://example.org/orcid/ana-beatriz',
        N'https://example.org/scholar/ana-beatriz',
        0
    ),
    (
        2, 'P', N'Bruno Tavares Lima',
        N'Doutorado em Sistemas de Informação — Instituto Exemplo (fictício)',
        N'Perfil fictício criado para demonstração acadêmica. Pesquisador de redes de sensores e comunicação química simulada.',
        N'Redes de sensores de baixo consumo e modelos computacionais de comunicação química.',
        N'~/Conteudo/Imagens/bruno-lima.svg',
        N'https://example.org/lattes/bruno-tavares',
        N'https://example.org/orcid/bruno-tavares',
        N'https://example.org/scholar/bruno-tavares',
        0
    ),
    (
        3, 'P', N'Carla Nogueira',
        N'Doutorado em Engenharia de Software — Universidade Exemplo (fictícia)',
        N'Perfil fictício criado para demonstração acadêmica. Pesquisadora de engenharia de software experimental e visualização de dados.',
        N'Engenharia de software experimental e visualização de dados científicos.',
        N'~/Conteudo/Imagens/carla-nogueira.svg',
        N'https://example.org/lattes/carla-nogueira',
        N'https://example.org/orcid/carla-nogueira',
        N'https://example.org/scholar/carla-nogueira',
        0
    ),
    (
        4, 'E', N'Diego Alves',
        N'Graduação em Ciência da Computação (em curso) — Universidade Exemplo (fictícia)',
        N'Perfil fictício criado para demonstração acadêmica. Estudante de graduação com interesse em sistemas distribuídos.',
        N'Sistemas distribuídos e monitoramento de sensores.',
        N'~/Conteudo/Imagens/diego-alves.svg',
        N'https://example.org/lattes/diego-alves',
        N'https://example.org/orcid/diego-alves',
        N'https://example.org/scholar/diego-alves',
        0
    ),
    (
        5, 'E', N'Elisa Prado',
        N'Mestrado em Ciência da Computação (em curso) — Universidade Exemplo (fictícia)',
        N'Perfil fictício criado para demonstração acadêmica. Estudante de pós-graduação com interesse em comunicação química simulada.',
        N'Comunicação química simulada e avaliação experimental de protocolos.',
        N'~/Conteudo/Imagens/elisa-prado.svg',
        N'https://example.org/lattes/elisa-prado',
        N'https://example.org/orcid/elisa-prado',
        N'https://example.org/scholar/elisa-prado',
        0
    ),
    (
        6, 'E', N'Felipe Ramos',
        N'Graduação em Sistemas de Informação (concluída) — Instituto Exemplo (fictício)',
        N'Perfil fictício criado para demonstração acadêmica. Ex-estudante de graduação com vínculo de orientação registrado como passado.',
        N'Análise de trajetórias e visualização de dados urbanos.',
        N'~/Conteudo/Imagens/felipe-ramos.svg',
        N'https://example.org/lattes/felipe-ramos',
        N'https://example.org/orcid/felipe-ramos',
        N'https://example.org/scholar/felipe-ramos',
        0
    ),
    (
        7, 'T', N'Helena Duarte',
        N'Técnica em Laboratório de Sistemas — Instituto Exemplo (fictício)',
        N'Perfil fictício criado para demonstração acadêmica. Técnica responsável pela preparação de experimentos e organização do laboratório.',
        N'Apoio técnico a experimentos de redes e organização de dados de laboratório.',
        N'~/Conteudo/Imagens/helena-duarte.svg',
        N'https://example.org/lattes/helena-duarte',
        N'https://example.org/orcid/helena-duarte',
        N'https://example.org/scholar/helena-duarte',
        0
    );

    SET IDENTITY_INSERT dbo.Membro OFF;

    INSERT dbo.Pesquisador (MembroId, TipoMembro)
    VALUES (1, 'P'), (2, 'P'), (3, 'P');

    INSERT dbo.Estudante (MembroId, TipoMembro, Nivel, Situacao, BolsistaIniciacaoCientifica)
    VALUES
        (4, 'E', 'Graduacao', 'Ativo', 1),
        (5, 'E', 'PosGraduacao', 'Ativo', 0),
        (6, 'E', 'Graduacao', 'Concluido', 0);

    /* ---------------------------------------------------------------------
       2. Cinco publicações de destaque por membro, com autoria.
       A ordem e os textos seguem CriarArtigos da Parte 1.
       --------------------------------------------------------------------- */

    DECLARE @MembrosTemas TABLE
    (
        MembroId INT NOT NULL PRIMARY KEY,
        Identificador NVARCHAR(50) NOT NULL,
        Tema NVARCHAR(200) NOT NULL
    );

    INSERT @MembrosTemas (MembroId, Identificador, Tema)
    VALUES
        (1, N'ana', N'sistemas distribuídos bioinspirados'),
        (2, N'bruno', N'redes de sensores e comunicação química'),
        (3, N'carla', N'engenharia de software experimental'),
        (4, N'diego', N'monitoramento distribuído de sensores'),
        (5, N'elisa', N'comunicação química simulada'),
        (6, N'felipe', N'análise de trajetórias urbanas'),
        (7, N'helena', N'apoio técnico a experimentos de redes');

    DECLARE @MembroId INT;
    DECLARE @Identificador NVARCHAR(50);
    DECLARE @Tema NVARCHAR(200);
    DECLARE @Ordem INT;
    DECLARE @PublicacaoId INT;

    SET @MembroId = 1;

    WHILE @MembroId <= 7
    BEGIN
        SELECT
            @Identificador = Identificador,
            @Tema = Tema
        FROM @MembrosTemas
        WHERE MembroId = @MembroId;

        SET @Ordem = 1;

        WHILE @Ordem <= 5
        BEGIN
            INSERT dbo.Publicacao (Titulo, Veiculo, Ano, LinkAcesso)
            VALUES
            (
                CASE @Ordem
                    WHEN 1 THEN N'Panorama fictício de ' + @Tema
                    WHEN 2 THEN N'Métodos de laboratório para ' + @Tema
                    WHEN 3 THEN N'Modelagem didática de ' + @Tema
                    WHEN 4 THEN N'Estudo de caso simulado sobre ' + @Tema
                    WHEN 5 THEN N'Perspectivas de pesquisa em ' + @Tema
                END,
                CASE @Ordem
                    WHEN 1 THEN N'Caderno de Estudos Fictícios'
                    WHEN 2 THEN N'Revista Exemplo de Computação'
                    WHEN 3 THEN N'Anais do Simpósio Imaginário'
                    WHEN 4 THEN N'Boletim de Laboratório Exemplar'
                    WHEN 5 THEN N'Coleção Didática de Pesquisa'
                END,
                2020 + @Ordem,
                N'https://example.org/artigos/' + @Identificador + N'/' + CONVERT(NVARCHAR(2), @Ordem)
            );

            SET @PublicacaoId = SCOPE_IDENTITY();

            INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId)
            VALUES (@PublicacaoId, @MembroId);

            INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId)
            VALUES (@MembroId, @PublicacaoId);

            SET @Ordem += 1;
        END;

        SET @MembroId += 1;
    END;

    /* 3. Publica primeiro os pesquisadores e a técnica; os estudantes serão
       publicados somente depois de receberem projeto e orientação. */
    UPDATE dbo.Membro
    SET Publicado = 1
    WHERE MembroId IN (1, 2, 3, 7);

    /* ---------------------------------------------------------------------
       4. Três projetos da Parte 1.
       IDs 101..103 preservam as URLs de detalhe da demonstração.
       --------------------------------------------------------------------- */

    SET IDENTITY_INSERT dbo.Projeto ON;

    INSERT dbo.Projeto (ProjetoId, Titulo, Descricao, Situacao, CoordenadorId)
    VALUES
    (
        101,
        N'Colônias Artificiais e Observação Distribuída',
        N'Projeto fictício sobre observação de colônias artificiais com sensores distribuídos e registro de trajetórias.',
        'EmAndamento',
        1
    ),
    (
        102,
        N'Rede de Sensores Inspirada em Formigas',
        N'Projeto fictício sobre protocolos de comunicação de baixo consumo inspirados em interações de colônias de formigas.',
        'EmAndamento',
        2
    ),
    (
        103,
        N'Trilhas Urbanas e Memória Coletiva',
        N'Projeto fictício concluído sobre análise de trajetórias urbanas e visualização de padrões coletivos.',
        'Concluido',
        3
    );

    SET IDENTITY_INSERT dbo.Projeto OFF;

    /* Participações sem duplicar o coordenador. */
    INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId)
    VALUES
        (101, 2),
        (102, 3);

    /* Vínculos estudante/projeto. */
    INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId)
    VALUES
        (4, 101),
        (4, 102),
        (5, 102),
        (6, 103);

    /* Orientações: duas atuais e uma passada. */
    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual)
    VALUES
        (4, 1, 1),
        (6, 1, 0),
        (5, 2, 1);

    /* Coorientações: uma externa, uma interna e outra externa. */
    INSERT dbo.Coorientacao (EstudanteId, PesquisadorId, NomeExterno)
    VALUES
        (4, NULL, N'Dra. Patrícia Nunes — Universidade Exemplo (externa fictícia)'),
        (5, 3, NULL),
        (5, NULL, N'Dr. Otávio Ramos — Instituto Exemplo (externo fictício)');

    /* 6. Estudantes só são publicados depois de projeto e orientação. */
    UPDATE dbo.Membro
    SET Publicado = 1
    WHERE MembroId IN (4, 5, 6);

    /* Financiamentos existentes na carga da Parte 1; o projeto 103 não tem linha. */
    INSERT dbo.Financiamento (ProjetoId, Fonte, Valor)
    VALUES
        (101, N'Fonte fictícia de demonstração', 120000.00),
        (102, N'Fonte fictícia de demonstração', 85000.00);

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH
    BEGIN TRY SET IDENTITY_INSERT dbo.Membro OFF; END TRY BEGIN CATCH END CATCH;
    BEGIN TRY SET IDENTITY_INSERT dbo.Projeto OFF; END TRY BEGIN CATCH END CATCH;

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;

PRINT N'Seed aplicado com sucesso em: $(DbName)';
PRINT N'7 membros, 35 publicações/destaques, 3 projetos, 3 orientações, 3 coorientações e 2 financiamentos.';
PRINT N'Projeto 103 permanece sem financiamento; total por pesquisador não foi calculado.';

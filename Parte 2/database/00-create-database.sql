/*
    Portal GPFA - Parte 2
    Script 00 - criação de banco novo e exclusivo.

    Uso (sqlcmd):
      sqlcmd -S "(localdb)\MSSQLLocalDB" -b -f 65001 ^
        -v DbName="GPFA_Portal_Parte2_B2A" ^
        -i "00-create-database.sql"

    Regras:
      - Não usa DROP, recriação, limpeza ou alteração de banco existente.
      - Se o banco já existir, interrompe antes de criar qualquer objeto.
      - O nome deve seguir o padrão GPFA_Portal_Parte2_<sufixo>.
*/

:on error exit

SET NOCOUNT ON;

IF DB_ID(N'$(DbName)') IS NOT NULL
BEGIN
    THROW 50000, N'O banco informado já existe. Nenhum objeto foi criado ou alterado. Use um nome novo e exclusivo.', 1;
END;

IF (N'$(DbName)' <> N'GPFA_Portal_Parte2'
    AND N'$(DbName)' NOT LIKE N'GPFA[_]Portal[_]Parte2[_]%')
   OR PATINDEX(N'%[^A-Za-z0-9_]%', N'$(DbName)') > 0
BEGIN
    THROW 50000, N'O nome do banco deve ser GPFA_Portal_Parte2 ou seguir o padrão GPFA_Portal_Parte2_<sufixo>, usando apenas letras, números e sublinhado.', 1;
END;

CREATE DATABASE [$(DbName)];
GO

PRINT N'Banco criado: $(DbName)';
PRINT N'Próximo passo: executar 01-schema.sql apontando para o mesmo DbName.';

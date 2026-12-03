using System;
using System.Data.SqlClient;
using System.Globalization;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Leitura de colunas com tratamento explícito de DBNull e de tipos
    /// numéricos usados pelo schema (INT, SMALLINT, BIT e DECIMAL).
    /// </summary>
    internal static class LeitorSql
    {
        public static string Texto(SqlDataReader leitor, string coluna)
        {
            int indice = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(indice) ? null : leitor.GetString(indice);
        }

        public static int Inteiro(SqlDataReader leitor, string coluna)
        {
            return Inteiro(leitor, leitor.GetOrdinal(coluna));
        }

        public static int Inteiro(SqlDataReader leitor, int indice)
        {
            return Convert.ToInt32(leitor.GetValue(indice), CultureInfo.InvariantCulture);
        }

        public static int? InteiroNullavel(SqlDataReader leitor, string coluna)
        {
            int indice = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(indice)
                ? (int?)null
                : Convert.ToInt32(leitor.GetValue(indice), CultureInfo.InvariantCulture);
        }

        public static bool Bit(SqlDataReader leitor, string coluna)
        {
            int indice = leitor.GetOrdinal(coluna);
            return leitor.GetBoolean(indice);
        }

        public static bool BitOuFalso(SqlDataReader leitor, string coluna)
        {
            int indice = leitor.GetOrdinal(coluna);
            return !leitor.IsDBNull(indice) && leitor.GetBoolean(indice);
        }

        public static decimal Decimal(SqlDataReader leitor, string coluna)
        {
            int indice = leitor.GetOrdinal(coluna);
            return leitor.GetDecimal(indice);
        }

        public static decimal? DecimalNullavel(SqlDataReader leitor, string coluna)
        {
            int indice = leitor.GetOrdinal(coluna);
            return leitor.IsDBNull(indice) ? (decimal?)null : leitor.GetDecimal(indice);
        }
    }
}

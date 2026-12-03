using System;
using System.Data;
using System.Data.SqlClient;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Parâmetros com tipo e tamanho explícitos, evitando inferência inadequada
    /// de AddWithValue para textos e valores nulos.
    /// </summary>
    internal static class ParametrosSql
    {
        public static void AdicionarTexto(
            SqlCommand comando,
            string nome,
            SqlDbType tipo,
            int tamanho,
            string valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, tipo, tamanho);
            parametro.Value = string.IsNullOrEmpty(valor) ? (object)DBNull.Value : valor;
        }

        public static void AdicionarInteiro(SqlCommand comando, string nome, int valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.Int);
            parametro.Value = valor;
        }

        public static void AdicionarInteiroNullavel(SqlCommand comando, string nome, int? valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.Int);
            parametro.Value = valor.HasValue ? (object)valor.Value : DBNull.Value;
        }

        public static void AdicionarInteiroCurto(SqlCommand comando, string nome, int valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.SmallInt);
            parametro.Value = valor;
        }

        public static void AdicionarBit(SqlCommand comando, string nome, bool valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.Bit);
            parametro.Value = valor;
        }

        public static void AdicionarDecimal(SqlCommand comando, string nome, decimal valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.Decimal);
            parametro.Precision = 18;
            parametro.Scale = 2;
            parametro.Value = valor;
        }
    }
}

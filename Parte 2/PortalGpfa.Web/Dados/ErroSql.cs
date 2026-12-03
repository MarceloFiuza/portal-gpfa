using System;
using System.Data.SqlClient;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Converte erros conhecidos de integridade em mensagens de negócio.
    /// Erros não previstos continuam sendo falhas de disponibilidade/ambiente.
    /// </summary>
    internal static class ErroSql
    {
        public static Exception Traduzir(SqlException ex)
        {
            if (ex == null)
            {
                return new DadosIndisponiveisException("Não foi possível concluir a operação.");
            }

            switch (ex.Number)
            {
                case 2601:
                case 2627:
                    return new ConflitoDadosException(
                        "Já existe um registro com os mesmos dados. Verifique a duplicidade.",
                        ex);

                case 547:
                    return new ConflitoDadosException(
                        "A operação não pode ser concluída porque existem vínculos ou valores que precisam ser preservados.",
                        ex);

                case 50001:
                    return new ConflitoDadosException(ex.Message, ex);

                case 50002:
                    return new ConflitoDadosException(ex.Message, ex);

                case 50003:
                    return new ConflitoDadosException(ex.Message, ex);

                case 50004:
                    return new ConflitoDadosException(ex.Message, ex);

                default:
                    return new DadosIndisponiveisException(
                        "Não foi possível concluir a operação no banco de dados.",
                        ex);
            }
        }
    }
}

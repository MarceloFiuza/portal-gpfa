using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Ponto único de abertura de conexão e tradução de falhas de banco.
    /// A cadeia de conexão fica no Web.config e usa autenticação integrada,
    /// sem usuário ou senha no código.
    /// </summary>
    internal static class ConexaoPortal
    {
        private const string NomeConexao = "PortalGpfa";

        public static T Executar<T>(Func<SqlConnection, T> operacao)
        {
            if (operacao == null)
            {
                throw new ArgumentNullException(nameof(operacao));
            }

            try
            {
                using (SqlConnection conexao = Abrir())
                {
                    return operacao(conexao);
                }
            }
            catch (DadosIndisponiveisException)
            {
                throw;
            }
            catch (SqlException ex)
            {
                throw new DadosIndisponiveisException(
                    "Não foi possível consultar o banco de dados.",
                    ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new DadosIndisponiveisException(
                    "Os dados do portal não puderam ser lidos.",
                    ex);
            }
            catch (ArgumentException ex)
            {
                throw new DadosIndisponiveisException(
                    "Os dados do portal não puderam ser lidos.",
                    ex);
            }
            catch (FormatException ex)
            {
                throw new DadosIndisponiveisException(
                    "Os dados do portal não puderam ser lidos.",
                    ex);
            }
            catch (OverflowException ex)
            {
                throw new DadosIndisponiveisException(
                    "Os dados do portal não puderam ser lidos.",
                    ex);
            }
        }

        internal static SqlConnection Abrir()
        {
            ConnectionStringSettings configuracao = ConfigurationManager.ConnectionStrings[NomeConexao];
            if (configuracao == null || string.IsNullOrWhiteSpace(configuracao.ConnectionString))
            {
                throw new DadosIndisponiveisException(
                    "A conexão com o banco de dados não está configurada.");
            }

            SqlConnection conexao = null;

            try
            {
                conexao = new SqlConnection(configuracao.ConnectionString);
                conexao.Open();
                return conexao;
            }
            catch (SqlException ex)
            {
                if (conexao != null)
                {
                    conexao.Dispose();
                }

                throw new DadosIndisponiveisException(
                    "Não foi possível conectar ao banco de dados.",
                    ex);
            }
            catch (InvalidOperationException ex)
            {
                if (conexao != null)
                {
                    conexao.Dispose();
                }

                throw new DadosIndisponiveisException(
                    "A configuração da conexão com o banco de dados é inválida.",
                    ex);
            }
            catch (ArgumentException ex)
            {
                if (conexao != null)
                {
                    conexao.Dispose();
                }

                throw new DadosIndisponiveisException(
                    "A configuração da conexão com o banco de dados é inválida.",
                    ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                if (conexao != null)
                {
                    conexao.Dispose();
                }

                throw new DadosIndisponiveisException(
                    "A configuração da conexão com o banco de dados é inválida.",
                    ex);
            }
            catch
            {
                if (conexao != null)
                {
                    conexao.Dispose();
                }

                throw;
            }
        }
    }
}

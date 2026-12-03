using System;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GPFA.IntegrationTests
{
    /// <summary>
    /// Acesso ao banco exclusivo de testes. Os testes de serviço não criam nem
    /// recriam o banco: ele deve ser preparado com os scripts 00, 01, 02 e 03.
    /// </summary>
    [TestClass]
    public sealed class TestBanco
    {
        private const string NomeConexao = "PortalGpfa";

        [AssemblyInitialize]
        public static void Inicializar(TestContext contexto)
        {
            using (SqlConnection conexao = Abrir())
            {
                using (SqlCommand comando = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Membro WHERE MembroId = 1;", conexao))
                {
                    object resultado = comando.ExecuteScalar();
                    Assert.IsTrue(
                        Convert.ToInt32(resultado) > 0,
                        "O banco de testes não contém o seed esperado. Execute 00, 01, 02 e 03 no banco GPFA_Portal_Parte2_Test_B6.");
                }
            }
        }

        public static SqlConnection Abrir()
        {
            ConnectionStringSettings configuracao = ConfigurationManager.ConnectionStrings[NomeConexao];
            if (configuracao == null || string.IsNullOrWhiteSpace(configuracao.ConnectionString))
            {
                throw new InvalidOperationException(
                    "A conexão de testes não está configurada no App.config.");
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(configuracao.ConnectionString);
            if (!builder.InitialCatalog.StartsWith(
                "GPFA_Portal_Parte2_Test",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Os testes só podem usar um banco cujo nome comece com GPFA_Portal_Parte2_Test.");
            }

            SqlConnection conexao = new SqlConnection(configuracao.ConnectionString);
            conexao.Open();
            return conexao;
        }

        public static void LimparProjeto(int projetoId)
        {
            if (projetoId <= 0)
            {
                return;
            }

            using (SqlConnection conexao = Abrir())
            {
                Executar(conexao, "DELETE FROM dbo.Financiamento WHERE ProjetoId = @ProjetoId;", projetoId);
                Executar(conexao, "DELETE FROM dbo.ParticipacaoProjeto WHERE ProjetoId = @ProjetoId;", projetoId);
                Executar(conexao, "DELETE FROM dbo.EstudanteProjeto WHERE ProjetoId = @ProjetoId;", projetoId);
                Executar(conexao, "DELETE FROM dbo.Projeto WHERE ProjetoId = @ProjetoId;", projetoId);
            }
        }

        public static void LimparMembro(int membroId)
        {
            if (membroId <= 0)
            {
                return;
            }

            using (SqlConnection conexao = Abrir())
            using (SqlCommand comando = new SqlCommand(
                "DELETE FROM dbo.Membro WHERE MembroId = @MembroId;",
                conexao))
            {
                comando.Parameters.AddWithValue("@MembroId", membroId);
                comando.ExecuteNonQuery();
            }
        }

        public static int ContarParticipantes(int projetoId)
        {
            return Contar("SELECT COUNT(*) FROM dbo.ParticipacaoProjeto WHERE ProjetoId = @ProjetoId;", projetoId);
        }

        public static int ContarEstudantes(int projetoId)
        {
            return Contar("SELECT COUNT(*) FROM dbo.EstudanteProjeto WHERE ProjetoId = @ProjetoId;", projetoId);
        }

        public static int ContarFinanciamentos(int projetoId)
        {
            return Contar("SELECT COUNT(*) FROM dbo.Financiamento WHERE ProjetoId = @ProjetoId;", projetoId);
        }

        private static int Contar(string sql, int projetoId)
        {
            using (SqlConnection conexao = Abrir())
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@ProjetoId", projetoId);
                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }

        private static void Executar(SqlConnection conexao, string sql, int projetoId)
        {
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@ProjetoId", projetoId);
                comando.ExecuteNonQuery();
            }
        }
    }
}

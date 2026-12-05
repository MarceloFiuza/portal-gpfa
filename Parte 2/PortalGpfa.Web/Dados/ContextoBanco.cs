using System;
using System.Data;
using System.Data.SqlClient;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Uma conexão e uma transação por caso de uso de escrita. Os repositórios
    /// recebem este contexto e nunca confirmam ou desfazem a transação sozinhos.
    /// </summary>
    public sealed class ContextoBanco : IDisposable
    {
        private SqlConnection _conexao;
        private SqlTransaction _transacao;
        private bool _encerrado;

        private ContextoBanco(SqlConnection conexao)
        {
            _conexao = conexao;
        }

        public static ContextoBanco Abrir()
        {
            return new ContextoBanco(ConexaoPortal.Abrir());
        }

        public void IniciarTransacao()
        {
            if (_transacao != null)
            {
                throw new InvalidOperationException("A transação já foi iniciada.");
            }

            using (SqlCommand comando = _conexao.CreateCommand())
            {
                comando.CommandText = "SET XACT_ABORT ON;";
                comando.ExecuteNonQuery();
            }

            _transacao = _conexao.BeginTransaction(IsolationLevel.ReadCommitted);
        }

        public SqlCommand CriarComando(string sql)
        {
            if (_transacao == null)
            {
                throw new InvalidOperationException("A transação ainda não foi iniciada.");
            }

            SqlCommand comando = _conexao.CreateCommand();
            comando.CommandText = sql;
            comando.Transaction = _transacao;
            return comando;
        }

        public void Commit()
        {
            if (_transacao == null)
            {
                throw new InvalidOperationException("Não há transação para confirmar.");
            }

            _transacao.Commit();
            _transacao.Dispose();
            _transacao = null;
            _encerrado = true;
        }

        public void Rollback()
        {
            if (_transacao == null)
            {
                _encerrado = true;
                return;
            }

            try
            {
                _transacao.Rollback();
            }
            catch (InvalidOperationException)
            {
                // A transação pode já ter sido encerrada pelo SQL Server após
                // um erro com XACT_ABORT ON; o Dispose da conexão conclui a limpeza.
            }
            catch (SqlException)
            {
                // A falha de rollback não deve mascarar a exceção original da operação.
            }
            finally
            {
                _transacao.Dispose();
                _transacao = null;
                _encerrado = true;
            }
        }

        public void Dispose()
        {
            if (!_encerrado && _transacao != null)
            {
                try
                {
                    _transacao.Rollback();
                }
                catch (Exception)
                {
                    // Não mascara a exceção original da operação.
                }
                finally
                {
                    _transacao.Dispose();
                    _transacao = null;
                }
            }

            if (_conexao != null)
            {
                _conexao.Dispose();
                _conexao = null;
            }
        }
    }
}

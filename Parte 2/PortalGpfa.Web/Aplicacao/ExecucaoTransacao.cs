using System;
using System.Data.SqlClient;
using PortalGpfa.Web.Dados;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Abre uma conexão, inicia uma transação, executa o caso de uso e garante
    /// commit ou rollback integral. Serviços não repetem esse controle.
    /// </summary>
    internal static class ExecucaoTransacao
    {
        public static T Executar<T>(Func<ContextoBanco, T> operacao)
        {
            if (operacao == null)
            {
                throw new ArgumentNullException(nameof(operacao));
            }

            try
            {
                using (ContextoBanco contexto = ContextoBanco.Abrir())
                {
                    contexto.IniciarTransacao();

                    try
                    {
                        T resultado = operacao(contexto);
                        contexto.Commit();
                        return resultado;
                    }
                    catch (RegraNegocioException)
                    {
                        contexto.Rollback();
                        throw;
                    }
                    catch (SqlException ex)
                    {
                        contexto.Rollback();
                        throw ErroSql.Traduzir(ex);
                    }
                    catch (Exception)
                    {
                        contexto.Rollback();
                        throw;
                    }
                }
            }
            catch (DadosIndisponiveisException ex)
            {
                throw new ConsultaIndisponivelException(MensagensPortal.DadosIndisponiveis, ex);
            }
            catch (SqlException ex)
            {
                throw ErroSql.Traduzir(ex);
            }
        }

        public static void Executar(Action<ContextoBanco> operacao)
        {
            Executar(contexto =>
            {
                operacao(contexto);
                return true;
            });
        }
    }
}

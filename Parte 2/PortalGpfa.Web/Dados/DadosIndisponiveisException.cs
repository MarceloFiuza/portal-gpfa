using System;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Indica falha controlada de acesso ou leitura do banco. A apresentação
    /// traduz esta exceção em uma mensagem amigável, sem detalhes técnicos.
    /// </summary>
    public sealed class DadosIndisponiveisException : Exception
    {
        public DadosIndisponiveisException(string mensagem)
            : base(mensagem)
        {
        }

        public DadosIndisponiveisException(string mensagem, Exception excecaoInterna)
            : base(mensagem, excecaoInterna)
        {
        }
    }
}

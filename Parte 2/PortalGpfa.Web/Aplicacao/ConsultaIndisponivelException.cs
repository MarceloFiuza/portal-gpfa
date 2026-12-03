using System;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Falha de leitura que a apresentação deve tratar com uma mensagem
    /// amigável. Não carrega detalhes técnicos para a página.
    /// </summary>
    public sealed class ConsultaIndisponivelException : Exception
    {
        public ConsultaIndisponivelException(string mensagem, Exception excecaoInterna)
            : base(mensagem, excecaoInterna)
        {
        }
    }
}

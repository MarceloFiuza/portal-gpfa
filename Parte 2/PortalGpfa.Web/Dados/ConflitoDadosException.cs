using System;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Violação de integridade causada por uma operação válida em forma, mas
    /// incompatível com vínculos ou regras do banco. A mensagem é adequada à tela.
    /// </summary>
    public sealed class ConflitoDadosException : Exception
    {
        public ConflitoDadosException(string mensagem)
            : base(mensagem)
        {
        }

        public ConflitoDadosException(string mensagem, Exception excecaoInterna)
            : base(mensagem, excecaoInterna)
        {
        }
    }
}

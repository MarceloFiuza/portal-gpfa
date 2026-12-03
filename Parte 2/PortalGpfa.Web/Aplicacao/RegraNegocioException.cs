using System;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Validação de negócio que deve ser exibida ao usuário sem alterar os
    /// dados já preenchidos no formulário.
    /// </summary>
    public sealed class RegraNegocioException : Exception
    {
        public RegraNegocioException(string mensagem)
            : base(mensagem)
        {
        }
    }
}

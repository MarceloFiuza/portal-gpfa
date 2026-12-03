using System.Collections.Generic;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    public sealed class ResultadoDestaquesRelatorio
    {
        public bool Encontrado { get; set; }
        public bool Inconsistente { get; set; }
        public MembroRelatorio Membro { get; set; }
        public IList<DestaqueRelatorio> Destaques { get; set; }
        public string Mensagem { get; set; }

        public ResultadoDestaquesRelatorio()
        {
            Destaques = new List<DestaqueRelatorio>();
        }
    }
}

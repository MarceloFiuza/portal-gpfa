using System.Collections.Generic;

namespace PortalGpfa.Web.Dominio
{
    public sealed class MembroRelatorio
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public string Nivel { get; set; }
        public string Situacao { get; set; }
        public bool Publicado { get; set; }
        public int QuantidadeDestaques { get; set; }

        public bool Consistente { get { return QuantidadeDestaques == 5; } }
    }

    public sealed class DestaqueRelatorio
    {
        public int PublicacaoId { get; set; }
        public string Titulo { get; set; }
        public string Veiculo { get; set; }
        public int Ano { get; set; }
        public string LinkAcesso { get; set; }
    }

    /// <summary>
    /// Leitura do relatório de verba por pesquisador. A atribuição é feita
    /// exclusivamente pela coordenação atual do projeto; participações não
    /// entram no cálculo.
    /// </summary>
    public sealed class VerbaPesquisadorRelatorio
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool Publicado { get; set; }
        public int QuantidadeProjetosCoordenados { get; set; }
        public int QuantidadeProjetosComFinanciamento { get; set; }
        public decimal? TotalFinanciado { get; set; }
        public IList<ProjetoVerbaRelatorio> Projetos { get; set; }

        public VerbaPesquisadorRelatorio()
        {
            Projetos = new List<ProjetoVerbaRelatorio>();
        }
    }

    public sealed class ProjetoVerbaRelatorio
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Situacao { get; set; }
        public decimal? TotalFinanciado { get; set; }
    }
}

using System.Collections.Generic;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Dados de formulário para criação e edição de membros. A validação de
    /// negócio fica no serviço, não no code-behind.
    /// </summary>
    public sealed class MembroEntrada
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Nome { get; set; }
        public string Formacao { get; set; }
        public string Biografia { get; set; }
        public string PretensoesPesquisa { get; set; }
        public string FotoUrl { get; set; }
        public string LattesUrl { get; set; }
        public string OrcidUrl { get; set; }
        public string ScholarUrl { get; set; }
        public string Nivel { get; set; }
        public string Situacao { get; set; }
        public bool BolsistaIniciacaoCientifica { get; set; }
        public IList<int> ProjetoIds { get; set; }
        public int? OrientadorAtualId { get; set; }
        public int? OrientadorHistoricoId { get; set; }
        public IList<int> CoorientadorIds { get; set; }
        public string CoorientadoresExternos { get; set; }

        public MembroEntrada()
        {
            ProjetoIds = new List<int>();
            CoorientadorIds = new List<int>();
        }
    }

    public sealed class PublicacaoEntrada
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Veiculo { get; set; }
        public int Ano { get; set; }
        public string LinkAcesso { get; set; }
        public IList<int> AutorIds { get; set; }

        public PublicacaoEntrada()
        {
            AutorIds = new List<int>();
        }
    }

    public sealed class DestaquesEntrada
    {
        public int MembroId { get; set; }
        public IList<int> PublicacaoIds { get; set; }
        public bool Publicar { get; set; }

        public DestaquesEntrada()
        {
            PublicacaoIds = new List<int>();
        }
    }

    public sealed class ProjetoEntrada
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Situacao { get; set; }
        public int? CoordenadorId { get; set; }
        public IList<int> ParticipanteIds { get; set; }
        public IList<int> EstudanteIds { get; set; }
        public bool RemoverNovoCoordenadorDaParticipacao { get; set; }
        public bool IncluirCoordenadorAnteriorComoParticipante { get; set; }

        public ProjetoEntrada()
        {
            ParticipanteIds = new List<int>();
            EstudanteIds = new List<int>();
        }
    }

    public sealed class FinanciamentoEntrada
    {
        public int Id { get; set; }
        public int ProjetoId { get; set; }
        public string Fonte { get; set; }
        public string ValorTexto { get; set; }
    }
}

using System.Collections.Generic;

namespace PortalGpfa.Web.Dominio
{
    /// <summary>
    /// Modelo de leitura da manutenção. Diferente de Membro, aceita perfis em
    /// preparação com zero a cinco destaques.
    /// </summary>
    public sealed class MembroManutencao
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
        public bool Publicado { get; set; }
        public string Nivel { get; set; }
        public string Situacao { get; set; }
        public bool BolsistaIniciacaoCientifica { get; set; }
        public int QuantidadeDestaques { get; set; }
        public IList<PublicacaoManutencao> Destaques { get; set; }

        public MembroManutencao()
        {
            Destaques = new List<PublicacaoManutencao>();
        }

        public bool EhPesquisador { get { return Tipo == "P"; } }
        public bool EhEstudante { get { return Tipo == "E"; } }
        public bool EhTecnico { get { return Tipo == "T"; } }
    }

    public sealed class MembroOpcao
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public bool Publicado { get; set; }
    }

    public sealed class PublicacaoManutencao
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Veiculo { get; set; }
        public int Ano { get; set; }
        public string LinkAcesso { get; set; }
        public IList<int> AutorIds { get; set; }
        public IList<string> Autores { get; set; }
        public int QuantidadeDestaques { get; set; }
        public bool DestacadaPeloMembro { get; set; }

        public PublicacaoManutencao()
        {
            AutorIds = new List<int>();
            Autores = new List<string>();
        }
    }

    public sealed class ProjetoOpcao
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Situacao { get; set; }
    }

    public sealed class ProjetoManutencao
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Situacao { get; set; }
        public int CoordenadorId { get; set; }
        public string CoordenadorNome { get; set; }
        public int QuantidadeParticipantes { get; set; }
        public int QuantidadeEstudantes { get; set; }
        public int QuantidadeFinanciamentos { get; set; }
        public decimal? TotalFinanciado { get; set; }
        public IList<int> ParticipanteIds { get; set; }
        public IList<string> Participantes { get; set; }
        public IList<int> EstudanteIds { get; set; }
        public IList<string> Estudantes { get; set; }
        public IList<FinanciamentoManutencao> Financiamentos { get; set; }

        public ProjetoManutencao()
        {
            ParticipanteIds = new List<int>();
            Participantes = new List<string>();
            EstudanteIds = new List<int>();
            Estudantes = new List<string>();
            Financiamentos = new List<FinanciamentoManutencao>();
        }
    }

    public sealed class FinanciamentoManutencao
    {
        public int Id { get; set; }
        public int ProjetoId { get; set; }
        public string Fonte { get; set; }
        public decimal Valor { get; set; }
    }

    public sealed class OrientacaoManutencao
    {
        public int OrientadorId { get; set; }
        public string Nome { get; set; }
        public bool Atual { get; set; }
    }

    public sealed class CoorientadorManutencao
    {
        public int? PesquisadorId { get; set; }
        public string NomeExterno { get; set; }
        public string Nome { get; set; }
        public bool Externo { get { return !PesquisadorId.HasValue; } }
    }

    public sealed class ReferenciasProjeto
    {
        public int Participantes { get; set; }
        public int Estudantes { get; set; }
        public int Financiamentos { get; set; }

        public bool PossuiReferencias
        {
            get { return Participantes > 0 || Estudantes > 0 || Financiamentos > 0; }
        }
    }

    public sealed class ReferenciasMembro
    {
        public int ProjetosCoordenados { get; set; }
        public int ParticipacoesEmProjetos { get; set; }
        public int Orientacoes { get; set; }
        public int CoorientacoesInternas { get; set; }
        public int Autorias { get; set; }
        public int Destaques { get; set; }

        public bool PossuiReferencias
        {
            get
            {
                return ProjetosCoordenados > 0
                    || ParticipacoesEmProjetos > 0
                    || Orientacoes > 0
                    || CoorientacoesInternas > 0
                    || Autorias > 0
                    || Destaques > 0;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Serviço de leitura das páginas públicas. Aplica as consultas do banco,
    /// mantém o cache de membros publicados por requisição e traduz falhas de
    /// dados em uma exceção própria da aplicação.
    /// </summary>
    public sealed class ConsultasPortal
    {
        private readonly MembroRepositorio _membroRepositorio;
        private readonly ProjetoRepositorio _projetoRepositorio;
        private readonly VinculoRepositorio _vinculoRepositorio;
        private IReadOnlyDictionary<int, Membro> _membrosPublicados;

        public ConsultasPortal()
        {
            _membroRepositorio = new MembroRepositorio();
            _projetoRepositorio = new ProjetoRepositorio();
            _vinculoRepositorio = new VinculoRepositorio();
        }

        public IReadOnlyList<Membro> ListarMembros()
        {
            return Executar(() => MembrosPublicados()
                .Values
                .OrderBy(m => m.Id)
                .ToList()
                .AsReadOnly());
        }

        public IReadOnlyList<Projeto> ListarProjetos()
        {
            return Executar(() => _projetoRepositorio.ListarPublicados(MembrosPublicados()));
        }

        public Membro BuscarMembro(int id)
        {
            return Executar(() =>
            {
                Membro membro;
                return MembrosPublicados().TryGetValue(id, out membro) ? membro : null;
            });
        }

        public Projeto BuscarProjeto(int id)
        {
            return Executar(() => _projetoRepositorio.ObterPublicado(id, MembrosPublicados()));
        }

        public IReadOnlyList<Projeto> ProjetosDoEstudante(Estudante estudante)
        {
            Guarda.NaoNulo(estudante, nameof(estudante));
            return Executar(() => _projetoRepositorio.ListarDoEstudante(
                estudante.Id,
                MembrosPublicados()));
        }

        public IReadOnlyList<Projeto> ProjetosDoPesquisador(Pesquisador pesquisador)
        {
            Guarda.NaoNulo(pesquisador, nameof(pesquisador));
            return Executar(() => _projetoRepositorio.ListarDoPesquisador(
                pesquisador.Id,
                MembrosPublicados()));
        }

        public IReadOnlyList<Pesquisador> PesquisadoresDoProjeto(Projeto projeto)
        {
            Guarda.NaoNulo(projeto, nameof(projeto));
            return Executar(() => _vinculoRepositorio.ListarPesquisadoresDoProjeto(
                projeto.Id,
                MembrosPublicados()));
        }

        public IReadOnlyList<Estudante> EstudantesDoProjeto(Projeto projeto)
        {
            Guarda.NaoNulo(projeto, nameof(projeto));
            return Executar(() => _vinculoRepositorio.ListarEstudantesDoProjeto(
                projeto.Id,
                MembrosPublicados()));
        }

        public IReadOnlyList<FinanciamentoManutencao> FinanciamentosDoProjeto(Projeto projeto)
        {
            Guarda.NaoNulo(projeto, nameof(projeto));
            return Executar(() => _projetoRepositorio.ListarFinanciamentosPublicos(projeto.Id));
        }

        public IReadOnlyList<Estudante> OrientandosAtuais(Pesquisador pesquisador)
        {
            Guarda.NaoNulo(pesquisador, nameof(pesquisador));
            return Executar(() => _vinculoRepositorio.ListarOrientandos(
                pesquisador.Id,
                true,
                MembrosPublicados()));
        }

        public IReadOnlyList<Estudante> OrientandosPassados(Pesquisador pesquisador)
        {
            Guarda.NaoNulo(pesquisador, nameof(pesquisador));
            return Executar(() => _vinculoRepositorio.ListarOrientandos(
                pesquisador.Id,
                false,
                MembrosPublicados()));
        }

        public IReadOnlyList<VinculoOrientacao> OrientacoesDoEstudante(Estudante estudante)
        {
            Guarda.NaoNulo(estudante, nameof(estudante));
            return Executar(() => _vinculoRepositorio.ListarOrientacoesDoEstudante(
                estudante.Id,
                MembrosPublicados()));
        }

        public Pesquisador OrientadorAtual(Estudante estudante)
        {
            Guarda.NaoNulo(estudante, nameof(estudante));
            return Executar(() => _vinculoRepositorio.ObterOrientadorAtual(
                estudante.Id,
                MembrosPublicados()));
        }

        public IReadOnlyList<Coorientador> CoorientadoresDoEstudante(Estudante estudante)
        {
            Guarda.NaoNulo(estudante, nameof(estudante));
            return Executar(() => _vinculoRepositorio.ListarCoorientadoresDoEstudante(
                estudante.Id,
                MembrosPublicados()));
        }

        public decimal? TotalFinanciadoGeral()
        {
            return Executar(() => _projetoRepositorio.TotalFinanciadoGeral());
        }

        private IReadOnlyDictionary<int, Membro> MembrosPublicados()
        {
            if (_membrosPublicados == null)
            {
                _membrosPublicados = _membroRepositorio
                    .ListarPublicados()
                    .ToDictionary(m => m.Id);
            }

            return _membrosPublicados;
        }

        private static T Executar<T>(Func<T> consulta)
        {
            try
            {
                return consulta();
            }
            catch (DadosIndisponiveisException ex)
            {
                throw new ConsultaIndisponivelException(MensagensPortal.DadosIndisponiveis, ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new ConsultaIndisponivelException(MensagensPortal.DadosIndisponiveis, ex);
            }
            catch (ArgumentException ex)
            {
                throw new ConsultaIndisponivelException(MensagensPortal.DadosIndisponiveis, ex);
            }
        }
    }
}

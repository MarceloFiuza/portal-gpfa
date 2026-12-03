using System;
using System.Collections.Generic;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Leitura da área de manutenção. Diferente das consultas públicas, inclui
    /// membros em preparação e publicações sem filtro de visibilidade.
    /// </summary>
    public sealed class ManutencaoConsultas
    {
        private readonly MembroRepositorio _membroRepositorio;
        private readonly ProjetoRepositorio _projetoRepositorio;
        private readonly VinculoRepositorio _vinculoRepositorio;
        private readonly PublicacaoRepositorio _publicacaoRepositorio;

        public ManutencaoConsultas()
        {
            _membroRepositorio = new MembroRepositorio();
            _projetoRepositorio = new ProjetoRepositorio();
            _vinculoRepositorio = new VinculoRepositorio();
            _publicacaoRepositorio = new PublicacaoRepositorio();
        }

        public IReadOnlyList<MembroManutencao> ListarMembros()
        {
            return Executar(() => _membroRepositorio.ListarParaManutencao());
        }

        public MembroManutencao ObterMembro(int id)
        {
            return Executar(() => _membroRepositorio.ObterParaManutencao(id));
        }

        public IReadOnlyList<MembroOpcao> ListarOpcoesMembros()
        {
            return Executar(() => _membroRepositorio.ListarOpcoes());
        }

        public IReadOnlyList<MembroOpcao> ListarPesquisadoresPublicados()
        {
            return Executar(() => _membroRepositorio.ListarPesquisadoresPublicados());
        }

        public IReadOnlyList<MembroOpcao> ListarEstudantes()
        {
            return Executar(() => _membroRepositorio.ListarEstudantes());
        }

        public IReadOnlyList<ProjetoOpcao> ListarProjetos()
        {
            return Executar(() => _projetoRepositorio.ListarOpcoes());
        }

        public IReadOnlyList<ProjetoManutencao> ListarProjetosParaManutencao()
        {
            return Executar(() => _projetoRepositorio.ListarParaManutencao());
        }

        public ProjetoManutencao ObterProjeto(int id)
        {
            return Executar(() => _projetoRepositorio.ObterParaManutencao(id));
        }

        public IReadOnlyList<FinanciamentoManutencao> ListarFinanciamentos(int projetoId)
        {
            return Executar(() => _projetoRepositorio.ListarFinanciamentos(projetoId));
        }

        public IReadOnlyList<int> ListarProjetosDoEstudante(int estudanteId)
        {
            return Executar(() => _vinculoRepositorio.ListarIdsProjetosEstudante(estudanteId));
        }

        public IReadOnlyList<OrientacaoManutencao> ListarOrientacoes(int estudanteId)
        {
            return Executar(() => _vinculoRepositorio.ListarOrientacoesManutencao(estudanteId));
        }

        public IReadOnlyList<CoorientadorManutencao> ListarCoorientadores(int estudanteId)
        {
            return Executar(() => _vinculoRepositorio.ListarCoorientadoresManutencao(estudanteId));
        }

        public IReadOnlyList<PublicacaoManutencao> ListarPublicacoes()
        {
            return Executar(() => _publicacaoRepositorio.ListarParaManutencao());
        }

        public PublicacaoManutencao ObterPublicacao(int id)
        {
            return Executar(() => _publicacaoRepositorio.ObterParaManutencao(id));
        }

        public IReadOnlyList<PublicacaoManutencao> ListarPublicacoesDoMembro(int membroId)
        {
            return Executar(() => _publicacaoRepositorio.ListarDoMembro(membroId));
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

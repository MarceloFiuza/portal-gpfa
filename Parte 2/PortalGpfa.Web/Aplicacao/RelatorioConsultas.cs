using System;
using System.Collections.Generic;
using System.Linq;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Relatórios de financiamento por projeto e por pesquisador e de destaques.
    /// A verba por pesquisador usa a coordenação atual como critério de grupo.
    /// </summary>
    public sealed class RelatorioConsultas
    {
        private readonly ProjetoRepositorio _projetoRepositorio;
        private readonly MembroRepositorio _membroRepositorio;
        private readonly PublicacaoRepositorio _publicacaoRepositorio;

        public RelatorioConsultas()
        {
            _projetoRepositorio = new ProjetoRepositorio();
            _membroRepositorio = new MembroRepositorio();
            _publicacaoRepositorio = new PublicacaoRepositorio();
        }

        public IReadOnlyList<ProjetoManutencao> ListarProjetos(string situacao)
        {
            return Executar(() =>
            {
                IReadOnlyList<ProjetoManutencao> projetos = _projetoRepositorio.ListarParaManutencao();

                if (string.IsNullOrWhiteSpace(situacao))
                {
                    return projetos;
                }

                ValidarSituacao(situacao);
                return projetos
                    .Where(p => string.Equals(p.Situacao, situacao, StringComparison.Ordinal))
                    .ToList()
                    .AsReadOnly();
            });
        }

        public IReadOnlyList<VerbaPesquisadorRelatorio> ListarVerbaPesquisadores(string situacao)
        {
            if (!string.IsNullOrWhiteSpace(situacao))
            {
                ValidarSituacao(situacao);
            }

            IReadOnlyList<VerbaPesquisadorRelatorio> pesquisadores =
                Executar(() => _projetoRepositorio.ListarVerbaPorPesquisador(situacao));

            IReadOnlyList<ProjetoManutencao> projetos = ListarProjetos(situacao);
            Dictionary<int, VerbaPesquisadorRelatorio> porPesquisador =
                pesquisadores.ToDictionary(p => p.Id);

            foreach (ProjetoManutencao projeto in projetos)
            {
                VerbaPesquisadorRelatorio pesquisador;
                if (porPesquisador.TryGetValue(projeto.CoordenadorId, out pesquisador))
                {
                    pesquisador.Projetos.Add(new ProjetoVerbaRelatorio
                    {
                        Id = projeto.Id,
                        Titulo = projeto.Titulo,
                        Situacao = projeto.Situacao,
                        TotalFinanciado = projeto.TotalFinanciado
                    });
                }
            }

            return pesquisadores;
        }

        public decimal? TotalVerbaPesquisadores(string situacao)
        {
            return TotalPorSituacao(situacao);
        }

        public decimal? TotalGeral()
        {
            return Executar(() => _projetoRepositorio.TotalFinanciadoGeralRelatorio());
        }

        public decimal? TotalPorSituacao(string situacao)
        {
            return Executar(() =>
            {
                if (string.IsNullOrWhiteSpace(situacao))
                {
                    return _projetoRepositorio.TotalFinanciadoGeralRelatorio();
                }

                ValidarSituacao(situacao);
                return _projetoRepositorio.TotalFinanciadoPorSituacao(situacao);
            });
        }

        public IReadOnlyList<MembroRelatorio> ListarMembrosPublicados()
        {
            return Executar(() => _membroRepositorio.ListarPublicadosParaRelatorio());
        }

        public ResultadoDestaquesRelatorio ObterDestaques(int membroId)
        {
            if (membroId <= 0)
            {
                return new ResultadoDestaquesRelatorio
                {
                    Encontrado = false,
                    Mensagem = "Identificador de membro inválido."
                };
            }

            return Executar(() =>
            {
                MembroRelatorio membro = _membroRepositorio.ObterPublicadoParaRelatorio(membroId);
                if (membro == null)
                {
                    return new ResultadoDestaquesRelatorio
                    {
                        Encontrado = false,
                        Mensagem = "Membro não encontrado ou não publicado."
                    };
                }

                IReadOnlyList<DestaqueRelatorio> destaques =
                    _publicacaoRepositorio.ListarDestaquesPublicados(membroId);

                if (membro.QuantidadeDestaques != 5 || destaques.Count != 5)
                {
                    return new ResultadoDestaquesRelatorio
                    {
                        Encontrado = true,
                        Inconsistente = true,
                        Membro = membro,
                        Destaques = new List<DestaqueRelatorio>(destaques),
                        Mensagem = "Perfil publicado inconsistente: foram encontrados " +
                            destaques.Count + " destaques em vez de cinco. " +
                            "Corrija o cadastro na manutenção; nenhum dado foi completado automaticamente."
                    };
                }

                return new ResultadoDestaquesRelatorio
                {
                    Encontrado = true,
                    Inconsistente = false,
                    Membro = membro,
                    Destaques = new List<DestaqueRelatorio>(destaques)
                };
            });
        }

        private static void ValidarSituacao(string situacao)
        {
            if (situacao != "EmAndamento" && situacao != "Concluido")
            {
                throw new RegraNegocioException("Selecione uma situação de projeto válida.");
            }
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

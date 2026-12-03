using System;
using System.Collections.Generic;
using System.Globalization;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Casos de uso de projeto, coordenação, participação, estudantes e
    /// financiamentos. Operações multitabela usam uma única transação.
    /// </summary>
    public sealed class ProjetoServico
    {
        private const decimal ValorMaximoFinanciamento = 9999999999999999.99m;
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        private readonly ProjetoRepositorio _projetoRepositorio;
        private readonly MembroRepositorio _membroRepositorio;
        private readonly VinculoRepositorio _vinculoRepositorio;

        public ProjetoServico()
        {
            _projetoRepositorio = new ProjetoRepositorio();
            _membroRepositorio = new MembroRepositorio();
            _vinculoRepositorio = new VinculoRepositorio();
        }

        public int Criar(ProjetoEntrada entrada)
        {
            if (entrada == null)
            {
                throw new ArgumentNullException(nameof(entrada));
            }

            return ExecucaoTransacao.Executar(contexto =>
            {
                Normalizar(entrada);
                int coordenadorId = entrada.CoordenadorId.Value;
                ValidarPesquisador(contexto, coordenadorId, "O coordenador");

                HashSet<int> participantes = NormalizarParticipantes(entrada.ParticipanteIds);
                if (participantes.Contains(coordenadorId))
                {
                    throw new RegraNegocioException(
                        "O coordenador não pode ser registrado como participante do mesmo projeto.");
                }

                ValidarParticipantes(contexto, participantes);
                HashSet<int> estudantes = NormalizarEstudantes(entrada.EstudanteIds);
                ValidarEstudantes(contexto, estudantes);

                ProjetoManutencao projeto = Mapear(entrada, coordenadorId);
                int projetoId = _projetoRepositorio.Inserir(contexto, projeto);
                _projetoRepositorio.SincronizarParticipantes(contexto, projetoId, new List<int>(participantes));
                SincronizarEstudantes(contexto, projetoId, estudantes);
                return projetoId;
            });
        }

        public void Atualizar(ProjetoEntrada entrada)
        {
            if (entrada == null || entrada.Id <= 0)
            {
                throw new RegraNegocioException("Selecione um projeto válido para editar.");
            }

            ExecucaoTransacao.Executar(contexto =>
            {
                Normalizar(entrada);
                int projetoId = entrada.Id;
                int coordenadorAnterior = _projetoRepositorio.ObterCoordenadorId(contexto, projetoId);
                if (coordenadorAnterior == 0)
                {
                    throw new RegraNegocioException("O projeto informado não existe.");
                }

                int novoCoordenador = entrada.CoordenadorId.Value;
                ValidarPesquisador(contexto, novoCoordenador, "O coordenador");

                HashSet<int> participantes = NormalizarParticipantes(entrada.ParticipanteIds);
                HashSet<int> participantesAtuais = new HashSet<int>(
                    _projetoRepositorio.ListarParticipantes(contexto, projetoId));

                bool trocouCoordenador = coordenadorAnterior != novoCoordenador;
                bool removerNovoDaParticipacao = false;
                bool incluirCoordenadorAnterior = false;
                bool novoCoordenadorJaParticipa = participantesAtuais.Contains(novoCoordenador);

                if (trocouCoordenador && novoCoordenadorJaParticipa)
                {
                    if (!entrada.RemoverNovoCoordenadorDaParticipacao)
                    {
                        throw new RegraNegocioException(
                            "O novo coordenador já é participante. Marque a opção para removê-lo da participação antes da troca.");
                    }

                    participantes.Remove(novoCoordenador);
                    removerNovoDaParticipacao = true;
                }
                else if (participantes.Contains(novoCoordenador))
                {
                    throw new RegraNegocioException(
                        "O coordenador não pode ser registrado como participante do mesmo projeto.");
                }

                if (trocouCoordenador && participantes.Contains(coordenadorAnterior))
                {
                    if (!entrada.IncluirCoordenadorAnteriorComoParticipante)
                    {
                        throw new RegraNegocioException(
                            "O coordenador anterior está marcado como participante. " +
                            "Confirme explicitamente a inclusão do coordenador anterior como participante.");
                    }

                    participantes.Remove(coordenadorAnterior);
                    incluirCoordenadorAnterior = true;
                }
                else if (trocouCoordenador && entrada.IncluirCoordenadorAnteriorComoParticipante)
                {
                    incluirCoordenadorAnterior = true;
                }

                ValidarParticipantes(contexto, participantes);
                if (incluirCoordenadorAnterior)
                {
                    ValidarPesquisador(contexto, coordenadorAnterior, "O coordenador anterior");
                }

                HashSet<int> estudantes = NormalizarEstudantes(entrada.EstudanteIds);
                ValidarEstudantes(contexto, estudantes);

                if (removerNovoDaParticipacao)
                {
                    _projetoRepositorio.ExcluirParticipante(contexto, projetoId, novoCoordenador);
                }

                if (_projetoRepositorio.AtualizarDados(contexto, Mapear(entrada, novoCoordenador)) == 0)
                {
                    throw new RegraNegocioException(
                        "O projeto foi removido durante a operação. Atualize a página e tente novamente.");
                }

                if (trocouCoordenador &&
                    _projetoRepositorio.AtualizarCoordenador(contexto, projetoId, novoCoordenador) == 0)
                {
                    throw new RegraNegocioException(
                        "O projeto foi removido durante a operação. Atualize a página e tente novamente.");
                }

                _projetoRepositorio.SincronizarParticipantes(contexto, projetoId, new List<int>(participantes));

                if (incluirCoordenadorAnterior)
                {
                    _projetoRepositorio.InserirParticipante(contexto, projetoId, coordenadorAnterior);
                }

                SincronizarEstudantes(contexto, projetoId, estudantes);
                return true;
            });
        }

        public void Excluir(int projetoId)
        {
            if (projetoId <= 0)
            {
                throw new RegraNegocioException("Selecione um projeto válido para excluir.");
            }

            ExecucaoTransacao.Executar(contexto =>
            {
                int coordenadorId = _projetoRepositorio.ObterCoordenadorId(contexto, projetoId);
                if (coordenadorId == 0)
                {
                    throw new RegraNegocioException("O projeto informado não existe.");
                }

                ReferenciasProjeto referencias = _projetoRepositorio.ObterReferenciasProjeto(contexto, projetoId);
                if (referencias.PossuiReferencias)
                {
                    throw new RegraNegocioException(
                        "Este projeto possui vínculos que impedem a exclusão: " +
                        DescreverReferenciasProjeto(referencias) + ".");
                }

                if (_projetoRepositorio.Excluir(contexto, projetoId) == 0)
                {
                    throw new RegraNegocioException(
                        "O projeto já foi removido. Atualize a página e tente novamente.");
                }

                return true;
            });
        }

        public int SalvarFinanciamento(FinanciamentoEntrada entrada)
        {
            if (entrada == null || entrada.ProjetoId <= 0)
            {
                throw new RegraNegocioException("Selecione um projeto válido.");
            }

            string fonte = TextoObrigatorio(entrada.Fonte, "Fonte financiadora", 120);
            decimal valor = ValorMonetario(entrada.ValorTexto);

            return ExecucaoTransacao.Executar(contexto =>
            {
                if (_projetoRepositorio.ObterCoordenadorId(contexto, entrada.ProjetoId) == 0)
                {
                    throw new RegraNegocioException("O projeto informado não existe.");
                }

                if (entrada.Id > 0 &&
                    !_projetoRepositorio.ExisteFinanciamento(contexto, entrada.ProjetoId, entrada.Id))
                {
                    throw new RegraNegocioException(
                        "O financiamento não pertence ao projeto informado ou foi removido.");
                }

                FinanciamentoManutencao financiamento = new FinanciamentoManutencao
                {
                    Id = entrada.Id,
                    ProjetoId = entrada.ProjetoId,
                    Fonte = fonte,
                    Valor = valor
                };

                if (entrada.Id > 0)
                {
                    if (_projetoRepositorio.AtualizarFinanciamento(contexto, financiamento) == 0)
                    {
                        throw new RegraNegocioException(
                            "O financiamento foi removido durante a operação. Atualize a página e tente novamente.");
                    }

                    return entrada.Id;
                }

                return _projetoRepositorio.InserirFinanciamento(contexto, financiamento);
            });
        }

        public void ExcluirFinanciamento(int projetoId, int financiamentoId)
        {
            if (projetoId <= 0 || financiamentoId <= 0)
            {
                throw new RegraNegocioException("Selecione um financiamento válido para excluir.");
            }

            ExecucaoTransacao.Executar(contexto =>
            {
                if (!_projetoRepositorio.ExisteFinanciamento(contexto, projetoId, financiamentoId))
                {
                    throw new RegraNegocioException(
                        "O financiamento não pertence ao projeto informado ou já foi removido.");
                }

                if (_projetoRepositorio.ExcluirFinanciamento(contexto, projetoId, financiamentoId) == 0)
                {
                    throw new RegraNegocioException(
                        "O financiamento já foi removido. Atualize a página e tente novamente.");
                }

                return true;
            });
        }

        private void SincronizarEstudantes(
            ContextoBanco contexto,
            int projetoId,
            HashSet<int> estudantesDesejados)
        {
            HashSet<int> atuais = new HashSet<int>(
                _vinculoRepositorio.ListarIdsEstudantesProjeto(contexto, projetoId));

            foreach (int estudanteId in atuais)
            {
                if (!estudantesDesejados.Contains(estudanteId) &&
                    _vinculoRepositorio.ContarProjetosEstudante(contexto, estudanteId) <= 1)
                {
                    string nome = _membroRepositorio.ObterNome(contexto, estudanteId);
                    throw new RegraNegocioException(
                        "O estudante " + (nome ?? "") +
                        " ficaria sem projeto. Adicione outro projeto a ele antes de remover este vínculo.");
                }
            }

            foreach (int estudanteId in estudantesDesejados)
            {
                if (!atuais.Contains(estudanteId))
                {
                    _vinculoRepositorio.InserirVinculoEstudanteProjeto(contexto, estudanteId, projetoId);
                }
            }

            foreach (int estudanteId in atuais)
            {
                if (!estudantesDesejados.Contains(estudanteId))
                {
                    _vinculoRepositorio.ExcluirVinculoEstudanteProjeto(contexto, estudanteId, projetoId);
                }
            }
        }

        private void ValidarParticipantes(ContextoBanco contexto, HashSet<int> participantes)
        {
            foreach (int pesquisadorId in participantes)
            {
                ValidarPesquisador(contexto, pesquisadorId, "Um participante");
            }
        }

        private void ValidarPesquisador(ContextoBanco contexto, int membroId, string descricao)
        {
            if (membroId <= 0 ||
                !_membroRepositorio.PesquisadorPublicado(contexto, membroId))
            {
                throw new RegraNegocioException(
                    descricao + " precisa ser um pesquisador publicado.");
            }
        }

        private void ValidarEstudantes(ContextoBanco contexto, HashSet<int> estudantes)
        {
            foreach (int estudanteId in estudantes)
            {
                if (_membroRepositorio.ObterTipo(contexto, estudanteId) != "E")
                {
                    throw new RegraNegocioException(
                        "Um dos estudantes selecionados não existe ou não é estudante.");
                }
            }
        }

        private static void Normalizar(ProjetoEntrada entrada)
        {
            entrada.Titulo = TextoObrigatorio(entrada.Titulo, "Título", 200);
            entrada.Descricao = TextoObrigatorio(entrada.Descricao, "Descrição", 1000);

            string situacao = (entrada.Situacao ?? string.Empty).Trim();
            if (situacao != "EmAndamento" && situacao != "Concluido")
            {
                throw new RegraNegocioException("Selecione uma situação de projeto válida.");
            }

            entrada.Situacao = situacao;

            if (!entrada.CoordenadorId.HasValue || entrada.CoordenadorId.Value <= 0)
            {
                throw new RegraNegocioException("Selecione o coordenador do projeto.");
            }

            entrada.ParticipanteIds = IdsDistintos(entrada.ParticipanteIds, "participantes");
            entrada.EstudanteIds = IdsDistintos(entrada.EstudanteIds, "estudantes");
        }

        private static HashSet<int> NormalizarParticipantes(IList<int> ids)
        {
            return new HashSet<int>(IdsDistintos(ids, "participantes"));
        }

        private static HashSet<int> NormalizarEstudantes(IList<int> ids)
        {
            return new HashSet<int>(IdsDistintos(ids, "estudantes"));
        }

        private static IList<int> IdsDistintos(IList<int> ids, string campo)
        {
            List<int> lista = new List<int>();
            HashSet<int> vistos = new HashSet<int>();

            if (ids != null)
            {
                foreach (int id in ids)
                {
                    if (id <= 0)
                    {
                        throw new RegraNegocioException("Há um identificador inválido em " + campo + ".");
                    }

                    if (!vistos.Add(id))
                    {
                        throw new RegraNegocioException("Há um item repetido em " + campo + ".");
                    }

                    lista.Add(id);
                }
            }

            return lista;
        }

        private static ProjetoManutencao Mapear(ProjetoEntrada entrada, int coordenadorId)
        {
            return new ProjetoManutencao
            {
                Id = entrada.Id,
                Titulo = entrada.Titulo,
                Descricao = entrada.Descricao,
                Situacao = entrada.Situacao,
                CoordenadorId = coordenadorId
            };
        }

        private static string TextoObrigatorio(string valor, string campo, int tamanhoMaximo)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new RegraNegocioException(campo + " é obrigatório.");
            }

            string texto = valor.Trim();
            if (texto.Length > tamanhoMaximo)
            {
                throw new RegraNegocioException(
                    campo + " deve ter no máximo " + tamanhoMaximo + " caracteres.");
            }

            return texto;
        }

        private static decimal ValorMonetario(string valorTexto)
        {
            if (string.IsNullOrWhiteSpace(valorTexto))
            {
                throw new RegraNegocioException("Informe o valor do financiamento.");
            }

            decimal valor;
            if (!decimal.TryParse(
                valorTexto.Trim(),
                NumberStyles.Currency,
                CulturaPtBr,
                out valor))
            {
                throw new RegraNegocioException(
                    "Informe o valor em reais no formato pt-BR, por exemplo 1.234,56.");
            }

            if (valor <= 0m)
            {
                throw new RegraNegocioException("O financiamento deve ter valor positivo.");
            }

            if (valor > ValorMaximoFinanciamento)
            {
                throw new RegraNegocioException(
                    "O valor do financiamento excede o limite permitido pelo banco.");
            }

            if (decimal.Round(valor, 2, MidpointRounding.AwayFromZero) != valor)
            {
                throw new RegraNegocioException(
                    "O valor do financiamento deve ter no máximo duas casas decimais.");
            }

            return valor;
        }

        private static string DescreverReferenciasProjeto(ReferenciasProjeto referencias)
        {
            List<string> itens = new List<string>();

            if (referencias.Participantes > 0)
            {
                itens.Add("participantes pesquisadores");
            }

            if (referencias.Estudantes > 0)
            {
                itens.Add("estudantes vinculados");
            }

            if (referencias.Financiamentos > 0)
            {
                itens.Add("financiamentos");
            }

            return string.Join(", ", itens.ToArray());
        }
    }
}

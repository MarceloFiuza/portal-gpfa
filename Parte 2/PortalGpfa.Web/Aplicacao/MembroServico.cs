using System;
using System.Collections.Generic;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Casos de uso de manutenção de membros, vínculos acadêmicos e destaques.
    /// Toda operação multitabela usa uma única conexão/transação.
    /// </summary>
    public sealed class MembroServico
    {
        private readonly MembroRepositorio _membroRepositorio;
        private readonly ProjetoRepositorio _projetoRepositorio;
        private readonly VinculoRepositorio _vinculoRepositorio;
        private readonly PublicacaoRepositorio _publicacaoRepositorio;

        public MembroServico()
        {
            _membroRepositorio = new MembroRepositorio();
            _projetoRepositorio = new ProjetoRepositorio();
            _vinculoRepositorio = new VinculoRepositorio();
            _publicacaoRepositorio = new PublicacaoRepositorio();
        }

        public int Criar(MembroEntrada entrada)
        {
            if (entrada == null)
            {
                throw new ArgumentNullException(nameof(entrada));
            }

            string tipo = TipoValido(entrada.Tipo);

            return ExecucaoTransacao.Executar(contexto =>
            {
                NormalizarComum(entrada, tipo);
                if (tipo == "E")
                {
                    NormalizarEstudante(entrada, true);
                    ValidarProjetos(contexto, entrada.ProjetoIds);
                    ValidarOrientador(contexto, entrada.OrientadorAtualId, "O orientador principal atual");
                    ValidarOrientador(contexto, entrada.OrientadorHistoricoId, "O orientador do histórico");
                    ValidarCoorientadores(contexto, entrada.CoorientadorIds);
                }

                MembroManutencao membro = Mapear(entrada, tipo, false);
                int membroId = _membroRepositorio.Inserir(contexto, membro);

                if (tipo == "P")
                {
                    _membroRepositorio.InserirPesquisador(contexto, membroId);
                }
                else if (tipo == "E")
                {
                    _membroRepositorio.InserirEstudante(
                        contexto,
                        membroId,
                        entrada.Nivel,
                        entrada.Situacao,
                        entrada.BolsistaIniciacaoCientifica);

                    _vinculoRepositorio.SincronizarProjetosEstudante(
                        contexto,
                        membroId,
                        entrada.ProjetoIds);

                    if (entrada.Situacao == "Ativo")
                    {
                        _vinculoRepositorio.DefinirOrientacaoAtual(
                            contexto,
                            membroId,
                            entrada.OrientadorAtualId.Value);
                    }
                    else
                    {
                        _vinculoRepositorio.AdicionarOrientacaoHistorica(
                            contexto,
                            membroId,
                            entrada.OrientadorHistoricoId.Value);
                    }

                    _vinculoRepositorio.SincronizarCoorientadores(
                        contexto,
                        membroId,
                        entrada.CoorientadorIds,
                        NomesExternos(entrada.CoorientadoresExternos));
                }

                return membroId;
            });
        }

        public void Atualizar(MembroEntrada entrada)
        {
            if (entrada == null || entrada.Id <= 0)
            {
                throw new RegraNegocioException("Selecione um membro válido para editar.");
            }

            string tipoInformado = string.IsNullOrWhiteSpace(entrada.Tipo)
                ? null
                : TipoValido(entrada.Tipo);

            ExecucaoTransacao.Executar(contexto =>
            {
                string tipoAtual = _membroRepositorio.ObterTipo(contexto, entrada.Id);
                if (tipoAtual == null)
                {
                    throw new RegraNegocioException("O membro informado não existe.");
                }

                if (tipoInformado != null &&
                    !string.Equals(tipoInformado, tipoAtual, StringComparison.Ordinal))
                {
                    throw new RegraNegocioException(
                        "O tipo do membro é imutável depois do cadastro.");
                }

                NormalizarComum(entrada, tipoAtual);
                bool publicadoAtual = _membroRepositorio.EstaPublicado(contexto, entrada.Id);
                string situacaoAtual = tipoAtual == "E"
                    ? _membroRepositorio.ObterSituacaoEstudante(contexto, entrada.Id)
                    : null;

                if (tipoAtual == "E" && situacaoAtual == null)
                {
                    throw new RegraNegocioException(
                        "O cadastro do estudante está incompleto. Corrija o subtipo antes de editar.");
                }

                if (tipoAtual == "E")
                {
                    NormalizarEstudante(entrada, false);
                    ValidarProjetos(contexto, entrada.ProjetoIds);
                    ValidarOrientador(contexto, entrada.OrientadorAtualId, "O orientador principal atual");
                    ValidarOrientador(contexto, entrada.OrientadorHistoricoId, "O orientador do histórico");
                    ValidarCoorientadores(contexto, entrada.CoorientadorIds);
                }

                MembroManutencao membro = Mapear(entrada, tipoAtual, publicadoAtual);
                _membroRepositorio.Atualizar(contexto, membro);

                if (tipoAtual == "E")
                {
                    bool eraAtiva = situacaoAtual == "Ativo";
                    bool seraAtiva = entrada.Situacao == "Ativo";

                    if (!seraAtiva)
                    {
                        _vinculoRepositorio.EncerrarOrientacaoAtual(contexto, entrada.Id);
                    }

                    _membroRepositorio.AtualizarEstudante(
                        contexto,
                        entrada.Id,
                        entrada.Nivel,
                        entrada.Situacao,
                        entrada.BolsistaIniciacaoCientifica);

                    _vinculoRepositorio.SincronizarProjetosEstudante(
                        contexto,
                        entrada.Id,
                        entrada.ProjetoIds);

                    if (seraAtiva)
                    {
                        _vinculoRepositorio.DefinirOrientacaoAtual(
                            contexto,
                            entrada.Id,
                            entrada.OrientadorAtualId.Value);
                    }
                    else if (!eraAtiva && entrada.OrientadorHistoricoId.HasValue)
                    {
                        _vinculoRepositorio.AdicionarOrientacaoHistorica(
                            contexto,
                            entrada.Id,
                            entrada.OrientadorHistoricoId.Value);
                    }
                    else if (eraAtiva && entrada.OrientadorHistoricoId.HasValue)
                    {
                        _vinculoRepositorio.AdicionarOrientacaoHistorica(
                            contexto,
                            entrada.Id,
                            entrada.OrientadorHistoricoId.Value);
                    }

                    _vinculoRepositorio.SincronizarCoorientadores(
                        contexto,
                        entrada.Id,
                        entrada.CoorientadorIds,
                        NomesExternos(entrada.CoorientadoresExternos));

                    if (!seraAtiva &&
                        _vinculoRepositorio.ContarOrientacoes(contexto, entrada.Id) == 0)
                    {
                        throw new RegraNegocioException(
                            "Estudante concluído deve manter ao menos uma orientação no histórico.");
                    }
                }

                return true;
            });
        }

        public void Publicar(int membroId)
        {
            ExecucaoTransacao.Executar(contexto =>
            {
                string tipo = _membroRepositorio.ObterTipo(contexto, membroId);
                if (tipo == null)
                {
                    throw new RegraNegocioException("O membro informado não existe.");
                }

                if (_membroRepositorio.ContarDestaques(contexto, membroId) != 5)
                {
                    throw new RegraNegocioException(
                        "O perfil só pode ser publicado com exatamente cinco destaques.");
                }

                if (tipo == "E")
                {
                    ValidarVinculosAcademicosParaPublicacao(contexto, membroId);
                }

                _membroRepositorio.AtualizarPublicado(contexto, membroId, true);
                return true;
            });
        }

        public void Despublicar(int membroId)
        {
            ExecucaoTransacao.Executar(contexto =>
            {
                string tipo = _membroRepositorio.ObterTipo(contexto, membroId);
                if (tipo == null)
                {
                    throw new RegraNegocioException("O membro informado não existe.");
                }

                if (tipo == "P")
                {
                    ReferenciasMembro referencias = _membroRepositorio.ObterReferencias(contexto, membroId);
                    if (referencias.ProjetosCoordenados > 0
                        || referencias.ParticipacoesEmProjetos > 0
                        || referencias.Orientacoes > 0
                        || referencias.CoorientacoesInternas > 0)
                    {
                        throw new RegraNegocioException(
                            "Este pesquisador participa de projetos ou orientações e não pode ser despublicado. " +
                            "Transfira ou encerre esses vínculos antes de ocultar o perfil.");
                    }
                }

                _membroRepositorio.AtualizarPublicado(contexto, membroId, false);
                return true;
            });
        }

        public void Excluir(int membroId)
        {
            ExecucaoTransacao.Executar(contexto =>
            {
                string tipo = _membroRepositorio.ObterTipo(contexto, membroId);
                if (tipo == null)
                {
                    throw new RegraNegocioException("O membro informado não existe.");
                }

                ReferenciasMembro referencias = _membroRepositorio.ObterReferencias(contexto, membroId);

                if (tipo == "P")
                {
                    if (referencias.PossuiReferencias)
                    {
                        throw new RegraNegocioException(
                            "Este pesquisador possui vínculos que impedem a exclusão: " +
                            DescreverReferencias(referencias) + ".");
                    }
                }
                else if (tipo == "T")
                {
                    if (referencias.PossuiReferencias)
                    {
                        throw new RegraNegocioException(
                            "Este técnico possui vínculos que impedem a exclusão: " +
                            DescreverReferencias(referencias) + ".");
                    }
                }
                else if (tipo == "E")
                {
                    if (referencias.Autorias > 0 || referencias.Destaques > 0)
                    {
                        throw new RegraNegocioException(
                            "Este estudante possui autoria ou destaques. " +
                            "Limpe os destaques na tela de Destaques e remova ou reatribua a autoria nas publicações antes da exclusão.");
                    }

                    _membroRepositorio.DefinirEmExclusao(contexto, membroId, true);
                    _vinculoRepositorio.ExcluirRelacoesEstudante(contexto, membroId);
                }

                _membroRepositorio.Excluir(contexto, membroId);
                return true;
            });
        }

        public void LimparDestaques(int membroId)
        {
            ExecucaoTransacao.Executar(contexto =>
            {
                string tipo = _membroRepositorio.ObterTipo(contexto, membroId);
                if (tipo == null)
                {
                    throw new RegraNegocioException("O membro informado não existe.");
                }

                if (tipo == "P" && _membroRepositorio.EstaPublicado(contexto, membroId))
                {
                    ReferenciasMembro referencias = _membroRepositorio.ObterReferencias(contexto, membroId);
                    if (referencias.ProjetosCoordenados > 0
                        || referencias.ParticipacoesEmProjetos > 0
                        || referencias.Orientacoes > 0
                        || referencias.CoorientacoesInternas > 0)
                    {
                        throw new RegraNegocioException(
                            "Não é possível retirar os destaques de um pesquisador publicado com vínculos públicos. " +
                            "Transfira ou encerre esses vínculos antes de ocultar o perfil.");
                    }
                }

                _publicacaoRepositorio.LimparDestaques(contexto, membroId);
                return true;
            });
        }

        public void SalvarDestaques(DestaquesEntrada entrada)
        {
            if (entrada == null || entrada.MembroId <= 0)
            {
                throw new RegraNegocioException("Selecione um membro válido.");
            }

            IList<int> publicacaoIds = IdsDistintos(
                entrada.PublicacaoIds,
                "Selecione exatamente cinco publicações distintas.");

            if (publicacaoIds.Count != 5)
            {
                throw new RegraNegocioException(
                    "Selecione exatamente cinco publicações de destaque.");
            }

            ExecucaoTransacao.Executar(contexto =>
            {
                string tipo = _membroRepositorio.ObterTipo(contexto, entrada.MembroId);
                if (tipo == null)
                {
                    throw new RegraNegocioException("O membro informado não existe.");
                }

                foreach (int publicacaoId in publicacaoIds)
                {
                    if (!_publicacaoRepositorio.MembroEhAutor(contexto, publicacaoId, entrada.MembroId))
                    {
                        throw new RegraNegocioException(
                            "Um dos destaques selecionados não é de autoria do membro.");
                    }
                }

                bool membroPublicado = _membroRepositorio.EstaPublicado(contexto, entrada.MembroId);

                if ((entrada.Publicar || membroPublicado) && tipo == "E")
                {
                    ValidarVinculosAcademicosParaPublicacao(contexto, entrada.MembroId);
                }

                _publicacaoRepositorio.SubstituirDestaques(
                    contexto,
                    entrada.MembroId,
                    publicacaoIds,
                    membroPublicado || entrada.Publicar);

                return true;
            });
        }

        private void ValidarVinculosAcademicosParaPublicacao(
            ContextoBanco contexto,
            int estudanteId)
        {
            if (_vinculoRepositorio.ContarProjetosEstudante(contexto, estudanteId) == 0)
            {
                throw new RegraNegocioException(
                    "O estudante precisa de ao menos um projeto antes de ser publicado.");
            }

            string situacao = _membroRepositorio.ObterSituacaoEstudante(contexto, estudanteId);
            int orientacoesAtuais = _vinculoRepositorio.ContarOrientacoesAtuais(contexto, estudanteId);

            if (situacao != "Ativo" && situacao != "Concluido")
            {
                throw new RegraNegocioException(
                    "O cadastro do estudante está incompleto. Corrija o subtipo antes de publicar.");
            }

            if (situacao == "Ativo" && orientacoesAtuais != 1)
            {
                throw new RegraNegocioException(
                    "Estudante ativo precisa de exatamente uma orientação principal atual.");
            }

            if (situacao == "Concluido" && orientacoesAtuais != 0)
            {
                throw new RegraNegocioException(
                    "Estudante concluído não pode manter orientação principal atual.");
            }

            if (situacao == "Concluido" &&
                _vinculoRepositorio.ContarOrientacoes(contexto, estudanteId) == 0)
            {
                throw new RegraNegocioException(
                    "Estudante concluído precisa manter ao menos uma orientação no histórico.");
            }
        }

        private void ValidarProjetos(ContextoBanco contexto, IList<int> projetoIds)
        {
            foreach (int projetoId in projetoIds)
            {
                if (!_projetoRepositorio.Existe(contexto, projetoId))
                {
                    throw new RegraNegocioException(
                        "Um dos projetos selecionados não existe mais. Atualize a página e tente novamente.");
                }
            }
        }

        private void ValidarOrientador(ContextoBanco contexto, int? orientadorId, string campo)
        {
            if (!orientadorId.HasValue)
            {
                return;
            }

            if (orientadorId.Value <= 0 ||
                !_membroRepositorio.PesquisadorPublicado(contexto, orientadorId.Value))
            {
                throw new RegraNegocioException(
                    campo + " precisa ser um pesquisador publicado.");
            }
        }

        private void ValidarCoorientadores(ContextoBanco contexto, IList<int> coorientadorIds)
        {
            foreach (int coorientadorId in coorientadorIds)
            {
                if (!_membroRepositorio.PesquisadorPublicado(contexto, coorientadorId))
                {
                    throw new RegraNegocioException(
                        "Coorientador interno precisa ser um pesquisador publicado.");
                }
            }
        }

        private static void NormalizarComum(MembroEntrada entrada, string tipo)
        {
            entrada.Tipo = tipo;
            entrada.Nome = TextoObrigatorio(entrada.Nome, "Nome", 150);
            entrada.Formacao = TextoObrigatorio(entrada.Formacao, "Formação", 200);
            entrada.Biografia = TextoObrigatorio(entrada.Biografia, "Biografia", 1000);
            entrada.PretensoesPesquisa = TextoObrigatorio(
                entrada.PretensoesPesquisa,
                "Pretensões de pesquisa",
                1000);
            entrada.FotoUrl = FotoUrlObrigatoria(entrada.FotoUrl);
            entrada.LattesUrl = UrlHttpObrigatoria(entrada.LattesUrl, "Link Lattes");
            entrada.OrcidUrl = UrlHttpObrigatoria(entrada.OrcidUrl, "Link ORCID");
            entrada.ScholarUrl = UrlHttpObrigatoria(entrada.ScholarUrl, "Link Google Scholar");
        }

        private static void NormalizarEstudante(MembroEntrada entrada, bool exigirHistorico)
        {
            entrada.Nivel = NivelValido(entrada.Nivel);
            entrada.Situacao = SituacaoValida(entrada.Situacao);
            entrada.ProjetoIds = IdsDistintos(entrada.ProjetoIds, "projetos");
            entrada.CoorientadorIds = IdsDistintos(entrada.CoorientadorIds, "coorientadores internos");

            if (entrada.ProjetoIds.Count == 0)
            {
                throw new RegraNegocioException("Selecione ao menos um projeto para o estudante.");
            }

            NomesExternos(entrada.CoorientadoresExternos);

            if (entrada.Situacao == "Ativo")
            {
                if (!entrada.OrientadorAtualId.HasValue)
                {
                    throw new RegraNegocioException(
                        "Selecione o orientador principal atual do estudante ativo.");
                }

                entrada.OrientadorHistoricoId = null;
            }
            else
            {
                entrada.OrientadorAtualId = null;

                if (exigirHistorico && !entrada.OrientadorHistoricoId.HasValue)
                {
                    throw new RegraNegocioException(
                        "Informe ao menos um orientador para o histórico do estudante concluído.");
                }
            }
        }

        private static MembroManutencao Mapear(
            MembroEntrada entrada,
            string tipo,
            bool publicado)
        {
            return new MembroManutencao
            {
                Id = entrada.Id,
                Tipo = tipo,
                Nome = entrada.Nome,
                Formacao = entrada.Formacao,
                Biografia = entrada.Biografia,
                PretensoesPesquisa = entrada.PretensoesPesquisa,
                FotoUrl = entrada.FotoUrl,
                LattesUrl = entrada.LattesUrl,
                OrcidUrl = entrada.OrcidUrl,
                ScholarUrl = entrada.ScholarUrl,
                Publicado = publicado,
                Nivel = tipo == "E" ? entrada.Nivel : null,
                Situacao = tipo == "E" ? entrada.Situacao : null,
                BolsistaIniciacaoCientifica = tipo == "E" && entrada.BolsistaIniciacaoCientifica
            };
        }

        private static string TipoValido(string tipo)
        {
            string valor = (tipo ?? string.Empty).Trim().ToUpperInvariant();
            if (valor != "P" && valor != "E" && valor != "T")
            {
                throw new RegraNegocioException("Selecione um tipo de membro válido.");
            }

            return valor;
        }

        private static string NivelValido(string nivel)
        {
            string valor = (nivel ?? string.Empty).Trim();
            if (valor != "Graduacao" && valor != "PosGraduacao")
            {
                throw new RegraNegocioException("Selecione um nível de estudante válido.");
            }

            return valor;
        }

        private static string SituacaoValida(string situacao)
        {
            string valor = (situacao ?? string.Empty).Trim();
            if (valor != "Ativo" && valor != "Concluido")
            {
                throw new RegraNegocioException("Selecione uma situação de estudante válida.");
            }

            return valor;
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

        private static string UrlHttpObrigatoria(string valor, string campo)
        {
            string url = TextoObrigatorio(valor, campo, 300);
            Uri endereco;
            if (!Uri.TryCreate(url, UriKind.Absolute, out endereco) ||
                (endereco.Scheme != Uri.UriSchemeHttp && endereco.Scheme != Uri.UriSchemeHttps))
            {
                throw new RegraNegocioException(campo + " deve ser uma URL http ou https.");
            }

            return url;
        }

        private static string FotoUrlObrigatoria(string valor)
        {
            string url = TextoObrigatorio(valor, "Foto/avatar", 300);
            if (url.StartsWith("~/", StringComparison.Ordinal))
            {
                return url;
            }

            Uri endereco;
            if (!Uri.TryCreate(url, UriKind.Absolute, out endereco) ||
                (endereco.Scheme != Uri.UriSchemeHttp && endereco.Scheme != Uri.UriSchemeHttps))
            {
                throw new RegraNegocioException(
                    "Foto/avatar deve começar com ~/ ou ser uma URL http/https.");
            }

            return url;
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

        private static IList<string> NomesExternos(string texto)
        {
            List<string> nomes = new List<string>();
            HashSet<string> vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(texto))
            {
                return nomes;
            }

            string[] linhas = texto.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            foreach (string linha in linhas)
            {
                string nome = (linha ?? string.Empty).Trim();
                if (nome.Length == 0)
                {
                    continue;
                }

                if (nome.Length > 200)
                {
                    throw new RegraNegocioException(
                        "O nome do coorientador externo deve ter no máximo 200 caracteres.");
                }

                if (!vistos.Add(nome))
                {
                    throw new RegraNegocioException(
                        "Há coorientador externo repetido: " + nome + ".");
                }

                nomes.Add(nome);
            }

            return nomes;
        }

        private static string DescreverReferencias(ReferenciasMembro referencias)
        {
            List<string> itens = new List<string>();

            if (referencias.ProjetosCoordenados > 0)
            {
                itens.Add("coordenação de projeto");
            }

            if (referencias.ParticipacoesEmProjetos > 0)
            {
                itens.Add("participação em projeto");
            }

            if (referencias.Orientacoes > 0)
            {
                itens.Add("orientação de estudante");
            }

            if (referencias.CoorientacoesInternas > 0)
            {
                itens.Add("coorientação interna");
            }

            if (referencias.Autorias > 0)
            {
                itens.Add("autoria de publicação");
            }

            if (referencias.Destaques > 0)
            {
                itens.Add("destaque de publicação");
            }

            if (itens.Count == 0)
            {
                return "vínculos cadastrados";
            }

            return string.Join(", ", itens.ToArray());
        }

    }
}

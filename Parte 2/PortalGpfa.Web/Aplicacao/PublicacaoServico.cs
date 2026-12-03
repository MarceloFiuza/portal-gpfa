using System;
using System.Collections.Generic;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Aplicacao
{
    /// <summary>
    /// Casos de uso de publicação, autoria e proteção dos destaques.
    /// </summary>
    public sealed class PublicacaoServico
    {
        private readonly PublicacaoRepositorio _publicacaoRepositorio;
        private readonly MembroRepositorio _membroRepositorio;

        public PublicacaoServico()
        {
            _publicacaoRepositorio = new PublicacaoRepositorio();
            _membroRepositorio = new MembroRepositorio();
        }

        public int Criar(PublicacaoEntrada entrada)
        {
            if (entrada == null)
            {
                throw new ArgumentNullException(nameof(entrada));
            }

            Normalizar(entrada);

            return ExecucaoTransacao.Executar(contexto =>
            {
                ValidarAutores(contexto, entrada.AutorIds);

                PublicacaoManutencao publicacao = Mapear(entrada);
                int publicacaoId = _publicacaoRepositorio.Inserir(contexto, publicacao);
                _publicacaoRepositorio.SincronizarAutores(contexto, publicacaoId, entrada.AutorIds);
                return publicacaoId;
            });
        }

        public void Atualizar(PublicacaoEntrada entrada)
        {
            if (entrada == null || entrada.Id <= 0)
            {
                throw new RegraNegocioException("Selecione uma publicação válida para editar.");
            }

            Normalizar(entrada);

            ExecucaoTransacao.Executar(contexto =>
            {
                if (!_publicacaoRepositorio.Existe(contexto, entrada.Id))
                {
                    throw new RegraNegocioException("A publicação informada não existe.");
                }

                ValidarAutores(contexto, entrada.AutorIds);
                HashSet<int> novos = new HashSet<int>(entrada.AutorIds);
                IReadOnlyList<int> atuais = _publicacaoRepositorio.ListarAutorIds(contexto, entrada.Id);

                foreach (int autorId in atuais)
                {
                    if (!novos.Contains(autorId) &&
                        _publicacaoRepositorio.AutorTemDestaque(contexto, entrada.Id, autorId))
                    {
                        throw new RegraNegocioException(
                            "Não é possível remover um autor que possui esta publicação como destaque. " +
                            "Substitua o destaque antes de retirar a autoria.");
                    }
                }

                _publicacaoRepositorio.Atualizar(contexto, Mapear(entrada));
                _publicacaoRepositorio.SincronizarAutores(contexto, entrada.Id, entrada.AutorIds);
                return true;
            });
        }

        public void Excluir(int publicacaoId)
        {
            if (publicacaoId <= 0)
            {
                throw new RegraNegocioException("Selecione uma publicação válida para excluir.");
            }

            ExecucaoTransacao.Executar(contexto =>
            {
                if (!_publicacaoRepositorio.Existe(contexto, publicacaoId))
                {
                    throw new RegraNegocioException("A publicação informada não existe.");
                }

                if (_publicacaoRepositorio.ContarDestaques(contexto, publicacaoId) > 0)
                {
                    throw new RegraNegocioException(
                        "Esta publicação está destacada em um perfil e não pode ser excluída. " +
                        "Substitua o destaque antes da exclusão.");
                }

                _publicacaoRepositorio.Excluir(contexto, publicacaoId);
                return true;
            });
        }

        private void ValidarAutores(ContextoBanco contexto, IList<int> autorIds)
        {
            foreach (int autorId in autorIds)
            {
                if (_membroRepositorio.ObterTipo(contexto, autorId) == null)
                {
                    throw new RegraNegocioException(
                        "Um dos autores selecionados não existe. Atualize a página e tente novamente.");
                }
            }
        }

        private static void Normalizar(PublicacaoEntrada entrada)
        {
            entrada.Titulo = TextoObrigatorio(entrada.Titulo, "Título", 300);
            entrada.Veiculo = TextoObrigatorio(entrada.Veiculo, "Veículo", 200);
            entrada.LinkAcesso = UrlHttpObrigatoria(entrada.LinkAcesso);

            if (entrada.Ano < 1900 || entrada.Ano > 2100)
            {
                throw new RegraNegocioException("O ano da publicação deve ficar entre 1900 e 2100.");
            }

            entrada.AutorIds = IdsDistintos(entrada.AutorIds);
            if (entrada.AutorIds.Count == 0)
            {
                throw new RegraNegocioException("Selecione ao menos um autor para a publicação.");
            }
        }

        private static PublicacaoManutencao Mapear(PublicacaoEntrada entrada)
        {
            return new PublicacaoManutencao
            {
                Id = entrada.Id,
                Titulo = entrada.Titulo,
                Veiculo = entrada.Veiculo,
                Ano = entrada.Ano,
                LinkAcesso = entrada.LinkAcesso,
                AutorIds = entrada.AutorIds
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

        private static string UrlHttpObrigatoria(string valor)
        {
            string url = TextoObrigatorio(valor, "Link de acesso", 400);
            Uri endereco;
            if (!Uri.TryCreate(url, UriKind.Absolute, out endereco) ||
                (endereco.Scheme != Uri.UriSchemeHttp && endereco.Scheme != Uri.UriSchemeHttps))
            {
                throw new RegraNegocioException("O link de acesso deve ser uma URL http ou https.");
            }

            return url;
        }

        private static IList<int> IdsDistintos(IList<int> ids)
        {
            List<int> lista = new List<int>();
            HashSet<int> vistos = new HashSet<int>();

            if (ids != null)
            {
                foreach (int id in ids)
                {
                    if (id <= 0)
                    {
                        throw new RegraNegocioException("Há um autor com identificador inválido.");
                    }

                    if (!vistos.Add(id))
                    {
                        throw new RegraNegocioException("Há um autor repetido na seleção.");
                    }

                    lista.Add(id);
                }
            }

            return lista;
        }
    }
}

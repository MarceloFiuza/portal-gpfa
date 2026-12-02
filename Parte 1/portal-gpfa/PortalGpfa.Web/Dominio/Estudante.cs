using System;
using System.Collections.Generic;

namespace PortalGpfa.Web.Dominio
{
    public enum NivelEstudante
    {
        Graduacao,
        PosGraduacao
    }

    public enum SituacaoEstudante
    {
        Ativo,
        Concluido
    }

    public sealed class Estudante : Membro
    {
        public NivelEstudante Nivel { get; }
        public SituacaoEstudante Situacao { get; }
        public bool BolsistaIniciacaoCientifica { get; }

        public Estudante(
            int id,
            string nome,
            string formacao,
            string biografia,
            string fotoUrl,
            string lattesUrl,
            string orcidUrl,
            string scholarUrl,
            string pretensoesPesquisa,
            NivelEstudante nivel,
            SituacaoEstudante situacao,
            bool bolsistaIniciacaoCientifica,
            IEnumerable<Artigo> artigos)
            : base(id, nome, formacao, biografia, fotoUrl, lattesUrl, orcidUrl, scholarUrl, pretensoesPesquisa, artigos)
        {
            if (nivel != NivelEstudante.Graduacao && nivel != NivelEstudante.PosGraduacao)
            {
                throw new ArgumentOutOfRangeException(nameof(nivel), "O nível do estudante é inválido.");
            }

            if (situacao != SituacaoEstudante.Ativo && situacao != SituacaoEstudante.Concluido)
            {
                throw new ArgumentOutOfRangeException(nameof(situacao), "A situação do estudante é inválida.");
            }

            Nivel = nivel;
            Situacao = situacao;
            BolsistaIniciacaoCientifica = bolsistaIniciacaoCientifica;
        }
    }
}

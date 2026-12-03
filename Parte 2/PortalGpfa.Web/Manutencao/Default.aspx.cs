using System;
using System.Collections.Generic;
using System.Web.UI;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaManutencaoInicial : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarIndicadores();
            }
        }

        private void CarregarIndicadores()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IReadOnlyList<MembroManutencao> membros = consultas.ListarMembros();
                IReadOnlyList<PublicacaoManutencao> publicacoes = consultas.ListarPublicacoes();
                IReadOnlyList<ProjetoManutencao> projetos = consultas.ListarProjetosParaManutencao();

                int publicados = 0;
                foreach (MembroManutencao membro in membros)
                {
                    if (membro.Publicado)
                    {
                        publicados++;
                    }
                }

                litMembros.Text = membros.Count.ToString();
                litPublicados.Text = publicados.ToString();
                litPreparacao.Text = (membros.Count - publicados).ToString();
                litPublicacoes.Text = publicacoes.Count.ToString();
                litProjetos.Text = projetos.Count.ToString();
                pnlMensagem.Visible = false;
            }
            catch (ConsultaIndisponivelException)
            {
                litMembros.Text = "—";
                litPublicados.Text = "—";
                litPreparacao.Text = "—";
                litPublicacoes.Text = "—";
                litProjetos.Text = "—";
                pnlMensagem.Visible = true;
                litMensagem.Text = MensagensPortal.DadosIndisponiveis;
            }
        }
    }
}

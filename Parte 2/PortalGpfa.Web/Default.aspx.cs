using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web
{
    public partial class PaginaInicial : Page
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Cliques"] = 0;
            }

            AtualizarPainel();
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                ConsultasPortal consultas = new ConsultasPortal();
                IReadOnlyList<Membro> membros = consultas.ListarMembros();
                IReadOnlyList<Projeto> projetos = consultas.ListarProjetos();
                decimal? totalFinanciado = consultas.TotalFinanciadoGeral();

                litTotalMembros.Text = membros.Count.ToString(CultureInfo.InvariantCulture);
                litTotalProjetos.Text = projetos.Count.ToString(CultureInfo.InvariantCulture);
                litProjetosAndamento.Text = projetos
                    .Count(p => p.Situacao == SituacaoProjeto.EmAndamento)
                    .ToString(CultureInfo.InvariantCulture);
                litTotalVerba.Text = totalFinanciado.HasValue
                    ? totalFinanciado.Value.ToString("C2", CulturaPtBr)
                    : "Sem financiamento informado";

                litMembrosSessao.Text = membros.Count.ToString(CultureInfo.InvariantCulture);
                litProjetosSessao.Text = projetos.Count.ToString(CultureInfo.InvariantCulture);

                pnlAvisoBanco.Visible = false;
            }
            catch (ConsultaIndisponivelException)
            {
                litTotalMembros.Text = "—";
                litTotalProjetos.Text = "—";
                litProjetosAndamento.Text = "—";
                litTotalVerba.Text = "—";
                litMembrosSessao.Text = "—";
                litProjetosSessao.Text = "—";

                pnlAvisoBanco.Visible = true;
                litAvisoBanco.Text = MensagensPortal.DadosIndisponiveis;

                Response.StatusCode = 503;
                Response.TrySkipIisCustomErrors = true;
            }
        }

        private void AtualizarPainel()
        {
            litIsPostBack.Text = IsPostBack ? "true" : "false";
            litCliques.Text = Convert
                .ToInt32(ViewState["Cliques"] ?? 0, CultureInfo.InvariantCulture)
                .ToString(CultureInfo.InvariantCulture);
        }

        protected void btnIncrementar_Click(object sender, EventArgs e)
        {
            int cliques = Convert.ToInt32(ViewState["Cliques"] ?? 0, CultureInfo.InvariantCulture);
            ViewState["Cliques"] = cliques + 1;
            AtualizarPainel();
        }

        protected void btnRecarregar_Click(object sender, EventArgs e)
        {
            CarregarDados();
            AtualizarPainel();
        }
    }
}

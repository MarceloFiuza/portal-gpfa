using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web
{
    public partial class PaginaInicial : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Cliques"] = 0;
            }

            // Indicadores são recalculados a cada requisição para permanecerem
            // coerentes mesmo após postbacks e recriação da sessão.
            CarregarIndicadores();
            AtualizarPainel();
        }

        private void CarregarIndicadores()
        {
            EstadoPortal estado = SessaoPortal.Obter();

            litTotalMembros.Text = estado.Membros.Count.ToString(CultureInfo.InvariantCulture);
            litTotalProjetos.Text = estado.Projetos.Count.ToString(CultureInfo.InvariantCulture);
            litProjetosAndamento.Text = estado.Projetos
                .Count(p => p.Situacao == SituacaoProjeto.EmAndamento)
                .ToString(CultureInfo.InvariantCulture);
            litTotalVerba.Text = estado.Projetos
                .Sum(p => p.VerbaCaptada ?? 0m)
                .ToString("C0", CultureInfo.GetCultureInfo("pt-BR"));
        }

        private void AtualizarPainel()
        {
            EstadoPortal estado = SessaoPortal.Obter();

            litIsPostBack.Text = IsPostBack ? "true" : "false";
            litCliques.Text = Convert.ToInt32(ViewState["Cliques"] ?? 0, CultureInfo.InvariantCulture)
                .ToString(CultureInfo.InvariantCulture);
            litMembrosSessao.Text = estado.Membros.Count.ToString(CultureInfo.InvariantCulture);
            litProjetosSessao.Text = estado.Projetos.Count.ToString(CultureInfo.InvariantCulture);
        }

        protected void btnIncrementar_Click(object sender, EventArgs e)
        {
            int cliques = Convert.ToInt32(ViewState["Cliques"] ?? 0, CultureInfo.InvariantCulture);
            ViewState["Cliques"] = cliques + 1;
            AtualizarPainel();
        }

        protected void btnRecarregar_Click(object sender, EventArgs e)
        {
            SessaoPortal.Redefinir();
            ViewState["Cliques"] = 0;
            CarregarIndicadores();
            AtualizarPainel();
        }
    }
}

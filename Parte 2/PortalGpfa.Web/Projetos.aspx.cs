using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web
{
    public partial class PaginaProjetos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarProjetos();
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarProjetos();
        }

        private void CarregarProjetos()
        {
            try
            {
                ConsultasPortal consultas = new ConsultasPortal();
                IEnumerable<Projeto> projetos = consultas.ListarProjetos();
                string termo = (txtBusca.Text ?? string.Empty).Trim();

                if (termo.Length > 0)
                {
                    projetos = projetos.Where(p =>
                        Contem(p.Titulo, termo) || Contem(p.Descricao, termo));
                }

                if (string.Equals(ddlSituacao.SelectedValue, "EmAndamento", StringComparison.Ordinal))
                {
                    projetos = projetos.Where(p => p.Situacao == SituacaoProjeto.EmAndamento);
                }
                else if (string.Equals(ddlSituacao.SelectedValue, "Concluido", StringComparison.Ordinal))
                {
                    projetos = projetos.Where(p => p.Situacao == SituacaoProjeto.Concluido);
                }

                List<Projeto> lista = projetos.ToList();
                ViewState["UltimoFiltro"] = termo + "|" + ddlSituacao.SelectedValue;

                rptProjetos.DataSource = lista;
                rptProjetos.DataBind();

                rptProjetos.Visible = lista.Count > 0;
                pnlVazio.Visible = lista.Count == 0;

                if (lista.Count == 0)
                {
                    bool temFiltro = termo.Length > 0 || !string.IsNullOrEmpty(ddlSituacao.SelectedValue);
                    litTituloVazio.Text = temFiltro
                        ? "Nenhum projeto encontrado"
                        : "Nenhum projeto publicado";
                    litTextoVazio.Text = temFiltro
                        ? "Nenhum projeto corresponde aos filtros aplicados."
                        : "Não há projetos publicados disponíveis.";
                }

                litResultado.Text = lista.Count + (lista.Count == 1 ? " projeto encontrado." : " projetos encontrados.");
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarIndisponivel();
            }
        }

        private void MostrarIndisponivel()
        {
            rptProjetos.Visible = false;
            pnlVazio.Visible = true;
            litTituloVazio.Text = "Dados temporariamente indisponíveis";
            litTextoVazio.Text = MensagensPortal.DadosIndisponiveis;
            litResultado.Text = string.Empty;

            Response.StatusCode = 503;
            Response.TrySkipIisCustomErrors = true;
        }

        private static bool Contem(string texto, string termo)
        {
            return !string.IsNullOrEmpty(texto) &&
                   texto.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

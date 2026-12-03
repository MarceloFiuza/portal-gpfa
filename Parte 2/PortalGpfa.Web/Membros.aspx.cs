using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web
{
    public partial class PaginaMembros : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarMembros();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CarregarMembros();
        }

        private void CarregarMembros()
        {
            try
            {
                ConsultasPortal consultas = new ConsultasPortal();
                IEnumerable<Membro> membros = consultas.ListarMembros();
                string termo = (txtBusca.Text ?? string.Empty).Trim();

                if (termo.Length > 0)
                {
                    membros = membros.Where(m => Contem(m.Nome, termo)
                                             || Contem(m.Formacao, termo)
                                             || Contem(Rotulos.DescricaoMembro(m), termo));
                }

                List<Membro> lista = membros.ToList();
                ViewState["UltimaBusca"] = termo;

                rptMembros.DataSource = lista;
                rptMembros.DataBind();

                rptMembros.Visible = lista.Count > 0;
                pnlVazio.Visible = lista.Count == 0;

                if (lista.Count == 0)
                {
                    bool temFiltro = termo.Length > 0;
                    litTituloVazio.Text = temFiltro
                        ? "Nenhum membro encontrado"
                        : "Nenhum membro publicado";
                    litTextoVazio.Text = temFiltro
                        ? "Nenhum membro corresponde à busca informada."
                        : "Não há membros publicados no diretório.";
                }

                litResultado.Text = termo.Length == 0
                    ? lista.Count + (lista.Count == 1 ? " membro no diretório." : " membros no diretório.")
                    : lista.Count + (lista.Count == 1 ? " resultado para “" : " resultados para “") + termo + "”.";
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarIndisponivel();
            }
        }

        private void MostrarIndisponivel()
        {
            rptMembros.Visible = false;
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

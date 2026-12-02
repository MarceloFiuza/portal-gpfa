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
            ConsultasPortal consultas = new ConsultasPortal(SessaoPortal.Obter());
            List<Membro> membros = consultas.ListarMembros().ToList();
            string termo = (txtBusca.Text ?? string.Empty).Trim();

            if (termo.Length > 0)
            {
                membros = membros
                    .Where(m => Contem(m.Nome, termo)
                             || Contem(m.Formacao, termo)
                             || Contem(Rotulos.DescricaoMembro(m), termo))
                    .ToList();
            }

            ViewState["UltimaBusca"] = termo;

            rptMembros.DataSource = membros;
            rptMembros.DataBind();

            rptMembros.Visible = membros.Count > 0;
            pnlVazio.Visible = membros.Count == 0;

            if (membros.Count == 0)
            {
                bool temFiltro = termo.Length > 0;
                litTituloVazio.Text = temFiltro ? "Nenhum membro encontrado" : "Nenhum membro cadastrado";
                litTextoVazio.Text = temFiltro
                    ? "Nenhum membro corresponde à busca informada."
                    : "O diretório está vazio no estado atual da sessão.";
            }

            litResultado.Text = termo.Length == 0
                ? membros.Count + (membros.Count == 1 ? " membro no diretório." : " membros no diretório.")
                : membros.Count + (membros.Count == 1 ? " resultado para “" : " resultados para “") + termo + "”.";
        }

        private static bool Contem(string texto, string termo)
        {
            return !string.IsNullOrEmpty(texto) &&
                   texto.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

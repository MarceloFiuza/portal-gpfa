using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaManutencaoPublicacoes : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            bool carregou = CarregarPublicacoes();
            if (carregou && !string.IsNullOrWhiteSpace(Request.QueryString["sucesso"]))
            {
                MostrarMensagem("Publicação salva.", true);
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            pnlMensagem.Visible = false;
            CarregarPublicacoes();
        }

        protected void rptPublicacoes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int publicacaoId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out publicacaoId) || publicacaoId <= 0)
            {
                MostrarMensagem("Publicação inválida.", false);
                return;
            }

            try
            {
                if (e.CommandName == "Excluir")
                {
                    new PublicacaoServico().Excluir(publicacaoId);
                }

                if (CarregarPublicacoes())
                {
                    MostrarMensagem("Operação concluída.", true);
                }
            }
            catch (RegraNegocioException ex)
            {
                MostrarMensagem(ex.Message, false);
            }
            catch (ConflitoDadosException ex)
            {
                MostrarMensagem(ex.Message, false);
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarMensagem(MensagensPortal.DadosIndisponiveis, false);
            }
        }

        protected string DescreverAutores(PublicacaoManutencao publicacao)
        {
            if (publicacao == null || publicacao.Autores == null || publicacao.Autores.Count == 0)
            {
                return "Sem autores";
            }

            return string.Join(", ", publicacao.Autores.ToArray());
        }

        private bool CarregarPublicacoes()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IEnumerable<PublicacaoManutencao> publicacoes = consultas.ListarPublicacoes();
                string termo = (txtBusca.Text ?? string.Empty).Trim();

                if (termo.Length > 0)
                {
                    publicacoes = publicacoes.Where(p =>
                        Contem(p.Titulo, termo) ||
                        Contem(p.Veiculo, termo) ||
                        Contem(DescreverAutores(p), termo));
                }

                List<PublicacaoManutencao> lista = publicacoes.ToList();
                rptPublicacoes.DataSource = lista;
                rptPublicacoes.DataBind();

                rptPublicacoes.Visible = lista.Count > 0;
                pnlVazio.Visible = lista.Count == 0;
                litResultado.Text = lista.Count + (lista.Count == 1
                    ? " publicação encontrada."
                    : " publicações encontradas.");

                if (lista.Count == 0)
                {
                    litTituloVazio.Text = "Nenhuma publicação encontrada";
                    litTextoVazio.Text = "Não há publicações que correspondam aos filtros.";
                }

                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                rptPublicacoes.Visible = false;
                pnlVazio.Visible = false;
                litResultado.Text = string.Empty;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis, false);
                return false;
            }
        }

        private void MostrarMensagem(string texto, bool sucesso)
        {
            pnlMensagem.Visible = true;
            pnlMensagem.CssClass = sucesso
                ? "mensagem mensagem-sucesso"
                : "mensagem mensagem-erro";
            litMensagem.Text = texto;
        }

        private static bool Contem(string texto, string termo)
        {
            return !string.IsNullOrEmpty(texto) &&
                   texto.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

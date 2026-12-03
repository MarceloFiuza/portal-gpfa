using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaManutencaoProjetos : Page
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            bool carregou = CarregarProjetos();
            if (carregou && !string.IsNullOrWhiteSpace(Request.QueryString["sucesso"]))
            {
                MostrarMensagem("Operação concluída.", true);
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            pnlMensagem.Visible = false;
            CarregarProjetos();
        }

        protected void rptProjetos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int projetoId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out projetoId) || projetoId <= 0)
            {
                MostrarMensagem("Projeto inválido.", false);
                return;
            }

            try
            {
                if (e.CommandName == "Excluir")
                {
                    new ProjetoServico().Excluir(projetoId);
                }

                if (CarregarProjetos())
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

        protected string DescreverSituacao(ProjetoManutencao projeto)
        {
            return projeto != null && projeto.Situacao == "Concluido"
                ? "Concluído"
                : "Em andamento";
        }

        protected string FormatarTotal(ProjetoManutencao projeto)
        {
            if (projeto == null || !projeto.TotalFinanciado.HasValue)
            {
                return "Sem financiamento informado";
            }

            return projeto.TotalFinanciado.Value.ToString("C2", CulturaPtBr);
        }

        private bool CarregarProjetos()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IEnumerable<ProjetoManutencao> projetos = consultas.ListarProjetosParaManutencao();
                string termo = (txtBusca.Text ?? string.Empty).Trim();

                if (termo.Length > 0)
                {
                    projetos = projetos.Where(p =>
                        Contem(p.Titulo, termo) ||
                        Contem(p.Descricao, termo) ||
                        Contem(p.CoordenadorNome, termo));
                }

                if (!string.IsNullOrEmpty(ddlSituacao.SelectedValue))
                {
                    projetos = projetos.Where(p => p.Situacao == ddlSituacao.SelectedValue);
                }

                List<ProjetoManutencao> lista = projetos.ToList();
                rptProjetos.DataSource = lista;
                rptProjetos.DataBind();

                rptProjetos.Visible = lista.Count > 0;
                pnlVazio.Visible = lista.Count == 0;
                litResultado.Text = lista.Count + (lista.Count == 1
                    ? " projeto encontrado."
                    : " projetos encontrados.");

                if (lista.Count == 0)
                {
                    litTituloVazio.Text = "Nenhum projeto encontrado";
                    litTextoVazio.Text = "Não há projetos que correspondam aos filtros.";
                }

                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                rptProjetos.Visible = false;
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

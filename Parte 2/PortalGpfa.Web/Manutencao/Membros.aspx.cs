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
    public partial class PaginaManutencaoMembros : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            bool carregou = CarregarMembros();
            string sucesso = Request.QueryString["sucesso"];
            if (carregou && !string.IsNullOrWhiteSpace(sucesso))
            {
                MostrarMensagem(MensagemSucesso(sucesso), true);
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            pnlMensagem.Visible = false;
            CarregarMembros();
        }

        protected void rptMembros_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int membroId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out membroId) || membroId <= 0)
            {
                MostrarMensagem("Membro inválido.", false);
                return;
            }

            try
            {
                MembroServico servico = new MembroServico();

                switch (e.CommandName)
                {
                    case "Publicar":
                        servico.Publicar(membroId);
                        break;
                    case "Despublicar":
                        servico.Despublicar(membroId);
                        break;
                    case "Excluir":
                        servico.Excluir(membroId);
                        break;
                    default:
                        return;
                }

                if (CarregarMembros())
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

        protected string DescreverTipo(MembroManutencao membro)
        {
            if (membro == null)
            {
                return string.Empty;
            }

            if (membro.EhPesquisador)
            {
                return "Pesquisador";
            }

            if (membro.EhTecnico)
            {
                return "Técnico";
            }

            if (membro.EhEstudante)
            {
                return membro.Nivel == "PosGraduacao"
                    ? "Estudante de pós-graduação"
                    : "Estudante de graduação";
            }

            return "Membro";
        }

        protected string DescreverStatus(MembroManutencao membro)
        {
            return membro != null && membro.Publicado ? "Publicado" : "Em preparação";
        }

        protected string ClasseStatus(MembroManutencao membro)
        {
            return membro != null && membro.Publicado
                ? "etiqueta-status publicado"
                : "etiqueta-status preparacao";
        }

        private bool CarregarMembros()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IEnumerable<MembroManutencao> membros = consultas.ListarMembros();
                string termo = (txtBusca.Text ?? string.Empty).Trim();

                if (termo.Length > 0)
                {
                    membros = membros.Where(m =>
                        Contem(m.Nome, termo) ||
                        Contem(m.Formacao, termo) ||
                        Contem(DescreverTipo(m), termo));
                }

                if (ddlStatus.SelectedValue == "Publicado")
                {
                    membros = membros.Where(m => m.Publicado);
                }
                else if (ddlStatus.SelectedValue == "Preparacao")
                {
                    membros = membros.Where(m => !m.Publicado);
                }

                List<MembroManutencao> lista = membros.ToList();
                rptMembros.DataSource = lista;
                rptMembros.DataBind();

                rptMembros.Visible = lista.Count > 0;
                pnlVazio.Visible = lista.Count == 0;
                litResultado.Text = lista.Count + (lista.Count == 1
                    ? " membro encontrado."
                    : " membros encontrados.");

                if (lista.Count == 0)
                {
                    litTituloVazio.Text = "Nenhum membro encontrado";
                    litTextoVazio.Text = "Não há membros que correspondam aos filtros.";
                }

                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                rptMembros.Visible = false;
                pnlVazio.Visible = false;
                litResultado.Text = string.Empty;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis, false);
                return false;
            }
        }

        private static string MensagemSucesso(string codigo)
        {
            if (codigo == "criado")
            {
                return "Membro criado em preparação. Cadastre publicações e selecione os cinco destaques antes de publicar.";
            }

            if (codigo == "editado")
            {
                return "Membro atualizado.";
            }

            if (codigo == "destaques")
            {
                return "Destaques atualizados.";
            }

            if (codigo == "destaques-limpos")
            {
                return "Destaques removidos. O perfil permanece em preparação.";
            }

            return "Operação concluída.";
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

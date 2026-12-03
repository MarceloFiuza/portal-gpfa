using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaDestaques : Page
    {
        private int MembroId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["membroId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarPagina();
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar(false);
        }

        protected void btnSalvarPublicar_Click(object sender, EventArgs e)
        {
            Salvar(true);
        }

        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            try
            {
                new MembroServico().LimparDestaques(MembroId);
                Response.Redirect("~/Manutencao/Membros.aspx?sucesso=destaques-limpos", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (RegraNegocioException ex)
            {
                MostrarErro(ex.Message);
            }
            catch (ConflitoDadosException ex)
            {
                MostrarErro(ex.Message);
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarErro(MensagensPortal.DadosIndisponiveis);
            }
        }

        private void CarregarPagina()
        {
            if (MembroId <= 0)
            {
                pnlFormulario.Visible = false;
                MostrarErro("Selecione um membro válido.");
                return;
            }

            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                MembroManutencao membro = consultas.ObterMembro(MembroId);

                if (membro == null)
                {
                    pnlFormulario.Visible = false;
                    MostrarErro("O membro informado não existe.");
                    return;
                }

                litNome.Text = membro.Nome;
                litStatus.Text = membro.Publicado ? "Publicado" : "Em preparação";
                litQuantidade.Text = membro.QuantidadeDestaques.ToString();
                Page.Title = "Destaques de " + membro.Nome + " — Portal GPFA";

                IReadOnlyList<PublicacaoManutencao> publicacoes =
                    consultas.ListarPublicacoesDoMembro(MembroId);

                chkPublicacoes.Items.Clear();
                foreach (PublicacaoManutencao publicacao in publicacoes)
                {
                    ListItem item = new ListItem(
                        publicacao.Titulo + " (" + publicacao.Ano + ")",
                        publicacao.Id.ToString());
                    item.Selected = publicacao.DestacadaPeloMembro;
                    chkPublicacoes.Items.Add(item);
                }

                bool semPublicacoes = publicacoes.Count == 0;
                pnlSemPublicacoes.Visible = semPublicacoes;
                chkPublicacoes.Visible = !semPublicacoes;
                btnSalvar.Enabled = !semPublicacoes;
                btnSalvarPublicar.Enabled = !semPublicacoes;
                pnlMensagem.Visible = false;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarErro(MensagensPortal.DadosIndisponiveis);
            }
        }

        private void Salvar(bool publicar)
        {
            try
            {
                DestaquesEntrada entrada = new DestaquesEntrada
                {
                    MembroId = MembroId,
                    Publicar = publicar,
                    PublicacaoIds = LerSelecionados()
                };

                new MembroServico().SalvarDestaques(entrada);
                Response.Redirect("~/Manutencao/Membros.aspx?sucesso=destaques", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (RegraNegocioException ex)
            {
                MostrarErro(ex.Message);
            }
            catch (ConflitoDadosException ex)
            {
                MostrarErro(ex.Message);
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarErro(MensagensPortal.DadosIndisponiveis);
            }
        }

        private IList<int> LerSelecionados()
        {
            List<int> ids = new List<int>();

            foreach (ListItem item in chkPublicacoes.Items)
            {
                if (item.Selected)
                {
                    int id;
                    if (int.TryParse(item.Value, out id) && id > 0)
                    {
                        ids.Add(id);
                    }
                }
            }

            return ids;
        }

        private void MostrarErro(string texto)
        {
            pnlMensagem.Visible = true;
            pnlMensagem.CssClass = "mensagem mensagem-erro";
            litMensagem.Text = texto;
        }
    }
}

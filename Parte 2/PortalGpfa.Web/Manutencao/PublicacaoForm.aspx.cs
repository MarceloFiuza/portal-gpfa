using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaPublicacaoFormulario : Page
    {
        private int PublicacaoId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (IdentificadorInvalido())
                {
                    pnlFormulario.Visible = false;
                    MostrarErro("Identificador de publicação inválido.");
                    return;
                }

                if (!CarregarAutores())
                {
                    return;
                }

                if (PublicacaoId > 0)
                {
                    CarregarPublicacao(PublicacaoId);
                }
                else
                {
                    litTituloFormulario.Text = "Nova publicação";
                    Page.Title = "Nova publicação — Manutenção — Portal GPFA";
                    txtAno.Text = DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (IdentificadorInvalido())
            {
                MostrarErro("Identificador de publicação inválido.");
                return;
            }

            try
            {
                PublicacaoEntrada entrada = MontarEntrada();
                PublicacaoServico servico = new PublicacaoServico();

                if (PublicacaoId > 0)
                {
                    entrada.Id = PublicacaoId;
                    servico.Atualizar(entrada);
                }
                else
                {
                    servico.Criar(entrada);
                }

                Response.Redirect("~/Manutencao/Publicacoes.aspx?sucesso=publicacao", false);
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

        private bool CarregarAutores()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                chkAutores.DataSource = consultas.ListarOpcoesMembros();
                chkAutores.DataBind();
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarErro(MensagensPortal.DadosIndisponiveis);
                return false;
            }
        }

        private void CarregarPublicacao(int id)
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                PublicacaoManutencao publicacao = consultas.ObterPublicacao(id);

                if (publicacao == null)
                {
                    pnlFormulario.Visible = false;
                    MostrarErro("A publicação informada não existe.");
                    return;
                }

                litTituloFormulario.Text = "Editar publicação";
                Page.Title = "Editar " + publicacao.Titulo + " — Manutenção — Portal GPFA";
                txtTitulo.Text = publicacao.Titulo;
                txtVeiculo.Text = publicacao.Veiculo;
                txtAno.Text = publicacao.Ano.ToString(CultureInfo.InvariantCulture);
                txtLink.Text = publicacao.LinkAcesso;

                foreach (int autorId in publicacao.AutorIds)
                {
                    SelecionarCheckBox(chkAutores, autorId);
                }
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarErro(MensagensPortal.DadosIndisponiveis);
            }
        }

        private PublicacaoEntrada MontarEntrada()
        {
            int ano;
            if (!int.TryParse(txtAno.Text, out ano))
            {
                throw new RegraNegocioException("Informe um ano válido para a publicação.");
            }

            return new PublicacaoEntrada
            {
                Id = PublicacaoId,
                Titulo = txtTitulo.Text,
                Veiculo = txtVeiculo.Text,
                Ano = ano,
                LinkAcesso = txtLink.Text,
                AutorIds = LerSelecionados(chkAutores)
            };
        }

        private bool IdentificadorInvalido()
        {
            return !string.IsNullOrWhiteSpace(Request.QueryString["id"]) && PublicacaoId == 0;
        }

        private static IList<int> LerSelecionados(CheckBoxList lista)
        {
            List<int> ids = new List<int>();

            foreach (ListItem item in lista.Items)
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

        private static void SelecionarCheckBox(CheckBoxList lista, int valor)
        {
            foreach (ListItem item in lista.Items)
            {
                if (item.Value == valor.ToString())
                {
                    item.Selected = true;
                    return;
                }
            }
        }

        private void MostrarErro(string texto)
        {
            pnlMensagem.Visible = true;
            pnlMensagem.CssClass = "mensagem mensagem-erro";
            litMensagem.Text = texto;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dados;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaMembroFormulario : Page
    {
        private int MembroId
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
                    MostrarErro("Identificador de membro inválido.");
                    return;
                }

                if (!CarregarListas())
                {
                    return;
                }

                if (MembroId > 0)
                {
                    CarregarMembro(MembroId);
                }
                else
                {
                    litTituloFormulario.Text = "Novo membro";
                    Page.Title = "Novo membro — Manutenção — Portal GPFA";
                    ddlTipo.Enabled = true;
                    AtualizarPainelEstudante();
                }
            }
            else if (MembroId > 0)
            {
                CarregarHistorico(MembroId, false);
            }
        }

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarPainelEstudante();
        }

        protected void ddlSituacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarPainelEstudante();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (IdentificadorInvalido())
            {
                MostrarErro("Identificador de membro inválido.");
                return;
            }

            try
            {
                MembroEntrada entrada = MontarEntrada();
                MembroServico servico = new MembroServico();

                if (MembroId > 0)
                {
                    entrada.Id = MembroId;
                    servico.Atualizar(entrada);
                    Response.Redirect("~/Manutencao/Membros.aspx?sucesso=editado", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                servico.Criar(entrada);
                Response.Redirect("~/Manutencao/Membros.aspx?sucesso=criado", false);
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

        protected string DescreverOrientacao(OrientacaoManutencao orientacao)
        {
            return orientacao != null && orientacao.Atual ? "Atual" : "Passado";
        }

        private bool CarregarListas()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IReadOnlyList<MembroOpcao> pesquisadores = consultas.ListarPesquisadoresPublicados();

                ddlOrientadorAtual.DataSource = pesquisadores;
                ddlOrientadorAtual.DataBind();
                ddlOrientadorHistorico.DataSource = pesquisadores;
                ddlOrientadorHistorico.DataBind();
                chkCoorientadores.DataSource = pesquisadores;
                chkCoorientadores.DataBind();
                chkProjetos.DataSource = consultas.ListarProjetos();
                chkProjetos.DataBind();
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarErro(MensagensPortal.DadosIndisponiveis);
                return false;
            }
        }

        private void CarregarMembro(int id)
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                MembroManutencao membro = consultas.ObterMembro(id);

                if (membro == null)
                {
                    pnlFormulario.Visible = false;
                    MostrarErro("O membro informado não existe.");
                    return;
                }

                ViewState["TipoMembro"] = membro.Tipo;
                ddlTipo.SelectedValue = membro.Tipo;
                ddlTipo.Enabled = false;
                litTituloFormulario.Text = "Editar membro — " +
                    (membro.Publicado ? "publicado" : "em preparação");
                Page.Title = "Editar " + membro.Nome + " — Manutenção — Portal GPFA";

                txtNome.Text = membro.Nome;
                txtFormacao.Text = membro.Formacao;
                txtBiografia.Text = membro.Biografia;
                txtPretensoes.Text = membro.PretensoesPesquisa;
                txtFotoUrl.Text = membro.FotoUrl;
                txtLattes.Text = membro.LattesUrl;
                txtOrcid.Text = membro.OrcidUrl;
                txtScholar.Text = membro.ScholarUrl;

                if (membro.EhEstudante)
                {
                    ddlNivel.SelectedValue = membro.Nivel == "PosGraduacao"
                        ? "PosGraduacao"
                        : "Graduacao";
                    ddlSituacao.SelectedValue = membro.Situacao == "Concluido"
                        ? "Concluido"
                        : "Ativo";
                    chkBolsista.Checked = membro.BolsistaIniciacaoCientifica;

                    foreach (int projetoId in consultas.ListarProjetosDoEstudante(id))
                    {
                        SelecionarCheckBox(chkProjetos, projetoId);
                    }

                    IReadOnlyList<CoorientadorManutencao> coorientadores =
                        consultas.ListarCoorientadores(id);
                    List<string> externos = new List<string>();

                    foreach (CoorientadorManutencao coorientador in coorientadores)
                    {
                        if (coorientador.PesquisadorId.HasValue)
                        {
                            SelecionarCheckBox(chkCoorientadores, coorientador.PesquisadorId.Value);
                        }
                        else
                        {
                            externos.Add(coorientador.NomeExterno);
                        }
                    }

                    txtCoorientadoresExternos.Text = string.Join(Environment.NewLine, externos);
                    CarregarHistorico(id, true);
                }

                AtualizarPainelEstudante();
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarErro(MensagensPortal.DadosIndisponiveis);
            }
        }

        private void CarregarHistorico(int id, bool selecionarAtual)
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IReadOnlyList<OrientacaoManutencao> orientacoes = consultas.ListarOrientacoes(id);

                rptOrientacoes.DataSource = orientacoes;
                rptOrientacoes.DataBind();
                pnlSemOrientacoes.Visible = orientacoes.Count == 0;

                if (selecionarAtual)
                {
                    foreach (OrientacaoManutencao orientacao in orientacoes)
                    {
                        if (orientacao.Atual)
                        {
                            SelecionarDropDown(ddlOrientadorAtual, orientacao.OrientadorId);
                            break;
                        }
                    }
                }
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarErro(MensagensPortal.DadosIndisponiveis);
            }
        }

        private void AtualizarPainelEstudante()
        {
            bool estudante = TipoSelecionado() == "E";
            pnlEstudante.Visible = estudante;

            if (!estudante)
            {
                return;
            }

            bool ativo = ddlSituacao.SelectedValue == "Ativo";
            pnlOrientadorAtual.Visible = ativo;
            pnlOrientadorHistorico.Visible = !ativo;

            if (MembroId == 0)
            {
                pnlSemOrientacoes.Visible = true;
            }
        }

        private string TipoSelecionado()
        {
            return MembroId > 0
                ? (ViewState["TipoMembro"] as string ?? ddlTipo.SelectedValue)
                : ddlTipo.SelectedValue;
        }

        private bool IdentificadorInvalido()
        {
            return !string.IsNullOrWhiteSpace(Request.QueryString["id"]) && MembroId == 0;
        }

        private MembroEntrada MontarEntrada()
        {
            string tipo = TipoSelecionado();

            MembroEntrada entrada = new MembroEntrada
            {
                Id = MembroId,
                Tipo = tipo,
                Nome = txtNome.Text,
                Formacao = txtFormacao.Text,
                Biografia = txtBiografia.Text,
                PretensoesPesquisa = txtPretensoes.Text,
                FotoUrl = txtFotoUrl.Text,
                LattesUrl = txtLattes.Text,
                OrcidUrl = txtOrcid.Text,
                ScholarUrl = txtScholar.Text,
                Nivel = ddlNivel.SelectedValue,
                Situacao = ddlSituacao.SelectedValue,
                BolsistaIniciacaoCientifica = chkBolsista.Checked,
                ProjetoIds = LerSelecionados(chkProjetos),
                CoorientadorIds = LerSelecionados(chkCoorientadores),
                CoorientadoresExternos = txtCoorientadoresExternos.Text
            };

            entrada.OrientadorAtualId = LerInteiroOpcional(ddlOrientadorAtual.SelectedValue);
            entrada.OrientadorHistoricoId = LerInteiroOpcional(ddlOrientadorHistorico.SelectedValue);
            return entrada;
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

        private static int? LerInteiroOpcional(string valor)
        {
            int id;
            return int.TryParse(valor, out id) && id > 0 ? (int?)id : null;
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

        private static void SelecionarDropDown(DropDownList lista, int valor)
        {
            foreach (ListItem item in lista.Items)
            {
                if (item.Value == valor.ToString())
                {
                    lista.SelectedValue = item.Value;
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

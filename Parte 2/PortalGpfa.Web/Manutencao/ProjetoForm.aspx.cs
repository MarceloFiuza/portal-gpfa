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
    public partial class PaginaProjetoFormulario : Page
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        private int ProjetoId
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
                    MostrarMensagem("Identificador de projeto inválido.", false);
                    return;
                }

                if (!CarregarListas())
                {
                    return;
                }

                ViewState["CoordenadorOriginal"] = 0;
                ViewState["ParticipantesAtuais"] = string.Empty;

                if (ProjetoId > 0)
                {
                    bool carregou = CarregarProjeto(ProjetoId);
                    if (carregou && !string.IsNullOrWhiteSpace(Request.QueryString["sucesso"]))
                    {
                        MostrarMensagem("Projeto salvo.", true);
                    }
                }
                else
                {
                    litTituloFormulario.Text = "Novo projeto";
                    Page.Title = "Novo projeto — Manutenção — Portal GPFA";
                    pnlFinanciamentos.Visible = false;
                    AtualizarAvisoCoordenador();
                }
            }
            else if (ProjetoId > 0)
            {
                CarregarFinanciamentos();
                AtualizarAvisoCoordenador();
            }
        }

        protected void ddlCoordenador_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarAvisoCoordenador();
        }

        protected void chkParticipantes_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarAvisoCoordenador();
        }

        protected void chkRemoverNovoCoordenador_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarAvisoCoordenador();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (IdentificadorInvalido())
            {
                MostrarMensagem("Identificador de projeto inválido.", false);
                return;
            }

            try
            {
                ProjetoEntrada entrada = MontarEntrada();
                ProjetoServico servico = new ProjetoServico();

                if (ProjetoId > 0)
                {
                    servico.Atualizar(entrada);
                    Response.Redirect("~/Manutencao/ProjetoForm.aspx?id=" + ProjetoId + "&sucesso=editado", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                int projetoId = servico.Criar(entrada);
                Response.Redirect("~/Manutencao/ProjetoForm.aspx?id=" + projetoId + "&sucesso=criado", false);
                Context.ApplicationInstance.CompleteRequest();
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

        protected void btnSalvarFinanciamento_Click(object sender, EventArgs e)
        {
            if (IdentificadorInvalido())
            {
                MostrarMensagem("Identificador de projeto inválido.", false);
                return;
            }

            try
            {
                FinanciamentoEntrada entrada = new FinanciamentoEntrada
                {
                    Id = FinanciamentoEmEdicao(),
                    ProjetoId = ProjetoId,
                    Fonte = txtFonteFinanciamento.Text,
                    ValorTexto = txtValorFinanciamento.Text
                };

                new ProjetoServico().SalvarFinanciamento(entrada);
                LimparFormularioFinanciamento();
                CarregarFinanciamentos();
                MostrarMensagem("Financiamento salvo.", true);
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

        protected void btnCancelarFinanciamento_Click(object sender, EventArgs e)
        {
            LimparFormularioFinanciamento();
        }

        protected void rptFinanciamentos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int financiamentoId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out financiamentoId) || financiamentoId <= 0)
            {
                MostrarMensagem("Financiamento inválido.", false);
                return;
            }

            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IReadOnlyList<FinanciamentoManutencao> financiamentos =
                    consultas.ListarFinanciamentos(ProjetoId);
                FinanciamentoManutencao selecionado = null;

                foreach (FinanciamentoManutencao financiamento in financiamentos)
                {
                    if (financiamento.Id == financiamentoId)
                    {
                        selecionado = financiamento;
                        break;
                    }
                }

                if (selecionado == null)
                {
                    MostrarMensagem("O financiamento não existe mais. Atualize a página.", false);
                    CarregarFinanciamentos();
                    return;
                }

                if (e.CommandName == "Editar")
                {
                    txtFonteFinanciamento.Text = selecionado.Fonte;
                    txtValorFinanciamento.Text = selecionado.Valor.ToString("N2", CulturaPtBr);
                    ViewState["FinanciamentoEmEdicao"] = selecionado.Id;
                    litTituloFinanciamento.Text = "Editar financiamento";
                    return;
                }

                if (e.CommandName == "Excluir")
                {
                    new ProjetoServico().ExcluirFinanciamento(ProjetoId, financiamentoId);
                    if (FinanciamentoEmEdicao() == financiamentoId)
                    {
                        LimparFormularioFinanciamento();
                    }

                    CarregarFinanciamentos();
                    MostrarMensagem("Financiamento excluído.", true);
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

        protected string FormatarValor(FinanciamentoManutencao financiamento)
        {
            return financiamento == null
                ? string.Empty
                : financiamento.Valor.ToString("C2", CulturaPtBr);
        }

        private bool CarregarListas()
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                IReadOnlyList<MembroOpcao> pesquisadores = consultas.ListarPesquisadoresPublicados();

                ddlCoordenador.DataSource = pesquisadores;
                ddlCoordenador.DataBind();
                chkParticipantes.DataSource = pesquisadores;
                chkParticipantes.DataBind();
                chkEstudantes.DataSource = consultas.ListarEstudantes();
                chkEstudantes.DataBind();
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis, false);
                return false;
            }
        }

        private bool CarregarProjeto(int id)
        {
            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                ProjetoManutencao projeto = consultas.ObterProjeto(id);

                if (projeto == null)
                {
                    pnlFormulario.Visible = false;
                    MostrarMensagem("O projeto informado não existe.", false);
                    return false;
                }

                litTituloFormulario.Text = "Editar projeto";
                Page.Title = "Editar " + projeto.Titulo + " — Manutenção — Portal GPFA";
                txtTitulo.Text = projeto.Titulo;
                txtDescricao.Text = projeto.Descricao;
                ddlSituacao.SelectedValue = projeto.Situacao;

                ViewState["CoordenadorOriginal"] = projeto.CoordenadorId;
                ViewState["ParticipantesAtuais"] = string.Join(",", projeto.ParticipanteIds.ToArray());
                SelecionarDropDown(ddlCoordenador, projeto.CoordenadorId);

                foreach (int participanteId in projeto.ParticipanteIds)
                {
                    SelecionarCheckBox(chkParticipantes, participanteId);
                }

                foreach (int estudanteId in projeto.EstudanteIds)
                {
                    SelecionarCheckBox(chkEstudantes, estudanteId);
                }

                pnlFinanciamentos.Visible = true;
                CarregarFinanciamentos(projeto.Financiamentos);
                AtualizarAvisoCoordenador();
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlFormulario.Visible = false;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis, false);
                return false;
            }
        }

        private void CarregarFinanciamentos()
        {
            if (ProjetoId <= 0)
            {
                return;
            }

            try
            {
                ManutencaoConsultas consultas = new ManutencaoConsultas();
                CarregarFinanciamentos(consultas.ListarFinanciamentos(ProjetoId));
            }
            catch (ConsultaIndisponivelException)
            {
                MostrarMensagem(MensagensPortal.DadosIndisponiveis, false);
            }
        }

        private void CarregarFinanciamentos(IEnumerable<FinanciamentoManutencao> financiamentos)
        {
            List<FinanciamentoManutencao> lista = new List<FinanciamentoManutencao>(financiamentos);

            rptFinanciamentos.DataSource = lista;
            rptFinanciamentos.DataBind();
            rptFinanciamentos.Visible = lista.Count > 0;
            pnlSemFinanciamentos.Visible = lista.Count == 0;

            decimal total = 0m;
            foreach (FinanciamentoManutencao financiamento in lista)
            {
                total += financiamento.Valor;
            }

            litTotalFinanciado.Text = lista.Count == 0
                ? "Sem financiamento informado"
                : total.ToString("C2", CulturaPtBr);
            litQuantidadeFinanciamentos.Text = lista.Count.ToString(CultureInfo.InvariantCulture);
        }

        private void AtualizarAvisoCoordenador()
        {
            int coordenadorOriginal = LerInteiroDoViewState("CoordenadorOriginal");
            int coordenadorSelecionado = LerInteiroOpcional(ddlCoordenador.SelectedValue) ?? 0;
            bool trocando = ProjetoId > 0
                && coordenadorOriginal > 0
                && coordenadorSelecionado > 0
                && coordenadorSelecionado != coordenadorOriginal;
            bool selecionadoComoParticipante = Selecionado(chkParticipantes, coordenadorSelecionado);
            bool atualComoParticipante = ParticipantesAtuaisContem(coordenadorSelecionado);

            bool novoJaParticipa = trocando && atualComoParticipante;
            pnlRemoverNovoCoordenador.Visible = novoJaParticipa;

            if (!novoJaParticipa)
            {
                chkRemoverNovoCoordenador.Checked = false;
            }

            pnlIncluirCoordenadorAnterior.Visible = trocando;
            if (!trocando)
            {
                chkIncluirCoordenadorAnterior.Checked = false;
            }

            string aviso = string.Empty;
            if (coordenadorSelecionado > 0 && selecionadoComoParticipante && !atualComoParticipante)
            {
                aviso = "O coordenador não pode ser participante. Desmarque-o da lista de participantes.";
            }
            else if (novoJaParticipa)
            {
                aviso = chkRemoverNovoCoordenador.Checked
                    ? "O novo coordenador será removido da participação ao salvar."
                    : "O novo coordenador já é participante. Marque a remoção da participação para concluir a troca.";
            }

            litAvisoCoordenador.Text = aviso;
            pnlAvisoCoordenador.Visible = aviso.Length > 0;
        }

        private ProjetoEntrada MontarEntrada()
        {
            return new ProjetoEntrada
            {
                Id = ProjetoId,
                Titulo = txtTitulo.Text,
                Descricao = txtDescricao.Text,
                Situacao = ddlSituacao.SelectedValue,
                CoordenadorId = LerInteiroOpcional(ddlCoordenador.SelectedValue),
                ParticipanteIds = LerSelecionados(chkParticipantes),
                EstudanteIds = LerSelecionados(chkEstudantes),
                RemoverNovoCoordenadorDaParticipacao = chkRemoverNovoCoordenador.Checked,
                IncluirCoordenadorAnteriorComoParticipante = chkIncluirCoordenadorAnterior.Checked
            };
        }

        private int FinanciamentoEmEdicao()
        {
            return LerInteiroDoViewState("FinanciamentoEmEdicao");
        }

        private bool IdentificadorInvalido()
        {
            return !string.IsNullOrWhiteSpace(Request.QueryString["id"]) && ProjetoId == 0;
        }

        private void LimparFormularioFinanciamento()
        {
            txtFonteFinanciamento.Text = string.Empty;
            txtValorFinanciamento.Text = string.Empty;
            ViewState["FinanciamentoEmEdicao"] = 0;
            litTituloFinanciamento.Text = "Novo financiamento";
        }

        private bool ParticipantesAtuaisContem(int membroId)
        {
            if (membroId <= 0)
            {
                return false;
            }

            string texto = ViewState["ParticipantesAtuais"] as string;
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            string[] partes = texto.Split(',');
            foreach (string parte in partes)
            {
                int id;
                if (int.TryParse(parte, out id) && id == membroId)
                {
                    return true;
                }
            }

            return false;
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

        private static bool Selecionado(CheckBoxList lista, int valor)
        {
            if (valor <= 0)
            {
                return false;
            }

            foreach (ListItem item in lista.Items)
            {
                if (item.Selected && item.Value == valor.ToString())
                {
                    return true;
                }
            }

            return false;
        }

        private int LerInteiroDoViewState(string chave)
        {
            object valor = ViewState[chave];
            if (valor == null)
            {
                return 0;
            }

            int id;
            return int.TryParse(Convert.ToString(valor), out id) && id > 0 ? id : 0;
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

        private void MostrarMensagem(string texto, bool sucesso)
        {
            pnlMensagem.Visible = true;
            pnlMensagem.CssClass = sucesso
                ? "mensagem mensagem-sucesso"
                : "mensagem mensagem-erro";
            litMensagem.Text = texto;
        }
    }
}

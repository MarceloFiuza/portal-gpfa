using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Manutencao
{
    public partial class PaginaRelatorios : Page
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!CarregarMembros())
                {
                    return;
                }

                if (!CarregarFinanciamentos())
                {
                    return;
                }

                if (!CarregarVerbaPesquisadores())
                {
                    return;
                }

                string membroQuery = Request.QueryString["membroId"];
                if (!string.IsNullOrWhiteSpace(membroQuery))
                {
                    int membroId;
                    if (!int.TryParse(membroQuery, out membroId) || membroId <= 0)
                    {
                        MostrarAvisoDestaques("Identificador de membro inválido.");
                    }
                    else if (!SelecionarMembro(membroId))
                    {
                        MostrarAvisoDestaques("Membro não encontrado ou não publicado.");
                    }
                    else
                    {
                        CarregarDestaques(membroId);
                    }
                }

                return;
            }

            int selecionado = LerInteiroViewState("MembroDestaquesId");
            if (selecionado > 0)
            {
                CarregarDestaques(selecionado);
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            pnlMensagem.Visible = false;
            if (!CarregarFinanciamentos())
            {
                return;
            }

            CarregarVerbaPesquisadores();
        }

        protected void btnVerDestaques_Click(object sender, EventArgs e)
        {
            int membroId;
            if (!int.TryParse(ddlMembro.SelectedValue, out membroId) || membroId <= 0)
            {
                MostrarAvisoDestaques("Selecione um membro publicado.");
                return;
            }

            CarregarDestaques(membroId);
        }

        protected void rptDestaques_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            HyperLink link = (HyperLink)e.Item.FindControl("lnkDestaque");
            DestaqueRelatorio destaque = e.Item.DataItem as DestaqueRelatorio;

            if (destaque == null || !Urls.EhHttp(destaque.LinkAcesso))
            {
                link.Visible = false;
                return;
            }

            link.NavigateUrl = destaque.LinkAcesso;
            link.Target = "_blank";
            link.Attributes["rel"] = "noopener noreferrer";
            link.Attributes["aria-label"] = "Acessar artigo: " + destaque.Titulo + " (abre em nova aba)";
        }

        protected void rptVerbaPesquisadores_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            Repeater projetos = (Repeater)e.Item.FindControl("rptProjetosCoordenados");
            VerbaPesquisadorRelatorio pesquisador = e.Item.DataItem as VerbaPesquisadorRelatorio;

            if (projetos != null && pesquisador != null)
            {
                projetos.DataSource = pesquisador.Projetos;
                projetos.DataBind();
            }
        }

        private bool CarregarMembros()
        {
            try
            {
                RelatorioConsultas consultas = new RelatorioConsultas();
                IReadOnlyList<MembroRelatorio> membros = consultas.ListarMembrosPublicados();

                ddlMembro.Items.Clear();
                foreach (MembroRelatorio membro in membros)
                {
                    string texto = membro.Nome + " — " + DescreverTipo(membro);
                    if (!membro.Consistente)
                    {
                        texto += " (destaques incompletos)";
                    }

                    ddlMembro.Items.Add(new ListItem(texto, membro.Id.ToString(CultureInfo.InvariantCulture)));
                }

                btnVerDestaques.Enabled = membros.Count > 0;
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlRelatorioFinanciamento.Visible = false;
                pnlRelatorioVerbaPesquisador.Visible = false;
                pnlRelatorioDestaques.Visible = false;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis);
                return false;
            }
        }

        private bool CarregarFinanciamentos()
        {
            try
            {
                RelatorioConsultas consultas = new RelatorioConsultas();
                string situacao = ddlSituacao.SelectedValue;
                IReadOnlyList<ProjetoManutencao> projetos = consultas.ListarProjetos(situacao);
                decimal? totalGeral = consultas.TotalGeral();
                decimal? totalFiltrado = consultas.TotalPorSituacao(situacao);

                rptProjetos.DataSource = projetos;
                rptProjetos.DataBind();
                rptProjetos.Visible = projetos.Count > 0;
                pnlVazioProjetos.Visible = projetos.Count == 0;

                litTotalGeral.Text = FormatarMoeda(totalGeral);
                litTotalFiltrado.Text = FormatarMoeda(totalFiltrado);
                litQuantidadeProjetos.Text = projetos.Count.ToString(CultureInfo.InvariantCulture);
                litResultadoProjetos.Text = projetos.Count + (projetos.Count == 1
                    ? " projeto exibido."
                    : " projetos exibidos.");

                if (projetos.Count == 0)
                {
                    bool temFiltro = !string.IsNullOrEmpty(situacao);
                    litTituloVazioProjetos.Text = temFiltro
                        ? "Nenhum projeto encontrado"
                        : "Nenhum projeto cadastrado";
                    litTextoVazioProjetos.Text = temFiltro
                        ? "Não há projetos na situação selecionada."
                        : "Não há projetos cadastrados.";
                }

                pnlRelatorioFinanciamento.Visible = true;
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlRelatorioFinanciamento.Visible = false;
                pnlRelatorioVerbaPesquisador.Visible = false;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis);
                return false;
            }
        }

        private bool CarregarVerbaPesquisadores()
        {
            try
            {
                RelatorioConsultas consultas = new RelatorioConsultas();
                string situacao = ddlSituacao.SelectedValue;
                IReadOnlyList<VerbaPesquisadorRelatorio> pesquisadores =
                    consultas.ListarVerbaPesquisadores(situacao);

                rptVerbaPesquisadores.DataSource = pesquisadores;
                rptVerbaPesquisadores.DataBind();
                rptVerbaPesquisadores.Visible = pesquisadores.Count > 0;
                pnlVazioVerbaPesquisadores.Visible = pesquisadores.Count == 0;
                litTextoVazioVerbaPesquisadores.Text = "Nenhum pesquisador cadastrado.";
                litTotalVerbaPesquisadores.Text =
                    FormatarMoeda(consultas.TotalVerbaPesquisadores(situacao));
                pnlRelatorioVerbaPesquisador.Visible = true;
                return true;
            }
            catch (ConsultaIndisponivelException)
            {
                pnlRelatorioVerbaPesquisador.Visible = false;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis);
                return false;
            }
        }

        private void CarregarDestaques(int membroId)
        {
            try
            {
                pnlMensagem.Visible = false;
                ResultadoDestaquesRelatorio resultado =
                    new RelatorioConsultas().ObterDestaques(membroId);

                if (!resultado.Encontrado)
                {
                    ViewState["MembroDestaquesId"] = 0;
                    MostrarAvisoDestaques(resultado.Mensagem);
                    return;
                }

                ViewState["MembroDestaquesId"] = membroId;

                if (resultado.Inconsistente)
                {
                    pnlAvisoDestaques.Visible = false;
                    pnlDestaques.Visible = false;
                    pnlDestaquesInconsistente.Visible = true;
                    litMembroInconsistenteNome.Text = resultado.Membro.Nome;
                    litMembroInconsistenteTipo.Text = DescreverTipo(resultado.Membro);
                    litMensagemInconsistente.Text = resultado.Mensagem;
                    lnkCorrigirPerfil.NavigateUrl =
                        "~/Manutencao/Destaques.aspx?membroId=" + membroId;
                    return;
                }

                pnlAvisoDestaques.Visible = false;
                pnlDestaquesInconsistente.Visible = false;
                pnlDestaques.Visible = true;
                litMembroNome.Text = resultado.Membro.Nome;
                litMembroTipo.Text = DescreverTipo(resultado.Membro);
                litMembroDestaques.Text = resultado.Destaques.Count.ToString(CultureInfo.InvariantCulture);
                lnkPerfil.NavigateUrl = "~/PerfilMembro.aspx?id=" + membroId;

                rptDestaques.DataSource = resultado.Destaques;
                rptDestaques.DataBind();
            }
            catch (ConsultaIndisponivelException)
            {
                pnlDestaques.Visible = false;
                pnlDestaquesInconsistente.Visible = false;
                MostrarMensagem(MensagensPortal.DadosIndisponiveis);
            }
        }

        private bool SelecionarMembro(int membroId)
        {
            foreach (ListItem item in ddlMembro.Items)
            {
                int id;
                if (int.TryParse(item.Value, out id) && id == membroId)
                {
                    ddlMembro.SelectedValue = item.Value;
                    return true;
                }
            }

            return false;
        }

        private void MostrarAvisoDestaques(string texto)
        {
            pnlMensagem.Visible = false;
            pnlAvisoDestaques.Visible = true;
            litAvisoDestaques.Text = texto;
            pnlDestaques.Visible = false;
            pnlDestaquesInconsistente.Visible = false;
        }

        private void MostrarMensagem(string texto)
        {
            pnlMensagem.Visible = true;
            litMensagem.Text = texto;
        }

        private static string DescreverTipo(MembroRelatorio membro)
        {
            if (membro == null)
            {
                return string.Empty;
            }

            if (membro.Tipo == "P")
            {
                return "Pesquisador";
            }

            if (membro.Tipo == "T")
            {
                return "Técnico";
            }

            if (membro.Tipo == "E")
            {
                string nivel = membro.Nivel == "PosGraduacao"
                    ? "Estudante de pós-graduação"
                    : "Estudante de graduação";
                string situacao = membro.Situacao == "Concluido"
                    ? "concluído"
                    : "ativo";
                return nivel + " · " + situacao;
            }

            return "Membro";
        }

        private static string DescreverSituacao(ProjetoManutencao projeto)
        {
            return projeto != null && projeto.Situacao == "Concluido"
                ? "Concluído"
                : "Em andamento";
        }

        private static string FormatarTotalProjeto(ProjetoManutencao projeto)
        {
            return projeto == null
                ? "Sem financiamento informado"
                : FormatarMoeda(projeto.TotalFinanciado);
        }

        private static string DescreverPublicacaoPesquisador(VerbaPesquisadorRelatorio pesquisador)
        {
            return pesquisador != null && pesquisador.Publicado
                ? "Publicado"
                : "Em preparação";
        }

        private static string FormatarTotalVerbaPesquisador(VerbaPesquisadorRelatorio pesquisador)
        {
            if (pesquisador == null || pesquisador.QuantidadeProjetosCoordenados == 0)
            {
                return "Nenhum projeto coordenado";
            }

            return FormatarMoeda(pesquisador.TotalFinanciado);
        }

        private static string FormatarMoeda(decimal? valor)
        {
            return valor.HasValue
                ? valor.Value.ToString("C2", CulturaPtBr)
                : "Sem financiamento informado";
        }

        private int LerInteiroViewState(string chave)
        {
            object valor = ViewState[chave];
            if (valor == null)
            {
                return 0;
            }

            int id;
            return int.TryParse(Convert.ToString(valor, CultureInfo.InvariantCulture), out id) && id > 0
                ? id
                : 0;
        }
    }
}

<%@ Page Title="Relatórios — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Relatorios.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaRelatorios" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Relatórios</p>
        <h1>Relatórios do portal</h1>
        <p>Financiamentos por projeto, verba por pesquisador e artigos de destaque dos membros publicados.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:Panel ID="pnlRelatorioFinanciamento" runat="server">
        <section aria-labelledby="financiamento-titulo">
            <h2 id="financiamento-titulo">Financiamento por projeto</h2>
            <p>
                Cada registro de financiamento é contado uma única vez. O total dos resultados exibidos
                é diferente do total geral do portal quando há filtro por situação.
            </p>

            <div class="filtros">
                <div class="campo-grupo">
                    <label for="<%= ddlSituacao.ClientID %>">Situação do projeto</label>
                    <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="selecao">
                        <asp:ListItem Value="" Text="Todos os projetos" />
                        <asp:ListItem Value="EmAndamento" Text="Em andamento" />
                        <asp:ListItem Value="Concluido" Text="Concluído" />
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="botao" OnClick="btnFiltrar_Click" CausesValidation="false" />
            </div>
            <p class="texto-secundario">
                O filtro de situação também se aplica ao relatório de verba por pesquisador.
            </p>

            <div class="cartoes">
                <article class="cartao">
                    <h3>Total geral do portal</h3>
                    <p><strong><asp:Literal ID="litTotalGeral" runat="server" Mode="Encode" /></strong></p>
                </article>
                <article class="cartao">
                    <h3>Total dos resultados exibidos</h3>
                    <p><strong><asp:Literal ID="litTotalFiltrado" runat="server" Mode="Encode" /></strong></p>
                </article>
                <article class="cartao">
                    <h3>Projetos exibidos</h3>
                    <p><strong><asp:Literal ID="litQuantidadeProjetos" runat="server" Mode="Encode" /></strong></p>
                </article>
            </div>

            <p class="resultado"><asp:Literal ID="litResultadoProjetos" runat="server" Mode="Encode" /></p>

            <div class="tabela-rolagem">
                <asp:Repeater ID="rptProjetos" runat="server">
                    <HeaderTemplate>
                        <table class="tabela-manutencao">
                            <thead>
                                <tr>
                                    <th scope="col">Projeto</th>
                                    <th scope="col">Situação</th>
                                    <th scope="col">Coordenação</th>
                                    <th scope="col">Financiamentos</th>
                                    <th scope="col">Total captado</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><strong><%#: Eval("Titulo") %></strong></td>
                            <td><%#: DescreverSituacao((ProjetoManutencao)Container.DataItem) %></td>
                            <td><%#: Eval("CoordenadorNome") %></td>
                            <td><%#: Eval("QuantidadeFinanciamentos") %></td>
                            <td><%#: FormatarTotalProjeto((ProjetoManutencao)Container.DataItem) %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>

            <asp:Panel ID="pnlVazioProjetos" runat="server" Visible="false" CssClass="estado-vazio">
                <h3><asp:Literal ID="litTituloVazioProjetos" runat="server" Mode="Encode" /></h3>
                <p><asp:Literal ID="litTextoVazioProjetos" runat="server" Mode="Encode" /></p>
            </asp:Panel>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlRelatorioVerbaPesquisador" runat="server">
        <section aria-labelledby="verba-pesquisador-titulo">
            <h2 id="verba-pesquisador-titulo">Verba captada em projetos sob sua coordenação</h2>
            <p>
                Soma dos financiamentos dos projetos atualmente coordenados pelo pesquisador,
                incluindo projetos concluídos.
            </p>
            <p class="texto-secundario">
                O filtro de situação de projeto acima também se aplica a este relatório.
                Participações em projetos não atribuem verba; não há rateio nem histórico de coordenação.
                Todos os pesquisadores cadastrados são exibidos, inclusive os que estão em preparação.
            </p>

            <p class="resultado">
                Total dos pesquisadores exibidos:
                <asp:Literal ID="litTotalVerbaPesquisadores" runat="server" Mode="Encode" />
            </p>

            <div class="tabela-rolagem">
                <asp:Repeater ID="rptVerbaPesquisadores" runat="server" OnItemDataBound="rptVerbaPesquisadores_ItemDataBound">
                    <HeaderTemplate>
                        <table class="tabela-manutencao">
                            <thead>
                                <tr>
                                    <th scope="col">Pesquisador</th>
                                    <th scope="col">Projetos coordenados</th>
                                    <th scope="col">Com financiamento</th>
                                    <th scope="col">Total captado</th>
                                    <th scope="col">Projetos</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <strong><%#: Eval("Nome") %></strong>
                                <br />
                                <span class="texto-secundario"><%#: DescreverPublicacaoPesquisador((VerbaPesquisadorRelatorio)Container.DataItem) %></span>
                            </td>
                            <td><%#: Eval("QuantidadeProjetosCoordenados") %></td>
                            <td><%#: Eval("QuantidadeProjetosComFinanciamento") %></td>
                            <td><%#: FormatarTotalVerbaPesquisador((VerbaPesquisadorRelatorio)Container.DataItem) %></td>
                            <td>
                                <asp:Repeater ID="rptProjetosCoordenados" runat="server">
                                    <ItemTemplate>
                                        <div>
                                            <asp:HyperLink ID="lnkProjetoCoordenado" runat="server" CssClass="link-acao"
                                                NavigateUrl='<%# "~/Manutencao/ProjetoForm.aspx?id=" + Eval("Id") %>'><%#: Eval("Titulo") %></asp:HyperLink>
                                        </div>
                                    </ItemTemplate>
                                    <EmptyDataTemplate>
                                        <span class="texto-secundario">Nenhum projeto coordenado</span>
                                    </EmptyDataTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>

            <asp:Panel ID="pnlVazioVerbaPesquisadores" runat="server" Visible="false" CssClass="estado-vazio">
                <p><asp:Literal ID="litTextoVazioVerbaPesquisadores" runat="server" Mode="Encode" /></p>
            </asp:Panel>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlRelatorioDestaques" runat="server">
        <section aria-labelledby="destaques-relatorio-titulo">
            <h2 id="destaques-relatorio-titulo">Artigos de destaque por membro</h2>
            <p>Selecione um membro publicado para consultar seus cinco destaques.</p>

            <div class="filtros">
                <div class="campo-grupo">
                    <label for="<%= ddlMembro.ClientID %>">Membro publicado</label>
                    <asp:DropDownList ID="ddlMembro" runat="server" CssClass="selecao" />
                </div>
                <asp:Button ID="btnVerDestaques" runat="server" Text="Ver destaques" CssClass="botao" OnClick="btnVerDestaques_Click" CausesValidation="false" />
            </div>

            <asp:Panel ID="pnlAvisoDestaques" runat="server" Visible="false" CssClass="aviso" role="status">
                <p><asp:Literal ID="litAvisoDestaques" runat="server" Mode="Encode" /></p>
            </asp:Panel>

            <asp:Panel ID="pnlDestaques" runat="server" Visible="false">
                <h3><asp:Literal ID="litMembroNome" runat="server" Mode="Encode" /></h3>
                <p>
                    <asp:Literal ID="litMembroTipo" runat="server" Mode="Encode" />
                    <span class="texto-secundario">(<asp:Literal ID="litMembroDestaques" runat="server" Mode="Encode" /> destaques)</span>
                </p>
                <p><asp:HyperLink ID="lnkPerfil" runat="server" CssClass="link-acao">Abrir perfil público</asp:HyperLink></p>

                <asp:Repeater ID="rptDestaques" runat="server" OnItemDataBound="rptDestaques_ItemDataBound">
                    <HeaderTemplate>
                        <ol class="lista-artigos">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li>
                            <h3><%#: Eval("Titulo") %></h3>
                            <p><%#: Eval("Veiculo") %> — <%#: Eval("Ano") %></p>
                            <asp:HyperLink ID="lnkDestaque" runat="server" CssClass="link-acao">Acessar artigo</asp:HyperLink>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ol>
                    </FooterTemplate>
                </asp:Repeater>
            </asp:Panel>

            <asp:Panel ID="pnlDestaquesInconsistente" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
                <h3><asp:Literal ID="litMembroInconsistenteNome" runat="server" Mode="Encode" /></h3>
                <p><asp:Literal ID="litMembroInconsistenteTipo" runat="server" Mode="Encode" /></p>
                <p><asp:Literal ID="litMensagemInconsistente" runat="server" Mode="Encode" /></p>
                <p><asp:HyperLink ID="lnkCorrigirPerfil" runat="server" CssClass="link-acao" NavigateUrl="~/Manutencao/Membros.aspx">Corrigir os destaques na manutenção</asp:HyperLink></p>
            </asp:Panel>
        </section>
    </asp:Panel>
</asp:Content>

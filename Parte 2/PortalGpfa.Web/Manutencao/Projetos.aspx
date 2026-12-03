<%@ Page Title="Manutenção de projetos — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Projetos.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaManutencaoProjetos" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1>Projetos</h1>
        <p>Coordenação, participantes, estudantes e financiamentos dos projetos do grupo.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <div class="filtros" role="search">
        <div class="campo-grupo">
            <label for="<%= txtBusca.ClientID %>">Buscar por título, descrição ou coordenador</label>
            <asp:TextBox ID="txtBusca" runat="server" CssClass="campo" MaxLength="120" />
        </div>
        <div class="campo-grupo">
            <label for="<%= ddlSituacao.ClientID %>">Situação</label>
            <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="selecao">
                <asp:ListItem Value="" Text="Todas" />
                <asp:ListItem Value="EmAndamento" Text="Em andamento" />
                <asp:ListItem Value="Concluido" Text="Concluído" />
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="botao" OnClick="btnFiltrar_Click" CausesValidation="false" />
        <asp:HyperLink ID="lnkNovo" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/ProjetoForm.aspx">Novo projeto</asp:HyperLink>
    </div>

    <p class="resultado"><asp:Literal ID="litResultado" runat="server" Mode="Encode" /></p>

    <div class="tabela-rolagem">
        <asp:Repeater ID="rptProjetos" runat="server" OnItemCommand="rptProjetos_ItemCommand">
            <HeaderTemplate>
                <table class="tabela-manutencao">
                    <thead>
                        <tr>
                            <th scope="col">Projeto</th>
                            <th scope="col">Situação</th>
                            <th scope="col">Coordenação</th>
                            <th scope="col">Equipe</th>
                            <th scope="col">Financiamento</th>
                            <th scope="col">Ações</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <strong><%#: Eval("Titulo") %></strong>
                        <div class="texto-secundario"><%#: Eval("Descricao") %></div>
                    </td>
                    <td><%#: DescreverSituacao((ProjetoManutencao)Container.DataItem) %></td>
                    <td><%#: Eval("CoordenadorNome") %></td>
                    <td>
                        <%#: Eval("QuantidadeParticipantes") %> participante(s)<br />
                        <%#: Eval("QuantidadeEstudantes") %> estudante(s)
                    </td>
                    <td><%#: FormatarTotal((ProjetoManutencao)Container.DataItem) %></td>
                    <td class="acoes-tabela">
                        <asp:HyperLink ID="lnkEditar" runat="server" CssClass="link-acao" NavigateUrl='<%# "~/Manutencao/ProjetoForm.aspx?id=" + Eval("Id") %>'>Editar</asp:HyperLink>
                        <asp:LinkButton ID="btnExcluir" runat="server" CssClass="link-acao" CommandName="Excluir" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" OnClientClick="return confirm('Excluir este projeto? A operação será bloqueada se houver participantes, estudantes ou financiamentos.');">Excluir</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <asp:Panel ID="pnlVazio" runat="server" Visible="false" CssClass="estado-vazio">
        <h2><asp:Literal ID="litTituloVazio" runat="server" Mode="Encode" /></h2>
        <p><asp:Literal ID="litTextoVazio" runat="server" Mode="Encode" /></p>
    </asp:Panel>
</asp:Content>

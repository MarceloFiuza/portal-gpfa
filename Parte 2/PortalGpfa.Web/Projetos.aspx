<%@ Page Title="Projetos — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Projetos.aspx.cs" Inherits="PortalGpfa.Web.PaginaProjetos" %>
<%@ Import Namespace="PortalGpfa.Web" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <h1>Projetos</h1>
        <p>Projetos de pesquisa do GPFA em andamento e concluídos.</p>
        <p class="nota-dados">Todos os projetos, valores e participantes desta demonstração são fictícios.</p>
    </header>

    <div class="filtros" role="search">
        <div class="campo-grupo">
            <label for="<%= txtBusca.ClientID %>">Buscar por título ou descrição</label>
            <asp:TextBox ID="txtBusca" runat="server" CssClass="campo" MaxLength="120" />
        </div>
        <div class="campo-grupo">
            <label for="<%= ddlSituacao.ClientID %>">Situação</label>
            <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="selecao">
                <asp:ListItem Value="" Text="Todas as situações" />
                <asp:ListItem Value="EmAndamento" Text="Em andamento" />
                <asp:ListItem Value="Concluido" Text="Concluído" />
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="botao" OnClick="btnFiltrar_Click" CausesValidation="false" />
    </div>
    <p class="resultado"><asp:Literal ID="litResultado" runat="server" Mode="Encode" /></p>

    <div class="grade-projetos">
        <asp:Repeater ID="rptProjetos" runat="server">
            <ItemTemplate>
                <article class="cartao-projeto">
                    <p class="etiqueta-situacao"><%#: Rotulos.SituacaoProjeto(((Projeto)Container.DataItem).Situacao) %></p>
                    <h2>
                        <asp:HyperLink ID="lnkDetalhe" runat="server" NavigateUrl='<%# "~/ProjetoDetalhe.aspx?id=" + Eval("Id") %>'><%#: Eval("Titulo") %></asp:HyperLink>
                    </h2>
                    <p class="descricao-cartao"><%#: Eval("Descricao") %></p>
                    <p>
                        <asp:HyperLink ID="lnkAbrir" runat="server" CssClass="link-acao" NavigateUrl='<%# "~/ProjetoDetalhe.aspx?id=" + Eval("Id") %>' aria-label='<%#: "Ver detalhes do projeto " + Eval("Titulo") %>'>Ver detalhes</asp:HyperLink>
                    </p>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Panel ID="pnlVazio" runat="server" Visible="false" CssClass="estado-vazio">
        <h2><asp:Literal ID="litTituloVazio" runat="server" Mode="Encode" /></h2>
        <p><asp:Literal ID="litTextoVazio" runat="server" Mode="Encode" /></p>
    </asp:Panel>
</asp:Content>

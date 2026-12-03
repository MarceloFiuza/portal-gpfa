<%@ Page Title="Manutenção de membros — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Membros.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaManutencaoMembros" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1>Membros</h1>
        <p>Pesquisadores, estudantes e técnicos, com estado de publicação e acesso aos destaques.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <div class="filtros" role="search">
        <div class="campo-grupo">
            <label for="<%= txtBusca.ClientID %>">Buscar por nome, formação ou tipo</label>
            <asp:TextBox ID="txtBusca" runat="server" CssClass="campo" MaxLength="100" />
        </div>
        <div class="campo-grupo">
            <label for="<%= ddlStatus.ClientID %>">Estado</label>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="selecao">
                <asp:ListItem Value="" Text="Todos" />
                <asp:ListItem Value="Publicado" Text="Publicados" />
                <asp:ListItem Value="Preparacao" Text="Em preparação" />
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="botao" OnClick="btnFiltrar_Click" CausesValidation="false" />
        <asp:HyperLink ID="lnkNovo" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/MembroForm.aspx">Novo membro</asp:HyperLink>
    </div>

    <p class="resultado"><asp:Literal ID="litResultado" runat="server" Mode="Encode" /></p>

    <div class="tabela-rolagem">
        <asp:Repeater ID="rptMembros" runat="server" OnItemCommand="rptMembros_ItemCommand">
            <HeaderTemplate>
                <table class="tabela-manutencao">
                    <thead>
                        <tr>
                            <th scope="col">Membro</th>
                            <th scope="col">Tipo</th>
                            <th scope="col">Estado</th>
                            <th scope="col">Destaques</th>
                            <th scope="col">Ações</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <strong><%#: Eval("Nome") %></strong>
                        <div class="texto-secundario"><%#: Eval("Formacao") %></div>
                    </td>
                    <td><%#: DescreverTipo((MembroManutencao)Container.DataItem) %></td>
                    <td><span class='<%# ClasseStatus((MembroManutencao)Container.DataItem) %>'><%#: DescreverStatus((MembroManutencao)Container.DataItem) %></span></td>
                    <td><%#: Eval("QuantidadeDestaques") %> de 5</td>
                    <td class="acoes-tabela">
                        <asp:HyperLink ID="lnkEditar" runat="server" CssClass="link-acao" NavigateUrl='<%# "~/Manutencao/MembroForm.aspx?id=" + Eval("Id") %>'>Editar</asp:HyperLink>
                        <asp:HyperLink ID="lnkDestaques" runat="server" CssClass="link-acao" NavigateUrl='<%# "~/Manutencao/Destaques.aspx?membroId=" + Eval("Id") %>'>Destaques</asp:HyperLink>
                        <asp:LinkButton ID="btnPublicar" runat="server" CssClass="link-acao" CommandName="Publicar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" Visible='<%# !(bool)Eval("Publicado") %>'>Publicar</asp:LinkButton>
                        <asp:LinkButton ID="btnDespublicar" runat="server" CssClass="link-acao" CommandName="Despublicar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" Visible='<%# (bool)Eval("Publicado") %>'>Despublicar</asp:LinkButton>
                        <asp:LinkButton ID="btnExcluir" runat="server" CssClass="link-acao" CommandName="Excluir" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" OnClientClick="return confirm('Excluir este membro? A operação será bloqueada se houver vínculos.');">Excluir</asp:LinkButton>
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

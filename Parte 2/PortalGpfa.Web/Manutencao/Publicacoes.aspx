<%@ Page Title="Manutenção de publicações — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Publicacoes.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaManutencaoPublicacoes" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1>Publicações</h1>
        <p>Cadastre publicações, mantenha seus autores e proteja os destaques vinculados aos perfis.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <div class="filtros" role="search">
        <div class="campo-grupo">
            <label for="<%= txtBusca.ClientID %>">Buscar por título, veículo ou autor</label>
            <asp:TextBox ID="txtBusca" runat="server" CssClass="campo" MaxLength="120" />
        </div>
        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="botao" OnClick="btnFiltrar_Click" CausesValidation="false" />
        <asp:HyperLink ID="lnkNova" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/PublicacaoForm.aspx">Nova publicação</asp:HyperLink>
    </div>

    <p class="resultado"><asp:Literal ID="litResultado" runat="server" Mode="Encode" /></p>

    <div class="tabela-rolagem">
        <asp:Repeater ID="rptPublicacoes" runat="server" OnItemCommand="rptPublicacoes_ItemCommand">
            <HeaderTemplate>
                <table class="tabela-manutencao">
                    <thead>
                        <tr>
                            <th scope="col">Publicação</th>
                            <th scope="col">Autores</th>
                            <th scope="col">Destaques</th>
                            <th scope="col">Ações</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <strong><%#: Eval("Titulo") %></strong>
                        <div class="texto-secundario"><%#: Eval("Veiculo") %> — <%#: Eval("Ano") %></div>
                    </td>
                    <td><%#: DescreverAutores((PublicacaoManutencao)Container.DataItem) %></td>
                    <td><%#: Eval("QuantidadeDestaques") %></td>
                    <td class="acoes-tabela">
                        <asp:HyperLink ID="lnkEditar" runat="server" CssClass="link-acao" NavigateUrl='<%# "~/Manutencao/PublicacaoForm.aspx?id=" + Eval("Id") %>'>Editar</asp:HyperLink>
                        <asp:LinkButton ID="btnExcluir" runat="server" CssClass="link-acao" CommandName="Excluir" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" OnClientClick="return confirm('Excluir esta publicação? A operação será bloqueada se ela estiver destacada.');">Excluir</asp:LinkButton>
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

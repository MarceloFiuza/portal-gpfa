<%@ Page Title="Publicação — Manutenção — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PublicacaoForm.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaPublicacaoFormulario" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1><asp:Literal ID="litTituloFormulario" runat="server" Mode="Encode" /></h1>
        <p>Informe os dados da publicação e selecione um ou mais autores cadastrados.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:Panel ID="pnlFormulario" runat="server">
        <div class="formulario">
            <div class="campo-grupo">
                <label for="<%= txtTitulo.ClientID %>">Título</label>
                <asp:TextBox ID="txtTitulo" runat="server" CssClass="campo" MaxLength="300" />
            </div>

            <div class="grade-formulario">
                <div class="campo-grupo">
                    <label for="<%= txtVeiculo.ClientID %>">Veículo</label>
                    <asp:TextBox ID="txtVeiculo" runat="server" CssClass="campo" MaxLength="200" />
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtAno.ClientID %>">Ano</label>
                    <asp:TextBox ID="txtAno" runat="server" CssClass="campo" MaxLength="4" />
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtLink.ClientID %>">Link de acesso (http/https)</label>
                    <asp:TextBox ID="txtLink" runat="server" CssClass="campo" MaxLength="400" />
                </div>
            </div>

            <div class="campo-grupo">
                <label>Autores</label>
                <asp:CheckBoxList ID="chkAutores" runat="server" RepeatLayout="UnorderedList" CssClass="lista-checkbox" DataTextField="Nome" DataValueField="Id" />
            </div>

            <div class="acoes">
                <asp:Button ID="btnSalvar" runat="server" Text="Salvar publicação" CssClass="botao" OnClick="btnSalvar_Click" />
                <asp:HyperLink ID="lnkCancelar" runat="server" CssClass="botao botao-secundario" NavigateUrl="~/Manutencao/Publicacoes.aspx">Cancelar</asp:HyperLink>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

<%@ Page Title="Destaques — Manutenção — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Destaques.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaDestaques" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1>Destaques de <asp:Literal ID="litNome" runat="server" Mode="Encode" /></h1>
        <p>
            Selecione exatamente cinco publicações de autoria do membro. O perfil publicado
            precisa manter as cinco escolhas em todas as consultas públicas.
        </p>
        <p class="nota-dados">
            Estado atual: <strong><asp:Literal ID="litStatus" runat="server" Mode="Encode" /></strong>.
            Destaques selecionados: <strong><asp:Literal ID="litQuantidade" runat="server" Mode="Encode" /></strong>.
        </p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:Panel ID="pnlFormulario" runat="server">
        <div class="formulario">
            <asp:Panel ID="pnlSemPublicacoes" runat="server" Visible="false" CssClass="estado-vazio">
                <h2>Nenhuma publicação de autoria deste membro</h2>
                <p>
                    Cadastre uma publicação e inclua este membro como autor antes de escolher os destaques.
                    <asp:HyperLink ID="lnkNovaPublicacao" runat="server" NavigateUrl="~/Manutencao/PublicacaoForm.aspx">Cadastrar publicação</asp:HyperLink>.
                </p>
            </asp:Panel>

            <div class="campo-grupo">
                <label>Publicações de autoria do membro</label>
                <asp:CheckBoxList ID="chkPublicacoes" runat="server" RepeatLayout="UnorderedList" CssClass="lista-checkbox" />
            </div>

            <div class="acoes">
                <asp:Button ID="btnSalvar" runat="server" Text="Salvar destaques" CssClass="botao botao-secundario" OnClick="btnSalvar_Click" />
                <asp:Button ID="btnSalvarPublicar" runat="server" Text="Salvar e publicar perfil" CssClass="botao" OnClick="btnSalvarPublicar_Click" />
                <asp:Button ID="btnLimpar" runat="server" Text="Limpar destaques" CssClass="botao botao-secundario" OnClick="btnLimpar_Click" OnClientClick="return confirm('Limpar todos os destaques deste membro? O perfil ficará em preparação.');" />
                <asp:HyperLink ID="lnkVoltar" runat="server" CssClass="botao botao-secundario" NavigateUrl="~/Manutencao/Membros.aspx">Voltar aos membros</asp:HyperLink>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

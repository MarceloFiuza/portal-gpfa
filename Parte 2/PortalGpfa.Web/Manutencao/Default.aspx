<%@ Page Title="Manutenção — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaManutencaoInicial" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1>Manutenção do portal</h1>
        <p>
            Cadastre membros em preparação, mantenha publicações e autoria, selecione os cinco
            destaques e publique o perfil quando todas as regras estiverem atendidas.
        </p>
        <p class="nota-dados">
            Área destinada à demonstração acadêmica local. Não há autenticação nem controle de acesso.
        </p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <div class="cartoes">
        <article class="cartao">
            <h2>Membros</h2>
            <p>
                <strong><asp:Literal ID="litMembros" runat="server" Mode="Encode" /></strong> cadastrados,
                <strong><asp:Literal ID="litPublicados" runat="server" Mode="Encode" /></strong> publicados e
                <strong><asp:Literal ID="litPreparacao" runat="server" Mode="Encode" /></strong> em preparação.
            </p>
            <p><asp:HyperLink ID="lnkMembros" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/Membros.aspx">Gerenciar membros</asp:HyperLink></p>
        </article>

        <article class="cartao">
            <h2>Publicações</h2>
            <p>
                <strong><asp:Literal ID="litPublicacoes" runat="server" Mode="Encode" /></strong> publicações
                cadastradas, com autoria e proteção dos destaques.
            </p>
            <p><asp:HyperLink ID="lnkPublicacoes" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/Publicacoes.aspx">Gerenciar publicações</asp:HyperLink></p>
        </article>

        <article class="cartao">
            <h2>Projetos</h2>
            <p>
                <strong><asp:Literal ID="litProjetos" runat="server" Mode="Encode" /></strong> projetos
                cadastrados, com coordenação, equipe, estudantes e financiamentos.
            </p>
            <p><asp:HyperLink ID="lnkProjetos" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/Projetos.aspx">Gerenciar projetos</asp:HyperLink></p>
        </article>

        <article class="cartao">
            <h2>Relatórios</h2>
            <p>Financiamento por projeto e os cinco artigos de destaque de cada membro publicado.</p>
            <p><asp:HyperLink ID="lnkRelatorios" runat="server" CssClass="botao" NavigateUrl="~/Manutencao/Relatorios.aspx">Abrir relatórios</asp:HyperLink></p>
        </article>
    </div>

    <section class="aviso" aria-labelledby="fluxo-titulo">
        <h2 id="fluxo-titulo">Fluxo recomendado</h2>
        <ol>
            <li>Crie o membro em preparação. Estudantes já precisam de projeto e orientação coerentes.</li>
            <li>Cadastre as publicações e informe um ou mais autores.</li>
            <li>Abra os destaques do membro e selecione exatamente cinco publicações de autoria dele.</li>
            <li>Publique o perfil somente quando as cinco escolhas e os vínculos acadêmicos estiverem válidos.</li>
        </ol>
    </section>
</asp:Content>

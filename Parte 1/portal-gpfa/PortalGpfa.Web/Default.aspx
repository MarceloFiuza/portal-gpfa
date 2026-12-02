<%@ Page Title="Início — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PortalGpfa.Web.PaginaInicial" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <section class="destaque" aria-labelledby="titulo-portal">
        <p class="rotulo">Programação Web — Parte 1 · Vitrine em memória</p>
        <h1 id="titulo-portal">Ciência que conecta pessoas, projetos e descobertas.</h1>
        <p class="chamada">
            O Portal GPFA reúne a trajetória dos integrantes, os projetos de pesquisa e as relações
            acadêmicas do Grupo de Pesquisa sobre Formigas Atômicas.
        </p>
        <p>
            Esta é a primeira versão do portal: navegação, perfis e portfólio funcionam com dados
            fictícios mantidos na sessão do servidor, antes da integração com o banco relacional.
        </p>
        <div class="acoes">
            <asp:HyperLink ID="lnkMembros" runat="server" CssClass="botao" NavigateUrl="~/Membros.aspx">Conheça os membros</asp:HyperLink>
            <asp:HyperLink ID="lnkProjetos" runat="server" CssClass="botao botao-secundario" NavigateUrl="~/Projetos.aspx">Explore os projetos</asp:HyperLink>
        </div>
    </section>

    <section class="faixa-indicadores" aria-label="Indicadores do grupo">
        <div class="indicadores">
            <div class="indicador"><span>Membros</span><strong><asp:Literal ID="litTotalMembros" runat="server" /></strong></div>
            <div class="indicador"><span>Projetos</span><strong><asp:Literal ID="litTotalProjetos" runat="server" /></strong></div>
            <div class="indicador"><span>Em andamento</span><strong><asp:Literal ID="litProjetosAndamento" runat="server" /></strong></div>
            <div class="indicador"><span>Verba captada</span><strong><asp:Literal ID="litTotalVerba" runat="server" /></strong></div>
        </div>
    </section>

    <section aria-labelledby="sobre-titulo">
        <h2 id="sobre-titulo">Um portal, três pilares</h2>
        <div class="cartoes">
            <article class="cartao">
                <h3>Pessoas</h3>
                <p>Pesquisadores, estudantes e técnicos com formação, biografia, links científicos e cinco artigos de destaque.</p>
            </article>
            <article class="cartao">
                <h3>Projetos</h3>
                <p>Projetos em andamento e concluídos, com situação, financiamento, coordenação e equipe participante.</p>
            </article>
            <article class="cartao">
                <h3>Relações acadêmicas</h3>
                <p>Orientações atuais e passadas, coorientações internas e externas e vínculos entre estudantes e projetos.</p>
            </article>
        </div>
    </section>

    <section class="painel-ciclo" aria-labelledby="ciclo-titulo">
        <h2 id="ciclo-titulo">Ciclo de vida, postback e Session</h2>
        <p>
            Os números abaixo são lidos do estado mantido na <strong>Session</strong>. O botão de
            postback incrementa um valor no <strong>ViewState</strong>; o segundo botão descarta o
            estado da sessão e força a recriação da carga fictícia.
        </p>
        <div class="ciclo-grade">
            <div class="ciclo-item"><span>IsPostBack</span><strong><asp:Literal ID="litIsPostBack" runat="server" Mode="Encode" /></strong></div>
            <div class="ciclo-item"><span>Cliques (ViewState)</span><strong><asp:Literal ID="litCliques" runat="server" Mode="Encode" /></strong></div>
            <div class="ciclo-item"><span>Membros na Session</span><strong><asp:Literal ID="litMembrosSessao" runat="server" Mode="Encode" /></strong></div>
            <div class="ciclo-item"><span>Projetos na Session</span><strong><asp:Literal ID="litProjetosSessao" runat="server" Mode="Encode" /></strong></div>
        </div>
        <asp:Button ID="btnIncrementar" runat="server" Text="Executar postback" CssClass="botao" OnClick="btnIncrementar_Click" CausesValidation="false" />
        <asp:Button ID="btnRecarregar" runat="server" Text="Recriar dados da sessão" CssClass="botao botao-secundario" OnClick="btnRecarregar_Click" CausesValidation="false" />
    </section>

    <section class="aviso" aria-labelledby="etapa-titulo">
        <h2 id="etapa-titulo">Demonstração em memória</h2>
        <p>
            O diretório, os perfis e os projetos usam dados fictícios mantidos na sessão do servidor,
            isolados por navegador. O estado é recriado quando a sessão expira ou o servidor reinicia.
            Nenhum perfil, artigo, projeto ou valor deve ser interpretado como informação real.
        </p>
    </section>
</asp:Content>

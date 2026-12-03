<%@ Page Title="Membro — Manutenção — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MembroForm.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaMembroFormulario" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1><asp:Literal ID="litTituloFormulario" runat="server" Mode="Encode" /></h1>
        <p>Preencha os dados do perfil, os vínculos acadêmicos e o estado de publicação.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:Panel ID="pnlFormulario" runat="server">
        <div class="formulario">
            <div class="grade-formulario">
                <div class="campo-grupo">
                    <label for="<%= ddlTipo.ClientID %>">Tipo de membro</label>
                    <asp:DropDownList ID="ddlTipo" runat="server" CssClass="selecao" AutoPostBack="true" OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged">
                        <asp:ListItem Value="P" Text="Pesquisador" />
                        <asp:ListItem Value="E" Text="Estudante" />
                        <asp:ListItem Value="T" Text="Técnico" />
                    </asp:DropDownList>
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtNome.ClientID %>">Nome completo</label>
                    <asp:TextBox ID="txtNome" runat="server" CssClass="campo" MaxLength="150" />
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtFormacao.ClientID %>">Formação acadêmica</label>
                    <asp:TextBox ID="txtFormacao" runat="server" CssClass="campo" MaxLength="200" />
                </div>
            </div>

            <div class="campo-grupo">
                <label for="<%= txtBiografia.ClientID %>">Biografia</label>
                <asp:TextBox ID="txtBiografia" runat="server" CssClass="campo" TextMode="MultiLine" Rows="4" MaxLength="1000" />
            </div>

            <div class="campo-grupo">
                <label for="<%= txtPretensoes.ClientID %>">Pretensões de pesquisa</label>
                <asp:TextBox ID="txtPretensoes" runat="server" CssClass="campo" TextMode="MultiLine" Rows="3" MaxLength="1000" />
            </div>

            <div class="grade-formulario">
                <div class="campo-grupo">
                    <label for="<%= txtFotoUrl.ClientID %>">Foto/avatar (caminho ~/ ou URL http/https)</label>
                    <asp:TextBox ID="txtFotoUrl" runat="server" CssClass="campo" MaxLength="300" />
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtLattes.ClientID %>">Link Lattes</label>
                    <asp:TextBox ID="txtLattes" runat="server" CssClass="campo" MaxLength="300" />
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtOrcid.ClientID %>">Link ORCID</label>
                    <asp:TextBox ID="txtOrcid" runat="server" CssClass="campo" MaxLength="300" />
                </div>
                <div class="campo-grupo">
                    <label for="<%= txtScholar.ClientID %>">Link Google Scholar</label>
                    <asp:TextBox ID="txtScholar" runat="server" CssClass="campo" MaxLength="300" />
                </div>
            </div>

            <asp:Panel ID="pnlEstudante" runat="server" Visible="false">
                <h2>Dados do estudante</h2>
                <p class="nota-dados">
                    Estudantes precisam de ao menos um projeto e de orientação coerente com a situação.
                    O estudante ativo deve ter uma orientação principal atual; o concluído mantém o histórico sem orientação atual.
                </p>

                <div class="grade-formulario">
                    <div class="campo-grupo">
                        <label for="<%= ddlNivel.ClientID %>">Nível</label>
                        <asp:DropDownList ID="ddlNivel" runat="server" CssClass="selecao">
                            <asp:ListItem Value="Graduacao" Text="Graduação" />
                            <asp:ListItem Value="PosGraduacao" Text="Pós-graduação" />
                        </asp:DropDownList>
                    </div>
                    <div class="campo-grupo">
                        <label for="<%= ddlSituacao.ClientID %>">Situação</label>
                        <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="selecao" AutoPostBack="true" OnSelectedIndexChanged="ddlSituacao_SelectedIndexChanged">
                            <asp:ListItem Value="Ativo" Text="Ativo" />
                            <asp:ListItem Value="Concluido" Text="Concluído" />
                        </asp:DropDownList>
                    </div>
                    <div class="campo-grupo checkbox-linha">
                        <asp:CheckBox ID="chkBolsista" runat="server" Text="Bolsista de iniciação científica" />
                    </div>
                </div>

                <div class="campo-grupo">
                    <label>Projetos vinculados</label>
                    <asp:CheckBoxList ID="chkProjetos" runat="server" RepeatLayout="UnorderedList" CssClass="lista-checkbox" DataTextField="Titulo" DataValueField="Id" />
                </div>

                <asp:Panel ID="pnlOrientadorAtual" runat="server">
                    <div class="campo-grupo">
                        <label for="<%= ddlOrientadorAtual.ClientID %>">Orientador principal atual</label>
                        <asp:DropDownList ID="ddlOrientadorAtual" runat="server" CssClass="selecao" DataTextField="Nome" DataValueField="Id" AppendDataBoundItems="true">
                            <asp:ListItem Value="" Text="Selecione um pesquisador publicado" />
                        </asp:DropDownList>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlOrientadorHistorico" runat="server" Visible="false">
                    <div class="campo-grupo">
                        <label for="<%= ddlOrientadorHistorico.ClientID %>">Acrescentar orientação ao histórico (opcional)</label>
                        <asp:DropDownList ID="ddlOrientadorHistorico" runat="server" CssClass="selecao" DataTextField="Nome" DataValueField="Id" AppendDataBoundItems="true">
                            <asp:ListItem Value="" Text="Não acrescentar" />
                        </asp:DropDownList>
                    </div>
                </asp:Panel>

                <div class="campo-grupo">
                    <label>Coorientadores internos</label>
                    <asp:CheckBoxList ID="chkCoorientadores" runat="server" RepeatLayout="UnorderedList" CssClass="lista-checkbox" DataTextField="Nome" DataValueField="Id" />
                </div>

                <div class="campo-grupo">
                    <label for="<%= txtCoorientadoresExternos.ClientID %>">Coorientadores externos (um por linha)</label>
                    <asp:TextBox ID="txtCoorientadoresExternos" runat="server" CssClass="campo" TextMode="MultiLine" Rows="3" MaxLength="1000" />
                </div>

                <section aria-labelledby="historico-orientacao-titulo">
                    <h3 id="historico-orientacao-titulo">Histórico de orientação</h3>
                    <asp:Repeater ID="rptOrientacoes" runat="server">
                        <HeaderTemplate>
                            <ul class="lista-relacoes">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li>
                                <%#: Eval("Nome") %>
                                <span class="etiqueta"><%#: DescreverOrientacao((OrientacaoManutencao)Container.DataItem) %></span>
                            </li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlSemOrientacoes" runat="server" Visible="false" CssClass="texto-vazio">
                        <p>Nenhuma orientação registrada.</p>
                    </asp:Panel>
                </section>
            </asp:Panel>

            <div class="acoes">
                <asp:Button ID="btnSalvar" runat="server" Text="Salvar membro" CssClass="botao" OnClick="btnSalvar_Click" />
                <asp:HyperLink ID="lnkCancelar" runat="server" CssClass="botao botao-secundario" NavigateUrl="~/Manutencao/Membros.aspx">Cancelar</asp:HyperLink>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

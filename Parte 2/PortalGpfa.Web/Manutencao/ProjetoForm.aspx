<%@ Page Title="Projeto — Manutenção — Portal GPFA" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProjetoForm.aspx.cs" Inherits="PortalGpfa.Web.Manutencao.PaginaProjetoFormulario" %>
<%@ Import Namespace="PortalGpfa.Web.Dominio" %>
<asp:Content ID="ConteudoPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <header class="cabecalho-pagina">
        <p class="rotulo">Manutenção acadêmica</p>
        <h1><asp:Literal ID="litTituloFormulario" runat="server" Mode="Encode" /></h1>
        <p>Dados do projeto, coordenação, participantes, estudantes e financiamentos.</p>
        <p class="nota-dados">Área local de demonstração, sem autenticação ou controle de acesso.</p>
    </header>

    <asp:Panel ID="pnlMensagem" runat="server" Visible="false" CssClass="mensagem mensagem-erro" role="alert">
        <asp:Literal ID="litMensagem" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:Panel ID="pnlFormulario" runat="server">
        <div class="formulario">
            <div class="campo-grupo">
                <label for="<%= txtTitulo.ClientID %>">Título</label>
                <asp:TextBox ID="txtTitulo" runat="server" CssClass="campo" MaxLength="200" />
            </div>

            <div class="campo-grupo">
                <label for="<%= txtDescricao.ClientID %>">Descrição</label>
                <asp:TextBox ID="txtDescricao" runat="server" CssClass="campo" TextMode="MultiLine" Rows="4" MaxLength="1000" />
            </div>

            <div class="grade-formulario">
                <div class="campo-grupo">
                    <label for="<%= ddlSituacao.ClientID %>">Situação</label>
                    <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="selecao">
                        <asp:ListItem Value="EmAndamento" Text="Em andamento" />
                        <asp:ListItem Value="Concluido" Text="Concluído" />
                    </asp:DropDownList>
                </div>
                <div class="campo-grupo">
                    <label for="<%= ddlCoordenador.ClientID %>">Coordenador (pesquisador publicado)</label>
                    <asp:DropDownList ID="ddlCoordenador" runat="server" CssClass="selecao" AutoPostBack="true" OnSelectedIndexChanged="ddlCoordenador_SelectedIndexChanged" DataTextField="Nome" DataValueField="Id" AppendDataBoundItems="true">
                        <asp:ListItem Value="" Text="Selecione um pesquisador" />
                    </asp:DropDownList>
                </div>
            </div>

            <asp:Panel ID="pnlAvisoCoordenador" runat="server" Visible="false" CssClass="aviso" role="status">
                <p><asp:Literal ID="litAvisoCoordenador" runat="server" Mode="Encode" /></p>
            </asp:Panel>

            <asp:Panel ID="pnlRemoverNovoCoordenador" runat="server" Visible="false">
                <div class="campo-grupo checkbox-linha">
                    <asp:CheckBox ID="chkRemoverNovoCoordenador" runat="server" Text="Remover o novo coordenador da lista de participantes" AutoPostBack="true" OnCheckedChanged="chkRemoverNovoCoordenador_CheckedChanged" />
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlIncluirCoordenadorAnterior" runat="server" Visible="false">
                <div class="campo-grupo checkbox-linha">
                    <asp:CheckBox ID="chkIncluirCoordenadorAnterior" runat="server" Text="Incluir o coordenador anterior como participante" />
                </div>
            </asp:Panel>

            <div class="campo-grupo">
                <label>Pesquisadores participantes</label>
                <asp:CheckBoxList ID="chkParticipantes" runat="server" RepeatLayout="UnorderedList" CssClass="lista-checkbox" DataTextField="Nome" DataValueField="Id" AutoPostBack="true" OnSelectedIndexChanged="chkParticipantes_SelectedIndexChanged" />
            </div>

            <div class="campo-grupo">
                <label>Estudantes vinculados</label>
                <asp:CheckBoxList ID="chkEstudantes" runat="server" RepeatLayout="UnorderedList" CssClass="lista-checkbox" DataTextField="Nome" DataValueField="Id" />
            </div>

            <div class="acoes">
                <asp:Button ID="btnSalvar" runat="server" Text="Salvar projeto" CssClass="botao" OnClick="btnSalvar_Click" />
                <asp:HyperLink ID="lnkCancelar" runat="server" CssClass="botao botao-secundario" NavigateUrl="~/Manutencao/Projetos.aspx">Voltar aos projetos</asp:HyperLink>
            </div>
        </div>

        <asp:Panel ID="pnlFinanciamentos" runat="server" Visible="false">
            <div class="formulario">
                <h2>Financiamentos</h2>
                <p class="nota-dados">
                    Total calculado a partir dos registros abaixo. Não há rateio por pesquisador neste bloco.
                </p>
                <p>
                    Total: <strong><asp:Literal ID="litTotalFinanciado" runat="server" Mode="Encode" /></strong>
                    <span class="texto-secundario">(<asp:Literal ID="litQuantidadeFinanciamentos" runat="server" Mode="Encode" /> registro(s))</span>
                </p>

                <div class="tabela-rolagem">
                    <asp:Repeater ID="rptFinanciamentos" runat="server" OnItemCommand="rptFinanciamentos_ItemCommand">
                        <HeaderTemplate>
                            <table class="tabela-manutencao">
                                <thead>
                                    <tr>
                                        <th scope="col">Fonte</th>
                                        <th scope="col">Valor</th>
                                        <th scope="col">Ações</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("Fonte") %></td>
                                <td><%#: FormatarValor((FinanciamentoManutencao)Container.DataItem) %></td>
                                <td class="acoes-tabela">
                                    <asp:LinkButton ID="btnEditarFinanciamento" runat="server" CssClass="link-acao" CommandName="Editar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false">Editar</asp:LinkButton>
                                    <asp:LinkButton ID="btnExcluirFinanciamento" runat="server" CssClass="link-acao" CommandName="Excluir" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" OnClientClick="return confirm('Excluir este financiamento?');">Excluir</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>

                <asp:Panel ID="pnlSemFinanciamentos" runat="server" Visible="false" CssClass="estado-vazio">
                    <p>Sem financiamento informado.</p>
                </asp:Panel>

                <h3><asp:Literal ID="litTituloFinanciamento" runat="server" Text="Novo financiamento" Mode="Encode" /></h3>
                <div class="grade-formulario">
                    <div class="campo-grupo">
                        <label for="<%= txtFonteFinanciamento.ClientID %>">Fonte financiadora</label>
                        <asp:TextBox ID="txtFonteFinanciamento" runat="server" CssClass="campo" MaxLength="120" />
                    </div>
                    <div class="campo-grupo">
                        <label for="<%= txtValorFinanciamento.ClientID %>">Valor em reais (pt-BR, ex.: 1.234,56)</label>
                        <asp:TextBox ID="txtValorFinanciamento" runat="server" CssClass="campo" MaxLength="30" />
                    </div>
                </div>
                <div class="acoes">
                    <asp:Button ID="btnSalvarFinanciamento" runat="server" Text="Salvar financiamento" CssClass="botao" OnClick="btnSalvarFinanciamento_Click" />
                    <asp:Button ID="btnCancelarFinanciamento" runat="server" Text="Cancelar edição" CssClass="botao botao-secundario" OnClick="btnCancelarFinanciamento_Click" CausesValidation="false" />
                </div>
            </div>
        </asp:Panel>
    </asp:Panel>
</asp:Content>

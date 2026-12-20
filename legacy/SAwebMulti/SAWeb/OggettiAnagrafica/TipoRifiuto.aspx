<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TipoRifiuto.aspx.vb" Inherits="SAWeb.TipoRifiuto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_TipoRifiuto%>" StileCentrale="true">
            <asp:UpdatePanel ID="UP_Tipo" runat="server">
                <ContentTemplate>
                    <Gec:GeSezione runat="server" ID="sz_generale" Descrizione="<%$ Resources:Common,ltl_InfoGenerali%>" UpdatePanelID="UP_Tipo">
                        <table>
                            <tr>
                                <td><b><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Codice%>" /></b></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Codice" runat="server" Columns="10" />
                                    <b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Ordine%>" /></b>
                                    <Gec:GeTextBox ID="txt_Ordine" runat="server" TipoCampo="Intero" Columns="2" />
                                </td>
                            </tr>
                            <tr>
                                <td><b><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Pericoloso%>" /></b></td>
                                <td><Gec:GeCheckBox ID="chk_Pericoloso" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><b><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_VisibileDaClo%>" /></b></td>
                                <td><Gec:GeCheckBox ID="chk_VisibileCLO" runat="server" /></td>
                            </tr>
                            <tr>
                                <td style="vertical-align:top"><b><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Descrizione%>" /></b></td>
                                <td><Gec:GeTextBox ID="txt_Descrizione" runat="server" TipoCampo="Memo" Columns="60" Rows="3" /></td>
                            </tr>
                        </table>
                    </Gec:GeSezione>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:UpdatePanel ID="UP_Salva" runat="server">
                <ContentTemplate>
                    <ul id="ul_Salva" class="Bottoni" style="width:100%;text-align:right">
                        <li style="padding-right:50px">
                            <Gec:GeLinkButton ID="cmd_Salva" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_Salva%>" SingoloClickContainer="ul_Salva" />
                        </li>
                    </ul>
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GePannello>
</asp:Content>

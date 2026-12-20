<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Dotazioni.aspx.vb" Inherits="SAWeb.Dotazioni" %>

<asp:Content id="Content1" contentplaceholderid="head" runat="server">
</asp:Content>

<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_Dotazioni%>" StileCentrale="true">

        <asp:UpdatePanel ID="UP_Dot" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="sz_generale" Descrizione="<%$ Resources:Common,ltl_Dotazione%>" CodiceSezione="Gen" UpdatePanelID="UP_Dot">
                    <table class="Modello">
                        <tr>
                            <td>
                                <table class="ModelloInModello">
                                    <tr>
                                        <td><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Codice%>" /></td>
                                        <td><Gec:GeTextBox ID="txt_Codice" runat="server" Obbligatorio="true" Columns="10" CampoDB="Codice"  AutoPostBack="true" OnTextChanged="ModificaDotazione" /></td>
                                    </tr>
                                    <tr>
                                        <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Dotazione%>" /></td>
                                        <td><Gec:GeTextBox ID="txt_dotazione" runat="server" Obbligatorio="true" Columns="40" CampoDB="Dotazione" AutoPostBack="true" OnTextChanged="ModificaDotazione" /></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel runat="server" ID="pnl_Salva">
            <ContentTemplate>
                <ul id="ul_Pulsanti" class="Bottoni" style="float:right;padding-right:50px">
                    <li><Gec:GeLinkButton ID="cmd_Salva" runat="server" OnClick="SalvaElemento" Text="<%$ Resources:Common,ltl_Salva%>" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_Salva%>" SingoloClickContainer="ul_Pulsanti" /></li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>

    </Gec:GePannello>
    
</asp:content>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="EntiNonConvenzionati.aspx.vb" Inherits="SAWeb.EntiNonConvenzionati" MasterPageFile="~/MasterPage.Master" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>

<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Resoconto chiamate commerciali" StileCentrale="true">
        <asp:UpdatePanel ID="UPdatepan" runat="server">
            <ContentTemplate>     
                <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="UPdatepan">
                    <table>
                        <tr>
                            <td>Regione</td>
                            <td><Gec:GeDropDownList ID="ddl_Regione" runat="server" AutoPostBack="true" /></td>
                            <td>Provincia</td>
                            <td><Gec:GeDropDownList ID="ddl_Provincia" runat="server" /></td>
                        </tr>
                        <tr>
                            <td>Commerciale/Regional</td>
                            <td colspan="3"><Gec:GeTextBox ID="txt_commerciale" runat="server" Columns="50"/></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />

        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
            <asp:UpdatePanel ID="up_Comando" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottone" class="Bottoni">
                        <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottone" /></li>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_stampa" />
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello> 
    
</asp:content>
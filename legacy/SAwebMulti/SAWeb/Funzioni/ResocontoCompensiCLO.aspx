<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ResocontoCompensiCLO.aspx.vb" Inherits="SAWeb.ResocontoCompensiCLO" MasterPageFile="~/MasterPage.Master" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Resoconto chiamate" StileCentrale="true">
        <asp:UpdatePanel ID="UPdatep" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="UPdatep">
                    <table>
                        <tr>
                            <th colspan="4"><asp:Literal runat="server" ID="ltr_titolo" /></th>
                        </tr>
                        <tr>
                            <td>Dalla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" /></td>
                            <td>Alla data:</td>
                            <td colspan="3"><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" /></td>
                         </tr>
                        <tr>
                            <td>Regione</td>
                            <td><Gec:GeDropDownList ID="ddl_Regione" runat="server" AutoPostBack="true" /></td>
                            <td>Provincia</td>
                            <td><Gec:GeDropDownList ID="ddl_Provincia" runat="server" AutoPostBack="true"/></td>
                            <td>Comune</td>
                            <td><Gec:GeDropDownList ID="ddl_Comune" runat="server" AutoPostBack="true"/></td>
                        </tr>
                    </table>
                </Gec:GeSezione>        
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />      
        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
            <asp:UpdatePanel ID="up_Comandi" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottoni" class="Bottoni">
                        <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                        <li><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></li>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_stampa" />
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>
   </Gec:GePannello>   
</asp:content>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ResocontoCompensiACI.aspx.vb" Inherits="SAWeb.ResocontoCompensiACI" MasterPageFile="~/MasterPage.Master" %>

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
                            <td><Gec:GeTextBox runat="server" id="txt_dallaData" Obbligatorio="true"  TipoCampo="DataBreve"/></td>
                            <td>Alla data:</td>
                            <td colspan="3"><Gec:GeTextBox runat="server" id="txt_allaData" Obbligatorio="true" TipoCampo="DataBreve" /></td>
                         </tr>
                        <tr>
                            <td colspan="4"><gec:gelabel runat="server" ID="ltr_messaggio" ForeColor="Red" Font-Bold="true"/></td>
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

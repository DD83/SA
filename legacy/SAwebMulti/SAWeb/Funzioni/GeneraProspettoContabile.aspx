<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GeneraProspettoContabile.aspx.vb" Inherits="SAWeb.GeneraProspettoContabile" %>

<asp:Content ContentPlaceHolderID="CPH_Centrale" runat="server">
        <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Statistiche interventi" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Prospetto Contabile:</b><br />
                        <table class="Modello">
                            <tr>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DataDal" runat="server" Obbligatorio="true" Columns="12" TipoCampo="DataBreve"/></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_DataAL" runat="server"  Obbligatorio="true" Columns="12" TipoCampo="DataBreve"/></td>
                            </tr>
                            <tr>
                            <td colspan="4"><gec:gelabel runat="server" ID="ltr_messaggio" ForeColor="Red" Font-Bold="true"/></td></tr>
                        </table>
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
            <asp:UpdatePanel ID="up_Comandi" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottoni" class="Bottoni">
                        <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Stampa report" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                        <%--<li><Gec:GeLinkButton id="cmd_exportSuExcel" runat="server" Text="Export dettagli su Excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="up_excel" /></li>--%>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_stampa" />
                    <%--<asp:PostBackTrigger ControlID="cmd_exportSuExcel" />--%>
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello>




    
<%--    <table class="Modello">
        <tr>
            <td><b>Prospetto Contabile:</b> dal</td>
            <td><Gec:GeTextBox ID="txt_DataDal" runat="server" TipoCampo="DataBreve"/></td>
            <td>al</td>
            <td>
                <Gec:GeTextBox ID="txt_DataAL" runat="server" TipoCampo="DataBreve"/>
                <Gec:GeLinkButton id="cmd_cerca" runat="server" Text="Cerca" ImageUrl="~/images/simboli/search.png"/>
            </td>
        </tr>
    </table>--%>
</asp:Content>
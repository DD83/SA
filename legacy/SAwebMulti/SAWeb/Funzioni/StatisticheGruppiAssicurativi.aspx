<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheGruppiAssicurativi.aspx.vb" Inherits="SAWeb.StatisticheGruppiAssicurativi" MasterPageFile="~/MasterPage.Master" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Statistiche Gruppi Assicurativi" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Criteri di selezione</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Periodo</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DallaData" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_AllaData" runat="server" TipoCampo="DataBreve" /></td>
                                <td><Gec:GeCheckBox ID="chk_MostraImporti" runat="server" Text="Mostra Importi" /></td>
                                
                             </tr>
                            <tr>
                                <td>Gruppo assicurativo</td>
                                <td colspan="4"><Gec:GeDropDownList ID="ddl_Gruppi" runat="server" /></td>
                                <td><Gec:GeCheckBox ID="chk_LiquidazioniPerCompetenza" runat="server" Text="Mostra liquidazioni per mese di competenza" /></td>
                             </tr>
                            <tr>
                                <td>Compagnia assicurativa</td>
                                <td colspan="4"><Gec:GeDropDownList ID="ddl_Assicurazioni" runat="server" /></td>
                                <td><Gec:GeCheckBox ID="chk_UsaTariffarioStandard" runat="server" Text="Usa tariffario standard" /></td>
                             </tr>
                           </table>             
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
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

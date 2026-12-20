<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheEntiGestori.aspx.vb" Inherits="SAWeb.StatisticheEntiGestori" MasterPageFile="~/MasterPage.Master" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Statistiche Enti Gestori" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Sinistro</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Ente Gestore</td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_gestore" runat="server" /></td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Stato pratica</td>
                                <td>&nbsp;</td>
                                <td><Gec:GeDropDownList ID="geaddl_StatoPratica" runat="server" CampoDB="Stato" /></td>
                                <td></td>
                                <td>Stato proforma&nbsp;</td>
                                <td><Gec:GeDropDownList ID="geaddl_StatoProforma" runat="server" CampoDB="Stato" /></td>
                            </tr>
                            <tr>
                                <td>Data Sinistro</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>             
                    </td>
                    <td style="vertical-align:top">
                        <b>Veicoli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>
                                    <Gec:GeCheckBox ID="geachk_ConVeicoli" Etichetta="Con Veicoli" runat="server" /><br />
                                    <Gec:GeCheckBox ID="geachk_SenzaVeicoli" Etichetta="Senza Veicoli" runat="server" /><br />
                                </td>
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

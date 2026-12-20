<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheCorpi.aspx.vb" Inherits="SAWeb.StatisticheCorpi" MasterPageFile="~/MasterPage.Master" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Elenco richiesta verbale" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Sinistro</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Data Sinistro</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                        </table>             
                    </td>
                    <td style="vertical-align:top">
                        <b>Corpo intervenuto</b><br />
                        <table class="ModelloInModelloBordo">
                           <tr>
                                <td>Denominazione</td>
                                <td><Gec:GeTextBox ID="txt_Corpo" runat="server"/></td>
                                <td><Gec:GeCheckBox ID ="chk_NascondiCorpiSenzaInterventi" runat="server" Text="Nascondi corpi senza interventi" /> </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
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

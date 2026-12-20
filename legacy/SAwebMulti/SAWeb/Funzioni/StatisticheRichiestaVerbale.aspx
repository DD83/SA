<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheRichiestaVerbale.aspx.vb" Inherits="SAWeb.StatisticheRichiestaVerbale" MasterPageFile="~/MasterPage.Master" %>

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
                                <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td>Comune</td><td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_Comune" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>
                             <tr>
                                <td>Stato proforma</td><td></td>
                                <td colspan="3"><Gec:GeDropDownList ID="ddl_StatoProforma" runat="server"  /></td>
                            </tr>
                        </table>             
                    </td>
                    <td style="vertical-align:top">
                        <b>Corpi intervenuti</b><br />
                        <table class="ModelloInModelloBordo">
                         <tr>
                                <td>Tipo autorità "Verbale Integrale"</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_TipoFornitore" runat="server"/></td>
                            </tr>
                           <tr>
                                <td>Autorità "Verbale Integrale"</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Verbalizzante" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align:top">
                        <b>Veicoli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td colspan="2"><Gec:GeCheckBox ID="Chk_RespCivile" runat="server" Text="Responsabilità Civile" /></td>
                            </tr>
                            <tr>
                                <td colspan="2"><Gec:GeCheckBox ID="Chk_NoRespCivile" runat="server" Text="Senza Responsabilità Civile" /></td>
                            </tr>
                            <tr>
                                <td colspan="2"><Gec:GeCheckBox ID="Chk_Infragruppo" runat="server" Text="Infra-gruppo" /></td>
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

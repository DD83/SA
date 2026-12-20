<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheProforme.aspx.vb" Inherits="SAWeb.StatisticheProforme" MasterPageFile="~/MasterPage.Master" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Statistiche Proforme" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td valign="top">
                        <b>Proforma</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Numero</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_numeroproforma" runat="server" MaxLength="10" Columns="11" TipoCampo="Testuale" /></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>Data</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="getxt_dataproformaDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_dataproformaAl" runat="server" TipoCampo="DataBreve" /></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>Stato</td>
                                <td></td>
                                <td colspan="4"><Gec:GeDropDownList ID="geaddl_StatoProforma" runat="server" CampoDB="Stato" /></td>
                            </tr>
                            <tr>
                                <td>Importo</td>
                                <td>da</td>
                                <td><Gec:GeTextBox ID="getxt_importoDa" runat="server" TipoCampo="Valuta" Columns="11" /></td>
                                <td>a</td>
                                <td><Gec:GeTextBox ID="getxt_importoA" runat="server" TipoCampo="Valuta" Columns="11" /></td>
                                <td></td>
                            </tr>
                        </table>               
                    </td>
                    <td valign="top">
                        <b>Pratica</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Numero</td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_NumeroPratica" runat="server" MaxLength="10" Columns="10" TipoCampo="Intero" /></td>
                            </tr>
                            <tr>
                                <td>Data Sinistro</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="getxt_datasinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_datasinistroAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td>Tipologia</td>
                                <td></td>
                                <td colspan="3"><Gec:GeDropDownList ID="geaddl_tipologia" runat="server"/></td>         
                            </tr>
                            <tr>
                                <td>Gestore</td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_gestore" runat="server" Width="160px" /></td>
                            </tr>
                            <tr>
                                <td>Aut. Chiamante</td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_Chiamante" runat="server" Width="160px" /></td>
                            </tr>
                        </table>             
                    </td>
                    <td valign="top">
                        <b>Veicoli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Targa</td>
                                <td><Gec:GeTextBox ID="GeTextBox_targa" runat="server" Columns="10"/></td>
                            </tr>
                            <tr>
                                <td>Telaio</td>
                                <td><Gec:GeTextBox ID="GeTextBox_telaio" runat="server" Columns="10" /></td>
                            </tr>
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
                <tr>
                    <td valign="top" colspan="2">   
                        <b>Localizzazione</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Regione</td>
                                <td><Gec:GeTextBox ID="getxt_regione" runat="server"/></td>
                                <td>Provincia</td>
                                <td><Gec:GeTextBox ID="getxt_provincia" runat="server"/></td>
                                <td>Comune</td>
                                <td><Gec:GeTextBox ID="getxt_comune" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <b>Fatture</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Numero Fattura</td>
                                <td><Gec:GeTextBox ID="getxt_numerofattura" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Data Fattura</td>
                                <td><Gec:GeTextBox ID="getxt_datafattura" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <b>Assicurazioni</b><br />
                        <table class="ModelloInModelloBordo">
                                <tr>
                                <td>Gruppo Assicurativo</td>
                                <td><Gec:GeTextBox ID="txt_gruppo" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Assicurazione</td>
                                <td><Gec:GeTextBox ID="getxt_assicurazione" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Assicurazione liquidatrice</td>
                                <td><Gec:GeTextBox ID="getxt_assicurazioneliquidato" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <b>CLO</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>C.L.O.</td>
                                <td><Gec:GeTextBox ID="getxt_CLO" runat="server" Columns="50"/></td>
                            </tr>
                        </table>
                    </td>
                    <td></td>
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

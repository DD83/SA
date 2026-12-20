<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatistichePratiche.aspx.vb" Inherits="SAWeb.StatistichePratiche" MasterPageFile="~/MasterPage.Master" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Statistiche Centrale Operativa" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Sinistro</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>N.ro pratica</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_NumeroPratica" runat="server" MaxLength="10" Columns="10" /></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>Stato</td>
                                <td></td>
                                <td><Gec:GeDropDownList ID="geaddl_StatoPratica" runat="server" CampoDB="Stato" /></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td><span title="Operatore di Centrale">Op. Centrale</span></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_operatore" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><span title="Data del sinistro">Data</span></td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td><span title="Data chiusura">Chiusura</span></td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="getxt_DataChiusuraDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_DataChiusuraAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                        </table>             
                        <br />
                        <b>CLO/Fornitori</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr style="padding-top:10px">
                                <td>C.L.O.</td>
                                <td><Gec:GeTextBox ID="getxt_CLO" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Fornitore Esterno</td>
                                <td><Gec:GeTextBox ID="getxt_FornitoreEsterno" runat="server"/></td>
                            </tr>
                        </table>
                        <br />
                        <b>Localizzazione</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Regione</td>
                                <td><Gec:GeTextBox ID="getxt_regione" runat="server" Columns="18"/></td>
                                <td>Provincia</td>
                                <td><Gec:GeTextBox ID="getxt_provincia" runat="server" Columns="18"/></td>
                            </tr>
                            <tr>
                                <td>Comune</td>
                                <td><Gec:GeTextBox ID="getxt_comune" runat="server" Columns="18"/></td>
                                <td>Circ.ne</td>
                                <td><Gec:GeTextBox ID="getxt_circoscrizione" runat="server" Columns="18"/></td>
                            </tr>
                            <tr>
                                <td>Gestore</td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_gestore" runat="server" Columns="18"/></td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align:top">
                        <b>Commerciali</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Commerciale</td>
                                <td><Gec:GeTextBox ID="getxt_Commerciale" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Regional</td>
                                <td><Gec:GeTextBox ID="getxt_referente" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Super Partes</td>
                                <td><Gec:GeTextBox ID="getxt_superpartes" runat="server"/></td>
                            </tr>
                             <tr>
                                <td>Ente Convenzionato</td>
                                <td><Gec:GeTextBox ID="getxt_enteconv" runat="server"/></td>
                            </tr>
                        </table>
                        <br />
                        <b>Corpi intervenuti</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td></td>
                                <td></td>
                                <td><b><i>Autorità</i></b></td>
                            </tr>
                            <tr>
                                <td>Chiamante</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Chiamante" runat="server"/></td>
                           </tr>
                           <tr>
                                <td>Modulo SA</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_ModuloSA" runat="server"/></td>
                           </tr>
                           <tr>
                                <td>Verbale Integrale</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Verbalizzante" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Richiesta Verbale</td>
                                <td>dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="Getxt_DataRichiestaVerbaleDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="Getxt_DataRichiestaVerbaleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataRichiestaVerbaleVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                            <tr>
                                <td>Acquisizione Mdulo</td>
                                <td>dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataAcquisizioneVerbaleVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                        </table>
                        <br />
                        <b>Dettagli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><Gec:GeSiNoForse ID="chk_ModuloFirmatoSulPosto2" Etichetta="Modulo Firmato Sul Posto" runat="server"/></td>
                            </tr>
                            <tr>
                                <td style="white-space:nowrap">
                                    Acquisizione Foto dal
                                    <Gec:GeTextBox ID="txt_DataAcquisizioneFotoDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="txt_DataAcquisizioneFotoAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataAcquisizioneFotoVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align:top">
                        <b>Veicoli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Con Veicoli</td>
                                <td><Gec:GeSiNoForse ID="chk_ConVeicoli" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Targa</td>
                                <td><Gec:GeTextBox ID="txt_targa" runat="server" Columns="8" /></td>
                            </tr>
                            <tr>
                                <td>Telaio</td>
                                <td><Gec:GeTextBox ID="txt_telaio" runat="server" Columns="8" /></td>
                            </tr>
                        </table>
                        <br />
                        <b>Natura Intervento</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>
                                    <Gec:GeCheckBox ID="chk_DM460" Etichetta="DM 460" runat="server"/><br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <b>Tipo incidente</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><Gec:GeRadioButtonList runat="server" id="rbl_TipoIncidente" CampoDB="IDTipoTariffarioTipoIncidente" RepeatDirection="Horizontal" /></td>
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

<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RapportiDiServizio.aspx.vb" Inherits="SAWeb.RapportiDiServizio" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Rapporti di Servizio" StileCentrale="true">
    <asp:UpdatePanel runat="server" ID="RepeaterContainer">
        <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
                <table class="Modello">
                    <tr>
                        <td style="vertical-align:top">
                            <b>Sinistro</b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td>N.ro pratica</td>
                                    <td></td>
                                    <td colspan="3"><Gec:GeTextBox ID="getxt_NumeroPratica" runat="server" CampoDB="Numero" MaxLength="10" Columns="10" /></td>
                                </tr>
                                <tr>
                                    <td>Stato</td>
                                    <td></td>
                                    <td colspan="3"><Gec:GeDropDownList ID="geaddl_StatoPratica" CampoDB="IDStato" runat="server" /></td>
                                </tr>
                                <tr>
                                    <td><span title="Stato Amministrativo">Stato Amm.vo</span></td>
                                    <td></td>
                                    <td colspan="3"><Gec:GeDropDownList ID="ddl_StatoAmministrativo" CampoDB="IDStatoAmministrativo" runat="server" /></td>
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
                                    <td>Richiesta Modulo</td>
                                    <td>dal</td>
                                    <td style="white-space:nowrap">
                                        <Gec:GeTextBox ID="txt_DataRichiestaVerbaleDal" runat="server" TipoCampo="DataBreve" />
                                        al
                                        <Gec:GeTextBox ID="txt_DataRichiestaVerbaleAl" runat="server" TipoCampo="DataBreve" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Acquisizione Modulo</td>
                                    <td>dal</td>
                                    <td style="white-space:nowrap">
                                        <Gec:GeTextBox ID="txt_DataAcquisizioneVerbaleDal" runat="server" TipoCampo="DataBreve" />
                                        al
                                        <Gec:GeTextBox ID="txt_DataAcquisizioneVerbaleAl" runat="server" TipoCampo="DataBreve" />
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <b>Dettagli</b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td><Gec:GeSiNoForse ID="chk_ModuloFirmatoSulPosto" CampoDB="ModuloFirmatoSulPosto" Etichetta="Modulo Firmato Sul Posto" runat="server"/></td>
                                </tr>
                                <tr>
                                    <td style="white-space:nowrap">
                                        Acquisizione Foto dal
                                        <Gec:GeTextBox ID="txt_DataAcquisizioneFotoDal" CampoDB="DataAcquisizioneFotoDal" runat="server" TipoCampo="DataBreve" />
                                        al
                                        <Gec:GeTextBox ID="txt_DataAcquisizioneFotoAl" CampoDB="DataAcquisizioneFotoAl" runat="server" TipoCampo="DataBreve" />
                                    </td>
                                </tr>
                            </table>

                        </td>
                        <td style="vertical-align:top">
                            <b>Veicoli</b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td>Con Veicoli</td>
                                    <td><Gec:GeSiNoForse ID="chk_ConVeicoli" CampoDB="ConVeicoli" runat="server" /></td>
                                </tr>
                                <tr>
                                    <td>Targa</td>
                                    <td><Gec:GeTextBox ID="txt_targa" runat="server" Columns="8" /></td>
                                </tr>
                                <tr>
                                    <td>Telaio</td>
                                    <td><Gec:GeTextBox ID="txt_telaio" runat="server" Columns="8" /></td>
                                </tr>
                                 <tr>
                                    <td>SIC</td>
                                    <td><Gec:GeSiNoForse ID="chk_SIC" CampoDB="SIC" runat="server" /></td>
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
                        
                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" Visible="true" OnClick="RicercaPratica" style="float:right"/>
                <asp:Button ID="btn_fake" runat="server" OnClick="RicercaPratica" style="display:none" />
            </Gec:GeSezione>

            <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">
    
                <table style="width:100%" runat="server" id="tbl_testa">
                    <tr>
                        <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                        <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                    </tr>
                </table>

                <asp:Repeater ID="rp_Pratica" runat="server">
                    <HeaderTemplate>
                        <table class="Tabella1">
                        <tr>
                            <th>Numero pratica</th>
                            <th>Data Sinistro</th>
                            <th>Veicoli</th>
                            <th>C.L.O.</th>
                            <th>Fornitore Esterno</th>
                            <th>Corpo Intervenuto<br />(Modulo SA)</th>
                            <th>Corpo Intervenuto<br />(Verbale Integrale)</th>
                            <th>Gestore</th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" Font-Bold="true" Text='<%#Container.DataItem("Numero")%>' Target="_blank" /></td>
                            <td><%#Container.DataItem("DataSinistro")%></td>
                            <td><%#Container.DataItem("Veicoli")%></td>
                            <td><asp:Repeater ID="rp_CLO" runat="server" DataSource='<%#Container.DataItem.Row.GetChildRows("FirstToSecond")%>'>
                                <ItemTemplate>
                                        <%#Container.DataItem("CLO")%>
                                </ItemTemplate>
                                <separatorTemplate>
                                    <br />
                                </separatorTemplate>
                             </asp:Repeater>
                             </td>
                             <td>
                            <asp:Repeater ID="rp_FornitoriEsterni" runat="server" DataSource='<%#Container.DataItem.Row.GetChildRows("FirstToForni")%>'>
                                <ItemTemplate>
                                        <%#Container.DataItem("FornitoreEsterno")%>
                                </ItemTemplate>
                                <separatorTemplate>
                                    <br />
                                </separatorTemplate>
                             </asp:Repeater>
                             </td>
                             <td><%#Container.DataItem("ModuloSA")%></td>
                             <td><%#Container.DataItem("Verbalizzante")%></td>
                            <td><%#Container.DataItem("Gestore")%></td>
                        </tr>
                      </ItemTemplate>
                     <FooterTemplate>
                            </table>
                    </FooterTemplate>
                </asp:Repeater>
            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel>
</Gec:GePannello>

</asp:Content>

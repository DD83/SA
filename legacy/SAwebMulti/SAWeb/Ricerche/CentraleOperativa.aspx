<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="CentraleOperativa.aspx.vb" Inherits="SAWeb.CentraleOperativa" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="<%$ Resources:Common,ltl_RicercaCentraleOperativa%>" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="RepeaterContainer">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Pulsanti" Descrizione="<%$ Resources:Common,ltl_Ricerca%>" runat="server" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Sinistro%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Nsinistro%>" /></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_NumeroPratica" runat="server" CampoDB="Numero" MaxLength="10" Columns="10" /></td>
                            </tr>
<%--                            <tr>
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
                                <td colspan="3"><Gec:GeTextBox ID="getxt_operatore" CampoDB="UtenteOperatore" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><span title="Data del sinistro">Data</span></td>
                                <td>dal</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataSinistroDal" CampoDB="DataCreazioneDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataSinistroAL" CampoDB="DataCreazioneAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td><span title="Data chiusura">Chiusura</span></td>
                                <td>dal</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataChiusuraDal" CampoDB="DataChiusuraDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataChiusuraAl" CampoDB="DataChiusuraAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr id="tr_fatturazione" runat="server" >
                                <td><span title="Data chiusura">Fatturate</span></td>
                                <td></td>
                                <td colspan="3"><Gec:GeSiNoForse ID="chk_Fatturate" runat="server" CampoDB="Fatturate" /></td>
                            </tr>
--%>                        </table>             
                        <br />
                        <b><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_CLOFornitori%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr style="padding-top:10px">
                                <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_CLO%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_CLO" CampoDB="CLO" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_FornitoreEsterno%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_FornitoreEsterno" CampoDB="Fe" runat="server"/></td>
                            </tr>
                        </table>
                        <br />
                        <b><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Localizzazione%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_regione" CampoDB="Regione" runat="server" Columns="18"/></td>
                                <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_provincia" CampoDB="Provincia" runat="server" Columns="18" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_comune" CampoDB="Comune" runat="server" Columns="18" /></td>
                                <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_circoscrizione" CampoDB="Circoscrizione" runat="server" Columns="18"/></td>
                            </tr>
<%--                            <tr>
                                <td>Gestore</td>
                                <td><Gec:GeTextBox ID="getxt_gestore" CampoDB="Enti" runat="server" Columns="18"/></td>
                                <td></td>
                                <td></td>
                            </tr>--%>
                        </table>
                    </td>
                    <td style="vertical-align:top">
<%--                        <b>Commerciali</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Commerciale</td>
                                <td><Gec:GeTextBox ID="getxt_Commerciale" CampoDB="Com" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Regional</td>
                                <td><Gec:GeTextBox ID="getxt_referente" CampoDB="Ref" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Super Partes</td>
                                <td><Gec:GeTextBox ID="getxt_superpartes" CampoDB="Sup" runat="server"/></td>
                            </tr>
                             <tr>
                                <td>Ente Convenzionato</td>
                                <td><Gec:GeTextBox ID="getxt_enteconv" CampoDB="EntConv" runat="server"/></td>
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
                                <td>Tipo Chiamante</td>
                                <td></td>
                                <td><Gec:GeDropDownList ID="ddl_TipiChiamanti" CampoDB="TipoChiamante" runat="server"/></td>
                           </tr>
                            <tr>
                                <td>Chiamante</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Chiamante" CampoDB="Chia" runat="server"/></td>
                           </tr>
                           <tr>
                                <td>Modulo SA</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_ModuloSA" CampoDB="ModSA" runat="server"/></td>
                           </tr>
                           <tr>
                                <td>Verbale Integrale</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Verbalizzante" CampoDB="Verb" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Richiesta Modulo</td>
                                <td>dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataRichiestaVerbaleDal" CampoDB="DataRichiestaVerbaleDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="txt_DataRichiestaVerbaleAl" CampoDB="DataRichiestaVerbaleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataRichiestaVerbaleVuota" CampoDB="DataRichiestaVerbaleVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                            <tr>
                                <td>Acquisizione Modulo</td>
                                <td>dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleDal" CampoDB="DataAcquisizioneVerbaleDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleAl" CampoDB="DataAcquisizioneVerbaleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataAcquisizioneVerbaleVuota" CampoDB="DataAcquisizioneVerbaleVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                             <tr>
                                <td>Richiesta ricostruzione dei fatti</td>
                                <td>dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataRichiestaVerbaleIntegraleDal" CampoDB="DataRichiestaVerbaleIntegraleDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="txt_DataRichiestaVerbaleIntegraleAl" CampoDB="DataRichiestaVerbaleIntegraleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataRichiestaVerbaleIntegraleVuota" CampoDB="DataRichiestaVerbaleIntegraleVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                            <tr>
                                <td>Acquisizione ricostruzione dei fatti</td>
                                <td>dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleIntegraleDal" CampoDB="DataAcquisizioneVerbaleIntegraleDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleIntegraleAl" CampoDB="DataAcquisizioneVerbaleIntegraleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataAcquisizioneVerbaleIntegraleVuota" CampoDB="DataAcquisizioneVerbaleIntegraleVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                        </table> 
                        <br />
                        <b>Dettagli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><Gec:GeSiNoForse ID="chk_ModuloFirmatoSulPosto" Etichetta="Modulo Firmato Sul Posto" CampoDB="ModuloFirmatoSulPosto" runat="server"/></td>
                            </tr>
                            <tr>
                                <td style="white-space:nowrap">
                                    Acquisizione Foto dal
                                    <Gec:GeTextBox ID="txt_DataAcquisizioneFotoDal" CampoDB="DataAcquisizioneFotoDal" runat="server" TipoCampo="DataBreve" />
                                    al
                                    <Gec:GeTextBox ID="txt_DataAcquisizioneFotoAl" CampoDB="DataAcquisizioneFotoAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataAcquisizioneFotoVuota" CampoDB="DataAcquisizioneFotoVuota" runat="server" Text="Assente" />
                                </td>
                            </tr>
                        </table>--%>
                    </td>
                    <td style="vertical-align:top">
                        <b><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_ConVeicoli%>" /></td>
                                <td><Gec:GeSiNoForse ID="chk_ConVeicoli" CampoDB="ConVeicoli" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal13" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></td>
                                <td><Gec:GeTextBox ID="txt_targa" CampoDB="Targa" runat="server" Columns="8" /></td>
                            </tr>
<%--                            <tr>
                                <td>Telaio</td>
                                <td><Gec:GeTextBox ID="txt_telaio" CampoDB="Telaio" runat="server" Columns="8" /></td>
                            </tr>
                            <tr>
                                <td>SIC</td>
                                <td><Gec:GeSiNoForse ID="chk_SIC" CampoDB="SIC" runat="server" /></td>
                            </tr>--%>
                            <tr>
                                <td><asp:Literal ID="Literal14" runat="server" Text="<%$ Resources:Common,ltl_Assicurazione%>" /></td>
                                <td><Gec:GeTextBox ID="txt_assicurazione" CampoDB="Assicurazione" runat="server" /></td>
                            </tr>
                        </table>
<%--                        <br />
                        <b>Natura Intervento</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>
                                    <Gec:GeCheckBox ID="chk_DM460" CampoDB="DM460" Etichetta="DM 460" runat="server"/><br />
                                </td>
                            </tr>
                        </table>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <b><asp:Literal ID="Literal15" runat="server" Text="<%$ Resources:Common,ltl_TipoIncidente%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><Gec:GeRadioButtonList runat="server" id="rbl_TipoIncidente" CampoDB="IDTipoTariffarioTipoIncidente" RepeatDirection="Horizontal" /></td>
                           </tr>
                           <tr>
                                <td>
                                    <Gec:GeSiNoForse ID="chk_InterventoComplesso" CampoDB="InterventoComplesso" Etichetta="<%$ Resources:Common,ltl_InterventoComplesso%>" runat="server"/>
                                </td>
                           </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="<%$ Resources:Common,ltl_Ricerca%>" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>
            <asp:Button ID="btn_fake" runat="server" OnClick="RicercaPratica" style="display:none" />

        </Gec:GeSezione>

        <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="<%$ Resources:Common,ltl_Risultati%>">

            <table style="width:100%" runat="server" id="tbl_testa">
                <tr>
                    <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                    <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="<%$ Resources:Common,ltl_EsportaExcel%>" ImageUrl="~/images/simboli/excel.png" /></td>
                </tr>
            </table>

           <asp:Repeater ID="rp_Pratica" runat="server">
            <HeaderTemplate>

                <table class="Tabella1">
                <tr>
                    <th><asp:Literal ID="Literal15" runat="server" Text="<%$ Resources:Common,ltl_NumeroPratica%>" /></th>
                    <th><asp:Literal ID="Literal16" runat="server" Text="<%$ Resources:Common,ltl_DataSinistro%>" /></th>
                    <th><asp:Literal ID="Literal17" runat="server" Text="<%$ Resources:Common,ltl_DataChiusuraSinistro%>" /></th>
                    <th><asp:Literal ID="Literal18" runat="server" Text="<%$ Resources:Common,ltl_Gestore%>" /></th>
                    <th><asp:Literal ID="Literal19" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></th>
                    <th><asp:Literal ID="Literal20" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>" /></th>
                    <th><asp:Literal ID="Literal21" runat="server" Text="<%$ Resources:Common,ltl_StatoPratica%>" /></th>
                    <th><asp:Literal ID="Literal22" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>" /></th>
                    <th><asp:Literal ID="Literal23" runat="server" Text="<%$ Resources:Common,ltl_CLO%>" /></th>
                    <th><asp:Literal ID="Literal24" runat="server" Text="<%$ Resources:Common,ltl_OrarioInvio%>" /></th>
                    <th><asp:Literal ID="Literal25" runat="server" Text="<%$ Resources:Common,ltl_OrarioArrivo%>" /></th>
                </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td rowspan='<%# Eval("QtaCLO")%>'>
                        <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" &Eval("ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Eval("Numero")%>' Font-Bold="true" />
                    </td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("DataCreazione")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("DataChiusura")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Ente.Persona.Denominazione")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Zona.Comune")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Zona.Circoscrizione")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Stato")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("QtaVeicoli")%></td>
                    <asp:Repeater ID="rp_CLO" runat="server" OnItemDataBound="rp_CLO_ItemDataBound">
                        <ItemTemplate>
                                <td><asp:label id="lbl_Clo2" runat="server" text='<%#Eval("Fornitore.Persona.Denominazione")%>' /></td>
                                <td><asp:label id="lbl_DataChiamata2" runat="server" text='<%#Eval("DataChiamata","{0:HH:mm:ss}")%>' /></td>
                                <td><%# Eval("DataArrivo","{0:HH:mm:ss}")%></td>
                            </tr>
                        </ItemTemplate>
                     </asp:Repeater>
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

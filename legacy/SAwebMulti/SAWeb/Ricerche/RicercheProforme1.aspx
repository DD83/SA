<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercheProforme1.aspx.vb" Inherits="SAWeb.RicercheProforme1" MasterPageFile="~/MasterPage.Master" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="<%$ Resources:Common,ltl_RicercaProforme%>" StileCentrale="true">
    <asp:UpdatePanel runat="server" ID="RepeaterContainer">
        <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="<%$ Resources:Common,ltl_Ricerca%>" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
            <table class="Modello">
               <tr>
                    <td valign="top">
                        <b><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Proforma%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Numero%>" /></td>
                                <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Dal%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_numeroproformaDal" CampoDB="NumeroProformaDal" runat="server"  Columns="20" TipoCampo="Testuale" /></td>
                                <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Al%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_numeroproformaAl" CampoDB="NumeroProformaAl" runat="server"  Columns="20" TipoCampo="Testuale" /></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Data%>" /></td>
                                <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Dal%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_dataproformaDal" CampoDB="DataDocumentoDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Al%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_dataproformaAl" CampoDB="DataDocumentoAl" runat="server" TipoCampo="DataBreve" /></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Stato%>" /></td>
                                <td></td>
                                <td colspan="4"><Gec:GeDropDownList ID="geaddl_StatoProforma" CampoDB="IDStato" runat="server"  /></td>
                            </tr>

                            <tr>
                                <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Importo%>" /></td>
                                <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_Da%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_importoDa" CampoDB="ImportoProformaDa" runat="server" TipoCampo="Valuta" Columns="11" /></td>
                                <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_A%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_importoA" CampoDB="ImportoProformaDa" runat="server" TipoCampo="Valuta" Columns="11" /></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_Banca%>" /></td>
                                <td></td>
                                <td colspan="4">
                                    <Gec:GeDropDownList runat="server" ID="ddl_Banca" AutoPostBack="true" />
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_IBAN%>" /></td>
                                <td></td>
                                <td colspan="4">
                                    &nbsp;<Gec:GeLabel runat="server"  ID="txt_IBAN" CampoDB="IBAN" />
                                </td>
                            </tr>

                        </table>               
                    </td>
                    <td valign="top">
                        <b><asp:Literal ID="Literal13" runat="server" Text="<%$ Resources:Common,ltl_Pratica%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal14" runat="server" Text="<%$ Resources:Common,ltl_Numero%>" /></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_NumeroPratica" CampoDB="NumeroPratica" runat="server" MaxLength="10" Columns="10" TipoCampo="Intero" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal15" runat="server" Text="<%$ Resources:Common,ltl_DataSinistro%>" /></td>
                                <td><asp:Literal ID="Literal16" runat="server" Text="<%$ Resources:Common,ltl_Dal%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_datasinistroDal" CampoDB="DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td><asp:Literal ID="Literal17" runat="server" Text="<%$ Resources:Common,ltl_Al%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_datasinistroAl" CampoDB="DataSinistroAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal18" runat="server" Text="<%$ Resources:Common,ltl_Tipologia%>" /></td>
                                <td></td>
                                <td colspan="3"><Gec:GeDropDownList CampoDB="IdTipoTariffario" ID="geaddl_tipologia" runat="server"/></td>         
                   
                            </tr>

                            <tr>
                                <td><asp:Literal ID="Literal19" runat="server" Text="<%$ Resources:Common,ltl_Gestore%>" /></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_gestore" CampoDB="Enti" runat="server" Width="160px" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal20" runat="server" Text="<%$ Resources:Common,ltl_AutChiamante%>" /></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_Chiamante" CampoDB="Chia" runat="server" Width="160px" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal21" runat="server" Text="<%$ Resources:Common,ltl_EnteConvenzionato%>" /></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_enteconv" CampoDB="EntConv" runat="server" Width="160px" /></td>
                            </tr>
                            <tr>
                            <td colspan="1"><asp:Literal ID="Literal22" runat="server" Text="<%$ Resources:Common,ltl_ScattateFotoSversamento%>" /></td>
                                
                                <td colspan="4"><Gec:GeSiNoForse ID="chk_SegnalazioneFoto" CampoDB="SegnalazioneFoto"  runat="server"/>
                                </td>
                                    
                            </tr>
                            <tr>
                                <td colspan="1"><asp:Literal ID="Literal23" runat="server" Text="<%$ Resources:Common,ltl_InterventoComplesso%>" /></td>
                                <td colspan="4">
                                <Gec:GeSiNoForse ID="chk_InterventoComplesso" CampoDB="InterventoComplesso"  runat="server"/>
                                </td>         
                   
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal24" runat="server" Text="<%$ Resources:Common,ltl_RichiestaRicostruzioneFatti%>" /></td>
                                <td><asp:Literal ID="Literal25" runat="server" Text="<%$ Resources:Common,ltl_Dal%>" /></td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataRichiestaVerbaleIntegraleDal" CampoDB="DataRichiestaVerbaleIntegraleDal" runat="server" TipoCampo="DataBreve" />
                                </td>
                                <td><asp:Literal ID="Literal26" runat="server" Text="<%$ Resources:Common,ltl_Al%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataRichiestaVerbaleIntegraleAl" CampoDB="DataRichiestaVerbaleIntegraleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataRichiestaVerbaleIntegraleVuota" CampoDB="DataRichiestaVerbaleIntegraleVuota" runat="server" Text="<%$ Resources:Common,ltl_Assente%>" />
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal27" runat="server" Text="<%$ Resources:Common,ltl_AcquisizioneRicostruzioneFatti%>" /></td>
                                <td><asp:Literal ID="Literal28" runat="server" Text="<%$ Resources:Common,ltl_Dal%>" /></td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleIntegraleDal" CampoDB="DataAcquisizioneVerbaleIntegraleDal" runat="server" TipoCampo="DataBreve" />
                                </td>
                                <td><asp:Literal ID="Literal29" runat="server" Text="<%$ Resources:Common,ltl_Al%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="Getxt_DataAcquisizioneVerbaleIntegraleAl" CampoDB="DataAcquisizioneVerbaleIntegraleAl" runat="server" TipoCampo="DataBreve" />
                                    <Gec:GeCheckBox ID="chk_DataAcquisizioneVerbaleIntegraleVuota" CampoDB="DataAcquisizioneVerbaleIntegraleVuota" runat="server" Text="<%$ Resources:Common,ltl_Assente%>" />
                                </td>
                            </tr>

                        </table>             
                    </td>
                    <td valign="top">
                        <b><asp:Literal ID="Literal30" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal31" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></td>
                                <td><Gec:GeTextBox ID="GeTextBox_targa" CampoDB="Targa" runat="server" Columns="10"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal32" runat="server" Text="<%$ Resources:Common,ltl_Telaio%>" /></td>
                                <td><Gec:GeTextBox ID="GeTextBox_telaio" CampoDB="Telaio" runat="server" Columns="10" /></td>
                            </tr>
                                                            <tr>
                                <td><asp:Literal ID="Literal33" runat="server" Text="<%$ Resources:Common,ltl_NumPolizza%>" /></td>
                                <td><Gec:GeTextBox ID="txt_Polizza" CampoDB="NumeroPolizza" runat="server" Columns="20" /></td>
                            </tr>
                                                            <tr>
                                <td><asp:Literal ID="Literal34" runat="server" Text="<%$ Resources:Common,ltl_Nsinistro%>" /></td>
                                <td><Gec:GeTextBox ID="txt_Sinistro" CampoDB="NumeroSinistro" runat="server" Columns="20" /></td>
                            </tr>
                            <tr><td><asp:Literal ID="Literal35" runat="server" Text="<%$ Resources:Common,ltl_ResponsabilitaCivile%>" /></td>
                                <td >
                                    <Gec:GeSiNoForse ID="Chk_RespCivile" CampoDB="ResponsabileCivile" runat="server"   />
                                </td>
                            </tr>
                            <tr><td><td><asp:Literal ID="Literal36" runat="server" Text="<%$ Resources:Common,ltl_InfraGruppo%>" /></td>
                                <td >
                                    <Gec:GeSiNoForse ID="Chk_Infragruppo" CampoDB="Infragruppo" runat="server"  />
                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top" colspan="2">   
                        <b><asp:Literal ID="Literal37" runat="server" Text="<%$ Resources:Common,ltl_Localizzazione%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal38" runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_regione" CampoDB="Regione" runat="server"/></td>
                                
                                <td><asp:Literal ID="Literal39" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_provincia" CampoDB="Provincia" runat="server"/></td>
                             
                                <td><asp:Literal ID="Literal40" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_comune" CampoDB="Comune" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <b><asp:Literal ID="Literal41" runat="server" Text="<%$ Resources:Common,ltl_Fatture%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
<%--                                <td>Numero Fattura</td>
                                <td colspan="4"><Gec:GeTextBox ID="getxt_numerofattura" CampoDB="NumeroFattura" runat="server" /></td>--%>
                                <td><asp:Literal ID="Literal42" runat="server" Text="<%$ Resources:Common,ltl_NumeroFattura%>" /></td>
                                <td><asp:Literal ID="Literal43" runat="server" Text="<%$ Resources:Common,ltl_Da%>" /></td>
                                <td><Gec:GeTextBox ID="txt_NumeroFatturaDa" runat="server" CampoDB="NumeroFatturaDa" TipoCampo="Intero" Columns="10" /></td>
                                <td><asp:Literal ID="Literal44" runat="server" Text="<%$ Resources:Common,ltl_A%>" /></td>
                                <td><Gec:GeTextBox ID="txt_NumeroFatturaA" runat="server" CampoDB="NumeroFatturaA" TipoCampo="Intero" Columns="10" /></td>

                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal45" runat="server" Text="<%$ Resources:Common,ltl_DataFattura%>" /></td>
                                <td><asp:Literal ID="Literal46" runat="server" Text="<%$ Resources:Common,ltl_Dal%>" /></td>
                                <td><Gec:GeTextBox ID="txt_DataFatturaDa" runat="server" CampoDB="DataLiquidazioneDa" TipoCampo="DataBreve" /></td>
                                <td><asp:Literal ID="Literal47" runat="server" Text="<%$ Resources:Common,ltl_Al%>" /></td>
                                <td><Gec:GeTextBox ID="txt_DataFatturaA" runat="server" CampoDB="DataLiquidazioneA" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td colspan="5" style="white-space:nowrap"><asp:Literal ID="Literal48" runat="server" Text="<%$ Resources:Common,ltl_ProformeConcoNonLiqui%>" /> <Gec:GeCheckBox ID="chk_ImportiConcordatiNonLiquidati" CampoDB="ImportiConcordatiNonLiquidati" runat="server" /></td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <b><asp:Literal ID="Literal49" runat="server" Text="<%$ Resources:Common,ltl_Assicurazioni%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal50" runat="server" Text="<%$ Resources:Common,ltl_GruppoAssicurativo%>" /></td>
                                <td><Gec:GeTextBox ID="txt_gruppo" CampoDB="GruppoAssicurativo" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal51" runat="server" Text="<%$ Resources:Common,ltl_GruppoAssicurazione%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_assicurazione" CampoDB="Assicurazione" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal050" runat="server" Text="<%$ Resources:Common,ltl_AssicurazioneLiquidatrice%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_assicurazioneliquidato" CampoDB="AssicurazioneLiquidatrice" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal52" runat="server" Text="<%$ Resources:Common,ltl_AssicurazioneDebitrice%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_assicurazioneDebitrice" CampoDB="AssicurazioneDebitrice" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <b><asp:Literal ID="Literal53" runat="server" Text="<%$ Resources:Common,ltl_CLO%>" /></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal54" runat="server" Text="<%$ Resources:Common,ltl_CLO%>" /></td>
                                <td><Gec:GeTextBox ID="getxt_CLO" runat="server" CampoDB="CLO" Columns="50"/></td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                    </td>
                </tr>
            </table>

            <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="<%$ Resources:Common,ltl_Ricerca%>" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaProforme" style="float:right"/>       
            <asp:Button ID="btn_fake" runat="server" OnClick="RicercaProforme" style="display:none" />

        </Gec:GeSezione>
         
        <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="<%$ Resources:Common,ltl_Risultati%>">
            
            <table style="width:100%" runat="server" id="tbl_testa">
                <tr>
                    <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                    <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="<%$ Resources:Common,ltl_EsportaExcel%>" ImageUrl="~/images/simboli/excel.png" /></td>
                </tr>
            </table>

        <asp:Repeater ID="rp_Proforma" runat="server">
            <HeaderTemplate>
                <table class="Tabella1">
                <tr>
                    <th><asp:Literal ID="Literal54" runat="server" Text="<%$ Resources:Common,ltl_NumeroPratica%>" /><br /><asp:Literal ID="Literal55" runat="server" Text="<%$ Resources:Common,ltl_DataSinistro%>" /><br /><asp:Literal ID="Literal56" runat="server" Text="<%$ Resources:Common,ltl_DataAcuisizioneVerbale%>" /></th>
                    <th><asp:Literal ID="Literal57" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>" /></th>
                    <th><asp:Literal ID="Literal58" runat="server" Text="<%$ Resources:Common,ltl_NumeroProforma%>" /></th>
                    <th><asp:Literal ID="Literal59" runat="server" Text="<%$ Resources:Common,ltl_DataProforma%>" /></th>
                    <th><asp:Literal ID="Literal60" runat="server" Text="<%$ Resources:Common,ltl_Stato%>" /></th>
                    <th><asp:Literal ID="Literal61" runat="server" Text="<%$ Resources:Common,ltl_Gestore%>" /></th>
                    <th><asp:Literal ID="Literal62" runat="server" Text="<%$ Resources:Common,ltl_TotaleProforma%>" /></th>
                    <th><asp:Literal ID="Literal63" runat="server" Text="<%$ Resources:Common,ltl_TotaleLiquidato%>" /></th>
                    <th><asp:Literal ID="Literal64" runat="server" Text="<%$ Resources:Common,ltl_DettaglioLiquidazioni%>" /></th>
                    <th><asp:Literal ID="Literal65" runat="server" Text="<%$ Resources:Common,ltl_TotaleNonLiquidato%>" /></th>
                </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="white-space:nowrap">
                        <Gec:GeHyperLink ID="GeHyperLink2" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Eval("Pratica.ID") %>' ImageUrl="~/images/simboli/link.png" Text='<%#Eval("Pratica.Numero")%>' ToolTip="Vai alla Pratica" Font-Bold="true" Target="_blank" />
                        <br />
                        Sinistro:<%# String.Format("{0:d}", Eval("Pratica.DataCreazione"))%>
                        <br />
                        Verbale:<%# String.Format("{0:d}", Eval("Pratica.DataAcquisizioneVerbaleIntegrale"))%>
                    </td>
                    <td>
                        <asp:Repeater ID="rp_Veicoli" runat="server" >
                            <headertemplate>
                                <table cellpadding="0" cellspacing="0" style="margin:0;padding:0">
                            </headertemplate>
                            <ItemTemplate>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal65" runat="server" Text="<%$ Resources:Common,ltl_Marca%>" /></b></td>
                                        <td>&nbsp;<%# Eval("Marca.DescrizioneTipo")%></td>
                                        <td><b><asp:Literal ID="Literal66" runat="server" Text="<%$ Resources:Common,ltl_Modello%>" /></b></td>
                                        <td>&nbsp;<%# Eval("Modello.DescrizioneTipo")%></td>
                                    </tr>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal67" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></b></td>
                                        <td>&nbsp;<%# Eval("Targa")%></td>
                                        <td><b><asp:Literal ID="Literal68" runat="server" Text="<%$ Resources:Common,ltl_Telaio%>" /></b></td>
                                        <td>&nbsp;<%# Eval("Telaio")%></td>
                                    </tr>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal69" runat="server" Text="<%$ Resources:Common,ltl_SiglaAssicurazione%>" /></b></td>
                                        <td colspan="3">
                                            &nbsp;<%# Eval("Assicurazione.Persona.Denominazione")%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal70" runat="server" Text="<%$ Resources:Common,ltl_RespCivile%>" /></b></td>
                                        <td colspan="3">
                                            <%#IIf(Eval("ResponsabileCivile"), Resources.Common.ltl_Si, Resources.Common.ltl_No)%>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td><b><asp:Literal ID="Literal71" runat="server" Text="<%$ Resources:Common,ltl_Polizza%>" /></b></td>
                                        <td>&nbsp;<%#Eval("NumeroPolizza")%></td>
                                        <td><b><asp:Literal ID="Literal72" runat="server" Text="<%$ Resources:Common,ltl_Sinistro%>" /></b></td>
                                        <td>&nbsp;<%#Eval("NumeroSinistro")%></td>
                                    </tr>
                            </ItemTemplate>
                            <SeparatorTemplate>
                                    <tr>
                                        <td colspan="4">&nbsp;</td>
                                    </tr>
                            </SeparatorTemplate>

                            <footertemplate>
                                </table>
                            </footertemplate>
                         </asp:Repeater>
                    </td>
                   <td style="white-space:nowrap">
                        <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & eval("ID") %>' ImageUrl="~/images/simboli/link.png" Text='<%#eval("Numero") %>' ToolTip="Vai alla proforma" Font-Bold="true" Target="_blank" />
                    </td>
                     <td><%# Eval("DataDocumento", "{0:d}")%></td>
                   <td><%# Eval("Stato")%></td>
                   <td><%# Eval("Pratica.Ente.Persona.Denominazione")%></td>
                    <td align="right"><%# Eval("ImportoTotale", "{0:c}")%></td>
                    <td align="right"><%#Eval("ImportoLiquidato", "{0:c}")%></td>
                   <td>
                         <asp:Repeater ID="rp_Liqui" runat="server">
                            <ItemTemplate>
                                <%# Eval("Veicolo.Assicurazione.Persona.Denominazione")%>:&nbsp;<%# String.Format("{0:c}", Eval("ImportoLiquidato"))%>
                            </ItemTemplate>
                            <SeparatorTemplate>
                                <hr />
                            </SeparatorTemplate>
                        </asp:Repeater>
                    </td>
                    <td align="right"><%#Eval("ImportoNonLiquidato", "{0:c}")%></td>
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

</asp:content>

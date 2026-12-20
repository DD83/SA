<%@ control language="vb" autoeventwireup="false" codebehind="Pratica.ascx.vb" inherits="SAWeb.Pratica" %>
<%@ register src="~/ComponentiTemplate/ComponentiDocumenti/GestioneFornitori.ascx" tagname="GestioneFornitori" tagprefix="uc1" %>
<%@ register src="~/ComponentiTemplate/ComponentiDocumenti/GestioneVeicoli.ascx" tagname="GestioneVeicoli" tagprefix="uc1" %>
<%@ register src="~/ComponentiTemplate/ComponentiDocumenti/GestioneFornitoriIntervenuti.ascx" tagname="GestioneFornitoriIntervenuti" tagprefix="uc1" %>
<%@ register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<%@ register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="uc2" %>
<%@ register src="~/ComponentiTemplate/ComponentiDocumenti/GeChiamante.ascx" tagname="GeChiamante" tagprefix="Gec" %>
<%--<%@ Register src="~/ComponentiTemplate/GeFascicoloAnteprima.ascx" tagname="GeFascicoloAnteprima" tagprefix="Gec" %>--%>

<asp:updatepanel id="Up_Gen" runat="server">
    <ContentTemplate>
       <%-- <Gec:GeSezione runat="server" ID="GeSezione_Immagini" Descrizione="Anteprima Fascicolo" CodiceSezione="AnfFas">
            <Gec:GeFascicoloAnteprima ID="FascicoloAnteprima1" runat="server">
            </Gec:GeFascicoloAnteprima>
        </Gec:GeSezione>--%>
        
        <Gec:GeSezione runat="server" ID="GeSezioneDatiGenerali" Descrizione="<%$ Resources:Common, ltl_InserimentoNuovaPratica%>" CodiceSezione="Gen" UpdatePanelID="Up_Gen">
            <table class="Modello">
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Data%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Sinistro%>" /></td>
                    <td><Gec:GeLabel ID="lbl_DataAperturaPratica" runat="server" CampoDB="DataInserimento" TipoCampo="DataEstesa" /></td>
                    <td><Gec:GeLabel ID="lbl_UtenteInserimento" runat="server" CampoDB="UtenteInserimento" /></td>
                </tr>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Ultima%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Modifica%>" /></td>
                    <td><Gec:GeLabel ID="lbl_DataOperazione" runat="server" CampoDB="DataOperazione" TipoCampo="DataEstesa" /></td>
                    <td><Gec:GeLabel ID="lbl_UtenteOperatore" runat="server" CampoDB="UtenteOperatore" /></td>
                </tr>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Chiusura%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Sinistro%>" /></td>
                    <td><Gec:GeLabel ID="lbl_DataChiusura" runat="server" CampoDB="DataChiusura" TipoCampo="DataEstesa" /></td>
                    <td><Gec:GeLabel ID="lbl_UtenteChiusura" runat="server" CampoDB="UtenteChiusura" /></td>
                </tr>
                <tr runat="server" id="tr_Trasparenza" visible="false">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Pratica%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Trasparenza%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Collegata%>" />Pratica Trasparenza Collegata</td>
                    <td colspan="2"><Gec:GeHyperLink runat="server" ID="lnk_Tra" target="_blank"/></td>
                </tr>
                <tr runat="server" id="tr_DataSinistro" visible="false">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_ImpostaDataSinistro%>" /></td>
                    <td colspan="2">
                        <Gec:GeTextBox ID="txt_DataSinistro" runat="server" Columns="5"  CampoDB="DataCreazione" TipoCampo="DataEstesa" Text='<%#Eval("DataCreazione")%>'/></td>
                </tr>
            </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>
<br />
<asp:updatepanel id="UP_Costo" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneCostoPratica" Descrizione="<%$ Resources:Common, ltl_CostoPratica%>" CodiceSezione="COS" UpdatePanelID="UP_Costo">
                <table style="float:right">
                    <tr><td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Costo%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CLO%>" />&nbsp;</td>
                        <td><Gec:GeLabel ID="lbl_Costo" runat="server" CampoDB="Costo" TipoCampo="Valuta" Font-Bold="true" /></td>
                    </tr>
                    <tr><td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Costo%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Fornitori%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Esterni%>" />&nbsp;</td>
                        <td><Gec:GeLabel ID="lbl_CostoFE" runat="server" CampoDB="CostoFornitoriEsterni" TipoCampo="Valuta" Text="0" Font-Bold="true" /></td>
                    </tr>
                    <tr><td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Totale%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Proforma%>" />&nbsp;</td><td><Gec:GeLabel ID="lbl_ImportoProforma" runat="server" CampoDB="ImportoProforma" TipoCampo="Valuta" Text="0" Font-Bold="true" /></td></tr>
                    <tr><td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Totale%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Liquidato%>" /> &nbsp;</td><td><Gec:GeLabel ID="lbl_LiquidatiProforma" runat="server" CampoDB="LiquidatiProforma" TipoCampo="Valuta" Text="0" Font-Bold="true" /></td></tr>
                </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="UP_Localiz" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneLocalizzazioneIncidente" Descrizione="<%$ Resources:Common, ltl_LocalizzazioneIncidente%>" CodiceSezione="LOC" UpdatePanelID="UP_Localiz">
            <Gec:GeCheckBox ID="chk_Autostrada" AutoPostBack="true" Text="<%$ Resources:Common, ltl_Autostradale%>" runat="server" />
            <table class="Modello" ID="NoAutostradale" runat="server" style="position:relative;">
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Regione%>" /></td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Regione" 
                                            ServiceMethod="GetRegione" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDRegione" 
                                            ContextKey="-1"
                                            Columns="45" />
                    </td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Provincia%>" /></td>
                    <td>
                       <Gec:GeAutoCompleter runat="server" ID="AUT_Provincia" 
                                            ServiceMethod="GetProvince" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDProvincia" 
                                            ContextKey="-1"
                                            Columns="45" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Comune%>" /></td>
                    <td>
                       <Gec:GeAutoCompleter runat="server" ID="AUT_Comune" 
                                            ServiceMethod="GetComuni" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDComune" 
                                            ContextKey="-1"
                                            Columns="45" />
                    </td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Circoscrizione%>" /></td>
                    <td><Gec:GeDropDownList ID="DDL_Circoscrizione" SolaLettura="true" AutoPostBack="true" runat="server" CampoDB="Circoscrizione" /></td>
                </tr>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Tipo%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Strada%>" /></td>
                    <td colspan="3"><Gec:GeDropDownList ID="DDL_TipoStrada" AutoPostBack="true" runat="server" CampoDB="TipoStrada" /></td>
                </tr>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Indirizzo%>"/></td>
                    <td colspan="3">
                        <Gec:GeTextBox ID="txt_Indirizzo" runat="server" CampoDB="IndirizzoIncidente" Columns="100" AutoPostBack="true" />
                        <Gec:GeHidden ID="HD_Latitudine" runat="server" CampoDB="Latitudine" />
                        <Gec:GeHidden ID="HD_Longitudine" runat="server" CampoDB="Longitudine" />
                        <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="<%$ Resources:Common, ltl_ApriMappa%>" Target="_blank" Visible="false" />
                        <br />
                        <Gec:GeLabel ID="lbl_Tratta" runat="server" />
                    </td>
                </tr>
            </table>

            <table class="Modello" ID="Autostradale" visible="false" runat="server" style="position:relative;">
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Numero%>"/>&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Strada%>"/></td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_NumeroStrada" 
                                            ServiceMethod="GetNumeroStrada" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDStrada" 
                                            ContextKey="" />
                    </td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Chilometro%>"/></td>
                    <td><Gec:GeTextBox ID="txt_Chilometro" AutoPostBack="true" runat="server" CampoDB="KM" Columns="5" OnTextChanged="CercaTratta" TipoCampo="Numerico" Decimali="3" /></td>
                </tr>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Direzione%>"/></td>
                    <td><Gec:GeDropDownList ID="DDL_Direzione" AutoPostBack="true" runat="server" CampoDB="Direzione" /></td>
                </tr>
            </table>
              
            <Gec:GeHidden ID="HD_IDTratta" runat="server" CampoDB="IDTratta" />

            <asp:Repeater ID="rp_FornitoriPratica" runat="server">
                <HeaderTemplate>
                    <table class="Modello">
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <Gec:GeLabel ID="lbl_TipoFornitore" runat="server" CampoDB="DescrizioneTipo" Text='<%#Eval("TipoFornitore.DescrizioneTipo")%>'/>
                        </td>
                        <td>
                            <b><Gec:GeLabel ID="lbl_fornitore" runat="server" CampoDB="Denominazione" Text='<%#Eval("persona.Denominazione")%>'/></b>
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" />
                            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                                        TargetControlID="img_contatti"
                                        PopupControlID="pnl_Popup"
                                        PopupPosition="Right"
                                        DynamicContextKey='<%# Eval("ID") %>'
                                        DynamicServiceMethod="getContattiFornitori" 
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                        DynamicControlID="pnl_Popup"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                            </AjaxTool:HoverMenuExtender>

                            <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativa" />
                            <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                        TargetControlID="img_NoteSalaOperativa"
                                        PopupControlID="Pnl_NoteSalaOperativa"
                                        PopupPosition="Right"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                            </AjaxTool:HoverMenuExtender>
                            <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                                <asp:Literal runat="server" ID="ltr_NoteSalaOperativa" Text='<%# "<b><%$ Resources:Common, ltl_Corpo%></b><hr />" & Eval("NoteSalaOperativa")%>' />
                            </asp:Panel>
                        </td>
                        <td>
                            <Gec:GeLabel runat="server" ID="lbl_ScadenzaConvenzione" />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="Up_Chiamante" runat="server">
    <ContentTemplate>
    <Gec:GeSezione ID="Sez_Chiamante" runat="server" CodiceSezione="CHI" Descrizione="<%$ Resources:Common, ltl_Chiamante%>" UpdatePanelID="Up_Chiamante">
    <Gec:GeChiamante ID="Chiamante1" runat="server" />
    </Gec:GeSezione>
    </ContentTemplate>
    </asp:updatepanel>
<br />
<asp:updatepanel id="UP_Corpi" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneFornitoriIntervenuti" CodiceSezione="CORINT" Descrizione="<%$ Resources:Common, ltl_CorpiIntervenuti%>" UpdatePanelID="UP_Corpi">
            <Gec:GeCheckBox ID="chk_SinistroNonRilevato" runat="server" Etichetta="<%$ Resources:Common, ltl_IncidenteNonRilevato%>" CampoDB="SinistroNonRilevato" />

           <table class="Modello" cellpadding="20" cellspacing="20">
           <tr><td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CorpoPreLoco%>"/></b></td>
               <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CorpoVerInteg%>"/></b></td></tr>
           <tr><td><Gec:GeLabel ID="lbl_CorpoInLoco" runat="server" Text='' /></td><td><Gec:GeLabel ID="lbl_CorpoVerbInt" runat="server" Text='' /></td></tr>
           </table>
           <uc1:GestioneFornitoriIntervenuti ID="GestioneFornitoriIntervenuti" runat="server" />
            <br>
            <br></br>
            <br>
            <br></br>
            <table class="Modello">
                <tr>
                    <td>
                        <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_EnteConvenzionato%>" />
                    </td>
                    <td>
                        <Gec:GeDropDownList ID="ddl_entiConvenzionati" runat="server" Adattabile="true" CampoDB="EnteConvenzionato.ID" />
                    </td>
                </tr>
            </table>
            </br>
           </br>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>

<br />



<br />
<asp:updatepanel id="UP_CLO" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneCLO" CodiceSezione="CLO" Descrizione="<%$ Resources:Common, ltl_CentriLogisticiOperativi%>" UpdatePanelID="UP_CLO">
            <uc1:GestioneFornitori ID="GestioneFornitoriCLO" runat="server" Nome="CLO" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="UP_Forn" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneFornitoriEsterni" CodiceSezione="FORN" Descrizione="<%$ Resources:Common, ltl_FornitoriEsterni%>" UpdatePanelID="UP_Forn">
            <uc1:GestioneFornitori ID="GestioneFornitoriEsterni" runat="server" Nome="FornitoreEsterno" />
        </Gec:GeSezione>   
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="UP_Veicoli" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneVeicoliCoinvolti" CodiceSezione="VECOI" Descrizione="<%$ Resources:Common, ltl_VeicoliCoinvolti%>" UpdatePanelID="UP_Veicoli">
            <table class="Modello" cellpadding="20" cellspacing="20">
           <tr>
               <td>
                   <Gec:GeCheckBox runat="server" ID="chk_VeicoliIgnoti" Text="<%$ Resources:Common, ltl_VeicoloIgnoto%>" />

               </td>
               <td>
                   <Gec:GeCheckBox runat="server" ID="chk_VeicoliDaRichiedereFFOO" Text="<%$ Resources:Common, ltl_VeicoloNonPresenti%>" />
               </td>
           </tr>
           </table>
            <uc1:GestioneVeicoli id="GestioneVeicoliPratica" runat="server" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="UP_Info" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezione_InformazioniAggiuntiveSversamento" CodiceSezione="INFOAGG" Descrizione="<%$ Resources:Common, ltl_InformazioniAggiuntiveSversamento%>" UpdatePanelID="UP_Info">
            <Gec:GeGridView ID="GeGridViewInformazioniAggiuntive" runat="server" AutoGenerateColumns="False" ShowHeader="false">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <%#DataBinder.Eval(Container.DataItem, "TipoTariffario.Nome")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                           <Gec:GeTextBox ID="txt_Tariffario_Valore"  OnTextChanged="ValueChangeTariffario" runat="server" CampoDB="Valore" TipoCampo="Numerico" />
                           <Gec:GeCheckBox ID="chk_Tariffario_Valore" OnCheckedChanged="ValueChangeTariffario" runat="server" CampoDB="Valore" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
            <br />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Descrizione%>"/>&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Incidente%>"/>
            <br />
            <Gec:GeTextBox Columns="120" ID="txt_Descrizione" runat="server" TextMode="MultiLine" Rows="4" CampoDB="DescrizioneIncidente" />
            <br />
            <br />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Note%>"/>&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Recapiti%>"/>
            <br />
            <Gec:GeTextBox TextMode="MultiLine" Rows="4" Columns="120" ID="txt_Note"  runat="server" CampoDB="note" />
            <br />
            <br />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_NoteEnteGestore%>"/>
            <br />
            <Gec:GeTextBox TextMode="MultiLine" Rows="4" Columns="120" ID="txt_NoteGestore"  runat="server" CampoDB="NoteGestore" />
            <br />
            <br />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Incidente%>"/> <Gec:GeRadioButtonList runat="server" id="rbl_Casualita" CampoDB="IDCasualitaIncidente" RepeatDirection="Horizontal">
<%--                        <asp:ListItem Text="Nessun ferito" Value="0" />
                        <asp:ListItem Text="Feriti" Value="1" />
                        <asp:ListItem Text="Morti" Value="2" />--%>
                      </Gec:GeRadioButtonList>
            <br />
            <br />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Meteo%>"/>
            <br />
                    <Gec:GeRadioButtonList  RepeatDirection="Horizontal" ID="rdbl_Meteo" runat="server">
                        <asp:ListItem Text="<%$ Resources:Common, ltl_Sole%>" Value="1" />
                        <asp:ListItem Text="<%$ Resources:Common, ltl_Nebbia%>" Value="2" />
                        <asp:ListItem Text="<%$ Resources:Common, ltl_Pioggia%>" Value="3" />
                        <asp:ListItem Text="<%$ Resources:Common, ltl_Grandine%>" Value="4" />
                        <asp:ListItem Text="<%$ Resources:Common, ltl_Neve%>" Value="5" />
                    </Gec:GeRadioButtonList>
             <br />
             <br />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_FondoStradale%>"/>
            <br />
            <Gec:GeRadioButtonList  RepeatDirection="Horizontal" ID="rdbl_FondoStradale" runat="server">
                    <asp:ListItem Text="<%$ Resources:Common, ltl_Asciutto%>" Value="1" />
                    <asp:ListItem Text="<%$ Resources:Common, ltl_Bagnato%>" Value="2" />
                    <asp:ListItem Text="<%$ Resources:Common, ltl_Ghiacciato%>" Value="3" />
                    <asp:ListItem Text="<%$ Resources:Common, ltl_Innevato%>" Value="4" />
                    </Gec:GeRadioButtonList>
        </Gec:GeSezione> 
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="UP_TipoInc" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneTipoIncidente" Descrizione="Tipo incidente" CodiceSezione="TIPO" UpdatePanelID="UP_TipoInc">
            <Gec:GeRadioButtonList runat="server" id="rbl_TipoIncidente" CampoDB="IDTipoTariffarioTipoIncidente" RepeatDirection="Horizontal" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>

<br />
<asp:updatepanel id="UP_IntCompl" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="sez_InterventoComplesso" Descrizione="<%$ Resources:Common, ltl_InterventoComplesso%>" CodiceSezione="IntComp" UpdatePanelID="UP_IntCompl">
           <table>
               <tr>
                   <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_InterventoComplesso%>"/></td>
                   <td><Gec:GeCheckBox ID="chk_InterventoComplesso" runat="server" CampoDB="InterventoComplesso" Checked='<%#eval("InterventoComplesso")%>' /></td>
               </tr>
               <tr runat="server" id="Tr_InterventoComplesso">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataAttivazioneServizio%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="Txt_DataRichiestaAttestazioneServizio" runat="server"  CampoDB="DataRichiestaAttestazioneServizio" TipoCampo="DataEstesa" Text='<%#eval("DataRichiestaAttestazioneServizio")%>'/>
                        <Gec:GeLinkButton ID="Cmd_DataRichiestaAttestazioneServizio" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="Txt_DataRichiestaAttestazioneServizio"/>
                    </td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataAttestazioneServizio%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="Txt_DataRicezioneAttestazioneServizio" runat="server"  CampoDB="DataRicezioneAttestazioneServizio" TipoCampo="DataEstesa" Text='<%#eval("DataRicezioneAttestazioneServizio")%>'/>
                        <Gec:GeLinkButton ID="Cmd_DataRicezioneAttestazioneServizio" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="Txt_DataRicezioneAttestazioneServizio"/>
                    </td>
               </tr>
           </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>
<br />
<asp:updatepanel id="UP_Verbale" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezione_Verbale" CodiceSezione="VERBALE" Descrizione="<%$ Resources:Common, ltl_Verbale%>" UpdatePanelID="UP_Verbale">               
            <table class="Modello">
                <tr runat="server" id="Tr_DateVerbale">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_VerificaPratica%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataRichiestaVerbale" runat="server"  CampoDB="DataRichiestaVerbale" TipoCampo="DataEstesa" Text='<%#eval("DataRichiestaVerbale")%>'/>
                        <Gec:GeLinkButton ID="cmd_DataRichiestaVerbale" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataRichiestaVerbale"/>
                    </td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataAcquisizioneModulo%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataAcquisizioneVerbale" runat="server"  CampoDB="DataAcquisizioneVerbale" TipoCampo="DataEstesa" Text='<%#eval("DataAcquisizioneVerbale")%>'/>
                        <Gec:GeLinkButton ID="cmd_DataAcquisizioneVerbale" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataAcquisizioneVerbale"/>
                    </td>
                </tr>
                <tr runat="server" id="Tr_DateFoto">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataAcquisizioneFoto%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataAcquisizioneFoto" runat="server"  CampoDB="DataAcquisizioneFoto" TipoCampo="DataEstesa" Text='<%#eval("DataAcquisizioneFoto")%>'/>
                        <Gec:GeLinkButton ID="cmd_DataAcquisizioneFoto" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataAcquisizioneFoto"/>
                    </td>
                     <td  colspan="2"><Gec:GeCheckBox ID="chk_FotoNonPermesse" runat="server" Text="<%$ Resources:Common, ltl_FotoNonPermesse%>"/></td>
                </tr>
                 <tr runat="server" id="Tr_DateVerbaleIntegrale">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_RichiestaRicostruzione%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataRichiestaVerbaleIntegrale" runat="server"  CampoDB="DataRichiestaVerbaleIntegrale" TipoCampo="DataEstesa" Text='<%#eval("DataRichiestaVerbaleIntegrale")%>'/>
                        <Gec:GeLinkButton ID="cmd_DataRichiestaVerbaleIntegrale" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataRichiestaVerbaleIntegrale"/>
                    </td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_AcquisizioneRicostruzioneFatti%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataAcquisizioneVerbaleIntegrale" runat="server"  CampoDB="DataAcquisizioneVerbaleIntegrale" TipoCampo="DataEstesa" Text='<%#eval("DataAcquisizioneVerbaleIntegrale")%>'/>
                        <Gec:GeLinkButton ID="cmd_DataAcquisizioneVerbaleIntegrale" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataAcquisizioneVerbaleIntegrale"/>
                        <Gec:GeCheckBox ID="chk_VerbaleIntegraleLetto" runat="server" Etichetta="<%$ Resources:Common, ltl_VerbaleLetto%>" CampoDB="VerbaleIntegraleLetto" />
                    </td>
                </tr>
                <tr runat="server" id="Tr_DateVerbaleIntegrale1">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_GiorniScadenzaRichiesta%>"/></td>
                    <td>
                        <Gec:GeTextBox ID="txt_Scadenza" runat="server" Columns="5"  CampoDB="ScadenzaRichiestaVerbale" TipoCampo="Intero" Text='<%#eval("ScadenzaRichiestaVerbale")%>'/>
                        <Gec:GeCheckBox ID="chk_penale" runat="server" Etichetta="<%$ Resources:Common, ltl_Penale%>" CampoDB="Penale" />
                    </td>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_NascondiModuloAllaCompagnia" runat="server" Etichetta="<%$ Resources:Common, ltl_NascondiVerbaleIntegrale%>" CampoDB="NascondiModuloAllaCompagnia" />
                    </td>
                </tr>
                <tr runat="server" id="Tr_check_verbali">
                    <td colspan="4">
                        <Gec:GeCheckBox ID="chk_ModuloFirmatoSulPosto" Etichetta="<%$ Resources:Common, ltl_ModuloFirmatoSulPosto%>" runat="server" CampoDB="ModuloFirmatoSulPosto" />
                        <Gec:GeCheckBox ID="chk_InviatoFax" Etichetta="<%$ Resources:Common, ltl_InviatoFax%>" runat="server" CampoDB="FaxRichiestaVerbaleInviato" />
                    </td>
                </tr>
                <tr runat="server" id="Tr_StatoAmministrativo">
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_StatoAmministrativo%>"/></td>
                    <td><Gec:GeDropDownList ID="ddl_StatoAmministrativo" runat="server" CampoDB="IDStatoAmministrativo" Obbligatorio="true" /></td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DettaglioStatoAmministrativo%>"/></td>
                    <td><Gec:GeDropDownList ID="ddl_DettaglioStatoAmministrativo" runat="server" CampoDB="IDDettaglioStatoAmministrativo"  /></td>
                </tr>
                <tr runat="server" id="Tr_StatoAmministrativo1">
                    <td colspan="4">
                        <Gec:GeCheckBox runat="server" ID="chk_BloccaPagamenti" Text="<%$ Resources:Common, ltl_BloccaPagamenti%>" CampoDB="BloccaPagamenti" />
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>


<gec:gesezione runat="server" id="GeSezioneComandi" descrizione="<%$ Resources:Common, ltl_Comandi%>"> 
    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
            <ul id="ul_Bottoni" class="Bottoni">
                <li><Gec:GeLinkButton id="cmd_Inserisci" runat="server"     Text="<%$ Resources:Common, ltl_InserisciPratica%>" ImageUrl="~/images/master/bottoni/InserisciDoc.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_SavaInBozza" runat="server"   Text="<%$ Resources:Common, ltl_Salva%>" ImageUrl="~/images/master/bottoni/InserisciDoc.png" Visible="false" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_InvioNotifica" runat="server" Text="<%$ Resources:Common, ltl_InviaNotifica%>" ImageUrl="~/images/master/bottoni/notification_bell.png" Visible="false" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_ChiudiPratica" runat="server" Text="<%$ Resources:Common, ltl_ChiudiPratica%>" ImageUrl="~/images/master/bottoni/SalvaDoc.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_Annulla" runat="server"       Text="<%$ Resources:Common, ltl_AnnullaPratica%>" ImageUrl="~/images/master/bottoni/eliminaDoc.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_stampaModulo" runat="server"  Text="<%$ Resources:Common, ltl_StampaModulo%>" ImageUrl="~/images/master/bottoni/Stampa.png" CommandArgument="StampaSversamento.rdlc" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_stampa" runat="server"        Text="<%$ Resources:Common, ltl_Stampa%>" ImageUrl="~/images/master/bottoni/Stampa.png" CommandArgument="Pratica.rdlc" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_stampaRichiestaVerbale"      Text="<%$ Resources:Common, ltl_RichiestaVerbale%>" runat="server" ImageUrl="~/images/master/bottoni/Stampa.png" CommandArgument="RichiestaVerbale.rdlc" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_CollegaTrasparenza"              Text="<%$ Resources:Common, ltl_GeneraTrasparenza%>" runat="server" ImageUrl="~/images/master/bottoni/InserisciDoc.png" Visible="false" SingoloClickContainer="ul_Bottoni" /></li>
            </ul>
        </ContentTemplate>
       <Triggers>
            <asp:PostBackTrigger ControlID="cmd_stampa" />
            <asp:PostBackTrigger ControlID="cmd_stampaRichiestaVerbale" />
            <asp:PostBackTrigger ControlID="cmd_stampaModulo" />
        </Triggers>
    </asp:UpdatePanel>
</gec:gesezione>

<asp:panel id="pnl_Popup" runat="server" cssclass="popupHover" />
<uc2:gepopup id="GePopUp1" runat="server" />


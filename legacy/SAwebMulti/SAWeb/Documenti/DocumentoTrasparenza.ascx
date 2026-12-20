<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="DocumentoTrasparenza.ascx.vb" Inherits="SAWeb.DocumentoTrasparenza" %>
<%@ Register Src="~/ComponentiTemplate/ComponentiDocumenti/VeicoliTrasparenza.ascx" TagName="GeVeicoliTrasparenza" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeIndirizzo.ascx" TagName="GeIndirizzo" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeRicercaFornitori.ascx" TagName="GeRicercaFornitori" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeTrattaEvento.ascx" TagName="GeTrattaEvento" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GePopUp.ascx" TagName="GePopUp" TagPrefix="uc2" %>
<%@ Register Src="~/ComponentiTemplate/ComponentiDocumenti/GeChiamante.ascx" TagName="GeChiamante" TagPrefix="Gec" %>

<asp:UpdatePanel ID="Up_GenDt" runat="server">
    <ContentTemplate>

        <Gec:GeSezione runat="server" ID="Sez_InfoInserimento" Descrizione="<%$ Resources:Common,ltl_InfoInserimento%>" CodiceSezione="GenInIns" UpdatePanelID="Up_GenDt">
            <table class="Modello">
                <tr>
                    <td>
                        <asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_DataIcidente%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataIncidente" runat="server" TipoCampo="DataEstesa" />&nbsp;
                                <Gec:GeLinkButton ID="btnImg_DataIncidente" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataIncidente" />
                    </td>
                    <td>
                        <Gec:GeLabel ID="lbl_UtenteInserimento" runat="server" CampoDB="UtenteInserimento" /></td>
                </tr>
            </table>
        </Gec:GeSezione>
        <Gec:GeSezione runat="server" ID="GeSezioneDatiGenerali" Descrizione="<%$ Resources:Common,ltl_DateGenerali%>" CodiceSezione="GenDt" UpdatePanelID="Up_GenDt">
            <table class="Modello">
                <tr>
                    <td>
                        <asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_UltimaModifica%>" /></td>
                    <td>
                        <Gec:GeLabel ID="lbl_DataOperazione" runat="server" CampoDB="DataOperazione" TipoCampo="DataEstesa" /></td>
                    <td>
                        <Gec:GeLabel ID="lbl_UtenteOperatore" runat="server" CampoDB="UtenteOperatore" /></td>
                </tr>
                <tr>
                    <td>
                        <asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_ChiusuraSinistro%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="txt_DataChiusura" runat="server" TipoCampo="DataEstesa" />&nbsp;
                        <Gec:GeLinkButton ID="lnb_DataChiusura" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataChiusura" />
                    <td>
                        <Gec:GeLabel ID="lbl_UtenteChiusura" runat="server" CampoDB="UtenteChiusura" /></td>
                </tr>
                <tr runat="server" id="tr_Pratica" visible="false">
                    <td>
                        <asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_PraticaSversamentCollegata%>" /></td>
                    <td>
                        <Gec:GeHyperLink runat="server" ID="lnk_Pra" Target="_blank" /></td>
                </tr>
                <tr>
                    <td>
                        <asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_DataImportazioneDW%>" /></td>
                    <td>
                        <Gec:GeLabel ID="lbl_DigiWrite" runat="server" CampoDB="DataImportazioneDigiWrite" /></td>
                </tr>
            </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="up_Dove" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Dove" runat="server" CodiceSezione="DOVE" Descrizione="<%$ Resources:Common,ltl_LuogoIncidente%>" UpdatePanelID="up_Dove">
            <%--            <Gec:GeGridView ID="gv_ListaChiamate" runat="server" AutoGenerateColumns="false" Caption="<%$ Resources:Common,ltl_DatiScatoleNere%>" CaptionWrap="false">
                <Columns>
                    <asp:BoundField HeaderText="Codice Scatola" DataField="CodiceScatola" />
                    <asp:BoundField HeaderText="Chiamante" DataField="DenominazioneChiamante" />
                    <asp:BoundField HeaderText="Comune" DataField="ComuneChiamante" />
                    <asp:BoundField HeaderText="Tipo strada" DataField="TipoStrada" />
                    <asp:TemplateField HeaderText="indirizzo">
                        <ItemTemplate>
                            <%#Eval("indirizzo")%><br />
                            <%#Eval("cap")%> <%#Eval("comune")%> (<%#Eval("provincia")%>)
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>--%>

            <%--<asp:Panel runat="server" id="pnl_DatiSMSApp">
                <table>
                    <caption style="text-align:left;font-weight:bold;padding-left:5px">Dati SMS APP</caption>
                    <tr>
                        <td style="vertical-align:top">
                            <table class="Tabella1">
                                <tr>
                                    <th>Tipologia</th>
                                    <td><asp:Literal runat="server" ID="ltr_TipologiaSMSAPP" /></td>
                                </tr>
                                <tr>
                                    <th>Localizzazione</th>
                                    <td>
                                        Provincia: <asp:Literal runat="server" ID="ltr_ProvinciaSMSAPP" />
                                        <br />
                                        Comune: <asp:Literal runat="server" ID="ltr_ComuneSPSAPP" />
                                        <br />
                                        Indirizzo: <asp:Literal runat="server" ID="ltr_IndirizzoSMSAPP" />
                                    </td>
                                </tr>
                                <tr>
                                    <th>Condizioni</th>
                                    <td>
                                        Meteo: <asp:Literal runat="server" ID="ltr_MeteoSMSAPP" />
                                        <br />
                                        Fondo Stradale: <asp:Literal runat="server" ID="ltr_FondoStradaleSMSAPP" />
                                    </td>
                                </tr>
                                <tr>
                                    <th>Testimoni</th>
                                    <td>
                                        <asp:CheckBox runat="server" ID="chk_PresenzaTestimoniSMSAPP" Text="Presenza" TextAlign="Left" Enabled="false" />
                                        Numero: <asp:Literal runat="server" ID="ltr_NumeroTestimoniSMSAPP" />
                                    </td>
                                </tr>
                                 <tr>
                                    <th>Feriti</th>
                                    <td>
                                        <asp:CheckBox runat="server" ID="chk_PresenzaFeritiSMSAPP" Text="Presenza" TextAlign="Left" Enabled="false" />
                                        Numero: <asp:Literal runat="server" ID="ltr_NumeroFeritiSMSAPP" />
                                    </td>
                                </tr>
                                <tr>
                                    <th>Note</th>
                                    <td><asp:Literal runat="server" ID="ltr_NoteSMSAPP" /></td>
                                </tr>
                            </table>

                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeGridView ID="gv_VeicoliSMSAPP" runat="server" AutoGenerateColumns="false" Caption="Veicoli SMS APP" CaptionWrap="false">
                                <Columns>
                                    <asp:BoundField HeaderText="Marca" DataField="Marca" />
                                    <asp:BoundField HeaderText="Modello" DataField="Modello" />
                                    <asp:BoundField HeaderText="Targa" DataField="Targa" />
                                    <asp:BoundField HeaderText="Assicurazione" DataField="Assicurazione" />
                                    <asp:CheckBoxField HeaderText="In parcheggio" DataField="Inparcheggio" ReadOnly="true" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField HeaderText="Marca" DataField="Marca" />
                                    <asp:BoundField HeaderText="n.ro Occupanti" DataField="NumeroOccupanti" ItemStyle-HorizontalAlign="Right" />
                                </Columns>
                            </Gec:GeGridView>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:LinkButton ID="cmd_InviaProtocolloPerSMS" runat="server" Text="Invia Protocollo tramite SMS" CausesValidation="false" />
                <asp:Label ID="lbl_EsitoInviaProtocolloPerSMS" runat="server" EnableViewState="false" ForeColor="Red" />
                <br />
            </asp:Panel>--%>
            <Gec:GeTrattaEvento ID="GeTrattaEvento1" runat="server" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="Up_Chiamante" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Chiamante" runat="server" CodiceSezione="CHI" Descrizione="<%$ Resources:Common,ltl_Chiamante%>" UpdatePanelID="Up_Chiamante">
            <Gec:GeChiamante ID="Chiamante1" runat="server" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="up_Operatore" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Operatore" runat="server" CodiceSezione="OP" Descrizione="<%$ Resources:Common,ltl_OperatoreInt%>" UpdatePanelID="up_Operatore">
            <table>
                <tr>
                    <td style="vertical-align: top">
                        <table>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_ProvinciaOperatoreIntervenuto%>" /></td>
                                <td>
                                    <Gec:GeAutoCompleter runat="server" ID="AUT_Provincia" ServiceMethod="GetProvince" OnValoreSettato="SetItemCompleter" CampoDB="IDProvincia" ContextKey="-1" Columns="45" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_CLO%>" /></td>
                                <td>
                                    <Gec:GeDropDownList runat="server" ID="DDL_Operatore" Adattabile="true" CampoDB="Operatore.ID" AutoPostBack="true" />
                                    <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" Visible="false" />
                                    <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server" TargetControlID="img_contatti"
                                        PopupControlID="pnl_Popup" PopupPosition="Right" DynamicContextKey='-1' DynamicServiceMethod="getContattiFornitori"
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx" DynamicControlID="pnl_Popup" OffsetX="0"
                                        OffsetY="0" PopDelay="50">
                                    </AjaxTool:HoverMenuExtender>
                                    <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" Visible="false" runat="server" ID="img_NoteSalaOperativa" />
                                    <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                        TargetControlID="img_NoteSalaOperativa"
                                        PopupControlID="Pnl_NoteSalaOperativa"
                                        PopupPosition="Right"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                                    </AjaxTool:HoverMenuExtender>
                                    <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                                        <asp:Literal runat="server" ID="ltr_NoteSalaOperativa" Text='' />
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Chiamata%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataChiamata" runat="server" TipoCampo="DataEstesa" />&nbsp;
                                    <Gec:GeLinkButton ID="GeLinkButton2" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataChiamata" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_PresaInCa%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataPresaInCarico" runat="server" TipoCampo="DataEstesa" />&nbsp;
                                    <Gec:GeLinkButton ID="GeLinkButton3" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataPresaInCarico" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_NoteSullaNotifica%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_NoteNotifica" TextMode="MultiLine" Rows="3" runat="server" TipoCampo="Testuale" />&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_Arrivo%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataArrivo" runat="server" TipoCampo="DataEstesa" />&nbsp;
                                    <Gec:GeLinkButton ID="GeLinkButton1" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataArrivo" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_LatitudineArrivo%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_LatitudineArrivoOperatore" runat="server" Decimali="10" TipoCampo="Numerico" SolaLettura="true" />&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Literal ID="Literal13" runat="server" Text="<%$ Resources:Common,ltl_LongitudineArrivo%>" /></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_LongitudineArrivoOperatore" runat="server" Decimali="10" TipoCampo="Numerico" SolaLettura="true" />&nbsp;<Gec:GeHyperLink ID="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                                </td>
                            </tr>

                            <tr>
                                <td><span title="Mezzo intervenuto">
                                    <asp:Literal ID="Literal14" runat="server" Text="<%$ Resources:Common,ltl_Mezzo%>" /></span></td>
                                <td>
                                    <Gec:GeDropDownList ID="ddl_mezzo" CampoDB="Mezzo.ID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td><span title="Mezzo intervenuto">
                                    <asp:Literal ID="Literal15" runat="server" Text="<%$ Resources:Common,ltl_CompilatoreModulo%>" /></span></td>
                                <td>
                                    <Gec:GeTextBox ID="txt_CompilatoreModulo" CampoDB="CompilatoreModulo" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align: top; border-left: 1px solid #c0c0c0">
                        <asp:Repeater runat="server" ID="rpt_ContatoreMezzi">
                            <HeaderTemplate>
                                <b>
                                    <asp:Literal ID="Literal14" runat="server" Text="<%$ Resources:Common,ltl_StatisticaMezziIntervenuti%>" /></b>
                                <br />
                                <table class="Tabella1" style="margin-left: 20px;">
                                    <tr>
                                        <th>
                                            <asp:Literal ID="Literal16" runat="server" Text="<%$ Resources:Common,ltl_TipoMezzo%>" /></th>
                                        <th>
                                            <asp:Literal ID="Literal17" runat="server" Text="<%$ Resources:Common,ltl_Contatore%>" /></th>
                                    </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%# DataBinder.Eval(Container.DataItem, "TipoMezzo")%></td>
                                    <td><%# DataBinder.Eval(Container.DataItem, "Contatore")%></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="up_Generali" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Info" runat="server" CodiceSezione="INFO" Descrizione="<%$ Resources:Common,ltl_InformazioniDocumentoTrasparenza%>" UpdatePanelID="up_Generali">
            <table>
                <tr>
                    <td>
                        <asp:Literal ID="Literal17" runat="server" Text="<%$ Resources:Common,ltl_CorpoIntervenuto%>" /></td>
                    <td colspan="3">
                        <Gec:GeTextBox ID="txtCorpoIntervenuto" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_PertDanneggiate" Text="<%$ Resources:Common,ltl_PertinenzeDanneggiate%>" runat="server" />
                    </td>
                    <td>
                        <Gec:GeCheckBox ID="chk_CAI" Text="CAI" runat="server" />
                    </td>
                    <td>
                        <Gec:GeCheckBox ID="chk_PRA" Text="PRA" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_PresenzaFeriti" Text="<%$ Resources:Common,ltl_presenzaFeriti%>" runat="server" />
                    </td>
                    <td colspan="2" style="vertical-align: bottom;">
                        <asp:Literal ID="Literal18" runat="server" Text="<%$ Resources:Common,ltl_NumeroFeriti%>" />&nbsp;<Gec:GeTextBox ID="txt_NumeroFeriti" TipoCampo="Intero" Columns="3" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_PresenzaTestimoni" Text="<%$ Resources:Common,ltl_PresenzaTestimoni%>" runat="server" />
                    </td>
                    <td>
                        <Gec:GeCheckBox ID="chk_NumTestimoniVer" runat="server" Text="<%$ Resources:Common,ltl_Verificato%>" />
                    </td>
                    <td>
                        <Gec:GeCheckBox ID="chk_NumTestimoniRif" runat="server" Text="<%$ Resources:Common,ltl_Riferito%>" />
                    </td>
                    <td style="vertical-align: bottom;">
                        <asp:Literal ID="Literal19" runat="server" Text="<%$ Resources:Common,ltl_NumeroTestimoni%>" />&nbsp;<Gec:GeTextBox ID="txt_NumeroTestimoni" Columns="3" TipoCampo="Intero" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_Pedoni" Text="<%$ Resources:Common,ltl_PresenzaPedoni%>" runat="server" />
                    </td>
                    <td colspan="2" style="vertical-align: bottom;">
                        <asp:Literal ID="Literal20" runat="server" Text="<%$ Resources:Common,ltl_NumeroPedoni%>" />&nbsp;<Gec:GeTextBox ID="txt_NumPedoni" TipoCampo="Intero" Columns="3" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_Morti" Text="<%$ Resources:Common,ltl_Morti%>" runat="server" />
                    </td>
                    <td colspan="2" style="vertical-align: bottom;">
                        <asp:Literal ID="Literal21" runat="server" Text="<%$ Resources:Common,ltl_NumeroMorti%>" />&nbsp;<Gec:GeTextBox ID="txt_NumeroMorti" TipoCampo="Intero" Columns="3" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="3">
                        <Gec:GeCheckBox ID="chk_NoFotoCorpo" Text="<%$ Resources:Common,ltl_FotoNoForzeOrdine%>" runat="server" />
                    </td>
                    <td colspan="2">
                        <Gec:GeCheckBox ID="chk_NoFotoCittadino" Text="<%$ Resources:Common,ltl_FotoNo%>" runat="server" />
                    </td>
                </tr>
                <tr>

                    <td colspan="4" style="text-align: center; padding-top: 10px"><b>
                        <asp:Literal ID="Literal22" runat="server" Text="<%$ Resources:Common,ltl_Meteo%>" /></b></td>
                </tr>
                <tr>
                    <td colspan="4">
                        <Gec:GeRadioButtonList RepeatDirection="Horizontal" ID="rdbl_Meteo" runat="server">
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Sole%>" Value="1" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Nebbia%>" Value="2" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Pioggia%>" Value="3" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Grandine%>" Value="4" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Neve%>" Value="5" />
                        </Gec:GeRadioButtonList></td>
                </tr>
                <tr>

                    <td colspan="4" style="text-align: center; padding-top: 10px"><b>
                        <asp:Literal ID="Literal23" runat="server" Text="<%$ Resources:Common,ltl_Fondostradale%>" /></b></td>
                </tr>
                <tr>
                    <td colspan="4">
                        <Gec:GeRadioButtonList RepeatDirection="Horizontal" ID="rdbl_FondoStradale" runat="server">
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Asciutto%>" Value="1" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Bagnato%>" Value="2" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Ghiacciato%>" Value="3" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Innevato%>" Value="4" />
                        </Gec:GeRadioButtonList></td>
                </tr>
                <tr>
                    <td colspan="2" style="padding-top: 10px"><b>
                        <asp:Literal ID="Literal24" runat="server" Text="<%$ Resources:Common,ltl_GravitaIncidente%>" /></b></td>
                    <td colspan="3" style="padding-top: 10px">
                        <Gec:GeRadioButtonList RepeatDirection="Horizontal" ID="rdl_GravitaIncidente" runat="server">
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Lieve%>" Value="1" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Medio%>" Value="2" />
                            <asp:ListItem Text="<%$ Resources:Common,ltl_Grave%>" Value="3" />
                        </Gec:GeRadioButtonList></td>
                </tr>
                <tr>
                    <td>
                        <asp:Literal ID="Literal25" runat="server" Text="<%$ Resources:Common,ltl_Note%>" /></td>
                    <td colspan="4">
                        <Gec:GeTextBox ID="txt_Note" TextMode="MultiLine" runat="server" Columns="60" Rows="5" Text="" TipoCampo="Testuale" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Literal ID="Literal26" runat="server" Text="<%$ Resources:Common,ltl_NoteEnteGestore%>" /></td>
                    <td colspan="4">
                        <Gec:GeTextBox ID="txt_NoteGestore" TextMode="MultiLine" runat="server" Columns="60" Rows="5" Text="" TipoCampo="Testuale" />
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="up_Veicoli" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Veicoli" runat="server" CodiceSezione="VEIC" Descrizione="<%$ Resources:Common,ltl_Veicoli%>" UpdatePanelID="up_Veicoli">
            <Gec:GeVeicoliTrasparenza ID="lis_Veicoli" runat="server" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="up_Allegati" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Allegati" runat="server" CodiceSezione="ALL" Descrizione="<%$ Resources:Common,ltl_AllegatiIncidente%>" UpdatePanelID="up_Allegati">
            <Gec:GeGridView ID="gv_Allegati" runat="server" AutoGenerateColumns="False" Caption="<%$ Resources:Common,ltl_ListaDocumenti%>" AllowPaging="false">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Allegato%>">
                        <ItemTemplate>
                            <Gec:GeRisorsaManager ID="Ris_Allegato" OnRisorsaCaricata="UpdateRisorsa" SoloImmagini="false" MostraLinkTestuale="true" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
            <Gec:GeLinkButton ID="lnk_AggiungiAllegato" runat="server" ImageUrl="~/images/simboli/add1_16x16.png" CausesValidation="false" Text="<%$ Resources:Common,ltl_AggiuntaAllegato%>" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
            <ul id="ul_Bottoni" class="Bottoni">
                <li>
                    <Gec:GeLinkButton ID="cmd_Inserisci" runat="server" Text="<%$ Resources:Common,ltl_InsDocTra%>" ImageUrl="~/images/master/bottoni/InserisciDoc.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li>
                    <Gec:GeLinkButton ID="cmd_SavaInBozza" runat="server" Text="<%$ Resources:Common,ltl_SalvaDocTRa%>" ImageUrl="~/images/master/bottoni/SalvaDoc.png" Visible="false" SingoloClickContainer="ul_Bottoni" /></li>
                <li>
                    <Gec:GeLinkButton ID="cmd_InvioNotifica" runat="server" Text="<%$ Resources:Common,ltl_inviaNotifica%>" ImageUrl="~/images/master/bottoni/notification_bell.png" Visible="false" SingoloClickContainer="ul_Bottoni" /></li>
                <li>
                    <Gec:GeLinkButton ID="cmd_CollegaPratica" runat="server" Text="<%$ Resources:Common,ltl_GeneraSversamento%>" ImageUrl="~/images/master/bottoni/InserisciDoc.png" Visible="false" SingoloClickContainer="ul_Bottoni" /></li>
                <li>
                    <Gec:GeLinkButton ID="cmd_Chiudi" runat="server" Text="<%$ Resources:Common,ltl_ChiuduDocTra%>" ImageUrl="~/images/master/bottoni/SalvaDoc.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li>
                    <Gec:GeLinkButton ID="cmd_Annulla" runat="server" Text="<%$ Resources:Common,ltl_AnnullaDocTra%>" ImageUrl="~/images/master/bottoni/eliminaDoc.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li>
                    <Gec:GeLinkButton ID="cmd_stampa" runat="server" Text="<%$ Resources:Common,ltl_Stampa%>" ImageUrl="~/images/master/bottoni/Stampa.png" CommandArgument="StampaTrasparenza.rdlc" SingoloClickContainer="ul_Bottoni" /></li>
            </ul>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmd_stampa" />
        </Triggers>
    </asp:UpdatePanel>
</Gec:GeSezione>

<Gec:GeRicercaFornitori ID="GeRicercaFornitori1" runat="server" />
<asp:Panel ID="Panel1" runat="server" CssClass="popupHover" />
<uc2:GePopUp ID="GePopUp1" runat="server" />
<asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />

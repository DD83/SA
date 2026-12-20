<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="DettaglioIterLiquidativo.ascx.vb" Inherits="SAWeb.DettaglioIterLiquidativo" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>

                    <Gec:GeSezione ID="Sz_Attività" Descrizione="Lista delle scadenze e delle attività svolte" runat="server" UpdatePanelID="up_generale">
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/Scadenza16x16.png" ID="cmd_AddScadenza" Text="Aggiungi una nuova scadenza" runat="server" CommandName="scadenza" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/mailPEC16x16.png" ID="cmd_AddPEC" Text="Invia una nuova PEC" runat="server" CommandName="mailPEC" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/attivita16x16.png" ID="cmd_AddAzione" Text="Aggiungi una nuova attività svolta" runat="server" CommandName="attivita" />
<%--                    <Gec:GeLinkButton ImageUrl="~/images/simboli/notifica16x16.png" ID="cmd_AddNotifica" Text="Aggiungi una nuova notifica" runat="server" CommandName="notifica" />--%>
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/notificapersonale16x16.png" ID="cmd_AddNotificaPersonale" Text="Aggiungi un messagio personale" runat="server" CommandName="notificaPersonale" />
                    <br /><br />
                    <asp:Repeater ID="rp_Attività" runat="server">
                        <HeaderTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <th colspan="2">
                                    </th>
                                    <th>
                                        Dati utente
                                    </th>
                                    <th>
                                        Descrizione attività/scadenza
                                    </th>
                                    <th>
                                        Data scadenza
                                    </th>
                                    <th>
                                        Allegati
                                    </th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td style="vertical-align:top; background-color: transparent; border: 0 none white"
                                    rowspan="2">
                                    <asp:Image ID="Image1" Visible='<%# Eval("TipoAzione.Codice")="scadenza" and Eval("ScadenzaChiusa")="true" %>'
                                        runat="server" ImageUrl='<%# "~/images/simboli/yes.png" %>' ToolTip='Scadenza chiusa' />
                                    <asp:Image ID="Image2" Visible='<%# Eval("TipoAzione.Codice")="scadenza" and not Eval("ScadenzaChiusa")="true" %>'
                                        runat="server" ImageUrl='<%# "~/images/simboli/attenzione1_16x16.png" %>' ToolTip='Scadenza da evadere' />
                                </td>
                                <td style="vertical-align:top" rowspan="2">
                                    <asp:Image ID="img_Azione" runat="server" ImageUrl='<%# "~/images/simboli/" & Eval("TipoAzione.Codice") & ".png" %>'
                                        ToolTip='<%#Eval("TipoAzione.DescrizioneTipo")%>' />
                                    <Gec:GeHidden runat="server" ID="hf_id" Value='<%#Eval("id")%>' />
                                </td>
                                <td style="vertical-align:top">
                                    <table>
                                        <tr>
                                            <td style="text-align:right;white-space:nowrap">
                                                <i>Inserito il:</i>
                                            </td>
                                            <td style="white-space:nowrap">
                                                <%#Eval("DataCreazione")%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align:right">
                                                <i>da:</i>
                                            </td>
                                            <td>
                                                <%#Eval("UtenteInserimento")%>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="vertical-align:top" runat="server" id="div" visible='<%# Eval("TipoAzione.Codice")<>"mailPEC" %>'>
                                    <%#Eval("Attività")%>
                                </td>
                                <td style="vertical-align:top" runat="server" id="div4" visible='<%# Eval("TipoAzione.Codice")="mailPEC" %>'>
                                   <table>
                                        <tr>
                                            <td style="text-align: right;white-space:nowrap;vertical-align:top">
                                                <i>Descrizione attività:</i>
                                            </td>
                                            <td>
                                                <%#Eval("Attività")%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: right;vertical-align:top">
                                                <i>Indirizzo PEC:</i>
                                            </td>
                                            <td>
                                                <%#Eval("IndirizzoPEC")%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: right;vertical-align:top">
                                                <i>Oggetto PEC:</i>
                                            </td>
                                            <td>
                                                <%#Eval("OggettoPEC")%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: right;vertical-align:top">
                                                <i>Testo PEC:</i>
                                            </td>
                                            <td>
                                                <%#Eval("TestoPEC")%>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="vertical-align:top">
                                    <Gec:GeLabel ID="lbl_DataScadenza" runat="server" Text='<%#Eval("DataScadenza")%>' />
                                </td>
                                <td style="vertical-align:top">
                                    <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server" ShowHeader="false">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-VerticalAlign="Top">
                                                <ItemTemplate>
                                                    <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </Gec:GeGridView>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="5">
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/mailPEC16x16.png" ID="cmd_AddPEC" Text="Collega una nuova PEC alla scadenza"
                                        runat="server" CommandName="mailPEC" CommandArgument='<%#Eval("ID") & "_" & Eval("Modello.id") %>' />
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/attivita16x16.png" ID="cmd_AddAzione" Text="Collega una nuova attività svolta alla scadenza"
                                        runat="server" CommandName="attivita" CommandArgument='<%#Eval("ID")%>' />
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/notifica16x16.png" ID="cmd_AddNotifica" Text="Invia una notifica alla compagnia"
                                        runat="server" CommandName="notifica" CommandArgument='<%#Eval("ID")%>' />
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/notifica16x16.png" ID="cmd_AccettaNotifica" Text="Accetta la notifica e avvia l'iter"
                                        runat="server" CommandName="AccettaNotifica" CommandArgument='<%#Eval("ID") & "_" & Eval("Modello.id") %>' />
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/notifica16x16.png" ID="cmd_RifiutaNotifica" Text="Rifiuta la notifica e avvia l'iter"
                                        runat="server" CommandName="RifiutaNotifica" CommandArgument='<%#Eval("ID") & "_" & Eval("Modello.id") %>' />
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/notificaPersonale16x16.png" ID="cmd_AddNotificaPersonale" Text="Invia un messaggio personale alla compagnia"
                                        runat="server" CommandName="notificaPersonale" CommandArgument='<%#Eval("ID")%>' />
                               </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        <SeparatorTemplate>
                            <tr runat="server" id="tr_sep">
                                <td colspan="6" style="background-color: transparent; border: 0 none white">
                                    <br />
                                    <br />
                                </td>
                            </tr>
                            <tr runat="server" id="tr_sep1">
                                <th colspan="2">
                                </th>
                                <th>
                                    Dati utente
                                </th>
                                <th>
                                    Descrizione attività/scadenza
                                </th>
                                <th>
                                    Data scadenza
                                </th>
                                <th>
                                    Allegati
                                </th>
                            </tr>
                        </SeparatorTemplate>
                    </asp:Repeater>
                </Gec:GeSezione>
                <asp:Panel runat="server" ID="pnl_popupScadenza" Style="display: none" CssClass="confirm-dialog">
            <div class="inner">
                <Gec:GeSezione ID="Sz_Scadenza" Descrizione="Crea una nuova scadenza" runat="server" UpdatePanelID="up_generale">
                <table>
                    <tr>
                        <td><b><i>Data scadenza</i></b></td>
                        <td colspan="2"><Gec:GeTextBox runat="server" ID="txt_dataScadenza" TipoCampo="DataEstesa" CampoDB="DataScadenza" /></td>
                        <td rowspan="3" style="vertical-align:top">
                            <Gec:GeGridView AutoGenerateColumns="false" ID="gv_AllegatiScadenza" runat="server" OnRowCommand="gv_Allegati_RowCommand" OnRowDataBound="gv_Allegati_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeLinkButton ID="cmd_RimuoviAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" CommandName="Cancella" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Allegati" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </Gec:GeGridView>
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top">
                            <b><i>Breve descrizione<br /> della scadenza</i></b><br />
                         </td>
                         <td colspan="2">
                            <Gec:GeTextBox runat="server" ID="txt_scadenza" TextMode="MultiLine" Rows="10" Columns="100"
                                CampoDB="Attività" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td style="vertical-align:top">
                            <Gec:GeLinkButton ImageUrl="~/images/simboli/allegati.png" ID="cmd_AllegaDocumentiSelezionatiScadenza" Text="Allega documenti selezionati" CommandArgument="Scadenza" runat="server" OnClick="AllegaDocumentiSelezionati" />
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeRisorsaManager ID="Risorsa_Scadenza" CampoDB="IDRisorsaAllegata" SolaLettura="false"
                                runat="server" MostraLinkTestuale="true" />
                        </td>
                    </tr>
                </table>
                <div class="base">
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaScadenza"
                        Text="Salva" runat="server" CommandName="Save" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/undo_16x16.png" ID="cmd_annullaScadenza"
                        Text="Annulla" runat="server" CommandName="Undo" />
                </div>
                </Gec:GeSezione>
            </div>
        </asp:Panel>
                <asp:Panel runat="server" ID="pnl_popupAzione" Style="display: none" CssClass="confirm-dialog">
            <div class="inner">
                <Gec:GeSezione ID="Sz_Azione" Descrizione="Registra un'attività svolta" runat="server" UpdatePanelID="up_generale">
                <table>
                    <tr>
                        <td colspan="3">
                            <b><i>Breve descrizione dell'attività svolta</i></b><br />
                            <br />
                            <Gec:GeTextBox runat="server" ID="txt_azione" TextMode="MultiLine" Rows="10" Columns="100"
                                CampoDB="Attività" />
                        </td>
                        <td rowspan="2" style="vertical-align:top">
                            <Gec:GeGridView AutoGenerateColumns="false" ID="gv_AllegatiAttività" runat="server" OnRowCommand="gv_Allegati_RowCommand" OnRowDataBound="gv_Allegati_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeLinkButton ID="cmd_RimuoviAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" CommandName="Cancella" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Allegati" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </Gec:GeGridView>
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top">
                            <span runat="server" id="sp_chekAttività">
                                <b><i>Chiudi la scadenza con questa attività</i></b><Gec:GeCheckBox ID="chk_chiudi" runat="server" CampoDB="ChiudiScadenza" Text="" />
                            </span>
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeLinkButton ImageUrl="~/images/simboli/allegati.png" ID="cmd_AllegaDocumentiSelezionatiAzione" Text="Allega documenti selezionati" CommandArgument="Azione" runat="server" OnClick="AllegaDocumentiSelezionati" />
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeRisorsaManager ID="Risorsa_Azione" CampoDB="IDRisorsaAllegata" SolaLettura="false" VisualizzaCome="Miniatura" 
                                runat="server" MostraLinkTestuale="true" />
                        </td>
                    </tr>
                </table>
                <div class="base">
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaAzione"
                        Text="Salva" runat="server" CommandName="Save" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/undo_16x16.png" ID="cmd_annullaAzione"
                        Text="Annulla" runat="server" CommandName="Undo" />
                </div>
                </Gec:GeSezione>
            </div>
        </asp:Panel>
                <asp:Panel runat="server" ID="pnl_popupPEC" Style="display: none" CssClass="confirm-dialog">
            <div class="inner">
                <Gec:GeSezione runat="server" ID="Sz_PEC" Descrizione="Crea un messaggio PEC" UpdatePanelID="up_generale">
                <table>
                    <tr>

                        <td style="vertical-align:top">
                            <b><i>Breve descrizione<br /> del messaggio</i></b><br />
                         </td>
                         <td style="vertical-align:top" colspan="2">
                            <Gec:GeTextBox runat="server" ID="txt_AttivitàPEC" TextMode="MultiLine" Rows="3" Columns="100"
                                CampoDB="Attività" />
                        </td>
                        <td rowspan="5" style="vertical-align:top">
                            <Gec:GeGridView AutoGenerateColumns="false" ID="gv_AllegatiPec" runat="server" OnRowCommand="gv_Allegati_RowCommand" OnRowDataBound="gv_Allegati_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeLinkButton ID="cmd_RimuoviAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" CommandName="Cancella" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Allegati" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </Gec:GeGridView>
                        </td>
                        <td rowspan="5" style="vertical-align:top">
                        <Gec:GeGridView AutoGenerateColumns="false" ID="gv_modelli" runat="server" DataKeyNames="ID" ShowFooter="true" >
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeCheckBox ID="chk_ModSeleziotato" runat="server" CausesValidation="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Modelli" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <%#Eval("Attività")%>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                        <Gec:GeLinkButton runat="server" ID ="cmd_generaTesto" Text="Genera testo..." OnClick="GeneraTestoEAllegaFile" ImageUrl="~/images/simboli/bacchetta.png" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                </Columns>
                               
                            </Gec:GeGridView>
                            </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top"><b><i>Indirizzo PEC</i></b></td>
                        <td style="vertical-align:top" colspan="2">
                            <Gec:GeAutoCompleter Columns="70"  ID="AUT_IndirizzoPEC" 
                                ServiceMethod="GetPecPratica" 
                                EseguiPostBack="true"
                                OnValoreSettato="SetItemCompleter"
                                OnValoreNonSelezionato="SetItemNonSelezionatoCompleter"
                                ContextKey="-1"
                                Text='<%#Eval("IndirizzoPEC")%>'
                                ValoreDB='<%#Eval("IndirizzoPEC")%>'
                                runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top">
                            <b><i>Oggetto PEC</i></b><br />
                         </td>
                         <td style="vertical-align:top" colspan="2">
                            <Gec:GeTextBox runat="server" ID="txt_OggettoPEC" TextMode="MultiLine" Rows="5" Columns="100"
                                CampoDB="OggettoPEC" />
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top">
                            <b><i>Testo PEC</i></b><br />
                         </td>
                         <td style="vertical-align:top" colspan="2">
                            <Gec:GeTextBox runat="server" ID="txt_TestoPEC" TextMode="MultiLine" Rows="20" Columns="100"
                                CampoDB="TestoPEC" />
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top">
                            <span runat="server" id="sp_chekPec">
                                <b><i>Chiudi la scadenza</i></b><Gec:GeCheckBox ID="chk_chiudiConPEC" runat="server" CampoDB="ChiudiScadenza" Text="" />
                            </span>
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeLinkButton ImageUrl="~/images/simboli/allegati.png" ID="cmd_AllegaDocumentiSelezionati" Text="Allega documenti selezionati" CommandArgument="Pec" runat="server" OnClick="AllegaDocumentiSelezionati" />
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeRisorsaManager ID="Risorsa_PEC" CampoDB="IDRisorsaAllegata" SolaLettura="false"
                                runat="server" MostraLinkTestuale="true" />
                        </td>
                    </tr>
                </table>
                <div class="base">
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaPEC" Text="Salva"
                        runat="server" CommandName="Save" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/undo_16x16.png" ID="cmd_annullaPEC"
                        Text="Annulla" runat="server" CommandName="Undo" />
                </div>
                </Gec:GeSezione>
            </div>
        </asp:Panel>
                <asp:Panel runat="server" ID="pnl_popupNotifica" Style="display: none" CssClass="confirm-dialog">
            <div class="inner">
                <Gec:GeSezione ID="GeSezione1" Descrizione="Invia una notifica alla compagnia" runat="server" UpdatePanelID="up_generale">
                <table>
                    <tr>
                        <td colspan="3">
                            <b><i>Inserisci qui il messaggio da inviare</i></b><br />
                            <br />
                            <Gec:GeTextBox runat="server" ID="GeTextBox1" TextMode="MultiLine" Rows="10" Columns="100"
                                CampoDB="Attività" />
                        </td>
                        <td rowspan="2" style="vertical-align:top">
                            <Gec:GeGridView AutoGenerateColumns="false" ID="gv_AllegatiNotifica" runat="server" OnRowCommand="gv_Allegati_RowCommand" OnRowDataBound="gv_Allegati_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeLinkButton ID="cmd_RimuoviAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" CommandName="Cancella" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Allegati" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </Gec:GeGridView>
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top">
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeLinkButton ImageUrl="~/images/simboli/allegati.png" ID="cmd_AllegaDocumentiSelezionatiNotifica" Text="Allega documenti selezionati" CommandArgument="Notifica" runat="server" OnClick="AllegaDocumentiSelezionati" />
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeRisorsaManager ID="Risorsa_Notifica" CampoDB="IDRisorsaAllegata" SolaLettura="false" VisualizzaCome="Miniatura" 
                                runat="server" MostraLinkTestuale="true" />
                        </td>
                    </tr>
                </table>
                <div class="base">
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaNotifica"
                        Text="Salva" runat="server" CommandName="Save" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/undo_16x16.png" ID="cmd_AnnullaNotifica"
                        Text="Annulla" runat="server" CommandName="Undo" />
                </div>
                </Gec:GeSezione>
            </div>
        </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:Button ID="cmd_fakeScadenza" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_Scadenza" runat="server" TargetControlID="cmd_fakeScadenza"
            PopupControlID="pnl_popupScadenza" CancelControlID="cmd_fakeScadenza" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>
        <asp:Button ID="cmd_fakeAzione" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_Azione" runat="server" TargetControlID="cmd_fakeAzione"
            PopupControlID="pnl_popupAzione" CancelControlID="cmd_fakeAzione" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>
        <asp:Button ID="cmd_fakePEC" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_PEC" runat="server" TargetControlID="cmd_fakePEC"
            PopupControlID="pnl_popupPEC" CancelControlID="cmd_fakePEC" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>

        <asp:Button ID="cmd_fakeNotifica" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_NOTIFICA" runat="server" TargetControlID="cmd_fakeNotifica"
            PopupControlID="pnl_popupNotifica" CancelControlID="cmd_fakeNotifica" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>

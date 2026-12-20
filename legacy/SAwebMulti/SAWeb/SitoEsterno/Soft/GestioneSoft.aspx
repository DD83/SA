<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="GestioneSoft.aspx.vb"
    Inherits="SAWeb.GestioneSoft" %>

<%@ Register Src="~/ComponentiTemplate/DettaglioIterLiquidativo.ascx" TagName="DettaglioIterLiquidativo" TagPrefix="uc1" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="Proforma" StileCentrale="true">
        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>
                <table>
                    <tr>
                        <td style="vertical-align: top; width: 60%">

                            <Gec:GeSezione ID="GeSezione3" Descrizione="Dati pratica e proforma" runat="server" UpdatePanelID="up_generale">
                                <table class="Modello">
                                    <tr>
                                        <td>
                                            <b><i>Numero pratica</i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_NumeroPratica" />
                                        </td>
                                        <td>
                                            <b><i>Data Sinistro</i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_DataSinistro" TipoCampo="DataBreve" />
                                        </td>
                                        <td>
                                            <b><i>Data acq. verbale</i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_DataAcquisizioneVerbale" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b><i>Numero proforma</i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_NumeroProforma" />
                                        </td>
                                        <td>
                                            <b><i>Data proforma</i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_DataProforma" TipoCampo="DataBreve" />
                                        </td>
                            <td>
                                <b><i><asp:Literal id="ltr_importoProforma" runat="server" Text="Importo proforma"></asp:Literal></i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_importoProforma" TipoCampo="Valuta" />
                            </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b><i>Comune</i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_comune" />
                                        </td>
                                        <td>
                                            <b><i>Indirizzo</i></b>
                                        </td>
                                        <td colspan="5">
                                            <Gec:GeLabel runat="server" ID="lbl_Indirizzo" />
                                            <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                                        </td>
                                    </tr>
                                    <tr>
                                                                <td style="vertical-align:top">
                                <b><i>Compagnie liquidatrici</i></b>
                            </td>
                            <td colspan="5" style="vertical-align:top">
                                <asp:Repeater ID="Rp_Liquidazioni" runat="server">
                                    <ItemTemplate>
                                        <Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("veicolo.Assicurazione.Persona.Denominazione")%>' />
                                        <br />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                                        </tr>
                                    <tr>
                                        <td>
                                            <b><i>Stato iter</i></b>
                                        </td>
                                        <td colspan="3">
                                            <Gec:GeDropDownList ID="ddl_StatoIter"  runat="server" CampoDB="IDStatoIter" AutoPostBack="true" />
                                        </td>
                                        <td colspan="2">
                                            <Gec:GeLinkButton ID="cmd_TornaIndietro"  runat="server" ImageUrl="~/images/simboli/back.png" Text="Torna alle liste generali..." ImageRight="true" />
                                        </td>
                                    </tr>

                                </table>

                            </Gec:GeSezione>
                        </td>
                        <td style="vertical-align: top">
                            <Gec:GeSezione ID="GeSezione1" Descrizione="Veicoli coinvoli" runat="server" UpdatePanelID="up_generale">
                                <asp:Repeater ID="rp_Veicoli" runat="server">
                                    <HeaderTemplate>
                                        <table class="Tabella1">
                                            <tr>
                                                <th>Targa
                                                </th>
                                                <th>Assicurazione
                                                </th>
                                                <th>Polizza
                                                </th>
                                                <th>Sinistro
                                                </th>
                                                <th>Ultima comunicazione
                                                </th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Targa" runat="server" Text='<%#Eval("Targa")%>' Font-Bold="true" />
                                            </td>
                                            <td>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti_Assicurazione" />
                                                            <AjaxTool:HoverMenuExtender ID="hm_contatti_Assicurazione" runat="server"
                                                                TargetControlID="img_contatti_Assicurazione"
                                                                PopupControlID="pnl_Popup"
                                                                PopupPosition="Right"
                                                                DynamicContextKey='<%# Eval("Assicurazione.ID") %>'
                                                                DynamicServiceMethod="getContattiAssicurazione"
                                                                DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                                                DynamicControlID="pnl_Popup"
                                                                OffsetX="0"
                                                                OffsetY="0"
                                                                PopDelay="50">
                                                            </AjaxTool:HoverMenuExtender>
                                                        </td>
                                                        <td>
                                                            <Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("Assicurazione.Persona.Denominazione")%>' />
                                                        </td>
                                                    </tr>
                                                </table>

                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Polizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Sinistro" runat="server" Text='<%#Eval("NumeroSinistro")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_UltimaComunicazione" runat="server"  />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </Gec:GeSezione>
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align: top">
                                                    <div style="border-width: 1px; 
                        border-style: solid;
                        border-color: #C0C0C0; 
                        background-color:#f0f9fa;
                        -webkit-border-radius:10px;
                                border-radius:10px;
                                padding: 5px;
                        ">
                            <Gec:GeSezione ID="Sz_Azione" Descrizione="Registra qui una nuova attività" runat="server" UpdatePanelID="up_generale">
                                <table>
                                    <tr>
                                        <td style="vertical-align: top">
                                            <b><i>Seleziona una causale</i></b>
                                        </td>
                                        <td style="vertical-align: top">
                                            <Gec:GeDropDownList runat="server" ID="ddl_causali" Obbligatorio="true" CampoDB="IDCausaleSoft" AutoPostBack="true" /><br />
                                            <Gec:GeDropDownList runat="server" ID="ddl_DettagliCausali" Obbligatorio="true" CampoDB="IDCausaleSoft" Visible="false" />
                                        </td>
                                        <td style="vertical-align: top">
                                            <Gec:GeRisorsaManager ID="Risorsa_Azione" CampoDB="IDRisorsaAllegata" SolaLettura="false" VisualizzaCome="Miniatura"
                                                runat="server" MostraLinkTestuale="true" />
                                        </td>
                                        <td rowspan="2" style="vertical-align: top">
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
                                        <td colspan="3" style="vertical-align: top">
                                            <b><i>Breve descrizione dell'attività svolta</i></b><br />
                                            <Gec:GeTextBox runat="server" ID="txt_azione" TextMode="MultiLine" Rows="4" Columns="100"
                                                CampoDB="Attività" />
                                            <asp:RequiredFieldValidator runat="server" ID="cv_1" Text="Campo obbligatorio" ErrorMessage="Campo obbligatorio" ForeColor="Red" Font-Bold="true" ControlToValidate="txt_azione" />
                                        </td>

                                    </tr>
                                </table>
                                <br />
                                <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaAzione"
                                    Text="Salva e invia l'attività svolta" runat="server" CommandName="Save" />
                                
                                <asp:CustomValidator Display="Dynamic" runat="server" ID="cv_3" text="Gestione SOFT in test. Impossibile salvare." ErrorMessage="Gestione SOFT in test. Impossibile salvare." ForeColor="Red" Font-Bold="true" ControlToValidate="txt_azione" />
                            </Gec:GeSezione>
                                                        </div>
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/notificapersonale16x16.png" ID="cmd_AddNotificaPersonale" Text="Aggiungi un messagio personale" runat="server" CommandName="notificaPersonale" CausesValidation="false" />
                    <br /><br />
                            <Gec:GeSezione ID="Sz_Attività" Descrizione="Lista delle scadenze e delle attività svolte" runat="server" UpdatePanelID="up_generale">
                                <asp:Repeater ID="rp_Attività" runat="server">
                                    <HeaderTemplate>
                                        <table class="Tabella1">
                                            <tr>
                                                <th colspan="2"></th>
                                                <th>Dati utente
                                                </th>
                                                <th>Descrizione attività/scadenza
                                                </th>
                                                <th>Data scadenza
                                                </th>
                                                <th>Allegati
                                                </th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
<%--                                        <tr>
                                            <td colspan="2"></td><th colspan="4">Targa: <%#Eval("Veicolo.targa")%> Compagnia: <%#Eval("Veicolo.Assicurazione.persona.denominazione")%></th>
                                        </tr>--%>
                                        <tr>
                                            <td style="vertical-align: top; background-color: transparent; border: 0 none white">
                                                <asp:Image ID="Image1" Visible='<%# (Eval("TipoAzione.Codice") = "scadenza" Or Eval("TipoAzione.Codice") = "notifica") And Eval("ScadenzaChiusa") = "true"%>'
                                                    runat="server" ImageUrl='<%# "~/images/simboli/yes.png" %>' ToolTip='Scadenza chiusa' />
                                                <asp:Image ID="Image2" Visible='<%# (Eval("TipoAzione.Codice") = "scadenza" Or Eval("TipoAzione.Codice") = "notifica") And Not Eval("ScadenzaChiusa") = "true"%>'
                                                    runat="server" ImageUrl='<%# "~/images/simboli/attenzione1_16x16.png" %>' ToolTip='Scadenza da evadere' />
                                            </td>
                                            <td style="vertical-align: top">
                                                <asp:Image ID="img_Azione" runat="server" ImageUrl='<%# "~/images/simboli/" & Eval("TipoAzione.Codice") & ".png" %>'
                                                    ToolTip='<%#Eval("TipoAzione.DescrizioneTipo")%>' />
                                                <Gec:GeHidden runat="server" ID="hf_id" Value='<%#Eval("id")%>' />
                                            </td>
                                            <td style="vertical-align: top">
                                                <table>
                                                    <tr>
                                                        <td style="text-align: right; white-space: nowrap">
                                                            <i>Compagnia:</i>
                                                        </td>
                                                        <td><b>
                                                            <%#Eval("Veicolo.Assicurazione.persona.denominazione")%></b>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="text-align: right; white-space: nowrap">
                                                            <i>Targa:</i>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <%#Eval("Veicolo.targa")%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="text-align: right; white-space: nowrap">
                                                            <i>Inserito il:</i>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <%#Eval("DataCreazione")%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="text-align: right">
                                                            <i>da:</i>
                                                        </td>
                                                        <td>
                                                            <%#Eval("UtenteInserimento")%>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="vertical-align: top" runat="server" id="div" visible='<%# Eval("TipoAzione.Codice")<>"mailPEC" %>'>
                                                <%#Eval("Attività")%>
                                            </td>
                                            <td style="vertical-align: top" runat="server" id="div4" visible='<%# Eval("TipoAzione.Codice")="mailPEC" %>'>
                                                <table>
                                                    <tr>
                                                        <td style="text-align: right; white-space: nowrap; vertical-align: top">
                                                            <i>Descrizione attività:</i>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Attività")%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="text-align: right; vertical-align: top">
                                                            <i>Indirizzo PEC:</i>
                                                        </td>
                                                        <td>
                                                            <%#Eval("IndirizzoPEC")%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="text-align: right; vertical-align: top">
                                                            <i>Oggetto PEC:</i>
                                                        </td>
                                                        <td>
                                                            <%#Eval("OggettoPEC")%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="text-align: right; vertical-align: top">
                                                            <i>Testo PEC:</i>
                                                        </td>
                                                        <td>
                                                            <%#Eval("TestoPEC")%>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="vertical-align: top">
                                                <Gec:GeLabel ID="lbl_DataScadenza" runat="server" Text='<%#Eval("DataScadenza")%>' />
                                            </td>
                                            <td style="vertical-align: top">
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
                                <td colspan="6">
<%--                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/notifica16x16.png" ID="cmd_AddNotifica" Text="Invia una notifica alla compagnia"
                                        runat="server" CommandName="notifica" CommandArgument='<%#Eval("ID")%>' />--%>
                                    <Gec:GeLinkButton 
                                        ImageUrl="~/images/simboli/notificaPersonale16x16.png" ID="cmd_AddNotificaPersonale" Text="Rispondi al messaggio privato." CausesValidation="false"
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
                                            <th colspan="2"></th>
                                            <th>Dati utente
                                            </th>
                                            <th>Descrizione attività/scadenza
                                            </th>
                                            <th>Data scadenza
                                            </th>
                                            <th>Allegati
                                            </th>
                                        </tr>
                                    </SeparatorTemplate>
                                </asp:Repeater>
                            </Gec:GeSezione>
                        </td>
                        <td style="vertical-align: top">
                            <Gec:GeSezione ID="FascicoloAllegati" Descrizione="File Collegati" runat="server" UpdatePanelID="up_generale">
                                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server" DataKeyNames="ID">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Selezione" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="chk_Star" Checked='<%#Eval("Evidenza")%>' ToolTip="Evidenza" />
                                                <AjaxTool:ToggleButtonExtender ID="ToggleStar" runat="server"
                                                    ImageWidth="15" ImageHeight="15"
                                                    TargetControlID="chk_Star"
                                                    CheckedImageAlternateText="In Evidenza"
                                                    UncheckedImageAlternateText=""
                                                    UncheckedImageUrl="~/images/simboli/StellaNo.png"
                                                    CheckedImageUrl="~/images/simboli/StellaSi.png" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Allegato" ItemStyle-VerticalAlign="Top">
                                            <ItemTemplate>
                                                <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nota">
                                            <ItemTemplate>
                                                <Gec:GeLabel ID="lbl_Nota" runat="server" Text='<%# Eval("Descrizione")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </Gec:GeGridView>
                            </Gec:GeSezione>
                        </td>
                    </tr>
                </table>

                            <asp:Panel runat="server" ID="pnl_popupAzione" Style="display: none" CssClass="confirm-dialog">
            <div class="inner">
                <Gec:GeSezione ID="GeSezione2" Descrizione="Rispondi al messaggio privato" runat="server" UpdatePanelID="up_generale">
                <table>
                    <tr>
                        <td colspan="3">
                            <b><i>Inserisci qui la risposta al messaggio</i></b><br />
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
                        </td>
                        <td style="vertical-align:top">
                            <Gec:GeRisorsaManager ID="Risorsa_Notifica" CampoDB="IDRisorsaAllegata" SolaLettura="false" VisualizzaCome="Miniatura" 
                                runat="server" MostraLinkTestuale="true" />
                        </td>
                    </tr>
                </table>
                <div class="base">
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaAzionePop" CausesValidation="false"
                        Text="Salva" runat="server" CommandName="Save" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/undo_16x16.png" ID="cmd_annullaAzione"  CausesValidation="false"
                        Text="Annulla" runat="server" CommandName="Undo" />
                </div>
                </Gec:GeSezione>
            </div>
        </asp:Panel>
                  <asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />
        <asp:Button ID="cmd_fakeAzione" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_Azione" runat="server" TargetControlID="cmd_fakeAzione"
            PopupControlID="pnl_popupAzione" CancelControlID="cmd_fakeAzione" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>

            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>
  
</asp:Content>
    

<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="GestioneRichiestaVerbaleInterna.aspx.vb"
    Inherits="SAWeb.GestioneRichiestaVerbaleInterna" %>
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

                            <Gec:GeSezione ID="GeSezione3" Descrizione="Dati della pratica" runat="server" UpdatePanelID="up_generale">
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
                                <b><i>Costo pratica</i></b>
                            </td>
                            <td colspan="3">
                                <Gec:GeLabel runat="server" ID="lbl_costoPratica" TipoCampo="Valuta" />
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
                                <b><i>Importo proforma</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_importoProforma" TipoCampo="Valuta" />
                            </td>
                            <td>
                                <b><i>Stato proforma</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_StatoProforma" />
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align:top">
                                <b><i>Importo liquidato</i></b>
                            </td>
                            <td style="vertical-align:top">
                                <Gec:GeLabel runat="server" ID="lbl_Totale" TipoCampo="Valuta" />
                            </td>
                            <td style="vertical-align:top">
                                <b><i>Dettagli liquidazioni</i></b>
                            </td>
                            <td colspan="5" style="vertical-align:top">
                                <asp:Repeater ID="Rp_Liquidazioni" runat="server">
                                    <ItemTemplate>
                                        <Gec:GeLabel ID="lbl_importo" runat="server" Text='<%#Eval("ImportoLiquidato")%>' TipoCampo="Valuta" /> (<Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("veicolo.Assicurazione.Persona.Denominazione")%>' /> - fat: <Gec:GeLabel ID="GeLabel1" runat="server" Text='<%#Eval("NumeroFattura")%>' /> - del: <Gec:GeLabel ID="GeLabel2" runat="server" Text='<%#Eval("DataLiquidazione")%>' TipoCampo="DataBreve" />)
                                        <br />
                                    </ItemTemplate>
                                </asp:Repeater>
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
                                        <td>
                                             <b><i>Verbalizzante</i></b>
                                        </td>
<td colspan="4">
                                                   <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" Visible="false" />
            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                        TargetControlID="img_contatti"
                        PopupControlID="pnl_Popup"
                        PopupPosition="Right"
                        DynamicContextKey='<%# Eval("IDFornitore")%>'
                        DynamicServiceMethod="getContattiFornitori" 
                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                        DynamicControlID="pnl_Popup"
                        OffsetX="0"
                        OffsetY="0"
                        PopDelay="50">
            </AjaxTool:HoverMenuExtender>
    <Gec:GeLabel runat="server" ID="lbl_Corpo" />
</td>

                                        <td colspan="3">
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
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Targa" runat="server" Text='<%#Eval("Targa")%>' Font-Bold="true" />
                                            </td>
                                            <td>
                                                            <Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("Assicurazione.Persona.Denominazione")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Polizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' />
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
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/notificapersonale16x16.png" ID="cmd_AddNotificaPersonale" Text="Invia un messagio al commerciale" runat="server" CommandName="notificaPersonale" CausesValidation="false" />
                    <%--<Gec:GeLinkButton ImageUrl="~/images/simboli/Scadenza16x16.png" ID="cmd_AddScadenza" Text="Aggiungi una nuova scadenza" runat="server" CommandName="scadenza" CausesValidation="false" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/attivita16x16.png" ID="cmd_AddAzione" Text="Aggiungi una nuova attività svolta" runat="server" CommandName="attivita" CausesValidation="false" />--%>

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

    <br />
                                                <Gec:GeLabel runat="server" ID="lbl_NuovoCorpo" Font-Bold="true" />
                                                   <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" Visible="false" />
            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                        TargetControlID="img_contatti"
                        PopupControlID="pnl_Popup"
                        PopupPosition="Right"
                        DynamicContextKey='<%# Eval("IDNuovoCorpo")%>'
                        DynamicServiceMethod="getContattiFornitori" 
                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                        DynamicControlID="pnl_Popup"
                        OffsetX="0"
                        OffsetY="0"
                        PopDelay="50">
            </AjaxTool:HoverMenuExtender>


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
                                    <Gec:gelinkbutton 
                                        ImageUrl="~/images/simboli/notificaPersonale16x16.png" ID="cmd_RispondiNotificaPersonale" Text="Rispondi al messaggio" CausesValidation="false"
                                        runat="server" CommandName="notificaPersonale" CommandArgument='<%#Eval("ID")%>' />
                                    <Gec:gelinkbutton 
                                        ImageUrl="~/images/simboli/yes.png" ID="cmd_ChiudiNotificaPersonale" Text="Chiudi messaggio" CausesValidation="false"
                                        runat="server" CommandName="ChiudinotificaPersonale" CommandArgument='<%#Eval("ID")%>' />
                                    <Gec:gelinkbutton 
                                        ImageUrl="~/images/simboli/notifica16x16.png" ID="cmd_AccettaNotifica" Text="Accetta la notifica e avvia i relativi processi."
                                        runat="server" CommandName="AccettaNotifica" CommandArgument='<%#Eval("ID") & "_" & Eval("IDCausaleRichiestaVerbale")%>' />
             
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
                <Gec:GeSezione ID="GeSezione2" Descrizione="Registra un'attività svolta" runat="server" UpdatePanelID="up_generale">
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
                            <span runat="server" id="sp_chekAttività" visible="false">
                                <b><i>Chiudi la scadenza con questa attività</i></b><Gec:GeCheckBox ID="chk_chiudi" runat="server" CampoDB="ChiudiScadenza" Text="" />
                            </span>
                        </td>
                        <td style="vertical-align:top">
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
                <asp:Panel runat="server" ID="pnl_popupNotifica" Style="display: none" CssClass="confirm-dialog">
            <div class="inner">
                <Gec:GeSezione ID="GeSezione4" Descrizione="Invia una notifica alla compagnia" runat="server" UpdatePanelID="up_generale">
                <table>
                    <tr>
                        <td colspan="3">
                            <b><i>Inserisci qui il messaggio da inviare</i></b><br />
                            <br />
                            <Gec:GeTextBox runat="server" ID="GeTextBox2" TextMode="MultiLine" Rows="10" Columns="100"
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
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/save16x16.png" ID="cmd_salvaNotifica"
                        Text="Salva" runat="server" CommandName="Save" />
                    <Gec:GeLinkButton ImageUrl="~/images/simboli/undo_16x16.png" ID="cmd_AnnullaNotifica"
                        Text="Annulla" runat="server" CommandName="Undo" />
                </div>
                </Gec:GeSezione>
            </div>
        </asp:Panel>

                  <asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />
        <asp:Button ID="cmd_fakeScadenza" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_Scadenza" runat="server" TargetControlID="cmd_fakeScadenza"
            PopupControlID="pnl_popupScadenza" CancelControlID="cmd_fakeScadenza" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>
        <asp:Button ID="cmd_fakeAzione" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_Azione" runat="server" TargetControlID="cmd_fakeAzione"
            PopupControlID="pnl_popupAzione" CancelControlID="cmd_fakeAzione" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>
        <asp:Button ID="cmd_fakeNotifica" runat="server" Style="display: none" />
        <AjaxTool:ModalPopupExtender ID="MPE_NOTIFICA" runat="server" TargetControlID="cmd_fakeNotifica"
            PopupControlID="pnl_popupNotifica" CancelControlID="cmd_fakeNotifica" BackgroundCssClass="modalBackground">
        </AjaxTool:ModalPopupExtender>


            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>
  
</asp:Content>
    

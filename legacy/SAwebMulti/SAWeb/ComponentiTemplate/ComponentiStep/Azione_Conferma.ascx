<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Azione_Conferma.ascx.vb" Inherits="SAWeb.Componenti.Azione_Conferma" %>

<AjaxTool:TabContainer ID="TabTuring" runat="server" CssClass="Tab">
    <AjaxTool:TabPanel ID="Tab_Dati" runat="server" HeaderText="Dati Generali">
        <ContentTemplate>
        <asp:UpdatePanel ID="pnl_Gen" runat="server"><ContentTemplate>

        <Gec:GeSezione ID="Sez_Gen" Descrizione="Passo" runat="server" UpdatePanelID="pnl_Gen">
        <table>
        <tr>
            <td>Modello Documento</td>
            <td colspan="2">
           <Gec:GeHidden ID="_IDModelloDocumento_Hidden" runat="server" />
            <Gec:GeTextBox ID="_IDModelloDocumento"  runat="server" Columns="50" AutoPostBack="true"  Obbligatorio="true" />
            <AjaxTool:AutoCompleteExtender 
                ID="AutoCompleteExtender1" runat="server"
                ServicePath="~/Servizi/AutoCompleter.asmx"  
                ServiceMethod="GetModelliDocumenti"
                TargetControlID="_IDModelloDocumento" 
                CompletionInterval="100" 
                MinimumPrefixLength="1"
                EnableCaching="true" 
                CompletionSetCount="12" 
                ContextKey="-1"
                OnClientItemSelected="SelezionaElementoCompleter" />
            </td>
        </tr>
        <tr>
            <td>Descrizione Estesa</td>
            <td colspan="3"><Gec:GeTextBox ID="txt_Descrizione" runat="server"  Columns="30"/></td>
        </tr>
        <tr>
            <td><Gec:GeCheckBox ID="chk_DocEsistente" Text="Documento Esistente" runat="server" /> </td>
            <td><Gec:GeCheckBox ID="chk_automatico" Text="Step Automatico" runat="server" /> </td>
            <td><Gec:GeCheckBox ID="chk_Visibile" Text="Step Visibile" runat="server" /></td>
            <td><Gec:GeCheckBox ID="chk_Necessario" Text="Step Necessario" runat="server" Checked="true" /> </td>
        </tr>
        <tr>
            <td>Tempo massimo</td>
            <td colspan="3"><Gec:GeTextBox ID="txt_Giorni" runat="server"  Columns="30"/>&nbsp; Giorni</td>
        </tr>
        </table>
        
        </Gec:GeSezione>
        
        <Gec:GeSezione ID="Sez_Proc" Descrizione="Procedura" runat="server" UpdatePanelID="pnl_Gen">
        <table>
        <tr>
            <td>Metodo Procedura</td>
            <td>
            <Gec:GeTextBox ID="txt_MetodoProcedura"  runat="server" Columns="50" />
            </td>
        </tr>
        </table>
        </Gec:GeSezione>
        </ContentTemplate></asp:UpdatePanel>
        </ContentTemplate>
    </AjaxTool:TabPanel>
    <AjaxTool:TabPanel ID="Tab_Dest" runat="server" HeaderText="Destinatari">
        <ContentTemplate>
         <asp:UpdatePanel ID="panel_dest" runat="server"><ContentTemplate>
            <table>
                <tr>
                    <td style="vertical-align: top;">
                        <Gec:GeSezione ID="Sez_RuoliOrganizzativi" Descrizione="Ruoli Organizzativi" runat="server" UpdatePanelID="panel_dest">
                            <Gec:GeListBox ID="LSB_RuoliOrganizzativo" runat="server" Rows="10" SelectionMode="Multiple" />
                        </Gec:GeSezione>
                    </td>
                    <td style="vertical-align: top;">
                        <Gec:GeSezione ID="Sez_DestAltro" Descrizione="Altro" runat="server" UpdatePanelID="panel_dest">
                            <table>
                                <tr>
                                    <td colspan="2">
                                        <Gec:GeCheckBox ID="Chk_DestinatarioAperto" runat="server" Text="Destinatario Aperto" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Esecutore del passo
                                    </td>
                                    <td>
                                        <Gec:GeDropDownList ID="ddl_EsecutorePasso" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Campo Destenitario
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_CampoDestinatario" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Campo Ruolo Organizzativo
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_CampoRuoloOrg" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </Gec:GeSezione>
                    </td>
                </tr>
            </table>
                    </ContentTemplate></asp:UpdatePanel>

        </ContentTemplate>
    </AjaxTool:TabPanel>
    <AjaxTool:TabPanel ID="Tab_Stati" runat="server" HeaderText="Stati">
        <ContentTemplate>
         <asp:UpdatePanel ID="panel_Stati" runat="server"><ContentTemplate>
         <table>
        <tr>
         <td style="vertical-align:top;">
             <Gec:GeSezione ID="Sez_StatoSi" Descrizione="Stato assunto dopo lo step" runat="server" UpdatePanelID="panel_Stati">
                 <table>
                     <tr>
                         <td>
                             <Gec:GeDropDownList ID="ddl_StatiSi" runat="server" />
                         </td>
                         <td>
                             <Gec:GeCheckBox ID="chk_IniziaNumerazioneSi" runat="server" Text="Inizia Numerazione" />
                         </td>
                     </tr>
                     <tr id="tr_pulsantesi" runat="server" visible="false">
                         <td>
                             Testo Pulsante
                         </td>
                         <td>
                             <Gec:GeTextBox ID="txt_PulsanteSi" runat="server" />
                         </td>
                     </tr>
                 </table>
             </Gec:GeSezione>
        </td>
        <td style="vertical-align:top;">
            <Gec:GeSezione ID="Sez_StatoNo" Descrizione="In caso negativo" Visible="false" runat="server" UpdatePanelID="panel_Stati">
                <table>
                    <tr>
                        <td>
                            <Gec:GeDropDownList ID="ddl_StatiNo" runat="server" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_IniziaNumerazioneNo" runat="server" Text="Inizia Numerazione" />
                        </td>
                    </tr>
                    <tr>
                         <td>
                             Testo Pulsante
                         </td>
                         <td>
                             <Gec:GeTextBox ID="txt_PulsanteNo" runat="server" />
                         </td>
                     </tr>
                </table>
            </Gec:GeSezione>
        </td>
        </tr>
        <tr>
        <td colspan="2">
            <Gec:GeSezione ID="Sez_Pulsanti" Descrizione="Pulsanti" runat="server" UpdatePanelID="panel_Stati">
                <table>
                    <tr>
                        <td>
                            <Gec:GeCheckBox ID="chk_PulsanteAnnulla" runat="server" Text="Si può annullare" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_PulsanteIndietro" runat="server" Text="Si può mandare indietro" />
                        </td>
                    </tr>
                </table>
            </Gec:GeSezione>
        </td>
        </tr>
        </table>
         </ContentTemplate></asp:UpdatePanel>
        </ContentTemplate>
    </AjaxTool:TabPanel>
    <AjaxTool:TabPanel ID="Tab_Stampe" runat="server" HeaderText="Stampe">
        <ContentTemplate>
                  <asp:UpdatePanel ID="pnl_Stampe" runat="server"><ContentTemplate>
        <table>
        <tr>
         <td>
            <Gec:GeGridView ID="gv_Stampe" AutoGenerateColumns="false" runat="server" AllowPaging="true" PageSize="10" Caption="Stampe Documento" CaptionWrap="false">
                    <Columns>
                        <asp:TemplateField HeaderText="Stampa">
                            <ItemTemplate>
                                <Gec:GeHidden ID="HF_IdStampa" Value='<%#Eval("ID") %>' CampoDB="ID" runat="server" />
                                <Gec:GeLabel ID="lbl_Stampa" Text='<%#Eval("Descrizione") %>' CampoDB="Descrizione" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Visualizza">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Visualizza"  Checked='<%#Eval("Sicurezza.Visualizza") %>'  AutoPostBack="true" CampoDB="Sicurezza.Visualizza" runat="server" OnCheckedChanged="OnCheckedChanged" />
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Stampa Manuale">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_ModificaMan" Checked='<%#Eval("Sicurezza.GenerazioneManuale") %>' AutoPostBack="true" CampoDB="Sicurezza.GenerazioneManuale" OnCheckedChanged="OnCheckedChanged"  runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stampa Automatica">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_ModificaAuto" Checked='<%#Eval("Sicurezza.GenerazioneAutomatica") %>' AutoPostBack="true" CampoDB="Sicurezza.GenerazioneAutomatica" OnCheckedChanged="OnCheckedChanged"  runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
        </td>
        </tr>
        </table>
        </ContentTemplate></asp:UpdatePanel>
        </ContentTemplate>
    </AjaxTool:TabPanel>
    <AjaxTool:TabPanel ID="Tab_Mess" runat="server" HeaderText="Messaggi">
        <ContentTemplate>
        <table>
                <tr>
                    <td style="vertical-align: top;">
                        <Gec:GeSezione ID="Sz_Sms" Descrizione="Sms" runat="server">
                            <table>
                                <tr>
                                    <td colspan="2">
                                        <Gec:GeCheckBox ID="chk_Sms" runat="server" Text="Invia Sms" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                       Oggetto Sms
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_OggettoSms" runat="server" />
                                    </td>
                                </tr>
                                 <tr>
                                    <td>
                                       Testo Sms
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_TestoSms" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </Gec:GeSezione>
                    </td>
                    </tr>
                    <tr>
                    <td style="vertical-align: top;">
                        <Gec:GeSezione ID="Sez_Email" Descrizione="Email" runat="server">
                            <table>
                                <tr>
                                    <td colspan="2">
                                        <Gec:GeCheckBox ID="chk_Email" runat="server" Text="Invia Email" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                       Oggetto Email
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_OggettoEmail" runat="server" />
                                    </td>
                                </tr>
                                 <tr>
                                    <td colspan="2">
                                        <Gec:GeHtmlEditor ID="ghe_TestoEmail" runat="server" Height="200"  Titolo="Testo" />
                                    </td>
                                </tr>
                            </table>
                        </Gec:GeSezione>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top;">
                        <Gec:GeSezione ID="Sez_MsgPag" Descrizione="Messaggio Greta" runat="server">
                            <table>
                                <tr>
                                    <td colspan="2">
                                        <Gec:GeCheckBox ID="chk_Pagina" runat="server" Text="Invia Messaggio Greta" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                       Oggetto Msg. Greta
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_OggettoPagina" runat="server" />
                                    </td>
                                </tr>
                                 <tr>
                                    <td>
                                       Testo Msg. Greta
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_TestoPagina" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </Gec:GeSezione>
                    </td>
                </tr>
                 <tr>
                    <td style="vertical-align: top;">
                        <Gec:GeSezione ID="Sez_Altro" Descrizione="Altro" runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <Gec:GeCheckBox ID="chk_Ctsebio" runat="server" Text="Invia Ctesibio" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <Gec:GeCheckBox ID="chk_AllegaStampa" runat="server" Text="Allega Stampa" />
                                    </td>
                                </tr>
                            </table>
                        </Gec:GeSezione>
                    </td>
                </tr>
            </table>
        
        </ContentTemplate>
    </AjaxTool:TabPanel>
    <AjaxTool:TabPanel ID="Tab_Sicurezza" runat="server" HeaderText="Sicurezza">
        <ContentTemplate>
          <asp:UpdatePanel ID="UP_Sicurezza" runat="server"><ContentTemplate>
        <table>
        <tr>
         <td>
            <Gec:GeGridView ID="gv_Sezioni" AutoGenerateColumns="false" runat="server" AllowPaging="true" PageSize="10" Caption="Sicurezza Sezioni Documento" CaptionWrap="false">
                    <Columns>
                        <asp:TemplateField HeaderText="Sezione">
                            <ItemTemplate>
                                <Gec:GeHidden ID="HF_IdSezione" Value='<%#Eval("ID") %>' runat="server" />
                                <Gec:GeLabel ID="lbl_Sezione" Text='<%#Eval("Descrizione") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Visualizza">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Visualizza"  Checked='<%#Eval("Sicurezza.Visualizza") %>' AutoPostBack="true" CampoDB="Sicurezza.Visualizza" runat="server" OnCheckedChanged="OnCheckedChanged" />
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Modifica">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Modifica" Checked='<%#Eval("Sicurezza.Modifica") %>' AutoPostBack="true" CampoDB="Sicurezza.Modifica" OnCheckedChanged="OnCheckedChanged"  runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
        </td>
        </tr>
         <tr>
        <td>
            <Gec:GeSezione ID="Sez_VarieDoc" Descrizione="Varie Sicurezza" runat="server">
                <table>
                    <tr>
                        <td>
                             <Gec:GeCheckBox ID="chk_InvioMassivo" runat="server" Text="Invio Massivo" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_SolaLettura" runat="server" Text="Sola Lettura" />
                        </td>
                    </tr>
                </table>
            </Gec:GeSezione>
        </td>
        </tr>
        <tr>
        <td>
            <Gec:GeSezione ID="Sez_Fascicolo" Descrizione="Autorizzazioni Fascicolo" runat="server">
                <table>
                    <tr>
                        <td>
                             <Gec:GeCheckBox ID="chk_VisualizzaFasc" runat="server" Text="Visualizza" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_ModificaFasc" runat="server" Text="Modifica" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_InserisciFasc" runat="server" Text="Inserisci" />
                        </td>
                        
                    </tr>
                     <tr>
                        <td>
                            <Gec:GeCheckBox ID="chk_VisNoteIntFasc" runat="server" Text="Visualizza Note Interne" />
                        </td>
                         <td>
                             <Gec:GeCheckBox ID="chk_SoloGenerati" runat="server" Text="Solo Generati" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_ProteggiVecchiFasc" runat="server" Text="Proteggi Vecchi" />
                        </td>
                    </tr>
                   
                </table>
            </Gec:GeSezione>
        </td>
        </tr>
        
       
        </table>
        </ContentTemplate></asp:UpdatePanel>
        </ContentTemplate>
    </AjaxTool:TabPanel> 
</AjaxTool:TabContainer>
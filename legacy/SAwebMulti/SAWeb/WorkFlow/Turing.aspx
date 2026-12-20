<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="Turing.aspx.vb" Inherits="SAWeb.Turing" MasterPageFile="~/MasterPage.Master" EnableEventValidation="true" %>
<%@ Register Src="~/ComponentiTemplate/Fascicolo.ascx" TagName="Fascicolo" TagPrefix="uc1" %>
<%@ Register Src="~/ComponentiTemplate/IntestazioneDocumento.ascx" TagName="IntestazioneDocumento" TagPrefix="uc2" %>
<%@ Register src="~/ComponentiTemplate/GePercorsoDocumento.ascx" tagname="GePercorsoDocumento" tagprefix="uc3" %>


<asp:content id="Content1" contentplaceholderid="head" runat="server">
<script language="javascript" type="text/javascript">
    function AggiornaStar(ID, Evidenza, dest) {
        PageMethods.AggiornaEvidenza(ID, Evidenza, null, AggiornaStarFailed, dest);
    }

    function AggiornaStarFailed(res, destCtrl) {
        destCtrl.checked = !destCtrl.checked;
        alert(res.get_message());
    }
</script>
</asp:content>

<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
     <Gec:GePannello runat="server" ID="pnl_turing" Titolo="<%$ Resources:Common,ltl_Attivita%>" StileCentrale="true">
        
        <uc2:IntestazioneDocumento ID="IntestazioneDocumento1" runat="server" />
        
         <AjaxTool:TabContainer ID="TabTuring" runat="server" CssClass="Tab">
             <AjaxTool:TabPanel ID="TabDocumento" runat="server" HeaderText="<%$ Resources:Common,ltl_Documento%>">
                 <HeaderTemplate><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Documento%>" /></HeaderTemplate>
                <ContentTemplate>
                    <asp:UpdatePanel runat="server" ID="upd_Conferma">
                        <ContentTemplate>
                            <div class="Obbligatorio">
                                <Gec:GeSezione ID="Panel_conferma" runat="server" Descrizione="<%$ Resources:Common,ltl_Conferma%>" Visible="False" HorizontalAlign="Center" UpdatePanelID="upd_Conferma">
                                    <div style="margin-bottom:15px"><asp:Label ID="Label_conferma" runat="server" /></div>
                                    <span style="margin-right:25px"><gec:gelinkbutton ID="Cmd_ConfSi" runat="server" Text="<%$ Resources:Common,ltl_Si%>" CausesValidation="False" ImageUrl="~/images/simboli/good.png" ToolTip="Accetta" /></span>
                                    <span style="margin-left:25px"><gec:gelinkbutton ID="Cmd_ConfNo" runat="server" Text="<%$ Resources:Common,ltl_No%>" CausesValidation="False" ImageUrl="~/images/simboli/bad.png" ToolTip="Rifiuta" /></span>
                                </Gec:GeSezione>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </ContentTemplate>
             </AjaxTool:TabPanel>
             <AjaxTool:TabPanel ID="TabFascicolo" runat="server" HeaderText="<%$ Resources:Common,ltl_Fascicolo%>">
                <ContentTemplate>
                   <uc1:Fascicolo ID="Fascicolo1" runat="server" />
                </ContentTemplate>
             </AjaxTool:TabPanel>
         <AjaxTool:TabPanel ID="TabPercorsoDoc" runat="server" HeaderText="<%$ Resources:Common,ltl_PercorsoDocumento%>">
                <ContentTemplate>
                   <uc3:GePercorsoDocumento ID="GePerDocumento" runat="server" />
                </ContentTemplate>
             </AjaxTool:TabPanel>
         </AjaxTool:TabContainer>
   </Gec:GePannello>
   
    <asp:Panel runat="server" ID="pnl_Destinatari" Style="display:none" CssClass="confirm-dialog">
        <asp:UpdatePanel runat="server" ID="upnl_Destinatari">
            <ContentTemplate>
                <div class="inner">
                    <asp:Image runat="server" ID="img_Titolo" ImageUrl="~/images/simboli/persona.png" />
                    <asp:label ID="lbl_Titolo" runat="server" CssClass="Titolo" Text="<%$ Resources:Common,ltl_SelezioneDestinatario%>" />
                    <Gec:GeHidden ID="HF_TipoInvio" runat="server" />
                    <br />
                    <table>
                        <tr>
                            <td style="vertical-align:top">

                                <asp:UpdateProgress ID="udp_RicercaDestinatari" runat="server" AssociatedUpdatePanelID="upnl_Destinatari" DynamicLayout="false">
                                    <ProgressTemplate>
                                            <asp:image ID="img_RicercaDestinatari" runat="server" ImageUrl="~/images/ajax-loader-sezione.gif" />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>               

                                <asp:Literal runat="server" ID="ltr_Denominazione" Text="<%$ Resources:Common,ltl_Denominazione%>" /><br />
                                <Gec:GeTextBox ID="txt_Denominazione" AutoPostBack="true" runat="server" OnTextChanged="RicercaDestinatari" /><br />
                                <Gec:GeGridView ID="GV_Destinatari" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" Caption="<%$ Resources:Common,ltl_Destinatari%>">
                                    <Columns>
                                        <asp:CommandField SelectImageUrl="~/images/simboli/picker.png" ShowSelectButton="true" ButtonType="Image" />
                                        <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Denominazione%>">
                                            <ItemTemplate>
                                            <Gec:GeHidden ID="HF_IDUtente" Value='<%#Eval("ID") %>' runat="server" />
                                                <asp:Literal ID="a" runat="server" Text='<%#Eval("Persona.Denominazione") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_CodiceFiscale%>"> 
                                            <ItemTemplate>
                                                <asp:Literal ID="b" runat="server" Text='<%#Eval("Persona.CodiceFiscale") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </Gec:GeGridView>                                
                           </td>
                            <td style="vertical-align:top">
                                <Gec:GeCheckBox ID="chk_ConfermaLettura" runat="server" Text="<%$ Resources:Common,ltl_RichiediConfermaLettura%>" />
                                <br />
                                <Gec:GeCheckBox ID="chk_AvvisaEseguito" runat="server" Text="<%$ Resources:Common,ltl_AvvisaQuandoEseguito%>" />
                                <br />
                                <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Note%>" /><br />
                                <Gec:GeTextBox ID="txt_NoteAlDestinatario" runat="server" TextMode="MultiLine" Rows="4" Columns="40" />
                                <br />
                                <Gec:GeCheckBox ID="chk_AggiungiNoteAlleInterne" runat="server" Text="<%$ Resources:Common,ltl_AddNotaaNoteInterne%>" />
                           </td>
                        </tr>
                    </table>
                    <div class="base">
                        <gec:GeLinkButton ID="cmd_DestinatariOk" Text="<%$ Resources:Common,ltl_Ok%>" runat="server" CausesValidation="false" ImageUrl="~/Images/Simboli/ok1_16x16.png"/>
                        <asp:imageButton ID="cmd_DestinatariClose" CssClass="close" ImageUrl="~/images/simboli/close24.png" runat="server" CausesValidation="false" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>          
    </asp:Panel>
   
    <asp:Button ID="cmd_fake" runat="server" style="display:none" />
    <AjaxTool:ModalPopupExtender ID="MPE_Destinatari" runat="server" 
        TargetControlID="cmd_fake"
        PopupControlID="pnl_Destinatari"
        BackgroundCssClass="modalBackground" />

</asp:content>

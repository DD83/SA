<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeRisorsaManager.ascx.vb" Inherits="SAWeb.Componenti.GeRisorsaManager" %>

       <asp:UpdatePanel ID="Upd_RisorsaManager" runat="server"> 
           <ContentTemplate> 

            <asp:UpdateProgress ID="Up_ProgRisorsaManager" runat="server" AssociatedUpdatePanelID="Upd_RisorsaManager">
                <ProgressTemplate>
                    <asp:image ID="Image1" runat="server" ImageUrl="~/images/ajax-loader4.gif" />
                </ProgressTemplate>
            </asp:UpdateProgress>
            <table style="padding:0;margin:0;border-collapse:collapse" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="vertical-align:top;border:0;padding:0;margin:0">
                        <div id="div_Pulsanti" runat="server" style="padding-right:15px">
                            <Gec:GeLinkButton ID="cmd_edit" runat="server" ImageUrl="~/images/simboli/edit-16x16.png" Text="<%$ Resources:Common,ltl_Modifica%>" CausesValidation="false" />
                            <Gec:GeLinkButton ID="cmd_undo" runat="server" ImageUrl="~/images/simboli/Undo_16x16.png" Text="<%$ Resources:Common,ltl_Annulla%>" CausesValidation="false" />
                            <br />
                            <Gec:GeLinkButton ID="cmd_elimina" runat="server" ImageUrl="~/images/simboli/eraser_16x16.png" Text="<%$ Resources:Common,ltl_Elimina%>" CausesValidation="false" />
                        </div>
                   </td>
                    <td style="vertical-align:top;border:0">
                        <div id="Div_Upload" runat="server">
                            <asp:FileUpload ID="FileUpload1" runat="server" />
                            <Gec:GeLinkButton ID="cmd_Carica" runat="server" Text="<%$ Resources:Common,ltl_Carica%>" ImageUrl="~/images/simboli/download.png" CausesValidation="false" />
                        </div>
                        <asp:Label ForeColor="Red" ID="lbl_messaggio" runat="server" EnableViewState="false" />
                        
                        <table ID="tbl_Paginatore" runat="server" style="width:100%">
                            <tr>
                                <td style="width:33%;text-align:right;padding-right:20px">
                                    <Gec:GeLinkButton ID="cmd_PaginaIndietro" runat="server" ImageUrl="~/images/protocollo/indietro.png" Text="<%$ Resources:Common,ltl_Indietro%>" CausesValidation="false" />
                               </td>
                                <td style="text-align:center">
                                    <asp:Literal ID="ltr_paginatura" runat="server" />
                               </td>
                                <td style="width:33%;text-align:left;padding-left:20px">
                                    <Gec:GeLinkButton ID="cmd_PaginaAvanti" runat="server" ImageRight="true" ImageUrl="~/images/protocollo/avanti.png" Text="<%$ Resources:Common,ltl_Avanti%>" CausesValidation="false" />
                               </td>
                            </tr>
                        </table>
                        
                        <table ID="tbl_Ruotatore" runat="server" style="width:100%">
                            <tr>
                                <td align="left" style="width:50%;padding-left:15px">
                                    <Gec:GeLinkButton ID="cmd_RuotaAntiorario" runat="server" ImageUrl="~/images/protocollo/rotate_anticlockwise.png" Text="<%$ Resources:Common,ltl_Ruota90Anti%>" CausesValidation="false" />
                               </td>
                                <td align="right" style="width:50%;padding-right:15px">
                                    <Gec:GeLinkButton ID="cmd_RuotaOrario" runat="server" ImageRight="true" ImageUrl="~/images/protocollo/rotate_clockwise.png" Text="<%$ Resources:Common,ltl_Ruota90%>" CausesValidation="false" />
                               </td>
                            </tr>
                        </table>
                        
                        <table style="margin:0 auto" id="tbl_Zoomatore" runat="server">
                            <tr>
                                <td><asp:image ID="img_ZoomOut" runat="server" ImageUrl="~/images/protocollo/Zoom_Out.png" /></td>
                                <td><asp:TextBox ID="Slider_Zoom" runat="server" AutoPostBack="true" /></td>
                                <td><asp:image ID="img_ZoomIn" runat="server" ImageUrl="~/images/protocollo/Zoom_In.png" /></td>
                            </tr>
                        </table>
                        
                       <asp:Panel ID="pnl_immagine" runat="server">
                            <Gec:GeHyperLink ID="LinkImmagine" runat="server" />
                       </asp:Panel>

                   </td>
                    <td style="vertical-align:top;border:0;white-space:nowrap;">
                        <Gec:GeHyperLink ID="LinkTestuale" runat="server" />
                   </td>
            </table>
            
          
            <AjaxTool:DropShadowExtender ID="dse" runat="server"
                TargetControlID="pnl_immagine" 
                Opacity=".5" 
                Rounded="false"
                TrackPosition="true"
                Width="2" />

            <AjaxTool:SliderExtender ID="SliderExtender1" runat="server" 
                Maximum="50" 
                Minimum="0" 
                RaiseChangeOnlyOnMouseUp="true" 
                Steps="5" 
                TargetControlID="Slider_Zoom"
                Decimals="0" />
           
            </ContentTemplate> 

            <Triggers>
                <asp:PostBackTrigger ControlID="cmd_Carica" />
            </Triggers>

           
       </asp:UpdatePanel> 
       
        
     

 
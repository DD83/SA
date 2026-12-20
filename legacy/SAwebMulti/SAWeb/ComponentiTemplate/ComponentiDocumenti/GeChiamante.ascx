<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeChiamante.ascx.vb" Inherits="SAWeb.GeChiamante" %>
<%@ Register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="uc2" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<table>
    <tr>
        <td width="100px"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Tipo%>" />&nbsp; <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Chiamante%>" /></td>
        <td colspan="3"><Gec:GeDropDownList ID="ddl_tipochiamante" runat="server" AutoPostBack="true" /></td>
    </tr>
    <tr runat="server" id="tr_corpo">
        <td colspan="4">
            <table>
                <tr>
                    <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Comune%>" /></b></td>
                    <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Tipo%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Corpo%>" /></b></td>
                    <td></td>
                    <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Corpo%>" /></b></td>
                </tr>
                <tr>
                    <td>
                    <Gec:GeAutoCompleter ID="AUT_Comune" 
                                            ServiceMethod="GetComuni" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="ZonaPredefinita.IDComune" 
                                            columns="25"
                                            ContextKey=""
                                            runat="server" />
                                            </td>
                    <td>
                        <Gec:GeDropDownList ID="ddl_TipoFornitore" AutoPostBack="true" onselectedindexchanged="CambioFornitore" CampoDB="TipoFornitore.ID" runat="server" />
                    </td>
                    <td>    
                        <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" Visible="false" />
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

                        <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativa" Visible="false" />
                        <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                    TargetControlID="img_NoteSalaOperativa"
                                    PopupControlID="Pnl_NoteSalaOperativa"
                                    PopupPosition="Right"
                                    OffsetX="0"
                                    OffsetY="0"
                                    PopDelay="50">
                        </AjaxTool:HoverMenuExtender>
                        <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                            <asp:Literal runat="server" ID="ltr_NoteSalaOperativa" Text='<%# "<b>Note sala operativa</b><hr />" & eval("NoteSalaOperativa")%>' />
                        </asp:Panel>
                    </td>
                    <td>
                        <Gec:GeAutoCompleter ID="AUT_Fornitore" 
                                            ServiceMethod="GetFornitoriIntervenuti" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="ID" 
                                            ContextKey=","
                                            columns="50"
                                            runat="server" />
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr  runat="server" id="tr_assicurazione" visible="false">
        <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Assicurazione%>" /></td>
        <td colspan="3"><Gec:GeDropDownList ID="ddl_Assicurazione" runat="server"/></td>
    </tr>
    <tr runat="server" id="tr_cittadino" visible="false">
        <td colspan="4">
            <table>
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Nominativo%>" /></td>
                    <td><Gec:GeTextBox ID="txt_Cognome" runat="server" /></td>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Telefono%>" /></td>
                    <td><Gec:GeTextBox ID="txt_telefono" runat="server" /></td>
                </tr>
            </table>
        </td>
    </tr>
     <tr runat="server" id="tr_Scatola" visible="false">
        <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Fornitore%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_ScatolaNera%>" /></td>
        <td><Gec:GeDropDownList ID="ddl_scatolanera" runat="server" /></td>
        <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Numero%>" />&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_ScatolaNera%>" /></td>
        <td><Gec:GeTextBox ID="txt_ScatolaNera" runat="server" /></td>
    </tr>
</table>
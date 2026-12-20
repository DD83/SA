<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GestioneFornitoriIntervenuti.ascx.vb" Inherits="SAWeb.GestioneFornitoriIntervenuti" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<asp:Repeater ID="rp_FornitoriIntervenuti" runat="server">
<HeaderTemplate>
    <table class="Modello">
        <tr>
            <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Tipologia%>"/></b></td>
            <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Comune%>"/></b></td>
            <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_TipoCorpo%>"/></b></td>
            <td></td>
            <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Corpo%>"/></b></td>
            <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Targa%>"/><br /><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Veicolo%>"/></b></td>
        </tr>
</HeaderTemplate>
<ItemTemplate>
    <tr>
        <td>
            <Gec:GeLiteral ID="ltr_TipoIntervento" runat="server" CampoDB="TipoIntervento" Text='<%#Eval("TipoIntervento")%>'/>
        </td>
        <td>
        <Gec:GeAutoCompleter ID="AUT_Comune" 
                                ServiceMethod="GetComuni" 
                                OnValoreSettato="SetItemCompleter"
                                CampoDB="ZonaPredefinita.IDComune" 
                                columns="25"
                                ContextKey=""
                                runat="server" />
        <td>
            <Gec:GeDropDownList ID="ddl_TipoFornitore" AutoPostBack="true" onselectedindexchanged="CambioFornitore" CampoDB="TipoFornitore.ID" runat="server" />
        </td>
        <td>    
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
            <asp:Literal runat="server" ID="ltr_NoteSalaOperativa" Text='"<b><%$ Resources:Common, ltl_Corpo%></b><hr />" & <%#Eval("NoteSalaOperativa")%>' />    
            </asp:Panel>

        </td>
        <td>
            <Gec:GeAutoCompleter ID="AUT_Fornitore" 
                                ServiceMethod="GetFornitoriIntervenuti" 
                                OnValoreSettato="SetItemCompleter"
                                CampoDB="ID" 
                                ContextKey=","
                                columns="30"
                                runat="server" />
        </td>
        <td>
            <Gec:GeAutoCompleter ID="AUT_Targa" 
                                ServiceMethod="GetVeicoloFornitore" 
                                OnValoreSettato="SetItemCompleter"
                                CampoDB="VeicoloPratica.ID" 
                                SolaLettura="true"
                                columns="7"
                                runat="server" />
        </td>
        <td>
            <Gec:GeLinkButton ID="cmd_RimuoviFornitore" runat="server" Text="<%$ Resources:Common, ltl_Cancella%>" OnClick="CancellaElemento" CausesValidation="false" ImageUrl="~/images/simboli/eraser_16x16.png" ToolTip="Cancella questo elemento" />
        </td>
    </tr>
</ItemTemplate>
<FooterTemplate>
    </table>
</FooterTemplate>
</asp:Repeater>
<asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />
<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeCard.ascx.vb" Inherits="SAWeb.Componenti.GeCard" %>

<asp:Image ID="img_vcard" runat="server" ImageUrl="~/images/simboli/vcard.png" />
<Gec:GeHyperLink ID="hl_Card" runat="server" />


<%--<ajaxTool:PopupControlExtender ID="PopEx_Card" runat="server"
    TargetControlID="hl_Card"
    PopupControlID="pnl_card"
    Position="Bottom" />--%>
<ajaxTool:HoverMenuExtender ID="hme2" runat="Server"
    TargetControlID="img_vcard"
    PopupControlID="pnl_card"
    HoverCssClass="popupHover"
    PopupPosition="Bottom"
    OffsetX="0"
    OffsetY="0"
    PopDelay="50" />    

<asp:Panel ID="pnl_card" runat="server">
<table class="Tabella1">
    <tr>
        <th valign='top' style="padding:1px">
            <Gec:GeHyperLink ID="hl_Foto" runat="server" ImageUrl="~/images/simboli/no-photo.png" Target="_blank" />
        </th>
	    <th valign='top' style="white-space:nowrap;line-height:100%">
	        <span style="font-weight:normal"><asp:Literal ID="ltr_Titolo" runat="server" /></span>
	        <br />
	        <Gec:GeLabel ID="lbl_Persona" runat="server" Font-Bold="true" />
	    </th>
	</tr>
	<tr>
	    <td colspan="2">
	        <table>
	            <tr><td><Gec:GeHyperLink ID="hl_Email" runat="server" ImageUrl="~/images/contatti/email.png" ToolTip="Email" /></td></tr>
	            <tr><td><Gec:GeHyperLink ID="hl_Web" runat="server" ImageUrl="~/images/contatti/web.png" Target="_blank" ToolTip="Sito web" /></td></tr>
	            <tr><td><Gec:GeLabel id="lbl_Tel" runat="server" ImageUrl="~/images/contatti/tel.png" ImageToolTip="Telefono" /></td></tr>
	            <tr><td><Gec:GeLabel ID="lbl_Cell" runat="server" ImageUrl="~/images/contatti/cell.png" ImageToolTip="Cellulare" /></td></tr>
	            <tr><td><Gec:GeLabel ID="lbl_Fax" runat="server" ImageUrl="~/images/contatti/fax.png" ImageToolTip="Fax" /></td></tr>
	        </table>
        </td>
    </tr>
</table>
</asp:Panel>


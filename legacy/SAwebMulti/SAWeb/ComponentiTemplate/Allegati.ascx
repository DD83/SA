<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Allegati.ascx.vb" Inherits="SAWeb.Allegati" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="Gec" %>

<table width="100%" cellpadding="3" cellspacing="3">
    <tr><td valign="top">Note</td>
        <td>
            <Gec:GeTextBox ID="txt_Nota" runat="server" TextMode="MultiLine" Rows="3" Columns="84" EnableViewState="false" />
        </td> 
    </tr>
    <tr>
        <td colspan="2">
            <Gec:GeRisorsaManager ID="GeRisorsaManager1" runat="server" />
        </td>
    </tr>
</table>
<Gec:GeLinkButton ID="uploadImageButton" runat="server" ImageUrl="~/images/simboli/Upload.png" Text="Allega un nuovo file" OnClick="uploadImageButton_Click" />
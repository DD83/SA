<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="IntestazioneDocumento.ascx.vb" Inherits="SAWeb.IntestazioneDocumento" %>

<table id="TabelladatiDoc" runat="server" style="width:100%;border-bottom-style:dotted;border-bottom-width:2px;">
    <tr>
        <td align="right"><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_RifNum%>" />&nbsp;
            <span style="background-color:#FF9000;font-weight:bold;padding:0 5px 0 5px"><asp:Literal ID="ltr_IDDatiDocumento" runat="server" /></span>
        </td>
    </tr>
    <tr>
        <td>
            <b><asp:Literal ID="ltr_NomeDocumento" runat="server" /></b>
            <Gec:GeLabel runat="server" ID="lbl_Numero" Text="<%$ Resources:Common,ltl_Num%>" />&nbsp;<Gec:GeTextBox ID="txt_Numero" runat="server" CampoDB="Numero" Columns="12" />
            <Gec:GeLabel runat="server" ID="lbl_anno" Text="<%$ Resources:Common,ltl_Anno%>" />&nbsp;<Gec:GeTextBox ID="txt_anno" runat="server" Columns="5" CampoDB="Anno" TipoCampo="Intero" Minimo="1900" Massimo="2100" />
            <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Data%>" /> &nbsp;<Gec:GeTextBox ID="txt_data" runat="server" CampoDB="DataDocumento" TipoCampo="DataBreve" />
            <asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Stato%>" />:&nbsp;<Gec:GeDropDownList  ID="ddl_Stato" runat="server" CampoDB="IdStato" />
        </td>
    </tr>
    <tr>
        <td><i><asp:Literal ID="ltr_Descrizione" runat="server" /></i></td>
    </tr>
    <tr>
        <td><asp:Literal ID="ltr_OggettoDocumento" runat="server" /></td>
    </tr>
</table>
<br />



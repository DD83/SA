<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="FormularioAssicurazioni.aspx.vb" Inherits="SAWeb.FormularioAssicurazioni" %>

<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GeSezione runat="server" ID="pnl_Formulario" Descrizione="Dati Formulario" CodiceSezione="Formu">
    <table cellpadding="2" cellspacing="2">
        <tr>
            <td><b>Regione</b></td>
            <td><Gec:GeLabel ID="lbl_Regione" runat="server" /></td>
        </tr>
        <tr>
            <td><b>CLO</b></td>
            <td><Gec:GeLabel ID="lbl_CLO" runat="server" /></td>
        </tr>
        <tr>
            <td><b>Data svuotamento</b></td>
            <td><Gec:GeLabel runat="server" ID="lbl_DataSvuotamento" TipoCampo="DataBreve" /></td>
        </tr>
        <tr>
            <td><b>Allegati</b></td>
            <td><Gec:GeRisorsaManager ID="Ris_Doc" SolaLettura="true" runat="server" MostraLinkTestuale="true" /></td>
        </tr>     
    </table>
</Gec:GeSezione>   


</asp:Content>

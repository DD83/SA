<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ListeDinamiche.aspx.vb" Inherits="SAWeb.ListeDinamiche" %>
<%@ Register src="~/ComponentiTemplate/Ricerca.ascx" tagname="Ricerca2" tagprefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="" StileCentrale="true">
         <Gec:Ricerca2 ID="RicOgg" TopRighe="1000" MemorizzaDati="true" runat="server" />
          <table><tr><td>
         <Gec:GeLinkButton ID="cmd_Aggiungi" runat="server"  Visible="false" Text="<%$ Resources:Common, ltl_AggiungiNuovo%>" OnClick="CreaNuovo" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un nuovo elemento" />
          </td><td>
          <Gec:GeLinkButton ID="cmd_Esporta" runat="server"  Visible="true" Text="<%$ Resources:Common, ltl_EsportaExcel%>" OnClick="Esporta" CausesValidation="false" ImageUrl="~/images/simboli/excel.png" ToolTip="Esporta lista in Excel" />
         </td></tr></table>
    </Gec:GePannello> 
</asp:Content>


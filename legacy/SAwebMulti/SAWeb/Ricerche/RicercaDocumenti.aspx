
<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RicercaDocumenti.aspx.vb" Inherits="SAWeb.RicercaDocumenti" %>
<%@ Register src="~/ComponentiTemplate/Ricerca.ascx" tagname="Ricerca" tagprefix="Gec" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Ricerca Documenti"  StileCentrale="true">
 <asp:UpdatePanel ID="up_CatDoc" runat="server"><ContentTemplate>
           <Gec:GeSezione ID="Sez_SceltaDocumento" Descrizione="Scelta Documento" runat="server">
           <Gec:GeListBox ID="LisB_CategorieDocumento" AutoPostBack="true" runat="server" Rows="5" />
           <Gec:GeListBox ID="LisB_Documenti" AutoPostBack="true" runat="server" Rows="5" />
           </Gec:GeSezione>
           
         <Gec:Ricerca ID="RicercaOggetto" runat="server" MemorizzaDati="True" TopRighe="100" visible="false"/>
         </ContentTemplate></asp:UpdatePanel>
    </Gec:GePannello>
</asp:Content>

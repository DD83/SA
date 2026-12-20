<%@ Page Title="" Language="vb" AutoEventWireup="false"  CodeBehind="RicercaDocumento.aspx.vb" Inherits="SAWeb.RicercaDocumento" %>
<%@ Register src="~/ComponentiTemplate/Ricerca.ascx" tagname="Ricerca" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Attività" StileCentrale="true">
        <uc1:Ricerca ID="OggettoRicerca" runat="server" />
    </Gec:GePannello>

</asp:Content>

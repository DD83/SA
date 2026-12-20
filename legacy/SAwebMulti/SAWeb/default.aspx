<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="default.aspx.vb" Inherits="SAWeb.ClasseDefault"  MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
     <Gec:GePannello ID="pnl_welcome" runat="server" Titolo="Benvenuto in Sicurezza e Ambiente&copy;" StileCentrale="true">
     <br /><br /><br /><br />
    <i>
      Benvenuto/a <b><asp:Label ID="lbl_utente" runat="server" /></b>
      </i>
      <br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br />
     </Gec:GePannello>
</asp:Content>

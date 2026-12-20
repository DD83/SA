<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Mappa.aspx.vb" Inherits="SAWeb.Mappa" MasterPageFile="" %>
<%@ Register src="~/ComponentiTemplate/GoogleMaps.ascx" tagname="GoogleMaps" tagprefix="uc5" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Pagina senza titolo</title>
</head>
<body>
    <form id="form1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="600" />

    <div>
      
           <uc5:GoogleMaps ID="GM2" runat="server" />

    </div>
    </form>
</body>
</html>

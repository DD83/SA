<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ChiamataServizio.aspx.vb" Inherits="SAServices.Host.ChiamataServizio" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<script language="javascript" type="text/javascript" src="Js/CallServicePratica.js"></script>
    <script language="javascript" type="text/javascript" src="Js/jquery-1.4.1-vsdoc.js"></script>
    <script language="javascript" type="text/javascript" src="Js/jquery-1.4.1.js"></script>
    <script language="javascript" type="text/javascript" src="Js/jquery-1.4.1.min.js"></script>
    <title></title>
</head>
<body>
ciao
    <form id="form1" runat="server">
    <div>
    <asp:Button ID="txt_JSON" runat="server" Text="JSAON Call" OnClientClick="praticaInsertJSON();" />
    </div>
    </form>
</body>
</html>

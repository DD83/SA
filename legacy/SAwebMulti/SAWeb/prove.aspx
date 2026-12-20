<%@ Page Language="VB" CodeBehind="prove.aspx.vb" Inherits="SAWeb.prove" %>

<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.1//EN" "http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <%-- <Gec:GeAutoCompleter
                                            ID="AutoCompleteExtender1" runat="server"
                                            ServicePath="~/Servizi/AutoCompleter.asmx"  
                                            ServiceMethod="GetAssicurazioni"
                                            CompletionInterval="100" 
                                            MinimumPrefixLength="1"
                                            EnableCaching="true" 
                                            CompletionSetCount="12" 
                                            ContextKey="-1" />--%>
        <asp:Button runat="server" ID="cmd_postback" Text="postback" />
        
  
        <Gec:GeLinkButton id="cmd_InviaPec" runat="server" Text="Invia nuovamente i messaggi selezionati" ImageUrl="~/images/simboli/mailPEC.png" />

    </form>
</body>
</html>
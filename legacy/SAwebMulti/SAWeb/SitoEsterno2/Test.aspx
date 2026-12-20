<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Test.aspx.vb" Inherits="SAWeb.TestSitoEsterno2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <table>
            <tr>
                <td>Username (U)</td><td><asp:Literal ID="ltr_username" runat="server" /></td>
            </tr>
            <tr>
                <td>Token (T)</td><td><asp:Literal ID="ltr_Token" runat="server" /></td>
            </tr>
            <tr>
                <td>Data (D)</td><td><asp:Literal ID="ltr_Data" runat="server" /></td>
            </tr>
            <tr>
                <td>Hash (U/T/D+Seed)</td><td><asp:Literal ID="ltr_hash" runat="server" /></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:HyperLink ID="hl_test" runat="server" Target="_blank" />
                </td>
            </tr>

        </table>
    </form>
</body>
</html>

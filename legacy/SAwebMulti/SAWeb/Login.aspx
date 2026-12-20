<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="SAWeb.Login" Theme="" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="icon" href="favicon.ico" />
    <title>Login  - &copy; EuroSistra</title>
    <style type="text/css">
        body                {text-align:center;font-family:Verdana;}
        img                 {vertical-align:middle}
        input.Obbligatorio  {background-color:#fefad5}
        input.Invisibile    {display:none}

        div.Main            {margin:50px auto;
                            padding:15px;
                            width:500px;
                            text-align:left;
                            background-color:#f0f0f0;
                            color:#626262;
                            font-size:11px;
                            border:solid 1px #c4cdd2;
                            }
        div.Info            {margin:10px auto;padding:5px;width:475px;text-align:left;}                         
        div.Info span.Info  {font-size:12px;color:#0b7dc2;font-weight:bold;}
    
        table.Login         {margin:15px auto;border:solid 2px #06517e}
        table.Login td      {padding:5px}
        table.Login a       {letter-spacing:1px;font-size:14px;font-weight:bold;color:#064d78;}
        table.Login a:hover {color:#5595bc;}

        div.Errore          {margin:15px auto;color:red;display:none;font-size:12px;text-align:center}
  </style>

    <script type="text/javascript">
        function NascondiErrore(div) {
            document.getElementById(div).style.visibility = "hidden";
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">

    <asp:Panel ID="pnl_login" DefaultButton="cmd_FakeLogin" runat="server" CssClass="Main">
        <h2><asp:Image ID="img_Logo" runat="server" ImageUrl="~/images/LogoSA.png" width="100"/><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common, ltl_NomeAzienda%>" /></h2>
        <br /><br />
        <hr />
        <div class="Info">
            <span class="Info"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Info%>" /></span><br />
            <span><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Info1%>" /></span>
        </div>
        <table class="Login">
            <tr>
                <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_nomeUtente%>" /></td>
                <td><Gec:GeTextBox ID="txt_Uid" runat="server" Columns="25" Obbligatorio="true" /></td>
            </tr>
            <tr>
                <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Password%>" /></td>
                <td><Gec:GeTextBox ID="txt_Pwd" runat="server" TextMode="Password" Columns="15" Obbligatorio="true" /></td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <Gec:GeLinkButton runat="server" ID="cmd_Login" ImageUrl="~/images/login/lucchetto.png" Text="<%$ Resources:Common, ltl_Accedi%>" ToolTip="Accedi" />
                    <asp:Button ID="cmd_FakeLogin" runat="server" CssClass="Invisibile" />
               </td>
            </tr>
        </table>
        <div id="div_Errore" runat="server" class="Errore">
            <asp:Image runat="server" ImageUrl="~/images/login/errore.png" />
            <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Errore%>" />
        </div>
    </asp:Panel>

    
    </form>
</body>
</html>

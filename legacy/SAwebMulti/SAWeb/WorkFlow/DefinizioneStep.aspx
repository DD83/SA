<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="DefinizioneStep.aspx.vb" Inherits="SAWeb.DefinizioneStep" EnableTheming="true"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <link href="../App_Themes/Globale.css" rel="stylesheet" type="text/css" />
    <link rel="shortcut icon" href="../Images/icone/logoCasaIco.png" type="image/x-icon"/>
    <meta http-equiv="Content-Type" content="text/html;charset=utf-8" />
    <meta http-equiv="Content-Style-Type" content="text/css" />
    <meta http-equiv="Content-Script-Type" content="text/javascript" />
    <title>Definizione Step</title>
    <script type="text/javascript">
       function SelezionaElementoCompleter(source, eventArgs) {
           var hfield = $get(source.get_element().id + '_Hidden');
           hfield.value = eventArgs.get_value();
       }
</script>
</head>
<body>
    <form id="form1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" EnableScriptGlobalization="true" EnableScriptLocalization="true" EnablePageMethods="true" />
     <Gec:GePannello runat="server" ID="pnl_DefStep" Titolo="Definizione Step" StileCentrale="true">
         
   </Gec:GePannello>
   <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server" Text="Salva" />
    </form>
</body>
</html>

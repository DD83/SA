<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="DefinizioneRuoloOrganizzativo.aspx.vb" Inherits="SAWeb.DefinizioneRuoloOrganizzativo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../App_Themes/Globale.css" rel="stylesheet" type="text/css" />
    <link rel="shortcut icon" href="../Images/icone/logoCasaIco.png" type="image/x-icon"/>
    <meta http-equiv="Content-Type" content="text/html;charset=utf-8" />
    <meta http-equiv="Content-Style-Type" content="text/css" />
    <meta http-equiv="Content-Script-Type" content="text/javascript" />
    <title>Definizione Ruolo Organizzativo</title>
   
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="Scr_Mng" runat="server" />
    <div>
    <Gec:GePannello runat="server" ID="pnl_DefStep" Titolo="Definizione Ruolo Organizzativo" StileCentrale="true">
         
        <Gec:GeGridView ID="gv_Ruoli" AutoGenerateColumns="false" runat="server" Caption="Ruoli"
            CaptionWrap="false">
            <Columns>
                <asp:CommandField ShowDeleteButton="true" ButtonType="Image" DeleteImageUrl="~/images/simboli/remove1_16x16.png" />
                <asp:TemplateField HeaderText="Ruolo">
                    <ItemTemplate>
                        <Gec:GeDropDownList ID="ddl_Ruoli" runat="server" AutoPostBack="true" CampoDB="ID" OnSelectedIndexChanged="ModificaDDl" Obbligatorio="true"/>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
      <Gec:GeLinkButton ID="cmd_AggiungiRuolo" runat="server" Text="Aggiungi Ruolo" />

        <br />
        <Gec:GeGridView ID="gv_Utenti" AutoGenerateColumns="false" runat="server" Caption="Utenti"
            CaptionWrap="false">
            <Columns>
                <asp:CommandField ShowDeleteButton="true" ButtonType="Image" DeleteImageUrl="~/images/simboli/remove1_16x16.png" />
                 <asp:TemplateField HeaderText="Utente">
                    <ItemTemplate>
                       <Gec:GeDropDownList ID="ddl_Utenti" runat="server"  AutoPostBack="true" CampoDB="ID" OnSelectedIndexChanged="ModificaDDl"  Obbligatorio="true"/>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
       <Gec:GeLinkButton ID="cmd_AggiungiUtente" runat="server" Text="Aggiungi utente" />

    </Gec:GePannello>
       <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server" Text="Salva" />

    </div>
    </form>
</body>
</html>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SicurezzaDocumenti.aspx.vb" Inherits="SAWeb.SicurezzaDocumenti" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <div>
         <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" EnableScriptGlobalization="true" EnableScriptLocalization="true" EnablePageMethods="true" />

    <Gec:GePannello ID="pnl_SicDoc" runat="server" Titolo="Sicurezza Documento">
        <asp:UpdatePanel ID="pnl_Gen"  runat="server">
            <ContentTemplate>
        <Gec:GeSezione ID="Sez_SicDocumento" Descrizione="Sicurezza Documento" runat="server" UpdatePanelID="pnl_Gen">
            <table>
            <tr>
                <td><Gec:GeCheckBox ID="chk_Visualizza" Text="Visualizza" runat="server" /></td>
                <td><Gec:GeCheckBox ID="chk_Modifica" Text="Modifica" runat="server" /></td>
                <td><Gec:GeCheckBox ID="chk_Elimina" Text="Elimina" runat="server" /></td>
            </tr>
            </table>
        </Gec:GeSezione>
        <Gec:GeSezione ID="Sez_Sez" Descrizione="Sicurezza Sezioni Documento" runat="server" UpdatePanelID="pnl_Gen">
        <Gec:GeGridView ID="gv_Sezioni" AutoGenerateColumns="false" runat="server" AllowPaging="true" PageSize="10" Caption="Sicurezza Sezioni Documento" CaptionWrap="false">
                    <Columns>
                        <asp:TemplateField HeaderText="Sezione">
                            <ItemTemplate>
                                <Gec:GeHidden ID="HF_IdSezione" Value='<%#Eval("ID") %>' runat="server" />
                                <Gec:GeLabel ID="lbl_Sezione" Text='<%#Eval("Descrizione") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Visualizza">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Visualizza"  Checked='<%#Eval("Sicurezza.Visualizza") %>' AutoPostBack="true" CampoDB="Sicurezza.Visualizza" runat="server" OnCheckedChanged="OnCheckedChanged" />
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Modifica">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Modifica" Checked='<%#Eval("Sicurezza.Modifica") %>' AutoPostBack="true" CampoDB="Sicurezza.Modifica" OnCheckedChanged="OnCheckedChanged"  runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
        </Gec:GeSezione>
        <Gec:GeSezione ID="Sez_Fascicolo" Descrizione="Autorizzazioni Fascicolo" runat="server" UpdatePanelID="pnl_Gen">
                <table>
                    <tr>
                        <td>
                             <Gec:GeCheckBox ID="chk_VisualizzaFasc" runat="server" Text="Visualizza" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_ModificaFasc" runat="server" Text="Modifica" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_InserisciFasc" runat="server" Text="Inserisci" />
                        </td>
                        
                    </tr>
                     <tr>
                        <td>
                            <Gec:GeCheckBox ID="chk_Generati" runat="server" Text="Generati" />
                        </td>
                         <td>
                             <Gec:GeCheckBox ID="chk_ObbligatorioFasc" runat="server" Text="Aggiunta Obbligatoria" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_ProteggiVecchiFasc" runat="server" Text="Proteggi Vecchi" />
                        </td>
                    </tr>
                   
                </table>
            </Gec:GeSezione>
        <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server" Text="Salva" />
        </ContentTemplate>
        </asp:UpdatePanel> 
        </Gec:GePannello>
    </div>
    </form>
</body>
</html>

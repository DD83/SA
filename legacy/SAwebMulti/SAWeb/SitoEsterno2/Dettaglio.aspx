<%@ Register src="~/ComponentiTemplate/ComponentiDocumenti/VeicoliTrasparenza.ascx" tagname="GeVeicoliTrasparenza" tagprefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeTrattaEvento.ascx" tagname="GeTrattaEvento" tagprefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/ComponentiDocumenti/GeChiamante.ascx" tagname="GeChiamante" tagprefix="Gec" %>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Dettaglio.aspx.vb" Inherits="SAWeb.DettaglioSitoEsterno2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <AjaxTool:ToolkitScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" EnableScriptGlobalization="true" EnableScriptLocalization="true" EnablePageMethods="true" />

        <Gec:GeSezione ID="Sez_Dove" runat="server" CodiceSezione="DOVE" Descrizione="Luogo Incidente" SolaLettura="true">
            <Gec:GeTrattaEvento ID="GeTrattaEvento1" runat="server" />
        </Gec:GeSezione>
    
    <Gec:GeSezione ID="Sez_Chiamante" runat="server" CodiceSezione="CHI" Descrizione="Chiamante" SolaLettura="true">
        <Gec:GeChiamante ID="Chiamante1" runat="server" NoteVisibili="false" />
    </Gec:GeSezione>

    <Gec:GeSezione ID="Sez_Operatore" runat="server" CodiceSezione="OP" Descrizione="Operatore Intervenuto">
        <table>
            <tr>
                <td>Provincia Operatore Intervenuto</td>
                <td>
                    <asp:literal runat="server" ID="ltr_Provincia" />
                </td>
            </tr>
            <tr>
                <td>CLO</td>
                <td>
                    <asp:literal runat="server" ID="ltr_Operatore" />
                </td>
            </tr>
            <tr>
                <td>Arrivo</td>
                <td><asp:literal ID="ltr_DataArrivo" runat="server" /></td>
            </tr>
            <tr>
                <td><span title="Mezzo intervenuto">Mezzo</span></td>
                <td><asp:literal ID="ltr_mezzo" runat="server" /></td>
            </tr>
        </table>
   </Gec:GeSezione>

    <Gec:GeSezione ID="Sez_Info" runat="server" CodiceSezione="INFO" Descrizione="Informazioni Generali">              
        <table>
            <tr>
                <td>Data Incidente</td>
                <td colspan="3"><asp:literal ID="ltr_DataIncidente" runat="server" /></td>
            </tr>
            <tr>
                <td>Pertinenze Danneggiate &nbsp;&nbsp;</td>
                <td><asp:CheckBox ID="chk_PertDanneggiate" runat="server" Enabled="false" /></td>
            </tr>
             <tr>
                   <td>Presenza Feriti</td> <td><Gec:GeCheckBox ID="chk_PresenzaFeriti" runat="server" Enabled="false"/></td>
                   <td>Numero Feriti</td><td><Gec:GeTextBox ID="txt_NumeroFeriti" TipoCampo="Intero" solalettura="true" Columns="3" runat="server" /></td>
                </tr>
                 <tr>
                    <td>Presenza Testimoni</td><td><Gec:GeCheckBox ID="chk_PresenzaTestimoni" Enabled="false" runat="server" /></td>
                    <td><Gec:GeCheckBox ID="chk_NumTestimoniVer" Enabled="false" runat="server" Text="Verificato" /></td>
                   <td><Gec:GeCheckBox ID="chk_NumTestimoniRif" Enabled="false" runat="server" Text="Riferito" /></td>
                    
                </tr>
                 <tr>
                   
                     <td>Numero Testimoni</td><td colspan="3"><Gec:GeTextBox ID="txt_NumeroTestimoni" solalettura="true" Columns="3" TipoCampo="Intero" runat="server" /></td>
                </tr>
        </table>
    </Gec:GeSezione>

    <Gec:GeSezione ID="Sez_Veicoli" runat="server" CodiceSezione="VEIC" SolaLettura="true" Descrizione="Veicoli">
      <Gec:GeVeicoliTrasparenza ID="lis_Veicoli" runat="server" SolaLettura="true" />
    </Gec:GeSezione>

    <Gec:GeSezione ID="Sez_Allegati" runat="server" CodiceSezione="ALL"  Descrizione="Allegati Incidente">
        <asp:Repeater ID="rp_allegati" runat="server">
            <HeaderTemplate></HeaderTemplate>
            <ItemTemplate>
                <asp:HyperLink ID="hl_Risorsa" runat="server" Target="_blank" Font-Underline="true" />
            </ItemTemplate>
            <SeparatorTemplate>
                <br />
            </SeparatorTemplate>
        </asp:Repeater>
    </Gec:GeSezione>

    </form>
</body>
</html>

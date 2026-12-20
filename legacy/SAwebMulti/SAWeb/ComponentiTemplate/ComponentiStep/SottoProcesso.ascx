<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="SottoProcesso.ascx.vb" Inherits="SAWeb.Componenti.SottoProcesso" %>
<asp:UpdatePanel ID="pnl_Sotto" runat="server"><ContentTemplate>
 <Gec:GeSezione ID="Sez_Gen" Descrizione="Alternativa" runat="server" UpdatePanelID="pnl_Sotto">
    <table>
    
        <tr>
            <td>Descrizione Estesa</td>
            <td><Gec:GeTextBox ID="txt_Descrizione" runat="server" Columns="30"/></td>
        </tr>
<tr>
            <td>Step Necessario</td>
            <td><Gec:GeCheckBox ID="chk_Necessario" runat="server" Checked="true" /> </td>
        </tr>
        <tr>
            <td>Tempo massimo</td>
            <td><Gec:GeTextBox ID="txt_Giorni" runat="server"  Columns="30"/>&nbsp; Giorni</td>
        </tr>
        </table>
        
        </Gec:GeSezione>
        
        <Gec:GeSezione ID="Sez_Proc" Descrizione="Procedura" runat="server" UpdatePanelID="pnl_Sotto">
        <table>
        <tr>
            <td>Metodo Procedura</td>
            <td>
            <Gec:GeTextBox ID="txt_MetodoProcedura"  runat="server" Columns="50" />
            </td>
        </tr>
        </table>
        </Gec:GeSezione>    
        
         <Gec:GeSezione ID="Sez_WorkFlow" Descrizione="Dati Workflow" runat="server" UpdatePanelID="pnl_Sotto">
        <table>
        <tr>
            <td>Workflow disponibili</td>
            <td>
                 <Gec:GeDropDownList ID="ddl_WorkFlow" runat="server"  AutoPostBack="true"/>
             </td>
        </tr>
         <tr>
            <td>Passi workflow</td>
            <td>
                 <Gec:GeDropDownList ID="ddl_Passi" runat="server" />
             </td>
        </tr>
        </table>
        </Gec:GeSezione>    

</ContentTemplate></asp:UpdatePanel>
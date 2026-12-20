<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GestionePassword.aspx.vb" Inherits="SAWeb.GestionePassword" 
    title="Pagina senza titolo" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeContatti.ascx" tagname="GeContatti" tagprefix="uc1" %>    
    
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
   <Gec:GePannello ID="pnl_Pwd" Titolo="Credenziali d'accesso" runat="server">
        <br />
        In questa sezione <b><Gec:GeLabel ID="lbl_Nome" runat="server" /> <Gec:GeLabel ID="lbl_Cognome" runat="server" /></b> potrà modificare le sue credenziali d'accesso.
        <Gec:GeSezione ID="sez_Dati" runat="server" Descrizione="Gestione dati personali">
            <table>
                <tr />
                <tr>
                    <td><b>UtenteID&nbsp&nbsp</b></td>
                    <td><Gec:GeLabel ID="lbl_Utente" runat="server" /></td>
                </tr>
                <tr>
                    <td><b>Foto</b></td>
                    <td><uc1:GeRisorsaManager ID="rm_Utente" runat="server" /></td>
                </tr>
            </table>
        </Gec:GeSezione>
        <Gec:GeSezione ID="sez_Pwd" runat="server" Descrizione="Gestione password">
        Inserire i dati sottostanti solamente se si desidare modificare la password attuale<br /><br />
            <table>
                <tr>
                    <td><b>Vecchia Password&nbsp&nbsp</b></td>
                    <td><Gec:GeTextBox ID="txt_OldPwd" runat="server" TipoCampo="Testuale" TextMode="Password" /></td>
                </tr>
                <tr>
                    <td><b>Nuova Password</b></td>
                    <td><Gec:GeTextBox ID="txt_NewPwd" runat="server" TipoCampo="Testuale" TextMode="Password" /></td>
                </tr>
                <tr>
                    <td><b>Conferma nuova</b><br /><b>Password</b></td>
                    <td><Gec:GeTextBox ID="txt_ConfNewPwd" runat="server" TipoCampo="Testuale" TextMode="Password" /></td>
                </tr>
            </table>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

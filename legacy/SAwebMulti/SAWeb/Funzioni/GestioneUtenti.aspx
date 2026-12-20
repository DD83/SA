<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GestioneUtenti.aspx.vb" Inherits="SAWeb.GestioneUtenti" 
    title="Pagina senza titolo" %>
<%@ Register src="~/ComponentiTemplate/GePersona.ascx" tagname="GePersona" tagprefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello ID="pnl_GestUtente" runat="server" Titolo="Gestione Utente">
        <Gec:GeSezione ID="sez_Utente" runat="server" Descrizione="Utente">
           <Gec:GePersona ID="prs_utente" runat="server"/>
        </Gec:GeSezione>
        <Gec:GeSezione ID="szn_credenziali" runat="server" Descrizione="Credenziali d'accesso">
               <table>
                    <tr>
                       <td>
                            UserId
                      </td>
                       <td /> 
                       <td>
                            <Gec:GeTextBox ID="txt_UserId" runat="server" Columns="8" TipoCampo="Testuale" />
                      </td>
                    </tr>
                    <tr>
                        <td>
                            Password
                       </td>
                        <td /> 
                        <td>
                            <Gec:GeTextBox ID="txt_pwd" runat="server" Columns="8" TipoCampo="Testuale" TextMode="Password" />
                       </td>
                    </tr>
                    <tr>
                        <td>Conferma Password
                       </td>
                        <td /> 
                        <td>
                            <Gec:GeTextBox ID="txt_ConfPwd" runat="server" Columns="8" TipoCampo="Testuale" TextMode="Password" />
                       </td>
                    </tr>
                    <tr>
                        <td>
                            Stato
                            
                       </td>
                        <td /> 
                        <td>
                            <Gec:GeDropDownList ID="ddl_Stato" CampoDB="UfficioRegistro" runat="server">
                                    <asp:ListItem Text="Attivo" value="1" />
                                    <asp:ListItem Text="Non attivo" value="2" />
                            </Gec:GeDropDownList>                                 
                       </td>
                    </tr>
                    <tr>
                        <td>
                            Interno
                       </td>
                        <td /> 
                        <td>
                            <Gec:GeCheckBox ID="chk_Interno" runat="server" />
                       </td>
                    </tr>
                    <tr>
                        <td>
                            Inizio Attività
                       </td>
                        <td /> 
                        <td>
                            <Gec:GeTextBox ID="txt_InizioAtt" runat="server" TipoCampo="DataBreve" />
                       </td>
                    </tr>
                    <tr>
                        <td>
                            Fine Attività
                       </td>
                        <td /> 
                        <td>
                           <Gec:GeTextBox ID="txt_FineAtt" runat="server" TipoCampo="DataBreve" />        
                       </td>
                    </tr>
                    <tr> 
                        <td>
                            Ruoli Assegnati
                       </td>
                        <td /> 
                        <td>
                            <Gec:GeListBox ID="lst_Ruoli" runat="server" SelectionMode="Multiple" Height="150" />
                       </td>
                    </tr>   
               </table>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

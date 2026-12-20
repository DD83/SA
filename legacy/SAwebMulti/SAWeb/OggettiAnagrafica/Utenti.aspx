<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Utenti.aspx.vb" Inherits="SAWeb.Utenti" %>
<%@ Register src="~/ComponentiTemplate/GePersona.ascx" tagname="GePersona" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Utente" StileCentrale="true">
        
        <Gec:GeSezione runat="server" ID="GeSezionePersona" Descrizione="<%$ Resources:Common,ltl_DatiAnagrafici%>" CodiceSezione="Anag">
            <uc1:GePersona ID="GePersona1" runat="server" />
        </Gec:GeSezione>

        <Gec:GeSezione runat="server" ID="GeSezioneLogins" Descrizione="<%$ Resources:Common,ltl_DatiLogin%>" CodiceSezione="Login">
         
            <table class="ModelloInModello">
                <tr>
                    <td><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_nomeUtente%>" /></td>
                    <td><Gec:GeTextBox ID="txt_username" runat="server" CampoDB="UserName" OnTextChanged="ValueChanged" Obbligatorio="true" /></td>
                    <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Password%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="txt_pswd" TextMode="password" runat="server" CampoDB="Password" OnTextChanged="ValueChanged" Obbligatorio="true" />
                        <asp:Label runat="server" ID="lbPwdInChiaro" Visible="false"></asp:Label>
                    </td>
                    <td><Gec:GeTextBox ID="txt_pwdGenerata" runat="server" Visible="false" SolaLettura="true" Enabled="false" /></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                    <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_ConfermaPassword%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="txt_pswd2" TextMode="password" runat="server" Obbligatorio="true" />
                        <asp:CompareValidator ID="comp_pwd" runat="server" ControlToCompare="txt_pswd2" ControlToValidate="txt_pswd" ErrorMessage="<%$ Resources:Common,ltl_PasswordNonCoincide%>" Display="Dynamic" />
                    </td>
                    <td><Gec:GeLinkButton ID="cmd_GeneraPwd" runat="server" ImageUrl="~/images/simboli/kgpg_gen.png" ToolTip="<%$ Resources:Common,ltl_GeneraPassword%>" Text="<%$ Resources:Common,ltl_GeneraPassword%>" OnClick="GeneraPassword" CausesValidation="false" /></td>
                </tr>
                <tr>
                    <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_DataInizioAttivita%>" /></td>
                    <td><Gec:GeTextBox ID="txt_DataInizio" runat="server" CampoDB="DataCreazione" OnTextChanged="ValueChanged" Obbligatorio="true" TipoCampo="DataBreve" /></td>
                    <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_DataFineAttivita%>" /></td>
                    <td><Gec:GeTextBox ID="txt_DataFine" runat="server" CampoDB="DataCancellazione" OnTextChanged="ValueChanged" TipoCampo="DataBreve" /></td>
                    <td></td>
                </tr>
                
                <tr>
                    <td style="vertical-align:top"><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Ruolo%>" /></td>
                    <td colspan="4"><Gec:GeListBox ID="list_Ruoli" runat="server" SelectionMode="Multiple" OnSelectedIndexChanged="ValueChanged" CampoDB="IdRuolo" /></td>
                </tr>
            </table>

        </Gec:GeSezione>

        <asp:UpdatePanel runat="server" ID="pnl_Salva">
            <ContentTemplate>
                <ul id="ul_Pulsanti" class="Bottoni" style="float:right;padding-right:50px">
                    <li><Gec:GeLinkButton ID="BTN_Salva" Visible="false" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" OnClick="SalvaElemento" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_Salva%>" SingoloClickContainer="ul_Pulsanti" /></li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>


    </Gec:GePannello>
     
    

</asp:Content>

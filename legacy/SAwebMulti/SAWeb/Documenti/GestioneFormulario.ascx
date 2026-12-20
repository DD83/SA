<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GestioneFormulario.ascx.vb" Inherits="SAWeb.GestioneFormulario" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/Allegati.ascx" TagName="Allegati" TagPrefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="Gec" %>

<asp:UpdatePanel ID="UP_Dati" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="pnl_Formulario" Descrizione="Dati Formulario" CodiceSezione="Formu" UpdatePanelID="UP_Dati">
            <table cellpadding="2" cellspacing="2">
                <tr>
                    <td>Regione</td>
                    <td>
                        <Gec:GeAutoCompleter ID="AUT_Regione" 
                                            ServiceMethod="GetRegione" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDRegione" 
                                            ContextKey="-1"
                                            ValoreDB='<%#Formulario.Zona.IDRegione%>'
                                            Text='<%#Formulario.Zona.Regione%>'
                                            runat="server" Columns="20" />
                    </td>
                    <td>CLO</td>
                    <td><Gec:GeDropDownList runat="server" ID="DDL_CLO" CampoDB="CLO.ID" OnSelectedIndexChanged="ValueChanged" Obbligatorio="true" /></td>
                </tr>
                <tr>
                    <td>Data svuotamento</td>
                    <td><Gec:GeTextBox runat="server" ID="txt_DataSvuotamento" CampoDB="DataSvuotamento" OnTextChanged="ValueChanged" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td colspan="3">
                        <Gec:GeRisorsaManager ID="Ris_Doc" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                    </td>
                    <td></td>
                </tr>     
            </table>
        </Gec:GeSezione>   
    </ContentTemplate>
</asp:UpdatePanel>           

<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi" UpdatePanelID="UP_Comandi">
    <asp:UpdatePanel ID="UP_Comandi" runat="server">
        <ContentTemplate>
            <ul id="ul1" class="Bottoni">
                <li><Gec:GeLinkButton ID="cmd_Salva" runat="server" Text="Salva formulario" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul1" /></li>
                <li><Gec:GeLinkButton ID="cmd_EliminaPagamento" runat="server" Text="Elimina formulario" ImageUrl="~/images/master/bottoni/Elimina.png" SingoloClickContainer="ul1" OnClientClick="confirm('Confermi l\'eliminazione del formulario?')" /></li>
            </ul>
        </ContentTemplate>
    </asp:UpdatePanel>                                     
</Gec:GeSezione>

        
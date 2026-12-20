<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeIndirizzo.ascx.vb" Inherits="SAWeb.Componenti.GeIndirizzo" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<asp:UpdatePanel runat="server" ID="pnl_Indirizzo">
    <ContentTemplate>
        <fieldset style="padding:2px 2px 2px 2px">
            <legend><Gec:GeLabel ID="lbl_Titolo" runat="server" /></legend>

            <asp:UpdateProgress ID="udp_Indirizzo" runat="server" AssociatedUpdatePanelID="pnl_Indirizzo" DynamicLayout="false">
                <ProgressTemplate>
                        <asp:image ID="img_indirizzo" runat="server" ImageUrl="~/images/ajax-loader-sezione.gif" ToolTip="In aggiornamento..." />
                </ProgressTemplate>
            </asp:UpdateProgress>            
                        
            <table style="padding:0;margin:2px 0 2px 0">
                <tr>
                    <td><Gec:GeLiteral ID="ltl_Indirizzo" runat="server" Text="<%$ Resources:Common,ltl_Indirizzo%>" /></td>
                    <td style="white-space:nowrap;padding:0 0 2px 2px">
                        <Gec:GeTextBox ID="txt_Indirizzo" runat="server" Columns="45" campodb="Indirizzo" OnTextChanged="ModificaIndirizzo" ToolTip="<%$ Resources:Common,ltl_Toponimo%>" />
                        <Gec:GeLiteral ID="ltl_Civico" runat="server" Text="<%$ Resources:Common,ltl_Civico%>" />
                        <Gec:GeTextBox ID="txt_Civico" runat="server" Columns="5" campodb="Civico" OnTextChanged="ModificaIndirizzo" ToolTip="<%$ Resources:Common,ltl_CivicoDesc%>" />
                   </td>
                </tr>
                <tr>
                    <td align="right"><Gec:GeLiteral ID="ltl_Cap" runat="server" Text="<%$ Resources:Common,ltl_Cap%>" /></td>
                    <td style="white-space:nowrap;padding:0 0 0 2px">
                        <Gec:GeTextBox ID="txt_Cap" runat="server" campodb="Cap" OnTextChanged="ModificaIndirizzo" ToolTip="<%$ Resources:Common,ltl_CapDesc%>" TipoCampo="CAP" />
                        <Gec:GeLiteral ID="ltl_Comune" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" />
                             <Gec:GeAutoCompleter ID="AcComune" 
                                        ServiceMethod="GetComuni" 
                                        CampoDB="IDComune"
                                        ContextKey="-1"
                                        columns="30"
                                        runat="server" />
                        <Gec:GeTextBox ID="txt_ProvinciaSigla" runat="server" SolaLettura="true" Columns="2" AutoSize="true" ToolTip="<%$ Resources:Common,ltl_Provincia%>" />
                   </td>
                </tr>
            </table>
        </fieldset>
    </ContentTemplate>
</asp:UpdatePanel>

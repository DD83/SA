<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeRicercaTratte.ascx.vb" Inherits="SAWeb.GeRicercaTratte" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<table class="Modello">
    <tr runat="server" id="Tr_Regione">
        <td><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td>
        <td>
            <Gec:GeAutoCompleter ID="AUT_Regione" 
                                        ServiceMethod="GetRegione" 
                                        OnValoreSettato="SetItemCompleter"
                                        CampoDB="IDRegione" 
                                        ContextKey="-1"
                                        runat="server" Width="200px" />
        </td>
    </tr>
    <tr runat="server" id="Tr_Provincia">
        <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
        <td>
          <Gec:GeAutoCompleter ID="AUT_Provincia" 
                                        ServiceMethod="GetProvince" 
                                        OnValoreSettato="SetItemCompleter"
                                        CampoDB="IDProvincia" 
                                        ContextKey="-1"
                                        runat="server" Width="200px" />
        </td>
    </tr>

</table>

<table class="Modello">    
    <tr>
        <td style="vertical-align:top">
            <table class="ModelloInModello">        
                <tr runat="server" id="Tr_Comune">
                   <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
                    <td>
                        <Gec:GeAutoCompleter ID="AUT_Comune" 
                                        ServiceMethod="GetComuni" 
                                        OnValoreSettato="SetItemCompleter"
                                        CampoDB="IDComune" 
                                        ContextKey="-1"
                                        runat="server" Width="200px" />
                    </td>
                    <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>" /></td>
                    <td>
                    <Gec:GeDropDownList ID="DDL_Circoscrizione" SolaLettura="true" AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" runat="server" CampoDB="IDCircoscrizione" />
                    </td>
                </tr>
                <tr runat="server" id="Tr_Tratta">
                    <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_TipoStrada%>" /></td>
                    <td>
                        <Gec:GeDropDownList ID="DDL_TipoStrada" AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" runat="server" CampoDB="IDTipoStrada" />
                    </td>
                    <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Tratta%>" /></td>
                    <td>
                        <Gec:GeDropDownList ID="DDL_Tratta" AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" CampoDB="IDTratta" runat="server" />
                    </td>
                </tr>
            </table>
        </td>
        <td style="vertical-align:top">
            <asp:Repeater ID="rp_Ordine" runat="server">
                <HeaderTemplate>
                    <table class="Tabella1">
                    <tr><th colspan="2"><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_OrdineChiamata%>" /></th> </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%#DataBinder.Eval(Container.DataItem, "persona.Denominazione")%></td>
                        <td><Gec:GeTextBox id="txt_OrdineCLO" Columns="4" runat="server" OnTextChanged="ValueChanged" AutoPostBack="true" /></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </td>
    </tr>
</table>
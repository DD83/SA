<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeTratta.ascx.vb" Inherits="SAWeb.GeTratta" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<table class="ModelloInModello">
    <tr>
        <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Regione" 
                                                ServiceMethod="GetRegione" 
                                                OnValoreSettato="SetItemCompleter"
                                                CampoDB="IDRegione" 
                                                ContextKey="-1"
                                                Columns="40"
                                                TabIndex="1" />
        </td>
        <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Gestore%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Gestore" 
                                                ServiceMethod="GetFornitoriTipo" 
                                                ContextKey="Enti"
                                                OnValoreSettato="SetItemCompleter"
                                                EnableCaching="False"
                                                CampoDB="ID" 
                                                Columns="40"
                                                TabIndex="4" />
        </td>
        <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Direzione%>" /></td>
        <td><Gec:GeTextBox ID="TXT_Direzione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="Direzione" runat="server" TabIndex="9" /></td>
    </tr>
    <tr>
        <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Provincia" 
                                                ServiceMethod="GetProvince" 
                                                OnValoreSettato="SetItemCompleter"
                                                CampoDB="IDProvincia" 
                                                ContextKey="-1"
                                                Columns="40"
                                                TabIndex="2" />
        </td>
        <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Regional%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Referente" 
                                                ServiceMethod="GetFornitoriTipo" 
                                                ContextKey="Ref"
                                                OnValoreSettato="SetItemCompleter"
                                                EnableCaching="False"
                                                CampoDB="ID" 
                                                Columns="40"
                                                TabIndex="5" />
        </td>
        <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Uscita%>" /></td>
        <td><Gec:GeTextBox ID="TXT_USCITA" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="Uscita" runat="server" TabIndex="10" /></td>
    </tr>
    <tr>
        <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Comune" 
                                                ServiceMethod="GetComuni" 
                                                OnValoreSettato="SetItemCompleter"
                                                CampoDB="IDComune" 
                                                ContextKey="-1"
                                                Columns="40" 
                                                TabIndex="3"/>
        </td>
        <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Commerciale%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Commerciale" 
                                                ServiceMethod="GetFornitoriTipo" 
                                                ContextKey="Com"
                                                OnValoreSettato="SetItemCompleter"
                                                EnableCaching="False"
                                                CampoDB="ID" 
                                                Columns="40"
                                                TabIndex="6" />
        </td>
        <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_DalKm%>" /></td>
        <td><Gec:GeTextBox ID="TXT_DALKM" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="DalKm" runat="server" TabIndex="11" /></td>
    </tr>
    <tr>
        <td></td>
        <td></td>
        <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_Superpartes%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_Super" 
                                                ServiceMethod="GetFornitoriTipo" 
                                                ContextKey="Sup"
                                                OnValoreSettato="SetItemCompleter"
                                                EnableCaching="False"
                                                CampoDB="ID" 
                                                Columns="40"
                                                TabIndex="7" />
        </td>
        <td><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_AlKm%>" /></td>
        <td><Gec:GeTextBox ID="TXT_ALKM" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="AlKm" runat="server" TabIndex="12" /></td>
    </tr>
    <tr>
        <td></td>
        <td></td>
        <td><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_CLO%>" /></td>
        <td>
            <Gec:GeAutoCompleter runat="server" ID="AUT_CLO" 
                                                ServiceMethod="GetFornitoriTipo" 
                                                ContextKey="CLO"
                                                OnValoreSettato="SetItemCompleter"
                                                CampoDB="ID" 
                                                Columns="40"
                                                TabIndex="8" />
        </td>
        <td></td>
        <td></td>
    </tr>
</table>

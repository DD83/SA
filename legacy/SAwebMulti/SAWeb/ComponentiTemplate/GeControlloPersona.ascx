<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeControlloPersona.ascx.vb" Inherits="SAWeb.Componenti.GeControlloPersona" %>
<%@ Register src="~/ComponentiTemplate/GeIndirizzo.ascx" tagname="GeIndirizzo" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeContatti.ascx" tagname="GeContatti" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<asp:UpdatePanel runat="server" ID="pnl_ControlloPersona">
    <ContentTemplate>
         <table>
            <tr>
                <td><asp:Literal ID="lbl_TipoPersona" runat="server" Text="<%$ Resources:Common, ltl_TipoPersona%>" /></td>
                <td colspan="3">
                    <Gec:GeRadioButtonList ID="rbl_TipoPersona" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" CampoDB="TipoPersona" RepeatLayout="Flow">
                        <asp:ListItem Value="1" Text="<%$ Resources:Common, ltl_Fisica%>" Selected="True" />
                        <asp:ListItem Value="2" Text="<%$ Resources:Common, ltl_Giuridica%>" />
                    </Gec:GeRadioButtonList>            
               </td>
                <td><Gec:GeLabel ID="lbl_Foto" runat="server" /></td>
            </tr>
            <tr>
                <td><Gec:GeLabel ID="lbl_Titolo" runat="server" Text="<%$ Resources:Common,ltl_Titolo%>" /></td>
                <td><Gec:GeDropDownList ID="ddl_Titoli" runat="server"  OnSelectedIndexChanged="ModificaPersona" CampoDB="Titolo.ID" /></td>
                <td></td>
                <td></td>
                <td rowspan="5">
                   <uc1:GeRisorsaManager ID="GeRisorsaManager1" runat="server" SoloImmagini="true" />
               </td>
            </tr>
            <tr>
                <td><Gec:GeLabel ID="lbl_Cognome" runat="server" /></td>
                <td><Gec:GeTextBox ID="txt_Cognome" runat="server" Obbligatorio="true" OnTextChanged="ModificaPersona" CampoDB="Cognome"/></td>
                <td><Gec:GeLabel ID="lbl_Nome" runat="server" Text="<%$ Resources:Common, ltl_Nome%>" /></td>
                <td><Gec:GeTextBox ID="txt_Nome" runat="server" OnTextChanged="ModificaPersona" CampoDB="Nome"/></td>
            </tr>
            <tr>
                <td><Gec:GeLabel ID="lbl_CodiceFiscale" runat="server" Text="<%$ Resources:Common, ltl_CodiceFiscale%>" /></td>
                <td>
                    <Gec:GeTextBox ID="txt_CF" runat="server" OnTextChanged="ModificaPersona" TipoCampo="Codicefiscale" CampoDB="CodiceFiscale" /><Gec:GeLinkButton ID="Link_CF" runat="server" CausesValidation="False" Text="Calcola" ImageUrl="~/images/simboli/gear.png" />
                    <Gec:GeTextBox ID="txt_CFPG" runat="server" OnTextChanged="ModificaPersona" CampoDB="CodiceFiscale" />
               </td>
                <td><Gec:GeLabel ID="lbl_PartitaIva" runat="server" Text="<%$ Resources:Common, ltl_PartitaIva%>" /></td>
                <td><Gec:GeTextBox ID="txt_Piva" runat="server" TipoCampo="PartitaIva" OnTextChanged="ModificaPersona" CampoDB="PartitaIva" /></td>
            </tr>
            <tr>
                <td><Gec:GeLabel ID="lbl_Sesso" runat="server" Text="<%$ Resources:Common, ltl_Sesso%>" /></td>
                <td>
                    <Gec:GeDropDownList ID="ddl_Sesso" runat="server" OnSelectedIndexChanged="ModificaPersona" CampoDB="Sesso">
                        <asp:ListItem Text="" />
                        <asp:ListItem Text="<%$ Resources:Common, ltl_Maschio%>" Value="M" />
                        <asp:ListItem Text="<%$ Resources:Common,ltl_Femmina%>" Value="F" />
                    </Gec:GeDropDownList>
               </td>
                <td><Gec:GeLabel ID="lbl_DataNascita" runat="server" Text="<%$ Resources:Common,ltl_DataNascita%>" /></td>
                <td>
                    <Gec:GeTextBox ID="txt_DataNascita" runat="server" TipoCampo="DataBreve" OnTextChanged="ModificaPersona" CampoDB="DataNascita"/>
               </td>
            </tr>
            <tr>
                <td>
                    <Gec:GeLabel ID="lbl_ComuneNascita" runat="server" Text="<%$ Resources:Common,ltl_ComuneNascita%>" />
               </td>
                <td>
                    <Gec:GeAutoCompleter ID="AcComuneNascita" 
                                        ServiceMethod="GetComuni" 
                                        ContextKey="-1"
                                        columns="30"
                                        CampoDB ="idComuneNascita"
                                        runat="server" />
               </td>
                <td>
                    <Gec:GeLabel ID="lbl_ProvinciaNascita" runat="server" Text="<%$ Resources:Common,ltl_ProvinciaNascita%>" />
               </td>
                <td>
                    <Gec:GeTextBox ID="txt_ProvinciaNascita" runat="server" CampoDB="ProvinciaNascita" SolaLettura="true" AutoSize="true" />
                    <Gec:GeTextBox ID="txt_ProvinciaNascitaSigla" runat="server" SolaLettura="true" Columns="2" Autosize="true" CampoDB="ProvinciaNascitaSigla" />
               </td>
            </tr>
            <tr>
                <td colspan="5" style="padding-bottom:5px">
                    <uc1:GeIndirizzo id="GeIndirizzo_Residenza" runat="server" Titolo="Indirizzo Residenza" />
                    <Gec:GeCheckBox ID="Chk_Spedizione" runat="server" Text="<%$ Resources:Common,ltl_SpecIndAlternativo%>" AutoPostBack="true" OnCheckedChanged="ModificaPersona" CampoDB="SpecificaIndirizzoRecapito" />
                    <uc1:GeIndirizzo id="GeIndirizzo_Recapito" runat="server" Titolo="<%$ Resources:Common,ltl_IndirizzoRecapito%>" />
               </td>
                <td style="padding-bottom:5px">&nbsp;</td>
            </tr>
            <tr>
                <td colspan="5">
                    <uc1:GeContatti id="GeContatti1" runat="server" />
               </td>
                <td>&nbsp;</td>
            </tr>
        </table>

    </ContentTemplate>
</asp:UpdatePanel>
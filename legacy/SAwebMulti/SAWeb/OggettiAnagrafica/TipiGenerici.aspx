<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TipiGenerici.aspx.vb" Inherits="SAWeb.TipiGenerici" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_TipoGenerico%>" StileCentrale="true">
        <asp:UpdatePanel ID="UP_Tip" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneDati" Descrizione="<%$ Resources:Common,ltl_InfoGenerali%>" CodiceSezione="Gen" UpdatePanelID="UP_Tip">
                    <table class="Modello">
                        <tr runat="server" id="TR_Padre">
                            <td>
                                <Gec:GeLabel ID="lbl_Padre" Txt="<%$ Resources:Common,ltl_Marca%>" runat="server" />
                            </td>
                            <td>
                                <Gec:GeDropDownList ID="ddl_Padre" AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" CampoDB="IDPadre" runat="server" />
                            </td>
                        </tr>
                        <tr runat="server" id="TR_Codice">
                            <td>
                                <Gec:GeLabel ID="lbl_Codice" Txt="<%$ Resources:Common,ltl_Codice%>" runat="server" /></td>
                             <td>
                                <Gec:GeTextBox ID="txt_Codice" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="Codice" runat="server" Obbligatorio="true" />
                            </td>
                        </tr>
                        <tr>
                            <td><Gec:GeLabel ID="lbl_Descrizione" Txt="" runat="server" /></td>
                             <td>
                                <Gec:GeTextBox ID="txt_Descrizione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DescrizioneTipo" runat="server" Obbligatorio="true" />
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel runat="server" ID="Upd1">
            <ContentTemplate>
                <ul id="ul_Pulsanti" class="Bottoni" style="float:right;padding-right:50px">
                    <li><Gec:GeLinkButton ID="BTN_Salva" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" OnClick="SalvaElemento" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_Salva%>" SingoloClickContainer="ul_Pulsanti" /></li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>

    </Gec:GePannello>
    
</asp:Content>

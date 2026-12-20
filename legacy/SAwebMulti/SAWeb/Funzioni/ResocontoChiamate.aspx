<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ResocontoChiamate.aspx.vb" Inherits="SAWeb.ResocontoChiamate" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Resoconto chiamate" StileCentrale="true">
        <asp:UpdatePanel ID="UPdatep" runat="server">
            <ContentTemplate>         
                <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="UPdatep">
                    <table>
                        <tr>
                            <td>Dalla data</td>
                            <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                            <td>Alla data</td>
                            <td><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                        </tr>
                        <tr>
                            <td>Regione</td>
                            <td><Gec:GeDropDownList ID="ddl_Regione" runat="server" AutoPostBack="true" /></td>
                            <td>Provincia</td>
                            <td><Gec:GeDropDownList ID="ddl_Provincia" runat="server" AutoPostBack="true"/></td>
                        </tr>
                        <tr>
                            <td>Comune</td>
                            <td><Gec:GeDropDownList ID="ddl_Comune" runat="server" /></td>
                            <td>Corpo</td>
                            <td><Gec:GeDropDownList ID="ddl_TipoFornitore" runat="server" /></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>            
        </asp:UpdatePanel>


        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
            <asp:UpdatePanel ID="up_Comandi" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottoni" class="Bottoni">
                        <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                        <li><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></li>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_stampa" />
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>

    </Gec:GePannello>   
</asp:Content>

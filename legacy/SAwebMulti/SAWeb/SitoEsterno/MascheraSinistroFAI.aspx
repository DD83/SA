<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MascheraSinistroFAI.aspx.vb" Inherits="SAWeb.MascheraSinistroFAI" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello ID="pnl_Sinistro" runat="server" Titolo="Sinistro">

    <Gec:GeSezione runat="server" ID="Sez_DatiGenerali" Descrizione="Dati generali" SolaLettura="True" CodiceSezione="GEN">
          <table>
            <tr>
                <td>Data sinistro</td>
                <td><Gec:GeTextBox ID="txt_DataSinistro" runat="server" TipoCampo="DataBreve" /></td>
            </tr>
        </table>
    </Gec:GeSezione>
    <br />

    <Gec:GeSezione runat="server" ID="Sez_LocalizzazioneIncidente" Descrizione="Localizzazione Incidente" SolaLettura="True" CodiceSezione="LOC">
        <table>
            <tr>
                <td>Comune</td>
                <td><Gec:GeTextBox ID="txt_comune" runat="server" Columns="50"  /></td>
            </tr>
            <tr>
                <td>Indirizzo</td>
                <td><Gec:GeTextBox ID="txt_Indirizzo" runat="server" Columns="100" />
                </td>
            </tr>
        </table>
    </Gec:GeSezione>
    <br />

    <Gec:GeSezione ID="Sez_Allegati" runat="server" CodiceSezione="ALL" SolaLettura="true"  Descrizione="Allegati Incidente">
        <Gec:GeGridView ID="gv_Allegati" runat="server" AutoGenerateColumns="False" Caption="Lista Documenti" AllowPaging="false" CaptionWrap="false">
            <Columns>
                <asp:TemplateField HeaderText="Allegato">
                    <ItemTemplate>
                        <Gec:GeRisorsaManager ID="Ris_Allegato" SoloImmagini="false" MostraLinkTestuale="true" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
    </Gec:GeSezione>

</Gec:GePannello>
</asp:Content>

<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeEditorModello.ascx.vb" Inherits="SAWeb.ComponentiDocumenti.GeEditorModello" %>
<table class="Modello">
    <tr>
        <td valign="top">
            <asp:Repeater runat="server" ID="rp_Variabili">
                <HeaderTemplate>
                    <strong>Lista variabili</strong>
                    <br />
                    <br />
                </HeaderTemplate>
                <ItemTemplate>
                    <Gec:GeLinkButton runat="server" ID="lnk_Variavile" ImageUrl="~/images/simboli/add1_16x16.png" text='<%#bind("NomeVariabile")%>' />
                    <br />
                </ItemTemplate>
            </asp:Repeater>
        </td>
        <td valign="top" runat="server" id="td_Editori">
            <Gec:GeHtmlEditor ID="ghe_Intestazione" runat="server" CampoDB="Intestazione"  Height="150" OnContentChanged="AggiornaModello" Titolo="Intestazione" />
            <Gec:GeHtmlEditor ID="ghe_Oggetto"      runat="server" CampoDB="Oggetto"       Height="150" OnContentChanged="AggiornaModello" Titolo="Oggetto" />
            <Gec:GeHtmlEditor ID="ghe_Corpo"        runat="server" CampoDB="Corpo"         Height="500" OnContentChanged="AggiornaModello" Titolo="Testo" />
            <Gec:GeHtmlEditor ID="ghe_PièDiPagina"  runat="server" CampoDB="PièDiPagina"   Height="150" OnContentChanged="AggiornaModello" Titolo="Piè di pagina" />
        </td>
    </tr>
</table>
<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StampaProforme.aspx.vb" Inherits="SAWeb.StampaProforme" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Stampa Proforme" StileCentrale="true">

     <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
            <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="UPdatep">
                <table>
                    <tr>
                        <td>Dalla data</td>
                        <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                        <td>Alla data</td>
                        <td><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>Banca</td>
                        <td colspan="3"><Gec:GeDropDownList runat="server" ID="ddl_Banca" Obbligatorio="true" /></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="4"></td>
                        <td>
                            <Gec:GeLinkButton id="cmd_Cerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" />
                        </td>
                    </tr>
                </table>
                <br />
                
                <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
                <br />
                &nbsp;&nbsp;&nbsp;<Gec:GeLinkButton id="cmd_Stampa" runat="server" Text="Crea stampe proforma" ImageUrl="~/images/master/bottoni/Stampa.png" Visible="false" />
                <br />
                <asp:Literal runat="server" ID="ltr_messaggio2" />
                <br />
                &nbsp;&nbsp;&nbsp;<Gec:GeHyperLink ID="cmd_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" Visible="false" />
                    
            </Gec:GeSezione>
         </ContentTemplate>
    </asp:UpdatePanel> 
    
  </Gec:GePannello>
</asp:Content>

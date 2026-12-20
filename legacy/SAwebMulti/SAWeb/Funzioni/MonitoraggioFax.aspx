<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MonitoraggioFax.aspx.vb" Inherits="SAWeb.MonitoraggioFax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
     <Gec:GePannello runat="server" ID="GePannello1" Titolo="Monitoraggio Fax" StileCentrale="true">
         <Gec:GeSezione runat="server" ID="Sez_Ric" Descrizione="Ricerca">
               <table><tr>
                <td>Data dal</td>
                <td><Gec:GeTextBox runat="server" ID="txtDataDal" TipoCampo="DataBreve"></Gec:GeTextBox></td>
                <td>Data al</td>
                <td><Gec:GeTextBox runat="server" ID="txtDataAl" TipoCampo="DataBreve"></Gec:GeTextBox></td>
            </tr></table>
         </Gec:GeSezione>
        <Gec:GeSezione runat="server" ID="sz_generale">
          
            <Gec:GeGridView ID="dg_Moni" runat="server" AutoGenerateColumns="False" ShowHeader="True">
                <Columns>
                    <asp:BoundField HeaderText="Invio Richiesta" DataField="NumRichiesta" />
                    <asp:BoundField HeaderText="Data Invio" DataField="DataInvio" />
                    <asp:BoundField HeaderText="Stato Invio" DataField="Stato" />
                    <asp:BoundField HeaderText="Descrizione Risultato Invio" DataField="Errore" />
                    
                </Columns>
            </Gec:GeGridView>

            <Gec:GeLinkButton ID="btn_Ricerca" runat="server" Text="Ricerca...." ImageUrl="~/images/simboli/search.png" />
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

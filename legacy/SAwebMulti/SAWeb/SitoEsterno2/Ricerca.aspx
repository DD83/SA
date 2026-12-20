<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Ricerca.aspx.vb" Inherits="SAWeb.RicercaSitoEsterno2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div runat="server" id="div_PaginaInvalida">
            Errore!
        </div>
        <div runat="server" id="div_PaginaValida">
            <table>
                <tr>
                    <td>Targa</td>
                    <td><asp:TextBox ID="txt_targa" runat="server"/></td>
                </tr>
                <tr>
                    <td>Data incidente dal</td>
                    <td>
                        <asp:TextBox ID="txt_dataDal" runat="server"/> al <asp:TextBox ID="txt_dataAl" runat="server"/>
                    </td>
                </tr>
                <tr>
                    <td>Provincia</td>
                    <td><asp:TextBox ID="txt_provincia" runat="server"/></td>
                </tr>
            </table>
            <br />
            <br />
            <asp:LinkButton ID="cmd_ricerca" runat="server" Text="Ricerca" Font-Underline="true" Font-Bold="true" />
            <br />
            <br />
            Mostrate al massimo: <asp:Literal ID="ltr_topRighe" runat="server" /> righe
            <asp:DataGrid ID="dg_trasparenza" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:TemplateColumn>
                        <ItemTemplate>
                            <asp:HyperLink ID="hl_dettaglio" runat="server" Text='<%# bind("Numero")%>' NavigateUrl="#" Target="_blank" Font-Underline="true" Font-Bold="true" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:BoundColumn DataField="DataIncidente" HeaderText="Data Incidente" />
                    <asp:TemplateColumn HeaderText="Comune">
                        <ItemTemplate>
                            <asp:Literal ID="ltr_comune" runat="server" Text='<%#bind("Tratta.Comune") %>' />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Circoscrizione">
                        <ItemTemplate>
                            <asp:Literal ID="ltr_circoscrizione" runat="server" Text='<%#bind("Tratta.Circoscrizione") %>' />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:BoundColumn DataField="QtaVeicoli" HeaderText="Q.ta veicoli" />
                    <asp:BoundColumn DataField="QtaAllegati" HeaderText="Q.ta allegati" />
                </Columns>
            </asp:DataGrid>
        </div>
    </form>
</body>
</html>


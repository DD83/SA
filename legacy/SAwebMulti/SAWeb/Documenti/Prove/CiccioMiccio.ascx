<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="CiccioMiccio.ascx.vb" Inherits="SAWeb.CiccioMiccio" %>
<%@ Register src="~/ComponentiTemplate/GePersona.ascx" tagname="GePersona" tagprefix="uc1" %>
<Gec:GeSezione ID="Pnl_Gen" CodiceSezione="Gen" Descrizione="Dati Generale" Width="100%" runat="server">
        <table cellspacing="2" cellpadding="2" border="0">
            <tr>
                <td>Pippo:</td>
                <td>
                    <Gec:GeTextBox ID="txt_Prova" runat="server" CampoDB="Prova" TipoCampo="Testuale" AutoPostBack="true" />
                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="UpDatePersona" runat="server">
        <ContentTemplate>
            
    </ContentTemplate>
    </asp:UpdatePanel>
  </Gec:GeSezione>


<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RicercaFormulari.aspx.vb" Inherits="SAWeb.RicercaFormulari" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca formulari" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="Rp1">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="Rp1" DefaultButton="btn_fake">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Formulario</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Nome CLO</td>
                                <td><Gec:GeTextBox ID="txt_CLO" runat="server" TipoCampo="Testuale" /></td>
                                <td>Data svuotamento</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DallaData" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_AllaData" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                        </table>               
                    </td>
                </tr>
                <tr>
                    <td colspan="2" valign="top">
                        <b>Localizzazione</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Regione</td> 
                                <td><Gec:GeDropDownList ID="ddl_Regione" runat="server" AutoPostBack="true" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <Gec:GelinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaFormulari" style="float:right"/>
            <asp:Button ID="btn_fake" runat="server" OnClick="RicercaFormulari" style="display:none" />
        </Gec:GeSezione>

        <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">

            <table style="width:100%" runat="server" id="tbl_testa">
                <tr>
                    <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                    <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                </tr>
            </table>
     
            <asp:Repeater ID="rp_Formulari" runat="server">
                <HeaderTemplate>
                    <table class="Tabella1">
                        <tr>
                            <th>Numero Formulario</th>
                            <th>Data Formulario</th>
                            <th>Data Svuotamento</th>
                            <th>CLO</th>
                            <th>Regione</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                        <tr>
                            <td style="white-space:nowrap">
                                <Gec:GeHyperLink ID="GeHyperLink2" runat="server" NavigateUrl='<%# "~/default.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" Text='<%#eval("Numero") %>' ToolTip="Vai al formulario" Font-Bold="true" Target="_blank" />
                            </td>
                           <td><%#Eval("Datadocumento", "{0:d}")%></td>
                           <td><%#Eval("DataSvuotamento", "{0:d}")%></td>
                           <td><%#Eval("Nominativo")%></td>
                           <td><%#Eval("Regione")%></td>
                        </tr>
                 </ItemTemplate>
                 <FooterTemplate>
                    </table>
                 </FooterTemplate>
            </asp:Repeater>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>


</Gec:GePannello>
</asp:content>
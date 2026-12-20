<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaAnia.aspx.vb"
    Inherits="SAWeb.RicercaAnia" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>

<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="<%$ Resources:Common,ltl_RicercaProforme%>" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="UpdatePanel1">
            <ContentTemplate>
                <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="<%$ Resources:Common,ltl_Ricerca%>" UpdatePanelID="UpdatePanel1">
                    <table class="Modello">
                        <tr>
                            <td style="vertical-align:top">
                                <b><%$ Resources:Common,ltl_Veicoli%></b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td><b>Targa</b></td>
                                        <td><Gec:GeTextBox ID="GeTextBox_targa" runat="server" Columns="10"/></td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="bottom">
                                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" ImageUrl="~/images/simboli/search.png" Text="Ricerca" Visible="true" OnClick="RicercaAnia" />
                            </td>
                        </tr>
                    </table>
                 </Gec:GeSezione>

                <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">

                    <table style="width:100%" runat="server" id="tbl_testa">
                        <tr>
                            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                        </tr>
                    </table>
                    <br />

                    <asp:Repeater ID="rp_Moduli" runat="server">
                        <HeaderTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <th>Protocollo</th>
                                    <th>Data</th>
                                    <th>Targa</th>
                                    <th>Marca</th>
                                    <th>Modello</th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" Text='Vai al modulo' ToolTip="Vai al modulo" Font-Bold="true" Target="_blank" />
                                </td>
                               <td><%#Eval("DataDocumento", "{0:d}")%></td>
                               <td><%#Eval("Targa")%></td>
                               <td><%#Eval("Marca")%></td>
                               <td><%#Eval("Modello")%></td>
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

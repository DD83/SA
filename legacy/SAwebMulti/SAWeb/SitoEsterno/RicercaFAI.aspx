<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaFAI.aspx.vb" Inherits="SAWeb.RicercaFAI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Pratiche FAI" StileCentrale="true">

    <asp:UpdatePanel runat="server" ID="upd1">
        <ContentTemplate>

            <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="upd1">
                <table class="Modello">
                    <tr>
                        <td style="vertical-align:top">
                            <b>Sinistro</b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td>Data Sinistro</td>
                                    <td>dal</td>
                                    <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                    <td>al</td>
                                    <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2">Targa</td>
                                    <td colspan="3"><Gec:GeTextBox ID="txt_Targa" runat="server" TipoCampo="Testuale" /></td>
                                </tr>
                            </table>             
                        </td>
                    </tr>
                </table>
                <br />
            
                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>
 
                <table style="width:100%" runat="server" id="tbl_testa">
                    <tr>
                        <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                        <td align="right">
                            <Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" />
                        </td>
                    </tr>
                </table>
            </Gec:GeSezione>

            <asp:Repeater ID="rp_Pratica" runat="server">
                <HeaderTemplate>
                    <table class="Tabella1">
                    <tr>
                        <th>Numero pratica</th>
                        <th>Data Sinistro</th>
                        <th>Comune</th>
                        <th>Indirizzo</th>
                        <th>Stato Pratica</th>
                    </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/SitoEsterno/MascheraSinistroFAI.aspx?CodFun=SinFAI&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" />
                        </td>
                        <td><%#Container.DataItem("DataSinistro")%></td>
                        <td><%#Container.DataItem("Comune")%></td>
                        <td><%#Container.DataItem("Indirizzo")%></td>
                        <td><%#Container.DataItem("StatoPratica")%></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
       
        </ContentTemplate>
       </asp:UpdatePanel>

    </Gec:GePannello>

</asp:Content>

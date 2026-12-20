<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaCommerciali.aspx.vb"
    Inherits="SAWeb.Commerciali" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Centrale Operativa" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
            <ContentTemplate>
                <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer">
                    <table class="Modello">
                        <tr>
                            <td style="vertical-align:top">
                                <b>Sinistro</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>
                                            Data Sinistro
                                            dal <Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" />
                                            al <Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Provincia*
                                            <Gec:GeDropDownList ID="ddl_Provincia" runat="server" AutoPostBack="true" />
                                            Comune*
                                            <Gec:GeDropDownList ID="ddl_Comune" runat="server" AutoPostBack="true" />
                                            Circoscrizione*
                                            <Gec:GeDropDownList ID="ddl_Circoscrizione" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                           Centro Logistico Operativo
                                           <Gec:GeTextBox ID="txt_CLO" runat="server" TipoCampo="Testuale" />
                                           
                                        </td>
                                    </tr>
                                </table>   
                            </td>
                        </tr>
                    </table>
                    <br />* La lista comprende solo zone in cui si sono verificati sinistri.
                    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" OnClick="RicercaPratica" style="float:right" ImageUrl="~/images/simboli/search.png"/>
                </Gec:GeSezione>

                 <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">
                    <table style="width:100%" runat="server" id="tbl_testa">
                        <tr>
                            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                        </tr>
                    </table>
                    <br />
                    <asp:Repeater ID="rp_Pratica" runat="server">
                        <HeaderTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <th>Numero pratica</th>
                                    <th>Data Sinistro</th>
                                    <th>Corpo Chiamante</th>
                                    <th>Comune</th>
                                    <th>Indirizzo</th>
                                    <th>Stato Pratica</th>
                                    <th>Veicoli</th>
                                    <th>C.L.O.</th>
                                    <th>Orario Invio</th>
                                    <th>Orario Arrivo</th>
                                    <th>Orario Termine</th>
                                </tr>
                            </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("Numero")%></td>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("DataSinistro")%></td>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("Chiamante")%></td>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("Comune")%></td>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("Indirizzo")%></td>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("StatoPratica")%></td>
                                <td rowspan='<%#Container.DataItem("ConteggioCLO")%>'><%#Container.DataItem("Veicoli")%></td>
                                <asp:Repeater ID="rp_CLO" runat="server">
                                    <ItemTemplate>
                                            <td><%#Container.DataItem("CLO")%></td>
                                            <td><%#String.Format("{0:HH:mm:ss}", Container.DataItem("DataChiamata"))%></td>
                                            <td><%#String.Format("{0:HH:mm:ss}", Container.DataItem("DataArrivo"))%></td>
                                            <td><%#String.Format("{0:HH:mm:ss}", Container.DataItem("DataTermineLavori"))%></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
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
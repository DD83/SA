<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PagamentiTrasparenza.aspx.vb" Inherits="SAWeb.PagamentiTrasparenza" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Pagamenti" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
            <ContentTemplate>
                <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
                    <table class="Modello">
<%--                        <tr>
                            <td colspan="2">
                                <b>Tipo Pagamento</b><br />
                                <table class="ModelloInModelloBordo" width="100%">
                                    <tr>
                                        <td><Gec:GeRadioButtonList runat="server" id="rbl_TipoFornitore" CampoDB="IDTipoTariffarioTipoIncidente" RepeatDirection="Horizontal" /></td>
                                   </tr>
                                </table>
                            </td>
                        </tr>--%>
                        <tr>
                            <td style="vertical-align:top">
                               <b>Pagamento</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>Numero pagamento</td>
                                        <td></td>
                                        <td><Gec:GeTextBox ID="txt_numeroPagamento" runat="server" MaxLength="10" Columns="10" /></td>
                                        <td>Stato</td>
                                        <td><Gec:GeDropDownList ID="ddl_StatoPagamento" runat="server" CampoDB="Stato" /></td>
                        
                                    </tr>
                                    <tr>
                                        <td>Data pagamento</td>
                                        <td>dal</td>
                                        <td><Gec:GeTextBox ID="txt_DallaData" runat="server" TipoCampo="DataBreve" /></td>
                                        <td>al</td>
                                        <td><Gec:GeTextBox ID="txt_AllaData" runat="server" TipoCampo="DataBreve" /></td>
                                    </tr>
                                    <tr>
                                        <td>Data riferimento</td>
                                        <td>dal</td>
                                        <td><Gec:GeTextBox ID="txt_RiferimentoDal" runat="server" TipoCampo="DataBreve" /></td>
                                        <td>al</td>
                                        <td><Gec:GeTextBox ID="txt_RiferimentoAl" runat="server" TipoCampo="DataBreve" /></td>
                                    </tr>
                                </table> 
                                <br />
                                <b>Beneficiario</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr style="padding-top:10px">
                                        <td>CLO/Ente/Commerciale</td>
                                        <td><Gec:GeTextBox ID="getxt_Nominativo" runat="server"/></td>
                                    </tr>
                                </table>
                            </td>
                            <td style="vertical-align:top">
                                <b>Sinistro</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>Numero pratica</td>
                                        <td></td>
                                        <td colspan="3"><Gec:GeTextBox ID="txt_NumeroPratica" runat="server" MaxLength="10" Columns="10" /></td>
                                    </tr>
                                    <tr>
                                        <td>Data Sinistro</td>
                                        <td>dal</td>
                                        <td><Gec:GeTextBox ID="txt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                        <td>al</td>
                                        <td><Gec:GeTextBox ID="txt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                                    </tr>
                                </table>             
                                <br />
                                <b>Localizzazione</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>Regione</td>
                                        <td><Gec:GeTextBox ID="getxt_regione" runat="server"/></td>
                                        <td>Provincia</td>
                                        <td><Gec:GeTextBox ID="getxt_provincia" runat="server"/></td>
                                    </tr>
                                    <tr>
                                        <td>Comune</td>
                                        <td><Gec:GeTextBox ID="getxt_comune" runat="server"/></td>
                                        <td>Circ.ne</td>
                                        <td><Gec:GeTextBox ID="getxt_circoscrizione" runat="server"/></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="PagamentiTrasparenza" style="float:right"/>
                    <asp:Button ID="btn_fake" runat="server" OnClick="PagamentiTrasparenza" style="display:none" />
    </Gec:GeSezione>

    <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">

        <table style="width:100%" runat="server" id="tbl_testa">
            <tr>
                <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
            </tr>
        </table>
        
       <asp:Repeater ID="rp_Pagamenti" runat="server">
        <HeaderTemplate>

            <table class="Tabella1">
            <tr>
                <th>Numero Pagamento</th>
                <th>Stato</th>
                <th>Data Pagamento</th>
                <th>Beneficiario</th>
                <th>Competenza dal</th>
                <th>Competenza al</th>
                <th align="right">Importo pagamento</th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                </td>
                <td><%#DataBinder.Eval(Container.DataItem, "Stato")%></td>
                <td><%#DataBinder.Eval(Container.DataItem, "DataPagamento", "{0:d}")%></td>
                <td><%#DataBinder.Eval(Container.DataItem, "Beneficiario")%></td>
                <td><%#DataBinder.Eval(Container.DataItem, "CompetenzaDal", "{0:d}")%></td>
                <td><%#DataBinder.Eval(Container.DataItem, "CompetenzaAl", "{0:d}")%></td>
                <td align="right"><%#DataBinder.Eval(Container.DataItem, "ImportoPagamento", "{0:c}")%></td>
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
</asp:Content>
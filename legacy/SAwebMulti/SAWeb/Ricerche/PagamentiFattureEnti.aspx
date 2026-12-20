<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PagamentiFattureEnti.aspx.vb" Inherits="SAWeb.PagamentiFattureEnti" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Fatture Enti" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
            <ContentTemplate>
                <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
                    <table class="Modello">
                        <tr>
                            <td style="vertical-align:top">
                               <b>Pagamento</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>Data fattura</td>
                                        <td>dal</td>
                                        <td><Gec:GeTextBox ID="txt_DallaData" runat="server" TipoCampo="DataBreve" /></td>
                                        <td>al</td>
                                        <td><Gec:GeTextBox ID="txt_AllaData" runat="server" TipoCampo="DataBreve" /></td>
                                        <td>Stato</td>
                                        <td><Gec:GeDropDownList ID="geaddl_StatoProforma" runat="server" CampoDB="Stato"  SolaLettura="true"/></td>
                                    </tr>
                                </table> 
                                <br />
                                <b>Beneficiario</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr style="padding-top:10px">
                                        <td>Ente</td>
                                        <td><Gec:GeTextBox ID="getxt_Nominativo" runat="server"/></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                  

                    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" Visible="true" OnClick="RicercaPagamenti" style="float:right"/>
                    <asp:Button ID="btn_fake" runat="server" OnClick="RicercaPagamenti" style="display:none" />

                  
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
                <th>Numero Pratica</th>
                <th>Data Sinistro</th>
                <th>Ente</th>
                <th>Oggetto</th>
                <th>Importo</th>
            </tr>
        </HeaderTemplate>
            <ItemTemplate>
            <tr>
                <td>
                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("NumeroPratica")%>' Font-Bold="true" Target="_blank" />
                </td>
                <td><%#DataBinder.Eval(Container.DataItem, "DataSinistro", "{0:d}")%></td>
                <td><%#DataBinder.Eval(Container.DataItem, "Nominativo")%></td>
                <td><%#DataBinder.Eval(Container.DataItem, "Descrizione")%></td>
                <td align="right"><%#DataBinder.Eval(Container.DataItem, "ImportoMaturato", "{0:c}")%></td>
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
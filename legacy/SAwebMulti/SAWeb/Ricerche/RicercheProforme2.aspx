<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercheProforme2.aspx.vb" Inherits="SAWeb.RicercheProforme2" MasterPageFile="~/MasterPage.Master"  %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Proforme" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
               <ContentTemplate>
                    <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><Gec:GeCheckBox ID="Chk_RespCivile" runat="server" Text="Responsabilità Civile" /></td>
                            </tr>
                            <tr>
                                <td><Gec:GeCheckBox ID="Chk_NoRespCivile" runat="server" Text="Senza Responsabilità Civile" /></td>
                            </tr>
                        </table>
                        <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" Visible="true" OnClick="RicercaProforme" style="float:right"/>
                        <asp:Button ID="btn_fake" runat="server" OnClick="RicercaProforme" style="display:none" />
                </Gec:GeSezione>

                <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">
                    
                    <table style="width:100%" runat="server" id="tbl_testa">
                        <tr>
                            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                        </tr>
                    </table>
                    <br />

                    <Gec:GeGridView runat="server" ID="gv_Proforme" AllowPaging="true" PageSize="200" AutoGenerateColumns="false" Caption="Proforme scadute">
                        <Columns>
                            <asp:TemplateField HeaderText="Numero Pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink3" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" Text='<%#Eval("NumeroPratica")%>' ToolTip="Vai alla Pratica" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data Sinistro" DataField="DataSinistro" DataFormatString="{0:d}" />
                            <asp:TemplateField HeaderText="Numero Proforma">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" Text='<%#eval("NumeroProforma") %>' ToolTip="Vai alla proforma" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data Proforma" DataField="DataProforma" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Stato" DataField="StatoProforma" />
                            <asp:BoundField HeaderText="Totale Proforma" DataField="TotaleProforma" DataFormatString="{0:c}"  ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField HeaderText="Totale Liquidato" DataField="TotaleLiquidato" DataFormatString="{0:c}"  ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField HeaderText="Totale Non Liquidato" DataField="TotaleNonLiquidato" DataFormatString="{0:c}"  ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </Gec:GeGridView>
                
                </Gec:GeSezione>

            </ContentTemplate>
        
        </asp:UpdatePanel>
    </Gec:GePannello>

</asp:content>

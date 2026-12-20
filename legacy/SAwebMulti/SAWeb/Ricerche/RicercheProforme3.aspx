<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercheProforme3.aspx.vb" Inherits="SAWeb.RicercheProforme3" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
 <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Proforme" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
               <ContentTemplate>
                    <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Numero proforma</td>
                                <td><Gec:GeTextBox ID="txt_NumeroProforma" runat="server" CampoDB="Numero" MaxLength="10" Columns="10" /></td>
                                <td>Numero pratica</td>
                                <td><Gec:GeTextBox ID="txt_NumeroPratica" runat="server" CampoDB="NumeroPratica" MaxLength="10" Columns="10" TipoCampo="Intero" /></td>
                                <td>Targa</td>
                                <td><Gec:GeTextBox ID="txt_Targa" runat="server" CampoDB="Targa" MaxLength="10" Columns="10" /></td>
                            </tr>
                        </table>
                        <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" Visible="true" OnClick="RicercaProforme" style="float:right"/>
                        <asp:Button ID="btn_fake" runat="server" OnClick="RicercaProforme" style="display:none" />
                </Gec:GeSezione>

                <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">
                    
                    <table style="width:100%" runat="server" id="tbl_testa">
                        <tr>
                            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                        </tr>
                    </table>
                    <br />
                    <Gec:GeGridView runat="server" ID="gv_Proforme" AllowPaging="true" PageSize="200" AutoGenerateColumns="false" Caption="Proforme scadute">
                        <Columns>
                            <asp:TemplateField HeaderText="Numero Pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink3" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica")%>' ImageUrl="~/images/simboli/link.png" Text='<%#Eval("NumeroPratica")%>' ToolTip="Vai alla Pratica" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data Sinistro" DataField="DataSinistro" DataFormatString="{0:d}" />
                            
                            <asp:TemplateField HeaderText="Numero Proforma">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IDDatiDocumento")%>' ImageUrl="~/images/simboli/link.png" Text='<%#Eval("Numero")%>' ToolTip="Vai alla proforma" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data Proforma" DataField="DataDocumento" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Stato" DataField="StatoProforma" />
                            <asp:BoundField HeaderText="Comune" DataField="Comune" />
                            <asp:BoundField HeaderText="Totale Proforma" DataField="ImportoTotale" DataFormatString="{0:c}"  ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField HeaderText="Totale Liquidato" DataField="TotaleLiquidato" DataFormatString="{0:c}"  ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField HeaderText="Totale Non Liquidato" DataField="TotaleNonLiquidato" DataFormatString="{0:c}"  ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </Gec:GeGridView>
                
                </Gec:GeSezione>

            </ContentTemplate>
        
        </asp:UpdatePanel>
    </Gec:GePannello>
</asp:Content>

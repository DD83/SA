<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaAssicurazioni.aspx.vb" Inherits="SAWeb.RicercaAssicurazioni" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="<%$ Resources:Common,ltl_RicercaProforme%>" StileCentrale="true">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="<%$ Resources:Common,ltl_Ricerca%>" UpdatePanelID="UpdatePanel1">
                <table class="Modello">
                    <tr>
                        <td valign="top">
                            <b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Proforma%>" /></b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Numero%>" /></td>
                                    <td>
                                        <Gec:GeTextBox ID="getxt_numeroproforma" runat="server" Columns="11" />
                                    </td>
                                    <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_DallaData%>" /></td>
                                    <td><Gec:GeTextBox ID="txt_DallaData" runat="server" TipoCampo="DataBreve"/></td>
                                    <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_AllaData%>" /></td>
                                    <td><Gec:GeTextBox ID="txt_AllaData" runat="server" TipoCampo="DataBreve" /></td>
                                </tr>

                            </table>               
                        </td>
                        <td valign="top">
                            <b><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>" /></b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></td>
                                    <td><Gec:GeTextBox ID="GeTextBox_targa" runat="server" Columns="10"/></td>
                                    <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_NumeroSinistro%>" /></td>
                                    <td><Gec:GeTextBox ID="txt_NumeroSinistro" runat="server" Columns="10"/></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" valign="top">
                            <b><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Localizzazione%>" /></b><br />
                            <table class="ModelloInModelloBordo">
                                <tr>
                                    <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td> 
                                    <td><Gec:GeDropDownList ID="ddl_Regione" runat="server" AutoPostBack="true" /></td>
                                    <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
                                    <td><Gec:GeDropDownList ID="ddl_Provincia" runat="server" AutoPostBack="true" /></td>
                                    <td><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
                                    <td><Gec:GeDropDownList ID="ddl_Comune" runat="server" /></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="<%$ Resources:Common,ltl_Ricerca%>" Visible="true" OnClick="RicercaProforme" ImageUrl="~/images/simboli/search.png" style="float:right"/>
            </Gec:GeSezione>

            <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="<%$ Resources:Common,ltl_Risultati%>">
                               
               <table style="width:100%" runat="server" id="tbl_testa">
                    <tr>
                        <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                        <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="<%$ Resources:Common,ltl_EsportaExcel%>" ImageUrl="~/images/simboli/excel.png" /></td>
                    </tr>
                </table>
         
           <asp:Repeater ID="rp_Proforma" runat="server">
        <HeaderTemplate>
            <table class="Tabella1">
            <tr>
                <th><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_NumeroProforma%>" /></th>
                <th><asp:Literal ID="Literal13" runat="server" Text="<%$ Resources:Common,ltl_DataProforma%>" /></th>
                <th><asp:Literal ID="Literal14" runat="server" Text="<%$ Resources:Common,ltl_DataSinistro%>" /></th>
<%--                <th>Stato</th>--%>
                <th><asp:Literal ID="Literal15" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>" /></th>
<%--                <th>Dettaglio Liquidazioni</th>--%>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="white-space:nowrap">
                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/SitoEsterno/ProformaAssicurazioni.aspx?CodFun=SitEstProf&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" Text='<%#eval("NumeroProforma") %>' ToolTip="Vai alla proforma" Font-Bold="true" Target="_blank" />
                </td>
               <td><%#Eval("DataProforma", "{0:d}")%></td>
               <td><%#Eval("DataSinistro", "{0:d}")%></td>
     <%--          <td><%#Eval("StatoProforma")%></td>--%>
                     <td>
                        <asp:Repeater ID="rp_Veicoli" runat="server"  DataSource='<%#Container.DataItem.Row.GetChildRows("PraticheVeicoli")%>' >
                            <headertemplate>
                                <table cellpadding="0" cellspacing="0" style="margin:0;padding:0">
                            </headertemplate>
                            <ItemTemplate>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal16" runat="server" Text="<%$ Resources:Common,ltl_Marca%>" /></b></td>
                                        <td>&nbsp;<%# Container.DataItem("Marca")%></td>
                                        <td><b><asp:Literal ID="Literal17" runat="server" Text="<%$ Resources:Common,ltl_Modello%>" /></b></td>
                                        <td>&nbsp;<%# Container.DataItem("Modello")%></td>
                                    </tr>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal18" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></b></td>
                                        <td>&nbsp;<%# Container.DataItem("Targa")%></td>
                                        <td><b><asp:Literal ID="Literal19" runat="server" Text="<%$ Resources:Common,ltl_Telaio%>" /></b></td>
                                        <td>&nbsp;<%# Container.DataItem("Telaio")%></td>
                                    </tr>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal20" runat="server" Text="<%$ Resources:Common,ltl_SiglaAssicurazione%>" /></b></td>
                                        <td colspan="3">&nbsp;<%# Container.DataItem("Assicurazione")%></td>
                                    </tr>
                                    <tr>
                                        <td><b><asp:Literal ID="Literal69" runat="server" Text="<%$ Resources:Common,ltl_NSinistro%>" /></b></td>
                                        <td colspan="3">&nbsp;<%# Container.DataItem("NumeroSinistro")%></td>
                                    </tr>
                            </ItemTemplate>
                            <SeparatorTemplate>
                                    <tr>
                                        <td colspan="4">&nbsp;</td>
                                    </tr>
                            </SeparatorTemplate>

                            <footertemplate>
                                </table>
                            </footertemplate>
                         </asp:Repeater>
                    </td>
<%--               <td>
               <asp:Repeater ID="rp_Liqui" runat="server"   DataSource='<%#Container.DataItem.Row.GetChildRows("PraticheLiquidazioni")%>' >
                    <ItemTemplate>
                        <%# Container.DataItem("Assicurazione")%>:&nbsp;<%# String.Format("{0:c}", Container.DataItem("ImportoLiquidato"))%>
                    </ItemTemplate>
                    <SeparatorTemplate>
                        <hr />
                    </SeparatorTemplate>
               </asp:Repeater>
               </td>--%>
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

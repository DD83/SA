<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="IterLiquidativo.aspx.vb" Inherits="SAWeb.IterLiquidativo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Iter Liquidativo" StileCentrale="true">
       <Gec:GeSezione runat="server" ID="Sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="up_ricerca" DefaultButton="cmd_Ricerca" >
          <asp:UpdatePanel ID="up_ricerca" runat="server" >
            <ContentTemplate>
            <table>
            <tr>
            <td>Numero pratica</td>
            <td><Gec:GeTextBox runat="server" ID="txt_NumeroPratica" Columns="10" TipoCampo="Intero" /> </td>
            <td>Numero proforma</td>
            <td><Gec:GeTextBox runat="server" ID="txt_NumeroProforma" Columns="10" /></td>
            <td>Data proforma dal</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataProformaDal" TipoCampo="DataBreve" /></td>
            <td>al</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataProformaAl" TipoCampo="DataBreve" /></td>
            </tr>
            <tr>
            <td>Numero targa</td>
            <td><Gec:GeTextBox runat="server" ID="txt_targa" Columns="10" /> </td>
            <td>Assicurazione</td>
            <td colspan="5"><Gec:GeDropDownList ID="DDL_Assicurazione" runat="server" CampoDB="IDAssicurazione"  /></td>
            </tr>
            <tr>
            <td>IDIterLiquidativo</td>
            <td><Gec:GeTextBox runat="server" ID="txt_IDIterLiquidativo" Columns="10" TipoCampo="Intero" /> </td>
            <td>Consap</td>
            <td colspan="5"><Gec:GeSiNoForse runat ="server" ID="chk_Consap" /></td>
            </tr>
            <tr>
            <td>Tipo incidente</td>
            <td colspan="7"><Gec:GeRadioButtonList runat="server" id="rbl_TipoIncidente" CampoDB="IDTipoTariffarioTipoIncidente" RepeatDirection="Horizontal" /></td>
            </tr>
            <tr>
            <td colspan="8" style="text-align:right"><Gec:GeLinkButton id="cmd_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png"  /></td></tr>
            </table>

            </ContentTemplate>
            </asp:UpdatePanel>
            </Gec:GeSezione>
       <Gec:GeSezione runat="server" ID="Sez_Lista" Descrizione="Lista delle attività" UpdatePanelID="Up_Pnl">
          <asp:UpdatePanel ID="Up_Pnl" runat="server" >
            <ContentTemplate>
                
       
                <AjaxTool:Accordion
                ID="Accordion_Liste"
                runat="Server"
                TransitionDuration="100"   
                FramesPerSecond="200"  
                FadeTransitions="false"   
                RequireOpenedPane="false"   
               >
                    <HeaderTemplate>
                    <div style="border-width: 1px; border-style: solid none solid none; border-color: #C0C0C0; background-color:#DFDFFF;">
                        <Gec:GeLinkButton ID="link_Titolo" runat="server"  ImageUrl='<%#Eval("ImageUrl")%>' Text='<%#Eval("Descrizione")%>' ToolTip='<%#Eval("Descrizione")%>' CommandArgument='<%#Eval("Codice")%>' />
                    </div>

                    </HeaderTemplate>
                    <ContentTemplate>
                    <br />
                        <asp:HiddenField runat="server" id="HF_Codice" value='<%#Eval("Codice")%>' />
                       <Gec:GeGridView ID="Gv_MesseInMora" DataKeyNames="IdDatiDocPratica" runat="server" AutoGenerateColumns="False"  CellPadding="3" PageSize="20" AllowPaging="true" OnRowCommand="Gv_RowCommand"  Visible="false" OnPageIndexChanging="GV_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField headertext="">
                                        <ItemTemplate>
                                            <Gec:GeLinkButton ID="cmd_GeneraMessaInMora" Text="Genera messa in mora" runat="server"  CommandArgument='<%# Container.DataItem("IdDatiDocPratica") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField headertext="Numero pratica">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_pratica" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("NumeroPratica")%>' Font-Bold="true" Target="_blank" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataSinistro" HeaderText="Data Sinistro"  />
                                    <asp:TemplateField headertext="Numero proforma">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_proforma" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla proforma" Text='<%#Container.DataItem("NumeroProforma")%>' Font-Bold="true" Target="_blank" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataProforma" HeaderText="Data proforma" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="IndirizzoIncidente" HeaderText="Indirizzo Incidente" />
                                </Columns>
                        </Gec:GeGridView>

                       <Gec:GeGridView ID="Gv_Iter" DataKeyNames="IdDatiDocPratica" runat="server" AutoGenerateColumns="False"  CellPadding="3" PageSize="20" AllowPaging="true"  Visible="false" OnPageIndexChanging="GV_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField headertext="Iter liquidativo">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_Iter" runat="server" NavigateUrl='<%# "~/default.aspx?CodFun=GestIterLiq&Id=" & Container.DataItem("IDIterLiquidativo") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Gestisci l'iter liquidativo" Text='<%#Container.DataItem("IDIterLiquidativo")%>' Font-Bold="true" Target="_blank" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField headertext="Numero pratica">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_pratica" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("NumeroPratica")%>' Font-Bold="true" Target="_blank" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataSinistro" HeaderText="Data Sinistro"  />
                                    <asp:TemplateField headertext="Numero proforma">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_proforma" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla proforma" Text='<%#Container.DataItem("NumeroProforma")%>' Font-Bold="true" Target="_blank" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataProforma" HeaderText="Data proforma" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="IndirizzoIncidente" HeaderText="Indirizzo Incidente" />
                                    <asp:BoundField DataField="Attività" HeaderText="Prossima scadenza"  />
                                    <asp:BoundField DataField="DataScadenza" HeaderText="Data scadenza"  />
                                </Columns>
                        </Gec:GeGridView>

                    </ContentTemplate>
                   
                </AjaxTool:Accordion>
                <br />
                * Per ogni lista saranno mostrati solo i primi 200 record
            </ContentTemplate>
          </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

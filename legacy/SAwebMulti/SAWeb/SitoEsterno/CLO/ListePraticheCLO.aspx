<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ListePraticheCLO.aspx.vb" Inherits="SAWeb.ListePraticheCLO" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="UC1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Centro logistico operativo" StileCentrale="true">
   <%-- <table><tr><td width="700px">--%>
       <Gec:GeSezione runat="server" ID="Sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="up_ricerca" DefaultButton="cmd_Ricerca" >
          <asp:UpdatePanel ID="up_ricerca" runat="server" >
            <ContentTemplate>
            <table>
            <tr>
            <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common, ltl_DallaData%>" /></td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataSinistroDal" TipoCampo="DataBreve" CampoDB="DataSinistroDal" /></td>
            <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common, ltl_AllaData%>" /></td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataSinistroAl" TipoCampo="DataBreve" CampoDB="DataSinistroAl" /></td>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
            </tr>
            <tr>
                        <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common, ltl_Regione%>" /></td>
                        <td colspan="7">
                           <Gec:GeTextBox ID="txt_Regione" 
                            CampoDB="Regione" 
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                        <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common, ltl_Provincia%>" /></td>
                        <td colspan="7">
                           <Gec:GeTextBox ID="txt_Provincia" 
                            CampoDB="Provincia" 
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                        <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common, ltl_Comune%>" /></td>
                        <td colspan="7">
                           <Gec:GeTextBox ID="txt_Comune" 
                            CampoDB="Comune" 
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                <td colspan="8" style="text-align:right">
                    <Gec:GeLinkButton id="cmd_Ricerca" runat="server" Text="<%$ Resources:Common, ltl_Ricerca%>" ImageUrl="~/images/simboli/search.png"  />
                </td>
            </tr>
            </table>

            </ContentTemplate>
            </asp:UpdatePanel>
            </Gec:GeSezione>
       <Gec:GeSezione runat="server" ID="Sez_Lista" Descrizione="<%$ Resources:Common, ltl_ListaPraticheRegolizzare%>" UpdatePanelID="Up_Pnl" >
           <br />
          <asp:UpdatePanel ID="Up_Pnl" runat="server" >
            <ContentTemplate>
                
       
                <AjaxTool:Accordion 
                ID="Accordion_Liste"
                runat="Server"
                   HeaderCssClass="AccordionHeader"
                HeaderSelectedCssClass="AccordionHeaderSelected"
                ContentCssClass="AccordionContent"
                AutoSize="None"
                FadeTransitions="false"
                TransitionDuration="70"
                FramesPerSecond="25"
                RequireOpenedPane="false"
                SuppressHeaderPostbacks="false">
                    <HeaderTemplate>
                        
                        <Gec:GeLinkButton ID="link_Titolo" runat="server" ImageUrl='<%#Eval("ImageUrl")%>' Text='<%#Eval("Descrizione")%>' ToolTip='<%#Eval("Descrizione")%>' CommandArgument='<%#Eval("IDTipoTariffario")%>' Font-Size="12px" Font-Bold="true" Font-Italic="true" />
                    
                    </HeaderTemplate>
                    <ContentTemplate>
                         <asp:HiddenField runat="server" id="HF_IdTipo" value='<%#Eval("IDTipoTariffario")%>' />
                    <br />
                        <Gec:GeGridView ID="Gv_Pratiche" DataKeyNames="IDDatiDocPratica" runat="server" AutoGenerateColumns="False"  CellPadding="3" PageSize="20" AllowPaging="true"  Visible="false" OnPageIndexChanging="GV_PageIndexChanging" OnRowDataBound="GV_RowDataBound"  >
                                <Columns>
                                    <asp:TemplateField headertext="Numero pratica">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_iter" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=GePraCLO&ID=" & Container.DataItem("IDDatiDocPratica")%>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_self" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataSinistro" HeaderText="<%$ Resources:Common, ltl_DataSinistro%>" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="Provincia" HeaderText="<%$ Resources:Common, ltl_Provincia%>" />
                                    <asp:BoundField DataField="Comune" HeaderText="<%$ Resources:Common, ltl_Comune%>" />
                                    <asp:TemplateField headertext="<%$ Resources:Common, ltl_Mappa%>">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Image ID="FotoMancante" runat="server" alt="<%$ Resources:Common, ltl_FotoNonPresenti%>"  ImageUrl="~/images/simboli/camera16x16.png" ToolTip="Foto non presenti" visible='<%# Container.DataItem("DataAcquisizioneFoto") Is DBNull.Value%>'  />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Image ID="ModuloMancante" runat="server" alt="<%$ Resources:Common, ltl_ModuloNonPresente%>"  ImageUrl="~/images/simboli/lista16x16.png" ToolTip="Modulo non presente" visible='<%# Container.DataItem("DataAcquisizioneVerbale") Is DBNull.Value%>'  />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                        </Gec:GeGridView>

                          </ContentTemplate>
                  
                </AjaxTool:Accordion>
                <br />
                * <asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common, ltl_PerOgniListaMostrati%>" />

                <table><tr><td valign="top">
<Gec:GeLinkButton id="cmd_exportSuExcel" runat="server" Text="<%$ Resources:Common, ltl_EsportaExcel%>" ImageUrl="~/images/simboli/excel.png" OnClick="cmd_exportSuExcel_Click" />
                               </td><td>
                <UC1:GeRisorsaManager runat="server" ID="grm_file" SolaLettura="true" Apribile="true" MostraLinkTestuale="true" />
                                   </td></tr></table> 
            </ContentTemplate>
          </asp:UpdatePanel>
        </Gec:GeSezione>
       <%-- </td><td style="margin-left:50px;vertical-align:top">
             <Gec:GeSezione runat="server" ID="Sez_Compensi" Descrizione="Ultimi Compensi" >
                 <Gec:GeGridView ID="Gv_Compensi"  runat="server" AutoGenerateColumns="False"  CellPadding="3"  >
                                <Columns>
                                    <asp:TemplateField HeaderText="Allegato" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                           
                                                    <asp:HyperLink id="hl_IdRisorsaImmagine" runat="server" CssClass="previewPopup" Target="_blank" Text="&nbsp;Allegato" visible='<%#If(Eval("IDRisorsaImmagine") Is DBNull.Value, "False", "True")%>'
                                                    ImageUrl='<%# IIf(Eval("Letto") = True, "~/images/simboli/visto.gif", "~/images/simboli/nuovo.gif") %>'   
                                                        NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}&Vis=0&L=400&A=400", If(Eval("IDRisorsaImmagine") Is DBNull.Value, "0", SAApplication.Utility.Crypt.EncryptQueryString(Eval("IDRisorsaImmagine"))))%>'
                                                        onClick='<%# "javascript:AggiornaStar(" & Eval("IDDatiDocumento") & ",this.id);"%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    
                                    <asp:BoundField DataField="CompetenzaDal" HeaderText="Competenza Dal" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="CompetenzaAl" HeaderText="Competenza Al" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="ImportoPagamento" HeaderText="Importo" DataFormatString="{0:c}"  />
                                      <asp:TemplateField HeaderText="Allegato" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                           
                                                    <asp:HyperLink id="HyperLink1" runat="server" CssClass="previewPopup" Target="_blank" Text="Allega Fattura" 
                                                        NavigateUrl='<%#String.Format("~/default.aspx?CodFun={0}&ID={1}", "GeCompClo", Eval("IDDatiDocumento"))%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                </Columns>
                        </Gec:GeGridView>
             </Gec:GeSezione>
        </td></tr></table>--%>
    </Gec:GePannello>

<asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />

</asp:Content>

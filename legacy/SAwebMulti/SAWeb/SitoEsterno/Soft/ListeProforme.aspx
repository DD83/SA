<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ListeProforme.aspx.vb" Inherits="SAWeb.ListeProforme" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="UC1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Iter Liquidativo" StileCentrale="true">
       <Gec:GeSezione runat="server" ID="Sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="up_ricerca" DefaultButton="cmd_Ricerca" >
          <asp:UpdatePanel ID="up_ricerca" runat="server" >
            <ContentTemplate>
            <table>
            <tr>
            <td>Numero proforma</td>
            <td><Gec:GeTextBox runat="server" ID="txt_NumeroProforma" Columns="10" CampoDB="NumeroProforma" /></td>
            <td>Data proforma dal</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataProformaDal" TipoCampo="DataBreve" CampoDB="DataProformaDal" /></td>
            <td>al</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataProformaAl" TipoCampo="DataBreve" CampoDB="DataProformaAl" /></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
            <td>Numero targa</td>
            <td><Gec:GeTextBox runat="server" ID="txt_targa" Columns="10" CampoDB="Targa" /> </td>
            <td>Data sinistro dal</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataSinistroDal" TipoCampo="DataBreve" CampoDB="DataSinistroDal" /></td>
            <td>al</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataSinistroAl" TipoCampo="DataBreve" CampoDB="DataSinistroAl" /></td>
            <td>Numero sinistro</td>
            <td><Gec:GeTextBox runat="server" ID="txt_Sinistro" Columns="25" CampoDB="NumeroSinistro" /></td>
            </tr>
            <tr>
                        <td>Regione</td>
                        <td colspan="7">
                           <Gec:GeAutoCompleter ID="AUT_Regione" 
                            ServiceMethod="GetRegione" 
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDRegione" 
                            ContextKey="-1"
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                        <td>Comune</td>
                        <td colspan="7">
                           <Gec:GeAutoCompleter ID="AUT_Comune" 
                            ServiceMethod="GetComuni" 
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDComune" 
                            ContextKey="-1"
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                        <td>Codice Ania</td>
                        <td colspan="2">
                           <Gec:GeDropDownList runat="server" ID="ddl_CodiciAnia" CampoDB="CodiceAnia" />
                        </td>
                        <td>Compagnia</td>
                        <td colspan="4">
                           <Gec:GeDropDownList runat="server" ID="ddl_assicurazione" CampoDB="IDAssicurazione" />
                        </td>
            </tr>
            <tr>

                           
                           
            </tr>
            <tr>
                        <td>Sinistri aperti:</td>
                        <td colspan="2">
                           <Gec:GeSiNoForse runat="server" id="chk_sinistriAperti" CampoDB="SinistriAperti" />
                            </td>
               <td>Pendenze istruttorie:</td>
                        <td colspan="4">
                           <Gec:GeDropDownList runat="server" ID="ddl_DettagliCausali"  CampoDB="IDCausaleSoft" />
                        </td>



            </tr>
            <tr>
                  <td>Sinistri già lavorati:</td>
                        <td colspan="2">
                           <Gec:GeSiNoForse runat="server" id="chk_sinistriLavorati" CampoDB="SinistriLavorati" />
                        </td>              
                        <td colspan="5">
                           <Gec:GeCheckBox runat="server" id="Chk_SoloPari" Text="Mostra solo i sinistri pari" CampoDB="SinistriPari" />
                           <Gec:GeCheckBox runat="server" id="Chk_SoloDispari" Text="Mostra solo i sinistri dispari" CampoDB="SinistriDispari" />
                           <Gec:GeCheckBox runat="server" id="Chk_SoloChiusi" Text="Mostra solo i sinistri Chiusi" CampoDB="SinistriChiusi" />
                        </td>
                           
            </tr>

                                
            <tr>
                <td colspan="8" style="text-align:right">
                    <Gec:GeLinkButton id="cmd_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png"  />
                </td>
            </tr>
            </table>

            </ContentTemplate>
            </asp:UpdatePanel>
            </Gec:GeSezione>
       <Gec:GeSezione runat="server" ID="Sez_Lista" Descrizione="Lista delle proforme da regolarizzare" UpdatePanelID="Up_Pnl" >
           <br />
          <asp:UpdatePanel ID="Up_Pnl" runat="server" >
            <ContentTemplate>
                
       
                <AjaxTool:Accordion 
                ID="Accordion_Liste"
                runat="Server"
                TransitionDuration="250"   
                FramesPerSecond="40"  
                FadeTransitions="true"   
                RequireOpenedPane="false" 
                AutoSize="None"  >
                    <HeaderTemplate>
                        <div style="border-width: 1px; 
                        border-style:solid;
                        border-color:#C0C0C0; 
                        background-color:#DFDFFF;
                        -webkit-border-radius:10px;
                                border-radius:10px;
                                padding:5px; margin:5px;" id='<%#Eval("IDTipoTariffario")%>'>
                        <Gec:GeLinkButton ID="link_Titolo" runat="server" ImageUrl='<%#Eval("ImageUrl")%>' Text='<%#Eval("Descrizione")%>' ToolTip='<%#Eval("Descrizione")%>' CommandArgument='<%#Eval("IDTipoTariffario")%>' Font-Size="12px" Font-Bold="true" Font-Italic="true" />
                    </div>
                    </HeaderTemplate>
                    <ContentTemplate>

                    <br />
                        <Gec:GeGridView ID="Gv_Proforme" DataKeyNames="IDDatiDocPratica,IDVeicolo" runat="server" AutoGenerateColumns="False"  CellPadding="3" PageSize="20" AllowPaging="true"  Visible="false" OnPageIndexChanging="GV_PageIndexChanging" OnRowDataBound="GV_RowDataBound" OnRowCommand="Gv_RowCommand" >
                                <Columns>
                                    <asp:TemplateField headertext="Numero proforma">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_iter" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=GestSoft&ID=" & Container.DataItem("IDIterLiquidativo") & "&IdVeicolo=" & Container.DataItem("IDVeicolo")%>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_self" Visible='<%# Not Container.DataItem("BloccoAperturaPratica")%>' />
                                            <Gec:GeLabel ID="lbl_Numero" runat="server" Text='<%#Container.DataItem("Numero")%>' Visible='<%#Container.DataItem("BloccoAperturaPratica")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataDocumento" HeaderText="Data proforma" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="DataSinistro" HeaderText="Data sinistro" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="Comune" HeaderText="Comune" />
                                    <asp:BoundField DataField="targa" HeaderText="Targa veicolo" />
                                    <asp:BoundField DataField="UltimaComunicazione" HeaderText="Ultima comunicazione" />
                                    <asp:TemplateField headertext="Numero sinistro">
                                        <ItemTemplate>
                                            <%--<Gec:GeTextBox ID="txt_Sinistro" runat="server" Text='<%#Container.DataItem("NumeroSinistro")%>' AutoPostBack="true" OnTextChanged="txt_Sinistro_TextChanged" />--%>
                                            <Gec:GeTextBox ID="txt_Sinistro" runat="server" Text='<%#Container.DataItem("NumeroSinistro")%>' columns="25" Visible='<%# Not Container.DataItem("PraticaChiusa")%>' />
                                            <Gec:Gelabel ID="lbl_Sinistro" runat="server" Text='<%#Container.DataItem("NumeroSinistro")%>' columns="25" Visible='<%#Container.DataItem("PraticaChiusa")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField headertext="Mappa">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
<%--                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeLinkButton id="cmd_Salva" runat="server" ButtonType="Image" ImageUrl="~/images/simboli/Save16x16.png" CommandName="Salva"  Visible='<%# Not Container.DataItem("PraticaChiusa")%>' CommandArgument=""  />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:ButtonField ButtonType="Image" ImageUrl="~/images/simboli/Save16x16.png" CommandName="Salva" />
                                </Columns>
                        </Gec:GeGridView>

                          </ContentTemplate>
                  
                </AjaxTool:Accordion>
                <br />
                * Per ogni lista saranno mostrati solo i primi 200 record

                <table><tr><td valign="top">
<Gec:GeLinkButton id="cmd_exportSuExcel" runat="server" Text="Esporta la lista su Excel" ImageUrl="~/images/simboli/excel.png" OnClick="cmd_exportSuExcel_Click" />
                               </td><td>
                <UC1:GeRisorsaManager runat="server" ID="grm_file" SolaLettura="true" Apribile="true" MostraLinkTestuale="true" />
                                   </td></tr></table> 
            </ContentTemplate>
          </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ListeRichiesteVerbaleInterna.aspx.vb" Inherits="SAWeb.ListeRichiesteVerbaleInterna" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="UC1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Sistema Acquisizione Verbali" StileCentrale="true">
       <Gec:GeSezione runat="server" ID="Sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="up_ricerca" DefaultButton="cmd_Ricerca" >
          <asp:UpdatePanel ID="up_ricerca" runat="server" >
            <ContentTemplate>
            <table>
            <tr>
            <td>Data sinistro dal</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataSinistroDal" TipoCampo="DataBreve" CampoDB="DataSinistroDal" /></td>
            <td>al</td>
            <td><Gec:GeTextBox runat="server" ID="txt_DataSinistroAl" TipoCampo="DataBreve" CampoDB="DataSinistroAl" /></td>
            <td>Numero pratica</td>
            <td><Gec:GeTextBox runat="server" ID="txt_NumeroPratica" TipoCampo="intero" CampoDB="NumeroPratica" /></td>
            <td></td>
            <td></td>
            </tr>
            <tr>
                        <td>Regione</td>
                        <td colspan="7">
                           <Gec:GeAutoCompleter ID="AUT_Regione" 
                            ServiceMethod="GetRegione" 
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDRegione" 
                            ContextKey="-1"
                            columns="70"
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                        <td>Provincia</td>
                        <td colspan="7">
                           <Gec:GeAutoCompleter ID="AUT_Provincia" 
                            ServiceMethod="GetProvince" 
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDProvincia" 
                            ContextKey="-1"
                            columns="70"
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
                            columns="70"
                            runat="server"/>
                        </td>
            </tr>
            <tr>
                        <td>Verbalizzante</td>
                        <td colspan="7">
                        <Gec:GeAutoCompleter ID="AUT_Fornitore" 
                                            ServiceMethod="GetFornitoriCompetenza" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDFornitore" 
                                            ContextKey=",PC|PS|PP|PM|VVFF|CFS|GF|CC"
                                            columns="70"
                                            runat="server" />
                        </td>
            </tr>
            <tr>
                        <td>Commerciale</td>
                        <td colspan="7">
                        <Gec:GeAutoCompleter ID="AUT_Commerciale" 
                                            ServiceMethod="GetFornitoriIntervenuti" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDCommerciale" 
                                            ContextKey=",Com|Ref"
                                            columns="70"
                                            runat="server" />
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
                AutoSize="None" >
                    <HeaderTemplate>
                        <div style="border-width: 1px; 
                        border-style:solid;
                        border-color:#C0C0C0; 
                        background-color:#DFDFFF;
                        -webkit-border-radius:10px;
                                border-radius:10px;
                                padding:5px; margin:5px;">
                        <Gec:GeLinkButton ID="link_Titolo" runat="server" ImageUrl='<%#Eval("ImageUrl")%>' Text='<%#Eval("Descrizione")%>' ToolTip='<%#Eval("Descrizione")%>' CommandArgument='<%#Eval("IDCausaleRichiestaVerbale")%>' Font-Size="12px" Font-Bold="true" Font-Italic="true" />
                    </div>
                    </HeaderTemplate>
                    <ContentTemplate>

                    <br />
                        <Gec:GeGridView ID="Gv_Pratiche" DataKeyNames="IDDatiDocPratica" runat="server" AutoGenerateColumns="False"  CellPadding="3" PageSize="20" AllowPaging="true"  Visible="false" OnPageIndexChanging="GV_PageIndexChanging" OnRowDataBound="GV_RowDataBound" OnRowCommand="Gv_RowCommand" >
                                <Columns>
                                    <asp:TemplateField headertext="">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_iter" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=GestRicVerbInt&ID=" & Container.DataItem("IDDatiDocPratica")%>' ImageUrl="~/images/simboli/link.png" ToolTip="Gestisci richiesta" Text='Vai alla richiesta' Font-Bold="true" Target="_self" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField headertext="Numero pratica">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink ID="lnk_pratica" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DataSinistro" HeaderText="Data sinistro" DataFormatString="{0:d}"  />
                                    <asp:BoundField DataField="Provincia" HeaderText="Provincia" />
                                    <asp:BoundField DataField="Comune" HeaderText="Comune" />
                                    <asp:CheckBoxField DataField="DelegaIncasso" HeaderText="Delega Incasso" />
                                    <asp:BoundField DataField="ScadenzaConvenzione" HeaderText="Scadenza Convenzione" DataFormatString="{0:d}" />

<asp:TemplateField>
<ItemTemplate>
                                                <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" />
            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                        TargetControlID="img_contatti"
                        PopupControlID="pnl_Popup"
                        PopupPosition="Right"
                        DynamicContextKey='<%# Eval("IDFornitore")%>'
                        DynamicServiceMethod="getContattiFornitori" 
                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                        DynamicControlID="pnl_Popup"
                        OffsetX="0"
                        OffsetY="0"
                        PopDelay="50">
            </AjaxTool:HoverMenuExtender>
</ItemTemplate>
    </asp:TemplateField>
                                    <asp:BoundField DataField="Corpo" HeaderText="Corpo" />
<%--                                    <asp:BoundField DataField="Commerciale" HeaderText="Commerciale" />--%>
                                    <asp:TemplateField headertext="Mappa">
                                        <ItemTemplate>
                                            <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

<%--                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Image ID="SenzaRichiesta" runat="server" alt="Verbale mai richiesto"  ImageUrl="~/images/simboli/warn.gif" ToolTip="Verbale mai richiesto" visible='<%#  Container.DataItem("IDRichietaInviata") is DBNull.Value  %>'  />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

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

<asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />

</asp:Content>

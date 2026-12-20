<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="GestioneIterLiquidativo.aspx.vb"
    Inherits="SAWeb.GestioneIterLiquidativo" %>
<%@ Register src="~/ComponentiTemplate/DettaglioIterLiquidativo.ascx" tagname="DettaglioIterLiquidativo" tagprefix="uc1" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script language="javascript" type="text/javascript">
    function AggiornaStar(ID, Evidenza, dest) {
        PageMethods.AggiornaEvidenza(ID, Evidenza, null, AggiornaStarFailed, dest);
    }

    function AggiornaStarFailed(res, destCtrl) {
        destCtrl.checked = !destCtrl.checked;
        alert(res.get_message());
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="Proforma" StileCentrale="true">
        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>
                <Gec:GeSezione ID="GeSezione3" Descrizione="Dati pratica e proforma" runat="server" UpdatePanelID="up_generale">
                    <table class="Modello">
                        <tr>
                            <td>
                                <b><i>Numero pratica</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_NumeroPratica" />
                            </td>
                            <td>
                                <b><i>Data Sinistro</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_DataSinistro" TipoCampo="DataBreve" />
                            </td>
                            <td>
                                <b><i>Costo pratica</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_costoPratica" TipoCampo="Valuta" />
                            </td>
                            <td>
                                <b><i>Data acq. verbale</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_DataAcquisizioneVerbale" TipoCampo="DataBreve" />
                            </td>
                         </tr>
                         <tr>
                            <td>
                                <b><i>Numero proforma</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_NumeroProforma" />
                            </td>
                            <td>
                                <b><i>Data proforma</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_DataProforma" TipoCampo="DataBreve" />
                            </td>
                            <td>
                                <b><i>Importo proforma</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_importoProforma" TipoCampo="Valuta" />
                            </td>
                            <td>
                                <b><i>Stato proforma</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_StatoProforma" />
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align:top">
                                <b><i>Importo liquidato</i></b>
                            </td>
                            <td style="vertical-align:top">
                                <Gec:GeLabel runat="server" ID="lbl_Totale" TipoCampo="Valuta" />
                            </td>
                            <td style="vertical-align:top">
                                <b><i>Dettagli liquidazioni</i></b>
                            </td>
                            <td colspan="5" style="vertical-align:top">
                                <asp:Repeater ID="Rp_Liquidazioni" runat="server">
                                    <ItemTemplate>
                                        <Gec:GeLabel ID="lbl_importo" runat="server" Text='<%#Eval("ImportoLiquidato")%>' TipoCampo="Valuta" /> (<Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("veicolo.Assicurazione.Persona.Denominazione")%>' /> - fat: <Gec:GeLabel ID="GeLabel1" runat="server" Text='<%#Eval("NumeroFattura")%>' /> - del: <Gec:GeLabel ID="GeLabel2" runat="server" Text='<%#Eval("DataLiquidazione")%>' TipoCampo="DataBreve" />)
                                        <br />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                         <tr>
                            <td>
                                <b><i>Comune</i></b>
                            </td>
                            <td>
                                <Gec:GeLabel runat="server" ID="lbl_comune" />
                            </td>
                            <td>
                                <b><i>Indirizzo</i></b>
                            </td>
                            <td colspan="5">
                                <Gec:GeLabel runat="server" ID="lbl_Indirizzo" />
                            </td>
                         </tr>
                    </table>
                </Gec:GeSezione>
                <table>
                <tr runat="server" id="TR_iter">
                    <td style="vertical-align:top">
                <Gec:GeSezione ID="GeSezione1" Descrizione="Veicoli coinvoli" runat="server" UpdatePanelID="up_generale">
                        <asp:Repeater ID="rp_Veicoli" runat="server">
                            <HeaderTemplate>
                                <table class="Tabella1">
                                    <tr>
                                        <th>
                                            Esclusa da iter
                                        </th>
                                        <th>
                                            R.C.
                                        </th>
                                        <th>
                                            Resp. Pres.
                                        </th>
                                        <th>
                                            CONSAP
                                        </th>
                                        <th>
                                            Targa
                                        </th>
                                        <th>
                                            Assicurazione
                                        </th>
                                        <th>
                                            Polizza
                                        </th>
                                        <th>
                                            Sinistro
                                        </th>
                                        <th>
                                            Centro liquidazione
                                        </th>
                                        <th>
                                            Liquidatore
                                        </th>
                                    </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td style="text-align:center">
                                        <Gec:GeCheckBox ID="chk_EscludiDaIter" runat="server" Checked='<%#Eval("EscludiDaIter")%>' SolaLettura="true" />

                                    </td>
                                    <td style="text-align:center">
                                        <Gec:GeCheckBox ID="chk_RC" runat="server" Checked='<%#Eval("ResponsabileCivile")%>' SolaLettura="true" />

                                    </td>
                                    <td style="text-align:center">
                                        <Gec:GeCheckBox ID="chk_RP" runat="server" Checked='<%#Eval("ResponsabilePresunto")%>' SolaLettura="true" />

                                    </td>
                                    <td style="text-align:center">
                                        <Gec:GeCheckBox ID="chk_CONSAP" runat="server" Checked='<%#Eval("CONSAP")%>' SolaLettura="true" />
                                    </td>
                                    <td>
                                        <Gec:GeLabel ID="lbl_Targa" runat="server" Text='<%#Eval("Targa")%>' />
                                    </td>
                                    <td>
                                     <table><tr><td>
                                        <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti_Assicurazione" />
                                        <AjaxTool:HoverMenuExtender ID="hm_contatti_Assicurazione" runat="server"
                                        TargetControlID="img_contatti_Assicurazione"
                                        PopupControlID="pnl_Popup"
                                        PopupPosition="Right"
                                        DynamicContextKey='<%# Eval("Assicurazione.ID") %>'
                                        DynamicServiceMethod="getContattiAssicurazione" 
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                        DynamicControlID="pnl_Popup"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                                        </AjaxTool:HoverMenuExtender>
                                        </td>
                                      <td>
                                                                                <Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("Assicurazione.Persona.Denominazione")%>' />
                                      
                                      </td></tr></table>

                                    </td>
                                    <td>
                                        <Gec:GeLabel ID="lbl_Polizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' />
                                    </td>
                                    <td>
                                        <Gec:GeLabel ID="lbl_Sinistro" runat="server" Text='<%#Eval("NumeroSinistro")%>' />
                                    </td>
                                    <td>
                                       <table><tr><td>
                                        <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti_CentroLiquidazione" />
                                        <AjaxTool:HoverMenuExtender ID="hm_contatti_CentroLiquidazione" runat="server"
                                        TargetControlID="img_contatti_CentroLiquidazione"
                                        PopupControlID="pnl_Popup"
                                        PopupPosition="Right"
                                        DynamicContextKey='<%# Eval("Centroliquidazione.ID") %>'
                                        DynamicServiceMethod="getContattiFornitori" 
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                        DynamicControlID="pnl_Popup"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                                        </AjaxTool:HoverMenuExtender>
                                                      </td>
                                      <td>
                                         <Gec:GeLabel ID="lbl_CentroLiquidazione" runat="server" Text='<%#Eval("Centroliquidazione.Persona.Denominazione")%>' />
                                         </td></tr></table>
                                    </td>
                                    <td>
                                        <table><tr><td>
                                        <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti_Liquidatore"  />
                                        <AjaxTool:HoverMenuExtender ID="hm_contatti_Liquidatore" runat="server"
                                        TargetControlID="img_contatti_Liquidatore"
                                        PopupControlID="pnl_Popup"
                                        PopupPosition="Right"
                                        DynamicContextKey='<%# Eval("Liquidatore.ID") %>'
                                        DynamicServiceMethod="getContattiLiquidatore" 
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                        DynamicControlID="pnl_Popup"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                                        </AjaxTool:HoverMenuExtender>
                                                        </td>
                                      <td>
                                      <Gec:GeLabel ID="lbl_Liquidatore" runat="server" Text='<%#Eval("Liquidatore.Denominazione")%>' />
                                        </td></tr></table>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>
                                        </Gec:GeSezione>
                    </td>
                    <td style="vertical-align:top">
                       <Gec:GeSezione ID="FascicoloAllegati" Descrizione="File Collegati" runat="server" UpdatePanelID="up_generale">
                            <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server" DataKeyNames="ID" >
            <Columns>
                <asp:TemplateField HeaderText="Selezione" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                     <asp:CheckBox  runat="server" ID="chk_Star" Checked='<%#Eval("Evidenza")%>' ToolTip="Evidenza"  />
                                        <AjaxTool:ToggleButtonExtender ID="ToggleStar" runat="server" 
                                            ImageWidth="15" ImageHeight="15"
                                            TargetControlID="chk_Star" 
                                            CheckedImageAlternateText="In Evidenza"     
                                            UncheckedImageAlternateText=""
                                            UncheckedImageUrl="~/images/simboli/StellaNo.png" 
                                            CheckedImageUrl="~/images/simboli/StellaSi.png"
                                             />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Allegato" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nota">
                    <ItemTemplate>
                        <Gec:GeLabel ID="lbl_Nota" runat="server" Text='<%# Eval("Descrizione")%>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
                       </Gec:GeSezione>
                    </td>
                    </tr>
                </table>


             </ContentTemplate>
<%--                    <Triggers> 
                        <asp:AsyncPostBackTrigger  
                              ControlID="Tabs"  
                              EventName="ActiveTabChanged" /> 
                    </Triggers>--%>
         </asp:UpdatePanel>
    </Gec:GePannello>
<asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />
</asp:Content>

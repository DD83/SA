<%@ control language="vb" autoeventwireup="false" codebehind="GestioneFornitori.ascx.vb" inherits="SAWeb.GestioneFornitori" %>
<%@ register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<asp:repeater id="rp_CLO" runat="server">
    <HeaderTemplate>
        <table class="Modello">
    </HeaderTemplate>
        
    <SeparatorTemplate>
        <tr><td colspan="3" style="border-bottom-style:dotted;border-bottom-width:1px"></td></tr>
    </SeparatorTemplate>
        
    <ItemTemplate>
        <tr>
            <td style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                <Gec:GeLinkButton ID="cmd_RimuoviFornitore" runat="server" Text="<%$ Resources:Common, ltl_Rimuovi%>" OnClick="EliminaElemento" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common, ltl_RimuoviElemento%>" />
                <br />
                <br />
                <Gec:GeCheckBox ID="ck_Principale" runat="server" Text="<%$ Resources:Common, ltl_Principale%>" OnCheckedChanged="SetPrincipale" Checked='<%#DataBinder.Eval(Container.DataItem, "Principale") %>' AutoPostBack="true" />
            </td>
            <td style="vertical-align:top;width:60%">
                <table class="Modello" style="width:100%;">
                    <tr>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Regione%>"/></b></td>
                        <td>
                            <Gec:GeDropDownList ID="DDL_Regioni" autopostback="True" onselectedindexchanged="DDLSelectedChanged" runat="server" CampoDB="Zona.IdRegione" />
                        </td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Provincia%>"/></b></td>
                        <td>
                            <Gec:GeAutoCompleter ID="AUT_Provincia" 
                                ServiceMethod="GetProvince" 
                                EseguiPostBack="true"
                                OnValoreSettato="SetItemCompleter"
                                CampoDB="Zona.IDProvincia" 
                                ContextKey="-1"
                                Text='<%#Eval("Zona.Provincia")%>'
                                ValoreDB='<%#Eval("Zona.IDProvincia")%>'
                                runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td><Gec:GeDropDownList ID="DDL_DotazioniDisponibili" CampoDB="Dotazione.ID" AutoPostBack="true" onselectedindexchanged="DDLSelectedChanged" runat="server" /></td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal ID="ltr_Nome" runat="server" /></b></td>
                        <td>
                            <Gec:GeDropDownList ID="DDL_CLO" runat="server" AutoPostBack="true" onselectedindexchanged="ValueChanged" CampoDB="IdFornitore" /> 
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" />
                            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                                        TargetControlID="img_contatti"
                                        PopupControlID="pnl_Popup"
                                        PopupPosition="Right"
                                        DynamicContextKey='<%# Eval("Fornitore.ID") %>'
                                        DynamicServiceMethod="getContattiFornitori" 
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                        DynamicControlID="pnl_Popup"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                            </AjaxTool:HoverMenuExtender>

                            <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativa" />
                            <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                        TargetControlID="img_NoteSalaOperativa"
                                        PopupControlID="Pnl_NoteSalaOperativa"
                                        PopupPosition="Right"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                            </AjaxTool:HoverMenuExtender>
                            <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                                <b><asp:Literal runat="server" ID="ltr_NoteSalaOperativa1" Text="<%$ Resources:Common, ltr_NoteSalaOperativa%>" /></b>
                                <asp:Literal runat="server" ID="ltr_NoteSalaOperativa" Text='<%# eval("Fornitore.NoteSalaOperativa")%>' />
                            </asp:Panel>
                        </td>
                    </tr>
                      <tr>
                        <td><asp:Label runat="server" Title="<%$ Resources:Common, ltr_MezzoIntervento%>" Text="<%$ Resources:Common, ltl_Mezzo%>" Bold="true"/></td>
                        <td><Gec:GeDropDownList ID="ddl_mezzo" CampoDB="Mezzo.ID"  onselectedindexchanged="DDLSelectedChanged" runat="server" /></td>
                    </tr>
                    <tr>
                        <td><span><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CompilatoreModulo%>"/></b></span></td>
                        <td><Gec:GeTextBox ID="txt_CompilatoreModulo" runat="server"  CampoDB="CompilatoreModulo" OnTextChanged="ValueChanged" TipoCampo="Testuale" Text='<%#Eval("CompilatoreModulo")%>'/></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table class="ModelloInModello">
                                <tr>
                                    <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Chiamata%>"/></b></td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_DataOraChiamata" runat="server"  CampoDB="DataChiamata" OnTextChanged="ValueChanged" TipoCampo="DataEstesa" Text='<%#Eval("DataChiamata")%>'/>
                                    </td>
                                    <td>
                                        <Gec:GeLinkButton ID="btnImg_ClockChiamata" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataOraChiamata" />
                                    </td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Arrivo%>"/></b></td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_DataOraArrivo" runat="server" CampoDB="DataArrivo" OnTextChanged="ValueChanged" TipoCampo="DataEstesa" Text='<%#Eval("DataArrivo")%>'/>
                                    </td>
                                    <td>
                                        <Gec:GeLinkButton ID="btnImg_ClockArrivo" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataOraArrivo"/>
                                    </td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_GeoArrivo" runat="server"  Columns="25"   OnTextChanged="ValueChanged" TipoCampo="Testuale" SolaLettura="true" Text='<%#Eval("Latitudine") & "-" & Eval("Longitudine")%>'/>&nbsp;<Gec:GeHyperLink id="hl_arrivo" visible="false" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" />
                                    </td>
                                </tr>
                                <tr>
                                    <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Termine%>"/></b></td>
                                    <td>
                                        <Gec:GeTextBox ID="txt_DataOraTermineLavori" runat="server"  CampoDB="DataTermineLavori" OnTextChanged="ValueChanged" TipoCampo="DataEstesa" Text='<%#Eval("DataTermineLavori")%>'/>
                                    </td>
                                    <td>
                                        <Gec:GeLinkButton ID="btnImg_TermineLavori" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataOraTermineLavori"/>
                                    </td>
                                     <td>
                                         <Gec:GeTextBox ID="txt_GeoTermine" runat="server"  Columns="25"  OnTextChanged="ValueChanged" TipoCampo="Testuale" SolaLettura="true" Text='<%#Eval("LatitudineTermine") & "-" & Eval("LongitudineTermine")%>'/>&nbsp;<Gec:GeHyperLink id="hl_Termine" visible="false" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-bottom-style:dotted;border-bottom-width:1px;height:0" />
                            <Gec:GeLinkButton Text="<%$ Resources:Common, ltl_Rifiuti%>" ID="img_rifiuti" OnClick="VisualizzaRifiuti" ImageUrl="~/images/simboli/downarrow16x16.png" CausesValidation="false" ToolTip="Visualizza rifiuti" runat="server" />
                            <table class="ModelloInModello" runat="server" id="TabellaRifiuti" style="display:none;">
                                <tr>
                                    <td style="vertical-align:top;width:50%;">
                                        <Gec:GeGridView runat="server" ID="GV_RifiutiNonPericolosi" AutoGenerateColumns="false" ShowHeader="true" Caption="<%$ Resources:Common, ltl_NonPericolosi%>">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Carico">
                                                    <ItemTemplate>
                                                        <Gec:GeTextBox ID="txt_Valore" CampoDB="KgCaricati"  OnTextChanged="ValueChangedDG" Columns="4" TipoCampo="Numerico" runat="server" Text='<%#Eval("KgCaricati")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Descrizione">
                                                    <ItemTemplate>
                                                        <Gec:GeLabel ID="lbl_TipoRifiuto" runat="server" CampoDB="TipoRifiuto.Descrizione" Text='<%#DataBinder.Eval(Container.DataItem, "TipoRifiuto.Descrizione")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Codice">
                                                    <ItemTemplate>
                                                        <Gec:GeLabel ID="lbl_CodiceTipoRifiuto" runat="server" CampoDB="TipoRifiuto.Codice" Text='<%#DataBinder.Eval(Container.DataItem, "TipoRifiuto.Codice")%>' Visible="false" />
                                                        <Gec:GeAutoCompleter ID="AUT_CodiceRif" 
                                                        ServiceMethod="GetTipiRifiuti" 
                                                        visible="false"
                                                        OnValoreSettato="SetItemCompleter"
                                                        CampoDB="TipoRifiuto.ID" 
                                                        ContextKey="False"
                                                        CompletionSetCount="10"
                                                        Text='<%#Eval("TipoRifiuto.Codice")%>'
                                                        ValoreDB='<%#Eval("TipoRifiuto.ID")%>'
                                                        runat="server"
                                                        Columns="10" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </Gec:GeGridView>
                                        <b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Mag30kg%>"/></b><br />
                                        <Gec:GeLinkButton ID="bt_AggiungiRifiutoNonPer" Visible="false" runat="server" Text="Aggiungi Rifiuto non Pericoloso" ImageUrl="~/images/simboli/rifiuti.png" OnClick="AggiungiElemento" CausesValidation="false" />
                                    </td>
                                    <td style="vertical-align:top;width:50%;">
                                        <Gec:GeGridView runat="server" ID="GV_RifiutiPericolosi" AutoGenerateColumns="false" ShowHeader="true" Caption="<%$ Resources:Common, ltl_Pericolosi%>">
                                            <Columns>
                                                <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Carico%>">
                                                    <ItemTemplate>
                                                        <Gec:GeTextBox ID="txt_Valore" CampoDB="KgCaricati"  OnTextChanged="ValueChangedDG" Columns="4" runat="server" TipoCampo="Numerico" Text='<%#Eval("KgCaricati")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Descrizione%>">
                                                    <ItemTemplate>
                                                        <Gec:GeLabel ID="lbl_TipoRifiuto" runat="server" CampoDB="TipoRifiuto.Descrizione" Text='<%#DataBinder.Eval(Container.DataItem, "TipoRifiuto.Descrizione")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Codice%>">
                                                    <ItemTemplate>
                                                        <Gec:GeLabel ID="lbl_CodiceTipoRifiuto" runat="server" Visible="false" CampoDB="TipoRifiuto.Codice" Text='<%#DataBinder.Eval(Container.DataItem, "TipoRifiuto.Codice")%>' />
                                                        <Gec:GeAutoCompleter ID="AUT_CodiceRif" 
                                                            visible="false"
                                                            ServiceMethod="GetTipiRifiuti" 
                                                            OnValoreSettato="SetItemCompleter"
                                                            CampoDB="TipoRifiuto.ID" 
                                                            ContextKey="True"
                                                            Text='<%#Eval("TipoRifiuto.Codice")%>'
                                                            ValoreDB='<%#Eval("TipoRifiuto.ID")%>'
                                                            runat="server"
                                                            Columns="10" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </Gec:GeGridView>
                                        <b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Mas30kgTot%>"/></b><br />
                                        <Gec:GeLinkButton ID="bt_AggiungiRifiutoPer" Visible="false" runat="server" Text="<%$ Resources:Common, ltl_AggiungiRifiutoPericoloso%>" ImageUrl="~/images/simboli/rifiuti.png" OnClick="AggiungiElemento" CausesValidation="false" />
                                    </td>
                                </tr>
                            </table>
                            
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-bottom-style:dotted;border-bottom-width:1px;height:0" />
                            <b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_GestioneInfrazioni%>"/></b>&nbsp;&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table>
                                <tr>
                                    <td style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                        <Gec:GeCheckBoxList runat="server" ID="ls_infrazioni" />
                                    </td>
                                    <td>
                                        <Gec:GeLinkButton Text="<%$ Resources:Common, ltl_GeneraPraticaDiInfrazione%>" ID="cmd_GeneraInfrazione" OnClick="GeneraInfrazione" ImageUrl="~/images/simboli/policeman_16x16.png" CausesValidation="false" ToolTip="Genera pratica di infrazione" runat="server" />
                                        <Gec:GeHyperLink ID="lnk_Infrazione" ImageUrl="~/images/simboli/policeman_16x16.png" runat="server" Target="_blank" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table> 
            </td>

            <td style="vertical-align:top;border-left-style:dotted;border-left-width:1px;width:40%">
                <Gec:GeGridView runat="server" CampoDB="DotazioniUsate" id="dg_Dotazioni" AutoGenerateColumns="false" ShowHeader="false" Caption="<%$ Resources:Common, ltl_Dotazioni%>">
                    <Columns>
                        <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmd_EliminaDotazioneCLO" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common, ltl_Elimina%>" OnClick="EliminaElemento" />
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <Gec:GeDropDownList ID="ddl_Dotazione"  OnSelectedIndexChanged="ValueChangedDG" Obbligatorio="true" runat="server" CampoDB="ID" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
                <Gec:GeLinkButton ID="cmd_AggiungiDotazioneCLO" runat="server" Text="<%$ Resources:Common, ltl_AggiungiDotazione%>" OnClick="AggiungiElemento" CausesValidation="false" ImageUrl="~/images/simboli/utilities.png" />
                    
                <hr style="border-bottom-style:dotted;border-bottom-width:1px;height:0" />
                <br />
                <Gec:GeGridView runat="server" id="dg_AccessoriCLO" AutoGenerateColumns="false" ShowHeader="false" Caption="<%$ Resources:Common, ltl_Accessori%>">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <Gec:GeHidden ID="HD_IDTipoTariffario" runat="server" CampoDB="IDTipoTariffario" Value='<%# Eval("IDTipoTariffario") %>' />
                                <Gec:GeLabel ID="lbl_TipoTariffario" runat="server" CampoDB="TipoTariffario" Text='<%#DataBinder.Eval(Container.DataItem, "TipoTariffario.Nome")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>                        
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_Valore" CampoDB="Valore"  OnTextChanged="ValueChangedDG" Columns="6" runat="server" Text='<%#Eval("Valore")%>' TipoCampo="Numerico" /> 
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>

                <hr style="border-bottom-style:dotted;border-bottom-width:1px;height:0" />
                <table class="ModelloInModello" visible='<%#Nome=1%>'>
                    <tr>
                        <th colspan="3" align="left"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_OrariOperatoriAggiuntivi%>"/></th>
                    </tr>
                    <tr>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Arrivo%>"/></b></td>
                        <td style="white-space:nowrap">
                            <Gec:GeTextBox ID="txt_DataOraArrivo_OA" runat="server"  CampoDB="DataArrivoOperatoriAggiuntivi" OnTextChanged="ValueChanged" TipoCampo="DataEstesa" Text='<%#Eval("DataArrivoOperatoriAggiuntivi")%>'/>
                            <Gec:GeLinkButton ID="btnImg_ClockArrivo_OA" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataOraArrivo_OA" />
                        </td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Termine%>"/></b></td>
                        <td style="white-space:nowrap">
                            <Gec:GeTextBox ID="txt_DataOraTermineLavori_OA"  runat="server"  CampoDB="DataTerminelavoriOperatoriAggiuntivi" OnTextChanged="ValueChanged" TipoCampo="DataEstesa" Text='<%#eval("DataTermineLavoriOperatoriAggiuntivi")%>'/>
                            <Gec:GeLinkButton ID="btnImg_TermineLavori_OA"  runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataOraTermineLavori_OA"/>
                        </td>
                    </tr>
                </table>

                <br />
                <br />
                <Gec:GeGridView runat="server" id="dg_Materiali" AutoGenerateColumns="false" ShowHeader="true" Caption="<%$ Resources:Common, ltl_Materiali%>">
                    <Columns>
                        <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Tipo%>">
                            <ItemTemplate>
                                <Gec:GeHidden ID="HD_IDTipoMateriale" runat="server" CampoDB="IDTipoMateriale" Value='<%#DataBinder.Eval(Container.DataItem, "TipoMateriale.id")%>' />
                                <Gec:GeLabel ID="lbl_TipoMateriale"  runat="server" CampoDB="TipoMateriale" Text='<%#DataBinder.Eval(Container.DataItem, "TipoMateriale.DescrizioneTipo")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Residuo%>">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_ValoreResiduo"  runat="server" CampoDB="ValoreResiduo" Text='<%#Eval("ValoreResiduo")%>' TipoCampo="Numerico" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Scarico%>">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_Valore" CampoDB="ValoreScaricato"  OnTextChanged="ValueChangedDG" Columns="6" runat="server" Text='<%#Eval("ValoreScaricato")%>' TipoCampo="Numerico" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>                
            </td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
        </table>
    </FooterTemplate>
</asp:repeater>
<br />
<gec:gelinkbutton id="cmd_AggiungiFornitore" runat="server" text="<%$ Resources:Common, ltl_AggiungiNuovo%>" onclick="AggiungiElemento" causesvalidation="false" imageurl="~/images/simboli/add1_16x16.png" tooltip="<%$ Resources:Common, ltl_AggiungiUnNuovoElemento%>" />
<asp:panel id="pnl_Popup" runat="server" cssclass="popupHover" />


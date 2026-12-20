<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GestioneVeicoli.ascx.vb" Inherits="SAWeb.GestioneVeicoli" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<asp:Repeater ID="rp_Veicoli" runat="server">
    <HeaderTemplate>
        <table class="Modello">
    </HeaderTemplate>
           
    <SeparatorTemplate>
        <tr><td colspan="2" style="border-bottom-style:dotted;border-bottom-width:1px"></td></tr>
    </SeparatorTemplate>

    <ItemTemplate>
        <tr>
            <td style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                <Gec:GeLinkButton ID="cmd_RimuoviVeicolo" runat="server" Text="<%$ Resources:Common, ltl_Rimuovi%>" OnClick="EliminaElementi" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common, ltl_RimuoviQuestoVeicolo%>" />
                <asp:HiddenField runat="server" ID="hf_IdVeicolo" Value='<%#Eval("id")%>' />
            </td>
            <td style="vertical-align:top;">
                <table class="ModelloInModello">
                    <tr>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_TipoMezzo%>" /></b></td>
                        <td colspan="3">
                            <Gec:GeRadioButtonList ID="rdl_TipoMezzo" CampoDB="TipoVeicolo.ID" RepeatDirection="Horizontal" OnSelectedIndexChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                    </tr>  
                    <tr>
                        <td></td>
                        <td><Gec:GeLabel ID="lbl_Marca" Text='<%# Eval("MarcaTesto") %>' runat="server" /></td>
                        <td></td>
                        <td><Gec:GeLabel ID="lbl_Modello" Text='<%# Eval("ModelloTesto") %>' runat="server" /></td>
                    </tr>    
                    <tr>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Marca%>" /></b></td>
                        <td><Gec:GeDropDownList ID="GeaAjaxDDL_Marca" runat="server" AutoPostBack="true" CampoDB="Marca.ID" OnSelectedIndexChanged="ModificaElementoVeicoli" Obbligatorio="true" /></td>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Modello%>" /></b></td>
                        <td><Gec:GeDropDownList ID="GeaAjaxDDL_Modello" runat="server"  CampoDB="Modello.ID" OnSelectedIndexChanged="ModificaElementoVeicoli" Obbligatorio="true" /></td>
                    </tr>   
                                     
                    <tr>
                        <td style="vertical-align:top"><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Targa%>" /></b></td>
                        <td style="vertical-align:top">
                            <Gec:GeTextBox ID="GeTextBox_Targa" runat="server" CampoDB="Targa" OnTextChanged="ModificaElementoVeicoli" Text='<%# Eval("Targa") %>' Obbligatorio="true" AutoPostBack="true" />
                            <asp:Image ID="img_CheckCartaServizi" runat="server" ImageUrl="~/images/simboli/ok1_16x16.png" ToolTip="<%$ Resources:Common, ltl_CartaServiziAbilitata%>" Visible='<%#Eval("IdAgCliente") isNot nothing%>' />
                            <Gec:GeCheckBox ID="chk_ConvenzionatoFAI" runat="server" Text="FAI" ToolTip="Convenzionato FAI" CampoDB="ConvenzionatoFAI" checked='<%# Eval("ConvenzionatoFAI") %>' SolaLettura="true" />
                            <Gec:GeLabel ID="lbl_CheckFai" runat="server" />
                        </td>
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Telaio%>" /></b></td>
                        <td><Gec:GeTextBox ID="GeTextBox_Telaio" runat="server"  CampoDB="Telaio" OnTextChanged="ModificaElementoVeicoli" Text='<%# Eval("Telaio") %>' /></td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top"><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Assicurazione%>" /></b></td>
                        <td style="vertical-align:top">
                            <Gec:GeDropDownList ID="GeaAjaxDDL_Assicurazione" runat="server"  CampoDB="IDAssicurazione" OnSelectedIndexChanged="ModificaElementoVeicoli" />
                            <br />
                            &nbsp;<Gec:GeLabel runat="server" ID="lbl_gruppoassicurativo" Text='<%# Eval("Assicurazione.GruppoAssicurativo.persona.denominazione") %>' />
                        </td>
                        <td style="vertical-align:top"><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Npolizza%>" /></b></td>
                        <td style="vertical-align:top"><Gec:GeTextBox ID="GeTextBox_NumeroPolizza" runat="server"  CampoDB="NumeroPolizza" OnTextChanged="ModificaElementoVeicoli" Text='<%# Eval("NumeroPolizza") %>' /></td>
                    </tr>

                    <tr runat="server" id="tr1">
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Nsinistro%>" /></b></td>
                        <td><Gec:GeTextBox ID="GeTextBox_NumeroSisistro" runat="server" CampoDB="NumeroSinistro" Text='<%# Eval("NumeroSinistro") %>' OnTextChanged="ModificaElementoVeicoli"  /></td>
                        <td colspan="2" rowspan="4" style="vertical-align:top">
                            <table>
                                <tr>
                                    <td><Gec:GeCheckBox ID="chk_ResponsabileCivile" runat="server" CampoDB="ResponsabileCivile"  OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_RespCivile%>" ToolTip="<%$ Resources:Common, ltl_ResponsabilitaCivile%>" /></td>
                                    <td>
                                        <%--<Gec:GeCheckBox ID="chk_LetteraScritta" runat="server"  OnCheckedChanged="ModificaElementoVeicoli" CampoDB="LetteraScritta"  Text="Lettera Scritta" />--%>
                                        <Gec:GeTextBox runat="server" ID="txt_PercentualeRC" CampoDB="PercentualeRC" TipoCampo="Numerico" Decimali="2" Columns="5" OnTextChanged="ModificaElementoVeicoli"  />
                                        <asp:Literal runat="server" Text="<%$ Resources:Common, ltl_PercRC%>" />
                                    </td>
                                </tr>
                                <tr>
                                    <td><Gec:GeCheckBox ID="chk_ResponsabilePresunto" runat="server" CampoDB="ResponsabilePresunto"  OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_ResponsabilePresunto%>" /></td>
                                    <td>
                                        <%--<Gec:GeCheckBox ID="chk_LetteraRicevuta" runat="server"  OnCheckedChanged="ModificaElementoVeicoli" CampoDB="LetteraRicevuta" Text="Lettera Ricevuta" />--%>
                                        <Gec:GeCheckBox ID="chk_InParcheggio" runat="server" CampoDB="InParcheggio"  OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_InSosta%>" />
                                    </td>
                                </tr>
                                <tr>
                                    <td><Gec:GeCheckBox ID="chk_Infragruppo" runat="server" CampoDB="Infragruppo"  OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_InfraGruppo%>" /></td>
                                    <td><Gec:GeCheckBox ID="chk_Sic" runat="server" CampoDB="SIC" Visible="false" OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_SIC%>" /></td>
                                </tr>
                                <tr>
                                    <td><Gec:GeCheckBox ID="chk_CONSAP" runat="server" Visible="false" CampoDB="CONSAP" AutoPostBack="true" OnCheckedChanged="ModificaElementoVeicoli" Text="CONSAP" /></td>
                                    <td><Gec:GeCheckBox ID="chk_EscludiDaIter" runat="server" CampoDB="EscludiDaIter"  OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_EscludiDaIterLiquidativo%>" /></td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="vertical-align:top"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_NoteEsclusioneDaIter%>" />:<br />
                                        <Gec:GeTextBox ID="txt_NoteEsclusioneDaIter" runat="server"  CampoDB="NoteEsclusioneDaIter" MaxLength="500" TextMode="MultiLine" Rows="3" Columns="60" OnTextChanged="ModificaElementoVeicoli" Text='<%# Eval("NoteEsclusioneDaIter")%>' /></td>
                                </tr>
                              <tr>
                                    <td><Gec:GeCheckBox ID="chk_ForseCAI" runat="server" CampoDB="ForseCAI" AutoPostBack="true" OnCheckedChanged="ModificaElementoVeicoli" Text="<%$ Resources:Common, ltl_ProbabileCAI%>" /></td>
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr runat="server" id="tr2">
                        <td><span title="Liquidatore"><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Liquidatore%>" /></b></span></td>
                        <td>
                                <Gec:GeAutoCompleter ID="AUT_Liquidatori" 
                                ServiceMethod="GetLiquidatori" 
                                EseguiPostBack="true"
                                OnValoreSettato="SetItemCompleter"
                                OnValoreNonSelezionato="CancellaItemCompleter"
                                CampoDB="Liquidatore.ID" 
                                CompletionSetCount="30"
                                ContextKey="-1"
                                Text='<%#Eval("Liquidatore.Denominazione")%>'
                                ValoreDB='<%#Eval("Liquidatore.ID")%>'
                                runat="server" />
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti_Liquidatore" />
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
                    </tr>
                    <tr runat="server" id="tr3">
                        <td><b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CentroLiquidazione%>" /></b></td>
                        <td>
                            <Gec:GeAutoCompleter ID="AUT_CentriLiquidazione" 
                                ServiceMethod="GetCentriLiquidazione" 
                                EseguiPostBack="true"
                                OnValoreSettato="SetItemCompleter"
                                OnValoreNonSelezionato="CancellaItemCompleter"
                                CampoDB="CentroLiquidazione.ID" 
                                CompletionSetCount="30"
                                ContextKey="-1"
                                Text='<%#Eval("CentroLiquidazione.persona.Denominazione")%>'
                                ValoreDB='<%#Eval("CentroLiquidazione.ID")%>'
                                runat="server" />
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti_CentroLiquidazione" />
                            <AjaxTool:HoverMenuExtender ID="hm_contatti_CentroLiquidazione" runat="server"
                                        TargetControlID="img_contatti_CentroLiquidazione"
                                        PopupControlID="pnl_Popup"
                                        PopupPosition="Right"
                                        DynamicContextKey='<%# Eval("CentroLiquidazione.ID") %>'
                                        DynamicServiceMethod="getContattiFornitori" 
                                        DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                        DynamicControlID="pnl_Popup"
                                        OffsetX="0"
                                        OffsetY="0"
                                        PopDelay="50">
                            </AjaxTool:HoverMenuExtender>
                        </td>
                    </tr>
                    <tr runat="server" id="tr4"><td colspan="2">
                        <Gec:GeLinkButton  style="font-weight:bold" id="cmd_GeneraNotifica"  runat="server"  Text="<%$ Resources:Common, ltl_InviaNotificaAllaCompagnia%>" ImageUrl="~/images/simboli/notifica.png"  CausesValidation="false" OnClick="GeneraNotifica" />
                    </td></tr>
                    <tr><td>
                        <Gec:GeLinkButton ID="cmd_aePEC" runat="server" Visible="false" Text="<%$ Resources:Common, ltl_ReInviaPEC%>" OnClick="aeInviaPEC" CausesValidation="false" CommandArgument='<%# Eval("id")%>'  ToolTip="Re-Invia PEC" ImageUrl="~/images/simboli/mailPEC.png"/>
                        &nbsp;&nbsp;&nbsp;<Gec:GeLabel ID="lb_aePEC" Text="" Visible="false" runat="server" style="font-weight:bold" />
                    </td></tr>
                </table>
            </td>
        </tr>
    </ItemTemplate>

    <FooterTemplate>
        </table>
    </FooterTemplate>

</asp:Repeater>
<br />
<Gec:GeLinkButton ID="GeLinkButton_AggiungiVeicolo" runat="server" CausesValidation="false" OnClick="AggiungiElemento" Text="<%$ Resources:Common, ltl_AggiungiVeicolo%>" ImageUrl="~/images/simboli/add1_16x16.png" />

<asp:Panel ID="pnl_Popup" runat="server" CssClass="popupHover" />
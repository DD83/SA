<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="VeicoliTrasparenza.ascx.vb" Inherits="SAWeb.VeicoliTrasparenza" %>

<asp:Repeater ID="rp_Veicoli" runat="server">

    <HeaderTemplate>
        <table class="Modello">
    </HeaderTemplate>

    <SeparatorTemplate>
        <tr>
            <td colspan="3" style="border-bottom-style: dotted; border-bottom-width: 1px"></td>
        </tr>
    </SeparatorTemplate>

    <ItemTemplate>
        <tr>
            <td style="vertical-align: top; border-right-style: dotted; border-right-width: 1px; white-space: nowrap">
                <Gec:GeLinkButton ID="cmd_RimuoviVeicolo" runat="server" Text="<%$ Resources:Common,ltl_Rimuovi%>" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" OnClick="EliminaVeicoli" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_RimuoviQuestoVeicolo%>" />
            </td>
            <td style="vertical-align: top;">
                <table>
                    <tr>
                        <td><b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_TipoMezzo%>" /></b></td>
                        <td colspan="3">
                            <Gec:GeRadioButtonList ID="rdl_TipoMezzo" CampoDB="Veicolo.TipoVeicolo.ID" RepeatDirection="Horizontal" OnSelectedIndexChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <b>
                                <asp:Label ID="lbl_Marca" Text='<%# Eval("Veicolo.MarcaTesto") %>' runat="server" /></b>
                        </td>
                        <td></td>
                        <td>
                            <b>
                                <asp:Label ID="lbl_Modello" Text='<%# Eval("Veicolo.Modellotesto")%>' runat="server" /></b>
                        </td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Marca%>" /></b></td>
                        <td>
                            <Gec:GeDropDownList ID="ddl_Marca" runat="server" AutoPostBack="true" CampoDB="Veicolo.Marca.ID" OnSelectedIndexChanged="ModificaElementoVeicoli" /></td>
                        <td><b><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Modello%>" /></b></td>
                        <td>
                            <Gec:GeDropDownList ID="ddl_Modello" runat="server" AutoPostBack="true" CampoDB="Veicolo.Modello.ID" OnSelectedIndexChanged="ModificaElementoVeicoli" />
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Literal ID="lbl_Assicurazione" Text='<%# Eval("Veicolo.AssicurazioneTesto")%>' runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td valign="top"><b><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></b></td>
                        <td valign="top">
                            <Gec:GeTextBox ID="txt_Targa" runat="server" AutoPostBack="true" CampoDB="Veicolo.Targa" OnTextChanged="ModificaElementoVeicoli" Text='<%# Eval("Veicolo.Targa") %>' Obbligatorio="true" />
                        </td>
                        <td valign="top"><b><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Assicurazione%>" /></b></td>
                        <td valign="top">
                            <Gec:GeDropDownList ID="ddl_Assicurazione" runat="server" AutoPostBack="true" CampoDB="Veicolo.Assicurazione.ID" OnSelectedIndexChanged="ModificaElementoVeicoli" />
                            <br />
                            &nbsp;<Gec:GeLiteral runat="server" ID="ltr_gruppoassicurativo" Text='<%# Eval("Veicolo.Assicurazione.GruppoAssicurativo.persona.denominazione") %>' />
                        </td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_noccupanti%>" /></b></td>
                        <td>
                            <Gec:GeTextBox ID="txt_NumeroOccupanti" AutoPostBack="true" Text='<%# IF( Eval("NumeroOccupanti") is Nothing,0,Eval("NumeroOccupanti"))%>' CampoDB="NumeroOccupanti" Columns="3" OnTextChanged="ModificaElementoVeicoli" runat="server" TipoCampo="Intero" />
                            &nbsp;<asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_Richiesto%>" /><Gec:GeCheckBox ID="chk_NumeroOccupantiRiferiti" AutoPostback="true" Checked='<%# Eval("NumeroOccupantiRiferiti")%>' CampoDB="NumeroOccupantiRiferiti" OnCheckedChanged="ModificaElementoVeicoli" runat="server" />
                            &nbsp;<asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_Verificato%>" /><Gec:GeCheckBox ID="chk_NumeroOccupantiVerificato" AutoPostback="true" Checked='<%# Eval("NumeroOccupantiVerificati")%>' CampoDB="NumeroOccupantiVerificati" OnCheckedChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                        <td><b><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_AirbagEsplosi%>" /></b></td>
                        <td>
                            <Gec:GeCheckBox ID="chk_AirBagEsplosi" AutoPostback="true" CampoDB="AirBagEsplosi" Checked='<%# IF( Eval("AirBagEsplosi") is Nothing,False,Eval("AirBagEsplosi"))%>' OnCheckedChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_TrasportoCarroattrezzi%>" /></b></td>
                        <td>
                            <Gec:GeCheckBox ID="chk_TrasportoCarroAttrezzi" AutoPostback="true" Checked='<%# Eval("TrasportoCarroAttrezzi")%>' CampoDB="TrasportoCarroAttrezzi" OnCheckedChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                        <td><b><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_VeicoloInSosta%>" /></b></td>
                        <td>
                            <Gec:GeCheckBox ID="chk_VeicoloInSosta" AutoPostback="true" Checked='<%# Eval("Veicolo.InParcheggio")%>' CampoDB="Veicolo.InParcheggio" OnCheckedChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td><b><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_SIC%>" /></b></td>
                        <td>
                            <Gec:GeCheckBox ID="chk_SIC" AutoPostback="true" Checked='<%# Eval("SIC")%>' CampoDB="SIC" OnCheckedChanged="ModificaElementoVeicoli" runat="server" />
                        </td>
                        <td colspan="2"></td>

                    </tr>
                </table>
                <br />
                <table>
                    <tr>
                        <td style="padding-right: 20px">
                            <Gec:GeGridView ID="gv_ElementiDanneggiati" runat="server" OnRowDataBound="gv_ElementiDanneggiati_RowDataBound" OnRowDeleting="gv_ElementiDanneggiati_RowDeleting" AutoGenerateColumns="False" Caption="Elementi Danneggiati" CaptionWrap="false">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_CodiceElemento%>">
                                        <ItemTemplate>
                                            <Gec:GeTextBox ID="txt_CodiceElemento" TipoCampo="Testuale" Obbligatorio="true" CampoDB="CodiceElemento" Text='<%#Bind("CodiceElemento") %>' runat="server" AutoPostBack="True" OnTextChanged="ModificaCampoGV" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_GradoDanno%>">
                                        <ItemTemplate>
                                            <Gec:GeRadioButtonList ID="rd_GradoDanno" RepeatDirection="Horizontal" runat="server" CampoDB="GradoDanno.ID" OnSelectedIndexChanged="ModificaCampoGV" AutoPostBack="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </Gec:GeGridView>
                            <Gec:GeLinkButton ID="lnk_AggiungiElemento" runat="server" CausesValidation="false" OnClick="lnk_AggiungiElemento_Click" Text="<%$ Resources:Common,ltl_AggiungiElemento%>" ImageUrl="~/images/simboli/add1_16x16.png" />
                        </td>
                        <td style="padding-right: 10px">
                            <asp:Image ImageUrl="~/images/trasparenza/moto_small.png" runat="server" ID="img_Moto" />
                            <AjaxTool:HoverMenuExtender ID="hm_Moto" runat="server"
                                TargetControlID="img_Moto"
                                PopupControlID="pnl_moto"
                                PopupPosition="Top"
                                OffsetX="-200"
                                OffsetY="0"
                                PopDelay="50" />
                        </td>
                        <td>
                            <asp:Image ImageUrl="~/images/trasparenza/auto_small.png" runat="server" ID="img_Macchina" />
                            <AjaxTool:HoverMenuExtender ID="hm_Macchina" runat="server"
                                TargetControlID="img_Macchina"
                                PopupControlID="pnl_auto"
                                PopupPosition="Top"
                                OffsetX="-200"
                                OffsetY="0"
                                PopDelay="50" />
                        </td>
                        <td>
                            <asp:Image ImageUrl="~/images/trasparenza/autocarro_small.png" runat="server" ID="img_Autocarro" />
                            <AjaxTool:HoverMenuExtender ID="hm_Autocarro" runat="server"
                                TargetControlID="img_Autocarro"
                                PopupControlID="pnl_autocarro"
                                PopupPosition="Top"
                                OffsetX="-320"
                                OffsetY="0"
                                PopDelay="50" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

    </ItemTemplate>

    <FooterTemplate>
        </table>
    </FooterTemplate>

</asp:Repeater>
<br />
<Gec:GeLinkButton ID="GeLinkButton_AggiungiVeicolo" runat="server" CausesValidation="false" Text="<%$ Resources:Common,ltl_AggiungiVeicolo%>" ImageUrl="~/images/simboli/add1_16x16.png" />

<asp:Panel ID="pnl_moto" runat="server" CssClass="Invisibile">
    <asp:Image ImageUrl='~/images/trasparenza/moto.png' runat="server" ID="img_MotoGrande" BorderWidth="1" />
</asp:Panel>
<asp:Panel ID="pnl_auto" runat="server" CssClass="Invisibile">
    <asp:Image ImageUrl='~/images/trasparenza/auto.png' runat="server" ID="img_MacchinaGrande" BorderWidth="1" />
</asp:Panel>
<asp:Panel ID="pnl_autocarro" runat="server" CssClass="Invisibile">
    <asp:Image ImageUrl='~/images/trasparenza/autocarro.png' runat="server" ID="img_AutocarroGrande" BorderWidth="1" />
</asp:Panel>
<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeTrattaEvento.ascx.vb" Inherits="SAWeb.GeTrattaEvento" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%--<%@ Register Src="~/ComponentiTemplate/GecGoogleMapComponent.ascx" TagName="GecGoogleMapComponent" TagPrefix="Gec" %>--%>

<table>
    <tr>
        <td valign="top">
            <Gec:GeCheckBox ID="chk_Autostrada" AutoPostback="true" Text="Autostradale" runat="server" />
            <table class="Modello" id="NoAutostradale" runat="server" style="position: relative;">
                <tr>
                    <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Regione"
                            ServiceMethod="GetRegione"
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDRegione"
                            ContextKey="-1"
                            Columns="45" />
                    </td>
                    <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Provincia"
                            ServiceMethod="GetProvince"
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDProvincia"
                            ContextKey="-1"
                            Columns="45" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Comune"
                            ServiceMethod="GetComuni"
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDComune"
                            ContextKey="-1"
                            Columns="45" />
                    </td>
                    <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>" /></td>
                    <td>
                        <Gec:GeDropDownList ID="DDL_Circoscrizione" SolaLettura="true" AutoPostBack="true" runat="server" CampoDB="Circoscrizione" /></td>
                </tr>
                <tr>
                    <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_TipoStrada%>" /></td>
                    <td colspan="3">
                        <Gec:GeDropDownList ID="DDL_TipoStrada" AutoPostBack="true" runat="server" CampoDB="TipoStrada" /></td>
                </tr>
                <tr>
                    <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Indirizzo%>" /></td>
                    <td colspan="3">
                        <Gec:GeTextBox ID="txt_Indirizzo" runat="server" CampoDB="IndirizzoIncidente" Columns="100" AutoPostBack="true" />
                        <Gec:GeHyperLink ID="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Latitudine%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="HD_Latitudine" AutoPostBack="true" OnTextChanged="GeoChange" TipoCampo="Numerico" Decimali="7" runat="server" CampoDB="Latitudine" />
                    </td>
                    <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Longitudine%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="HD_Longitudine" AutoPostBack="true" OnTextChanged="GeoChange" TipoCampo="Numerico" Decimali="7" runat="server" CampoDB="Longitudine" />
                        <br />
                    </td>
                </tr>
            </table>

            <table class="Modello" id="Autostradale" visible="false" runat="server" style="position: relative;">
                <tr>
                    <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_NumeroStrada%>" /></td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_NumeroStrada"
                            ServiceMethod="GetNumeroStrada"
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDStrada"
                            ContextKey="" />
                    </td>
                    <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_chilometro%>" /></td>
                    <td>
                        <Gec:GeTextBox ID="txt_Chilometro" AutoPostBack="true" runat="server" CampoDB="KM" Columns="5" TipoCampo="Numerico" Decimali="3" /></td>
                </tr>
                <tr>
                    <td><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_Direzione%>" /></td>
                    <td>
                        <Gec:GeDropDownList ID="DDL_Direzione" AutoPostBack="true" runat="server" CampoDB="Direzione" /></td>
                </tr>
            </table>

            <Gec:GeHidden ID="HD_IDTratta" runat="server" CampoDB="IDTratta" />

            <asp:Repeater ID="rp_FornitoriPratica" runat="server">
                <HeaderTemplate>
                    <table class="Modello">
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <Gec:GeLabel ID="lbl_TipoFornitore" runat="server" CampoDB="DescrizioneTipo" Text='<%#Eval("TipoFornitore.DescrizioneTipo")%>' />
                        </td>
                        <td>
                            <b>
                                <Gec:GeLabel ID="lbl_fornitore" runat="server" CampoDB="Denominazione" Text='<%#Eval("persona.Denominazione")%>' /></b>
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" />
                            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                                TargetControlID="img_contatti"
                                PopupControlID="pnl_Popup"
                                PopupPosition="Right"
                                DynamicContextKey='<%# Eval("ID") %>'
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
                                <asp:Literal runat="server" ID="ltr_NoteSalaOperativa" Text='<%# "<b>Note sala operativa</b><hr />" & eval("NoteSalaOperativa")%>' />
                            </asp:Panel>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </td>
        <td><%--<Gec:GecGoogleMapComponent  ID="GecGoogleMapComponent2" GrandezzaMappa="PICCOLA" Visible="false" runat="server" />--%></td>
    </tr>
</table>

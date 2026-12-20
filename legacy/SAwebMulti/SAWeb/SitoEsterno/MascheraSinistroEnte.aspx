<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MascheraSinistroEnte.aspx.vb" Inherits="SAWeb.MascheraSinistroEnte" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello ID="pnl_Sinistro" runat="server" Titolo="Sinistro">
<asp:UpdatePanel ID="UP_Localiz" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneLocalizzazioneIncidente" Descrizione="Localizzazione Incidente" SolaLettura="True" CodiceSezione="LOC" UpdatePanelID="UP_Localiz">
            <Gec:GeCheckBox ID="chk_Autostrada"  Text="Autostradale" runat="server" />
            <table class="Modello" ID="NoAutostradale" runat="server" style="position:relative;">
                <tr>
                    <td>Regione</td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Regione" 
                                            ServiceMethod="GetRegione" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDRegione" 
                                            ContextKey="-1"
                                            Columns="45" />
                    </td>
                    <td>Provincia</td>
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
                    <td>Comune</td>
                    <td>
                       <Gec:GeAutoCompleter runat="server" ID="AUT_Comune" 
                                            ServiceMethod="GetComuni" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDComune" 
                                            ContextKey="-1"
                                            Columns="45" />
                    </td>
                    <td>Circoscrizione</td>
                    <td><Gec:GeDropDownList ID="DDL_Circoscrizione" SolaLettura="true"  runat="server" CampoDB="Circoscrizione" /></td>
                </tr>
                <tr>
                    <td>Tipo Strada</td>
                    <td colspan="3"><Gec:GeDropDownList ID="DDL_TipoStrada"  runat="server" CampoDB="TipoStrada" /></td>
                </tr>
                <tr>
                    <td>Indirizzo</td>
                    <td colspan="3">
                        <Gec:GeTextBox ID="txt_Indirizzo" runat="server" CampoDB="IndirizzoIncidente" Columns="100"  />
                        <Gec:GeHidden ID="HD_Latitudine" runat="server" CampoDB="Latitudine" />
                        <Gec:GeHidden ID="HD_Longitudine" runat="server" CampoDB="Longitudine" />
                        <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                        <br />
                        <%--<Gec:GeLabel ID="lbl_Tratta" runat="server" />--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="1">Note</td>
                    <td colspan="3">
                        <Gec:GeTextBox TextMode="MultiLine" Rows="4" Columns="120" ID="txt_NoteGestore"  runat="server" CampoDB="NoteGestore" />
                    </td>
                </tr>
            </table>

            <table class="Modello" ID="Autostradale" visible="false" runat="server" style="position:relative;">
                <tr>
                    <td>Numero strada</td>
                    <td>
                        <Gec:GeAutoCompleter runat="server" ID="AUT_NumeroStrada" 
                                            ServiceMethod="GetNumeroStrada" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDStrada" 
                                             EseguiPostBack="false"
                                            ContextKey="" />
                    </td>
                    <td>Chilometro</td>
                    <td><Gec:GeTextBox ID="txt_Chilometro"  runat="server" CampoDB="KM" Columns="5"  TipoCampo="Numerico" Decimali="3" /></td>
                </tr>
                <tr>
                    <td>Direzione</td>
                    <td><Gec:GeDropDownList ID="DDL_Direzione"  runat="server" CampoDB="Direzione" /></td>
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
                            <Gec:GeLabel ID="lbl_TipoFornitore" runat="server" CampoDB="DescrizioneTipo" Text='<%#Eval("TipoFornitore.DescrizioneTipo")%>'/>
                        </td>
                        <td>
                            <b><Gec:GeLabel ID="lbl_fornitore" runat="server" CampoDB="Denominazione" Text='<%#Eval("persona.Denominazione")%>'/></b>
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
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>
<asp:UpdatePanel ID="up_Allegati" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Allegati" runat="server" CodiceSezione="ALL" SolaLettura="true"  Descrizione="Allegati Incidente" UpdatePanelID="up_Allegati">
            <Gec:GeGridView ID="gv_Allegati" runat="server" AutoGenerateColumns="False" Caption="Lista Documenti" AllowPaging="false">
                <Columns>
                   
                    <asp:TemplateField HeaderText="Allegato">
                        <ItemTemplate>
                           <Gec:GeRisorsaManager ID="Ris_Allegato" SoloImmagini="false" MostraLinkTestuale="true" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

</Gec:GePannello>
</asp:Content>

<%@ Page Title="Home Page" Language="vb" MasterPageFile="~/MasterPage.Master" AutoEventWireup="false"
    CodeBehind="GestionePraticaCLO.aspx.vb" Inherits="SAWeb.GestionePraticaCLO" %>
<%@ Register Src="~/ComponentiTemplate/UploaderFascicolo.ascx" TagName="UploaderFascicolo" TagPrefix="UC1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="head">

</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="CPH_Centrale">

       <Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="Proforma" StileCentrale="true">
        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>
                <table>
                    <tr>
                        <td style="vertical-align: top; width: 60%">

                            <Gec:GeSezione ID="GeSezione3" Descrizione="Dati della pratica" runat="server" UpdatePanelID="up_generale">
                                <table class="Modello">
                                    <tr>
                                        <td>
                                            <b><i><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common, ltl_NumeroPratica%>" /></i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_NumeroPratica" />
                                        </td>
                                        <td>
                                            <b><i><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common, ltl_DataSinistro%>" /></i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_DataSinistro" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b><i><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common, ltl_Comune%>" /></i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_comune" />
                                        </td>
                                        <td>
                                            <b><i><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common, ltl_Indirizzo%>" /></i></b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_Indirizzo" />
                                            <Gec:GeHyperLink id="HL_apriMappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="<%$ Resources:Common, ltl_ApriMappa%>" Target="_blank" Visible="false" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                             <b><i><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common, ltl_Verbalizzante%>" /></i></b>
                                        </td>
<td>
                                                   <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" Visible="false" />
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
    <Gec:GeLabel runat="server" ID="lbl_Corpo" />
</td>
                                        <td></td>
                                        <td>
                                            <Gec:GeLinkButton ID="cmd_TornaIndietro"  runat="server" ImageUrl="~/images/simboli/back.png" Text="<%$ Resources:Common, ltl_TornaAlleListe%>" ImageRight="true" />
                                        </td>
                                    </tr>

                                </table>

                            </Gec:GeSezione>
                        </td>
                        <td style="vertical-align: top">
                            <Gec:GeSezione ID="GeSezione1" Descrizione="Veicoli coinvoli" runat="server" UpdatePanelID="up_generale">
                                <asp:Repeater ID="rp_Veicoli" runat="server">
                                    <HeaderTemplate>
                                        <table class="Tabella1">
                                            <tr>
                                                <th><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common, ltl_Targa%>" />
                                                </th>
                                                <th><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common, ltl_Assicurazione%>" />
                                                </th>
                                                <th><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common, ltl_Polizza%>" />
                                                </th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Targa" runat="server" Text='<%#Eval("Targa")%>' Font-Bold="true" />
                                            </td>
                                            <td>
                                                            <Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("Assicurazione.Persona.Denominazione")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Polizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </Gec:GeSezione>
                        </td>
                    </tr>
 </table>



                </ContentTemplate>
            </asp:UpdatePanel>
           </Gec:GePannello>

</asp:Content>

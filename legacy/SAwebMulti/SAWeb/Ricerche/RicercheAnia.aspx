<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercheAnia.aspx.vb"
    Inherits="SAWeb.RicercheAnia" %>
<%@ Register src="~/ComponentiTemplate/Ricerca.ascx" tagname="Ricerca" tagprefix="Gec" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="" StileCentrale="true">
    <asp:UpdatePanel runat="server" ID="RepeaterContainer">
    <ContentTemplate>
     <Gec:GeSezione ID="Sez_Pulsanti" Descrizione="<%$ Resources:Common,ltl_Ricerca%>" runat="server" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                <b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Sinistro%>"/></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Protocollo%>"/></td>
                                <td></td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_Numero" runat="server" CampoDB="Numero" MaxLength="10" Columns="10" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Stato%>"/></td>
                                <td></td>
                                <td colspan="3"><Gec:GeDropDownList ID="ddl_StatoTrasparenza" CampoDB="IDStato" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><span title="Data Incidente"><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Data%>"/></span></td>
                                <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Dal%>"/></td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="txt_DataIncidenteDal" CampoDB="DataIncidenteDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Al%>"/></td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="txt_DataIncidenteAl" CampoDB="DataIncidenteAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                              <tr runat="server" id="TR_Operatore">
                                <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_OperatoreInt%>"/></td>
                                <td  colspan="4"><Gec:GeTextBox ID="txt_Operatore" CampoDB="Operatore.Persona.Denominazione" runat="server"/></td>
                            </tr>
                              <tr>
                                <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_FotoPresenti%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_Foto" CampoDB="FotoPresenti" runat="server"/></td>
                            </tr>
                              <tr>
                                <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_FeritiPresenti%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_Feriti" CampoDB="FeritiPresenti" runat="server"/></td>
                            </tr>
                             <tr>
                                <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_TestimoniPresenti%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_Testimoni" CampoDB="TestimoniPresenti" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_PedoniPresenti%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_Pedoni" CampoDB="PedoniPresenti" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_PertinenzeDanneggiate%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_PertDann" CampoDB="PertDanneggiate" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal13" runat="server" Text="<%$ Resources:Common,loc_CAI%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_CAI" CampoDB="CAI" runat="server"/></td>
                            </tr>
                             <tr>
                                <td><asp:Literal ID="Literal14" runat="server" Text="<%$ Resources:Common,ltl_PRA%>"/></td>
                                <td  colspan="4"><Gec:GeSiNoForse ID="snf_PRA" CampoDB="PRA" runat="server"/></td>
                            </tr>
                        </table>     
                        </td>
                        <td valign="top">
                        <table><tr><td>
                        <b><asp:Literal ID="Literal15" runat="server" Text="<%$ Resources:Common,ltl_Chiamanti%>"/></b><br />
                        <table class="ModelloInModelloBordo">
                             <tr>
                                <td><asp:Literal ID="Literal16" runat="server" Text="<%$ Resources:Common,ltl_TipoChiamante%>"/></td>
                                <td></td>
                                <td><Gec:GeDropDownList ID="ddl_TipiChiamanti" CampoDB="Chiamante.TipoChiamante.ID" runat="server"/></td>
                           </tr>
                            <tr>
                                <td><asp:Literal ID="Literal17" runat="server" Text="<%$ Resources:Common,ltl_Chiamante%>"/></td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Chiamante" CampoDB="Chiamante.Persona.Denominazione" runat="server"/></td>
                           </tr>
                           
                        </table> </td>        
                        </tr><tr><td>
                        <b><asp:Literal ID="Literal18" runat="server" Text="<%$ Resources:Common,ltl_Localizzazione%>"/></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal19" runat="server" Text="<%$ Resources:Common,ltl_Regione%>"/></td>
                                <td><Gec:GeTextBox ID="getxt_regione" CampoDB="Regione" runat="server" Columns="18"/></td>
                                <td><asp:Literal ID="Literal20" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>"/></td>
                                <td><Gec:GeTextBox ID="getxt_provincia" CampoDB="Provincia" runat="server" Columns="18" /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal21" runat="server" Text="<%$ Resources:Common,ltl_Chiamante%>"/></td>
                                <td><Gec:GeTextBox ID="getxt_comune" CampoDB="Comune" runat="server" Columns="18" /></td>
                                <td><asp:Literal ID="Literal22" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>"/></td>
                                <td><Gec:GeTextBox ID="getxt_circoscrizione" CampoDB="Circoscrizione" runat="server" Columns="18"/></td>
                            </tr>
                        </table>
                    </td>
                    </tr><tr>
                    <td style="vertical-align:top">
                        <b><asp:Literal ID="Literal23" runat="server" Text="<%$ Resources:Common,ltl_Veicoli%>"/></b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td><asp:Literal ID="Literal24" runat="server" Text="<%$ Resources:Common,ltl_TipoVeicolo%>"/></td>
                                <td><Gec:GeDropDownList ID="ddl_tipoveicolo" CampoDB="IDTipoVeicolo" runat="server"  /></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal25" runat="server" Text="<%$ Resources:Common,ltl_Targa%>"/></td>
                                <td><Gec:GeTextBox ID="txt_targa" CampoDB="Targa" runat="server" Columns="8" /></td>
                            </tr>
                            <tr runat="server" id="tr_Ass">
                                <td><asp:Literal ID="Literal26" runat="server" Text="<%$ Resources:Common,ltl_Assicurazione%>"/></td>
                                <td><Gec:GeDropDownList ID="ddl_Assicurazione" CampoDB="Assicurazione" runat="server"  /></td>
                            </tr>
                             <tr>
                                <td><asp:Literal ID="Literal27" runat="server" Text="<%$ Resources:Common,ltl_AirbagEsplosi%>"/></td>
                                <td ><Gec:GeSiNoForse ID="snf_AirBag" CampoDB="AirBagEsplosi" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal28" runat="server" Text="<%$ Resources:Common,ltl_TrasportoCarroattrezzi%>"/></td>
                                <td ><Gec:GeSiNoForse ID="snf_carroatt" CampoDB="TrasportoCarroAttrezzi" runat="server"/></td>
                            </tr>
                            <tr>
                                <td><asp:Literal ID="Literal29" runat="server" Text="<%$ Resources:Common,ltl_SIC%>"/></td>
                                <td ><Gec:GeSiNoForse ID="snf_SIC" CampoDB="SIC" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                </table>
                </td></tr>
            </table>

            <div style="float:right">
                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="<%$ Resources:Common,ltl_ricerca%>" Visible="true" OnClick="RicercaTrasparenza" ImageUrl="~/images/simboli/search.png" />
                <asp:Button ID="btn_fake" runat="server"  OnClick="RicercaTrasparenza" style="display:none" />
                <asp:CheckBox ID="chk_AutoRicerca" runat="server" Text="<%$ Resources:Common,ltl_AggiornaOgni10%>"/>
                <asp:Timer ID="timer_Autoricerca" runat="server" Interval="10000" />
            </div>

        </Gec:GeSezione>

       
         <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="<%$ Resources:Common,ltl_risultati%>">

            <table style="width:100%" runat="server" id="tbl_testa">
                <tr>
                    <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                    <td align="right">
                        <Gec:GeLinkButton ID="linl_exportStat" runat="server" Text="<%$ Resources:Common,ltl_EsportaRiepilogo%>" ImageUrl="~/images/simboli/excel.png" />
                        &nbsp;&nbsp;<Gec:GeHyperLink ID="link_export" runat="server" Text="<%$ Resources:Common,ltl_EsportaInExcel%>" ImageUrl="~/images/simboli/excel.png" />
                    </td>
                </tr>
            </table>

           <asp:Repeater ID="rp_Pratica" runat="server">
            <HeaderTemplate>

                <table class="Tabella1">
                <tr>
                    <th><asp:Literal ID="Literal29" runat="server" Text="<%$ Resources:Common,ltl_Protocollo%>"/></th>
                    <th><asp:Literal ID="Literal30" runat="server" Text="<%$ Resources:Common,ltl_SMSAPP%>"/></th>
                    <th><asp:Literal ID="Literal31" runat="server" Text="<%$ Resources:Common,ltl_DataIcidente%>"/></th>
                    <th><asp:Literal ID="Literal32" runat="server" Text="<%$ Resources:Common,ltl_Comune%>"/></th>
                    <th><asp:Literal ID="Literal33" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>"/></th>
                    <th><asp:Literal ID="Literal34" runat="server" Text="<%$ Resources:Common,ltl_QtaVeicoli%>"/></th>
                    <th><asp:Literal ID="Literal35" runat="server" Text="<%$ Resources:Common,ltl_QtaFoto%>"/></th>
                    <th><asp:Literal ID="Literal36" runat="server" Text="<%$ Resources:Common,ltl_OperatoreInt%>"/></th>
                    <th><asp:Literal ID="Literal37" runat="server" Text="<%$ Resources:Common,ltl_DataCh%>"/></th>
                    <th><asp:Literal ID="Literal38" runat="server" Text="<%$ Resources:Common,ltl_PresaInCa%>"/></th>
                    <th><asp:Literal ID="Literal39" runat="server" Text="<%$ Resources:Common,ltl_DataArr%>"/></th>
                    <th><asp:Literal ID="Literal40" runat="server" Text="<%$ Resources:Common,ltl_Stato%>"/></th>
                </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td >
                        <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&" & IF(Eval("IDTracciaAttiva") is nothing, "IdDatiDoc=" & Eval("ID"),"IDTraccia="& Eval("IDTracciaAttiva")) %>' ImageUrl="~/images/simboli/link.png" ToolTip="<%$ Resources:Common,ltl_VaiAllaPraticaDiTrasparenza%>" Text='<%#Eval("Numero")%>' Font-Bold="true" />
                    </td>
                    <td>
                        <asp:Literal ID="ltr_SMSAPP" runat="server" />
                    </td>
                    <td><%# Eval("DataIncidente")%></td>
                    <td><%# Eval("Tratta.Comune")%></td>
                    <td><%# Eval("Tratta.Circoscrizione")%></td>
                    <td><%# Eval("QtaVeicoli")%></td>
                    <td><%# Eval("QtaAllegati")%></td>
                    <td><asp:Label ID="Operatore" runat="server" Text='<%# Eval("Operatore.Fornitore.Persona.Denominazione")%>' /></td>
                    <td><asp:Label ID="DataChiamata" runat="server" Text='<%# Eval("Operatore.DataChiamata")%>'/></td>
                    <td><asp:Label ID="DataPresaIncarico" runat="server" Text='<%# Eval("DataPresaInCarico")%>'/></td>
                    <td><asp:Label ID="DataArrivo" runat="server" Text='<%# Eval("Operatore.DataArrivo")%>'/></td>
                    <td><%# Eval("Stato")%></td>
              </ItemTemplate>
             <FooterTemplate>
                </table>
             </FooterTemplate>
           </asp:Repeater>
        </Gec:GeSezione>
         </ContentTemplate>
         </asp:UpdatePanel>
    </Gec:GePannello>


</asp:Content>
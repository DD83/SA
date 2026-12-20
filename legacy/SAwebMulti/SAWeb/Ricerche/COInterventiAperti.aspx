<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="COInterventiAperti.aspx.vb" Inherits="SAWeb.COInteventiAperti" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="<%$ Resources:Common, ltl_RicercaCentraleOperativa%>" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="RepeaterContainer">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Pulsanti" Descrizione="<%$ Resources:Common, ltl_Ricerca%>" runat="server" UpdatePanelID="RepeaterContainer">
            <div style="float:right">
                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="<%$ Resources:Common, ltl_Ricerca%>" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaInterventi"/>
                <asp:Button ID="btn_fake" runat="server" OnClick="RicercaInterventi" style="display:none" />
                <asp:CheckBox ID="chk_AutoRicerca" runat="server" Text="<%$ Resources:Common, ltl_Aggiornaogni10%>"/>
                <asp:Timer ID="timer_Autoricerca" runat="server" Interval="10000" />
            </div>
        </Gec:GeSezione>
        <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="<%$ Resources:Common, ltl_Risultati%>">

        <asp:Literal ID="ltr_msgCAI" runat="server" />
        <asp:Repeater ID="rp_CAI" runat="server">
            <HeaderTemplate>

                <table class="Tabella1">
                    <tr>
                        <%--<th>id</th>--%>
                        <th><asp:Localize ID="Localize1" runat="server" Text="<%$ Resources:Common, loc_dataInserimento %>" /></th>
                        <th><asp:Localize ID="Localize2" runat="server" Text="<%$ Resources:Common, loc_conteggio %>" /></th>
                        <th><asp:Localize ID="Localize3" runat="server" Text="<%$ Resources:Common, loc_nominativo %>" /></th>
                        <th><asp:Localize ID="Localize4" runat="server" Text="<%$ Resources:Common, loc_Cellulare %>" /></th>
                        <th><asp:Localize ID="Localize5" runat="server" Text="<%$ Resources:Common, loc_Modulo %>" /></th>
                        <th><asp:Localize ID="Localize6" runat="server" Text="<%$ Resources:Common, loc_noteSalaOperativa %>" /></th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr id="tr_CAI" runat="server">
                    <%--<Gec:GeHyperLink ID="hl_Vai" runat="server" NavigateUrl='#' Text='<%#Eval("idCAI")%>' Font-Bold="true" Target="_blank" />--%>
                    <td><%#Eval("DataInserimento")%></td>
                    <td><%#Eval("ConteggioCai", "{0:n0}")%></td>
                    <td><%#Eval("Nominativo")%></td>
                    <td><%#Eval("Cellulare")%></td>
                    <td>
                        <asp:HyperLink ID="hl_Modulo" runat="server" Text="Apri Modulo"
                            NavigateUrl='<%#String.Format("~/Handler/StampaCai.ashx?id={0}&Tipo=SaFree",
                                                SAApplication.Utility.Crypt.EncryptQueryString(Eval("IdCAI").ToString)
                                                                )%>'
                            Visible='<%#Eval("p1") > 0%>'
                            Target="_blank" />
                    </td>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txt_NoteSalaOperativa" runat="server" TextMode="MultiLine" Rows="2" Columns="40" Text='<%#Eval("NoteCentrale").ToString()%>' />
                                    <br/>
                                    <%#String.Format("{0}{1}",
                                                    IIf(Eval("OperatoreCentrale").ToString() = "", String.Empty, Eval("OperatoreCentrale")),
                                                    IIf(Eval("DataNoteCentrale").ToString() = "", String.Empty, " (" & Eval("DataNoteCentrale") & ")")
                                                    )%>
                                </td>
                                <td><Gec:GeLinkButton runat="server" ID="cmd_Salva" CommandArgument='<%#Eval("IdCAI")%>' CommandName="Salva" ImageUrl="~/images/simboli/Save16x16.png" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>

            <asp:Literal ID="ltr_msgSversamenti" runat="server" />
            <asp:Repeater ID="rp_Sversamenti" runat="server">
                    <HeaderTemplate>

                        <table class="Tabella1">
                            <tr>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Numero%>"/></th>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Data%>"/>&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Sinistro%>"/></th>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Gestore%>"/></th>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Comune%>"/></th>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CircoscrizioneL%>"/></th>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Stato%>"/></th>
                                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Veicoli%>"/></th>
                                <th>
                                    <table style="width:100%">
                                        <tr>
                                            <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CLO%>"/></th>
                                            <th style="width:65px"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Chiamata%>"/></th>
                                            <th style="width:65px"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Arrivo%>"/></th></tr>
                                    </table>
                                </th>
                            </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Eval("ID")%>' ImageUrl="~/images/simboli/link.png" ToolTip="<%$ Resources:Common, ltl_VaiAllaPraticaSversamento%>" Text='<%#Eval("Numero")%>' Font-Bold="true" Target="_blank" />
                            <asp:Label runat="server" id="lbidDatiDoc" Visible="false" text='<%# Eval("ID")%>'/>
                        </td>
                        <td><%# Eval("DataCreazione")%></td>
                        <td><%# Eval("Gestore")%></td>
                        <td><%# Eval("Comune")%></td>
                        <td><%# Eval("Circoscrizione")%></td>
                        <td><%# Eval("Stato")%></td>
                        <td><%# Eval("QtaVeicoli")%></td>
                        <td>
                            <asp:Repeater ID="rp_CLO" runat="server" OnItemDataBound="rp_CLO_ItemDataBound">
                                <HeaderTemplate><table style="width:100%"></HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td><asp:label id="lbl_Clo2" runat="server" text='<%#Eval("Nominativo")%>' /></td>
                                        <td style="width:65px"><asp:label id="lbl_DataChiamata2" runat="server" text='<%#Eval("DataChiamata","{0:HH:mm:ss}")%>' /></td>
                                        <td style="width:65px"><%# Eval("DataArrivo","{0:HH:mm:ss}")%></td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate></table</FooterTemplate>
                            </asp:Repeater>
                         </td>
                  </ItemTemplate>
                 <FooterTemplate>
                    </table>
                 </FooterTemplate>
               </asp:Repeater>


            <asp:Literal ID="ltr_msgTrasparenze" runat="server" />
            <asp:Repeater ID="rp_Trasparenze" runat="server">
                <HeaderTemplate>

                    <table class="Tabella1">
                    <tr>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Protocollo%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_SMSAPP%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Data%>"/>&nbsp;<asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Incidente%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Comune%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CircoscrizioneL%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_QtaVeicoli%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_QtaFoto%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_OperatoreInt%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataCh%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_PresaInCa%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataArr%>"/></th>
                        <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Stato%>"/></th>
                    </tr>
                </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%#String.Format("~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc={0}&IDTraccia={1}", Eval("ID"),Eval("idNastro"))%>' ImageUrl="~/images/simboli/link.png" ToolTip="<%$ Resources:Common, ltl_VaiAllaPraticaDiTrasparenza%>" Text='<%#Eval("Numero")%>' Font-Bold="true" Target="_blank" />
                    </td>
                    <td><%#Eval("SMSAPP")%></td>
                    <td><%# Eval("DataCreazione")%></td>
                    <td><%# Eval("Comune")%></td>
                    <td><%# Eval("Circoscrizione")%></td>
                    <td><%# Eval("QtaVeicoli")%></td>
                    <td><%# Eval("QtaAllegati")%></td>
                    <td><%# Eval("CLO")%></td>
                    <td><%# Eval("OrarioChiamata")%></td>
                    <td></td>
                    <td><%# Eval("OrarioArrivo")%></td>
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

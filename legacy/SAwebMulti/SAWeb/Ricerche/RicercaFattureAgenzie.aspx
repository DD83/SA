<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RicercaFattureAgenzie.aspx.vb" Inherits="SAWeb.RicercaFattureAgenzie" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Agenzie Assicurative" StileCentrale="true">
     
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
            <ContentTemplate>

                <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer">
                    <table class="Modello">
                        <tr>
                            <td style="vertical-align:top">
                                <b>Registrazione</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>Data</td>
                                        <td>dal</td>
                                        <td>
                                            <Gec:GeTextBox ID="getxt_DataRegistrazioneDal" runat="server" TipoCampo="DataBreve" />
                                            al <Gec:GeTextBox ID="getxt_DataRegistrazioneAL" runat="server" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Targa</td>
                                        <td><Gec:GeTextBox ID="getxt_Targa" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Cognome</td>
                                        <td><Gec:GeTextBox ID="getxt_Cognome" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Numero Fattura</td>
                                        <%--<td>dal</td>--%>
                                        <td>
                                            <b>RT-</b><Gec:GeTextBox ID="txt_NumeroFattura" runat="server" TipoCampo="Testuale" Columns="5" />
                                            <%--al <Gec:GeTextBox ID="txt_NumeroFatturaAl" runat="server" TipoCampo="Intero" Columns="5" />--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Agenzia</td>
                                        <td>
                                            <Gec:GeDropDownList ID="ddl_Agenzia" runat="server" AppendDataBoundItems="true">
                                                <asp:ListItem Text="" Value="-1"></asp:ListItem>
                                            </Gec:GeDropDownList>
                                            
                                        </td>
                                    </tr>
                                </table>   
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align:right">
                                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png"/>
                            </td>
                        </tr>
                    </table>
                    <br />
                    
                </Gec:GeSezione>

                 <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">
                    <table runat="server" id="tbl_testa">
                        <tr>
                            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                            <td align="left"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                        </tr>
                    </table>
                    <br />
                    <asp:Repeater ID="rp_AgCliVeic" runat="server">
                        <HeaderTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <th>Stampe</th>
                                    <th>Veicolo</th>
                                    <th>Cognome<br />Nome</th>
                                    <th>Email</th>
                                    <th>Recapiti</th>
                                    <th>Nascita</th>
                                    <th>Residenza</th>
                                    <th>Codice Fiscale</th>
                                    <th>Registrazione</th>
                                    <th>Informazioni aggiuntive</th>
                                    <th>Agenzia</th>
                                </tr>
                            </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <Gec:GeHyperLink ID="hl_ApriModulo" runat="server" ImageUrl="~/images/simboli/document16x16.png" Text="Modulo Adesione" Target="_blank" NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}", SAApplication.Utility.Crypt.EncryptQueryString(Eval("idRisorsaModulo")))%>' />
                                    <div style="height:5px"></div>
                                    <Gec:GeHyperLink ID="hl_ApriFattura" runat="server" ImageUrl="~/images/simboli/document16x16.png" Text='<%#String.Format("Fattura: {0}", Eval("NumFattura").ToString)%>' Target="_blank" NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}",SAApplication.Utility.Crypt.EncryptQueryString(Eval("idRisorsaImmagine"))) %>' />
                                </td>
                                <td>
                                    <b>Targa:</b> <%#Eval("targa")%><br />
                                    <!-- <Gec:GeHyperLink ID="lnk_iter" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=SitEstAgCli&ID=" & Container.DataItem("idAgCliente") & "&IdVeicolo=" & Container.DataItem("IDAgVeicolo")%>' ImageUrl="~/images/simboli/link.png" ToolTip="Apri la scheda" Text='<%#Container.DataItem("Targa")%>' Font-Bold="true" Target="_self" Visible="true" /> -->
                                    <b>Marca:</b> <%#Eval("marca")%><br />
                                    <b>Modello:</b> <%#eval("modello")%><br />
                                    <b>Assicurazione:</b> <%#eval("Nominativo")%>
                                </td>
                                <td>
                                    <%#eval("Cognome")%><br />
                                    <%#Container.DataItem("Nome")%>
                                </td>
                                <td><%#eval("Email")%></td>
                                <td>
                                    <b>tel.</b> <%#eval("TelefonoFisso")%><br />
                                    <b>cell.</b> <%#eval("Cellulare")%>
                                </td>
                                <td>
                                    <b>data:</b> <%#Eval("DataNascita", "{0:d}")%><br />
                                    <b>luogo:</b > <%#eval("LuogoNascita")%>
                                </td>
                                <td>
                                    <b>luogo:</b> <%#eval("LuogoResidenza")%><br />
                                    <b>indirizzo:</b> <%#eval("IndirizzoResidenza")%>
                                </td>
                                <td><%#eval("CodFiscale")%></td>
                                <td><%#eval("DataRegistrazione", "{0:d}")%></td>
                                <td>
                                    <b>Soccorso stradale:</b><%#Eval("Soccorritore")%>
                                    <br />
                                    <b>Altri servizi:</b><%#Eval("AltriServizi")%>
                                </td>
                                <td><%#String.Format("{0}<br/>id: {1}", Eval("NominativoAgenzia"), Eval("IdUtenteAgente"))%></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                     
                    
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>
</asp:content>
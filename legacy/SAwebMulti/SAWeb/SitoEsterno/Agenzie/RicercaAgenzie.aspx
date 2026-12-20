<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master"  CodeBehind="RicercaAgenzie.aspx.vb" Inherits="SAWeb.RicercaAgenzie" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Agenzie Assicurative" StileCentrale="true">
        <Gec:GeSezione ID="Sez_Documenti" runat="server" Descrizione="Documenti generali" UpdatePanelID="RepeaterContainer">
                  
            <gec:GeHyperLink ID="HyperLink1" runat="server" Text="Condizioni Generali" imageurl="~/images/simboli/document32x32.png" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/CondizioniGenerali.pdf" />
            &nbsp;&nbsp;
            <gec:GeHyperLink ID="HyperLink2" runat="server" Text="Informativa Privacy" imageurl="~/images/simboli/document32x32.png" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/InformativaPrivacy.pdf" />
                  
        </Gec:GeSezione>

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
                                        <td>
                                            dal <Gec:GeTextBox ID="getxt_DataRegistrazioneDal" runat="server" TipoCampo="DataBreve" />
                                            al <Gec:GeTextBox ID="getxt_DataRegistrazioneAL" runat="server" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Targa</td>
                                        <td><Gec:GeTextBox ID="getxt_Targa" runat="server" /></td>
                                    </tr>
                                    <tr>
                                        <td>Cognome</td>
                                        <td><Gec:GeTextBox ID="getxt_Cognome" runat="server" /></td>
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
                                </tr>
                            </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <Gec:GeHyperLink ID="hl_ApriModulo" runat="server" ImageUrl="~/images/simboli/document16x16.png" Text="Modulo Adesione" Target="_blank" NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}", SAApplication.Utility.Crypt.EncryptQueryString(Eval("idRisorsaModulo")))%>' />
                                    <div style="height:5px"></div>
                                    <Gec:GeHyperLink ID="hl_ApriFattura" runat="server" ImageUrl="~/images/simboli/document16x16.png" Text="Fattura" Target="_blank" NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}",SAApplication.Utility.Crypt.EncryptQueryString(Eval("idRisorsaImmagine"))) %>' />
                                </td>
                                <td>
                                    <b>Targa:</b> <%#Eval("marca")%><br />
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
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                     
                     <br />
                    <hr />
                    <b>Pre-Registrazioni</b>
                    <hr />
                    <asp:Repeater ID="rp_AgCliVeicPreReg" runat="server">
                        <HeaderTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <th>Azioni</th>
                                    <th>Veicolo</th>
                                    <th>Cognome<br />Nome</th>
                                    <th>Email</th>
                                    <th>Recapiti</th>
                                    <th>Nascita</th>
                                    <th>Residenza</th>
                                    <th>Codice Fiscale</th>
                                    <th>Registrazione</th>
                                    <th>Informazioni aggiuntive</th>
                                </tr>
                            </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <Gec:Gehyperlink ID="hl_VaiStep1" runat="server" Text="Apri" ImageUrl="~/images/simboli/document16x16.png" Target="_blank" ToolTip="Apri" NavigateUrl='<%# "~/SitoEsterno/Agenzie/AgCliente.aspx?CodFun=SitEstAgNewCli&idAgCli=" & SAApplication.Utility.Crypt.EncryptQueryString(Container.DataItem("idAgCliente")) & "&IdAgVeic=" & SAApplication.Utility.Crypt.EncryptQueryString(Container.DataItem("IDAgVeicolo"))%>'/>
                                </td>
                                <td>
                                    <b>Targa:</b> <%#Eval("marca")%><br />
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
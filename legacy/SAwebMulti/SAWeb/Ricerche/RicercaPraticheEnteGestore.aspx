<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaPraticheEnteGestore.aspx.vb" Inherits="SAWeb.RicercaPraticheEnteGestore" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Centrale Operativa" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="RepeaterContainer">
    <ContentTemplate>
        <Gec:GeSezione ID="Sez_Pulsanti" Descrizione="Ricerca" runat="server" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Sinistro</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td colspan="5">Stato&nbsp;<Gec:GeDropDownList ID="geaddl_StatoPratica" CampoDB="IDStato" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Data Sinistro</td>
                                <td>dal</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataSinistroDal" CampoDB="DataCreazioneDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataSinistroAL" CampoDB="DataCreazioneAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td>Data Chiusura</td>
                                <td>dal</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataChiusuraDal" CampoDB="DataChiusuraDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td style="white-space:nowrap"><Gec:GeTextBox ID="getxt_DataChiusuraAl" CampoDB="DataChiusuraAl" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                        </table>             
                        <br />
                        <b>Localizzazione</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Regione</td>
                                <td><Gec:GeTextBox ID="getxt_regione" CampoDB="Regione" runat="server"/></td>
                                <td>Provincia</td>
                                <td><Gec:GeTextBox ID="getxt_provincia" CampoDB="Provincia" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Comune</td>
                                <td><Gec:GeTextBox ID="getxt_comune" CampoDB="Comune" runat="server"/></td>
                                <td>Circ.ne</td>
                                <td><Gec:GeTextBox ID="getxt_circoscrizione" CampoDB="Circoscrizione" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Gestore</td>
                                <td colspan="3"><Gec:GeTextBox ID="getxt_gestore"  CampoDB="Enti" SolaLettura="true"  runat="server"/>
                                <Gec:GeHidden ID="hf_IDEnte" SolaLettura="true" CampoDB="IDEnte" runat="server"/>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align:top">
                        <b>Veicoli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Con Veicoli</td>
                                <td><Gec:GeSiNoForse ID="chk_ConVeicoli" CampoDB="ConVeicoli" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Targa</td>
                                <td><Gec:GeTextBox ID="txt_targa" CampoDB="Targa" runat="server" Columns="8" /></td>
                            </tr>
                            <tr>
                                <td>Telaio</td>
                                <td><Gec:GeTextBox ID="txt_telaio" CampoDB="Telaio" runat="server" Columns="8" /></td>
                            </tr>
                            <tr>
                                <td>SIC</td>
                                <td><Gec:GeSiNoForse ID="chk_SIC" CampoDB="SIC" runat="server" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>
            <asp:Button ID="btn_fake" runat="server" OnClick="RicercaPratica" style="display:none" />
            

        </Gec:GeSezione>

        <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">

            <table style="width:100%" runat="server" id="tbl_testa">
                <tr>
                    <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                    <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                </tr>
            </table>

           <asp:Repeater ID="rp_Pratica" runat="server">
            <HeaderTemplate>

                <table class="Tabella1">
                <tr>
                    <th>Numero pratica</th>
                    <th>Data Sinistro</th>
                    <th>Data Chiusura Sinistro</th>
                    <th>Gestore</th>
                    <th>Comune</th>
                    <th>Circoscrizione</th>
                    <th>Stato Pratica</th>
                    <th>Veicoli</th>
                </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td rowspan='<%# Eval("QtaCLO")%>'>
                        <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" &Eval("ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Eval("Numero")%>' Font-Bold="true" />
                    </td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("DataCreazione")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("DataChiusura")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Ente.Persona.Denominazione")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Zona.Comune")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Zona.Circoscrizione")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("Stato")%></td>
                    <td rowspan='<%#Eval("QtaCLO")%>'><%# Eval("QtaVeicoli")%></td>
                    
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

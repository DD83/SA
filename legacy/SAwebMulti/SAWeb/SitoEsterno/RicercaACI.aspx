<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaACI.aspx.vb" Inherits="SAWeb.RicercaACI" %>
<%@ Register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<%-- <asp:UpdatePanel runat="server" ID="ep_Messaggi">
        <ContentTemplate>
        
<Gec:GePannello runat="server" ID="pnl_Messaggi" Titolo="Messaggi" StileCentrale="true">
     <table>
        <tr>
            <td><asp:Image runat="server" id="img_messaggio" /></td>
            <td><asp:linkbutton runat="server" id="cmd_messaggio" Font-Bold="true" /></td>
        </tr>
     </table>
</Gec:GePannello>
</ContentTemplate>
</asp:UpdatePanel>--%>

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Rapporti di Servizio" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="UpdatePanel1">
    <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="UpdatePanel1">
        <table class="Modello">
        <tr>
            <td style="vertical-align:top">
                <b>Sinistro</b><br />
                <table class="ModelloInModelloBordo">
                    <tr>
                        <td>Protocollo</td>
                        <td><Gec:GeTextBox ID="txt_numero" runat="server" TipoCampo="Testuale" /></td>
                        <td>Data Sinistro</td>
                        <td>dal</td>
                        <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                        <td>al</td>
                        <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                    </tr>
                    <tr>
                        
                        <td>Stato</td>
                        <td><Gec:GeDropDownList ID="ddl_StatoPratica" CampoDB="IDStatoDocumento" runat="server" /></td>
                        <td>Stato amministrativo</td>
                        <td></td>
                        <td colspan="3"><Gec:GeDropDownList ID="ddl_StatoAmministrativo" CampoDB="IDStatoAmministrativo" runat="server" /></td>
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
                                <td><Gec:GeTextBox ID="txt_Targa" runat="server" TipoCampo="Testuale" Columns="8" /></td>
                            </tr>
                        </table>
            </td>
        </tr>
    </table>
    <br />
    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>
       <table style="width:100%" runat="server" id="tbl_testa">
        <tr>
            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
        </tr>
        </table>
    </Gec:GeSezione>
        <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IdDatiDocumento" Caption="Lista pratiche" CaptionWrap="false" PageSize="100" AllowPaging="true"  >
                        <Columns>
                            <asp:TemplateField headertext="Numero pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/SitoEsterno/MascheraSinistroEnte.aspx?CodFun=SinEnti&IdDatiDoc=" & Container.DataItem("IDDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Sinistro">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataSinistro" runat="server" Text='<%#Eval("DataSinistro")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Comune">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Comune" runat="server" Text='<%#Eval("Comune")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Indirizzo incidente">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IndirizzoIncidente" runat="server" Text='<%#Eval("IndirizzoIncidente")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Corpo Intervenuto<br />(Chiamante)">
                               <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Chiamante" runat="server" Text='<%#Eval("Chiamante")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Veicoli">
                               <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Veicoli" runat="server" Text='<%#Eval("Veicoli")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Stato Pratica">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_StatoPratica" runat="server" Text='<%#Eval("StatoPratica")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Acquisizione Foto">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataAcquisizioneFoto" runat="server" Text='<%#Eval("DataAcquisizioneFoto")%>' TipoCampo="DataEstesa" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Acquisizione mdulo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataAcquisizioneFoto" runat="server" Text='<%#Eval("DataAcquisizioneVerbale")%>' TipoCampo="DataEstesa" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Stato amministrativo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_StatoAmministrativo" runat="server" Text='<%#Eval("StatoAmministrativo")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Dettaglio stato amministrativo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DettaglioStatoAmministrativo" runat="server" Text='<%#Eval("DettaglioStatoAmministrativo")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>

       </ContentTemplate>
       </asp:UpdatePanel>
</Gec:GePannello>
</asp:Content>

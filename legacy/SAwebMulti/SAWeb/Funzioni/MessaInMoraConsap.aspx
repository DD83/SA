<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="MessaInMoraConsap.aspx.vb"
    Inherits="SAWeb.MessaInMoraConsap" %>

<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager"
    TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="Proforma" StileCentrale="true">
        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>
                <table>
                    <tr>
                        <td valign="top">
                            <Gec:GeSezione ID="GeSezione3" Descrizione="Dati pratica e proforma" runat="server"
                                UpdatePanelID="up_generale">
                                <table class="Modello">
                                    <tr>
                                        <td style="text-align: justify">
                                            <b>Numero pratica</b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_NumeroPratica" CampoDB="Proforma.Pratica.Numero" />
                                        </td>
                                        <td>
                                            <b>Data Sinistro</b>
                                        </td>
                                        <td colspan="3">
                                            <Gec:GeLabel runat="server" ID="lbl_DataSinistro" TipoCampo="DataBreve" CampoDB="Proforma.Pratica.DataCreazione" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>Numero proforma</b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_NumeroProforma"  CampoDB="Proforma.Numero" />
                                        </td>
                                        <td>
                                            <b>Data proforma</b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_DataProforma" TipoCampo="DataBreve" CampoDB="Proforma.DataDocumento" />
                                        </td>
                                        <td>
                                            <b>Stato proforma</b>
                                        </td>
                                        <td>
                                            <Gec:GeLabel runat="server" ID="lbl_StatoProforma" CampoDB="Proforma.Stato" />
                                        </td>
                                    </tr>
                                </table>
                            </Gec:GeSezione>
                            <Gec:GeSezione ID="GeSezione1" Descrizione="Veicoli coinvolti" runat="server" >
                                <asp:Repeater ID="rp_Veicoli" runat="server">
                                    <HeaderTemplate>
                                        <table class="Tabella1">
                                            <tr>
                                                <th>
                                                    R.C.
                                                </th>
                                                <th>
                                                    CONSAP
                                                </th>
                                                <th>
                                                    Targa
                                                </th>
                                                <th>
                                                    Assicurazione
                                                </th>
                                                <th>
                                                    Polizza
                                                </th>
                                                <th>
                                                    Sinistro
                                                </th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <Gec:GeCheckBox ID="chk_RC" runat="server" Checked='<%#Eval("ResponsabileCivile")%>' SolaLettura="true" />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_CONSAP" runat="server" Text='<%#Eval("CONSAP")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Targa" runat="server" Text='<%#Eval("Targa")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("Assicurazione.Persona.Denominazione")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Polizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' />
                                            </td>
                                            <td>
                                                <Gec:GeLabel ID="lbl_Sinistro" runat="server" Text='<%#Eval("NumeroSinistro")%>' />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </Gec:GeSezione>
                            <Gec:GeSezione ID="GeSezione2" Descrizione="Parametri della messa in mora" runat="server"
                                Height="100%" >

                                Ipotesi di risarcimento <Gec:GeDropDownList runat="server" ID="ddl_Ipotesi" CampoDB="IDIpotesiRisarcimento" AutoPostBack="true" />
                                <br />
                                <br />
                                Oggetto della messa in mora
                                <br />
                                <Gec:GeHtmlEditor  runat="server" ID="txt_OggettoMessaInMora" TextMode="MultiLine" Columns="80" Height="120px"  />
                                <br />
                                <br />
                                Testo da inserire nella messa in mora
                                <br />
                                <Gec:GeHtmlEditor  runat="server" ID="txt_testoMessaInMora" TextMode="MultiLine" Columns="80" Height="350px"  />
                                <br />
                                <br />
                                Indicare il numero di giorni oltrepassati i quali la pratica sarà risollecitata <Gec:GeTextBox runat="server" ID="txt_GiorniSollecito" TipoCampo="Intero" Columns="5"  />
                                 <br />
                                <br />
                                <table>
                                    <tr>
                                        <td>
                                            <Gec:GeLinkButton runat="server" ID="cmd_GeneraStampa" Text="Genera la stampa della messa in mora"
                                                ImageUrl="~/images/master/bottoni/Stampa.png" />
                                        </td>
                                        <td rowspan="3">
                                            <Gec:GeRisorsaManager runat="server" ID="grm_file" SolaLettura="true" Apribile="true"
                                                MostraLinkTestuale="true" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <Gec:GeLinkButton runat="server" ID="cmd_InviaMessaInMora" Text="Accoda la messa in mora per l'invio tramite PEC" Visible="false"
                                                ImageUrl="~/images/simboli/PEC.png" />
                                        </td>
                                    </tr>

                                </table>
                            </Gec:GeSezione>
                        </td>
                        <td valign="top">
                            <Gec:GeSezione ID="FascicoloAllegati" Descrizione="File Collegati" runat="server"
                                >
                                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Selezione" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <Gec:GeCheckBox runat="server" ID="chk_sel" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Allegato" ItemStyle-VerticalAlign="Top">
                                            <ItemTemplate>
                                                <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nota">
                                            <ItemTemplate>
                                                <Gec:GeLabel ID="lbl_Nota" runat="server" Text='<%# Eval("Descrizione")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </Gec:GeGridView>
                            </Gec:GeSezione>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>
</asp:Content>

<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaSpedizioniPEC.aspx.vb" Inherits="SAWeb.RicercaSpedizioniPEC" MasterPageFile="~/MasterPage.Master"  %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca spedizioni proforme tramite PEC" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione">
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Data proforma</b><br />
                        <table class="Modello">
                        <tr>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DataProformaDal" runat="server" TipoCampo="DataBreve"/></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_DataProformaAL" runat="server" TipoCampo="DataBreve"/></td>
                            </tr>
                        <tr>
                                <td colspan="3"><b>Numero proforma</b></td>
                                <td><Gec:GeTextBox ID="txt_numeroProforma" runat="server" Columns="12"/></td>
                            </tr>
                              <tr>
                                <td colspan="3"><b>Stato proforma</b></td>
                                <td><Gec:GeDropDownList ID="ddl_Stato" runat="server" /></td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align:top">
                        <b>Data spedizione</b><br />
                        <table class="Modello">
                        <tr>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DataSpedizioneDal" runat="server" TipoCampo="DataBreve"/></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_DataSpedizioneAl" runat="server" TipoCampo="DataBreve"/></td>
                            </tr>

                        </table>
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
            <asp:UpdatePanel ID="up_Comandi" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottoni" class="Bottoni">
                        <li><Gec:GeLinkButton id="cmd_cerca" runat="server" Text="Cerca" ImageUrl="~/images/simboli/search.png" SingoloClickContainer="ul_Bottoni" /></li>
                        <li><Gec:GeLinkButton id="cmd_exportSuExcel" runat="server" Text="Export dettagli su Excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="up_excel" /></li>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_cerca" />
                    <asp:PostBackTrigger ControlID="cmd_exportSuExcel" />
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>
        <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Risultati della ricerca">
                    <Gec:GeGridView runat="server" ID="gv_Proforme" AllowPaging="true" PageSize="100" AutoGenerateColumns="false" Caption="Proforme scadute">
                        <Columns>
                            <asp:TemplateField HeaderText="Numero Proforma">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" Text='<%#eval("NumeroProforma") %>' ToolTip="Vai alla proforma" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data Proforma" DataField="DataProforma" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Stato" DataField="StatoProforma" />
                            <asp:TemplateField HeaderText="Numero Pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink3" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" Text='<%#Eval("NumeroPratica")%>' ToolTip="Vai alla Pratica" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data Sinistro" DataField="DataSinistro" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Data Spedizione" DataField="DataSpedizione" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Data Acquisizione Ricevuta" DataField="DataAcquisizioneRicevuta" DataFormatString="{0:d}" />

                <asp:TemplateField HeaderText="Ricevuta" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                    <Gec:GeLabel ID="lbl_IDRisorsaImmagine" runat="server" Text='<%#Eval("IDRisorsaImmagine")%>' Visible="false" />
                        <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="false" VisualizzaCome="Miniatura" />
                    </ItemTemplate>
                </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:content>
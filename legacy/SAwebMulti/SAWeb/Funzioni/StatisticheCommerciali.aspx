<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheCommerciali.aspx.vb" Inherits="SAWeb.StatisticheCommerciali" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Resoconto chiamate commerciali" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="upd_ricerca">
          <asp:UpdatePanel runat="server" id="upd_ricerca">
                <ContentTemplate>
                    <table>
                        <tr>
                            <td>Dalla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                            <td>Alla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>Regione</td>
                            <td><Gec:GeDropDownList ID="ddl_Regione" runat="server" AutoPostBack="true" /></td>
                            <td>Commerciale</td>
                            <td><asp:TextBox ID="txt_commerciale" runat="server" Columns="50"/></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td colspan="4"></td>
                            <td><Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" /></td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>

        <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Risultati" UpdatePanelID="up_Risultati">
            <asp:UpdatePanel runat="server" id="up_Risultati">
                <ContentTemplate>
                    <table cellpadding="2">
                        <tr>
                            <td valign="top">
                                <Gec:GeGridView runat="server" ID="gv_Commerciali" AllowPaging="false" DataKeyNames="IDFornitore" AutoGenerateColumns="false" Caption="Commerciali">
                                    <Columns>
                                        <asp:CommandField SelectImageUrl="~/images/simboli/view_16x16.png" ShowSelectButton="True" buttontype="Image" ControlStyle-BorderStyle="None" />
                                        <asp:BoundField DataField="Commerciale" HeaderText="Commerciale" />
                                        <asp:BoundField DataField="TotalePratiche" HeaderText="Totale Pratiche" />
                                        <asp:ButtonField ButtonType="Image" ImageUrl="~/images/master/bottoni/stampa.png" CommandName="Stampa" ControlStyle-BorderStyle="None" />
                                    </Columns>
                                </Gec:GeGridView>
                            </td>
                            <td valign="top">
                                <Gec:GeGridView runat="server" ID="gv_DettaglioCommerciale" AllowPaging="false" DataKeyNames="IDProvincia" AutoGenerateColumns="false" Caption="Dettaglio">
                                    <Columns>
                                        <asp:CommandField SelectImageUrl="~/images/simboli/view_16x16.png" ShowSelectButton="True" buttontype="Image" ControlStyle-BorderStyle="None" />
                                        <asp:BoundField DataField="Provincia" HeaderText="Provincia" />
                                        <asp:BoundField DataField="Totale" HeaderText="Totale" />
                                        <asp:BoundField DataField="ConVeicoli" HeaderText="Con Veicoli" />
                                        <asp:BoundField DataField="SenzaVeicoli" HeaderText="Senza Veicoli" />
                                        <asp:BoundField DataField="PraticheAnnullate" HeaderText="Pratiche Annullate" />
                                        <asp:ButtonField ButtonType="Image" ImageUrl="~/images/master/bottoni/stampa.png" CommandName="Stampa" ControlStyle-BorderStyle="None" />
                                    </Columns>
                                </Gec:GeGridView>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <Gec:GeGridView runat="server" ID="gv_DettaglioPratiche" AllowPaging="true" AutoGenerateColumns="false" PageSize="20" Caption="Pratiche">
                        <Columns>
                            <asp:TemplateField headertext="Numero" ItemStyle-Wrap="false">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="dataSinistro" HeaderText="Data Sinistro" />
                            <asp:BoundField DataField="StatoPratica" HeaderText="Stato" />
                            <asp:BoundField DataField="CLO" HeaderText="CLO" />
                            <asp:BoundField DataField="DataChiamata" HeaderText="Invio CLO" />
                            <asp:BoundField DataField="DataArrivo" HeaderText="Arrivo CLO" />
                            <asp:BoundField DataField="Comune" HeaderText="Comune" />
                            <asp:BoundField DataField="Luogo" HeaderText="Luogo" />
                            <asp:BoundField DataField="Gestore" HeaderText="Gestore" />
                            <asp:BoundField DataField="Veicoli" HeaderText="Veicoli" />
                        </Columns>
                    </Gec:GeGridView>
                    
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello> 
</asp:content>

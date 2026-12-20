<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheConsultazioni.aspx.vb" Inherits="SAWeb.StatisticheConsultazioni" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Resoconto Consultazioni" StileCentrale="true">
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
                            <td>Tipologia</td>
                            <td><Gec:GeDropDownList ID="ddl_Tipologia" runat="server" AutoPostBack="false"  >
                                <asp:ListItem Value="" Selected="True" />
                                <asp:ListItem Value="Assi">Assicurazioni</asp:ListItem>
                                <asp:ListItem Value="Ente">Enti Gestori</asp:ListItem>
                                <asp:ListItem Value="Com">Commerciali</asp:ListItem>
                                <asp:ListItem Value="Corpo">Corpi intervenuti</asp:ListItem>
                                <asp:ListItem Value="Op">Operatori centrale</asp:ListItem>
                            </Gec:GeDropDownList>

                            </td>
                            <td>Nominativo</td>
                            <td><asp:TextBox ID="txt_Nominativo" runat="server" Columns="50"/></td>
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
                                <Gec:GeGridView runat="server" ID="gv_Riepilogo" AllowPaging="true" DataKeyNames="Chiave" AutoGenerateColumns="false" Caption="Riepilogo"  PageSize="15" >
                                    <Columns>
                                        <asp:CommandField SelectImageUrl="~/images/simboli/view_16x16.png" ShowSelectButton="True" buttontype="Image" ControlStyle-BorderStyle="None" />
                                        <asp:BoundField DataField="Nominativo" HeaderText="Nominativo" />
                                        <asp:BoundField DataField="Oggetto" HeaderText="Documento" />
                                        <asp:BoundField DataField="Visite" HeaderText="Visite" />
                                        <asp:ButtonField ButtonType="Image" ImageUrl="~/images/master/bottoni/stampa.png" CommandName="Stampa" ControlStyle-BorderStyle="None" />
                                    </Columns>
                                </Gec:GeGridView>
                            </td>
                            <td valign="top">
                                <Gec:GeGridView runat="server" ID="gv_Dettaglio" AllowPaging="true" AutoGenerateColumns="false" Caption="Documenti visionati" PageSize="25" >
                                    <Columns>
                                        <asp:TemplateField headertext="Numero">
                                            <ItemTemplate>
                                                <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("Id") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai al documento" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Anno" HeaderText="Anno" />
                                        <asp:BoundField DataField="Oggetto" HeaderText="Documento visionato" />
                                        <asp:BoundField DataField="DataDocumento" HeaderText="Data documento" DataFormatString="{0:d}" />
                                        <asp:BoundField DataField="Data" HeaderText="Data visita" />
                                        <asp:BoundField DataField="IndirizzoIP" HeaderText="Indirizzo IP" />
                                    </Columns>
                                </Gec:GeGridView>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello> 
</asp:content>

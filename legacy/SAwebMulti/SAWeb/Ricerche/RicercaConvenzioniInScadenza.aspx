<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaConvenzioniInScadenza.aspx.vb" Inherits="SAWeb.RicercaConvenzioniInScadenza" MasterPageFile="~/MasterPage.Master"  %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Proforme" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="RepeaterContainer">
               <ContentTemplate>
                    <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer" DefaultButton="btn_fake">
                        <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" Visible="true" OnClick="RicercaConvenzioniInScadenza" style="float:right"/>
                        <asp:Button ID="btn_fake" runat="server" OnClick="RicercaConvenzioniInScadenza" style="display:none" />
                </Gec:GeSezione>

                <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">
                    
                    <table style="width:100%" runat="server" id="tbl_testa">
                        <tr>
                            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
                            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
                        </tr>
                    </table>
                    <br />

                    <Gec:GeGridView runat="server" ID="gv_Convenzioni" AllowPaging="true" PageSize="200" AutoGenerateColumns="false" Caption="Convenzioni in scadenza">
                        <Columns>
                            <asp:TemplateField HeaderText="Ente gestore">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink3" runat="server" NavigateUrl='<%# "~/OggettiAnagrafica/Fornitori.aspx?CodFun=ModEnte&ID=" & Container.DataItem("IdFornitore") %>' ImageUrl="~/images/simboli/link.png" Text='<%#eval("Nominativo") %>' ToolTip="Vai alla scheda dell'ente gestore" Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Data convenzione" DataField="DataConvenzione" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Durata" DataField="DurataConvenzione" />
                            <asp:BoundField HeaderText="Prima scadenza" DataField="PrimaScadenza" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Data rinnovo" DataField="DataRinnovo" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="Ultima scadenza" DataField="UltimaScadenza" DataFormatString="{0:d}" />
                            <asp:BoundField HeaderText="CIG" DataField="CIG" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="Img_Scaduta" ImageUrl="~/images/simboli/attenzione1_16x16.png" ToolTip="Convenzione scaduta!" visible='<%#iif(cbool(Container.DataItem("Scaduta")),"True","False")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>

</asp:content>

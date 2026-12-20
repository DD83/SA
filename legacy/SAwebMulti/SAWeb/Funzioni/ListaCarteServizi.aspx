<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ListaCarteServizi.aspx.vb" Inherits="SAWeb.ListaCarteServizi" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Lista Carte Servizi" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="upd_ricerca">
          <asp:UpdatePanel runat="server" id="upd_ricerca">
                <ContentTemplate>
                    <table>
                        <tr>
                            <td>Dalla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                            <td>Alla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                            <td><Gec:GeCheckBox runat="server" ID="chk_PartiteAperte" Checked="true" Text="Mostra solo partite aperte" /> </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>Nominativo</td>
                            <td colspan="4">
                                    <Gec:GeAutoCompleter ID="AUT_Agenzia" runat="server" 
                                        ServiceMethod="GetFornitoriTipo" 
                                        OnValoreSettato="SetItemCompleter"
                                        ContextKey="Agenzia" 
                                        CampoDB="ID" 
                                        Columns="70" />
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td colspan="5"></td>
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
                                <Gec:GeGridView runat="server" ID="gv_Riepilogo" AllowPaging="true" DataKeyNames="IDDatiDocPagamento" AutoGenerateColumns="false" Caption="Riepilogo"  PageSize="35" >
                                    <Columns>
                                        <%--<asp:CommandField SelectImageUrl="~/images/simboli/view_16x16.png" ShowSelectButton="True" buttontype="Image" ControlStyle-BorderStyle="None" />--%>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/Funzioni/GestioneCartaServizi.aspx?CodFun=GestCartServ&IdDatiDoc=" & Container.DataItem("IDDatiDocPagamento")%>' ImageUrl="~/images/simboli/view_16x16.png" Text='' ToolTip="Gestisci il dettaglio" Font-Bold="true" Target="_blank" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="idUtenteAgente" HeaderText="ID" />
                                        <asp:BoundField DataField="Agenzia" HeaderText="Agenzia" />
                                        <asp:BoundField DataField="FatturatoClienti" HeaderText="Fatturato ai Clienti" />
                                        <asp:BoundField DataField="ProvvigioneAgente" HeaderText="Provvigione agenzia" DataFormatString="{0:n}" />
                                        <asp:BoundField DataField="CompetenzaSA" HeaderText="Competenza SA" DataFormatString="{0:n}" />
                                        <asp:BoundField DataField="FatturatoAgenzia" HeaderText="Fatturato da agenzia" DataFormatString="{0:n}" />
                                        <asp:BoundField DataField="BonificatoAgenzia" HeaderText="Bonificato da agenzia" DataFormatString="{0:n}" />
                                        <asp:BoundField DataField="FattureDaRicevere" HeaderText="Fatture da ricevere" DataFormatString="{0:n}" />
                                        <asp:BoundField DataField="ResiduoDaIncassare" HeaderText="Residuo da incassare" DataFormatString="{0:n}" />
                                        <asp:TemplateField HeaderText="Allegato" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                           
                                                    <asp:HyperLink id="hl_IdRisorsaImmagine" runat="server" CssClass="previewPopup" Target="_blank" Text="&nbsp;Allegato"
                                                    ImageUrl="~/images/tipifile/pdf.png"   
                                                    NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}&Vis=0&L=400&A=400", SAApplication.Utility.Crypt.EncryptQueryString(Eval("IDRisorsaImmagine")))%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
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

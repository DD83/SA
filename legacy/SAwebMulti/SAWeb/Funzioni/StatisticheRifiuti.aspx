<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticheRifiuti.aspx.vb" Inherits="SAWeb.StatisticheRifiuti" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Statistiche rifiuti" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="upd_ricerca">
          <asp:UpdatePanel runat="server" id="upd_ricerca">
                <ContentTemplate>
                    <table>
                        <tr>
                            <td>Dalla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                            <td>Alla data:</td>
                            <td><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>

                        </tr>
                        <tr>
                            <td>C.L.O.</td>
                            <td colspan="3" >
                                <Gec:GeAutoCompleter runat="server"
                                ID="AUT_CLO" 
                                ServiceMethod="GetFornitoriTipo" 
                                ContextKey="CLO"
                                OnValoreSettato="SetItemCompleter"
                                CampoDB="ID" 
                                Text='<%#Eval("Nominativo")%>'
                                ValoreDB='<%#Eval("ID")%>'
                                Columns="50"
                                />
                            </td>
                         </tr>
                        <tr>
                            <td>Fornitori esterni</td>
                            <td colspan="3" >
                                <Gec:GeAutoCompleter runat="server"
                                ID="AUT_FE" 
                                ServiceMethod="GetFornitoriTipo" 
                                ContextKey="Fe"
                                OnValoreSettato="SetItemCompleter"
                                CampoDB="ID" 
                                Text='<%#Eval("Nominativo")%>'
                                ValoreDB='<%#Eval("ID")%>'
                                Columns="50"
                                />
                            </td>
                         </tr>
                         <tr>
                            <td>Gestore</td>
                            <td colspan="3">
                                <Gec:GeAutoCompleter runat="server"
                                ID="AUT_Gestore" 
                                ServiceMethod="GetFornitoriTipo" 
                                ContextKey="Enti"
                                OnValoreSettato="SetItemCompleter"
                                EnableCaching="False"
                                CampoDB="ID" 
                                Text='<%#Eval("Nominativo")%>'
                                ValoreDB='<%#Eval("ID")%>'
                                Columns="50"
                                />
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>

        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi" UpdatePanelID="up_Comandi">
            <asp:UpdatePanel ID="up_Comandi" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottoni" class="Bottoni">
                    <li><Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" /></li>
                        <li><Gec:GeLinkButton id="cmd_stampa" Visible="false" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                        <li><Gec:GeLinkButton id="cmd_exportSuExcel" Visible="false" runat="server" Text="Export dettagli su Excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="up_excel" /></li>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_stampa" />
                     <asp:PostBackTrigger ControlID="cmd_exportSuExcel" />
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>

        <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Risultati della ricerca" UpdatePanelID="up_Risultati">
            <asp:UpdatePanel runat="server" id="up_Risultati">
                <ContentTemplate>
                    <table cellpadding="2">
                        <tr>
                            <td valign="top">
                                <Gec:GeGridView runat="server" ID="gv_Fornitori" AllowPaging="true" DataKeyNames="IDFornitore" AutoGenerateColumns="false" Caption="CLO - Fornitori esterni" PageSize="10">
                                    <Columns>
                                        <asp:CommandField SelectImageUrl="~/images/simboli/view_16x16.png" ShowSelectButton="True" buttontype="Image" ControlStyle-BorderStyle="None" />
                                        <asp:BoundField DataField="Fornitore" HeaderText="Nominativo" />
                                        <asp:BoundField DataField="TotalePratiche" HeaderText="Totale Pratiche" />
                                        <asp:BoundField DataField="15.02.02" HeaderText="15.02.02*" />
                                        <asp:BoundField DataField="15.02.03" HeaderText="15.02.03" />
                                        <asp:BoundField DataField="16.03.03" HeaderText="16.03.03*" />
                                        <asp:BoundField DataField="16.03.04" HeaderText="16.03.04" />
                                        <asp:BoundField DataField="16.10.01" HeaderText="16.10.01*" />
                                        <asp:BoundField DataField="16.10.02" HeaderText="16.10.02" />
                                        <asp:BoundField DataField="Altro" HeaderText="Altro" />
                             <%--           <asp:ButtonField ButtonType="Image" ImageUrl="~/images/master/bottoni/stampa.png" CommandName="Stampa" ControlStyle-BorderStyle="None" />--%>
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
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Gestore">
                                <ItemTemplate>
                                    <%#Container.DataItem("Gestore")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Sinistro">
                                <ItemTemplate>
                                    <%#Container.DataItem("DataSinistro")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Comune">
                                <ItemTemplate>
                                    <%#Container.DataItem("Comune")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField headertext="Luogo">
                                <ItemTemplate>
                                    <%#Container.DataItem("Luogo")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Codice Rifiuto">
                                <ItemTemplate>
                                    <%#Container.DataItem("CodiceRifiuto")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Kg Caricati">
                                <ItemTemplate>
                                    <%#Container.DataItem("KgCaricoRifiuto")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                       </Columns>
                    </Gec:GeGridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello> 
</asp:content>

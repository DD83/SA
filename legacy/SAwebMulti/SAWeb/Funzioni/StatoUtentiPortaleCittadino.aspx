<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="StatoUtentiPortaleCittadino.aspx.vb" Inherits="SAWeb.StatoUtentiPortaleCittadino" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Ricerca Carte Servizi" StileCentrale="true">
        <asp:UpdatePanel ID="UPdatepRicerca" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" UpdatePanelID="UPdatepRicerca">
                    <table>
                        <tr>
                            <td>Nominativo</td>
                            <td><Gec:GeTextBox runat="server" id="txt_Nominativo" TipoCampo="Testuale" /></td>
                            <td>Targa</td>
                            <td><Gec:GeTextBox runat="server" id="txt_Targa" TipoCampo="Testuale" /></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td colspan="4"></td>
                            <td style="text-align:right"><Gec:GeLinkButton id="cmd_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" /></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <Gec:GeSezione runat="server" ID="Sez_Lista" Descrizione="Risultati">
            <asp:UpdatePanel ID="Up_Pnl" runat="server" >
                <ContentTemplate>
                        <Gec:GeGridView ID="dg_UtentiPortale" runat="server" AutoGenerateColumns="False" ShowHeader="True" CaptionWrap="false" AllowPaging="true" PageSize="15">
                            <Columns>
                                <asp:TemplateField headertext="Nominativo">
                                    <ItemTemplate>
                                        <b><%#Eval("Cognome")%>&nbsp;<%#Eval("Nome")%></b><br />
                                        Nato/a a: <%#Eval("LuogoNascita")%><br />
                                        il: <%#Eval("DataNascita","{0:dd/MM/yyyy}")%>
                                    </itemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField headertext="Recapiti">
                                    <ItemTemplate>
                                        <%#Eval("TelefonoFisso")%><br />
                                        <%#Eval("Cellulare")%><br />
                                        <%#Eval("Email")%>
                                    </itemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField headertext="Residenza">
                                    <ItemTemplate>
                                        Luogo: <%#Eval("LuogoResidenza")%><br />
                                        Indirizzo: <%#Eval("IndirizzoResidenza")%>
                                    </itemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField headertext="Informazioni" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            Soccorso Stradale: <%#Eval("Soccorritore")%><br />
                                            Altri Servizi: <%#Eval("AltriServizi")%>
                                    </itemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField headertext="Veicoli">
                                        <ItemTemplate>
                                            <asp:Repeater ID="rp_Veicoli" runat="server">
                                                <ItemTemplate>
                                                    Targa: <b><%#Eval("Targa") %></b><br />
                                                    Marca: <%#Eval("Marca")%> Modello: <%#Eval("Modello")%><br />
                                                    Assicurazione: <%#Eval("NominativoAssicurazione")%> <br />
                                                    Polizza: <%#Eval("Polizza")%><br />
                                                    Agenzia: <%#Eval("Agenzia")%> <br />
                                                    Scadenza: <%#Eval("Scadenza", "{0:dd/MM/yyyy}")%><br />
                                                    <br />
                                                    <asp:HyperLink ID="hl_ApriSversamento" Target="_blank" runat="server" Text="Apri nuova pratica di Sversamento" NavigateUrl='<%#string.format("~/WorkFlow/Turing.aspx?IDWF=1&CodFun=NewPratica&IdVeicoloSaMob={0}",Eval("idVeicolo"))%>' />

                                                </ItemTemplate>
                                                <SeparatorTemplate><hr /></SeparatorTemplate>
                                            </asp:Repeater>
                                    </itemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </Gec:GeGridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>

    </Gec:GePannello>

</asp:Content>

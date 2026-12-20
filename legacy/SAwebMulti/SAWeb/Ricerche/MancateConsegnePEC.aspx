<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="MancateConsegnePEC.aspx.vb"
    Inherits="SAWeb.MancateConsegnePEC" MasterPageFile="~/MasterPage.Master" %>

<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager"
    TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca spedizioni proforme tramite PEC"
        StileCentrale="true">
        <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Risultati della ricerca">
<%--                       <p>
        * Attenzione! Saranno mostrati solamente i primi 200 record
                       </p>--%>
            <Gec:GeGridView runat="server" ID="gv_pec" AllowPaging="false" PageSize="1000"
                AutoGenerateColumns="false" Caption="Mancate consegne PEC" DataKeyNames="IDSpedizione">
                <Columns>
                    <asp:TemplateField HeaderText="Selezione" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <Gec:GeCheckBox ID="chk_selezione" runat="server" Checked="false" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField HeaderText="PEC" DataField="email" />
                    <asp:BoundField HeaderText="Oggetto" DataField="Oggetto" />
                    <asp:BoundField HeaderText="Data Spedizione" DataField="DataSpedizione" DataFormatString="{0:d}" />
                    <asp:BoundField HeaderText="Data Acquisizione Ricevuta" DataField="DataAcquisizioneRicevuta"
                        DataFormatString="{0:d}" />
                    <asp:TemplateField HeaderText="Ricevuta" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <%--<Gec:GeLabel ID="lbl_IDRisorsaImmagine" runat="server" Text='<%#Eval("IDRisorsaImmagine")%>'
                                Visible="false" />--%>

                            <%--<Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="false"
                                VisualizzaCome="Miniatura" />--%>

                            <asp:hyperlink runat="server" ID="hl_VisualizzaRisorsa" Text="Apri" target="_blank" 
                                NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}",
                                    SAApplication.Utility.Crypt.EncryptQueryString(Eval("IDRisorsaImmagine")))%>'
                                Visible='<%# IIf((Eval("IDRisorsaImmagine") = "0"), False, True)%>' />

                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
            <asp:UpdatePanel ID="up_Comandi" runat="server">
                <ContentTemplate>
                    <ul id="ul_Bottoni" class="Bottoni">
                        <li><Gec:GeLinkButton id="cmd_InviaPec" runat="server" Text="Invia nuovamente i messaggi selezionati" ImageUrl="~/images/simboli/mailPEC.png" SingoloClickContainer="up_excel" /></li>
                        <li><Gec:GeLinkButton id="cmd_exportSuExcel" runat="server" Text="Export dettagli su Excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="up_excel" /></li>
                        <li><Gec:GeLinkButton id="cmd_SegnalaComeLetto" runat="server" Text="Escludi i messaggi selezionati dai successivi controlli" ImageUrl="~/images/simboli/no.png" SingoloClickContainer="up_excel" /></li>
                    </ul>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_exportSuExcel" />
                </Triggers>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

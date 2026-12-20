<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GeneraMesseInMoraCONSAP.aspx.vb" Inherits="SAWeb.GeneraMesseInMoraCONSAP" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Messa in mora CONSAP" StileCentrale="true">

    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
           
           <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
           <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Lista delle pratiche COSAP">
           <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IDMessaInMoraConsap" Caption="Pratiche da fatturare">
                        <Columns>
                            <asp:TemplateField headertext="Messa in mora">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="link_MessaInMora" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=MoraCONSAP&Id=" & Container.DataItem("IDMessaInMoraConsap") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla messa in mora" Text='<%#Container.DataItem("IDMessaInMoraConsap")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Numero pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="link_Pratica" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocPratica") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("NumeroPratica")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Numero proforma">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="link_Proforma" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocProforma") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla proforma" Text='<%#Container.DataItem("NumeroProforma")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="DataSinistro" HeaderText="Data sinistro" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="DataAcquisizioneVerbaleIntegrale" HeaderText="Rich. fatti" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="DataRichiestaIsvap" HeaderText="Rich. ISVAP" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="DataAcquisizioneIsvap" HeaderText="Acqu.ne ISVAP" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="SiglaProvincia" HeaderText="Provincia" />
                            <asp:BoundField DataField="Comune" HeaderText="Comune" />
                            <asp:BoundField DataField="IndirizzoIncidente" HeaderText="Indirizzo incidente" />
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton runat="server" ID="cmd_RilasciaMesseInMora" Text="Rilascia le pratiche prese in carico" ImageUrl="~/images/simboli/Undo_16x16.png" />

                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
      
</Gec:GePannello>         
</asp:Content>

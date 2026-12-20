<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="MesseInMoraAttive.aspx.vb" Inherits="SAWeb.MesseInMoraAttive" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Messa in mora da inviare" StileCentrale="true">

    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
           
           <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
           <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Lista delle messe in mora da inviare">
           <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IDMessaInMora" Caption="Messe in mora da inviare">
                        <Columns>
                            <asp:TemplateField headertext="Messa in mora">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="link_MessaInMora" runat="server" NavigateUrl='<%# "~/default.aspx?CodFun=MessaInMora&ID=" & Container.DataItem("IDMessaInMora") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla messa in mora" Text='<%#Container.DataItem("IDMessaInMora")%>' Font-Bold="true" Target="_blank" />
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
                            <asp:BoundField DataField="SiglaProvincia" HeaderText="Provincia" />
                            <asp:BoundField DataField="Comune" HeaderText="Comune" />
                            <asp:BoundField DataField="IndirizzoIncidente" HeaderText="Indirizzo incidente" />
                        </Columns>
                    </Gec:GeGridView>
                </Gec:GeSezione>
           <Gec:GeSezione runat="server" ID="GeSezione2" Descrizione="Lista delle messe in mora CONSAP da inviare">
           <Gec:GeGridView ID="dg_PraticheCONSAP" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IDMessaInMoraConsap" Caption="Messe in mora da inviare">
                        <Columns>
                            <asp:TemplateField headertext="Messa in mora">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="link_MessaInMora" runat="server" NavigateUrl='<%# "~/default.aspx?CodFun=MoraCONSAP&ID=" & Container.DataItem("IDMessaInMoraConsap") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla messa in mora" Text='<%#Container.DataItem("IDMessaInMoraConsap")%>' Font-Bold="true" Target="_blank" />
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
                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
      
</Gec:GePannello>         
</asp:Content>

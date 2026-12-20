<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ConfermaPagamenti.aspx.vb" Inherits="SAWeb.ConfermaPagamenti" %>
<asp:Content ID="Content1" contentplaceholderid="head" runat="server"></asp:Content>
<asp:Content ID="Content2" contentplaceholderid="CPH_Centrale" runat="server">
     <Gec:GePannello runat="server" ID="GePannello1" Titolo="Conferma pagamenti" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sz_generale">
            <Gec:GeGridView ID="dg_Fornitori" runat="server" AutoGenerateColumns="False" ShowHeader="True" ShowFooter="true">
                <Columns>
                    <asp:TemplateField headertext="Nominativo">
                        <ItemTemplate>
                        <Gec:GeHyperLink  ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDTraccia=" & Eval("ID")%>' Text='<%#Eval("Nominativo")%>' />                    </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Dal">
                        <ItemTemplate>
                            <%#Eval("CompetenzaDal","{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="al">
                        <ItemTemplate>
                            <%#Eval("CompetenzaAl","{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Importo maturato" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                        <ItemTemplate>
                            <%#Eval("ImportoPagamento","{0:c}")%>
                        </ItemTemplate>
                        <footerTemplate>
                            <Gec:GeLabel ID="lbl_totaleMaturato"  runat="server" text="0" />
                        </footerTemplate>
                    </asp:TemplateField>
                </Columns>
        </Gec:GeGridView>
    </Gec:GeSezione>
  </Gec:GePannello>
</asp:Content>

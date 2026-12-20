<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GestioneInfrazioni.aspx.vb" Inherits="SAWeb.GestioneInfrazioni" %>
<asp:Content ID="Content1" contentplaceholderid="head" runat="server"></asp:Content>
<asp:Content ID="Content2" contentplaceholderid="CPH_Centrale" runat="server">
     <Gec:GePannello runat="server" ID="GePannello1" Titolo="Conferma Infrazioni" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sz_generale">
            <Gec:GeGridView ID="dg_Fornitori" runat="server" AutoGenerateColumns="False" ShowHeader="True" ShowFooter="true">
                <Columns>
                    <asp:TemplateField headertext="Infrazione">
                        <ItemTemplate>
                           <Gec:GeHyperLink  ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDTraccia=" & Eval("ID")%>' Text='<%#Eval("Numero") & "/" & Eval("Anno") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="CLO">
                        <ItemTemplate>
                        <%#Eval("Nominativo")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Pratica">
                        <ItemTemplate>
                            <%# Eval("NumeroPratica")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Data sinistro">
                        <ItemTemplate>
                            <%# Eval("DataSinistro", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Comune">
                        <ItemTemplate>
                            <%# Eval("Comune")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
        </Gec:GeGridView>
    </Gec:GeSezione>
  </Gec:GePannello>
</asp:Content>

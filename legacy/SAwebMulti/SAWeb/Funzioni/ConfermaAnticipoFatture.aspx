<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ConfermaAnticipoFatture.aspx.vb" Inherits="SAWeb.ConfermaAnticipoFatture" %>
<asp:Content ID="Content1" contentplaceholderid="head" runat="server"></asp:Content>
<asp:Content ID="Content2" contentplaceholderid="CPH_Centrale" runat="server">
     
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Conferma pagamenti" StileCentrale="true">

    <Gec:GeSezione runat="server" ID="sz_generale" Descrizione="Conferma flussi di anticipo fatture">
        <Gec:GeGridView ID="dg_Flussi" runat="server" AutoGenerateColumns="False" ShowHeader="True">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <Gec:GeHyperLink ImageUrl="~/images/simboli/picker.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDTraccia=" & Eval("ID")%>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField headertext="Banca">
                    <ItemTemplate>
                            <%#Eval("Banca")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField headertext="Numero fatture" ItemStyle-HorizontalAlign="Right">
                    <ItemTemplate>
                        <%# Eval("NumeroFatture")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField headertext="Importo Fatture" ItemStyle-HorizontalAlign="Right">
                    <ItemTemplate>
                        <%# Eval("ImportoTotale", "{0:c}")%>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
    </Gec:GeSezione>
  </Gec:GePannello>
</asp:Content>

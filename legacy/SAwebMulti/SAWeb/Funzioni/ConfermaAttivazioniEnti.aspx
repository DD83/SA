<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ConfermaAttivazioniEnti.aspx.vb" Inherits="SAWeb.ConfermaAttivazioniEnti" %>
<asp:Content ID="Content1" contentplaceholderid="head" runat="server"></asp:Content>

<asp:Content ID="Content2" contentplaceholderid="CPH_Centrale" runat="server">

     <Gec:GePannello runat="server" ID="GePannello1" Titolo="Conferma pagamenti" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sz_generale">
            <Gec:GeGridView ID="dg_Richieste" runat="server" AutoGenerateColumns="False" ShowHeader="True">
                <Columns>
                    <asp:TemplateField headertext="Richiesta">
                        <ItemTemplate>
                            <Gec:GeHyperLink  ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDTraccia=" & Eval("ID")%>' Text='<%#Eval("Numero")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Ente proposto">
                        <ItemTemplate>
                            <asp:Literal runat="server" ID="ltr_EnteProposto" Text='<%#Bind("EnteProposto") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Richiedente">
                        <ItemTemplate>
                            <asp:Literal runat="server" ID="ltr_Richiedente" Text='<%#Bind("Richiedente") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
        </Gec:GeSezione>
    </Gec:GePannello>

</asp:Content>

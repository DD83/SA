<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="DocumentiAssicurazioni.aspx.vb" Inherits="SAWeb.DocumentiAssicurazioni" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="Documenti" StileCentrale="true">

    <asp:UpdatePanel ID="pnl_albero" runat="server">
        <ContentTemplate>
            <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Documenti privati">
                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server">
                    <Columns>
                        <asp:TemplateField HeaderText="Lista dei documenti allegati" ItemStyle-VerticalAlign="Top">
                            <ItemTemplate>
                                <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
            </Gec:GeSezione>
    
            <Gec:GeSezione runat="server" Descrizione="Documenti generali">
                <asp:TreeView ID="TreeView1" runat="server" ExpandDepth="0" ImageSet="XPFileExplorer" NodeIndent="15">
                    <ParentNodeStyle Font-Bold="False" />
                    <HoverNodeStyle Font-Underline="True" />
                    <NodeStyle HorizontalPadding="2px" NodeSpacing="0px" VerticalPadding="2px" />
                    <RootNodeStyle ImageUrl="~/images/albero/folder.gif" />
                </asp:TreeView>
            </Gec:GeSezione>

        </ContentTemplate>
    </asp:UpdatePanel>
</Gec:GePannello>
    
<Gec:FileSystemDataSource ID="FileSystem" runat="server" Root="SitoEsterno\DocumentiAssicurazioni" />

</asp:Content>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ProformaAssicurazioni.aspx.vb" Inherits="SAWeb.ProformaAssicurazioni"  %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="<%$ Resources:Common,ltl_Proforma%>" StileCentrale="true">

    <Gec:GeSezione ID="GeSezione3" Descrizione="<%$ Resources:Common,ltl_Proforma%>" runat="server">
        <table class="Modello">
            <tr>
                <td><b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Numero%>" /></b></td>
                <td><Gec:GeLabel runat="server" ID="lbl_NumeroProforma" /></td>
                <td><b><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_DataSinistro%>" /></b></td>
                <td><Gec:GeLabel runat="server" ID="lbl_DataSinistro" TipoCampo="DataBreve" /></td>
            </tr>
            <tr>                    
                <td><b><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_DataProforma%>" /></b></td>
                <td><Gec:GeLabel runat="server" ID="lbl_DataProforma" TipoCampo="DataBreve" /></td>
                <td><b><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Importo%>" /></b></td>
                <td align="right"><Gec:GeLabel runat="server" ID="lbl_TotaleSinistro" TipoCampo="Valuta" /></td>
            </tr>
        </table>
    </Gec:GeSezione>
    
    <Gec:GeSezione ID="GeSezione1" Descrizione="<%$ Resources:Common,ltl_VeicoliCoinvolti%>" runat="server">
        <asp:Repeater ID="rp_Veicoli" runat="server">
        <headertemplate>
            <table class="Tabella1">
                <tr>
                    <th><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Targa%>" /></th> 
                    <th><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_Telaio%>" /></th>
                    <th><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Assicurazione%>" /></th>
                    <th><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Polizza%>" /></th>
                    <th><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Sinistro%>" /></th>
                </tr>
        </headertemplate>
        <ItemTemplate>
                <tr>
                    <td><Gec:GeLabel ID="lbl_Targa" runat="server" Text='<%#Eval("Targa")%>' /></td>
                    <td><Gec:GeLabel ID="lbl_Telaio" runat="server" Text='<%#Eval("Telaio")%>' /></td>
                    <td><Gec:GeLabel ID="lbl_assicurazione" runat="server" Text='<%#Eval("Assicurazione.Persona.Denominazione")%>' /></td>
                    <td><Gec:GeLabel ID="lbl_Polizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' /></td>
                    <td><Gec:GeLabel ID="lbl_Sinistro" runat="server" Text='<%#Eval("NumeroSinistro")%>' /></td>
                </tr>
        </ItemTemplate>
        <footertemplate>
            </table>
        </footertemplate>
        </asp:Repeater>
    </Gec:GeSezione>

    <Gec:GeSezione ID="FascicoloAllegati" Descrizione="<%$ Resources:Common,ltl_FileCollegati%>" runat="server">
        <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server">
            <Columns>
                <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Allegato%>" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Nota%>">
                    <ItemTemplate>
                        <Gec:GeLabel ID="lbl_Nota" runat="server" Text='<%# Eval("Descrizione")%>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
    </Gec:GeSezione>
    

</Gec:GePannello>

</asp:content>

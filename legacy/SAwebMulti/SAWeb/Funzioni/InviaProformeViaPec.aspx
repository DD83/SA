<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="InviaProformeViaPec.aspx.vb" Inherits="SAWeb.InviaProformeViaPec" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_DatiProforma" Titolo="Proforma" StileCentrale="true">
        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>
<table>
<tr>
<td valign="top">
    <Gec:GeSezione ID="GeSezione3" Descrizione="Proforma" runat="server" UpdatePanelID="up_generale">
        <table class="Modello">
            <tr>
                <td><b>Numero</b></td>
                <td><Gec:GeLabel runat="server" ID="lbl_NumeroProforma" /></td>
                <td><b>Data Sinistro</b></td>
                <td><Gec:GeLabel runat="server" ID="lbl_DataSinistro" TipoCampo="DataBreve" /></td>
            </tr>
            <tr>                    
                <td><b>Data proforma</b></td>
                <td><Gec:GeLabel runat="server" ID="lbl_DataProforma" TipoCampo="DataBreve" /></td>
                <td><b>Importo</b></td>
                <td align="right"><Gec:GeLabel runat="server" ID="lbl_TotaleSinistro" TipoCampo="Valuta" /></td>
            </tr>
        </table>
    </Gec:GeSezione>
    <Gec:GeSezione ID="GeSezione1" Descrizione="Veicoli coinvolti" runat="server" UpdatePanelID="up_generale">
        <asp:Repeater ID="rp_Veicoli" runat="server">
        <headertemplate>
            <table class="Tabella1">
                <tr>
                    <th>Targa</th> 
                    <th>Telaio</th>
                    <th>Assicurazione</th>
                    <th>Polizza</th>
                    <th>Sinistro</th>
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
 <Gec:GeSezione ID="GeSezione2" Descrizione="PEC" runat="server" Height="100%" UpdatePanelID="up_generale">
 Testo da inviare alle compagie assicurative coinvolte<br />
 <Gec:GeTextBox runat="server" ID="txt_testoPEC" TextMode="MultiLine" Rows="6" Columns="80" />
 <br />
 <br />
    <Gec:GeLinkButton runat="server" ID="cmd_accodaProformaViaPEC" Text="Accoda la proforma per l'invio tramite PEC"  ImageUrl="~/images/simboli/PEC.png" />
    </Gec:GeSezione>
</td>
 <td valign="top">
   <Gec:GeSezione ID="FascicoloAllegati" Descrizione="File Collegati" runat="server" UpdatePanelID="up_generale">
        <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server">
            <Columns>
                <asp:TemplateField HeaderText="Selezione" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <Gec:GeCheckBox  runat="server" id="chk_sel" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Allegato" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nota">
                    <ItemTemplate>
                        <Gec:GeLabel ID="lbl_Nota" runat="server" Text='<%# Eval("Descrizione")%>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
    </Gec:GeSezione>
 </td>

</tr>
</table>   
  </ContentTemplate>
  </asp:UpdatePanel>
    
</Gec:GePannello>

</asp:Content>

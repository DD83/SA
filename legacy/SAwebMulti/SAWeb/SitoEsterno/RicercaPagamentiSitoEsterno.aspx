<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RicercaPagamentiSitoEsterno.aspx.vb" Inherits="SAWeb.RicercaPagamentiSitoEsterno" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script language="javascript" type="text/javascript">
        function AggiornaStar(ID, dest) {
            document.getElementById(dest).lastChild.src = "../images/simboli/visto.gif";
            PageMethods.AggiornaEvidenza(ID, null, AggiornaStarFailed, dest);
        }

        function AggiornaStarFailed(res, destCtrl) {
            destCtrl.checked = !destCtrl.checked;
            alert(res.get_message());
        }
</script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
  <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Pagamenti" StileCentrale="true">
   <asp:UpdatePanel runat="server" ID="RepeaterContainer">
           <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca pagamenti" UpdatePanelID="RepeaterContainer">
                            <table class="Modello">
                                <tr>
                                    <td>Data Competenza</td>
                                    <td>dal</td>
                                    <td><Gec:GeTextBox ID="txt_DallaData" runat="server" TipoCampo="DataBreve" />
                        
                                    </td>
                                    <td>al</td>
                                    <td><Gec:GeTextBox ID="txt_AllaData" runat="server" TipoCampo="DataBreve" /></td>
                                    <td>Numero pratica</td>
                                    <td><Gec:GeTextBox ID="txt_NumeroPratica" runat="server" TipoCampo="Intero" /></td>
                                </tr>
                            </table> 
                <br />
                <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPagamenti" style="float:right"/>
                <asp:Button ID="btn_fake" runat="server" style="display:none" OnClick="RicercaPagamenti"  />
    
        </Gec:GeSezione>
        <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">

 <Gec:GeLabel ID="lbl_msg" runat="server" /></td>
            <br />
            <br />

                                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_PagamentiTrovati" runat="server" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Allegato" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                           
                                                    <asp:HyperLink id="hl_IdRisorsaImmagine" runat="server" CssClass="previewPopup" Target="_blank" Text="&nbsp;Allegato"
                                                    ImageUrl='<%# IIf(Eval("Letto") = True, "~/images/simboli/visto.gif", "~/images/simboli/nuovo.gif") %>'   
                                                        NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}&Vis=0&L=400&A=400", SAApplication.Utility.Crypt.EncryptQueryString(Eval("IDRisorsaImmagine")))%>'
                                                        onClick='<%# "javascript:AggiornaStar(" & Eval("IDDatiDocumento") & ",this.id);"%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Numero" DataField="Numero" />
                                        <asp:BoundField HeaderText="Data pagamento" DataField="DataPagamento" DataFormatString="{0:d}" />
                                       <asp:BoundField HeaderText="Competenza dal" DataField="CompetenzaDal" DataFormatString="{0:d}" />
                                        <asp:BoundField HeaderText="Competenza al" DataField="CompetenzaAl" DataFormatString="{0:d}" />
                                        <asp:BoundField HeaderText="Importo Maturato" DataField="ImportoPagamento" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                                    </Columns>
                                </Gec:GeGridView>

</Gec:GeSezione>            
       
      </ContentTemplate>
      </asp:UpdatePanel>


</Gec:GePannello>
</asp:Content>
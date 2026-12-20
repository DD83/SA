<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaEntiGestori.aspx.vb" Inherits="SAWeb.EntiGestori" %>

<%@ Register Src="~/ComponentiTemplate/GePopUp.ascx" TagName="GePopUp" TagPrefix="uc1" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server"></asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

 <asp:UpdatePanel runat="server" ID="ep_Messaggi">
        <ContentTemplate>
        
<Gec:GePannello runat="server" ID="pnl_Messaggi" Titolo="<%$ Resources:Common, ltl_Messaggi%>" StileCentrale="true">
     <table>
        <tr>
            <td><asp:Image runat="server" id="img_messaggio" /></td>
            <td><asp:linkbutton runat="server" id="cmd_messaggio" Font-Bold="true" /></td>
        </tr>
     </table>
</Gec:GePannello>
</ContentTemplate>
</asp:UpdatePanel>

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="<%$ Resources:Common, ltl_RicercaRapportiDiServizio%>" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="UpdatePanel1">
    <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="<%$ Resources:Common, ltl_Ricerca%>" UpdatePanelID="UpdatePanel1">
        <table class="Modello">
        <tr>
            <td style="vertical-align:top">
                <b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Sinistro%>" /></b><br />
                <table class="ModelloInModelloBordo">
                    <tr>
                        <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataSinistro%>" /></td>
                        <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Dal%>" /></td>
                        <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                        <td><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Al%>" /></td>
                        <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>                    
                    </tr>
                    <tr>
                        <td colspan="2"><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Targa%>" /></td>
                       
                        <td colspan="3"><Gec:GeTextBox ID="txt_Targa" runat="server" TipoCampo="Testuale" /></td>
                       
                    </tr>
                </table>             
            </td>
             
        </tr>
    </table>
    <br />
    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="<%$ Resources:Common, ltl_Ricerca%>" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>
 
    
       <table style="width:100%" runat="server" id="tbl_testa">
        <tr>
            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="<%$ Resources:Common, ltl_EsportaInExcel%>" ImageUrl="~/images/simboli/excel.png" /></td>
        </tr>
        </table>
    </Gec:GeSezione>
       <asp:Repeater ID="rp_Pratica" runat="server">
        <HeaderTemplate>
            <table class="Tabella1">
            <tr>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_NumeroPratica%>" /></th>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_DataSinistro%>" /></th>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Comune%>" /></th>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Indirizzo%>" /></th>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_CorpoIntervento%>" /><br /><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Chiamante%>" /></th>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_StatoPratica%>" /></th>
                <th><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Veicoli%>" /></th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td>
                <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/SitoEsterno/MascheraSinistroEnte.aspx?CodFun=SinEnti&IdDatiDoc=" & Container.DataItem("IDDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" />
                </td>
                <td><%#Container.DataItem("DataSinistro")%></td>
                 <td><%#Container.DataItem("Comune")%></td>
                 <td><%#Container.DataItem("Indirizzo")%></td>
                 <td><%#Container.DataItem("Chiamante")%></td>
                 <td><%#Container.DataItem("StatoPratica")%></td>
                 <td><%#Container.DataItem("Veicoli")%></td>
            </tr>
          </ItemTemplate>
         <FooterTemplate>
                </table>
         </FooterTemplate>
       </asp:Repeater>
       
      
       
       </ContentTemplate>
       </asp:UpdatePanel>


</Gec:GePannello>
</asp:content>
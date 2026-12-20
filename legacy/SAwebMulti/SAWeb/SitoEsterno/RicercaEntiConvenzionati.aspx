<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaEntiConvenzionati.aspx.vb" Inherits="SAWeb.EntiConvenzionati" %>
<%@ Register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<%-- <asp:UpdatePanel runat="server" ID="ep_Messaggi">
        <ContentTemplate>
        
<Gec:GePannello runat="server" ID="pnl_Messaggi" Titolo="Messaggi" StileCentrale="true">
     <table>
        <tr>
            <td><asp:Image runat="server" id="img_messaggio" /></td>
            <td><asp:linkbutton runat="server" id="cmd_messaggio" Font-Bold="true" /></td>
        </tr>
     </table>
</Gec:GePannello>
</ContentTemplate>
</asp:UpdatePanel>--%>

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca Rapporti di Servizio" StileCentrale="true">
<asp:UpdatePanel runat="server" ID="UpdatePanel1">
    <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="UpdatePanel1">
        <table class="Modello">
        <tr>
            <td style="vertical-align:top">
                <b>Sinistro</b><br />
                <table class="ModelloInModelloBordo">
                    <tr>
                        <td>Data Sinistro</td>
                        <td>dal</td>
                        <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                        <td>al</td>
                        <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                    </tr>
                     
                    <tr>
                        <td colspan="2"> Targa</td>
                       
                        <td colspan="3"><Gec:GeTextBox ID="txt_Targa" runat="server" TipoCampo="Testuale" /></td>
                       
                    </tr>
                </table>             
            </td>
             
        </tr>
    </table>
    <br />


            
    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>
 
    
       <table style="width:100%" runat="server" id="tbl_testa">
        <tr>
            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
        </tr>
        </table>
    </Gec:GeSezione>
       <asp:Repeater ID="rp_Pratica" runat="server">
        <HeaderTemplate>
            <table class="Tabella1">
            <tr>
                <th>Numero pratica</th>
                <th>Data Sinistro</th>
                <th>Comune</th>
                <th>Indirizzo</th>
                <th>Corpo Intervenuto<br />(Chiamante)</th>
                <th>Stato Pratica</th>
                <th>Veicoli</th>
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

</asp:Content>

<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="RicercaCorpi.aspx.vb" Inherits="SAWeb.RicercaCorpi" %>
<%@ Register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <asp:UpdatePanel 
            runat="server" 
            ID="ep_Messaggi">
        <ContentTemplate>
<Gec:GePannello runat="server" ID="pnl_Messaggi" Titolo="Messaggi" StileCentrale="true">
     <table>
     <tr>
     <td><asp:Image runat="server" id="img_messaggio" /></td>
     <td><asp:linkbutton runat="server" id="cmd_messaggio"  Font-Bold="true" /></td>
     </tr>
     </table>
</Gec:GePannello>
</ContentTemplate>
</asp:UpdatePanel>
<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca sinistri" StileCentrale="true">
<asp:UpdatePanel 
    runat="server" 
    ID="RepeaterContainer">
    <ContentTemplate>
           <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="RepeaterContainer">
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
                </table>             
            </td>
        </tr>
    </table>
    <br />

 
        <div runat="server" id="tbl_testa"  style="float:right">
            <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" />
            <Gec:GeLinkButton ID="cmd_export" runat="server" Text="Export su excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="tbl_testa" />
            </div>
            <Gec:GeLabel ID="lbl_msg" runat="server" />
           </Gec:GeSezione>
       <asp:Repeater ID="rp_Pratica" runat="server" Visible="false">
        <HeaderTemplate>
            <table class="Tabella1">
            <tr>
                <th>Numero pratica</th>
                <th>Data Sinistro</th>
                <th>Comune</th>
                <th>Indirizzo</th>
                <th>Stato Pratica</th>
                <th>Veicoli</th>
                <th>Stato proforma</th>
                <th>Data liquidazione</th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td><%#Container.DataItem("Numero")%></td>
                <td><%#Container.DataItem("DataSinistro")%></td>
                 <td><%#Container.DataItem("Comune")%></td>
                 <td><%#Container.DataItem("Indirizzo")%></td>
                 <td><%#Container.DataItem("StatoPratica")%></td>
                 <td><%#Container.DataItem("Veicoli")%></td>
                  <td><%# Container.DataItem("StatoProforma")%></td>
                   <td><%# DataBinder.Eval(Container.DataItem, "DataLiquidazione","{0:d}")%></td>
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

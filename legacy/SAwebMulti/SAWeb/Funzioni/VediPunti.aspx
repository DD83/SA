<%@ Page Title="Vedi punti geografici" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="VediPunti.aspx.vb" Inherits="SAWeb.VediPunti" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        table.Mappa         {width:100%;height:100%}
        table.Mappa caption {font-size:15px;text-align:left;font-weight:bold;vertical-align:middle;white-space:nowrap;padding:3px}
        table.Mappa td      {vertical-align:top}
        #map_canvas         {min-height:5100px; width: 6600px;border:1px solid #1c4a09;vertical-align:top;position:relative}
    </style>
    <script type="text/javascript" src="//maps.google.com/maps/api/js?sensor=false"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <table class="Mappa">
        <caption><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_VisualizzaPuntiNeri%>" /></caption>
        <tr>
            <td>
                <b><asp:Literal runat="server" Text="<%$ Resources:Common, ltl_Tipologia%>" /></b><br />
                 <asp:dropdownlist id="ddl_Tipo" runat="server" AutoPostBack="true">
                    <asp:ListItem Text="" Value=""/>
                    <%--<asp:ListItem Text="C.L.O." Value="CLO"/>--%>
                    <asp:ListItem Text="<%$ Resources:Common, ltr_PuntiNeri%>" Value="PuntiNeri"/>
                </asp:dropdownlist>
                <br />
                <div id="map_canvas"></div>
            </td>
        </tr>
    </table>
    
   

<%--    <asp:Repeater ID="rp_CLO" runat="server">
        <HeaderTemplate>
            <table class="MappaCLO">
                <caption>CLO impiegati</caption>
            <tr>
                <th>Stato</th>
                <th>CLO</th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
        <tr>
            <td><asp:Image ID="img_Pin" runat="server" /></td>
            <td><%#Eval("Nominativo")%></td>
        </tr>
    </ItemTemplate>
    <FooterTemplate>
        </table>
    </FooterTemplate>
    </asp:Repeater>--%>





</asp:Content>

<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GecGoogleMapComponent.ascx.vb" Inherits="SAWeb.Componenti.GecGoogleMapComponent" %>

   

  
 
 <div id="map_canvas" style="width: 250px; height:250px"></div> 

    <%--<script type="text/javascript">        initialize();
    </script>--%>
    <Gec:GeTextBox ID="MappaGoogle" style="display:none;" runat="server" />
    <Gec:GeCheckBox ID="PP" runat="server" style="display:none;" AutoPostback="true"/>
    <Gec:GeTextBox ID="txt_MapEvent" style="display:none;" runat="server" />
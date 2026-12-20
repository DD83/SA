<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GoogleMaps.ascx.vb" Inherits="SAWeb.GoogleMaps" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp2" %>

<asp2:ScriptManagerProxy ID="ScriptManager1" runat="server">
 <Services>
    <asp2:ServiceReference Path="~/Servizi/ServiziWeb.asmx" />
  </Services>
</asp2:ScriptManagerProxy>

<div id="GoogleMap_Div_Container">
    <div id="GoogleMap_Div"  style="width:<%=GoogleMapObject.Width %>;height:<%=GoogleMapObject.Height %>;">
    </div>
    <div id="container" style="position: relative; width:<%=GoogleMapObject.Width %>; height:<%=GoogleMapObject.Height %>;display:none;">
        <div id="pano" style="width:<%=GoogleMapObject.Width %>;height:<%=GoogleMapObject.Height %>;z-index:0"></div>
        <iframe src="#" frameborder="0" style="position:absolute;right:25px;top:5px;width:16px;height:16px;z-index:1" title="Chiudi">&nbsp;</iframe>
        <div style="position: absolute;right:25px;top:5px;width:16px;height:16px;z-index:2;">
            <img id="img_close" title="Chiudi" alt="Chiudi" onclick="javascript:CloseStreetView()" src="<%= RootUrl %>/images/X.png" />
        </div>
    </div>
     <% If ShowControls Then%>
        <input type="button" id="btnFullScreen" value="Full Screen" onclick="javascript:ShowFullScreenMap();" />
        &nbsp&nbsp
        <input type="checkbox" id="chkIgnoreZero" onclick="javascript:IgnoreZeroLatLongs(this.checked);" />Ignore Zero Lat Longs
     <% End If%>
 </div>
 
<div id="directions_canvas">

</div>


<asp:UpdatePanel ID="UpdatePanelXXXYYY" runat="server">
<ContentTemplate>
    <asp:HiddenField ID="hidEventName" runat="server" />
    <asp:HiddenField ID="hidEventValue" runat="server" />
</ContentTemplate>
</asp:UpdatePanel>
<script src="http://maps.google.com/maps?file=api&amp;v=<%=GoogleMapObject.APIVersion %>&amp;key=<%=GoogleMapObject.APIKey %>"  type="text/javascript"></script>

<script type="text/javascript" src="<%= RootUrl %>/js/GoogleMapAPIWrapper.js"></script>

<script language="javascript" type="text/javascript">
    

    //RaiseEvent('MovePushpin','pushpin2');
function RaiseEvent(pEventName,pEventValue)
{
    document.getElementById('<%=hidEventName.ClientID %>').value = pEventName;
    document.getElementById('<%=hidEventValue.ClientID %>').value = pEventValue;
    if(document.getElementById('<%=UpdatePanelXXXYYY.ClientID %>') != null)
    {
        __doPostBack('<%=UpdatePanelXXXYYY.ClientID %>','');
    }
}

</script>


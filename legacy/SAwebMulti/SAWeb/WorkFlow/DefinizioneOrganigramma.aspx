<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="DefinizioneOrganigramma.aspx.vb" Inherits="SAWeb.DefinizioneOrganigramma" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script language="JavaScript" type="text/JavaScript">
		 
		 var InternetExplorer = navigator.appName.indexOf("Microsoft") != -1;
         function Organigramma_DoFSCommand(command, args){
              //var OrganigrammaObj = InternetExplorer ? Organigramma : document.Organigramma;
              if (command == "save") { 
                 var dataArray = args.split('®');
                SalvaWorkflow(dataArray[0],dataArray[1],dataArray[2],dataArray[3]);
               }
          }
         
         if (navigator.appName && navigator.appName.indexOf("Microsoft") != -1 && 
             navigator.userAgent.indexOf("Windows") != -1 && navigator.userAgent.indexOf("Windows 3.1") == -1) {
             document.write('<SCRIPT LANGUAGE=VBScript\> \n');
             document.write('on error resume next \n');
             document.write('Sub Organigramma_FSCommand(ByVal command, ByVal args)\n');
             document.write(' call Organigramma_DoFSCommand(command, args)\n');
             document.write('end sub\n');
             document.write('</script\> \n');
          }
          
          
		  function SalvaWorkflow(IDWorkflow,StepWorkflow,CollegamentiStep,zoomSize){
		      document.getElementById("<%=HDIDWorkFlow.ClientID%>").value = IDWorkflow;
		      document.getElementById("<%=HDStepWorkflow.ClientID%>").value = StepWorkflow;
		      document.getElementById("<%=HDCollegamentiStep.ClientID%>").value = CollegamentiStep;
		      document.getElementById("<%=HDzoomSize.ClientID%>").value = zoomSize;
		      document.getElementById("<%=HDAzione.ClientID%>").value = "Aggiornamento";
		      __doPostBack('__Page', 'Save');  

		  }
			
		  function openWindow(URL,windowName,windowProperties){
			 newWindow=window.open(URL,windowName,windowProperties);
		  }
		  function FlashMessage (messaggio) {
			 alert(messaggio);
		  }
		  function callFlashWindow (messaggio) {
			 document.forms[0].submit();
			 //alert(messaggio);
		  }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="GePannello1" Titolo="Attività" StileCentrale="true">
    <asp:UpdatePanel ID="upnl_Org"  runat="server">
        <ContentTemplate>
         <Gec:GeSezione ID="SezGen" runat="server" Descrizione="Dati Organigramma" UpdatePanelID="upnl_Org">
         <table class="Modello">
            <tr>
                <td>Codice</td><td><Gec:GeTextBox ID="TXT_Codice" CampoDB="Codice" runat="server" /></td>
                <td>Nome</td><td><Gec:GeTextBox ID="TXT_Nome" CampoDB="Nome" runat="server" /></td>
            </tr>
            <tr>
                
                <td>Descrizione</td><td colspan="3"><Gec:GeTextBox ID="TXT_Descrizione" Columns="50" CampoDB="Descrizione" runat="server" /></td>
            </tr>
         </table>
         <Gec:GeTextBox ID="HDIDWorkFlow" runat="server" style=" display:none;" />
         <Gec:GeTextBox ID="HDStepWorkflow" runat="server" style=" display:none;"/>
         <Gec:GeTextBox ID="HDCollegamentiStep" runat="server" style=" display:none;"/>
         <Gec:GeTextBox ID="HDzoomSize" runat="server" style=" display:none;"/>
         <Gec:GeTextBox ID="HDAutorizza" runat="server" style=" display:none;"/>
         <Gec:GeTextBox ID="HDAzione" runat="server" style=" display:none;"/>
         </Gec:GeSezione>
         <Gec:GeSezione ID="SezGraf" runat="server" Descrizione="Ruoli Organizzativi Organigramma" UpdatePanelID="upnl_Org">
          <div id="divWorkflow" align="center" runat="server" style="z-index:-1">
          <div id="FlashContainer">
          <object id="Organigramma" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=6,0,0,0" height="650" width="800" classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000">
           <param name="Movie" value="Organigramma.swf?IDWorkflow=<%=Me._Organigramma.ID%>&amp;StepWorkflow=<%=HDStepWorkflow.ValoreDB%>&amp;CollegamentiStep=<%=HDCollegamentiStep.ValoreDB%>&amp;zoomSize=<%=HDzoomSize.ValoreDb%>&amp;Autorizza=<%=HDAutorizza.ValoreDB%>">
           <param name="Src" value="Organigramma.swf?IDWorkflow=<%=Me._Organigramma.ID%>&amp;StepWorkflow=<%=HDStepWorkflow.ValoreDB%>&amp;CollegamentiStep=<%=HDCollegamentiStep.ValoreDB%>&amp;zoomSize=<%=HDzoomSize.ValoreDB%>&amp;Autorizza=<%=HDAutorizza.ValoreDB%>">         
            </object>
            </div>
           </div>
         </Gec:GeSezione>
         <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server" Text="Salva" />
        </ContentTemplate>
    </asp:UpdatePanel>    
</Gec:GePannello>
</asp:Content>

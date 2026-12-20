<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SicurezzaDocumentiOrganizza.aspx.vb" Inherits="SAWeb.SicurezzaDocumentiOrganizza" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script language="JavaScript" type="text/JavaScript">
		 
		 var InternetExplorer = navigator.appName.indexOf("Microsoft") != -1;
         function Organigramma_DoFSCommand(command, args){
              //var OrganigrammaObj = InternetExplorer ? Organigramma : document.Organigramma;
              if (command == "save") { 
                 var dataArray = args.split('®');
                 SalvaWorkflow(dataArray[0],dataArray[1],dataArray[2]);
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
          
          
		  function SalvaWorkflow(IDWorkflow,StepWorkflow,CollegamentiStep){
		      document.getElementById("<%=HDIDWorkFlow.ClientID%>").value = IDWorkflow;
		      document.getElementById("<%=HDStepWorkflow.ClientID%>").value = StepWorkflow;
		      document.getElementById("<%=HDCollegamentiStep.ClientID%>").value = CollegamentiStep;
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
    <Gec:GeTextBox ID="HDIDWorkFlow" runat="server" style=" display:none;" />
    <Gec:GeTextBox ID="HDStepWorkflow" runat="server" style=" display:none;"/>
    <Gec:GeTextBox ID="HDCollegamentiStep" runat="server" style=" display:none;"/>
    <Gec:GeTextBox ID="HDAzione" runat="server" style=" display:none;"/>
    <Gec:GeTextBox ID="HDzoomSize" runat="server" style=" display:none;"/>
    <Gec:GeTextBox ID="HDAutorizza" runat="server" style=" display:none;"/>
    <Gec:GePannello ID="pnl_Org" runat="server" Titolo="Sicurezza Documento">
    <asp:UpdatePanel ID="upnl_Org"  runat="server">
        <ContentTemplate>
            <Gec:GeSezione ID="GretaPanel1" runat="server" Descrizione="Dettagli" UpdatePanelID="upnl_Org">
                <table cellspacing="0" cellpadding="2" width="90%" border="0">
                    <tr>
                        <td>Codice</td>
                        <td><Gec:GeTextBox ID="Txt_Codice" SolaLettura="true" runat="server" Enabled="False" MaxLength="10" CampoDB="CodDocumentoPulito" /></td>
                        <td></td>
                        <td>Nome</td>
                        <td>
                            <Gec:GeTextBox ID="Txt_Nome" SolaLettura="true" runat="server" Enabled="False" CampoDB="Nome" Width="265px" />
                        </td>
                     </tr>
                     <tr>
                         <td>Descrizione</td>
                         <td colspan="4">
                             <Gec:GeTextBox ID="Txt_Descrizione" SolaLettura="true" runat="server" Enabled="False" CampoDB="Descrizione" Columns="60" />
                         </td>
                     </tr>
                     <tr>
                         <td>
                             Organizzazione
                         </td>
                         <td colspan="4">
                             <Gec:GeDropDownList ID="ddl_organiz" runat="server" CampoDB="SicurezzaDocumenti.IDOrganigramma"
                                 OrdineInTabella="9" Intestazione="Organizzazione" AutoPostBack="True" />
                        </td>
                    </tr>
                </table>
            </Gec:GeSezione>

            <Gec:GeSezione ID="SezGraf" runat="server" Descrizione="Organigramma Sicurezza Documento" UpdatePanelID="upnl_Org">
                <div id="divWorkflow" align="center" runat="server" style="z-index:-1">
                    <div id="FlashContainer">
                        <object id="Organigramma" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=6,0,0,0" height="650" width="800" classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000">
                            <param name="Movie" value="Organizzazione.swf?IDWorkflow=<%=HDIDWorkFlow.ValoreDB%>&amp;StepWorkflow=<%=HDStepWorkflow.ValoreDB%>&amp;CollegamentiStep=<%=HDCollegamentiStep.ValoreDB%>&amp;zoomSize=<%=HDzoomSize.ValoreDb%>&amp;Autorizza=<%=HDAutorizza.ValoreDB%>">
                            <param name="Src" value="Organizzazione.swf?IDWorkflow=<%=HDIDWorkFlow.ValoreDB%>&amp;StepWorkflow=<%=HDStepWorkflow.ValoreDB%>&amp;CollegamentiStep=<%=HDCollegamentiStep.ValoreDB%>&amp;zoomSize=<%=HDzoomSize.ValoreDB%>&amp;Autorizza=<%=HDAutorizza.ValoreDB%>">         
                        </object>
                    </div>
                </div>
            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel>
</Gec:GePannello>
</asp:Content>

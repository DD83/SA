<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master"
    CodeBehind="GestioneWorkFlow.aspx.vb" Inherits="SAWeb.GestioneWorkFlow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script language="JavaScript" type="text/JavaScript">
        var InternetExplorer = navigator.appName.indexOf("Microsoft") != -1;
        function workflow_DoFSCommand(command, args) {
            if (command == "save") {
                var dataArray = args.split('®');
                SalvaWorkflow(dataArray[0], dataArray[1], dataArray[2], dataArray[3]);
            }
        }

        if (navigator.appName && navigator.appName.indexOf("Microsoft") != -1 &&
             navigator.userAgent.indexOf("Windows") != -1 && navigator.userAgent.indexOf("Windows 3.1") == -1) {
            document.write('<SCRIPT LANGUAGE=VBScript\> \n');
            document.write('on error resume next \n');
            document.write('Sub workflow_FSCommand(ByVal command, ByVal args)\n');
            document.write(' call workflow_DoFSCommand(command, args)\n');
            document.write('end sub\n');
            document.write('</script\> \n');
        }

        function SalvaWorkflow(IDWorkflow, StepWorkflow, CollegamentiStep, zoomSize) {
            document.getElementById("<%=HDIDWorkFlow.ClientID%>").value = IDWorkflow;
            document.getElementById("<%=HDStepWorkflow.ClientID%>").value = StepWorkflow;
            document.getElementById("<%=HDCollegamentiStep.ClientID%>").value = CollegamentiStep;
            document.getElementById("<%=HDzoomSize.ClientID%>").value = zoomSize;
            __doPostBack('__Page', 'Save');

        }

        function openWindow(URL, windowName, windowProperties) {
            newWindow = window.open(URL, windowName, windowProperties);
        }
        function FlashMessage(messaggio) {
            alert(messaggio);
        }
        function callFlashWindow(messaggio) {
            alert(messaggio);
            document.forms[0].submit();
        }
		  	
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Attività" StileCentrale="true">
        <asp:UpdatePanel ID="pnl_Gen" runat="server">
            <ContentTemplate>
                <Gec:GeSezione ID="SezGen" runat="server" Descrizione="Dati WorkFlow" UpdatePanelID="pnl_Gen">
                    <table class="Modello">
                        <tr>
                            <td>Categoria</td>
                            <td><Gec:GeDropDownList ID="DDL_Tipologia" CampoDB="IDCategoriaWorkflow" runat="server" /></td>
                            <td>Codice</td>
                            <td><Gec:GeTextBox ID="TXT_Codice" CampoDB="Codice" runat="server" /></td>
                        </tr>
                        <tr>
                            <td>Nome</td>
                            <td><Gec:GeTextBox ID="TXT_Nome" CampoDB="Nome" runat="server" /></td>
                            <td>Descrizione</td>
                            <td><Gec:GeTextBox ID="TXT_Descrizione" CampoDB="Dscrizione" runat="server" /></td>
                        </tr>
                        <tr>
                            <td>Tempo massimo<br />d'esecuzione</td>
                            <td><Gec:GeTextBox ID="TXT_TempoMax" CampoDB="TempoMassimo" runat="server" />Giorni</td>
                            <td>Visibile</td>
                            <td><Gec:GeCheckBox ID="CHK_Invisibile" CampoDB="Visibile" runat="server" /></td>
                        </tr>
                        <tr>
                            <td>Organigramma</td>
                            <td><Gec:GeDropDownList ID="DDl_Organigramma" CampoDB="Organigramma.ID" runat="server" /></td>
                            <td>Assegnato a questa<br />committente</td>
                            <td><Gec:GeCheckBox ID="CHK_AssegnatoACommittente" Checked="true" runat="server" /></td>
                        </tr>
                    </table>
                    <Gec:GeTextBox ID="HDIDWorkFlow" runat="server" Style="display: none;" />
                    <Gec:GeTextBox ID="HDStepWorkflow" runat="server" Style="display: none;" />
                    <Gec:GeTextBox ID="HDCollegamentiStep" runat="server" Style="display: none;" />
                    <Gec:GeTextBox ID="HDzoomSize" runat="server" Style="display: none;" />
                    <Gec:GeTextBox ID="HDAutorizza" runat="server" Style="display: none;" />
                    <Gec:GeTextBox ID="HDAzione" runat="server" Style="display: none;" />
                </Gec:GeSezione>
                <Gec:GeSezione ID="SezGraf" runat="server" Descrizione="Passi WorkFlow" UpdatePanelID="pnl_Gen">
                    <div id="divWorkflow" align="center" runat="server" style="z-index: -1">
                        <div id="FlashContainer">
                            <object id="workflow" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=6,0,0,0" height="600" width="800" border="1" classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000">
                                <param name="Movie" value="Workflow.swf?IDWorkflow=<%=Me.TypeWorkFlow.ID%>&amp;StepWorkflow=<%=HDStepWorkflow.ValoreDB%>&amp;CollegamentiStep=<%=HDCollegamentiStep.ValoreDB%>&amp;zoomSize=<%=HDzoomSize.ValoreDb%>&amp;Autorizza=<%=HDAutorizza.ValoreDB%>">
                                <param name="Src" value="Workflow.swf?IDWorkflow=<%=Me.TypeWorkFlow.ID%>&amp;StepWorkflow=<%=HDStepWorkflow.ValoreDB%>&amp;CollegamentiStep=<%=HDCollegamentiStep.ValoreDB%>&amp;zoomSize=<%=HDzoomSize.ValoreDB%>&amp;Autorizza=<%=HDAutorizza.ValoreDB%>">
                            </object>
                        </div>
                    </div>
                </Gec:GeSezione>
                <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server"
                    Text="Salva" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>
</asp:Content>

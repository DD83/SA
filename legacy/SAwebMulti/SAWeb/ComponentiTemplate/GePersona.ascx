<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GePersona.ascx.vb" Inherits="SAWeb.Componenti.GePersona" %>
<%@ Register src="~/ComponentiTemplate/GeControlloPersona.ascx" tagname="GeControlloPersona" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeRicercaPersone.ascx" tagname="GeRicercaPersone" tagprefix="uc1" %>

<asp:UpdatePanel runat="server" ID="pnl_persona">
    <ContentTemplate>
        <table style="width:100%">
        <tr>
            <td style="width:100%"></td>
            <td style="text-align:right;white-space:nowrap">
            <Gec:GePanel runat="server" ID="pnl_CercaEsistente" DefaultButton="cmd_CercaEsistente">
                <Gec:GeTextBox runat="server" ID="txt_CercaEsistente" Columns="15" />&nbsp;<Gec:GeLinkButton ID="cmd_CercaEsistente" runat="server" Text="<%$ Resources:Common, ltl_CercaEsistente%>" CausesValidation="false" ToolTip="Cerca tra gli utenti già censiti"  ImageUrl="~/images/simboli/search.png" />
            </Gec:GePanel>
           </td>
        </tr>
        </table>
    <asp:Panel ID="pnl_Persone" runat="server">
         <AjaxTool:TabContainer ID="TabContainerPersona" runat="server" CssClass="Tab" AutoPostBack="true">
             <AjaxTool:TabPanel ID="TabPanelIntestatario" runat="server" HeaderText="<%$ Resources:Common, ltl_IntestatarioPrinc%>">
                <ContentTemplate>
                    <uc1:GeControlloPersona id="GeControlloPersonaPrincipale" runat="server" Obbligatorio="true" />
                </ContentTemplate>
            </AjaxTool:TabPanel>
                <AjaxTool:TabPanel ID="TabPanelRappresentante" runat="server" HeaderText="<%$ Resources:Common, ltl_RappreLegale%>">
                <ContentTemplate>
                    <uc1:GeControlloPersona id="GeControlloPersonaRappresentante" runat="server" RappresentanteLegale="true" Obbligatorio="false" />
                </ContentTemplate>
            </AjaxTool:TabPanel>
        </AjaxTool:TabContainer>
    </asp:Panel>
       <%-- <AjaxTool:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnl_Persone"
    CollapsedSize="150"
    Collapsed="True"
    ExpandControlID="LinkButton1"
    CollapseControlID="LinkButton1"
    AutoCollapse="False"
    AutoExpand="False"
    ScrollContents="false"
    TextLabelID="Label1"
    CollapsedText="Show Details..."
    ExpandedText="Hide Details" 
    ImageControlID="Image1"
    ExpandedImage="~/images/collapse.jpg"
    CollapsedImage="~/images/expand.jpg"
    SuppressPostBack="true"
    ExpandDirection="Vertical" />--%>
   </ContentTemplate>
</asp:UpdatePanel>


<asp:Panel runat="server" ID="pnl_popup" Style="display:none" CssClass="confirm-dialog">
    <div class="inner">
            <uc1:GeRicercaPersone ID="GeRicercaPersoneEsistenti" runat="server" />
        <div class="base">
<%--
        <asp:LinkButton ID="prova" Text="Fai" runat="server" />
        &nbsp;
        <asp:LinkButton ID="LinkButton1" Text="Fai2" runat="server" />
--%>        
            <asp:imageButton ID="cmd_close" CssClass="close" ImageUrl="~/images/simboli/close24.png" runat="server" CausesValidation="false" />
        </div>
    </div>
</asp:Panel>

<asp:Button ID="cmd_fake" runat="server" style="display:none" />
<AjaxTool:ModalPopupExtender ID="GeRicercaPersone_ModalPopupExtender" runat="server" 
    TargetControlID="cmd_fake"
    PopupControlID="pnl_popup"
    CancelControlID="cmd_close"
    BackgroundCssClass="modalBackground">
</AjaxTool:ModalPopupExtender>
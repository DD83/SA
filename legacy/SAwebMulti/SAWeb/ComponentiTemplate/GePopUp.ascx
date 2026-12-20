<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GePopUp.ascx.vb" Inherits="SAWeb.Componenti.GePopUp" %>

<asp:Panel runat="server" ID="pnl_GePopup" Style="display:none" CssClass="confirm-dialog">
<asp:UpdatePanel runat="server" ID="upnl_Gepopup">
    <ContentTemplate>
        <div class="inner">
                    <Gec:GeLabel ID="lbl_Titolo" runat="server" CssClass="Titolo" />
                    <br />
                    <br />
                    <asp:label ID="lbl_messaggio" runat="server" CssClass="Messaggio" />
                    <br />
                    <br />
            <div class="base">
                    <gec:GeLinkButton ID="cmd_Ok" Text="Ok" runat="server" CausesValidation="false" ImageUrl="~/Images/Simboli/ok1_16x16.png"/>
                    <Gec:GeHyperLink ID="lnk_Ok" Text="Ok" runat="server" ImageUrl="~/Images/Simboli/ok1_16x16.png"/>
                    <gec:GeLinkButton  ID="cmd_Si" Text="Si" runat="server" CausesValidation="false" ImageUrl="~/Images/Simboli/ok1_16x16.png"/>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <gec:GeLinkButton  ID="cmd_No" Text="No" runat="server" CausesValidation="false" ImageUrl="~/Images/Simboli/remove1_16x16.png"/>
                    <asp:imageButton ID="cmd_close" CssClass="close" ImageUrl="~/images/simboli/close24.png" runat="server" CausesValidation="false" OnClientClick='$find("Prova").hide(); return false;' />
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

</asp:Panel>
<asp:Button ID="cmd_fake" runat="server" style="display:none" />
<AjaxTool:ModalPopupExtender ID="GePopup_ModalPopupExtender" runat="server" 
    TargetControlID="cmd_fake"
    CancelControlID="cmd_close"
    PopupControlID="pnl_GePopup"
    BackgroundCssClass="modalBackground">
</AjaxTool:ModalPopupExtender>


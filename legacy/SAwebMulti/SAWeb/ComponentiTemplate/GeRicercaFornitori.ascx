<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeRicercaFornitori.ascx.vb" Inherits="SAWeb.Componenti.GeRicercaFornitori" %>
<%@ Register Src="~/ComponentiTemplate/Ricerca.ascx" TagName="Ricerca" TagPrefix="Gec" %>

<asp:Panel runat="server" ID="pnl_Fornpopup" Style="display: none" CssClass="confirm-dialog">
    <div class="inner">
        <asp:UpdatePanel runat="server" ID="pnl_Fornitori">
            <ContentTemplate>
                <Gec:GeSezione ID="Sez_Se" Descrizione="<%$ Resources:Common,ltl_RicercaFornitori%>" runat="server">
                    <Gec:Ricerca ID="ric_Fornitori" TopRighe="50" RighePerPagina="15" runat="server" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div class="base">
            <asp:ImageButton ID="cmd_close" CssClass="close" ImageUrl="~/images/simboli/close24.png"
                runat="server" CausesValidation="false" />
        </div>
    </div>
</asp:Panel>
<asp:Button ID="cmd_fake" runat="server" Style="display: none" />
<AjaxTool:ModalPopupExtender ID="GeRicercaFornitori_ModalPopupExtender" runat="server"
    TargetControlID="cmd_fake" PopupControlID="pnl_Fornpopup" CancelControlID="cmd_close"
    BackgroundCssClass="modalBackground">
</AjaxTool:ModalPopupExtender>
<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Ricerca.ascx.vb" Inherits="SAWeb.Ricerca" %>
<asp:UpdatePanel ID="Upd_Ricerca" runat="server">
    <ContentTemplate>
        
        <Gec:GeSezione ID="SezioneRicerca"  Descrizione="<%$ Resources:Common, ltl_CampiRicerca%>" runat="server" UpdatePanelID="Upd_Ricerca" DefaultButton="btn_fake">
            
            <table cellpadding="0" cellspacing="0">
                <tr>
                    <td><asp:PlaceHolder runat="server" ID="PH_ParametriRicerca" /></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <Gec:GeLinkButton ID="Bt_Ricerca" ImageUrl="~/images/simboli/search.png" runat="server" Text="<%$ Resources:Common, ltl_Ricerca%>" CausesValidation="false" />
                        <asp:Button ID="btn_fake" runat="server" style="display:none" />
                   </td>
                </tr>
            </table>
            
        </Gec:GeSezione>
        <Gec:GeSezione ID="SezioneLista"  Descrizione="<%$ Resources:Common, ltl_EsitoRicerca%>" runat="server">
            <asp:Literal ID="ltr_TopRighe" runat="server" EnableViewState="false" />
            <Gec:GeGridView ID="GV_Ricerca" runat="server" AllowPaging="True" AllowSorting="True" pagesize="30" AutoGenerateColumns="false" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>
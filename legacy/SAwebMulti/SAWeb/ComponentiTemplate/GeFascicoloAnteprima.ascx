<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeFascicoloAnteprima.ascx.vb" Inherits="SAWeb.Componenti.GeFascicoloAnteprima" %>
    <asp:Repeater id="rp_Immagini" runat="server">
        <HeaderTemplate>
            <div style="height:70px;width:500px;padding:5px 0;overflow:auto;">
                <div style="width:2246px;padding:0 5px;line-height:60px;white-space:nowrap;">
        </HeaderTemplate>
        <ItemTemplate>
                    <asp:HyperLink id="hl_Immagine" runat="server" rel='lightbox' Target="_blank" style="border:1px solid #c0c0c0;margin:auto 2px;float:left" />
        </ItemTemplate>
        <FooterTemplate>
                </div>
            </div>
        </FooterTemplate>
    </asp:Repeater>

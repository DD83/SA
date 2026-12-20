<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="BoxFunzioni.ascx.vb" Inherits="SAWeb.BoxFunzioni" %>
<Gec:GePannello runat="server" ID="pnl_Attivita" Titolo="<%$ Resources:Common, ltl_Attivita%>" StileCentrale="false" ImageUrl="~/images/master/attivita.png">
 
    <asp:Repeater ID="rp_BoxFunzioni" runat="server">
            <HeaderTemplate>
                <ul class="Grafico">
            </HeaderTemplate>
            <ItemTemplate>
                <li class="Att">
                    <Gec:GeLinkButton  ID="GeHyperLink1" runat="server" ImageUrl='<%#DataBinder.Eval(Container.DataItem, "LinkImmagine")%>' Text='<%#DataBinder.Eval(Container.DataItem, "Funzione")%>' ToolTip='<%#DataBinder.Eval(Container.DataItem, "DescrizioneEstesa")%>' OnClick="Setta" CommandArgument='<%#DataBinder.Eval(Container.DataItem, "IdFunzione") & "|" & DataBinder.Eval(Container.DataItem, "LinkUrl")&"|" & Eval("CodFunzione")%>' CausesValidation="false" />
                </li>
             </ItemTemplate>
            <FooterTemplate>
                </ul>
            </FooterTemplate>
    </asp:Repeater>	
	    
</Gec:GePannello>

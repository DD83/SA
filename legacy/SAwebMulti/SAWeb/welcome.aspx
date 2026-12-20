<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="welcome.aspx.vb" Inherits="SAWeb.welcome" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello ID="pnl_welcome" runat="server" Titolo="Benvenuto in SA" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_easy" Descrizione="Come iniziare?">
            <br />
            Benvenuto/a <asp:Label ID="lbl_utente" runat="server" Font-Bold="true" />
        </Gec:GeSezione>
        <br />
        <hr />
        <br />
        <asp:UpdatePanel runat="server" ID="up_welcome">
            <ContentTemplate>
                <Gec:GeCheckBox runat="server" ID="chk_NonMostrare" AutoPostback="true" Text="Non mostrare più questa finestra." />
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </Gec:GePannello>
</asp:Content>

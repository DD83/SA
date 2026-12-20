<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AgClienteStep3.aspx.vb" Inherits="SAWeb.AgClienteStep3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Registrazione Nuovo Cliente Completata.  (Passo 3 di 3)" StileCentrale="true">
        
<asp:hiddenfield ID="hIdAgCliente" runat="server" />
<asp:hiddenfield ID="hIdAgVeicolo" runat="server" />
<asp:hiddenfield ID="hIdAgFattura" runat="server" />

        <hr />
        <table border="1">
            <tr>
                <td>
                    <h2>Registrazione Terminata</h2>
                </td>
            </tr>
            <tr>
                <td>
                    Identificativo Cliente:<asp:Label ID="lbIdAgCliente" Font-Bold="true" Text="" runat="server" Visible="true"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <gec:geHyperLink ID="hl_ApriFattura" runat="server" Text="Fattura" Visible="true" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/Modulo.pdf" ImageUrl="~/images/simboli/download.png" />
                </td>
            </tr>
            <tr>
                <th style="vertical-align: top" align="center">
                    <span class="Titolo">Elenco documenti da stampare e firmare</span>
                </th>
            </tr>
            <tr>
                <td align="left">
                    <gec:geHyperLink ID="hl_ApriModulo" runat="server" Text="Modulo di adesione" Visible="true" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/Modulo.pdf" ImageUrl="~/images/simboli/download.png" />
                </td>
            </tr>
            <tr>
                <td align="left">
                    <gec:geHyperLink ID="HyperLink1" runat="server" Text="Condizioni Generali" Visible="true" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/CondizioniGenerali.pdf" ImageUrl="~/images/simboli/download.png" />
                </td>
            </tr>
            <tr>
                <td align="left">
                    <gec:geHyperLink ID="HyperLink2" runat="server" Text="Informativa Privacy" Visible="true" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/InformativaPrivacy.pdf" ImageUrl="~/images/simboli/download.png" />
                </td>
            </tr>
        </table>
        <hr />

<br />
<Gec:GeLabel ID="lbErrore" runat="server" Visible="false" ForeColor="Red"/>

    </Gec:GePannello>
     
    

</asp:Content>

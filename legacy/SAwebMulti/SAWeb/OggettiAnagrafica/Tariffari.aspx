<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Tariffari.aspx.vb" Inherits="SAWeb.Tariffari" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">
     <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_Tariffario%>" StileCentrale="true">

        <asp:UpdatePanel ID="UP_Tipo" runat="server">
            <ContentTemplate>
                  
                <Gec:GeSezione runat="server" ID="sz_generale" Descrizione="<%$ Resources:Common,ltl_TipoTariffario%>" UpdatePanelID="UP_Tipo">
                    <table>
                        <tr>
                            <td style="vertical-align:top">
                                <b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Valori%>" /></b><br />
                                <table  class="ModelloInModelloBordo">
                                    <tr>
                                        <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Valore%>" /></td>
                                        <td>
                                            <Gec:GeTextBox ID="txt_valore" runat="server" TipoCampo="Numerico" Columns="10" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_GiorniPagamento%>" /></td>
                                        <td>
                                            <Gec:GeTextBox ID="txt_GiorniPagamento" runat="server" TipoCampo="Intero" Columns="5" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="vertical-align:top">
                                <b><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Validita%>" /></b><br />
                                <table  class="ModelloInModelloBordo">
                                    <tr>
                                        <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_DataInizio%>" /></td>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataInizio" runat="server" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_DataFine%>" /></td>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataFine" runat="server" TipoCampo="DataBreve" />
                                        </td>

                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Opzioni%>" /></b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_CLOPrincipale%>" /></td>
                                        <td>
                                            <Gec:GeCheckBox ID="chk_Principale" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>                    
                                        <td><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_SenzaVeicoli%>" /></td>
                                        <td>
                                            <Gec:GeCheckBox ID="chk_SenzaVeicoli" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>                    
                                        <td><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_ConFornitoriEsterni%>" /></td>
                                        <td>
                                            <Gec:GeCheckBox ID="chk_ConFornitoriEsterni" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="UP_Salva" runat="server">
            <ContentTemplate>
                <ul id="ul_Salva" class="Bottoni" style="width:100%;text-align:right">
                    <li style="padding-right:50px">
                        <Gec:GeLinkButton ID="cmd_Salva" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_Salva%>" SingoloClickContainer="ul_Salva" />
                    </li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>



    </Gec:GePannello>
</asp:content>

<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="PraticheConVeicoliDaIndividuare.aspx.vb"
    Inherits="SAWeb.PraticheConVeicoliDaIndividuare" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
</asp:content>

<asp:content id="Content2" contentplaceholderid="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Ricerca pratiche con veicoli da individuare" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="UpdatePanel1">
            <ContentTemplate>
                <Gec:GeSezione ID="Sez_Ricerca" runat="server" Descrizione="Ricerca" UpdatePanelID="UpdatePanel1">
                    <table class="Modello">
                        <tr>
                            <td style="vertical-align:top">
                                <b>Sinistro</b><br />
                                <table class="ModelloInModelloBordo">
                                    <tr>
                                        <td>
                                            Data Sinistro
                                            dal <Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" />
                                            al <Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" />
                                        </td>
                                    </tr>
                                </table>   
                            </td>

                        </tr>
                    </table>
                        <br />
                    <Gec:GeLinkButton ID="geabtn_Ricerca" runat="server" Text="Ricerca" Visible="true" ImageUrl="~/images/simboli/search.png" OnClick="RicercaPratica" style="float:right"/>

       <table style="width:100%" runat="server" id="tbl_testa">
        <tr>
            <td><Gec:GeLabel ID="lbl_msg" runat="server" /></td>
            <td align="right"><Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" /></td>
        </tr>
        </table>

                 </Gec:GeSezione>

                <Gec:GeSezione ID="GeSezione1" runat="server" Descrizione="Risultati">


            <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IdDatiDocumento" Caption="Lista pratiche" CaptionWrap="false" PageSize="100" AllowPaging="true"  >
                        <Columns>
                            <asp:TemplateField headertext="Numero pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink2" runat="server" NavigateUrl='<%# "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento")%>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Sinistro">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataSinistro" runat="server" Text='<%#Eval("DataSinistro")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Comune">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Comune" runat="server" Text='<%#Eval("Comune")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Indirizzo incidente">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IndirizzoIncidente" runat="server" Text='<%#Eval("IndirizzoIncidente")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Corpo Intervenuto<br />(Chiamante)">
                               <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Chiamante" runat="server" Text='<%#Eval("Chiamante")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Veicoli">
                               <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Veicoli" runat="server" Text='<%#Eval("Veicoli")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Stato Pratica">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_StatoPratica" runat="server" Text='<%#Eval("StatoPratica")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>

                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>

</asp:content>

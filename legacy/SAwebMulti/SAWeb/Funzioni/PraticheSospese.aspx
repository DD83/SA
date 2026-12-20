<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PraticheSospese.aspx.vb" Inherits="SAWeb.PraticheSospese" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<asp:Literal ID="Literal71" runat="server" Text="<%$ Resources:Common,ltl_Polizza%>" />
 <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_InterventiComplessi%>" StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="<%$ Resources:Common,ltl_ListaPraticheSospese%>" >

                    <Gec:GeGridView ID="dg_Pratiche" runat="server" OnRowCommand="dg_Pratiche_RowCommand" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id" Caption="Pratiche sospese" CaptionWrap="false" PageSize="100" AllowPaging="true"  >
                        <Columns>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_NumeroPratica%>">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Eval("ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Eval("Numero") %>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_DataSinistro%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataSinistro" runat="server" Text='<%#Eval("DataCreazione")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_Provincia%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Provincia" runat="server" Text='<%#Eval("Zona.Provincia")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_Comune%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Comune" runat="server" Text='<%#Eval("Zona.Comune")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_IndirizzoIncidente%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IndirizzoIncidente" runat="server" Text='<%#Eval("IndirizzoIncidente")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_UtenteIncaricato%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_UtenteIncaricato" runat="server" Text='<%#Eval("UtenteIncaricato")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_DataPresaInCarico%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataPresaInCarico" runat="server" Text='<%#Eval("DataPresaInCarico")%>' TipoCampo="DataEstesa" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_MotivoSospensione%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_MotivoSospensione" runat="server" Text='<%#Eval("MotivoSospensione")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_Azioni%>">
                                <ItemTemplate>
                                    <Gec:GeLinkButton runat="server" ID="cmd_TolgiSospensione" CommandName="TolgiSospensione" CommandArgument='<%#Eval("ID")%>' Text="<%$ Resources:Common,ltl_TogliSospensione%>"/>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <br />
                    <table class="Modello">
                        <tr>
                            <td style="white-space:nowrap">
                                 <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
                            </td>        
                    </table>
                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
</Gec:GePannello>         
</asp:Content>

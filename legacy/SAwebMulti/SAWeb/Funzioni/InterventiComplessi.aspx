<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="InterventiComplessi.aspx.vb" Inherits="SAWeb.InterventiComplessi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Interventi complessi" StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="lista degli interventi complessi" >

                    <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id" Caption="Interventi complessi" CaptionWrap="false" PageSize="100" AllowPaging="true"  >
                        <Columns>
                            <asp:TemplateField headertext="Numero pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Eval("ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Eval("Numero") %>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Sinistro">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataSinistro" runat="server" Text='<%#Eval("DataCreazione")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Provincia">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Provincia" runat="server" Text='<%#Eval("Zona.Provincia")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Comune">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Comune" runat="server" Text='<%#Eval("Zona.Comune")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Indirizzo incidente">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IndirizzoIncidente" runat="server" Text='<%#Eval("IndirizzoIncidente")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
 <%--                            <asp:TemplateField headertext="Veicoli">
                               <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Veicoli" runat="server" Text='<%#Eval("TipoPratica")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField headertext="Richiesta Attestazione Servizio">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataRichiestaAttestazioneServizio" runat="server" Text='<%#Eval("DataRichiestaAttestazioneServizio")%>' TipoCampo="DataEstesa" />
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

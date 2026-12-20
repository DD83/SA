<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RichiesteISVAP.aspx.vb" Inherits="SAWeb.RichiesteISVAP" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Richieste" StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="lista delle pratiche CONSAP"  UpdatePanelID="UPdatep">

                    <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id"  CaptionWrap="false" >
                        <Columns>
                            <asp:TemplateField headertext="Ok">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Selezione" runat="server" OnCheckedChanged="AggiornaDataVerifica"  />
                                    <Gec:GeLabel ID="lbl_IDPraticaDaFatturare" runat="server" Text='<%#Eval("ID")%>' Visible="false" />
                                </itemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="Escludi">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Escludi" runat="server" OnCheckedChanged="AggiornaDatiVerifica" CampoDB="Esclusa"  />
                                    <%--<Gec:GeLabel ID="lbl_IDPraticaDaFatturare" runat="server" Text='<%#Eval("ID")%>' Visible="false" />--%>
                                </itemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField headertext="Numero pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Eval("Pratica.ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Eval("Pratica.Numero") %>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Data Sinistro">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataSinistro" runat="server" Text='<%#Eval("Pratica.DataCreazione")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Provincia">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Provincia" runat="server" Text='<%#Eval("Pratica.Zona.Provincia")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Comune">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Comune" runat="server" Text='<%#Eval("Pratica.Zona.Comune")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Indirizzo incidente">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IndirizzoIncidente" runat="server" Text='<%#Eval("Pratica.IndirizzoIncidente")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="Stato Amministrativo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_StatoAmministrativo" runat="server" Text='<%#Eval("Pratica.StatoAmministrativo")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Giorni sollecito">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_GiorniSollecito" runat="server" OnTextChanged="AggiornaDatiVerifica" CampoDB="GiorniSollecito" Text='<%#Eval("GiorniSollecito")%>' Columns="5" />
                                </itemTemplate>
                            </asp:TemplateField>
                         </Columns>
                    </Gec:GeGridView>
                    <br />
                    <table class="Modello">
                        <tr>
                            <td style="white-space:nowrap">
                                 <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
                                
                            </td>
                            </tr>
                            <tr>
                            <td style="white-space:nowrap">
                                <Gec:GeLinkButton id="cmd_Genera" runat="server" Text="Stampa e invia automaticamente tramite FAX o escludi le richieste" ImageUrl="~/images/master/bottoni/Check.png" />
                            </td>
                        </tr>

                            <tr>
                            <td style="white-space:nowrap">
<Gec:GeRisorsaManager runat="server" ID="grm_file" SolaLettura="true" Apribile="true" MostraLinkTestuale="true" />
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
</Gec:GePannello>         
</asp:Content>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="VerificaVerbali.aspx.vb" Inherits="SAWeb.VerificaVerbali" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common, ltl_VerificaVerbali%>" StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="<%$ Resources:Common, ltl_ListaDeiVerbali%>" >

                    <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id" Caption="<%$ Resources:Common, ltl_VerbaliDaVerificare%>" CaptionWrap="false" >
                        <Columns>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_Ok%>">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Selezione" runat="server" OnCheckedChanged="AggiornaDataVerifica"  />
                                    <Gec:GeLabel ID="lbl_IDPraticaDaFatturare" runat="server" Text='<%#Eval("ID")%>' Visible="false" />
                                </itemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="<%$ Resources:Common, ltl_Verbale%>" ItemStyle-VerticalAlign="Top">
                                    <ItemTemplate>
                                        <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="false" />
                                    </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_Str%>" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:literal id="ltr_controllo" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="<%$ Resources:Common, ltl_NumeroPratica%>">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Eval("Pratica.ID") %>' ImageUrl="~/images/simboli/link.png" Text='<%#Eval("Pratica.Numero") %>' Font-Bold="true" Target="_blank" />
                                    <br />
                                    <Gec:GeHyperLink ID="GeHyperLink2" runat="server" NavigateUrl='<%# "~/Funzioni/VerificaVerbaliNewGest.aspx?codfun=NewVerbG1&IdDatidoc=" & Eval("Pratica.ID")%>' ImageUrl="~/images/simboli/link.png"  Text='<%#String.Format("New {0}", Eval("Pratica.Numero"))%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_DataSinistro%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataSinistro" runat="server" Text='<%#Eval("Pratica.DataCreazione")%>' TipoCampo="DataEstesa" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_Provincia%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Provincia" runat="server" Text='<%#Eval("Pratica.Zona.Provincia")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_Comune%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Comune" runat="server" Text='<%#Eval("Pratica.Zona.Comune")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_IndirizzoIncidente%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IndirizzoIncidente" runat="server" Text='<%#Eval("Pratica.IndirizzoIncidente")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_Veicoli%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Veicoli" runat="server" Text='<%#Eval("TipoPratica")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_DataModulo%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataAcquisizioneVerbale" runat="server" Text='<%#Eval("Pratica.DataAcquisizioneVerbale")%>' TipoCampo="DataEstesa" />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="<%$ Resources:Common, ltl_StatoAmministrativo%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_StatoAmministrativo" runat="server" Text='<%#Eval("Pratica.StatoAmministrativo")%>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_Sosp%>">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Sospeso" runat="server" OnCheckedChanged="AggiornaDatiVerifica" CampoDB="VerbaleSospeso" Checked='<%#Eval("VerbaleSospeso")%>' />
                                </itemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common, ltl_MotivoSospensione%>">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_MotivoSospensione" TextMode="MultiLine" Rows="3"  runat="server" OnTextChanged="AggiornaDatiVerifica" CampoDB="MotivoSospensione" Text='<%#Eval("MotivoSospensione")%>' />
                                </itemTemplate>
                            </asp:TemplateField>
                         </Columns>
                    </Gec:GeGridView>
                    <br />
                    <table class="Modello">
                        <tr>
                            <td style="white-space:nowrap">
                                <b><asp:Literal runat="server" ID="ltr_messaggio1" text="<%$ Resources:Common, ltl_NessunVerbaleDaVerificare%>" /></b>
                                <b>
                                    <asp:Literal runat="server" ID="ltr_messaggio2Inizi" text="<%$ Resources:Common, ltl_Selezionati%>"/>
                                    <asp:Literal runat="server" ID="ltr_messaggio2Verbali"/>
                                    <asp:Literal runat="server" ID="ltr_messaggio2centro" text="<%$ Resources:Common, ltl_su%>"/>
                                    <asp:Literal runat="server" ID="ltr_messaggio2TotaleVerbali"/>
                                    <asp:Literal runat="server" ID="ltr_messaggio2Fine" text="<%$ Resources:Common, ltl_VerbaliDaVerificare%>"/>
                                </b>
                            </td>
                            </tr>
                            <tr>
                            <td style="white-space:nowrap">
                                <Gec:GeLinkButton id="cmd_Verifica1" runat="server" Text="<%$ Resources:Common, ltl_Completa1VerificaPerIVerbaliSelezionati%>" ImageUrl="~/images/master/bottoni/Check.png" />
                                <Gec:GeLinkButton id="cmd_Verifica2" runat="server" Text="<%$ Resources:Common, ltl_Completa2VerificaPerIVerbaliSelezionati%>" ImageUrl="~/images/master/bottoni/Check.png" />
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
</Gec:GePannello>         
</asp:Content>
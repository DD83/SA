<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RiscontroLettereRC.aspx.vb" Inherits="SAWeb.RiscontroLettereRC" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Riscontro Lettere R.C." StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="lista delle lettere ricevute" >

               <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id" Caption="Lettere controparte da verificare" CaptionWrap="false" >
                        <Columns>
                            <asp:TemplateField headertext="Invia Sollecito">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_InvioSollecito" runat="server" OnCheckedChanged="AggiornaDatiVeicoli" CampoDB="InvioSollecito" Checked='<%#Eval("InvioSollecito")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Assicurazione">
                                <ItemTemplate>
                                    <%# Eval("Proforma.pratica.Veicoli(0).Assicurazione.Persona.Denominazione")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="Numero proforma">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Eval("Proforma.ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla proforma" Text='<%#Eval("Proforma.Numero") %>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="Data Sinistro">
                                <ItemTemplate>
                                <Gec:GeLabel ID="lbl_DataCreazione" runat="server" TipoCampo="DataBreve" Text='<%# Eval("Proforma.pratica.datacreazione")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="Targa">
                                <ItemTemplate>
                                    <%# Eval("Proforma.pratica.Veicoli(0).Targa")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Invio lettera RC">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataInvioLetteraRC" runat="server" TipoCampo="DataBreve" Text='<%# Eval("Proforma.pratica.Veicoli(0).DataInvioLetteraRC")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Numero solleciti">
                                <ItemTemplate>
                                    <%# Eval("Proforma.pratica.Veicoli(0).NumeroSolleciti")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Ultimo sollecito">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataUltimoSollecito" runat="server" TipoCampo="DataBreve" Text='<%# Eval("Proforma.pratica.Veicoli(0).DataUltimoSollecito")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                         </Columns>
                       </Gec:GeGridView>

                    <br />
                </Gec:GeSezione>
                                    </ContentTemplate>
                        </asp:UpdatePanel> 
                <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
    <asp:UpdatePanel ID="up_Comandi" runat="server">
        <ContentTemplate>
                    <table class="Modello">
                        <tr>
                            <td style="white-space:nowrap">
                                 <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
                            </td>
                            </tr>
                            <tr>
                            <td style="white-space:nowrap">
                                <Gec:GeLinkButton id="cmd_LettereRC" runat="server" Text="Stampa sollecito lettera R.C." ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="UPdatep" />
                            </td>
                        </tr>
                    </table>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmd_LettereRC" />
        </Triggers>
    </asp:UpdatePanel> 
    </Gec:GeSezione>
</Gec:GePannello>         
</asp:Content>

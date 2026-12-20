<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GestioneLettereRC.aspx.vb" Inherits="SAWeb.GestioneLettereRC" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Gestione Lettere R.C." StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="lista delle lettere ricevute" >

                    <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id" Caption="Lettere controparte da verificare" CaptionWrap="false" >
                        <Columns>
                            <asp:TemplateField HeaderText="Lettera R.C." ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                        <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="false" />
                                    </ItemTemplate>
                            </asp:TemplateField>
                           <asp:TemplateField headertext="Numero proforma" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Eval("Proforma.ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla proforma" Text='<%#Eval("Proforma.Numero") %>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Veicoli">
                                <ItemTemplate>
                                    <asp:Repeater ID="rp_Veicoli" runat="server" >
                                        <headertemplate>
                                            <table cellpadding="0" cellspacing="0" style="margin:0;padding:0">
                                        </headertemplate>
                                        <ItemTemplate>
                                                <tr>
                                                    <td>Assicurazione</td>
                                                    <td colspan="3"><b><%# Eval("Assicurazione.Persona.Denominazione")%></b></td>
                                                     <td align="right">Targa</td>
                                                    <td><b><%# Eval("Targa")%></b></td>
                                                </tr>
                                                <tr>
                                                    <td>Ricezione <br />Lettera Controparte</td>
                                                    <td>

                                                    <Gec:GeTextBox ID="txt_DataRicezioneLetteraControparte"  runat="server" OnTextChanged="AggiornaDatiVeicoli" CampoDB="DataRicezioneLetteraControparte" Text='<%#Eval("DataRicezioneLetteraControparte")%>' TipoCampo="DataBreve" />
                                                    <Gec:GeLinkButton ID="Cmd_DataRicezioneLetteraControparte" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="txt_DataRicezioneLetteraControparte"/>

                                                    </td>
                                                    <td>Responsabile Civile</td>
                                                    <td>
                                                    <Gec:GeCheckBox ID="chk_ResponsabileCivile" runat="server" OnCheckedChanged="AggiornaDatiVeicoli" CampoDB="ResponsabileCivile" Checked='<%#Eval("ResponsabileCivile")%>' />
                                                    </td>
                                                    <td>% Responsabilità</td>
                                                    <td>
                                                    <Gec:GeTextBox ID="txt_PercentualeResponsabilita" Columns="5"  runat="server" OnTextChanged="AggiornaDatiVeicoli" CampoDB="PercentualeResponsabilità" Text='<%#Eval("PercentualeResponsabilità")%>' TipoCampo="Numerico" />
                                                    </td>
                                                </tr>
                                        </ItemTemplate>
                                        <SeparatorTemplate>
                                                <tr>
                                                    <td colspan="6"><hr /></td>
                                                </tr>
                                        </SeparatorTemplate>
                                        <footertemplate>
                                            </table>
                                        </footertemplate>
                                    </asp:Repeater>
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
                                <Gec:GeLinkButton id="cmd_LettereRC" runat="server" Text="Stampa lettere R.C." ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="UPdatep" />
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

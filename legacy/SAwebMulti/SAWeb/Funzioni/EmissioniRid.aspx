<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="EmissioniRid.aspx.vb" Inherits="SAWeb.EmissioniRid" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Disposizioni RID" StileCentrale="true">
   <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
              <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="UPdatep">
                    <table>
                        <tr>
                            <td>Mese di riferimento</td>
                            <td><Gec:GeTextBox runat="server" ID="txt_data" Obbligatorio="true" TipoCampo="DataBreve" /></td>
                        </tr>
                        <tr>
                            <td colspan="2"></td>
                            <td><Gec:GeLinkButton id="cmd_Cerca" runat="server" Text="Cerca" ImageUrl="~/images/simboli/view_16x16.png" /></td>
                        </tr>
                    </table>
                
                </Gec:GeSezione>

                    <Gec:GeGridView ID="dg_CLO" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="id"  CaptionWrap="false" >
                        <Columns>
<%--                           <asp:TemplateField headertext="Escludi">
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Escludi" runat="server" OnCheckedChanged="AggiornaDatiVerifica" CampoDB="Esclusa"  />
                                    <Gec:GeLabel ID="lbl_IDfornitore" runat="server" Text='<%#Eval("IDFornitore")%>' Visible="false" />
                                </itemTemplate>
                           </asp:TemplateField>
--%>                           <asp:TemplateField headertext="Nominativo">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=ModCLO&ID=" & Eval("Fornitore.ID") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai nell'anagrafica del fornitore" Text='<%#Eval("Fornitore.Persona.Denominazione") %>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Intestatario Conto Corrente">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IntestazioneCC" runat="server" Text='<%#Eval("Fornitore.IntestazioneCC")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="IBAN">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_IBAN" runat="server" Text='<%#Eval("Fornitore.IBAN")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="DataPrimaRata" HeaderText="Data prima rata" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="NumeroRate" HeaderText="Numero rate" />
                            <asp:BoundField DataField="DataUltimaRata" HeaderText="Data ultima rata"  DataFormatString="{0:d}" />
                            <asp:BoundField DataField="ImportoTotale" HeaderText="Importo totale"  DataFormatString="{0:c}" />
                            <asp:BoundField DataField="ImportoRata" HeaderText="Importo rata"  DataFormatString="{0:c}" />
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
                                <Gec:GeLinkButton id="cmd_Genera" runat="server" Text="Genera file da trasmettere all'istituto bancario" ImageUrl="~/images/master/bottoni/Check.png" />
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

<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="VisioneRichiestaVerbaliIntegrali.aspx.vb" Inherits="SAWeb.VisioneRichiestaVerbaliIntegrali" %>
<%@ Register src="../ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
 <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" >
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Tipo Invio Richiesta</td>
                                <td colspan="4">
                                    <Gec:GeRadioButtonList ID="rdl_TipoInvio" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="Manuale" Value="False" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Automatico" Value="True"></asp:ListItem>
                                    </Gec:GeRadioButtonList>
                                </td>
                                
                            </tr>
                            <tr>
                                <td>Data Richiesta</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="txt_DataDa" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="txt_DataA" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                        <tr>
                                <td>Tipo autorità "Verbale Integrale"</td>
                                <td colspan="4" ><Gec:GeDropDownList ID="ddl_TipoFornitore" runat="server"  /></td>
                            </tr>
                           <tr>
                                <td>Autorità "Verbale Integrale"</td>
                                <td colspan="4"><Gec:GeTextBox ID="txt_Verbalizzante" runat="server"/></td>
                            </tr>
                            <tr>
                                <td>Regione</td>
                                <td colspan="4"><Gec:GeTextBox ID="txt_Regione" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>
                            <tr>
                                <td>Provincia</td>
                                <td colspan="4"><Gec:GeTextBox ID="txt_Provincia" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>
                            <tr>
                                <td>Comune</td>
                                <td colspan="4"><Gec:GeTextBox ID="txt_Comune" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>
                            </table>
                        <br />


                <Gec:GeLinkButton ID="lnk_Cerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" /></li>
                <Gec:GeLinkButton ID="cmd_export" runat="server" Text="Export su excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="ul_Bottoni" /></li>



        </Gec:GeSezione>
        <Gec:GeSezione runat="server" ID="Sez_Lista" Descrizione="Criteri di selezione" >
          <Gec:GeGridView ID="GridView1"  runat="server" AutoGenerateColumns="False"  CellPadding="3">
                <Columns>
                 <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmd_Elimina" runat="server" CausesValidation="false" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" OnClick="EliminaElemento" />
                        </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Rif.">
                        <ItemTemplate>
                           <Gec:GeLabel ID="lbl_ID" Text='<%#Eval("IDRichietaInviata")%>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sollecito" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                           <asp:image ID="img_sollecito" ImageUrl="~/images/simboli/repeat.png" runat="server" Visible='<%#Eval("sollecito") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Penale" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                           <asp:image ID="img_penale" ImageUrl="~/images/simboli/legale.png" runat="server" Visible='<%#Eval("penale") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Stato Invio" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                           <asp:Label runat="server" ID="lbl_StatoInvio"  Text='<%#Eval("StatoInvio")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Fax Server" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                           Data invio:<%#Eval("FX_DT_INVIO")%>
                            <br />
                           Stato:<%#Eval("FX_Stato")%>
                            <br />
                           Errore:<%#Eval("FX_Errore")%>
                        </ItemTemplate>
                    </asp:TemplateField>                    <asp:BoundField DataField="DataCreazione" HeaderText="Data Richiesta"  />
                     <asp:TemplateField HeaderText="Ente">
                        <ItemTemplate>
                           <Gec:GeLabel ID="lbl_Ente" Text='<%#Eval("Ente")%>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Regione">
                        <ItemTemplate>
                           <!--"Ente.Persona.IndirizzoResidenza.regione"-->
                            <Gec:GeLabel ID="GeLabel1" Text='<%#Eval("regione")%>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Provincia">
                        <ItemTemplate>
                           <Gec:GeLabel ID="lbl_Provincia" Text='<%#Eval("provincia")%>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="comune">
                        <ItemTemplate>
                           <Gec:GeLabel ID="lbl_Comune" Text='<%#Eval("comune")%>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Allegato">
                        <ItemTemplate>
                           <%--<Gec:GeRisorsaManager ID="Ris_Allegato" SolaLettura="true" MostraLinkTestuale="true" runat="server" />--%>
                            <Gec:GeHyperLink ID="LinkTestuale" runat="server" Text='Vedi allegato' target="_blank" navigateurl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}",SAApplication.Utility.Crypt.EncryptQueryString(eval("IdRisorsa")))%>'  />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
        </Gec:GeGridView>
     </Gec:GeSezione>
</asp:Content>

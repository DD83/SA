<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SollecitiVerbaliIntegrali.aspx.vb" Inherits="SAWeb.SollecitiVerbaliIntegrali" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="Elenco richiesta verbale" StileCentrale="true">
        <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di selezione" >
            <table class="Modello">
                <tr>
                    <td style="vertical-align:top">
                        <b>Sinistro</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td>Data Sinistro</td>
                                <td>dal</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroDal" runat="server" TipoCampo="DataBreve" /></td>
                                <td>al</td>
                                <td><Gec:GeTextBox ID="getxt_DataSinistroAL" runat="server" TipoCampo="DataBreve" /></td>
                            </tr>
                            <tr>
                                <td>Regione</td><td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_Regione" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>                            <tr>
                                <td>Provincia</td><td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_Provincia" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>                            <tr>
                                <td>Comune</td><td></td>
                                <td colspan="3"><Gec:GeTextBox ID="txt_Comune" runat="server" TipoCampo="Testuale" Columns="35" /></td>
                            </tr>
                              <tr>
                                <td>Stato proforma</td><td></td>
                                <td colspan="2"><Gec:GeDropDownList ID="ddl_StatoProforma" runat="server"  /></td>
                                <td><Gec:GeCheckBox ID="chk_NonFatturate" runat="server" Text="Non Fatturate" /></td>
                            </tr>
                        </table>             
                    </td>
                    <td style="vertical-align:top">
                        <b>Corpi intervenuti</b><br />
                        <table class="ModelloInModelloBordo">
                        <tr>
                                <td>Tipo autorità "Verbale Integrale"</td>
                                <td></td>
                                <td><Gec:GeDropDownList ID="ddl_TipoFornitore" runat="server"  /></td>
                            </tr>
                           <tr>
                                <td>Autorità "Verbale Integrale"</td>
                                <td></td>
                                <td><Gec:GeTextBox ID="getxt_Verbalizzante" runat="server"/></td>
                            </tr>
                        </table>
                    </td>
                    <td style="vertical-align:top">
                        <b>Veicoli</b><br />
                        <table class="ModelloInModelloBordo">
                            <tr>
                                <td colspan="2"><Gec:GeCheckBox ID="Chk_RespCivile" runat="server" Text="Responsabilità Civile" /></td>
                            </tr>
                            <tr>
                                <td colspan="2"><Gec:GeCheckBox ID="Chk_NoRespCivile" runat="server" Text="Senza Responsabilità Civile" /></td>
                            </tr>
                            <tr>
                                <td colspan="2"><Gec:GeCheckBox ID="Chk_Infragruppo" runat="server" Text="Infra-gruppo" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>
        <asp:UpdatePanel ID="up_Comandi" runat="server" >
                <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi" UpdatePanelID="up_Comandi">
            
                    <ul id="ul_Bottoni" class="Bottoni">
                     <li><Gec:GeLinkButton id="cmd_Ricerca" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png"  /></li>
                        <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png"  /></li>
                    </ul>
               
        </Gec:GeSezione>
         </ContentTemplate>
               <%-- <Triggers>
                    <asp:PostBackTrigger ControlID="cmd_stampa" />
                </Triggers>--%>
            </asp:UpdatePanel>
       <Gec:GeSezione runat="server" ID="Sez_Lista" Descrizione="Lista">
       <asp:UpdatePanel ID="Up_Pnl" runat="server" >
       <ContentTemplate>
       <br />
       <asp:Label runat="server" ID="lbl_messaggio" Text="Attenzione! Saranno mostrati solo i primi 100 risultati" ForeColor="Red" Font-Bold="true" />
       <br />
       <br />
       <AjaxTool:Accordion
                ID="Accordion_RichiestaVerbali"
                runat="Server"
                TransitionDuration="100"   
                FramesPerSecond="200"  
                FadeTransitions="false"   
                RequireOpenedPane="false"   
               >
                    <HeaderTemplate>
                        <Gec:GeLinkButton ID="cmd_EliminaEnte" CommandName="Delete" CommandArgument='<%#Eval("IDEnte")%>'  runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" />
                        <Gec:GeLinkButton ID="link_Titolo" runat="server" ImageUrl="~/images/simboli/policeman_16x16.png" Text='<%#Eval("Ente")%>' ToolTip='<%#Eval("Ente")%>' />
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:HiddenField runat="server" id="HF_Ente" value='<%#Eval("IDEnte")%>' />
                        
                       <Gec:GeGridView ID="GridView1" DataKeyNames="NumeroPratica,Targa" runat="server" AutoGenerateColumns="False"  CellPadding="3">
                                <Columns>

                                    <asp:TemplateField>
                                    <ItemTemplate>
                                        <Gec:GeLinkButton ID="cmd_EliminaVeicolo" CommandName="Delete" OnCommand="Elimina" CommandArgument='<%#Eval("NumeroPratica") & "," & Eval("Targa")%>'  runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" />
                                    </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="NumeroPratica" HeaderText="Protocollo"  />
                                    <asp:ImageField DataImageUrlField="url" HeaderText="Penale" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="DataRichiesta" HeaderText="Data Richiesta"  />
                                    <asp:BoundField DataField="DataSinistro" HeaderText="Data Sinistro"  />
                                    <asp:BoundField DataField="IndirizzoIncidente" HeaderText="Indirizzo Incidente" />
                                    <asp:BoundField DataField="Targa" HeaderText="Targa"  />
                                    <asp:BoundField DataField="Assicurazione" HeaderText="Assicurazione"  />
                                </Columns>
                        </Gec:GeGridView>
                    </ContentTemplate>
                </AjaxTool:Accordion>
       
         
            </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

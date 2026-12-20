<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GestioneCartaServizi.aspx.vb" Inherits="SAWeb.GestioneCartaServizi" title="Cestione Carte Servizi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello ID="pnl_GestAgenzia" runat="server" Titolo="Gestione Agenzia">
        <Gec:GeSezione ID="sez_Pagamento" runat="server" Descrizione="Dettaglio importi">
            <table class="Modello"">
                <tr>
                    <th>Agenzia:</i></th>
                    <td colspan="5"><Gec:GeLabel runat="server" ID="lbl_agenzia" CampoDB="Agenzia" /></td>
                </tr>
                <tr>
                    <th><i>Carte emesse dal:</i></th>
                    <td><Gec:GeLabel runat="server" ID="lbl_dal" TipoCampo="DataBreve" CampoDB="CompetenzaDal" /></td>
                    <th style="text-align:center"><i>al:</i></th>
                    <td colspan="3"><Gec:GeLabel runat="server" ID="lbl_al" TipoCampo="DataBreve" CampoDB="CompetenzaAl" /></td>
                    <td rowspan="2" valign="top">
                        <asp:HyperLink id="hl_IdRisorsaImmagine" runat="server" CssClass="previewPopup" Target="_blank" Text="&nbsp;Allegato"
                        ImageUrl="~/images/tipifile/pdf.png"   
                        NavigateUrl="#" />
                    </td>
                </tr>
                <tr>
                    <th><i>Totale fatturato:</i></th>
                    <td><Gec:GeLabel runat="server" ID="lbl_Fatturato" TipoCampo="Valuta" CampoDB="FatturatoClienti" /></td>
                    <th><i>Provvigione:</i></th>
                    <td><Gec:GeLabel runat="server" ID="lbl_Provvigione" TipoCampo="Valuta" CampoDB="ProvvigioneAgente" /></td>
                    <th><i>Competenza SA:</i></th>
                    <td><Gec:GeLabel runat="server" ID="lbl_CompetenzaSA" TipoCampo="Valuta" CampoDB="CompetenzaSA" /></td>
                </tr>
            </table>
            <br />
            <br />
        </Gec:GeSezione>
        <Gec:GeSezione ID="sez_Registrazioni" runat="server" Descrizione="Registrazioni">

            <table class="Modello" style="width:70%">
                <tr>
                    <td style="width:50%">
                        <b><i>Residuo da incassare:</i></b> <Gec:GeLabel runat="server" ID="lbl_ResiduoDaIncassare"  TipoCampo="Valuta" CampoDB="ResiduoDaIncassare"  />
                         <br />      
                        <br />     
                        <Gec:GeGridView runat="server" ID="dg_Incassi" AutoGenerateColumns="false" ShowFooter="true">
                            <Columns>
                               <asp:TemplateField>
                                    <ItemTemplate>
                                        <Gec:GeLinkButton ID="cmd_RimuoviIncasso" runat="server" Text="Rimuovi" OnClick="RimuoviIncasso" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Rimuovi questo incasso" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Data incasso" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <Gec:GeTextBox ID="txt_DataIncasso" CampoDB="DataIncasso"  OnTextChanged="ValueChangedDG" runat="server" Text='<%#Eval("DataIncasso")%>' TipoCampo="DataBreve" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bonifico" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                                    <ItemTemplate>
                                        <Gec:GeTextBox ID="txt_ImportoLiquidato" CampoDB="ImportoIncassato" OnTextChanged="ValueChangedDG" runat="server" Text='<%#Eval("ImportoIncassato")%>' TipoCampo="Valuta" Columns="15" />
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <Gec:GeLiteral ID="ltr_totale" runat="server" TipoCampo="Valuta" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </Gec:GeGridView>
    
                        <Gec:GeLinkButton ID="cmd_AggiungiIncasso" runat="server" CausesValidation="false" OnClick="AggiungiIncasso" Text="Aggiungi incasso" ImageUrl="~/images/simboli/add1_16x16.png" />
                 
                    </td>
                    <td style="width:50%">            
                       <b><i>Fattura da ricevere:</i></b> <Gec:GeLabel runat="server" ID="lbl_FatturaDaRicevere" TipoCampo="Valuta" CampoDB="FattureDaRicevere" />
                        <br />
                        <br />
                        <Gec:GeGridView runat="server" ID="dg_Fatture" AutoGenerateColumns="false" ShowFooter="true">
                            <Columns>
                               <asp:TemplateField>
                                    <ItemTemplate>
                                        <Gec:GeLinkButton ID="cmd_RimuoviFattura" runat="server" Text="Rimuovi" OnClick="RimuoviFattura" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Rimuovi questa fattura" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Data Fattura" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <Gec:GeTextBox ID="txt_DataFattura" CampoDB="DataFattura"  OnTextChanged="ValueChangedDG" runat="server" Text='<%#Eval("DataFattura")%>' TipoCampo="DataBreve" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Numero Fattura">
                                    <ItemTemplate>
                                        <Gec:GeTextBox ID="txt_NumeroFattura" CampoDB="NumeroFattura"  OnTextChanged="ValueChangedDG"  runat="server" Text='<%#Eval("NumeroFattura")%>' Columns="10"  />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Importo" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                                    <ItemTemplate>
                                        <Gec:GeTextBox ID="txt_ImportoFattura" CampoDB="ImportoFattura" OnTextChanged="ValueChangedDG" runat="server" Text='<%#Eval("ImportoFattura")%>' TipoCampo="Valuta" Columns="15" />
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <Gec:GeLiteral ID="ltr_totale" runat="server" TipoCampo="Valuta" />
                                    </FooterTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </Gec:GeGridView>
                        <Gec:GeLinkButton ID="cmd_AggiungiFattura" runat="server" CausesValidation="false" OnClick="AggiungiFattura" Text="Aggiungi Fattura" ImageUrl="~/images/simboli/add1_16x16.png" />
                    </td>
                </tr>

            </table>
            <br />
           <ul id="ul_Bottoni" class="Bottoni">
                <li><b><Gec:GeLinkButton ID="cmd_SavaInBozza" runat="server" Text="Salva le registrazioni" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul_Bottoni" /></b></li>
            </ul>
            <br />

        </Gec:GeSezione>

        <Gec:GeSezione ID="sez_CarteEmesse" runat="server" Descrizione="Carte emesse">
                                <Gec:GeGridView runat="server" ID="gv_dettaglio" AllowPaging="true" AutoGenerateColumns="false" Caption="Riepilogo"  PageSize="35" >
                                    <Columns>
                                        <asp:BoundField DataField="NumFattura" HeaderText="Num. Fattura" />
                                        <asp:BoundField DataField="DataFattura" HeaderText="Data Fattura" DataFormatString="{0:d}" />
                                        <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                                        <asp:BoundField DataField="TipoVeicTariffa" HeaderText="Tipologia" />
                                        <asp:BoundField DataField="Targa" HeaderText="Targa"  />
                                        <asp:BoundField DataField="Scadenza" HeaderText="Scadenza" DataFormatString="{0:d}" />
                                        <asp:BoundField DataField="TotFattura" HeaderText="Totale" DataFormatString="{0:c}" />
                                    </Columns>
                                </Gec:GeGridView>
        </Gec:GeSezione>
    </Gec:GePannello>
</asp:Content>

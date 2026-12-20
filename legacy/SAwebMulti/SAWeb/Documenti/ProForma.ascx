<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProForma.ascx.vb" Inherits="SAWeb.ProForma" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/ComponentiDocumenti/GestioneVeicoli.ascx" TagName="GestioneVeicoli" TagPrefix="uc1" %>
<%@ Register Src="~/ComponentiTemplate/ComponentiDocumenti/GestioneFornitoriIntervenuti.ascx" TagName="GestioneFornitoriIntervenuti" TagPrefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="uc2" %>

<asp:UpdatePanel ID="UP_Ricerca" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="GeSezioneRicerca" runat="server" CodiceSezione="RICERCA" Descrizione="<%$ Resources:Common,ltl_RicercaPratica%>" DefaultButton="cmd_cerca" UpdatePanelID="UP_Ricerca">
            <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Pratica%>" /> <Gec:GeTextBox ID="txt_pratica" runat="server" Obbligatorio="true" TipoCampo="Intero" />&nbsp;&nbsp;
            <Gec:GeLinkButton ID="cmd_cerca" runat="server" ImageUrl="~/images/simboli/search.png" Text="<%$ Resources:Common,ltl_Cerca%>" CausesValidation="true" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="up_Proforma" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="GeSezioneProForma" runat="server" CodiceSezione="PROFORMA" Descrizione="<%$ Resources:Common,ltl_DatiProforma%>" UpdatePanelID="up_Proforma">
            <table>
                <tr>
                    <td>
                              <Gec:GeGridView runat="server" ID="dg_ImportiProForme" AutoGenerateColumns="false" ShowFooter="true">
                <Columns>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Tipologia%>">
                        <ItemTemplate>
                            <Gec:GeHidden ID="HD_IDTipoTariffario" runat="server" CampoDB="IDTipoTariffario" ValoreDB='<%# Eval("IDTipoTariffario") %>' />
                            <Gec:GeLabel ID="lbl_TipoTariffario" runat="server" CampoDB="TipoTariffario" Text='<%#DataBinder.Eval(Container.DataItem, "TipoTariffario.Nome")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Importo%>" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                        <ItemTemplate>
                            <Gec:GeTextBox ID="Valore" CampoDB="Valore" AutoPostBack="true" OnTextChanged="ValueChangedDG" runat="server" Text='<%# Eval("Valore")%>' TipoCampo="Valuta" />
                        </ItemTemplate>
                        <FooterTemplate>
                                <Gec:GeLiteral ID="ltr_totale" runat="server" TipoCampo="Valuta" />
                        </FooterTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>

                    </td>
                    <td>
                        <Gec:GeHyperLink ID="lnk_Iter" runat="server" NavigateUrl="#" ImageUrl="~/images/simboli/Attivita.png" ToolTip="<%$ Resources:Common,ltl_VaiIterLiquidativo%>" Text="<%$ Resources:Common,ltl_VaiIterLiquidativo%>" Font-Bold="true" Target="_blank" Visible="false" />
                    </td>
                </tr>
            </table>
      
            <b><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_TipoPagamento%>" /></b> <Gec:GeDropDownList runat="server" ID="ddl_TipoPagamento" />
            <b><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Numero%>" /></b> <Gec:GeTextBox runat="server" ID="txt_RiferimentoPagamento" CampoDB="RiferimentoPagamento" />
            <b><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Banca%>" /></b> <Gec:GeDropDownList runat="server" ID="ddl_Banca" AutoPostBack="true" />
            <b><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_IBAN%>" /></b> <Gec:GeLiteral runat="server" ID="Ltr_IBAN" CampoDB="IBAN" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>
F
<asp:UpdatePanel ID="Up_ImpLiq" runat="server">
    <ContentTemplate>
        <Gec:GeSezione ID="GeSezioneImportiLiquidati" runat="server" CodiceSezione="ImpLiqui" Descrizione="<%$ Resources:Common,ltl_ImportiLiquidati%>" UpdatePanelID="Up_ImpLiq">
            <Gec:GeGridView runat="server" ID="dg_Liquidazione" AutoGenerateColumns="false" ShowFooter="true">
                <Columns>
                   <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmd_RimuoviPagamento" runat="server" Text="<%$ Resources:Common,ltl_Rimuovi%>" OnClick="RimuoviPagamento" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Rimuovi%>" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Veicolo%>">
                        <ItemTemplate>
                            <Gec:GeDropDownList ID="ddl_Veicolo"  OnSelectedIndexChanged="ValueChangedDG" runat="server" CampoDB="Veicolo.ID" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <Gec:BoundFieldEvoluto HeaderText="<%$ Resources:Common,ltl_ImportoPrevisto%>" ItemStyle-HorizontalAlign="Right" DataField="ImportoPrevisto" DataFormatString="{0:c}" />

                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_ImportoLiquidato%>" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                        <ItemTemplate>
                            <Gec:GeTextBox ID="txt_ImportoLiquidato" CampoDB="ImportoLiquidato" OnTextChanged="ValueChangedDG" runat="server" Text='<%#Eval("ImportoLiquidato")%>' TipoCampo="Valuta" Columns="15" />
                        </ItemTemplate>
                        <FooterTemplate>
                            <Gec:GeLiteral ID="ltr_totale" runat="server" TipoCampo="Valuta" />
                        </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_DataLiquidazione%>" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <Gec:GeTextBox ID="txt_DataLiquidazione" CampoDB="DataLiquidazione"  OnTextChanged="ValueChangedDG" runat="server" Text='<%#Eval("DataLiquidazione")%>' TipoCampo="DataBreve" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_NumeroFattura%>">
                        <ItemTemplate>
                            <Gec:GeTextBox ID="txt_NumeroFattura" CampoDB="NumeroFattura"  OnTextChanged="ValueChangedDG"  runat="server" Text='<%#Eval("NumeroFattura")%>' Columns="10" TipoCampo="Intero"  />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Note%>">
                        <ItemTemplate>
                            <Gec:GeTextBox ID="txt_Note" CampoDB="Note"  OnTextChanged="ValueChangedDG" Columns="20" runat="server" Text='<%#Eval("Note")%>' TextMode="MultiLine" Rows="2" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_ImportoConcordato%>">
                        <ItemTemplate>
                            <Gec:GeTextBox ID="txt_ImportoConcordato" CampoDB="ImportoConcordato"  OnTextChanged="ValueChangedDG" Columns="20" runat="server" Text='<%#Eval("ImportoConcordato")%>' TextMode="MultiLine" Rows="2" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </Gec:GeGridView>
    
            <Gec:GeLinkButton ID="cmd_AggiungiPagamento" runat="server" CausesValidation="false" OnClick="AggiungiPagamento" Text="<%$ Resources:Common,ltl_AddPagamento%>" ImageUrl="~/images/simboli/add1_16x16.png" />
                 
            
        </Gec:GeSezione>
        <div style="text-align:center">

                <Gec:GeLinkButton Font-Size="14px" Font-Underline="true" Font-Bold="true" ForeColor="#003366" ID="cmd_stampaFatturaGestore" runat="server" Text="<%$ Resources:Common,ltl_FatturaGestore%>" ImageUrl="~/images/master/bottoni/Stampa.png" />
            </div>
    </ContentTemplate>
            <Triggers>
                       <asp:PostBackTrigger ControlID="cmd_stampaFatturaGestore" />
           
        </Triggers>
</asp:UpdatePanel>

<Gec:GeSezione runat="server" ID="GeSezioneTipoIncidente" Descrizione="<%$ Resources:Common,ltl_TipoIntervento%>" CodiceSezione="TIPO">
    <Gec:GeRadioButtonList runat="server" ID="rbl_TipoIncidente" CampoDB="IDTipoTariffarioTipoIncidente" RepeatDirection="Horizontal" />
</Gec:GeSezione>

<asp:UpdatePanel ID="Up_InfoAgg" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezione_InformazioniAggiuntiveSversamento" CodiceSezione="INFOAGG" Descrizione="<%$ Resources:Common,ltl_Dettagli%>" UpdatePanelID="Up_InfoAgg">
            <Gec:GeGridView ID="GeGridViewInformazioniAggiuntive" runat="server" AutoGenerateColumns="False" ShowHeader="false">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Literal runat="server" Text='<%#Eval("TipoTariffario.Nome")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeTextBox ID="txt_Tariffario_Valore" AutoPostBack="true" OnTextChanged="ValueChangedDG" runat="server" CampoDB="Valore" TipoCampo="Numerico" />
                            <Gec:GeCheckBox ID="chk_Tariffario_Valore" AutoPostBack="true" OnCheckedChanged="ValueChangedDG" runat="server" CampoDB="Valore" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
            <Gec:GeCheckBox ID="chk_EscludiRichiestaVerbale" runat="server" CampoDB="EscludiRichiestaVerbale" Checked='<%#Eval("Pratica.EscludiRichiestaVerbale")%>' Text="<%$ Resources:Common,ltl_EscludiRicVerbale%>" />
    <%--        <table runat="server" id="Tb_InterventoComplesso">
            <tr>
                                <td colspan="4"><Gec:GeCheckBox ID="chk_InterventoComplesso" runat="server" CampoDB="InterventoComplesso" Checked='<%#eval("Pratica.InterventoComplesso")%>' Text="Intervento Complesso" /></td>
                                </tr>
                  <tr>
                                <td colspan="4"></td>
                   </tr>
                    <tr>

                    <td>Data richiesta attestazione di servizio</td>
                    <td>
                        <Gec:GeTextBox ID="Txt_DataRichiestaAttestazioneServizio" runat="server" AutoPostBack="true" CampoDB="DataRichiestaAttestazioneServizio" TipoCampo="DataEstesa" Text='<%#eval("Pratica.DataRichiestaAttestazioneServizio")%>'/>
                        <Gec:GeLinkButton ID="Cmd_DataRichiestaAttestazioneServizio" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="Txt_DataRichiestaAttestazioneServizio"/>
                    </td>
                    <td>Data ricezione attestazione di servizio</td>
                    <td>
                        <Gec:GeTextBox ID="Txt_DataRicezioneAttestazioneServizio" runat="server" AutoPostBack="true" CampoDB="DataRicezioneAttestazioneServizio" TipoCampo="DataEstesa" Text='<%#eval("Pratica.DataRicezioneAttestazioneServizio")%>'/>
                        <Gec:GeLinkButton ID="Cmd_DataRicezioneAttestazioneServizio" runat="server" OnClick="SetNow" ImageUrl="~/images/simboli/Clock.png" CausesValidation="false" CommandArgument="Txt_DataRicezioneAttestazioneServizio"/>
                    </td>
                </tr>
            </table>--%>

        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<asp:UpdatePanel ID="Up_Veicoli" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneVeicoliCoinvolti" CodiceSezione="VECOI" Descrizione="<%$ Resources:Common,ltl_VeicoliCoinvolti%>" UpdatePanelID="Up_Veicoli">
            <uc1:GestioneVeicoli ID="GestioneVeicoliProForma" runat="server" />
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="<%$ Resources:Common,ltl_Comandi%>">
    <asp:UpdatePanel ID="up_Comandi" runat="server">
        <ContentTemplate>
            <ul id="ul_Bottoni" class="Bottoni">
                <li><Gec:GeLinkButton ID="cmd_Inserisci" runat="server" Text="<%$ Resources:Common,ltl_InserisciProforma%>" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_SavaInBozza" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_EliminaProforma" runat="server" Text="<%$ Resources:Common,ltl_EliminaProforma%>" ImageUrl="~/images/master/bottoni/elimina.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_eliminastima"  runat="server" Text="<%$ Resources:Common,ltl_EliminaStima%>" ImageUrl="~/images/simboli/trashxp_16x16.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_InviaProformaViaPec"   runat="server"  Text="<%$ Resources:Common,ltl_InviaProformaPec%>" ImageUrl="~/images/simboli/PEC.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_GeneraIterLiquidativo"   runat="server"  Text="<%$ Resources:Common,ltl_InserisciPraticaInIterLiq%>" ImageUrl="~/images/simboli/IterAttivi16x16.png" SingoloClickContainer="ul_Bottoni" /></li>
            </ul>
            <br />
            <ul id="ul_Stampe" class="Bottoni">
                <li><Gec:GeLinkButton ID="cmd_stampa" runat="server" Text="<%$ Resources:Common,ltl_StampaRiepilogo%>" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Stampe" /></li>
                <li><Gec:GeLinkButton ID="cmd_stampaFattura"  runat="server" Text="<%$ Resources:Common,ltl_StampaFattura%>" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Stampe" /></li>
                <li><Gec:GeLinkButton ID="cmd_stampaStima"  runat="server" Text="<%$ Resources:Common,ltl_StampaStima%>" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Stampe" /></li>
            </ul>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmd_stampa" />
            <asp:PostBackTrigger ControlID="cmd_stampaFattura" />
            
            <asp:PostBackTrigger ControlID="cmd_stampaStima" />
        </Triggers>
    </asp:UpdatePanel>
</Gec:GeSezione>

 <asp:UpdatePanel ID="up_Allegati" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="GeSezioneAllegati" CodiceSezione="AllPra" Descrizione="<%$ Resources:Common,ltl_AllegatiPraticaIterLiq%>" UpdatePanelID="up_Allegati">
            <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server">
                <Columns>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Nome%>">
                        <ItemTemplate>
                            <Gec:GeLabel ID="LinkAll" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Nota%>">
                        <ItemTemplate>
                            <Gec:GeTextBox ID="NotaAll" runat="server" Text='<%# Eval("Descrizione")%>' AutoPostBack="false" Columns="100" Rows="4" TextMode="MultiLine" ReadOnly="true" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <Gec:BoundFieldEvoluto HeaderText="<%$ Resources:Common,ltl_DataInserimento%>"  DataField="DataCreazione" />
                </Columns>
            </Gec:GeGridView>
        </Gec:GeSezione>
    </ContentTemplate>
 </asp:UpdatePanel>

<uc2:GePopUp ID="GePopUp1" runat="server" />
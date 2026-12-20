<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Pagamento.ascx.vb" Inherits="SAWeb.Pagamento" %>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
<Gec:GeSezione runat="server" ID="sz_DatiPagamento" Descrizione="Dati pagamento" CodiceSezione="DatPag">
 <%--   <asp:FormView ID="fw_Pagamento" runat="server" DefaultMode="Edit">
        <editItemTemplate>
 --%>          
     <table style="padding:1px">
                <tr>
                    <td><b>Nominativo</b></td>
                    <td><Gec:GeLabel ID="lbl_nominativo" runat="server" /></td>
                </tr>
                <tr>
                    <td><b>Importo</b></td>
                    <td><Gec:GeTextBox runat="server" ID="txt_ImportoPagamento" CampoDB="ImportoPagamento" TipoCampo="Valuta" Text='<%#Bind("importopagamento")%>' /></td>
                </tr>
                <tr>
                    <td style="vertical-align:top"><b>Note</b></td>
                    <td><Gec:GeTextBox runat="server" ID="txt_note" Columns="100" TextMode="MultiLine" Rows="3" CampoDB="Note" Text='<%#Bind("Note")%>' /></td>
                </tr>
                <tr>
                    <td></td>
                    <td><Gec:GeCheckBox runat="server" ID="chk_PubblicaStampa" Etichetta="Pubblica su sito esterno" CampoDB="PubblicaStampa" Checked='<%#Bind("PubblicaStampa")%>' /></td>
                </tr>
            </table>
<%--        </editItemTemplate>
    </asp:FormView>--%>
</Gec:GeSezione>

<Gec:GeSezione runat="server" ID="sz_DettaglioPagamento" Descrizione="Dettaglio importi maturati" CodiceSezione="DetPag">

   
    <Gec:GeGridView ID="dg_RiepilogoTariffari" runat="server" AutoGenerateColumns="false" ShowFooter="true" Caption="Riepilogo">
            <Columns>
                <asp:BoundField DataField="Oggetto" HeaderText="Oggetto" />
                <asp:BoundField DataField="Conteggio" HeaderText="Conteggio" ItemStyle-HorizontalAlign="Right" />
                <asp:TemplateField headertext="Importo maturato" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                    <ItemTemplate>
                        <Gec:GeLabel ID="lbl_Maturato" runat="server" Text='<%#Eval("Importo")%>' TipoCampo="Valuta" />
                    </ItemTemplate>
                    <footerTemplate>
                        <Gec:GeLabel ID="lbl_totaleMaturato" runat="server" TipoCampo="Valuta" />
                    </footerTemplate>
                </asp:TemplateField>
            </Columns>
        </Gec:GeGridView>
        <br />

        <Gec:GeGridView ID="dg_DettaglioTariffari" runat="server" AutoGenerateColumns="false" ShowFooter="true" Caption="Dettaglio">
            <Columns>
                <asp:TemplateField headertext="Pratica">
                    <ItemTemplate>
                        <Gec:GeHyperLink Target="_blank" ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDDatiDoc=" & Eval("IDPratica")%>' Text='<%#Eval("Numero")%>' />  
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="CIG" HeaderText="CIG" />
                <asp:BoundField DataField="Data" DataFormatString="{0:d}" HeaderText="Data sinistro" />
                <asp:BoundField DataField="Oggetto" HeaderText="Oggetto" />
                <asp:TemplateField headertext="Importo maturato" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                    <ItemTemplate>
                        <Gec:GeLabel ID="lbl_Maturato" runat="server" Text='<%#Eval("ImportoMaturato")%>' TipoCampo="Valuta" />
                    </ItemTemplate>
                    <footerTemplate>
                        <Gec:GeLabel ID="lbl_totaleMaturato" runat="server" TipoCampo="Valuta" />
                    </footerTemplate>
                </asp:TemplateField>
            </Columns>
    </Gec:GeGridView>

    <br />
                    <asp:ListView ID="LV_Adempimenti" runat="server">
                        <LayoutTemplate>
                            <table class="Tabella1" id="tb_Adempimenti" runat="server">
                                <tr>
                                    <th colspan="2"></th>
                               <%-- <th>Data</th>--%>
                                    <th>Descrizione adempimento/addebito</th>
                                    <th style="text-align: right">Importo</th>
                                </tr>
                                <tr runat="server" id="itemPlaceholder" />
                                <tr>
                                    <th colspan="3" style="text-align:right">Totale</th>
                            
                                    <th style="text-align: right">
                                        <Gec:GeLabel ID="lbl_TotaleAdempimenti" TipoCampo="Valuta" runat="server" />
                                    </th>
                                </tr>
 
                            </table>
                        </LayoutTemplate>
                        <EmptyItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td colspan="2" style="vertical-align: top;">
                                    Non ci sono adempimenti/addebiti 
                                </td>
                            </tr>
                        </EmptyItemTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Rimuovi questo elemento" />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="Modifica questo elemento" />
                                </td>
                            <%--<td>
                                    <Gec:GeLabel ID="lbl_Data" TipoCampo="DataBreve" Text='<%#Bind("DataAdempimento")%>' runat="server" />
                                </td>--%>
                                <td>
                                    <Gec:GeLabel ID="lbl_descrizione" Text='<%#Bind("descrizione")%>' runat="server" />
                                </td>
                                <td style="text-align: right">
                                    <Gec:GeLabel ID="lbl_Importo" Text='<%#Bind("Importo") %>' TipoCampo="Valuta" runat="server" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="Annulla azione" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="Salva questo elemento" />
                                </td>
                            <%--<td>
                                    <Gec:GeTextBox ID="txt_DataAdempimento" Text='<%#Bind("DataAdempimento")%>' TipoCampo="DataBreve" runat="server" />
                                </td>--%>
                                <td>
                                    <Gec:GeTextBox ID="txt_DescrizioneAdempimento" Text='<%#Bind("Descrizione")%>' runat="server" Obbligatorio="true" Columns="70" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Importo" Text='<%#Bind("Importo") %>' TipoCampo="Valuta" runat="server" Obbligatorio="true" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="Annulla azione" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="Aggiungi questo elemento" />
                                </td>
                            <%--<td>
                                    <Gec:GeTextBox ID="txt_DataAdempimento" TipoCampo="DataBreve" runat="server" />
                                </td>--%>
                                <td>
                                    <Gec:GeTextBox ID="txt_DescrizioneAdempimento" Obbligatorio="true" runat="server" Columns="70" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Importo" TipoCampo="Valuta" Obbligatorio="true" runat="server" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>

                    <Gec:GeLinkButton ID="btn_NewAdempimento" runat="server" Text="Aggiungi Adempimento/Addebito" OnClick="AggiungiAdempimento" causesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un nuovo elemento" />


</Gec:GeSezione>
</ContentTemplate>
        </asp:UpdatePanel>
<Gec:GeSezione runat="server" ID="GeSezioneAcconti" Descrizione="Dettaglio acconti/addebiti"> 
    <Gec:GeGridView ID="dg_acconti" runat="server" AutoGenerateColumns="false" ShowFooter="true">
        <Columns>
            <asp:BoundField DataField="Oggetto" HeaderText="Oggetto acconto/residuo" />
            <asp:BoundField DataField="DataAcconto" DataFormatString="{0:d}" HeaderText="Data" />
            <asp:TemplateField headertext="Importo" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                <ItemTemplate>
                    <Gec:GeLabel ID="lbl_accunto" runat="server" Text='<%#Eval("Importo")%>' TipoCampo="Valuta" />
                </ItemTemplate>
                <footerTemplate>
                    <Gec:GeLabel ID="lbl_totaleAcconto" runat="server" TipoCampo="Valuta" />
                </footerTemplate>
            </asp:TemplateField>
        </Columns>
    </Gec:GeGridView>
</Gec:GeSezione>

<Gec:GeSezione runat="server" ID="GeSezioneInfrazioni" Descrizione="Dettaglio infrazioni"> 
    
    <Gec:GeGridView ID="dg_Infrazioni" runat="server" AutoGenerateColumns="false" ShowFooter="true">
        <Columns>
            <asp:TemplateField headertext="Pratica">
                <ItemTemplate>
                    <Gec:GeHyperLink Target="_blank" ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDDatiDoc=" & Eval("Pratica.ID")%>' Text='<%#Eval("Pratica.Numero")%>' />  
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="DataRichiamo"  DataFormatString="{0:d}" HeaderText="Data richiamo" />
            <asp:TemplateField headertext="Infrazione" >
                <ItemTemplate>
                    <%# Eval("tipotariffario.nome")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField headertext="Sanzione" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                <ItemTemplate>
                    <Gec:GeLabel ID="lbl_Sanzione" runat="server" Text='<%#Eval("ImportoSanzione")%>' TipoCampo="Valuta" />
                </ItemTemplate>
                <footerTemplate>
                    <Gec:GeLabel ID="lbl_totaleSanzione" runat="server" TipoCampo="Valuta" />
                </footerTemplate>
            </asp:TemplateField>
        </Columns>
    </Gec:GeGridView>


</Gec:GeSezione>



<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi"> 
    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
            <ul id="ul_Bottoni" class="Bottoni">
                <li><Gec:GeLinkButton  id="cmd_SavaInBozza" runat="server" Text="Salva" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_ChiudiPagamento" runat="server" Text="Chiudi Pagamento" ImageUrl="~/images/master/bottoni/check.png"  SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_EliminaPagamento" runat="server" Text="Elimina Pagamento" ImageUrl="~/images/master/bottoni/Elimina.png" SingoloClickContainer="ul_Bottoni" OnClientClick="confirm('Confermi di voler eliminare il pagamento?')" /></li>
                <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_export" runat="server" Text="Export su excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="ul_Bottoni" /></li>
            </ul>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmd_stampa" />
        </Triggers>
    </asp:UpdatePanel>                                     
</Gec:GeSezione>
    

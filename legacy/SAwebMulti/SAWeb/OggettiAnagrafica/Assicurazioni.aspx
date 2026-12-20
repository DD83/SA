<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Assicurazioni.aspx.vb" Inherits="SAWeb.Assicurazioni" %>

<%@ Register Src="~/ComponentiTemplate/GePersona.ascx" TagName="GePersona" TagPrefix="uc1" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="" StileCentrale="true">
        
       <Gec:GeSezione runat="server" ID="GeSezionePersona" Descrizione="<%$ Resources:Common,ltl_DatiAnagrafici%>" CodiceSezione="Anag">
            <uc1:GePersona ID="GePersona1" runat="server" />            
        </Gec:GeSezione>

        <asp:UpdatePanel ID="up_generale" runat="server">
            <ContentTemplate>

                <Gec:GeSezione runat="server" ID="GeSezionegruppo" Descrizione="<%$ Resources:Common,ltl_GruppoAssicurativo%>" CodiceSezione="Gruppo" UpdatePanelID="up_generale">
                    <table class="Modello">
                        <tr>
                            <td>
                                <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_GruppoAssicurativo%>" />
                                <br />
                                <Gec:GeDropDownList ID="ddl_gruppo" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="GruppoAssicurativo.id" runat="server" />
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            
                <Gec:GeSezione runat="server" ID="GeSezioneNote" Descrizione="<%$ Resources:Common,ltl_InfoGenerali%>" CodiceSezione="Note" UpdatePanelID="up_generale">
                    <table class="Modello">
                        <tr>
                            <td>
                                <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Note%>" /> </td>
                                <td >
                                <br />
                                <Gec:GeTextBox ID="txt_Note" OnTextChanged="ValueChanged" CampoDB="Note" TextMode="MultiLine" Columns="50" Rows="5" runat="server" />
                                &nbsp;
                            </td>
                        </tr>
                         <tr>
                         <td> <asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_InvioMailTrasparenza%>" /></td>
                            <td>
                               <Gec:GeCheckBox runat="server" ID="chk_InvioMailTrasparenza"    CampoDB="InvioMailTrasparenza" OnCheckedChanged="ValueChanged" />
                            </td>
                        </tr>
                        <tr>
                        <td> <asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_EmailInvioDocTrasparenza%>" /></td>
                            <td><Gec:GeTextBox ID="txt_EmailTrasparenza" runat="server"    CampoDB="EmailTrasparenza" OnTextChanged="ValueChanged" Columns="50" /></td>
                        </tr>
                         <tr>
                        <td> <asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_EmailInvioResocontoTrasparenza%>" /></td>
                            <td><Gec:GeTextBox ID="txt_InvioResocontoTrasparenza" runat="server"    CampoDB="EmailResocontiTrasparenza" OnTextChanged="ValueChanged" Columns="50" /></td>
                        </tr>
                         <tr>
                        <td> <asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_CodiceANIA%>" /></td>
                            <td><Gec:GeTextBox ID="txt_CodiceANIA" runat="server" TipoCampo="Intero"  CampoDB="CodiceANIA" OnTextChanged="ValueChanged" Columns="5" /></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

  
        <Gec:GeSezione ID="GeSezioneTariffario" Descrizione="<%$ Resources:Common,ltl_GestioneTariffario%>" runat="server" UpdatePanelID="up_Tariffario">
            <asp:UpdatePanel runat="server" ID="up_Tariffario">
                <ContentTemplate>
                    <Gec:GeGridView AutoGenerateColumns="false" ID="dg_Tariffario" runat="server">
                        <Columns>
<%--                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_RimuoviTariffa" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" CommandName="Cancella" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <Gec:BoundFieldEvoluto DataField="TipoTariffario.nome" HeaderText="<%$ Resources:Common,ltl_TipoTariffario%>" />
<%--                            <asp:TemplateField HeaderText="Tipo tariffario">
                                <ItemTemplate>
                                    <Gec:GeDropDownList runat ="server" ID="ddl_TipoTariffario" CampoDB="idtipoTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
--%>                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_RangeDa%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox runat ="server" ID="txt_RangeDa" CampoDB="RangeDa" TipoCampo="Intero" Text='<%#Bind("RangeDa") %>' Columns="10" OnTextChanged="AggiornaTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_A%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox runat ="server" ID="txt_RangeA" CampoDB="RangeA" TipoCampo="Intero" Text='<%#Bind("RangeA") %>' Columns="10" OnTextChanged="AggiornaTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_StepDa%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox runat ="server" ID="txt_StepDa" CampoDB="StepDa" TipoCampo="Intero" Text='<%#Bind("StepDa") %>' Columns="10" OnTextChanged="AggiornaTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_ValoreMinimo%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox runat ="server" ID="txt_ValoreMinimo" CampoDB="ValoreMinimo" TipoCampo="Valuta" Text='<%#Bind("ValoreMinimo") %>' OnTextChanged="AggiornaTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Tariffa%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox runat ="server" ID="txt_Tariffa" CampoDB="Valore" TipoCampo="Valuta" Text='<%#Bind("Valore") %>' OnTextChanged="AggiornaTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <br />
                    <Gec:GeLinkButton ID="lnk_AggiungiTariffa" runat="server" Text="<%$ Resources:Common,ltl_AddTariffarioAssicurazione%>" OnClick="AggiungiTariffario" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddTariffarioAssicurazione%>" />
                    <%--<Gec:GeLinkButton ID="lnk_AggiungiDettaglio" runat="server" Text="Aggiungi un dettaglio al tariffario" OnClick="AggiungiDettaglioTariffario" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un dettaglio al tariffario" />--%>

                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>
     


        <table>
            <tr>
                <td style="vertical-align:top">
                    <Gec:GeSezione ID="Sez_Allegati_Assicurazione" Descrizione="<%$ Resources:Common,ltl_FileCollegati%>" runat="server" UpdatePanelID="up_AllegatiAssicurazione">
                        <asp:UpdatePanel runat="server" ID="up_AllegatiAssicurazione">
                            <ContentTemplate>
                                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegati" runat="server">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <Gec:GeLinkButton ID="cmd_RimuoviAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" CommandName="Cancella" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Allegato%>" ItemStyle-VerticalAlign="Top">
                                            <ItemTemplate>
                                                <Gec:GeRisorsaManager ID="Risorsa_Allegata" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </Gec:GeGridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </Gec:GeSezione>
                </td>
                <td style="vertical-align:top">
                    <Gec:GeSezione ID="Sez_Nuovi_Allegati_Assicurazione" Descrizione="<%$ Resources:Common,ltl_NuovoAllegato%>" runat="server" UpdatePanelID="UP_NuovoFile">
                        <asp:UpdatePanel runat="server" ID="UP_NuovoFile">
                            <ContentTemplate>
                                <Gec:GeRisorsaManager ID="Agg_Allegato" runat="server" />
                                <br />
                                <Gec:GeLinkButton ID="cmd_AggAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/document-new.png" Text="<%$ Resources:Common,ltl_AddAllegato%>" ToolTip="<%$ Resources:Common,ltl_AddAllegato%>" />
                            </ContentTemplate>
                        </asp:UpdatePanel>                
                    </Gec:GeSezione>
                </td>
            </tr>
        </table>

        <asp:UpdatePanel ID="up_CentriLiq" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_Centri" Descrizione="<%$ Resources:Common,ltl_CentriLiquidazione%>" Visible="true" CodiceSezione="Ctrlq" UpdatePanelID="up_CentriLiq">
                    <asp:ListView ID="LV_Centri" runat="server">
                        <LayoutTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <td></td>
                                    <th><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Denominazione%>" /></th>
                                </tr>
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeLiteral ID="ltr_DenominazioneCentro" Text='<%#Bind("Persona.Denominazione") %>' runat="server" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeAutoCompleter ID="AUT_Centro" runat="server" 
                                        Text='<%#Bind("Persona.Denominazione") %>' 
                                        ValoreDB='<%#Bind("ID") %>'
                                        ServiceMethod="GetFornitoriTipo" 
                                        OnValoreSettato="SetItemCompleter"
                                        ContextKey="CeLi" 
                                        CampoDB="ID" 
                                        Columns="25" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeAutoCompleter ID="AUT_Centro" runat="server" 
                                        ServicePath="~/Servizi/AutoCompleter.asmx" 
                                        ServiceMethod="GetFornitoriTipo"
                                        OnValoreSettato="SetItemCompleter" 
                                        ContextKey="CeLi" 
                                        Columns="25"
                                        CampoDB="ID" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>
                    <Gec:GeLinkButton ID="cmd_NewCentro" runat="server" Text="<%$ Resources:Common,ltl_AddCentroLiquidazione%>" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddCentroLiquidazione%>" />
                </Gec:GeSezione>
                
            </ContentTemplate>

        </asp:UpdatePanel>

        <asp:UpdatePanel ID="up_Liq" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_Liq" Descrizione="<%$ Resources:Common,ltl_Liquidatori%>" CodiceSezione="Liq" UpdatePanelID="up_Liq">
                    <asp:ListView ID="LV_Liq" runat="server">
                        <LayoutTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <td></td>
                                    <th><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Denominazione%>" /></th>
                                </tr>
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_DEnominazioneLiquidatore" Text='<%#Bind("Persona.Denominazione") %>' runat="server" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeAutoCompleter ID="AUT_Liqui" runat="server" 
                                        Text='<%#Bind("Persona.Denominazione") %>' 
                                        ValoreDB='<%#Bind("ID") %>'
                                        CampoDB="ID" 
                                        ServicePath="~/Servizi/AutoCompleter.asmx" 
                                        ServiceMethod="GetFornitoriTipo"
                                        ContextKey="Liq" 
                                        OnValoreSettato="SetItemCompleter" 
                                        Columns="25" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeAutoCompleter ID="AUT_Liqui" runat="server" 
                                        CampoDB="ID" 
                                        ServicePath="~/Servizi/AutoCompleter.asmx"
                                        ServiceMethod="GetFornitoriTipo" 
                                        OnValoreSettato="SetItemCompleter" 
                                        ContextKey="Liq"
                                        Columns="25" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>
                    <Gec:GeLinkButton ID="GeAjaxButton1" runat="server" Text="<%$ Resources:Common,ltl_AddLiquidatore%>" OnClick="AggiungiLiquidatore" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddLiquidatore%>" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="up_SOFT" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_soft" Descrizione="<%$ Resources:Common,ltl_GestioneSOFT%>" CodiceSezione="SOFT" UpdatePanelID="up_SOFT">
                    <Gec:GeCheckBox runat="server" ID="chk_SOFT" AutoPostback="true" Text="<%$ Resources:Common,ltl_AbilitaSOFT%>" CampoDB="GestioneSOFT" OnCheckedChanged="ValueChanged"/>
                    <Gec:GeCheckBox runat="server" ID="chk_SOFTInTest" AutoPostback="true" Text="<%$ Resources:Common,ltl_UsaSOFTInTest%>" CampoDB="GestioneSoftInTest" OnCheckedChanged="ValueChanged"/>
                    <br />
                    <div runat="server" id="divSoft">
                        <table>
                            <tr>
                                <td>
                                  <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_DataAvvioSoft%>"  />
                                </td>
                                <td>
                                    <Gec:GeTextBox runat="server" ID="txt_DataInizioSoft" CampoDB="DataInizioSoft" OnTextChanged="ValueChanged" TipoCampo ="DataBreve"/>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                    <asp:ListView ID="lv_Soft" runat="server" DataKeyNames="Utente" >
                        <LayoutTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <td></td>
                                    <th><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_UtenteAbilitato%>"  /></th>
                                    <th><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_StatoPredefinito%>"  /></th>
                                    <th><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_CompetenzaDal%>"  /></th>
                                    <th><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Al%>"  /></th>
                                    <th><asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_BloccoAperturaPratica%>"  /></th>
                                    <th><asp:Literal ID="Literal10" runat="server" Text="<%$ Resources:Common,ltl_RegioneCompetenza%>"  /></th>
                                </tr>
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_Nominativo" Text='<%#Bind("utente.persona.denominazione")%>' runat="server" />
                                </td>
                                <td>
                                    <Gec:GeDropDownList ID="ddl_StatoIter"  runat="server" CampoDB="IDStatoIterPredefinito" SolaLettura="true" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_CompetenzaDal" Text='<%#Bind("CompetenzaDal")%>' runat="server" tipocampo="DataBreve" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_CompetenzaAl" Text='<%#Bind("CompetenzaAl")%>' runat="server" tipocampo="DataBreve" />
                                </td>
                                <td>
                                    <Gec:GeCheckbox ID="chk_BloccoAperturaPratica" checked='<%#Bind("BloccoAperturaPratica")%>' runat="server" SolaLettura="true" />
                                </td>
                                <td>
                                    <Gec:GeDropDownList ID="ddl_Regione"  runat="server" CampoDB="IDRegioneCompetenza" SolaLettura="true" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                    <td>
                              <Gec:GeAutoCompleter ID="AUT_Utente" runat="server" 
                                        Text='<%#Bind("utente.persona.denominazione")%>' 
                                        ValoreDB='<%#Bind("utente.id")%>'
                                        CampoDB="Utente.ID" 
                                        ServicePath="~/Servizi/AutoCompleter.asmx" 
                                        ServiceMethod="GetUtenti"
                                        ContextKey="SOFT" 
                                        OnValoreSettato="SetItemCompleter" 
                                        Columns="25" />
                                </td>
                                <td>
                                    <Gec:GeDropDownList ID="ddl_StatoIter"  runat="server" CampoDB="IDStatoIterPredefinito" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_CompetenzaDal" campodb="CompetenzaDal" tipocampo="DataBreve" runat="server" text='<%#Bind("CompetenzaDal")%>' />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_CompetenzaAl" campodb="CompetenzaAl"  tipocampo="DataBreve" runat="server"  text='<%#Bind("CompetenzaAl")%>' />
                                </td>
                                <td>
                                    <Gec:GeCheckbox ID="chk_BloccoAperturaPratica" campodb="BloccoAperturaPratica" runat="server"  checked='<%#Bind("BloccoAperturaPratica")%>'/>
                                </td>
                                                                <td>
                                    <Gec:GeDropDownList ID="ddl_Regione"  runat="server" CampoDB="IDRegioneCompetenza" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Utente" 
                                            ServiceMethod="GetUtenti" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="Utente.ID" 
                                            ContextKey="SOFT"
                                            Columns="25" />

                                </td>
                                <td>
                                    <Gec:GeDropDownList ID="ddl_StatoIter"  runat="server" CampoDB="IDStatoIterPredefinito" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_CompetenzaDal" campodb="CompetenzaDal" tipocampo="DataBreve" runat="server" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_CompetenzaAl" campodb="CompetenzaAl"  tipocampo="DataBreve" runat="server" />
                                </td>
                                <td>
                                    <Gec:GeCheckbox ID="chk_BloccoAperturaPratica" campodb="BloccoAperturaPratica" runat="server" />
                                </td>
                                                                <td>
                                    <Gec:GeDropDownList ID="ddl_Regione"  runat="server" CampoDB="IDRegioneCompetenza" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>

                                </td>
                            </tr>
                        </table>

                    <Gec:GeLinkButton ID="cmd_AggiungiUtenteSoft" runat="server" Text="<%$ Resources:Common,ltl_AddUtente%>" OnClick="AggiungiUtenteSoft" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddUtente%>" />
                        </div>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="up_Consap" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_Consap" Descrizione="<%$ Resources:Common,ltl_RegioneCompetenzaCONSAP%>" CodiceSezione="CONSAP" UpdatePanelID="up_Consap">
                    <asp:ListView ID="lv_CONSAP" runat="server">
                        <LayoutTemplate>
                            <table class="Tabella1">
                                <tr>
                                    <td></td>
                                    <th><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></th>
                                    <th><asp:Literal ID="Literal11" runat="server" Text="<%$ Resources:Common,ltl_Inizio%>" /></th>
                                    <th><asp:Literal ID="Literal12" runat="server" Text="<%$ Resources:Common,ltl_Fine%>" /></th>
                                </tr>
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_Regione" Text='<%#Bind("Regione") %>' runat="server" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_DataInizio" Text='<%#Bind("DataInizio") %>' runat="server" TipoCampo="DataBreve" />
                                </td>
                                <td>
                                    <Gec:Geliteral ID="lbl_DataFine" Text='<%#Bind("DataFine") %>' runat="server" TipoCampo="DataBreve" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
<%--                    <td></td>--%>
                    <td>
                              <Gec:GeAutoCompleter ID="AUT_Regione" runat="server" 
                                        Text='<%#Bind("Regione") %>' 
                                        ValoreDB='<%#Bind("IDRegione") %>'
                                        CampoDB="ID" 
                                        ServicePath="~/Servizi/AutoCompleter.asmx" 
                                        ServiceMethod="GetRegione"
                                        ContextKey="-1" 
                                        OnValoreSettato="SetItemCompleter" 
                                        Columns="25" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataInizio" Text='<%#Bind("DataInizio") %>' runat="server" TipoCampo="DataBreve" CampoDB="DataBreve" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataFine" Text='<%#Bind("DataFine") %>' runat="server" TipoCampo="DataBreve" CampoDB="DataBreve" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td style="white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
<%--                    <td>Regione</td>--%>
                                <td>
                                
                        <Gec:GeAutoCompleter runat="server" ID="AUT_Regione" 
                                            ServiceMethod="GetRegione" 
                                            OnValoreSettato="SetItemCompleter"
                                            CampoDB="IDRegione" 
                                            ContextKey="-1"
                                            Columns="25" />

                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataInizio" Text='<%#Bind("DataInizio") %>' runat="server" TipoCampo="DataBreve" CampoDB="DataBreve" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_DataFine" Text='<%#Bind("DataFine") %>' runat="server" TipoCampo="DataBreve" CampoDB="DataBreve" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>
                    <Gec:GeLinkButton ID="GeLinkButton1" runat="server" Text="<%$ Resources:Common,ltl_AddRegione%>" OnClick="AggiungiRegioneConsap" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddRegione%>" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

         <asp:UpdatePanel runat="server" ID="up_Sedi">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_Sedi" Descrizione="<%$ Resources:Common,ltl_Sedi%>" CodiceSezione="Sedi" UpdatePanelID="up_Sedi">
                    <Gec:GeGridView runat="server" ID="gv_Sedi" AutoGenerateColumns="false" ShowHeader="true">
                        <Columns>
                        <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaDotazione" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaSede" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Sede%>">
                                <ItemTemplate>
                                     <Gec:GeTextBox ID="txt_NomeSede" CampoDB="NomeSede" AutoPostBack="true" OnTextChanged="ValueChangedSede" runat="server" Text='<%#Eval("NomeSede")%>' TipoCampo="Testuale" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_TipoContatto%>">
                                <ItemTemplate>
                                    <Gec:GeDropDownList ID="ddl_TipoContatto" AutoPostBack="true" CampoDB="Contatto.TipoContatto.ID" runat="server" OnSelectedIndexChanged="ValueChangedSede" Obbligatorio="true" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Contatto%>">
                                <ItemTemplate>
                                     <Gec:GeTextBox ID="txt_Contatto" runat="server"  AutoPostBack="true" CampoDB="Contatto.Valore" OnTextChanged="ValueChangedSede" Text='<%# Eval("Contatto.Valore") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Referente%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_Referente" runat="server"  AutoPostBack="true" CampoDB="Contatto.Referente" OnTextChanged="ValueChangedSede" Text='<%# Eval("Contatto.Referente") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="cmd_AggiungiSede" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AddSede%>" OnClick="AggiungiSede" CausesValidation="false" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel runat="server" ID="pnl_Salva">
            <ContentTemplate>
                <ul id="ul_Pulsanti" class="Bottoni" style="float:right;padding-right:50px">
                    <li><Gec:GeLinkButton ID="cmd_Salva" runat="server" Text="Salva" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="Salvataggio" SingoloClickContainer="ul_Pulsanti" /></li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>
    </Gec:GePannello>
</asp:Content>

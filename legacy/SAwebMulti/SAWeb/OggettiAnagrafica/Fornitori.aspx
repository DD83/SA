<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Fornitori.aspx.vb" Inherits="SAWeb.Fornitori" %>
<%@ Register Src="~/ComponentiTemplate/GeRicercaTratte.ascx" TagName="GeRicercaTratte" TagPrefix="uc3" %>
<%@ Register Src="~/ComponentiTemplate/GePersona.ascx" TagName="GePersona" TagPrefix="uc1" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeRicercaFornitori.ascx" tagname="GeRicercaFornitori" tagprefix="Gec" %>
<%@ Register Src="~/ComponentiTemplate/GeRisorsaManager.ascx" TagName="GeRisorsaManager" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_Fornitore%>" StileCentrale="true">
        <asp:UpdatePanel ID="UP_Tipo" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneTipo" Descrizione="<%$ Resources:Common,ltl_Tipologia%>" CodiceSezione="Tipo" UpdatePanelID="UP_Tipo">
                    <Gec:GeLiteral ID="ltl_Tipo" runat="server" text="<%$ Resources:Common,ltl_Tipo%>"/>&nbsp;<Gec:GeDropDownList ID="ddl_TipoFornitore" runat="server" Obbligatorio="true" AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" CampoDB="TipoFornitore.ID" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    

     <asp:UpdatePanel ID="up_InvioRiepilogo" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_InvioRiepilogo"  Descrizione="<%$ Resources:Common,ltl_InvioMailRiep%>" CodiceSezione="Riep" UpdatePanelID="up_InvioRiepilogo">
                    <table cellpadding="5">
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_InvioMail" runat="server" text="<%$ Resources:Common,ltl_InvioMail%>"/></td>
                            <td>
                                <Gec:GeCheckBox ID="chk_InvioMail" AutoPostBack="true" OnCheckedChanged="ValueChanged" CampoDB="Riepilogo" runat="server"  />
                            </td>
                            <td><Gec:GeLiteral ID="ltl_CentraleComando" runat="server" text="<%$ Resources:Common,ltl_CentraleComando%>"/></td>
                            <td>
                                <b><Gec:GeLiteral ID="ltr_Comando" runat="server" text="<%$ Resources:Common,ltl_NessunComandoSel%>"/></b>
                                &nbsp;<Gec:GeLinkButton ID="cmd_CercaEsistente" runat="server" Text="<%$ Resources:Common,ltl_SelezionaComando%>" CausesValidation="false" ToolTip="<%$ Resources:Common,ltl_CercaTraCorpiCensiti%>" ImageUrl="~/images/simboli/search.png" />
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <Gec:GeSezione runat="server" ID="GeSezionePersona" Descrizione="<%$ Resources:Common,ltl_DatiAnagrafici%>" CodiceSezione="Anag">
            <uc1:GePersona ID="GePersona1" runat="server" />
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <Gec:GeCheckBox ID="Chk_Abilitato" AutoPostBack="true" OnCheckedChanged="ValueChanged" CampoDB="Abilitato" runat="server" Text="<%$ Resources:Common,ltl_Abilitato%>" />
                    <Gec:GeCheckBox ID="Chk_Trasparenza" Visible="false" AutoPostBack="true" OnCheckedChanged="ValueChanged" CampoDB="Trasparenza" runat="server" Text="<%$ Resources:Common,ltl_Trasparenza%>" />
                    <Gec:GeCheckBox ID="Chk_NonOperativo" Visible="false" AutoPostBack="true" OnCheckedChanged="ValueChanged" CampoDB="NonOperativo" runat="server" Text="<%$ Resources:Common,ltl_NonOperativo%>" />
                    <Gec:GeCheckBox ID="ChK_BonusAutoattivazioni" Visible="false" AutoPostBack="true" OnCheckedChanged="ValueChanged" CampoDB="BonusAutoattivazioni" runat="server" Text="<%$ Resources:Common,ltl_BonusAutoattivazione%>" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>

         <Gec:GeSezione runat="server" ID="GeSezioneAgenzie" Descrizione="<%$ Resources:Common,ltl_Agenzie%>" CodiceSezione="Agenzie">
            <asp:UpdatePanel ID="up_Agenzie" runat="server">
                <ContentTemplate>
                   <Gec:GeLiteral ID="ltl_Tipo_Agenzia" runat="server" text="<%$ Resources:Common,ltl_Tipo_Agenzia%>"/> <Gec:GeDropDownList ID="ddl_TipoAgenzia" AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" CampoDB="TipoAgenzia.ID" runat="server" />
                    <Gec:GeLiteral ID="ltl_VenditoreCollegato" runat="server" text="<%$ Resources:Common,ltl_VenditoreCollegato%>"/> <Gec:GeDropDownList ID="ddl_VenditoreCollegato" runat="server" 
                        AutoPostBack="true" OnSelectedIndexChanged="ValueChanged" CampoDB="IdFornitoreCollegato" DataTextField="Denominazione" DataValueField="id" Obbligatorio="true" AppendDataBoundItems="true">
                            <asp:ListItem></asp:ListItem>
                        </Gec:GeDropDownList>

                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>

        <asp:UpdatePanel ID="UP_Info" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneInfo" Descrizione="<%$ Resources:Common,ltl_InfoAggiuntive%>" CodiceSezione="Info" UpdatePanelID="UP_Info">
                    <table class="Modello">
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_NumIscrizioneRea" runat="server" text="<%$ Resources:Common,ltl_NumIscrizioneRea%>"/></td>
                            <td>
                                <Gec:GeTextBox ID="TXT_NumeroRea" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="NumeroIscrizioneRea" runat="server" TipoCampo="Intero" />
                            </td>
                            <td>
                                <Gec:GeLiteral ID="ltl_CartellaFtp" runat="server" text="<%$ Resources:Common,ltl_CartellaFtp%>"/></td>
                            <td>
                                <Gec:GeTextBox ID="txt_CartellaFTP" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="CartellaFTP" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <Gec:GeLiteral ID="ltl_NumIscrizioneAlbo" runat="server" text="<%$ Resources:Common,ltl_NumIscrizioneAlbo%>"/>
                                </td>
                            <td>
                                <Gec:GeTextBox ID="txt_NumeroIscrizioneAlbo" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="NumeroIscrizioneAlbo" runat="server" />
                            </td>
                            <td>
                                <Gec:GeLiteral ID="ltl_CodiceiAteco" runat="server" text="<%$ Resources:Common,ltl_CodiceiAteco%>"/>
                                </td>
                            <td>
                                <Gec:GeTextBox ID="txt_CodiciAteco" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="CodiciAteco" runat="server" TipoCampo="Intero" />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <Gec:GeLiteral ID="ltl_ScadenzaIscrizioneAlbo" runat="server" text="<%$ Resources:Common,ltl_ScadenzaIscrizioneAlbo%>"/>
                                </td>
                            <td>
                                <Gec:GeTextBox ID="txt_DataScadenzaIscrizioneAlbo" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DataScadenzaIscrizioneAlbo" runat="server" TipoCampo="DataBreve" />
                            </td>
                            <td>
                                <Gec:GeLiteral ID="ltl_Bonifica" runat="server" text="<%$ Resources:Common,ltl_Bonifica%>"/></td>
                            <td>
                                <Gec:GeCheckBox ID="chk_Bonifica" AutoPostback="true" OnCheckedChanged="ValueChanged" CampoDB="Bonifica" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_NumIscrizioneCameraCommercio" runat="server" text="<%$ Resources:Common,ltl_NumIscrizioneCameraCommercio%>"/>
                                </td>
                            <td>
                                <Gec:GeTextBox ID="TXT_IscrizioneCC" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="NumeroIscrizioneCC" runat="server" TipoCampo="Intero" />
                            </td>
                            <td>
                                <Gec:GeLiteral ID="ltl_Infrastruttura" runat="server" text="<%$ Resources:Common,ltl_Infrastruttura%>"/>
                            </td>
                            <td>
                                <Gec:GeCheckBox ID="chk_Infrastruttura" AutoPostback="true" OnCheckedChanged="ValueChanged" CampoDB="Infrastruttura" runat="server" />
                            </td>
                        </tr>

 
                        <tr>
<%--                            <td colspan="4">--%>
                           <asp:Repeater ID="rp_TipiContratto" runat="server">
                                    <HeaderTemplate>
                                      <%--  <table>--%>
                                            <tr>
                                                <th><Gec:GeLiteral ID="ltl_TipoContratto" runat="server" text="<%$ Resources:Common,ltl_TipoContratto%>"/>
                                                    </th>
                                                <th><Gec:GeLiteral ID="ltl_DataDeccorenza" runat="server" text="<%$ Resources:Common,ltl_DataDeccorenza%>"/>
                                                    </th>
                                                <th>
                                                    <Gec:GeLiteral ID="ltl_DataScadenza" runat="server" text="<%$ Resources:Common,ltl_DataScadenza%>"/></th>
                                                <th></th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_TipoContratto" runat="server" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("TipoContratto.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedTipiContratto"  CampoDB="Attivo" />
                                            </td>
                            <td>
                                <Gec:GeTextBox ID="txt_DataInizioContratto"  OnTextChanged="ValueChangedTipiContratto" CampoDB="DataDecorrenza" runat="server" TipoCampo="DataBreve" text='<%#Bind("DataDecorrenza")%>' />
                            </td>
                            <td>
                                <Gec:GeTextBox ID="txt_DataScadenzaContratto"  OnTextChanged="ValueChangedTipiContratto" CampoDB="DataScadenza" runat="server" TipoCampo="DataBreve" text='<%#Bind("DataScadenza")%>' />
                            </td>
                                            <td></td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <%--</table>--%>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>

                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
                <asp:UpdatePanel ID="UP_Coordinate" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="sez_Coordinate" Descrizione="<%$ Resources:Common,ltl_CoordinateBancarie%>" CodiceSezione="Coordinate" UpdatePanelID="UP_Coordinate">
                    <table class="Modello">
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_IBAN" runat="server" text="<%$ Resources:Common,ltl_IBAN%>"/></td>
                            <td>
                                <Gec:GeTextBox ID="txt_IBAN" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="IBAN" runat="server" MaxLength="27"  Columns="36" />
                            </td>
                            <td>
                                <Gec:GeLiteral ID="ltl_IntestatarioCC" runat="server" text="<%$ Resources:Common,ltl_IntestatarioCC%>"/>
                                </td>
                            <td>
                                <Gec:GeTextBox ID="txt_IntestazioneCC" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="IntestazioneCC" runat="server" Columns="50" />
                            </td>
                            <td>
                                <Gec:GeLiteral ID="ltl_CFIntestatarioCC" runat="server" text="<%$ Resources:Common,ltl_CFIntestatarioCC%>"/>
                                </td>
                            <td colspan="3">
                                <Gec:GeTextBox ID="txt_CodiceFiscaleCC" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="CodiceFiscaleCC" runat="server" />
                            </td>
                        </tr>
                        </table>
                    <Gec:GeGridView runat="server" ID="gv_Rateizzazioni" AutoGenerateColumns="false" ShowHeader="true" Caption="<%$ Resources:Common,ltl_Rateizzazioni%>">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaRateizzazione" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaRateizzazione"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_PrimaRata%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_DataPrimaRata" AutoPostBack="false" OnTextChanged="ValueChangedRateizzazioni" CampoDB="DataPrimaRata" runat="server" TipoCampo="DataBreve" Text='<%#Eval("DataPrimaRata") %>'  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_ImportoTotale%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_ImportoTotale" AutoPostBack="false" OnTextChanged="ValueChangedRateizzazioni" CampoDB="ImportoTotale" runat="server" TipoCampo="Valuta" Text='<%#Eval("ImportoTotale") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Rate%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_NumeroRate"  AutoPostBack="true" OnTextChanged="ValueChangedRateizzazioni" CampoDB="NumeroRate" runat="server"  TipoCampo="Intero" Columns="5"  Text='<%#Eval("NumeroRate") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_UltimaRata%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_DataUltimaRata" OnTextChanged="ValueChangedRateizzazioni" CampoDB="DataUltimaRata" runat="server" TipoCampo="DataBreve" SolaLettura="true" Text='<%#Eval("DataUltimaRata") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_ImportoRata%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_ImportoRata" OnTextChanged="ValueChangedRateizzazioni" CampoDB="ImportoRata" runat="server" SolaLettura="true" TipoCampo="Valuta" Text='<%#Eval("ImportoRata") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_AllineamentoRidInviato%>">
                                <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_AllineamentoRidInviato" OnCheckedChanged="ValueChangedRateizzazioni" CampoDB="AllineamentoRidInviato" runat="server" Text="<%$ Resources:Common,ltl_AllineamentoRidInviato%>"  Checked='<%#Eval("AllineamentoRidInviato") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="cmd_AggiungiRateizzazioni" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AggiungiRateizzazione%>" OnClick="AggiungiRateizzazione" CausesValidation="false" />


                    </Gec:GeSezione>
                </ContentTemplate>
                </asp:UpdatePanel>

        <asp:UpdatePanel ID="UP_Liquidatori" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_Liquidatori" Descrizione="<%$ Resources:Common,ltl_LiquidatoriAssociati%>" CodiceSezione="Liquidatori" UpdatePanelID="UP_Liquidatori">
                    <Gec:GeGridView runat="server" ID="gv_liquidatori" AutoGenerateColumns="false" ShowHeader="true" Caption="<%$ Resources:Common,ltl_LiquidatoriAssociati%>" DataKeyNames="ID">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaLiquidatore" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaLiquidatore" CommandArgument='<%#Eval("ID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Denominazione%>" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                <table>
                                <tr>
                                <td><i> <Gec:GeLiteral ID="ltl_Cognome" runat="server" text="<%$ Resources:Common,ltl_Cognome%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_Cognome" Obbligatorio="true" OnTextChanged="ValueChangedLiquidatori" CampoDB="Cognome" runat="server"  Text='<%#Eval("Cognome") %>'  /></td>
                                </tr>
                                <tr>
                                <td><i><Gec:GeLiteral ID="ltl_Nome" runat="server" text="<%$ Resources:Common,ltl_Nome%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_Nome"  OnTextChanged="ValueChangedLiquidatori" CampoDB="Nome" runat="server"  Text='<%#Eval("Nome") %>' /></td>
                                </tr>
                                <tr>
                                <td><i>
                                    <Gec:GeLiteral ID="ltl_CodLiquidatore" runat="server" text="<%$ Resources:Common,ltl_CodLiquidatore%>"/>
                                    : </i></td>
                                <td><Gec:GeTextBox ID="txt_CodLiquidatore" CampoDB="CodLiquidatore" OnTextChanged="ValueChangedLiquidatori" runat="server"  Text='<%#Eval("CodLiquidatore") %>' /></td>
                                </tr>
                                </table>
                                    
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Recapiti%>" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                <table>
                                <tr>
                                <td><i><Gec:GeLiteral ID="ltl_Pec" runat="server" text="<%$ Resources:Common,ltl_Pec%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_PEC"   OnTextChanged="ValueChangedLiquidatori" CampoDB="Pec" runat="server"  Text='<%#Eval("Pec") %>' /></td>
                                </tr>
                                <tr>
                                <td><i><Gec:GeLiteral ID="ltl_Email" runat="server" text="<%$ Resources:Common,ltl_Email%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_Email" OnTextChanged="ValueChangedLiquidatori" CampoDB="Email" runat="server"  Text='<%#Eval("Email") %>' /></td>
                                </tr>
                                </table>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Contatti%>" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                <table>
                                <tr>
                                <td><i><Gec:GeLiteral ID="ltl_Cellulare" runat="server" text="<%$ Resources:Common,ltl_Cellulare%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_Cellulare" OnTextChanged="ValueChangedLiquidatori" CampoDB="Cellulare" runat="server" Text='<%#Eval("Cellulare") %>' Columns="15" /></td>
                                </tr>
                                <tr>
                                <td><i><Gec:GeLiteral ID="ltl_Telefono" runat="server" text="<%$ Resources:Common,ltl_Telefono%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_Telefono" OnTextChanged="ValueChangedLiquidatori" CampoDB="Telefono" runat="server"  Text='<%#Eval("Telefono") %>' Columns="15" /></td>
                                </tr>
                                <tr>
                                <td><i><Gec:GeLiteral ID="ltl_Fax" runat="server" text="<%$ Resources:Common,ltl_Fax%>"/>: </i></td>
                                <td><Gec:GeTextBox ID="txt_Fax" OnTextChanged="ValueChangedLiquidatori" CampoDB="Fax" runat="server" Text='<%#Eval("Fax") %>' Columns="15" /></td>
                                </tr>
                                </table>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Note%>" ItemStyle-VerticalAlign="Top">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_Note" OnTextChanged="ValueChangedLiquidatori" CampoDB="Note" runat="server"   Text='<%#Eval("Note") %>' TextMode="MultiLine" Rows="5" Columns="30" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="GeLinkButton1" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AggiungiLiquidatore%>" OnClick="AggiungiLiquidatore" CausesValidation="false" />


                    </Gec:GeSezione>
                </ContentTemplate>
                </asp:UpdatePanel>
                                
                <asp:UpdatePanel ID="UP_Richiami" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="sez_Richiami" Descrizione="<%$ Resources:Common,ltl_Richiami%>" CodiceSezione="Richiami" UpdatePanelID="UP_Richiami">
                      <Gec:GeGridView runat="server" ID="gv_richiami" AutoGenerateColumns="false" ShowHeader="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaRichiamo" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaRichiamo" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_DataRichiamo"  OnTextChanged="ValueChangedRichiami" runat="server" CampoDB="DataRichiamo" Text='<%#Eval("DataRichiamo") %>' TipoCampo="DataBreve"  />
                                    <Gec:GeDropDownList ID="ddl_TipoRichiamo" OnSelectedIndexChanged="ValueChangedRichiami" runat="server" CampoDB="TipoRichiamo.ID" />
                                    <Gec:GeTextBox ID="txt_NoteRichiamo"  OnTextChanged="ValueChangedRichiami" runat="server" CampoDB="NoteRichiamo" Text='<%#Eval("NoteRichiamo") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="cmd_AggiungiRichiamo" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AddRichiamo%>" OnClick="AggiungiRichiamo" CausesValidation="false" />

                </Gec:GeSezione>
                </ContentTemplate>
                </asp:UpdatePanel>

        <asp:UpdatePanel ID="UP_Convenzione" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneConvenzione" Descrizione="<%$ Resources:Common,ltl_DettagliConvenzione%>" CodiceSezione="Conv" UpdatePanelID="UP_Convenzione">
                    <table class="Modello">
                        <tr>
                            <td colspan="2">
                                <Gec:GeRadioButtonList runat="server" ID="rbl_TipoConvenzione" CampoDB="TipoConvenzione.id" RepeatDirection="Horizontal" OnSelectedIndexChanged="ValueChanged" />
                            </td>
                            <td colspan="2">
                                <Gec:GeCheckBox ID="chk_CreditoServizio" OnCheckedChanged="ValueChanged" CampoDB="CreditoDiServizio" runat="server" Text="<%$ Resources:Common,ltl_CreditoServizio%>" />
                                <Gec:GeCheckBox ID="chk_Consip" runat="server" CampoDB="Consip" OnCheckedChanged="ValueChanged" Text="<%$ Resources:Common,ltl_CONSIP%>" />
                            </td>

                        </tr>
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_Data1Sottoscrizione" runat="server" text="<%$ Resources:Common,ltl_Data1Sottoscrizione%>"/></td>
                            <td>
                                <Gec:GeTextBox ID="txt_DataSottoscrizione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DataConvenzione" runat="server" TipoCampo="DataBreve" />
                            </td>
                            <td colspan="2">
                                <Gec:GeCheckBox ID="chk_Rinnovo" runat="server" CampoDB="Rinnovo" OnCheckedChanged="ValueChanged" Text="<%$ Resources:Common,ltl_Rinnovo%>" />
                            </td>
                        </tr>
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_DataRinnovo" runat="server" text="<%$ Resources:Common,ltl_DataRinnovo%>"/></td>
                            <td>
                                <Gec:GeTextBox ID="txt_DataRinnovo" runat="server" CampoDB="DataRinnovo" OnTextChanged="ValueChanged" TipoCampo="DataBreve" />
                            </td>
                            <td><Gec:GeLiteral ID="ltl_DataScadenzaConvenzione" runat="server" text="<%$ Resources:Common,ltl_DataScadenzaConvenzione%>"/></td>
                            <td>
                                <Gec:GeTextBox ID="txt_ScadenzaConvenzione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DataScadConvenzione" runat="server" TipoCampo="DataBreve" />
                            </td>
                        </tr>
                        <tr>
                            <td><Gec:GeLiteral ID="ltl_FirmataDa" runat="server" text="<%$ Resources:Common,ltl_FirmataDa%>" /></td>
                            <td>
                                <Gec:GeTextBox ID="txt_FirmatarioConvenzione" OnTextChanged="ValueChanged" CampoDB="FirmatarioConvenzione" runat="server" />
                            </td>
                            <td><Gec:GeLiteral ID="ltl_Ruolo" runat="server" text="<%$ Resources:Common,ltl_Ruolo%>" /></td>
                            <td>
                                <Gec:GeTextBox ID="txt_RuoloFirmatarioConvenzione" OnTextChanged="ValueChanged" CampoDB="RuoloFirmatarioConvenzione" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" valign="top">
                                <b> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_ServiziAttiAggiuntivi%>" /><br />
                                ( <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_SpuntaSottiscrizione%>)" />)</b><br />
                                <asp:Repeater ID="lv_servizi" runat="server">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_SiglaDocumento%>" /></td>
                                                <td> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Servizio%>" /></td>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_DocumentazioneServizio" runat="server" Checked='<%#Bind("Documentazione")%>' OnCheckedChanged="ValueChangedServizi" CampoDB="Documentazione" />
                                            </td>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_servizio" runat="server" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("Servizio.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedServizi" CampoDB="Attivo" /><br />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </td>
                            <td colspan="2" valign="top">
                                <b> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_DelegheIncasso%>" /><br /> 
                                ( <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_SpuntaSeFirmate%>)" /></b><br />
                                <asp:Repeater ID="lv_deleghe" runat="server">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_SiglaDocumento%>" /></td>
                                                <td> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Delega%>" /></td>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_DocumentazioneDelega" runat="server" Checked='<%#Bind("Documentazione")%>' Text='' OnCheckedChanged="ValueChangedDeleghe" CampoDB="Documentazione" />
                                            </td>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_servizio" runat="server" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("Delega.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedDeleghe"  CampoDB="Attivo" />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>                            
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" valign="top"><b> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_AltraDocumentazione%>" /></b>
                                <br />
                                <asp:Repeater ID="lv_DocumentazioniAggiuntive" runat="server">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_SiglaDocumento%>" /></td>
                                                <td> <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Tipologia%>" /></td>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_DocumentazioneDocumentazioneAggiuntiva" runat="server" Checked='<%#Bind("Documentazione")%>' Text='' OnCheckedChanged="ValueChangedDocumentazioneAggiuntiva" CampoDB="Documentazione" />
                                            </td>
                                            <td style="margin:0;padding:0">
                                                <Gec:GeCheckBox ID="chk_DocumentazioneAggiuntiva" runat="server" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("DocumentazioneAggiuntiva.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedDocumentazioneAggiuntiva" CampoDB="Attivo" /><br />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </td>
                            <td colspan="2" valign="top">
                            </td>
                        </tr>

                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    
        <Gec:GeSezione runat="server" ID="sez_cig" Descrizione="<%$ Resources:Common,ltl_DescCig%>" CodiceSezione="CIG" Visible="false">
             <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Cig%>"/></asp:Literal>&nbsp
            <Gec:GeTextBox ID="txt_CIG" CampoDB="CIG" Columns="25" runat="server" Text='<%#Eval("CIG")%>' TipoCampo="Testuale" />
        </Gec:GeSezione>
        
        <asp:UpdatePanel ID="UP_Veicoli" runat="server">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneVeicoli" Descrizione="<%$ Resources:Common,ltl_Veicoli%>" CodiceSezione="Veicoli" UpdatePanelID="UP_Veicoli">
                    <Gec:GeGridView runat="server" CampoDB="Veicoli" ID="dg_Veicoli" AutoGenerateColumns="false" ShowHeader="true">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaVeicolo" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaVeicolo" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_MarcaModello%>">
                                <ItemTemplate>
                                    <Gec:GeDropDownList ID="ddl_Marca" AutoPostBack="true" OnSelectedIndexChanged="ValueChangedVeicoli" runat="server" CampoDB="IDMarca" />
                                    <br />
                                    <Gec:GeDropDownList ID="ddl_Modello" AutoPostBack="true" OnSelectedIndexChanged="ValueChangedVeicoli" runat="server" CampoDB="IDModello" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_TargaTelaio%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_targa" AutoPostBack="true" OnTextChanged="ValueChangedVeicoli" runat="server" CampoDB="Targa" Text='<%#Eval("Targa")%>' Columns="8" />
                                    <br />
                                    <Gec:GeTextBox ID="txt_Telaio" AutoPostBack="true" OnTextChanged="ValueChangedVeicoli" runat="server" CampoDB="Telaio" Text='<%#Eval("Telaio")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_NumeroSerialeGPS%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_NumeroSerialeGPS" AutoPostBack="true" OnTextChanged="ValueChangedVeicoli" CampoDB="NumeroSerialeGPS" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NumeroSerialeGPS")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_TipoMezzo%>">
                                <ItemTemplate>
                                    <Gec:GeDropDownList ID="ddl_TipoMezzo" AutoPostBack="true" OnSelectedIndexChanged="ValueChangedVeicoli" runat="server" CampoDB="TipoMezzo.IDTipoTariffario" />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_MatricolaDotazione%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_MatricolDotazione" AutoPostBack="true" OnTextChanged="ValueChangedVeicoli" CampoDB="MatricolaDotazione" runat="server" Text='<%#Eval("MatricolaDotazione")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_GPSAttivo%>">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_GPSAttivo" AutoPostBack="true" OnCheckedChanged="ValueChangedVeicoli" CampoDB="GPSAttivo" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "GPSAttivo")%>' Text="" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="cmd_AggiungiVeicolo" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AddVeicolo%>" OnClick="AggiungiVeicolo" CausesValidation="false" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    
        <asp:UpdatePanel runat="server" ID="UP_Dotazioni">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneDotazioni" Descrizione="<%$ Resources:Common,ltl_Dotazioni%>" CodiceSezione="Dotazioni" UpdatePanelID="UP_Dotazioni">
                    <Gec:GeGridView runat="server" CampoDB="Dotazioni" ID="dg_Dotazioni" AutoGenerateColumns="false" ShowHeader="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaDotazione" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaDotazione" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeDropDownList ID="ddl_Dotazione" AutoPostBack="true" OnSelectedIndexChanged="ValueChangedDotazioni" runat="server" CampoDB="ID" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="cmd_AggiungiDotazione" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AddDotazione%>" OnClick="AggiungiDotazione" CausesValidation="false" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    
        <asp:UpdatePanel runat="server" ID="UP_Materiali">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneMateriali" Descrizione="<%$ Resources:Common,ltl_Materiali%>" CodiceSezione="Materiali" UpdatePanelID="UP_Materiali">
                    <Gec:GeGridView runat="server" ID="dg_Materiali" AutoGenerateColumns="false" ShowHeader="true">
                        <Columns>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Tipo%>">
                                <ItemTemplate>
                                    <Gec:GeHidden ID="HD_IDTipoMateriale" runat="server" CampoDB="IDIDTipoMateriale" Value='<%#DataBinder.Eval(Container.DataItem, "TipoMateriale.id")%>' />
                                    <Gec:GeLabel ID="lbl_TipoMateriale" runat="server" CampoDB="TipoMateriale" Text='<%#DataBinder.Eval(Container.DataItem, "TipoMateriale.DescrizioneTipo")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Residuo%>">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_ValoreResiduo" runat="server" CampoDB="ValoreResiduo" Text='<%#Eval("ValoreResiduo")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Carico%>">
                                <ItemTemplate>
                                    <Gec:GeTextBox ID="txt_Valore" CampoDB="Valore" AutoPostBack="true" OnTextChanged="ValueChangedMateriale" Columns="6" runat="server" Text='<%#Eval("Valore")%>' TipoCampo="Numerico" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

     <asp:UpdatePanel runat="server" ID="up_Penne">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="Sez_Penne" Descrizione="<%$ Resources:Common,ltl_Tablet%>" CodiceSezione="Penne" UpdatePanelID="up_Penne">
                    <Gec:GeGridView runat="server" ID="gv_Penne" AutoGenerateColumns="false" ShowHeader="true">
                        <Columns>
                        <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_EliminaDotazione" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_Elimina%>" OnClick="EliminaPenna" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_UniqueId%>">
                                <ItemTemplate>
                                     <Gec:GeTextBox ID="txt_AlfanumericoPenna" CampoDB="AlfanumericoPenna" AutoPostBack="true" OnTextChanged="ValueChangedPenne" runat="server" Text='<%#Eval("AlfanumericoPenna")%>' TipoCampo="Testuale" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="cmd_AggiungiPenna" ImageUrl="~/images/simboli/add1_16x16.png" runat="server" Text="<%$ Resources:Common,ltl_AddTablet%>" OnClick="AggiungiPenna" CausesValidation="false" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    
        <asp:UpdatePanel runat="server" ID="UP_Note">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneNote" Descrizione="<%$ Resources:Common,ltl_Note%>" CodiceSezione="Note" UpdatePanelID="UP_Note">
                    <table>
                        <tr>
                            <td>
                                <asp:Literal ID="ltl_NotePerSalaOperativa" runat="server" Text="<%$ Resources:Common,ltl_NotePerSalaOperativa%>" /><br />
                                <Gec:GeTextBox ID="txt_NoteSalaOperativa" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="NoteSalaOperativa" TextMode="MultiLine" Columns="50" Rows="5" runat="server" />
                            </td>
                            <td style="padding-left:25px">
                                <asp:Literal ID="ltl_AnnotazioniVarie" runat="server" Text="<%$ Resources:Common,ltl_AnnotazioniVarie%>" />
                                <br />
                                <Gec:GeTextBox ID="txt_Note" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="Note" TextMode="MultiLine" Columns="50" Rows="5" runat="server" />
                            </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    
        <asp:UpdatePanel runat="server" ID="UP_Tratte">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneTratte" Descrizione="<%$ Resources:Common,ltl_TratteAssociate%>" CodiceSezione="Tratte" UpdatePanelID="UP_Tratte">
                    <asp:ListView ID="ListViewTratte" runat="server">
                        <LayoutTemplate>
                            <table id="table1" runat="server" cellpadding="1">
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <ItemSeparatorTemplate>
                            <tr><td colspan="3" style="border-bottom-style:dotted;border-bottom-width:1px"></td></tr>
                        </ItemSeparatorTemplate>
                        <EmptyItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td style="vertical-align: top;">
                                    <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_NoTratteAutostrada%>" />
                                    
                                </td>
                            </tr>
                        </EmptyItemTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="GeAjaxButton2" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" />
                                    <Gec:GeLinkButton ID="GeAjaxButton1" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    &nbsp;<Gec:GeLabel ID="lbl_Desc" runat="server" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="GeAjaxButton3" runat="server" Text="" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td style="vertical-align:top">
                                    <uc3:GeRicercaTratte ID="GeRicercaTratte1" runat="server" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="GeAjaxButton4" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="GeAjaxButton5" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td style="vertical-align:top">
                                    <uc3:GeRicercaTratte ID="GeRicercaTratte2" InInsert="True" runat="server" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>
                    <br />
                    <Gec:GeLinkButton ID="cmd_AggiungiTratta" runat="server" Text="<%$ Resources:Common,ltl_AddNuovaTratta%>" OnClick="AggiungiTratta" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddNuovaTratta%>" />
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
    
        <asp:UpdatePanel runat="server" ID="UP_Acconti">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneAcconti" Descrizione="<%$ Resources:Common,ltl_AccontiResidui%>" Visible="false" CodiceSezione="Acconti" UpdatePanelID="UP_Acconti">
         
                    <asp:ListView ID="LV_Acconti" runat="server">
                        <LayoutTemplate>
                            <table class="Tabella1" id="tb_Acconti" runat="server">
                                <tr>
                                    <th colspan="2"></th>
                                    <th><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Data%>" /></th>
                                    <th><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Importo%>" /></th>
                                </tr>
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <EmptyItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td colspan="2" style="vertical-align: top;">
                                    <asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_NoAcconti%>" />
                                </td>
                            </tr>
                        </EmptyItemTemplate>
                        <ItemTemplate>
                            <tr id="Tr1" runat="server">
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeLabel ID="lbl_Data" TipoCampo="DataBreve" Text='<%#Bind("DataAcconto") %>' runat="server" />
                                </td>
                                <td style="text-align: right">
                                    <Gec:GeLabel ID="lbl_Importo" Text='<%#Bind("Importo") %>' TipoCampo="Valuta" runat="server" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Data" Text='<%#Bind("DataAcconto") %>' TipoCampo="DataBreve" runat="server" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Importo" Text='<%#Bind("Importo") %>' TipoCampo="Valuta" runat="server" Obbligatorio="true" />
                                </td>
                            </tr>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_Cancel" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="cmd_Save" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Data" TipoCampo="DataBreve" runat="server" />
                                </td>
                                <td>
                                    <Gec:GeTextBox ID="txt_Importo" TipoCampo="Valuta" runat="server" />
                                </td>
                            </tr>
                        </InsertItemTemplate>
                    </asp:ListView>

                    <Gec:GeLinkButton ID="btn_NewAcconto" runat="server" Text="<%$ Resources:Common,ltl_AddAccontoResiduo%>" OnClick="AggiungiAcconto" causesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AggiungiElemento%>" />

                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>
         <table>
            <tr>
                <td style="vertical-align:top">
                <asp:UpdatePanel runat="server" ID="up_AllegatiFornitore">
                            <ContentTemplate>
                    <Gec:GeSezione ID="Sez_Allegati_Fornitore" Descrizione="<%$ Resources:Common,ltl_FileCollegati%>" runat="server" UpdatePanelID="up_AllegatiFornitore">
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
                    </Gec:GeSezione>
                      </ContentTemplate>
                        </asp:UpdatePanel>
                </td>
                <td style="vertical-align:top">
                    <Gec:GeSezione ID="Sez_Nuovi_Allegati_Assicurazione" Descrizione="<%$ Resources:Common,ltl_NuovoAllegato%>" runat="server" UpdatePanelID="UP_NuovoFile">
                        <asp:UpdatePanel runat="server" ID="UP_NuovoFile">
                            <ContentTemplate>
                                <Gec:GeRisorsaManager ID="Agg_Allegato" runat="server" />
                                <br />
                                <Gec:GeLinkButton ID="cmd_AggAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/document-new.png" Text="Aggiungi l'allegato" ToolTip="<%$ Resources:Common,ltl_AddAllegato%>" />
                            </ContentTemplate>
                        </asp:UpdatePanel>                
                    </Gec:GeSezione>
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td style="vertical-align:top">
                <asp:UpdatePanel runat="server" ID="up_AllegatiDeleghe">
                            <ContentTemplate>
                    <Gec:GeSezione ID="Sez_Allegati_Deleghe" Descrizione="<%$ Resources:Common,ltl_DelegheIncasso%>" runat="server" UpdatePanelID="up_AllegatiDeleghe">
                                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaAllegatiDeleghe" runat="server">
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
                    </Gec:GeSezione>
                      </ContentTemplate>
                        </asp:UpdatePanel>
                </td>
                <td style="vertical-align:top">
                    <Gec:GeSezione ID="Sez_Nuovi_Allegati_Deleghe" Descrizione="<%$ Resources:Common,ltl_NuovaDelega%>" runat="server" UpdatePanelID="UP_NuovaDelega">
                        <asp:UpdatePanel runat="server" ID="UP_NuovaDelega">
                            <ContentTemplate>
                                <Gec:GeRisorsaManager ID="Agg_Delega" runat="server" />
                                <br />
                                <Gec:GeLinkButton ID="cmd_AggDelega" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/document-new.png" Text="<%$ Resources:Common,ltl_AddDelega%>" ToolTip="<%$ Resources:Common,ltl_AddDelega%>" />
                            </ContentTemplate>
                        </asp:UpdatePanel>                
                    </Gec:GeSezione>
                </td>
            </tr>
        </table>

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
                    <Gec:GeLinkButton ID="lnk_AggiungiTariffa" runat="server" Text="<%$ Resources:Common,ltl_AddTariffarioFornitore%>" OnClick="AggiungiTariffario" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="<%$ Resources:Common,ltl_AddTariffarioFornitore%>" />
                    <%--<Gec:GeLinkButton ID="lnk_AggiungiDettaglio" runat="server" Text="Aggiungi un dettaglio al tariffario" OnClick="AggiungiDettaglioTariffario" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un dettaglio al tariffario" />--%>

                </ContentTemplate>
            </asp:UpdatePanel>
        </Gec:GeSezione>
        <asp:UpdatePanel ID="UP_Salva" runat="server">
            <ContentTemplate>
                <ul id="ul_Salva" class="Bottoni" style="float:right;padding-right:50px">
                    <li>
                        <Gec:GeLinkButton ID="BTN_Salva" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" OnClick="SalvaElemento" CausesValidation="true" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" SingoloClickContainer="ul_Salva" />
                    </li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>
        <Gec:GeRicercaFornitori ID="GeRicercaFornitori1" OnFornitoreSelezionato="SetItemCompleter" runat="server" />
    </Gec:GePannello>
</asp:Content>

<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AnagAgByVendCS.aspx.vb" Inherits="SAWeb.AnagAgByVendCS" %>
<%@ Register src="~/ComponentiTemplate/GeIndirizzo.ascx" tagname="GeIndirizzo" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeContatti.ascx" tagname="GeContatti" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="uc1" %>
<%@ Register src="~/ComponentiTemplate/GeAutoCompleter.ascx" tagname="GeAutoCompleter" tagprefix="Gec" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        table.Tipo1 {width:100%;}
        table.Tipo1 th {text-align:right}
        table.Tipo1 td {padding:3px 3px;}
        table.Tipo1 td.Titolo {font-weight:bold;font-size:14px;text-align:center;padding-top:8px;}
        table.Tipo1 th {width:200px}
        span.textbox    {border:1px solid grey;background-color:#FFF;padding:1px 2px;min-height:14px}

        .wrapper {width:100%;}

        .master  {width:40%; float:left;}
        .detail {width:60%; float:left;}

        @media (max-width:1400px)
        {
            .master  { float:none; display:block; position:relative;}

            .detail {  float:none; display:block; position:relative;  }

        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <asp:UpdatePanel runat="server" ID="uppAgenzieByVenCS">
        <ContentTemplate>
    
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Anagrafica Agenzie del Venditore Carta Servizi" StileCentrale="true">
        <hr />
        <legend><b>Campi di ricerca:</b></legend>
        <fieldset>
        <table >
            <tr>
                <td>Denominazione</td>
                <td ><Gec:GeTextBox ID="txtDenominazione" runat="server" TipoCampo="Testuale" Columns="35"   /></td>    
            </tr>
            <tr style="text-align:center">
                <td colspan="2" > 
                    <p><Gec:GeLinkButton ID="lnkSearch" OnClick="lnkSearch_OnClick" runat="server" Text="Ricerca" ImageUrl="~/images/simboli/search.png" /></p>
                </td>
            </tr>
            </table>
        </fieldset>

    <div style="text-align:center;padding-top:5px;">
        <asp:updateprogress id="UpdateProgress1" runat="server" associatedupdatepanelid="uppAgenzieByVenCS" dynamiclayout="true">
            <progresstemplate>
                <asp:Image ImageUrl="~/images/ajax-loader-sezione.gif" runat="server"  />
            </progresstemplate>
        </asp:updateprogress>
    </div>
    <asp:SqlDataSource runat="server" ID="sdsAgenzieByVendCS"  EnableCaching="false" ConnectionString="<%$ ConnectionStrings:ProduzioneDati  %>"
        SelectCommandType="StoredProcedure" SelectCommand="dbo.pGetAgenzieByVendCS" CancelSelectOnNullParameter="false"
        DeleteCommandType="StoredProcedure" DeleteCommand="dbo.pDeleteAgenziaByVendCS" >
        <SelectParameters>
            <Gec:UserParameter Name="IDUtente" Type="Int32" PropertyName="ID" />
            <asp:ControlParameter  Type="String" ControlID="txtDenominazione"  Name="Denominazione" />
        </SelectParameters>
        <DeleteParameters>
            <Gec:UserParameter Name="IDUtente" Type="Int32" PropertyName="ID" />
             <asp:ControlParameter Type="Int32" Name="IDAgenzia" ControlID="gvwAgenzieByVendCS" PropertyName="SelectedValue" />
        </DeleteParameters>
        
   </asp:SqlDataSource>
    <br />
    <div class="wrapper">
        <div  class="master">
            <asp:Label runat="server" ID="lblTotalCount" ></asp:Label>
            <Gec:GeGridView ID="gvwAgenzieByVendCS"  runat="server" AutoGenerateColumns="False"  CellPadding="3" DataKeyNames="idAgenzia"
                 PageSize="10"  AllowPaging="true" DataSourceID="sdsAgenzieByVendCS" OnPageIndexChanged="gvwAgenzieByVendCS_PageIndexChanged"  >
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmdDetail"  CommandName="Select"  CommandArgument='<%#Eval("idAgenzia")%>'     runat="server" CausesValidation="false" ImageUrl="~/images/simboli/view_16x16.png" ToolTip="Dettaglio" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Denominazione" HeaderText="Denominazione"  ItemStyle-HorizontalAlign="Left"  />
                    <asp:BoundField DataField="CodiceFiscale" HeaderText="Codice Fiscale"  />
                    <asp:BoundField DataField="PartitaIva" HeaderText="Partita Iva"  />
                    <asp:BoundField DataField="Abilitato" HeaderText="Abilitato"  />
                    <asp:BoundField DataField="TipoFornitore" HeaderText="Tipo Fornitore"  />
                    <asp:BoundField DataField="idAgenzia" Visible="false" />
                    <asp:TemplateField Visible="false">
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmdDelete" CommandName="Delete" OnCommand="Elimina" CommandArgument='<%#Eval("idAgenzia")%>'  runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Elimina" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <AlternatingRowStyle HorizontalAlign="Center" />
            </Gec:GeGridView>

            
            <Gec:GeLinkButton ID="cmdAdd"  OnClick="ShowDetailFormView" runat="server"   Text="Aggiungi Nuovo"  CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un nuovo elemento" />
        </div>
        <div class="detail">
        <asp:SqlDataSource runat="server" ID="sdsAgenzia"  EnableCaching="false" ConnectionString="<%$ ConnectionStrings:ProduzioneDati  %>"
        SelectCommandType="StoredProcedure" SelectCommand="dbo.pGetAgenzieByVendCS" CancelSelectOnNullParameter="false"
        UpdateCommandType="StoredProcedure" UpdateCommand="dbo.pUpdateAgenziaByVendCS"
        InsertCommandType="StoredProcedure" InsertCommand="dbo.pInsertAgenziaByVendCS" 
        OnInserted ="sdsAgenzia_Inserted">
        <SelectParameters>
            <Gec:UserParameter Name="IDUtente" Type="Int32" PropertyName="ID" />
            <asp:ControlParameter  Type="String" ControlID="txtDenominazione"  Name="Denominazione" />
            <asp:ControlParameter Type="Int32" Name="IDAgenzia" ControlID="gvwAgenzieByVendCS" PropertyName="SelectedValue" />
        </SelectParameters>
        <UpdateParameters>
            <Gec:UserParameter Name="IDUtente" Type="Int32" PropertyName="ID" />
            <asp:ControlParameter Type="Int32" Name="IDAgenzia" ControlID="gvwAgenzieByVendCS" PropertyName="SelectedValue" />
        </UpdateParameters>
        <InsertParameters>
            <Gec:UserParameter Name="IDUtente" Type="Int32" PropertyName="ID" />
            <asp:Parameter Direction="Output" Name="NewIDAgenzia" Type="Int32" />
        </InsertParameters>
   </asp:SqlDataSource>
        <asp:SqlDataSource runat="server" ID="sdsTitoli" EnableCaching="false" ConnectionString="<%$ ConnectionStrings:ProduzioneDati  %>" 
                SelectCommand="select IDTitolo,Titolo from Titoli order by Titolo">
        </asp:SqlDataSource>
        <asp:SqlDataSource runat="server" ID="sdsTipiAgenzia" EnableCaching="false" ConnectionString="<%$ ConnectionStrings:ProduzioneDati  %>" 
            SelectCommand="select distinct idTipoAgenzia,TipoAgenzia from TipiAgenzia order by TipoAgenzia">
        </asp:SqlDataSource>
        <asp:SqlDataSource runat="server" ID="sdsVenditoreCollegato" EnableCaching="false" ConnectionString="<%$ ConnectionStrings:ProduzioneDati  %>" 
                SelectCommand="pGetVenditoriCollegati" SelectCommandType="StoredProcedure" >
                <SelectParameters>
                    <Gec:UserParameter Name="IDUtente" Type="Int32" PropertyName="ID" />
                </SelectParameters>
        </asp:SqlDataSource>
    <p><asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="true" Text="Record salvato con successo" Visible="false"></asp:Label></p>
    <asp:FormView runat="server" ID="fvwAgenzia" DataSourceID="sdsAgenzia"  DefaultMode="Edit" DataKeyNames="idAgenzia" Visible="false" Width="100%" OnDataBound="fvwAgenzia_OnDataBound" >
            <InsertItemTemplate>
                <table class="BoxCentrale" style="margin-bottom:10px;width:70%" >
                    <tr>
                    <td class="Testa2"></td>
                    <td class="Testa2">Modifica Agenzia</td>
                    <td class="Testa3"></td>
                    </tr>
                    <tr>
                    <td class="Centro1"></td>
                    <td class="Centro2">
                                       
                <table class="Tipo1">
                    <tr>
                        <td colspan="2" class="Titolo" valign="top">Dati Anagrafici<hr /></td>
                    </tr>
                    <tr>
                        <th><asp:Label ID="lblTipoPersona" runat="server" Text="Tipo Persona (*)" /></th>
                        <td>
                            <Gec:GeRadioButtonList ID="rbl_TipoPersona" runat="server" ValoreDB='<%# Bind("IDTipoPersona") %>' OnSelectedIndexChanged="rbl_TipoPersona_SelectedIndexChanged" RepeatDirection="Horizontal" AutoPostBack="True" CampoDB="TipoPersona" RepeatLayout="Flow">
                                <asp:ListItem Value="1" Text="Fisica" Selected="True" />
                                <asp:ListItem Value="2" Text="Giuridica" />
                            </Gec:GeRadioButtonList>
                        </td>
                    </tr>
                    <%--<tr>
                        <th><Gec:GeLabel ID="lblTitolo" runat="server" Text="Titolo" /></th>
                        <td>
                            <Gec:GeDropDownList runat="server" ID="ddlTitolo" DataSourceID="sdsTitoli" EnableViewState="false"
                                DataTextField="Titolo" DataValueField="IDTitolo">
                            </Gec:GeDropDownList>
                        </td>
                    </tr>--%>
                    <tr>
                        <th>
                            <Gec:GeLabel ID="lbl_Cognome" runat="server" Text="Cognome (*)" /></th>
                        <td>
                            <Gec:GeTextBox ID="txt_Cognome" runat="server"   Text='<%# Bind("Cognome")%>' MaxLength="50" Columns="80" />
                            <asp:RequiredFieldValidator ID="rfvCognome" runat="server" ControlToValidate="txt_Cognome" ValidationGroup="CreateAgenzia" 
                              Display="Dynamic" CssClass="Validator">
                                <asp:Image ID="Image5" runat="server" ImageUrl="~/images/simboli/Error.png" ToolTip="Campo obbligatorio." />
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <th>
                            <Gec:GeLabel ID="lbl_Nome" runat="server" Text="Nome (*)" /></th>
                        <td>
                            <Gec:GeTextBox ID="txt_Nome" runat="server"  Text='<%# Bind("Nome")%>' MaxLength="50" Columns="80" />
                            <asp:RequiredFieldValidator ID="rfvNome" runat="server" ControlToValidate="txt_Nome" ValidationGroup="CreateAgenzia" 
                              Display="Dynamic" CssClass="Validator">
                                <asp:Image ID="Image1" runat="server" ImageUrl="~/images/simboli/Error.png" ToolTip="Campo obbligatorio." />
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <th>Codice Fiscale</th>
                        <td>
                            <Gec:GeTextBox ID="GeTextBox1" runat="server" OnTextChanged="ModificaPersona" Text='<%# Bind("CodiceFiscale")%>' TipoCampo="Codicefiscale" MaxLength="16" />
                        </td>
                    </tr>
                    <tr>
                        <th>Partita IVA</th>
                        <td>
                            <Gec:GeTextBox ID="txt_Piva" runat="server" TipoCampo="PartitaIva" OnTextChanged="ModificaPersona" Text='<%# Bind("PartitaIva")%>' CampoDB="PartitaIva" /></td>
                    </tr>
                    <%--<asp:Panel ID="pnlDatiAnagraficiPersonaFisica" runat="server">
                        <tr>
                            <th>
                                <Gec:GeLabel ID="lbl_Sesso" runat="server" Text="Sesso" /></th>
                            <td>
                                <Gec:GeDropDownList ID="ddlSesso" runat="server" OnSelectedIndexChanged="ModificaPersona" CampoDB="Sesso">
                                    <asp:ListItem Text="" />
                                    <asp:ListItem Text="Maschio" Value="M" />
                                    <asp:ListItem Text="Femmina" Value="F" />
                                </Gec:GeDropDownList>
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <Gec:GeLabel ID="lbl_DataNascita" runat="server" Text="Data di Nascita" /></th>
                            <td>
                                <Gec:GeTextBox ID="txt_DataNascita" runat="server" TipoCampo="DataBreve" OnTextChanged="ModificaPersona" Text='<%# Bind("DataNascita") %>' />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <Gec:GeLabel ID="lbl_ComuneNascita" runat="server" Text="Comune di Nascita"  />
                            </th>
                            <td>
                                <Gec:GeAutoCompleter ID="AcComuneNascita" OnValoreSettato="AcComuneNascita_OnValoreSettato"
                                    ServiceMethod="GetComuni"
                                    ContextKey="-1"
                                    Columns="80"
                                    CampoDB="idComuneNascita"
                                    ValoreDB='<%# Eval("IDComuneNascita") %>'
                                    Text='<%# Eval("Comune")%>'
                                    runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <Gec:GeLabel ID="lbl_ProvinciaNascita" runat="server" Text="Provincia di Nascita" />
                            </th>
                            <td>
                                <Gec:GeTextBox ID="txt_ProvinciaNascita" runat="server" CampoDB="ProvinciaNascita" SolaLettura="true"  AutoSize="true" Text='<%# Eval("Provincia")%>' />
                                <Gec:GeTextBox ID="txt_ProvinciaNascitaSigla" runat="server" SolaLettura="true" Columns="2" AutoSize="true" CampoDB="ProvinciaNascitaSigla" Text='<%# Eval("Sigla")%>' />
                            </td>
                        </tr>
                    </asp:Panel>--%>
                <tr>
                    <td colspan="2" style="padding-bottom: 5px">
                        <uc1:GeIndirizzo ID="GeIndirizzo_Residenza" runat="server" Titolo="Indirizzo Residenza" />
                        <Gec:GeCheckBox ID="Chk_Spedizione" runat="server" Text="Specifica un indirizzo di recapito alternativo" AutoPostback="true" OnCheckedChanged="ModificaPersona" />
                        <uc1:GeIndirizzo ID="GeIndirizzo_Recapito" runat="server" Titolo="Indirizzo Recapito" Visible="false" />
                    </td>
                </tr>
                    <tr>
                        <td colspan="2">
                            <uc1:GeContatti ID="ContattiAgenzia" runat="server" />
                            <asp:Label ID="msgContatti" runat="server" Text="Email già censita nel sistema" ForeColor="red" Font-Bold="true" Visible="false"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">Verrà inviata alla mail di contatti una comunicazione con le credenziali di accesso al sistema</td>
                    </tr>
                    <tr>
                        <td colspan="2" class="Titolo" valign="top">Agenzia<hr />
                        </td>
                    </tr>
                    <tr>
                        <th>Tipo Agenzia (*)</th>
                        <td>
                            <asp:HiddenField ID="hfTipoAgenzia" runat="server" Value='<%# Eval("idTipoAgenzia")%>' />
                            <Gec:GeDropDownList runat="server" ID="ddlTipoAgenzia" DataSourceID="sdsTipiAgenzia" EnableViewState="false"
                                DataTextField="TipoAgenzia" DataValueField="idTipoAgenzia">
                            </Gec:GeDropDownList>
                        </td>
                    </tr>
                    <tr> 
                        <th>Venditore Collegato (*)</th>
                        <td>
                            <asp:HiddenField ID="hfVenditoreCollegato" runat="server" Value='<%# Eval("IDFornitoreCollegato")%>' />
                            <Gec:GeDropDownList ID="ddl_VenditoreCollegato" runat="server" DataSourceID="sdsVenditoreCollegato"
                                DataTextField="Venditore" DataValueField="IDFornitoreVendCS" Obbligatorio="true">
                            </Gec:GeDropDownList>
                        </td>
                    </tr>
                    
                    <tr>
                        <td colspan="2">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: right">
                            <Gec:GeLinkButton ID="cmdInsert" CommandName="Insert" runat="server" Text="Salva" ImageUrl="~/images/simboli/Save32x32.png" CausesValidation="true" ValidationGroup="CreateAgenzia" ToolTip="Salva" Visible="true" /></td>
                    </tr>
                </table>  
                    
                        
                    </td><td class="Centro3"></td>
                    </tr>
                    <tr>
                    <td class="Piede1"></td>
                    <td class="Piede2"></td>
                    <td class="Piede3"></td>
                    </tr>
                    </table>                
            </InsertItemTemplate>
            <EditItemTemplate>
                   <table class="BoxCentrale" style="margin-bottom:10px;width:70%" >
                    <tr>
                    <td class="Testa2"></td>
                    <td class="Testa2">Modifica Agenzia</td>
                    <td class="Testa3"></td>
                    </tr>
                    <tr>
                    <td class="Centro1"></td>
                    <td class="Centro2">
                    <table class="Tipo1">
                       <tr>
                            <td colspan="2" class="Titolo" valign="top">Dati Anagrafici<hr /></td>
                       </tr>
                       <asp:HiddenField ID="hfIDUtenteAgenzia" runat="server" Value='<%# Bind("IDUtenteAgenzia") %>' />
                        <tr>
                        <th><asp:Label ID="lblTipoPersona" runat="server" Text="Tipo Persona (*)" /></th>
                        <td>
                            <Gec:GeRadioButtonList ID="rbl_TipoPersona" runat="server" ValoreDB='<%# Bind("IDTipoPersona") %>'   OnSelectedIndexChanged="rbl_TipoPersona_SelectedIndexChanged" RepeatDirection="Horizontal" AutoPostBack="True" CampoDB="TipoPersona" RepeatLayout="Flow">
                                <asp:ListItem Value="1" Text="Fisica" Selected="True" />
                                <asp:ListItem Value="2" Text="Giuridica" />
                            </Gec:GeRadioButtonList>
                        </td>
                    </tr>
                    <%-- <tr>
                        <th><Gec:GeLabel ID="lblTitolo" runat="server" Text="Titolo" /></th>
                        <td>
                            <asp:HiddenField ID="hfTitolo" runat="server" Value='<%# Eval("IDTitolo") %>' />
                            <Gec:GeDropDownList runat="server" ID="ddlTitolo" DataSourceID="sdsTitoli"  EnableViewState="false"
                                DataTextField="Titolo" DataValueField="IDTitolo"  >
                            </Gec:GeDropDownList>
                        </td>
                    </tr>--%>
                    <tr>
                        <th><Gec:GeLabel ID="lbl_Cognome" runat="server" Text="Cognome (*)" /></th>
                        <td><Gec:GeTextBox ID="txt_Cognome" runat="server"  Text='<%# Bind("Cognome")%>' MaxLength="50" Columns="80" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_Cognome" ValidationGroup="EditAgenzia" 
                              Display="Dynamic" CssClass="Validator">
                                <asp:Image ID="Image1" runat="server" ImageUrl="~/images/simboli/Error.png" ToolTip="Campo obbligatorio." />
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <th><Gec:GeLabel ID="lbl_Nome" runat="server" Text="Nome (*)" /></th>
                        <td><Gec:GeTextBox ID="txt_Nome" runat="server" Text='<%# Bind("Nome")%>' MaxLength="50" Columns="80" />
                            <asp:RequiredFieldValidator ID="rfvNome" runat="server" ControlToValidate="txt_Nome" ValidationGroup="EditAgenzia" 
                              Display="Dynamic" CssClass="Validator">
                                <asp:Image ID="Image2" runat="server" ImageUrl="~/images/simboli/Error.png" ToolTip="Campo obbligatorio." />
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <th>Codice Fiscale</th>
                        <td>
                            <Gec:GeTextBox ID="GeTextBox1" runat="server" OnTextChanged="ModificaPersona" Text='<%# Bind("CodiceFiscale")%>' TipoCampo="Codicefiscale"  MaxLength="16" />
                        </td>
                    </tr>
                    <tr>
                        <th>Partita IVA</th>
                        <td><Gec:GeTextBox ID="txt_Piva" runat="server" TipoCampo="PartitaIva" OnTextChanged="ModificaPersona" Text='<%# Bind("PartitaIva")%>' /></td>
                    </tr>
                    <%--<asp:Panel ID="pnlDatiAnagraficiPersonaFisica" runat="server">
                    <tr>
                        <th><Gec:GeLabel ID="lbl_Sesso" runat="server" Text="Sesso" /></th>
                        <td>
                            <asp:HiddenField ID="hfSesso" runat="server" Value='<%# Eval("Sesso")%>' />
                            <Gec:GeDropDownList ID="ddlSesso" runat="server"  OnSelectedIndexChanged="ModificaPersona" CampoDB="Sesso">
                                <asp:ListItem Text="" />
                                <asp:ListItem Text="Maschio" Value="M" />
                                <asp:ListItem Text="Femmina" Value="F" />
                            </Gec:GeDropDownList>
                        </td>
                    </tr>
                    <tr>
                        <th><Gec:GeLabel ID="lbl_DataNascita" runat="server" Text="Data di Nascita" /></th>
                        <td>
                            <Gec:GeTextBox ID="txt_DataNascita" runat="server" TipoCampo="DataBreve" OnTextChanged="ModificaPersona" Text='<%# Bind("DataNascita") %>' />
                        </td>
                    </tr>
                    <tr>
                        <th>
                            <Gec:GeLabel ID="lbl_ComuneNascita" runat="server" Text="Comune di Nascita" />
                        </th>
                        <td>
                            <Gec:GeAutoCompleter ID="AcComuneNascita"  OnValoreSettato="AcComuneNascita_OnValoreSettato"
                                                ServiceMethod="GetComuni" 
                                                ContextKey="-1"
                                                Columns="80"
                                                CampoDB ="idComuneNascita"
                                                ValoreDB='<%# Eval("IDComuneNascita") %>'
                                                Text='<%# Eval("Comune")%>' 
                                                runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <th>
                            <Gec:GeLabel ID="lbl_ProvinciaNascita" runat="server" Text="Provincia di Nascita" />
                        </th>
                        <td>
                            <Gec:GeTextBox ID="txt_ProvinciaNascita" runat="server" CampoDB="ProvinciaNascita" SolaLettura="true" AutoSize="true" Text='<%# Eval("Provincia")%>' />
                            <Gec:GeTextBox ID="txt_ProvinciaNascitaSigla" runat="server" SolaLettura="true" Columns="2" Autosize="true" CampoDB="ProvinciaNascitaSigla" Text='<%# Eval("Sigla")%>' />
                        </td>
                    </tr>
                    </asp:Panel>--%>
                  <tr>
                        <td colspan="2" style="padding-bottom:5px">
                             <asp:HiddenField ID="hfIDIndirizzoResidenza" runat="server" Value='<%# Eval("IDIndirizzoResidenza")%>' />
                             <asp:HiddenField ID="hfIndirizzoResidenza" runat="server" Value='<%# Eval("IndirizzoResidenza")%>' />
                             <asp:HiddenField ID="hfCivicoResidenza" runat="server" Value='<%# Eval("CivicoResidenza")%>' />
                             <asp:HiddenField ID="hfCapResidenza" runat="server" Value='<%# Eval("CapResidenza")%>' />
                             <asp:HiddenField ID="hfIDComuneResidenza" runat="server" Value='<%# Eval("IDComuneResidenza")%>' />
                             <asp:HiddenField ID="hfComuneResidenza" runat="server" Value='<%# Eval("ComuneResidenza")%>' />
                             <asp:HiddenField ID="hfSiglaResidenza" runat="server" Value='<%# Eval("SiglaResidenza")%>' />
                            <uc1:GeIndirizzo id="GeIndirizzo_Residenza"  runat="server" Titolo="Indirizzo Residenza"  />
                            <Gec:GeCheckBox ID="Chk_Spedizione" runat="server" Text="Specifica un indirizzo di recapito alternativo" AutoPostBack="true" OnCheckedChanged="ModificaPersona" />

                             <asp:HiddenField ID="hfIDIndirizzoRecapito" runat="server" Value='<%# Eval("IDIndirizzoRecapito")%>' />
                             <asp:HiddenField ID="hfIndirizzoRecapito" runat="server" Value='<%# Eval("IndirizzoRecapito")%>' />
                             <asp:HiddenField ID="hfCivicoRecapito" runat="server" Value='<%# Eval("CivicoRecapito")%>' />
                             <asp:HiddenField ID="hfCapRecapito" runat="server" Value='<%# Eval("CapRecapito")%>' />
                             <asp:HiddenField ID="hfIDComuneRecapito" runat="server" Value='<%# Eval("IDComuneRecapito")%>' />
                             <asp:HiddenField ID="hfComuneRecapito" runat="server" Value='<%# Eval("ComuneRecapito")%>' />
                             <asp:HiddenField ID="hfSiglaRecapito" runat="server" Value='<%# Eval("SiglaRecapito")%>' />
                            <uc1:GeIndirizzo id="GeIndirizzo_Recapito" runat="server" Titolo="Indirizzo Recapito" Visible="false" />
                        </td>
                    </tr>
                <tr>
                    <td colspan="2">
                        <uc1:GeContatti id="ContattiAgenzia" runat="server"  />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="Titolo" valign="top">Dati Anagrafici<hr /></td>
                </tr>
                <tr>
                    <th >Tipo Agenzia (*)</th>
                    <td>
                        <asp:HiddenField ID="hfTipoAgenzia" runat="server" Value='<%# Eval("idTipoAgenzia")%>' />
                        <Gec:GeDropDownList runat="server" ID="ddlTipoAgenzia" DataSourceID="sdsTipiAgenzia"  EnableViewState="false"
                            DataTextField="TipoAgenzia" DataValueField="idTipoAgenzia"    >
                        </Gec:GeDropDownList>
                    </td>
                </tr>
                <tr>
                    <th > Venditore Collegato (*)</th>
                    <td > 
                        <asp:HiddenField ID="hfVenditoreCollegato" runat="server" Value='<%# Eval("IDFornitoreVendCS")%>' />
                        <Gec:GeDropDownList ID="ddl_VenditoreCollegato" runat="server" DataSourceID="sdsVenditoreCollegato" 
                                DataTextField="Venditore" DataValueField="IDFornitoreVendCS" Obbligatorio="true" >
                        </Gec:GeDropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: right">
                        <Gec:GeLinkButton ID="cmdUpdate" CommandName="Update" runat="server" Text="Salva" ImageUrl="~/images/simboli/Save32x32.png" CausesValidation="true" ValidationGroup="EditAgenzia" ToolTip="Salva" Visible="true" />
                    </td>
                </tr>
                   
                </table>  
                
                    </td><td class="Centro3"></td>
                    </tr>
                    <tr>
                    <td class="Piede1"></td>
                    <td class="Piede2"></td>
                    <td class="Piede3"></td>
                    </tr>
                    </table>
            </EditItemTemplate>
        </asp:FormView>
        </div>

    </div>
        </Gec:GePannello>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

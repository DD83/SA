<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Strade.aspx.vb" Inherits="SAWeb.Strade" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<%@ Register src="~/ComponentiTemplate/GeTratta.ascx" tagname="GeTratta" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_Strade%>" StileCentrale="true">
        <asp:UpdatePanel runat="server" ID="Up_Dati">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneAuto" Descrizione="<%$ Resources:Common,ltl_Autostrada%>" CodiceSezione="AutoStra" UpdatePanelID="Up_Dati">
                    <table>
                        <tr>
                            <td><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_NumeroAutostrada%>" /></td>
                            <td><Gec:GeTextBox ID="TXT_NumeroAutoStra" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="NumeroStrada" runat="server"/></td>
                            <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_DenominazioneAutostrada%>" /></td>
                            <td><Gec:GeTextBox ID="TXT_AutoStrada" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="Strada" runat="server"/></td>
                        </tr>
                    </table>
                </Gec:GeSezione>

                <Gec:GeSezione runat="server" ID="GeSezioneStra" Descrizione="<%$ Resources:Common,ltl_Strada%>" CodiceSezione="Stra">
                    <table>
                        <tr>
                            <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Regione%>" /></td>
                            <td>
                                <Gec:GeAutoCompleter ID="AUT_Regione" runat="server"
                                                    ServiceMethod="GetRegione" 
                                                    OnValoreSettato="SetItemCompleter"
                                                    CampoDB="IDRegione" 
                                                    ContextKey="-1"
                                                    columns="40"
                                                    TabIndex="1" />
                            </td>
                            <td><asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Denominazione%>" /></td>
                            <td><Gec:GeTextBox ID="TXT_Denominazione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDb="Strada" runat="server" TabIndex="5" Columns="40" /></td>
                        </tr>
                        <tr>
                            <td><asp:Literal ID="Literal4" runat="server" Text="<%$ Resources:Common,ltl_Provincia%>" /></td>
                            <td>
                                <Gec:GeAutoCompleter ID="AUT_Provincia" runat="server"
                                                    ServiceMethod="GetProvince" 
                                                    OnValoreSettato="SetItemCompleter"
                                                    CampoDB="IDProvincia" 
                                                    ContextKey="-1"
                                                    columns="40"
                                                    TabIndex="2" />
                            </td>
                            <td><asp:Literal ID="Literal5" runat="server" Text="<%$ Resources:Common,ltl_TipoStrada%>" /></td><td><Gec:GeDropDownList ID="DDL_TipoStrada" AutoPostBack="true" onselectedindexchanged="ValueChanged" runat="server" CampoDB="IDTipoStrada" TabIndex="6" /></td>
                        </tr>
                        <tr>
                            <td><asp:Literal ID="Literal6" runat="server" Text="<%$ Resources:Common,ltl_Comune%>" /></td>
                            <td>
                                <Gec:GeAutoCompleter ID="AUT_Comune" runat="server"
                                                    ServiceMethod="GetComuni" 
                                                    OnValoreSettato="SetItemCompleter"
                                                    CampoDB="IDComune" 
                                                    ContextKey="-1"
                                                    columns="40"
                                                    TabIndex="3" />
                            </td>

                            <td><asp:Literal ID="Literal7" runat="server" Text="<%$ Resources:Common,ltl_Gestore%>" /></td>
                            <td>
                                <Gec:GeAutoCompleter ID="AUT_Gestore" runat="server"
                                                        ServiceMethod="GetFornitoriTipo" 
                                                        OnValoreSettato="SetItemCompleter"
                                                        CampoDB="ID" 
                                                        ContextKey="Enti"
                                                        columns="40"
                                                        TabIndex="7" />
                            </td>
                        </tr>
                        <tr>
                            <td><asp:Literal ID="Literal8" runat="server" Text="<%$ Resources:Common,ltl_Circoscrizione%>" /></td>
                            <td><Gec:GeDropDownList ID="DDL_Circoscrizione" SolaLettura="True" AutoPostBack="true"  onselectedindexchanged="ValueChanged" runat="server" CampoDB="IDCircoscrizione" TabIndex="4" /></td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
                
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel runat="server" ID="upd_tratte">
            <ContentTemplate>
                <Gec:GeSezione runat="server" ID="GeSezioneTratte" Descrizione="<%$ Resources:Common,ltl_Tratte%>" CodiceSezione="Tra" UpdatePanelID="upd_tratte">
                    <asp:ListView ID="ListViewTratte" runat="server">
                        <LayoutTemplate>
                            <table class="ModelloInModello" id="table1" runat="server">
                                <tr runat="server" id="itemPlaceholder" />
                            </table>
                        </LayoutTemplate>
                        <ItemSeparatorTemplate>
                            <tr><td colspan="3" style="border-bottom-style:dotted;border-bottom-width:1px"></td></tr>
                        </ItemSeparatorTemplate>
                        <EmptyDataTemplate>
                            <tr id="Tr1" runat="server">
                                <td style="vertical-align:top;">
                                    <asp:Literal ID="Literal9" runat="server" Text="<%$ Resources:Common,ltl_NoTRatteAutostrada%>" />
                                    
                                </td>

                            </tr>
                        </EmptyDataTemplate>
                        <ItemTemplate>
                            <tr id="Tr2" runat="server">
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="GeLinkButton2" runat="server" CommandName="Delete"  CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" />
                                    <Gec:GeLinkButton ID="GeLinkButton1" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" ToolTip="<%$ Resources:Common,ltl_ModificaElemento%>" />
                                </td>
                                <td>
                                    <Gec:GeLabel ID="lbl_Tratta" text='<%#Eval("Tratta")%>' runat="server" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="cmd_RimuoviFornitore" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="GeLinkButton3" runat="server" Text="" CommandName="Update" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td style="vertical-align:top;">
                                    <uc1:GeTratta ID="GeTratta1" runat="server" />
                                </td>
                            </tr>                                
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <tr>
                                <td colspan="2" style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                    <Gec:GeLinkButton ID="GeLinkButton4" runat="server" Text="" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" ToolTip="<%$ Resources:Common,ltl_AnnullaAzione%>" />
                                    <Gec:GeLinkButton ID="GeLinkButton5" runat="server" Text="" CommandName="Insert" CausesValidation="false" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_SalvaElemento%>" />
                                </td>
                                <td style="vertical-align:top;">
                                    <uc1:GeTratta ID="GeTratta2" runat="server" />
                                </td>
                            </tr>                                
                        </InsertItemTemplate>
                    </asp:ListView>
                    <br />
                    <Gec:GeLinkButton ID="cmd_AggiungiTratta" runat="server"  Text="<%$ Resources:Common,ltl_AddNuovaTratta%>" OnClick="AggiungiElemento" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un nuovo elemento" />

                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="UP_Salva" runat="server">
            <ContentTemplate>
                <ul id="ul_Salva" class="Bottoni" style="width:100%;text-align:right">
                    <li style="padding-right:50px">
                        <Gec:GeLinkButton ID="BTN_Salva" runat="server" Text="<%$ Resources:Common,ltl_Salva%>" OnClick="SalvaElemento" ImageUrl="~/images/simboli/Save16x16.png" ToolTip="<%$ Resources:Common,ltl_Salva%>" SingoloClickContainer="ul_Salva" />
                    </li>
                </ul>
            </ContentTemplate>
        </asp:UpdatePanel>


    </Gec:GePannello>

</asp:Content>

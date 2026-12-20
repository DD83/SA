<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GestioneModelliDocumenti.aspx.vb" Inherits="SAWeb.GestioneModelliDocumenti" 
    title="Pagina senza titolo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
     <Gec:GePannello ID="pnl_GestModDoc" runat="server" Titolo="Gestione Modelli Documenti">
     
        <Gec:GeSezione ID="szn_generali" runat="server" Descrizione="Caratteristiche generali e Aspetto">
            <table>
                <tr>
                    <td>
                        Tipo
                        <Gec:GeDropDownList ID="ddl_Tipo" runat="server" CampoDB="IDTipoDocumento" Obbligatorio="true" />
                    </td>
                    <td>
                        Codice
                        <Gec:GeTextBox ID="txt_Codice" runat="server" Obbligatorio="true" Columns="10" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Nome
                        <Gec:GeTextBox ID="txt_Nome" runat="server" Obbligatorio="true" Columns="48" />
                    </td>
                    <td>
                        Descrizione
                        <Gec:GeTextBox ID="txt_Descrizione" runat="server" Columns="48" Obbligatorio="true" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <Gec:GeCheckBox ID="chk_DataBloc" runat="server" Text="Data documento bloccata" />
                    </td>
                    <td>
                        <Gec:GeCheckBox ID="chk_NumDoc" runat="server" Text="Numero documento bloccato" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <Gec:GeCheckBox ID="chk_Reset" runat="server" Text="Reset annuale del numero documento" />
                    </td>
                    <td>
                        <Gec:GeCheckBox ID="chk_Oggetto" runat="server" Text="Oggetto documento manuale" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Prefisso numero autoincrementante
                        <Gec:GeTextBox ID="txt_Prefisso" runat="server" />
                    </td>
                    <td>
                        Suffisso numero autoincrementante
                        <Gec:GeTextBox ID="txt_Suffisso" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Controllo da utilizzare
                        <Gec:GeTextBox ID="txt_ControlloUtil" AutoPostBack="true" runat="server" Obbligatorio="true" Columns="38" />
                    </td>
                    <td>
                        Codice ricerca
                        <Gec:GeTextBox ID="txt_ControlloRicerche" runat="server" Columns="30" CampoDB="RicercheAscx" />
                    </td>
                </tr>
                <tr>
                    <td>
                        Controller
                        <Gec:GeTextBox ID="txt_Controller" AutoPostBack="true" runat="server" Obbligatorio="true" Columns="80" />
                    </td>
                    <td>
                        Entità
                        <Gec:GeTextBox ID="txt_Entita" runat="server" Columns="65" CampoDB="RicercheAscx" Obbligatorio="true" />
                    </td>
                </tr>
            </table>
        </Gec:GeSezione>

        <Gec:GeSezione ID="szn_Report" runat="server" Descrizione="Modello di Report">
            <Gec:GeGridView ID="gv_Report" AutoGenerateColumns="false" runat="server" AllowPaging="false">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <Gec:GeLinkButton ID="cmd_Salva" runat="server" CommandName="Update" ImageUrl="~/images/simboli/Save16x16.png" />
                            <Gec:GeLinkButton ID="cmd_Anulla" runat="server" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Descrizione">
                        <ItemTemplate>
                           <Gec:GeLabel ID="lbl_Descrizione"  runat="server" text='<%#Bind("Descrizione")%>'/>
                        </ItemTemplate>
                        <EditItemTemplate>
                           <Gec:GeTextBox ID="txt_Descrizione" runat="server" Obbligatorio="true" Columns="35" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="File Stampa">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_FileStampa"  runat="server" text='<%#Bind("FileStampa")%>'/>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <Gec:GeTextBox ID="txt_FileStampa" runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
            <Gec:GeLinkButton ID="lb_AggiungiReport" runat="server" Text="Aggiungi una nuovo Report" ImageUrl="~/images/simboli/add1_16x16.png" />
        </Gec:GeSezione>

        <Gec:GeSezione ID="szn_Sezioni" runat="server" Descrizione="Dati del controllo">
            <Gec:GeGridView ID="gv_Sezioni" runat="server" AutoGenerateColumns="false" AllowPaging="false">
                <Columns>
                    <asp:TemplateField HeaderText="Nome">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Nome"  runat="server" text='<%#Bind("Codice")%>'/>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Descrizione">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_DescSez"  runat="server" text='<%#Bind("Descrizione")%>'/>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
        </Gec:GeSezione>
        
        <Gec:GeSezione ID="szn_StatiDoc" runat="server" Descrizione="Stati del documento">
              <Gec:GeGridView ID="gv_StatiDoc" AutoGenerateColumns="false" runat="server" AllowPaging="false">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" />
                            <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <Gec:GeLinkButton ID="cmd_Salva" runat="server" CommandName="Update" ImageUrl="~/images/simboli/Save16x16.png" />
                            <Gec:GeLinkButton ID="cmd_Anulla" runat="server" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Codice">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Codice"  runat="server" text='<%#Bind("Codice")%>'/>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <Gec:GeTextBox ID="txt_Codice" Text='<%#Eval("Codice")%>' Columns="5" runat="server" Obbligatorio="true" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Stato">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Stato"  runat="server" text='<%#Bind("Stato")%>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <Gec:GeTextBox ID="txt_Stato" runat="server" Text='<%#Eval("Stato")%>' Columns="20" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Descrizione">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Descrizione"  runat="server" text='<%#Bind("DescrizioneTipo")%>'/>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <Gec:GeTextBox ID="txt_Descrizione" runat="server" Text='<%#Eval("DescrizioneTipo")%>' Columns="20" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
            <Gec:GeLinkButton ID="lb_AggiungiStati" runat="server" Text="Aggiungi un nuovo Stato al Documento" ImageUrl="~/images/simboli/add1_16x16.png" />
        </Gec:GeSezione>
         <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server" Text="Salva" />
    </Gec:GePannello>                            
</asp:Content>

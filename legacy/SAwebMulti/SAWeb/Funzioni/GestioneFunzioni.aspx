<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GestioneFunzioni.aspx.vb" Inherits="SAWeb.GestioneFunzioni" 
    title="Pagina senza titolo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <asp:UpdatePanel ID="up_Funzioni" runat="server">
    <ContentTemplate>
        <Gec:GePannello ID="pnl_Funzioni" Titolo="Gestione funzioni" runat="server">
            <Gec:GeSezione ID="sez_Ricerca" Descrizione="Ricerca" runat="server" UpdatePanelID="up_Funzioni">
                <table>
                    <tr>
                        <td>
                            Codice funzione
                        </td>
                        <td>
                            <Gec:GeTextBox ID="txt_CodFun" CampoDB="CodFunzione" runat="server" AutoPostBack="true" />
                        </td>
                        <td>
                            <Gec:GeCheckBox ID="chk_cancellato" runat="server" AutoPostBack="true" Text="Cancellata" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Funzione
                        </td>
                        <td>
                            <Gec:GeTextBox ID="txt_DescFun" CampoDB="CodFunzione" runat="server" AutoPostBack="true"/>
                       </td>
                    </tr>                
                    <tr>
                        <td>
                            Funzione padre
                       </td>
                        <td>
                            <Gec:GeDropDownList ID="ddl_Padre" CampoDB="IDfunzionePadre" runat="server" AutoPostBack="true"/>
                       </td>
                    </tr>        
                </table>
            </Gec:GeSezione>
            <Gec:GeSezione ID="sez_Funzioni" runat="server" Descrizione="Funzioni">
            <Gec:GeLinkButton ID="lb_Aggiungi" runat="server" Text="Aggiungi una nuova funzione" ImageUrl="~/images/simboli/add1_16x16.png" />
                <Gec:GeGridView ID="gv_Funzioni" AutoGenerateColumns="false" runat="server" AllowPaging="true" PageSize="20">
                    <Columns>
                        <asp:TemplateField ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <Gec:GeHidden ID="HF_ID" runat="server" Value='<%#Bind("ID")%>' />
                                <Gec:GeLinkButton ID="cmd_Salva" runat="server" CommandName="Update" ImageUrl="~/images/simboli/Save16x16.png" />
                                <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CodFunzione">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_CodFunzione" Columns="15" text='<%#Bind("Codice")%>' runat="server"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Padre">
                            <ItemTemplate>
                                <Gec:GeDropDownList ID="ddl_FunzionePadre" CampoDB="IDFunzionePadre" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Funzione">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_Funzione" Columns="30" text='<%#Bind("Nome")%>' runat="server"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Descrizione estesa">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_DescrizioneEstesa" Columns="35" text='<%#Bind("Descrizione")%>' runat="server"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ordine">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_Ordine" Columns="4" text='<%#Bind("Ordine")%>' runat="server" TipoCampo="Numerico" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Link URL">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_LinkURL" Columns="40" text='<%#Bind("LinkUrl")%>' runat="server"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vis.">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Visibile" runat="server" Checked='<%# Bind("Visibile") %>' AutoPostBack="false" />                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IDStato">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_IDStatoFunzione" Columns="6" text='<%#Bind("IDStato")%>' runat="server" TipoCampo="Numerico" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
            </Gec:GeSezione>
        </Gec:GePannello>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GestioneRuoliFunzioni.aspx.vb" Inherits="SAWeb.GestioneRuoliFunzioni" 
    title="Pagina senza titolo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <asp:UpdatePanel ID="up_RuoliFunzioni" runat="server">
        <ContentTemplate>
            <Gec:GePannello ID="pnl_RuoliFunzioni" runat="server">
                <Gec:GeSezione ID="szn_RuoliFunzioni" runat="server" Descrizione="Selezione ruoli e funzioni padri" UpdatePanelID="up_RuoliFunzioni">
                    <table>
                       <tr>
                          <td>Ruolo</td>
                          <td><Gec:GeDropDownList ID="ddl_Ruoli" runat="server" AutoPostBack="true" /></td>
                          <td style="padding-left:20px">Funzione padre</td>
                          <td><Gec:GeDropDownList ID="ddl_Funzioni" runat="server" AutoPostBack="true" /></td>
                       </tr>
                    </table>
                </Gec:GeSezione>
                <Gec:GeSezione ID="sez_FunzioniFunzioni" runat="server" Descrizione="Funzioni figlie"> 
                    <Gec:GeGridView ID="gv_Funzioni" runat="server" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField HeaderText="Descrizione">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Depth" runat="server" text='<%#Bind("Profondita")%>' />
                                    <Gec:GeLabel ID="lbl_Descrizione" runat="server" text='<%#Bind("Descrizione")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Visualizza">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="cb_Visualizza" runat="server" Checked='<%# Bind("Sicurezza.Visualizza") %>' AutoPostBack="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Modifica">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="cb_Modifica" runat="server" Checked='<%# Bind("Sicurezza.Modifica") %>' AutoPostBack="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Inserisci">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="cb_Inserisci" runat="server" Checked='<%# Bind("Sicurezza.Inserisci") %>' AutoPostBack="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Elimina">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="cb_Elimina" runat="server" Checked='<%# Bind("Sicurezza.Elimina") %>' AutoPostBack="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </Gec:GeGridView>
                    <Gec:GeLinkButton ID="btnSalva" ImageUrl="~/images/simboli/Save16x16.png" runat="server" Text="Salva" />
                </Gec:GeSezione>
            </Gec:GePannello>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

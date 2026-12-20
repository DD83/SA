<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="DefinizioneRicerca.aspx.vb" Inherits="SAWeb.DefinizioneRicerca" title="Pagina senza titolo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello ID="pnl_DefinizioneRicerca" runat="server" Titolo="Definizione Ricerca">

        <asp:UpdatePanel ID="pnl_Ricerche" runat="server">
            <ContentTemplate>
                <Gec:GeSezione ID="sez_Ricerche" runat="server" Descrizione="Ricerche" UpdatePanelID="pnl_Ricerche">
                    <table>
                        <tr>
                            <td>Codice Ricerca</td>
                            <td>
                                <Gec:GeTextBox ID="txt_Codice" runat="server" Columns="10" TipoCampo="Testuale" />
                           </td>
                        </tr>
                        <tr>
                            <td>Descrizione</td>
                            <td>
                                <Gec:GeTextBox ID="txt_Descrizione" runat="server" Columns="20" TipoCampo="Testuale" />
                           </td>
                        </tr>
                        <tr>
                            <td>Data Cancellazione</td>
                            <td>
                                <Gec:gelabel ID="lbl_DataCanc" runat="server" TipoCampo="DataBreve" />   
                           </td>
                        </tr>
                        <tr>
                            <td>Oggetto</td>
                            <td>
                                <Gec:GeTextBox ID="txt_Oggetto" runat="server" Columns="75" TipoCampo="Testuale" />
                           </td>
                        </tr>
                        <tr>
                            <td>Controller</td>
                            <td>
                                <Gec:GeTextBox ID="txt_Controller" runat="server" Columns="90" TipoCampo="Testuale" />
                           </td>
                        </tr>
                        <tr>
                            <td>Metodo</td>
                            <td>
                                <Gec:GeTextBox ID="txt_Metodo" runat="server" Columns="30" TipoCampo="Testuale" />
                           </td>
                        </tr>
                    </table>
                </Gec:GeSezione>
                <Gec:GeSezione ID="sez_RicercheCampi" runat="server" Descrizione="Ricerche Campi">
                    <Gec:GeGridView ID="gv_RicercheCampi" runat="server" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeHidden ID="HF_ID" runat="server" Value='<%#Bind("ID")%>' />
                                    <Gec:GeLinkButton ID="cmd_Edit" runat="server" CommandName="Edit" CausesValidation="false" ImageUrl="~/images/simboli/edit-16x16.png" />
                                    <Gec:GeLinkButton ID="cmd_Delete" runat="server" CommandName="Delete" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" OnClientClick="<%$ Resources:Common,ltl_ConfirmEliminazione%>" />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeHidden ID="HF_ID" runat="server" Value='<%#Bind("ID")%>' />
                                    <Gec:GeLinkButton ID="cmd_Salva" runat="server" CommandName="Update" ImageUrl="~/images/simboli/Save16x16.png" />
                                    <Gec:GeLinkButton ID="cmd_Anulla" runat="server" CommandName="Cancel" CausesValidation="false" ImageUrl="~/images/simboli/Undo_16x16.png" />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Campo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Campo"  runat="server" text='<%#Bind("Nome")%>'/>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeTextBox ID="txt_Campo" Text='<%#Bind("Nome")%>' Columns="25" runat="server" Obbligatorio="true" />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Visualizza<br />Ricerca">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_DaVisualizzare" CampoDB="Canoni" runat="server" Checked='<%#Eval("DaVisualizzare") %>' SolaLettura="true"/>
                                    <br />
                                    <Gec:GeCheckBox ID="chk_DaRicercare" CampoDB="Canoni" runat="server" Checked='<%#Eval("DaRicercare") %>' SolaLettura="true" />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeCheckBox ID="chk_DaVisualizzare" CampoDB="Canoni" runat="server" Checked='<%#Eval("DaVisualizzare") %>'/>
                                    <br />
                                    <Gec:GeCheckBox ID="chk_DaRicercare" CampoDB="Canoni" runat="server" Checked='<%#Eval("DaRicercare") %>'/>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Tipo Controllo<br />TipoCampo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_TipoControllo" runat="server" text='<%#Eval("TipoControllo","").replace("SAControl.Controlli.","")%>' />
                                    <br />
                                    <Gec:GeLabel ID="lbl_TipoCampo" runat="server" text='<%#Bind("TipoCampo")%>' />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeTextBox ID="txt_TipoControllo" runat="server" Text='<%#Eval("TipoControllo")%>' Columns="45" />
                                    <br />
                                    <Gec:GeDropDownList ID="ddl_TipoCampo" CampoDB="TipoCampo" runat="server"/>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Default Value">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DefaultValue" runat="server" text='<%#Bind("DefaultValue")%>'/>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeTextBox ID="txt_DefaultValue" runat="server" Text='<%#Eval("DefaultValue")%>' Columns="7" />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Label">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Label" runat="server" text='<%#Bind("Label")%>'/>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeTextBox ID="txt_Label" runat="server" Text='<%#Eval("Label")%>' Columns="10" />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Filler">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Filler" runat="server" text='<%#Bind("Filler")%>'/>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeTextBox ID="txt_Filler" runat="server" Text='<%#Eval("Filler")%>' Columns="20" />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Ordine<br />Colonne">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Ordine" runat="server" text='<%#Bind("Ordine")%>'/>
                                    <br />
                                    <Gec:GeLabel ID="lbl_Colonne" runat="server" text='<%#Bind("Colonne")%>'/>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <Gec:GeTextBox ID="txt_Ordine" runat="server" Text='<%#Eval("Ordine")%>' Columns="2" />
                                    <br />
                                    <Gec:GeTextBox ID="txt_Colonne" runat="server" Text='<%#Eval("Colonne")%>' Columns="2" />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            
                        </Columns>
                    </Gec:GeGridView>
                     <Gec:GeLinkButton ID="lb_Aggiungi" runat="server" Text="Aggiungi un nuovo campo" ImageUrl="~/images/simboli/add1_16x16.png" />
                     
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>    
    </Gec:GePannello> 
</asp:Content>

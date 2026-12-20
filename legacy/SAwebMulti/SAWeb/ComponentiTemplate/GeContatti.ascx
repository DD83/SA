<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeContatti.ascx.vb" Inherits="SAWeb.Componenti.GeContatti" %>
<asp:UpdatePanel runat="server" ID="pnl_contatti">
<ContentTemplate>
    <fieldset>
    <legend><b><asp:Literal ID="ltl_Contatti" runat="server" Text="<%$ Resources:Common, ltl_Contatti%>" /></b></legend>
        <table>
            <tr>
                <td style="vertical-align:top">
                   <asp:Repeater ID="rp_Contatti" runat="server">
                    <HeaderTemplate>
                        <table>
                            <tr>
                                <td><b><asp:Literal ID="ltl_Tipo" runat="server" Text="<%$ Resources:Common, ltl_Tipo%>" /></b></td>
                                <td><b><asp:Literal ID="ltl_Predefinito" runat="server" Text="<%$ Resources:Common, ltl_Predefinito%>" /></b></td>
                                <td><b><asp:Literal ID="ltl_Contatto" runat="server" Text="<%$ Resources:Common, ltl_Contatto%>" /></b></th>
                                <td><b><asp:Literal ID="ltl_Referente" runat="server" Text="<%$ Resources:Common, ltl_Referente%>" /></b></th>
                                <td></td>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <tr>
                                <td colspan="4"><hr /></td>
                                <td></td>
                            </tr>
                            <td><Gec:GeDropDownList ID="ddl_TipoContatto" AutoPostBack="true" CampoDB="TipoContatto.ID" runat="server" OnSelectedIndexChanged="ModificaContatto" Obbligatorio="true" /></td>
                            <td style="text-align:center;"><Gec:GeCheckBox ID="chk_Predefinito" AutoPostBack="true" CampoDB="Predefinito" runat="server" OnCheckedChanged="ModificaContatto" Checked='<%# Eval("Predefinito") %>' /></td>
                            <td><Gec:GeTextBox ID="txt_Contatto" runat="server"  AutoPostBack="true" CampoDB="Valore" OnTextChanged="ModificaContatto" Text='<%# Eval("Valore") %>' /></td>
                            <td><Gec:GeTextBox ID="txt_Referente" runat="server"  AutoPostBack="true" CampoDB="Referente" OnTextChanged="ModificaContatto" Text='<%# Eval("Referente") %>' /></td>
                            <td style="vertical-align:top;white-space:nowrap;">
                                <Gec:GeLinkButton ID="cmd_RimuoviContatto" runat="server" Text="<%$ Resources:Common, ltl_Rimuovi%>" CommandName="Elimina" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="Rimuovi questo contatto" />
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                   </asp:Repeater>
                   <asp:Literal runat="server" ID="ltr_messaggio" Visible="false" Text="<%$ Resources:Common, ltl_NaNContatti%>" />
                   <br />
                    <Gec:GeLinkButton ID="cmd_AggiungiContatto" runat="server" Text="<%$ Resources:Common, ltl_NewContatto%>" CausesValidation="false" ImageUrl="~/images/simboli/add1_16x16.png" ToolTip="Aggiungi un nuovo contatto" />

               </td>
                <td style="vertical-align:top">
                     <div style="width:24px;height:24px;display:block;margin-right:5px">
                                <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="pnl_contatti">
                            <ProgressTemplate>
                                <asp:image ID="Image1" runat="server" ImageUrl="~/images/ajax-loader.gif" />
                            </ProgressTemplate>
                        </asp:UpdateProgress>   
                     </div>        
               </td>
            </tr>
        </table>
    </fieldset>      
        <hr />
</ContentTemplate>
</asp:UpdatePanel>
  


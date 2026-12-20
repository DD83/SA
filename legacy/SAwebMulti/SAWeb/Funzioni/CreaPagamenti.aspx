<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="CreaPagamenti.aspx.vb" Inherits="SAWeb.CreaPagamenti" %>
<%@ Register Src="~/ComponentiTemplate/GeAutoCompleter.ascx" TagName="GeAutoCompleter" TagPrefix="Gec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="GePannello1" Titolo="Richiesta pagamenti" StileCentrale="true">
    <asp:UpdatePanel runat="server" ID="UP_Ric">
        <ContentTemplate>
            <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="UP_Ric">
                <table>
                    <tr>
                        <td>Dalla data</td>
                        <td><Gec:GeTextBox runat="server" id="txt_dallaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                        <td>Alla data</td>
                        <td><Gec:GeTextBox runat="server" id="txt_allaData" TipoCampo="DataBreve" Obbligatorio="true" /></td>
                        <td></td>
                    </tr>
                    <tr runat="server" id="Tr_Comune">
                        <td>Comune</td>
                        <td colspan="3">
                           <Gec:GeAutoCompleter ID="AUT_Comune" 
                            ServiceMethod="GetComuni" 
                            OnValoreSettato="SetItemCompleter"
                            CampoDB="IDComune" 
                            ContextKey="-1"
                            runat="server"/>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="4"></td>
                        <td>
                            <Gec:GeLinkButton runat="server" ImageUrl="~/images/simboli/search.png" ID="Cmd_cerca" Text="Cerca"/>
                        </td>
                    </tr>
                </table>
            </Gec:GeSezione>
     </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel runat="server" ID="UP_Importi">
        <ContentTemplate>
            <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Importi maturati" UpdatePanelID="UP_Importi">
                <Gec:GeGridView ID="dg_Beneficiari" runat="server" AutoGenerateColumns="False" ShowHeader="True"  ShowFooter="true">
                    <Columns>
                        <asp:TemplateField>
                               <itemTemplate>
                                <Gec:GeCheckBox ID="chk_Selezione" runat="server" Checked="true"/>
                                    <Gec:GeLabel ID="lbl_IdFornitore"  runat="server" Text='<%#Eval("IdFornitore")%>' Visible="false" />
                                </itemTemplate>
                                <HeaderTemplate>
                                    <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" type="checkbox" checked="checked" />
                                </HeaderTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField headertext="Nominativo">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_Nominativo" runat="server" Text='<%#Eval("Nominativo")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField headertext="Importo maturato" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_Maturato" runat="server" Text='<%#Eval("ImportoPagamento")%>' TipoCampo="Valuta" />
                            </ItemTemplate>
                            <footerTemplate>
                                <Gec:GeLabel ID="lbl_totaleMaturato" runat="server" TipoCampo="Valuta" />
                            </footerTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
          <Gec:GeLinkButton runat="server" ID="cmd_CreaPagamenti" Text="Crea pagamenti" visible="false" ImageUrl="~/images/simboli/money.png" />
    </Gec:GeSezione>
    
         </ContentTemplate>
         </asp:UpdatePanel>
  </Gec:GePannello>
<script language="javascript">

    function SelectAllCheckboxes(spanChk) {
        var oItem = spanChk.children;
        var theBox = (spanChk.type == "checkbox") ?
        spanChk : spanChk.children.item[0];
        xState = theBox.checked;
        elm = theBox.form.elements;

        for (i = 0; i < elm.length; i++)
            if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
            //elm[i].click();
            if (elm[i].checked != xState)
                elm[i].click();
            //elm[i].checked=xState;
        }
    }
</script>
</asp:Content>

<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="AnticipoFatture.ascx.vb" Inherits="SAWeb.AnticipoFatture" %>
<%@ Register src="~/ComponentiTemplate/GePopUp.ascx" tagname="GePopUp" tagprefix="Gec" %>
<asp:updatepanel id="pnl_banca" runat="server">
    <ContentTemplate>
        <Gec:GeSezione runat="server" ID="sz_Riepilogo" Descrizione="Riepilogo fatture" CodiceSezione="Riepilogo" UpdatePanelID="pnl_banca"> 
             Banca
             <Gec:GeDropDownList runat="server" ID="ddl_Banca" AutoPostBack="true" CampoDB="IDContoCorrente" Obbligatorio="true" />
        </Gec:GeSezione>

        <Gec:GeSezione runat="server" ID="sz_DettaglioFatture" Descrizione="Dettaglio Fatture" CodiceSezione="Fatture">
            <table cellpadding="2" cellspacing="2">
                <tr>
                    <td><b>Numero fatture</b></td>
                    <td style="text-align:right"><Gec:GeLabel ID="lbl_NumeroFatture" runat="server" TipoCampo="Intero" /></td>
                </tr>
                <tr>
                    <td><b>Totale fatture</b></td>
                    <td style="text-align:right"><Gec:GeLabel ID="lbl_TotaleFatture" runat="server" TipoCampo="Valuta" /></td>
                </tr>
            </table>

            <Gec:GeGridView ID="dg_Fatture" runat="server" AutoGenerateColumns="False" ShowHeader="True"  ShowFooter="true" AllowPaging="true" PageSize="100" >
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" type="checkbox" checked="checked" />
                        </HeaderTemplate>
                        <itemTemplate>
                            <Gec:GeCheckBox  ID="chk_Selezione" runat="server" Checked="true" OnCheckedChanged="AggiornaEsclusione" />
                            <Gec:GeLabel ID="lbl_IDDatiDocProforma" runat="server" Text='<%#Eval("Proforma.ID")%>' Visible="false" />
                        </itemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Prog.">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Progressivo" runat="server" Text='<%#Eval("Progressivo")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Proforma" ItemStyle-Wrap="false">
                        <ItemTemplate>
                            <Gec:GeHyperLink ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDdatidoc=" & Eval("Proforma.ID")%>' Text='<%#Eval("Proforma.numero")%>' Target="_blank" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Data fattura">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_DataProforma" runat="server" Text='<%#Eval("Proforma.datadocumento","{0:d}")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Data Scadenza">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_DataScadenza" runat="server" Text='<%#Eval("dataScadenza","{0:d}")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Assicurazione">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Nominativo" runat="server" Text='<%#Eval("assicurazione.persona.denominazione")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField headertext="PartitaIva">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_PartitaIva" runat="server" Text='<%#Eval("assicurazione.persona.PartitaIva")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField headertext="Importo" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterStyle-font-bold="true">
                        <ItemTemplate>
                            <Gec:GeLabel ID="lbl_Maturato" runat="server" Text='<%#Eval("Totale")%>' TipoCampo="Valuta" />
                        </ItemTemplate>
                        <footerTemplate>
                            <Gec:GeLabel ID="lbl_totaleFatture" runat="server" text="0" TipoCampo="Valuta" />
                        </footerTemplate>
                    </asp:TemplateField>
                </Columns>
            </Gec:GeGridView>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:updatepanel>


<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
    <asp:UpdatePanel ID="up_Comandi" runat="server">
        <ContentTemplate>
            <ul id="ul_Bottoni" class="Bottoni">
                <li><Gec:GeLinkButton ID="cmd_Prosegui" runat="server" Text="Prosegui" ImageUrl="~/images/master/bottoni/check.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_Elimina" runat="server" Text="Elimina flusso" ImageUrl="~/images/master/bottoni/elimina.png" SingoloClickContainer="ul_Bottoni" OnClientClick="confirm('Sicuro')" /></li>
                <li><Gec:GeLinkButton ID="cmd_stampa" runat="server" Text="Stampa" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_export" runat="server" Text="Export su excel" ImageUrl="~/images/simboli/excel.png" SingoloClickContainer="ul_Bottoni" /></li>
            </ul>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmd_stampa" />
        </Triggers>
    </asp:UpdatePanel>
</Gec:GeSezione>

<script type="text/javascript" language="javascript">

    function SelectAllCheckboxes(spanChk) {

        // Added as ASPX uses SPAN for checkbox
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
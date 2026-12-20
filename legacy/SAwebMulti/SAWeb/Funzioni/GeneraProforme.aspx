<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GeneraProforme.aspx.vb" Inherits="SAWeb.GeneraProforme" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="<%$ Resources:Common,ltl_StampaProforme%>" StileCentrale="true">

    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
           
                <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="<%$ Resources:Common,ltl_CriteriDiRicerca%>" UpdatePanelID="UPdatep">
                    <table>
                        <tr>
                            <td><asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Banca%>" /></td>
                            <td><Gec:GeDropDownList runat="server" ID="ddl_Banca" AutoPostBack="false" Obbligatorio="true" /></td>
                            <td><asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_Data%>" /></td>
                            <td><Gec:GeTextBox runat="server" ID="txt_data" Obbligatorio="true" TipoCampo="DataBreve" /></td>
                            <td><asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_ImportoLimite%>" /></td>
                            <td><Gec:GeTextBox runat="server" ID="txt_Importo" Obbligatorio="true" TipoCampo="Valuta" /></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td colspan="6"></td>
                            <td><Gec:GeLinkButton id="cmd_Cerca" runat="server" Text="<%$ Resources:Common,ltl_Cerca%>" ImageUrl="~/images/simboli/view_16x16.png" /></td>
                        </tr>
                    </table>
                
                </Gec:GeSezione>
                <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="<%$ Resources:Common,ltl_Risultati%>">
                    <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IDPraticaDaFatturare" Caption="Pratiche da fatturare">
                        <Columns>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_Escludi%>">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Selezione" runat="server" Checked='<%#Eval("Esclusione")%>' />
                                    <Gec:GeLabel ID="lbl_IDPraticaDaFatturare" runat="server" Text='<%#Eval("IDPraticaDaFatturare")%>' Visible="false" />
                                </itemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_ExSIC%>" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:literal id="ltr_controllo" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField headertext="<%$ Resources:Common,ltl_NumeroPratica%>">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Anno" HeaderText="<%$ Resources:Common,ltl_Anno%>" />
                            <asp:BoundField DataField="DataSinistro" HeaderText="<%$ Resources:Common,ltl_DataSinistro%>" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="SiglaProvincia" HeaderText="<%$ Resources:Common,ltl_Provincia%>" />
                            <asp:BoundField DataField="Comune" HeaderText="<%$ Resources:Common,ltl_Comune%>" />
                            <asp:BoundField DataField="IndirizzoIncidente" HeaderText="<%$ Resources:Common,ltl_IndirizzoIncidente%>" />
                            <asp:BoundField DataField="DataAcquisizioneVerbale" HeaderText="<%$ Resources:Common,ltl_DataModulo%>" DataFormatString="{0:d}" />
                            <asp:BoundField ItemStyle-HorizontalAlign="Right" DataField="Importo" HeaderText="<%$ Resources:Common,ltl_ImportoMaturato%>" DataFormatString="{0:c}" />
                        </Columns>
                    </Gec:GeGridView>
                    <br />
                    <table>
                        <tr>
                            <td style="white-space:nowrap">&nbsp;&nbsp;&nbsp;<Gec:GeLinkButton id="cmd_Genera" runat="server" Text="<%$ Resources:Common,ltl_GeneraProforme%>" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" Visible="false" /></td>
                            <td style="white-space:nowrap">&nbsp;&nbsp;&nbsp;<Gec:GeHyperLink ID="link_export" runat="server" Text="<%$ Resources:Common,ltl_EsportaExcel%>" ImageUrl="~/images/simboli/excel.png" Visible="false" /></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
      
</Gec:GePannello>         
</asp:Content>

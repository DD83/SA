<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="GeneraProformeCONSAP.aspx.vb" Inherits="SAWeb.GeneraProformeCONSAP" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

 <Gec:GePannello runat="server" ID="GePannello1" Titolo="Genera Proforme CONSAP" StileCentrale="true">

    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
           
                <Gec:GeSezione runat="server" ID="sez_criteri" Descrizione="Criteri di ricerca" UpdatePanelID="UPdatep">
                    <table>
                        <tr>
                            <td>Banca</td>
                            <td><Gec:GeDropDownList runat="server" ID="ddl_Banca" AutoPostBack="false" Obbligatorio="true" /></td>
                            <td>Data</td>
                            <td><Gec:GeTextBox runat="server" ID="txt_data" Obbligatorio="true" TipoCampo="DataBreve" /></td>
                            <td>Importo limite</td>
                            <td><Gec:GeTextBox runat="server" ID="txt_Importo" Obbligatorio="true" TipoCampo="Valuta" /></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td colspan="6"></td>
                            <td><Gec:GeLinkButton id="cmd_Cerca" runat="server" Text="Cerca" ImageUrl="~/images/simboli/view_16x16.png" /></td>
                        </tr>
                    </table>
                
                </Gec:GeSezione>
                <b><asp:Literal runat="server" ID="ltr_messaggio" /></b>
              <Gec:GeSezione runat="server" ID="GeSezione1" Descrizione="Risultati">
            <Gec:GeGridView ID="dg_Pratiche" runat="server" AutoGenerateColumns="False" ShowHeader="True" DataKeyNames="IDPraticaDaFatturare" Caption="Pratiche da fatturare">
                        <Columns>
                            <asp:TemplateField headertext="Escludi">
                                <ItemTemplate>
                                    <Gec:GeCheckBox ID="chk_Selezione" runat="server" Checked='<%#Eval("Esclusione")%>' />
                                    <Gec:GeLabel ID="lbl_IDPraticaDaFatturare" runat="server" Text='<%#Eval("IDPraticaDaFatturare")%>' Visible="false" />
                                </itemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField headertext="Ex SIC" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:literal id="ltr_controllo" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField headertext="Numero pratica">
                                <ItemTemplate>
                                    <Gec:GeHyperLink ID="GeHyperLink1" runat="server" NavigateUrl='<%# "~/default.aspx?codfun=Turing&IdDatiDoc=" & Container.DataItem("IdDatiDocumento") %>' ImageUrl="~/images/simboli/link.png" ToolTip="Vai alla pratica" Text='<%#Container.DataItem("Numero")%>' Font-Bold="true" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Anno" HeaderText="Anno" />
                            <asp:BoundField DataField="DataSinistro" HeaderText="Data Sinistro" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="DataAcquisizioneVerbaleIntegrale" HeaderText="Rich. fatti" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="DataRichiestaIsvap" HeaderText="Rich. ISVAP" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="DataAcquisizioneIsvap" HeaderText="Acqu.ne ISVAP" DataFormatString="{0:d}" />
                            <asp:BoundField DataField="SiglaProvincia" HeaderText="Provincia" />
                            <asp:BoundField DataField="Comune" HeaderText="Comune" />
                            <asp:BoundField DataField="IndirizzoIncidente" HeaderText="Indirizzo incidente" />
                            <asp:BoundField ItemStyle-HorizontalAlign="Right" DataField="Importo" HeaderText="Importo maturato" DataFormatString="{0:c}" />
                        </Columns>
                    </Gec:GeGridView>
                    <br />
                    <table>
                        <tr>
                            <td style="white-space:nowrap">&nbsp;&nbsp;&nbsp;<Gec:GeLinkButton id="cmd_Genera" runat="server" Text="Genera proforme" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" Visible="false" /></td>
                            <td style="white-space:nowrap">&nbsp;&nbsp;&nbsp;<Gec:GeHyperLink ID="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" Visible="false" /></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
      
</Gec:GePannello>         
</asp:Content>

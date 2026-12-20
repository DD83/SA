<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RegistrazioneSIC.aspx.vb" Inherits="SAWeb.RegistrazioneSIC" %>

<asp:Content ContentPlaceHolderID="CPH_Centrale" runat="server">
    
    <table class="Modello">
        <tr>
            <td><b>Ricerca per data del SIC:</b> dal</td>
            <td><Gec:GeTextBox ID="txt_DataSICDal" runat="server" TipoCampo="DataBreve"/></td>
            <td>al</td>
            <td>
                <Gec:GeTextBox ID="txt_DataSICAL" runat="server" TipoCampo="DataBreve"/>
                <Gec:GeLinkButton id="cmd_cerca" runat="server" Text="Cerca" ImageUrl="~/images/simboli/search.png"/>
            </td>
            <td style="text-align:left;width:50%">
                <asp:UpdatePanel ID="UPdatep" runat="server">
                    <ContentTemplate>
                        <Gec:GeLinkButton ID="cmd_export" runat="server" Text="Export su excel" ImageUrl="~/images/simboli/excel.png"/>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <Gec:GeGridView AutoGenerateColumns="false" ID="gv_SIC" runat="server" AllowPaging="true" PageSize="10">
                    <Columns>
                        <asp:TemplateField HeaderText="N°Pratica">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_NumeroPratica" runat="server" CampoDB="NumeroPratica" Text='<%#DataBinder.Eval(Container.DataItem, "Numero")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="N°Trasparenza">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_NumeroDataSX" runat="server" CampoDB="NumeroTrasparenza" Text='<%#DataBinder.Eval(Container.DataItem, "NumeroTRA")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Targa">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_Targa" runat="server" CampoDB="Targa" Text='<%#DataBinder.Eval(Container.DataItem, "Targa")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Data">
                            <ItemTemplate>
                                <Gec:GeLabel ID="lbl_Data" runat="server" CampoDB="DataSX" Text='<%#DataBinder.Eval(Container.DataItem, "DataCreazione")%>'  />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="SIC">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_SIC" runat="server" Checked='<%#DataBinder.Eval(Container.DataItem, "SIC") %>'/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Assicurazioni">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_CONSAP" runat="server" Text="CONSAP" AutoPostBack="true" OnCheckedChanged="chk_CONSAP_CheckedChanged" Checked='<%#Eval("CONSAP")%>'/><br /><br />
                                <Gec:GeDropDownList ID="ddl_Ass" runat="server"
                                    DataTextField="Descrizione" 
                                    DataValueField="ID"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Note">
                            <ItemTemplate>
                                Note Sversamento:<br />
                                <Gec:GeTextBox ID="txt_noteSversamento" runat="server" TextMode="MultiLine"/> <br />
                                Note Trasparenza:<br />
                                <Gec:GeTextBox ID="txt_noteTrasparenza" runat="server" TextMode="MultiLine"/> <br />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Salva" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <Gec:GeLinkButton ID="cmd_Salva" runat="server" CommandName="Salva" ImageUrl="~/images/simboli/Save16x16.png" />
                                <Gec:GeHidden ID="hf_IDAssicurazione" Value='<%#DataBinder.Eval(Container.DataItem, "IDAssicurazione")%>' runat="server" />
                                <Gec:GeHidden ID="hf_iddatidocsversamento" Value='<%#DataBinder.Eval(Container.DataItem, "IDDatiDocumento")%>' runat="server" />
                                <Gec:GeHidden ID="hf_iddatidoctrasparenza" Value='<%#DataBinder.Eval(Container.DataItem, "IDDatiDocumentoCollegato")%>' runat="server" />
                                <Gec:GeHidden ID="hf_idveicolosversamento" Value='<%#DataBinder.Eval(Container.DataItem, "IDVeicolo")%>' runat="server" />
                                <Gec:GeHidden ID="hf_idveicolotrasparenza" Value='<%#DataBinder.Eval(Container.DataItem, "idveicoloTRA")%>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
            </td>
        </tr>
    </table>
</asp:Content>
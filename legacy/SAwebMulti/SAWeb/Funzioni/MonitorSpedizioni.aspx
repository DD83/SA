<%@ Page Title="Monitor Spedizioni" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MonitorSpedizioni.aspx.vb" Inherits="SAWeb.MonitorSpedizioni" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello ID="pnl_Spedizioni" Titolo="Monitor Spedizioni" runat="server">

        <Gec:GeSezione ID="sez_Filtri" runat="server" Descrizione="Filtri">
            <table>
                <tr>
                    <td style="width:50%">
                        <b>Spedizione</b><br />
                        <table>
                            <tr>
                                <td>Tipo invio</td>
                                <td>
                                    <Gec:GeDropDownList ID="ddl_TipoInvio" runat="server">
                                        <asp:ListItem />
                                        <asp:ListItem Text="Email" Value="0" />
                                        <asp:ListItem Text="Posta Prioritaria" Value="9" />
                                        <asp:ListItem Text="Posta Raccomandata" Value="10" />
                                        <asp:ListItem Text="PEC" Value="12" />
                                    </Gec:GeDropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>Spedito</td>
                                <td><Gec:GeSiNoForse ID="chk_Spedito" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Oggetto</td>
                                <td><Gec:GeTextBox ID="txt_Oggetto" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Destinatario</td>
                                <td><Gec:GeTextBox ID="txt_destinatario" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Data Spedizione dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_dataCreazioneDal" runat="server" TipoCampo="DataBreve" />
                                    al&nbsp;
                                    <Gec:GeTextBox ID="txt_dataCreazioneAl" runat="server" TipoCampo="DataBreve" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:50%">
                        <b>CityPost</b><br />
                        <table>
                            <tr>
                                <td>Data Invio dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataInvioCityDa" runat="server" TipoCampo="DataBreve" />
                                    al&nbsp;
                                    <Gec:GeTextBox ID="txt_DataInvioCityA" runat="server" TipoCampo="DataBreve" />
                                </td>
                            </tr>
                            <tr>
                                <td>Data Elaborazione dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataElabCityDa" runat="server" TipoCampo="DataBreve" />
                                    al&nbsp;
                                    <Gec:GeTextBox ID="txt_DataElabCityA" runat="server" TipoCampo="DataBreve" />
                                </td>
                            </tr>
                            <tr>
                                <td>Data Postalizzazione dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataPostCityDa" runat="server" TipoCampo="DataBreve" />
                                    al&nbsp;
                                    <Gec:GeTextBox ID="txt_DataPostCityA" runat="server" TipoCampo="DataBreve" />
                                </td>
                            </tr>
                            <tr>
                                <td>Data consegna dal</td>
                                <td style="white-space:nowrap">
                                    <Gec:GeTextBox ID="txt_DataConsCityDa" runat="server" TipoCampo="DataBreve" />
                                    al&nbsp;
                                    <Gec:GeTextBox ID="txt_DataConsCityA" runat="server" TipoCampo="DataBreve" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

            </table>
        </Gec:GeSezione>


        <asp:UpdatePanel ID="up_Spedizioni" runat="server">
            <ContentTemplate>
                <div style="text-align:right;margin-right:50px">
                    <Gec:GeLinkButton id="cmd_mostra" runat="server" Text="Mostra" ImageUrl="~/images/simboli/search.png" />
                    <Gec:GeHyperLink id="link_export" runat="server" Text="Esporta in Excel" ImageUrl="~/images/simboli/excel.png" Visible="false" />
                </div>

                <Gec:GeSezione ID="sez_GridView" runat="server" UpdatePanelID="up_Spedizioni" Descrizione="Spedizioni">
                    <Gec:GeLabel ID="lbl_Msg" runat="server" ImageUrl="~/images/simboli/attenzione1_16x16.png" Text="Saranno mostrate al massimo 100 righe" />
                    <br />
                    <br />
                    <Gec:GeGridView ID="gv_Spedizioni" AutoGenerateColumns="false" runat="server" AllowPaging="true" Caption="Risultati">
                        <Columns>
                            
<%--                            <asp:TemplateField HeaderText="Data Invio A CityPost">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataInvioACityPost" runat="server" text='<%#Bind("sp.DataInvioACityPost")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Data Elaborazione CityPost">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataElaborazioneCityPost" runat="server" text='<%#Bind("sp.DataElaborazioneCityPost")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Data Postalizzazione CityPost">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_DataPostalizzazioneCityPost" runat="server" text='<%#Bind("sp.DataPostalizzazioneCityPost")%>' TipoCampo="DataBreve" />
                                </ItemTemplate>
                            </asp:TemplateField>
                                                 
                            <asp:TemplateField HeaderText="Vettore">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Vettore"  runat="server" text='<%#Bind("sp.VettoreCityPost")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Articolo">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Articolo" runat="server" Text='<%#bind("sp.ArticoloCityPost") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Numero">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_TipoOggetto"  runat="server" text='<%#Bind("TipoOggettoInviante")%>' />
                                    <Gec:GeLabel ID="lbl_NumeroProtocollo"  runat="server" text='<%#Bind("Numero")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tracer">
                                <ItemTemplate>
                                    <Gec:GeLabel ID="lbl_Tracer"  runat="server" text='<%#Bind("sp.TracerCityPost")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
--%>                        
                            <asp:TemplateField HeaderText="Mezzo">
                                <ItemTemplate>
                                    <Gec:GeLiteral ID="ltr_mezzo" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField HeaderText="Creazione" DataField="DataCreazione" DataFormatString="{0:d}" />
                            
                            <asp:TemplateField HeaderText="Spedito" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <Gec:GeCheckBox id="chk_spedito" runat="server" SolaLettura="true" />
                                    <Gec:GeLiteral id="ltr_DataSpedizione" runat="server" TipoCampo="DataBreve" text='<%#Bind("DataSpedizione")%>' />
                                    <Gec:GeLinkButton ID="cmd_MostraErrore" runat="server" CommandName="MostraErrore" CommandArgument='<%#Bind("ID")%>' ImageUrl="~/images/simboli/errore.png" ToolTip="Mostra errore" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            

                            <asp:TemplateField HeaderText="Destinatario">
                                <ItemTemplate>
                                    <Gec:GeLiteral ID="ltr_Destinatario" runat="server" text='<%#Bind("Denominazione")%>' />
                                    <br />
                                    <Gec:GeLiteral ID="ltr_indirizzo" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Oggetto">
                                <ItemTemplate>
                                    <Gec:GeLiteral ID="ltr_Oggetto" runat="server" text='<%#Bind("Oggetto")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CityPost">
                                <ItemTemplate>
                                    <Gec:GeLiteral ID="ltr_CityPost" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <Gec:GeLinkButton ID="cmd_Visualizza" runat="server" CommandArgument='<%#Bind("ID")%>' CommandName="Visualizza" ImageUrl="~/images/simboli/view_16x16.png" ToolTip="Anteprima" />
                                    <Gec:GeHyperLink ID="cmd_Apri" runat="server" ImageUrl="~/images/simboli/page_white_link.png" ToolTip="Anteprima" Target="_blank" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                        </Columns>
                    </Gec:GeGridView>
                    
                </Gec:GeSezione>
            </ContentTemplate>
        </asp:UpdatePanel>

    </Gec:GePannello>
</asp:Content>

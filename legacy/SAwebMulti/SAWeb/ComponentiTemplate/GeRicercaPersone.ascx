<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeRicercaPersone.ascx.vb" Inherits="SAWeb.Componenti.GeRicercaPersone" %>
<asp:UpdatePanel runat="server" ID="upnl_RicercaPersone">
    <ContentTemplate>
        <Gec:GeSezione ID="SezioneRicerca" Descrizione="Ricerca" runat="server">
            <table>
                <tr>
                    <td>Denominazione</td>
                    <td><Gec:GeTextBox ID="txt_Denominazione" AutoPostBack="true" runat="server" OnTextChanged="FaiRicerca" /></td>
                    <td>Codice Fiscale/P.Iva</td>
                    <td><Gec:GeTextBox ID="txt_CFPIVA" AutoPostBack="true" runat="server" OnTextChanged="FaiRicerca" /></td>
                    <td>
                        <div style="width:24px;height:24px;display:block;margin-right:5px">
                        <asp:UpdateProgress ID="udp_RicercaPersone" runat="server" AssociatedUpdatePanelID="upnl_RicercaPersone">
                            <ProgressTemplate>
                                    <asp:image ID="img_RicercaPersone" runat="server" ImageUrl="~/images/ajax-loader.gif" />
                            </ProgressTemplate>
                        </asp:UpdateProgress>               
                        </div>        
                   </td>
                </tr>
            </table>
           
                    <Gec:GeGridView ID="GV_Ricerca" runat="server"
                        AutoGenerateColumns="false"
                        AllowPaging="true"
                        PageSize="10">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="LinkSeleziona" CausesValidation="false" ImageUrl="~/images/simboli/picker.png" CommandName="SelezionePersona" runat="server" ToolTip="Seleziona" CommandArgument='<%#Eval("ID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Denominazione" HeaderText="Denominazione" />
                            <asp:BoundField DataField="CodiceFiscale" HeaderText="Codice Fiscale" />
                            <asp:BoundField DataField="PartitaIva" HeaderText="Partita Iva" />
                        </Columns>
                    </Gec:GeGridView>
           
            <table>
                <tr>
                    <td>
                                                 
                   </td>
                </tr>
            </table>
        </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>    
    
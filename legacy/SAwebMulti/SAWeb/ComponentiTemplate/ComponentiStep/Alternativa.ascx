<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Alternativa.ascx.vb" Inherits="SAWeb.Componenti.Alternativa" %>
<asp:UpdatePanel ID="pnl_Alter" runat="server"><ContentTemplate>
 <Gec:GeSezione ID="Sez_Gen" Descrizione="Alternativa" runat="server" UpdatePanelID="pnl_Alter">
    <table>
    <tr>
            <td>Modello Documento</td>
            <td>
                <Gec:GeHidden ID="_IDModelloDocumento_Hidden" runat="server" />
                <Gec:GeTextBox ID="_IDModelloDocumento" AutoPostBack="true" Obbligatorio="true" runat="server" Columns="50" />
                <AjaxTool:AutoCompleteExtender 
                    ID="AutoCompleteExtender1" runat="server"
                    ServicePath="~/Servizi/AutoCompleter.asmx"  
                    ServiceMethod="GetModelliDocumenti"
                    TargetControlID="_IDModelloDocumento" 
                    CompletionInterval="100" 
                    MinimumPrefixLength="1"
                    EnableCaching="true" 
                    CompletionSetCount="12" 
                    ContextKey="-1"
                    OnClientItemSelected="SelezionaElementoCompleter" />
            </td>
        </tr>
        <tr>
            <td>Descrizione Estesa</td>
            <td><Gec:GeTextBox ID="txt_Descrizione" runat="server" Columns="30"/></td>
        </tr>
        
        <tr>
            <td>Esclusività</td>
            <td>
                <Gec:GeDropDownList ID="ddl_CondizioniAndOr" runat="server" Obbligatorio="true">
                    <asp:ListItem Value="1" Selected="True" Text="E' sufficiente che una condizione sia verificata" />
                    <asp:ListItem Value="0" Text="Le condizioni devono essere tutte verificate" />
                </Gec:GeDropDownList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <Gec:GeGridView ID="gv_CondizioniEsecuzione" AutoGenerateColumns="false" runat="server" Caption="Condizioni di esecuzione" CaptionWrap="false">
                    <Columns>
                    <asp:CommandField ShowDeleteButton="true" DeleteImageUrl="~/images/simboli/remove1_16x16.png" ButtonType="Image" />
                        <asp:TemplateField HeaderText="Passo">
                            <ItemTemplate>
                                <Gec:GeDropDownList ID="ddl_Passo" AutoPostBack="true" OnSelectedIndexChanged="Modificato" CampoDB="IDStepEseguitaDa" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Eseguito">
                            <ItemTemplate>
                                <Gec:GeCheckBox ID="chk_Eseguito" AutoPostBack="true" OnCheckedChanged="Modificato" CampoDB="StepEseguito" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Esecutore">
                            <ItemTemplate>
                                <Gec:GeDropDownList ID="ddl_EsecutorePasso" AutoPostBack="true" OnSelectedIndexChanged="Modificato" CampoDB="IDRuoloStepEseguitaDa" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
                <br />
                <Gec:GeLinkButton ID="cmd_AggiungiCondizioneEsecuzione" runat="server" Text="Aggiungi condizione di esecuzione" />
            
                <br />
                <br />
                
                <Gec:GeGridView ID="gv_CondizioniProprietà" runat="server" AutoGenerateColumns="false" Caption="Condizioni di proprietà" CaptionWrap="false">
                     <Columns>
                     <asp:CommandField ShowDeleteButton="true" DeleteImageUrl="~/images/simboli/remove1_16x16.png" ButtonType="Image" />
                        <asp:TemplateField HeaderText="Proprietà">
                            <ItemTemplate>
                                <Gec:GeDropDownList ID="ddl_Proprietà" AutoPostBack="true" OnSelectedIndexChanged="Modificato" CampoDB="Proprieta" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Condizione">
                            <ItemTemplate>
                                <Gec:GeDropDownList ID="ddl_Condizione" AutoPostBack="true" OnSelectedIndexChanged="Modificato" CampoDB="CondizioneCampo" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Valore">
                            <ItemTemplate>
                                <Gec:GeTextBox ID="txt_valore" runat="server"  AutoPostBack="true" OnTextChanged="Modificato" CampoDB="Valore"  Columns="10" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </Gec:GeGridView>
                <br />
                <Gec:GeLinkButton ID="cmd_AggiungiCondizioneProprietà" runat="server" Text="Aggiungi condizione di proprietà" />
            </td>
        </tr>
    </table>
    
</Gec:GeSezione>
</ContentTemplate></asp:UpdatePanel>
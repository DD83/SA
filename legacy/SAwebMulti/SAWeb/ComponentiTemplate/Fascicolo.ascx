<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Fascicolo.ascx.vb" Inherits="SAWeb.Fascicolo" %>
<%@ Register src="~/ComponentiTemplate/GeRisorsaManager.ascx" tagname="GeRisorsaManager" tagprefix="Gec" %>

<table width="100%">
<tr>
  <td style="vertical-align:top;width:100%">
           <Gec:GeSezione ID="GeSezione2" Descrizione="<%$ Resources:Common,ltl_FascicoloDocumento%>" runat="server" UpdatePanelID="UP_ListaElementi">
                <asp:UpdatePanel runat="server" ID="UP_ListaElementi">
                    <ContentTemplate>
                        <Gec:GeGridView AutoGenerateColumns="false" ID="gv_ListaElementi" runat="server" AllowPaging="true">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <Gec:GeLinkButton ID="cmd_Rimuovi" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/remove1_16x16.png" ToolTip="<%$ Resources:Common,ltl_EliminaElemento%>" OnClick="EliminaElemento" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Allegato%>" ItemStyle-VerticalAlign="Top">
                                    <ItemTemplate>
                                        <Gec:GeRisorsaManager ID="Fasc_Allegato" SolaLettura="true" runat="server" MostraLinkTestuale="true" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-VerticalAlign="Top">
                                    <ItemTemplate>
                                       <Gec:Gehyperlink ID="Link" runat="server" 
                                            ImageUrl="~/images/simboli/link.png" 
                                            Font-Bold="true"
                                            Target="_blank" /> 
                                            <Gec:GeLiteral runat="server" ID="ltr_Oggetto" />
                                    </ItemTemplate>
                                    
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Nota%>" ItemStyle-VerticalAlign="Top">
                                    <ItemTemplate>
                                        <Gec:GeHidden ID="HF_ID" runat="server" value='<%# Eval("ID")%>'    />
                                        <Gec:GeTextBox ID="txt_Nota" runat="server" Text='<%# Eval("Descrizione")%>' AutoPostBack="true" OnTextChanged="ModificaElemento"  Rows="3" Columns="40" TextMode="MultiLine" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$ Resources:Common,ltl_Data%>" ItemStyle-VerticalAlign="Top">
                                    <ItemTemplate>
                                        <Gec:GeLabel ID="txt_Data" runat="server" Text='<%# Eval("DataCreazione")%>' TipoCampo="DataEstesa" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:CheckBox  runat="server" ID="chk_Star" Checked='<%#Eval("Evidenza")%>' ToolTip="<%$ Resources:Common,ltl_Evidenza%>" OnCheckedChanged="ModificaElemento" />
                                        <AjaxTool:ToggleButtonExtender ID="ToggleStar" runat="server" 
                                            ImageWidth="15" ImageHeight="15"
                                            TargetControlID="chk_Star" 
                                            CheckedImageAlternateText="<%$ Resources:Common,ltl_InEvidenza%>"     
                                            UncheckedImageAlternateText=""
                                            UncheckedImageUrl="~/images/simboli/StellaNo.png" 
                                            CheckedImageUrl="~/images/simboli/StellaSi.png"
                                             />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </Gec:GeGridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
               <Gec:GeLinkButton runat="server" Text="Baixar Dossiê" OnClick="scaricafile" ImageUrl="~/images/virtualfilesystem/zip.png"></Gec:GeLinkButton>
            </Gec:GeSezione>
        </td>
        <td style="vertical-align:top;padding-left:20px">
            <Gec:GeSezione ID="GeSezione3" Descrizione="<%$ Resources:Common,ltl_NuovoAllegato%>" runat="server" UpdatePanelID="UP_NuovoFile">
                 <asp:UpdatePanel runat="server" ID="UP_NuovoFile">
                        <ContentTemplate>
                            <Gec:GeRisorsaManager ID="Agg_Allegato" runat="server" />
                            <asp:Literal runat="server" Text="<%$ Resources:Common,ltl_Nota%>" /><br />
                            <Gec:GeTextBox ID="Agg_NotaAll" runat="server" Columns="40" Rows="2" TextMode="MultiLine" />
                            <br />
                            <Gec:GeLinkButton ID="cmd_AggAllegato" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/document-new.png" Text="<%$ Resources:Common,ltl_AddAllegato%>" ToolTip="<%$ Resources:Common,ltl_AddAllegato%>" OnClick="AggiungiElemento" />
                         </ContentTemplate>
                    </asp:UpdatePanel>                
            </Gec:GeSezione>
                        <Gec:GeSezione ID="GeSezione4" Descrizione="<%$ Resources:Common,ltl_NuovaNota%>" runat="server" UpdatePanelID="UP_NuovaNota">
                <asp:UpdatePanel runat="server" ID="UP_NuovaNota">
                    <ContentTemplate>            
                        <asp:Literal ID="Literal1" runat="server" Text="<%$ Resources:Common,ltl_TestoNota%>" />
                        <br />
                        <Gec:GeTextBox ID="txt_Nota" runat="server" Columns="40" Rows="3" TextMode="MultiLine" />
                        <br />
                        <Gec:GeLinkButton ID="cmd_AggNota" runat="server" CausesValidation="false" ImageUrl="~/images/simboli/note-add.png" Text="<%$ Resources:Common,ltl_AddNota%>" OnClick="AggiungiElemento" ToolTip="<%$ Resources:Common,ltl_AddNota%>" /> 
                    </ContentTemplate>
                </asp:UpdatePanel>
            </Gec:GeSezione>
                        <Gec:GeSezione ID="GeSezione5" Descrizione="<%$ Resources:Common,ltl_NuovoDocumento%>" runat="server" UpdatePanelID="UP_NuovoDoc">
                <asp:UpdatePanel runat="server" ID="UP_NuovoDoc">
                    <ContentTemplate>
                        <asp:Literal ID="Literal2" runat="server" Text="<%$ Resources:Common,ltl_Riferimento%>" /> <Gec:GeTextBox ID="txt_Rif" runat="server" ImageUrl="~/images/simboli/page_find.png" /><br />
                        <asp:Literal ID="Literal3" runat="server" Text="<%$ Resources:Common,ltl_Nota%>" /><br />
                        <Gec:GeTextBox ID="txt_NotaDoc" runat="server" Columns="40" TextMode="MultiLine" Rows="2" />
                        <br />
                        <Gec:GeLinkButton ID="cmd_AggDoc" runat="server" ImageUrl="~/images/simboli/page_white_link.png" Text="<%$ Resources:Common,ltl_AddDocumento%>" OnClick="AggiungiElemento" ToolTip="<%$ Resources:Common,ltl_AddDocumento%>" /> 
                    </ContentTemplate>
                </asp:UpdatePanel>
            </Gec:GeSezione>        
          
</td>
</tr>
</table>

<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AgCliente.aspx.vb" Inherits="SAWeb.AgCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        table.Tipo1 th {text-align:right}
        table.Tipo1 td {padding:3px 3px;}
        table.Tipo1 td.Titolo {font-weight:bold;font-size:14px;text-align:center;padding-top:8px;}
        table.Tipo1 td table th {width:60px}
        span.textbox    {border:1px solid grey;background-color:#FFF;padding:1px 2px;min-height:14px}
    </style>
    <link href="../../App_Themes/jquery-ui-1.10.3.custom.min.css" rel="stylesheet" />
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery-1.9.1.min.js'></script>
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery-ui-1.10.3.custom.min.js'></script>
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery.pyotty.autocomplete.js'></script>
    <script type="text/javascript">
       
        $(document).ready(function () {
                $("#<%=txt_LuogoNascita.ClientID%>").Autocompletante({
                    urlServizio: '<%=ResolveUrl("~/Servizi/AutoCompleterJSON.asmx/GetComuni")%>'
                });
                $("#<%=txt_LuogoResidenza.ClientID%>").Autocompletante({
                    urlServizio: '<%=ResolveUrl("~/Servizi/AutoCompleterJSON.asmx/GetComuni")%>'
                });
            });
        </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Registrazione Nuovo Cliente: Inserimento Dati  (Passo 1 di 3)" StileCentrale="true">
        
        <asp:hiddenfield ID="hIdAgCliente" runat="server" />
        <asp:hiddenfield ID="hIdAgVeicolo" runat="server" />

        Identificativo Cliente:<asp:Label ID="lbIdAgCliente" Font-Bold="true" Text="" runat="server" />
        <hr />
        
         <table class="Tipo1">
             <tr>
                <th>Assicurazione (*)</th>
                 <td><asp:DropDownList Visible="true" Enabled="true" ID="ddl_AgAssicurazioni" runat="server" DataValueField="idAssicurazione" DataTextField="Nominativo" CssClass="Obbligatorio" /></td>
            </tr>
            <tr>
                <td colspan="2" class="Titolo" valign="top">Dati Anagrafici<hr /></td>
            </tr>
            <tr>
                <th>Nome (*)</th>
                <td><Gec:GeTextBox ID="txt_nome" runat="server" MaxLength="50" Columns="80" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <th>Cognome (*)</th>
                <td><Gec:GeTextBox  ID="txt_cognome" runat="server" MaxLength="50" Columns="80" Obbligatorio="true"/></td>
            </tr>
             <tr><td colspan="2"><hr /></td></tr>
            <tr>
                <th valign="top"><u>Nascita</u></th>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <th>Luogo (*)</th>
                <td>
                    <asp:TextBox ID="txt_LuogoNascita" runat="server" Columns="80" CssClass="Obbligatorio" />
                    <asp:RequiredFieldValidator ID="req_LuogoNascita" runat="server" ControlToValidate="txt_LuogoNascita"
                        ForeColor="Red" ErrorMessage="Campo Obbligatorio" SetFocusOnError="true" />

                </td>
            </tr>
            <tr>
                <th>Data (*)</th>
                <td><Gec:GeTextBox  ID="txt_DataNascita" runat="server" Obbligatorio="true" TipoCampo="DataBreve"/></td>
            </tr>
            <tr><td colspan="2"><hr /></td></tr>
            <tr align="left">
                <th valign="top" align="left"><u>Residenza</u></th>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <th>Indirizzo (*)</th>
                <td><Gec:GeTextBox ID="txt_IndirizzoResidenza" runat="server" MaxLength="50" Columns="80" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <th>CAP (*)</th>
                <td><Gec:GeTextBox ID="txt_CAPResidenza" runat="server" Obbligatorio="true" TipoCampo="CAP" /></td>
            </tr>
            <tr>
                <th>Comune (*)</th>
                <td>
                    <asp:TextBox ID="txt_LuogoResidenza" runat="server" Columns="80" CssClass="Obbligatorio" />
                    <asp:RequiredFieldValidator ID="req_LuogoResidenza" runat="server" ControlToValidate="txt_LuogoResidenza"
                        ForeColor="Red" ErrorMessage="Campo Obbligatorio" SetFocusOnError="true" />
                </td>
            </tr>
            <tr><td colspan="2"><hr /></td></tr>
            <tr>
                <th>Codice Fiscale (*)</th>
                <td><Gec:GeTextBox ID="txt_CodFiscale" runat="server" MaxLength="16" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <th>Telefono fisso</th>
                <td><Gec:GeTextBox ID="txt_telefono" runat="server" Columns="40" /></td>
            </tr>
            <tr>
                <th>Cellulare (*)</th>
                <td><Gec:GeTextBox ID="txt_Cellulare" runat="server" Columns="40" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <th>Email (*)</th>
                <td><Gec:GeTextBox ID="txt_email" runat="server" TipoCampo="Email" Columns="40" MaxLength="50" Obbligatorio="true"/></td>
            </tr>

            <tr>
                <td colspan="2" class="Titolo" valign="top"><hr />Dati Veicolo<hr /></td>
            </tr>
            <tr>
                <th>Categoria veicolo (*)</th>
                <td>
                    <asp:DropDownList ID="ddl_agTipoVeicTariffe" runat="server" DataValueField="idAgTipoVeicTariffe" DataTextField="TipoVeicTariffa" CssClass="Obbligatorio"/>
                    <asp:RequiredFieldValidator ID="req_agTipoVeicTariffe" runat="server" 
                            ControlToValidate="ddl_agTipoVeicTariffe" 
                            ErrorMessage="<br/>&nbsp;Dato necessario" Display="Dynamic" ForeColor="Red"
                            SetFocusOnError="true" />
                </td>
            </tr>
            <tr>
                <th>Targa (*)</th>
                <td><Gec:GeTextBox  ID="txt_Targa" runat="server" MaxLength="50" Columns="20" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <th>Marca (*)</th>
                <td><Gec:GeTextBox  ID="txt_Marca" runat="server" MaxLength="50" Columns="40" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <th>Modello (*)</th>
                <td><Gec:GeTextBox  ID="txt_Modello" runat="server" MaxLength="50" Columns="40" Obbligatorio="true"/></td>
            </tr>
            <tr>
                <td colspan="2" class="Titolo" valign="top"><hr />Informazioni aggiuntive<hr /></td>
            </tr>
            <tr>
                <th>Soccorso stradale</th>
                <td><Gec:GeTextBox  ID="txt_Soccorritore" runat="server" MaxLength="200" Columns="40" Obbligatorio="false"/></td>
            </tr>
            <tr>
                <th>Altri servizi</th>
                <td><Gec:GeTextBox  ID="txt_AltriServizi" runat="server" MaxLength="1000" Columns="40" Rows="4" Obbligatorio="false"/></td>
            </tr>
            <tr><td colspan="2"><hr /></td></tr>
             <tr>
                 <td style="text-align:left"><Gec:GeLinkButton ID="BTN_Salva" runat="server" Text="Salva" ImageUrl="~/images/simboli/Save32x32.png" ToolTip="Salva" Visible="true" /></td>
                 <td style="text-align:right"><Gec:GeLinkButton ID="btnAventi" runat="server" Text="Vai al passo 2" ImageUrl="~/images/simboli/next32x32.png" ToolTip="Vai avanti al passo 2" /></td>
             </tr>
        </table>
                
    </Gec:GePannello>
     
    

</asp:Content>

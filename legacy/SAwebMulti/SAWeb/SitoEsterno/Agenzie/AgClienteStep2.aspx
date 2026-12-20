<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AgClienteStep2.aspx.vb" Inherits="SAWeb.AgClienteStep2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style type="text/css">
        table.Tipo1 th {text-align:right}
        table.Tipo1 td {padding:3px 3px}
        table.Tipo1 td.Titolo {font-weight:bold;font-size:14px;text-align:center;padding-top:8px}
        table.Tipo1 td table th {width:60px}
        span.textbox    {border:1px solid grey;background-color:#FFF;padding:1px 2px;min-height:14px}
    </style>
    
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery-1.9.1.min.js'></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#hl_ApriModulo').click(function (e) {
                if (!$('#chk_ModuloAdesione').is(':checked')) {alert('Confermare prima!');e.preventDefault();}
            });
            $('#hl_ApriContratto').click(function (e) {
                if (!$('#chk_Contratto').is(':checked')) { alert('Confermare prima!'); e.preventDefault(); }
            });
            $('#hl_ApriInfoPrivacy').click(function (e) {
                if (!$('#chk_InfoPrivacy').is(':checked')) { alert('Confermare prima!'); e.preventDefault(); }
            });
        })
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Registrazione Nuovo Cliente: Stampa e Firma Documenti  (Passo 2 di 3)" StileCentrale="true">
        
        <asp:hiddenfield ID="hIdAgCliente" runat="server" />
        <asp:hiddenfield ID="hIdAgVeicolo" runat="server" />
        <asp:hiddenfield ID="hIdRisorsaImmagineModulo" runat="server" />

        Identificativo Cliente:<asp:Label ID="lbIdAgCliente" Font-Bold="true" Text="" runat="server" />
        <hr />
        <asp:label ID="txt_assicurazione" runat="server" CssClass="textbox" Width="400" />
        <hr />
        <table class="Tipo1">
            <tr>
                <td colspan="2" class="Titolo">Dati Anagrafici<hr /></td>
            </tr>
            <tr>
                <th>Nome</th>
                <td><asp:label ID="txt_nome" runat="server" CssClass="textbox" Width="400" /></td>
            </tr>
            <tr>
                <th>Cognome</th>
                <td><asp:label ID="txt_cognome" runat="server" CssClass="textbox" Width="400" /></td>
            </tr>
            <tr>
                <th>Nascita</th>
                <td>
                    <table>
                        <tr>
                            <th>Luogo</th>
                            <td><asp:Label ID="txt_LuogoNascita" runat="server" CssClass="textbox" Width="300" /></td>
                        </tr>
                        <tr>
                            <th>Data</th>
                            <td><asp:Label ID="txt_DTNascita" runat="server" CssClass="textbox" Width="100" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <th>Residenza</th>
                <td>
                    <table>
                        <tr>
                            <th>Indirizzo</th>
                            <td><asp:Label ID="txt_IndirizzoResidenza" runat="server" CssClass="textbox" Width="300" /></td>
                        </tr>
                        <tr>
                            <th>CAP</th>
                            <td><asp:Label ID="txt_CAPResidenza" runat="server" CssClass="textbox" Width="100" /></td>
                        </tr>
                        <tr>
                            <th>Comune</th>
                            <td><asp:Label ID="txt_LuogoResidenza" runat="server" CssClass="textbox" Width="300" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <th>Codice Fiscale</th>
                <td><asp:Label ID="txt_CodFiscale" runat="server" CssClass="textbox" Width="400" /></td>
            </tr>
            <tr>
                <th>Telefono fisso</th>
                <td><asp:Label ID="txt_telefono" runat="server" CssClass="textbox" Width="400" /></td>
            </tr>
            <tr>
                <th>Cellulare</th>
                <td><asp:Label ID="txt_Cellulare" runat="server" CssClass="textbox" Width="400" /></td>
            </tr>
            <tr>
                <th>Email</th>
                <td><asp:Label ID="txt_email" runat="server" CssClass="textbox" Width="400"/></td>
            </tr>

            <tr>
                <td colspan="2" class="Titolo">Dati Veicolo<hr /></td>
            </tr>
            <tr>
                <th>Data Inizio Copertura</th>
                <td><asp:Label  ID="txt_DTInizioCopertura" runat="server" CssClass="textbox" Width="100" /></td>
            </tr>
            <tr>
                <th>Categoria veicolo</th>
                <td>
                    <asp:Label ID="txt_agTipoVeicTariffe" runat="server" CssClass="textbox" Width="160" />
                    (Importo IVA incl.:
                    <asp:Label ID="txt_TotFattura" runat="server" CssClass="textbox" Width="90" />)
                </td>
            </tr>
            <tr>
                <th>Veicolo</th>
                <td>
                    <table>
                        <tr>
                            <th>Targa</th>
                            <td><asp:Label ID="txt_Targa" runat="server" CssClass="textbox" Width="300" /></td>
                        </tr>
                        <tr>
                            <th>Marca</th>
                            <td><asp:Label ID="txt_Marca" runat="server" CssClass="textbox" Width="300" /></td>
                        </tr>
                        <tr>
                            <th>Modello</th>
                            <td><asp:Label ID="txt_Modello" runat="server" CssClass="textbox" Width="300" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
             <tr>
                 <th>
                     Informazioni aggiuntive
                 </th>
                 <td>
                     <table>
                         <tr>
                             <th>Soccorso stradale</th>
                             <td><asp:Label ID="txt_Soccorritore" runat="server" CssClass="textbox" Width="300" /></td>
                         </tr>
                         <tr>
                             <th>Altri servizi</th>
                             <td><asp:Label ID="txt_AltriServizi" runat="server" CssClass="textbox" Width="300" /></td>
                         </tr>
                     </table>
                 </td>
             </tr>
            <tr>
                <td colspan="2" class="Titolo">Elenco documenti da stampare e firmare<hr /></td>
            </tr>
            <tr>
                <td colspan="2">
                    <table style="margin:0 auto">
                        <tr>
                            <td>
                                <asp:CheckBox ID="chk_ModuloAdesione" runat="server" ClientIDMode="Static" Checked="true" Visible="false" />
                                <gec:geHyperLink ID="hl_ApriModulo" visible="false" runat="server" Text="Modulo di adesione" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/Modulo.pdf" ImageUrl="~/images/simboli/allegato.gif" ClientIDMode="Static" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox ID="chk_Contratto" runat="server" ClientIDMode="Static" />
                                <gec:geHyperLink ID="hl_ApriContratto" runat="server" Text="Condizioni Generali" Visible="true" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/CondizioniGenerali.pdf" ImageUrl="~/images/simboli/allegato.gif" ClientIDMode="Static" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox ID="chk_InfoPrivacy" runat="server" ClientIDMode="Static" />
                                <gec:geHyperLink ID="hl_ApriInfoPrivacy" runat="server" Text="Informativa Privacy" Visible="true" Target="_blank" NavigateUrl="~/SitoEsterno/Agenzie/InformativaPrivacy.pdf" ImageUrl="~/images/simboli/allegato.gif" ClientIDMode="Static" />
                            </td>
                        </tr>
                    </table>
                    <hr />
                </td>
            </tr>
            <tr>
                <td style="text-align:left"><Gec:Gehyperlink ID="btnIndietro" runat="server" Text="Indietro" ImageUrl="~/images/simboli/previous32x32.png" ToolTip="Torna indietro" /></td>
                <td style="text-align:right"><Gec:GeLinkButton ID="BTN_Fattura" runat="server" Text="Conferma" ImageUrl="~/images/simboli/Check32x32.png" ToolTip="Conferma e Genera Fattura" /></td>
            </tr>
            <tr>
                <td colspan="2">
                    <Gec:GeLabel ID="lbErrore" runat="server" Visible="false" ForeColor="Red"/>
                </td>
            </tr>
        </table>

    </Gec:GePannello>
    

</asp:Content>
<%@ Page Language="vb" MasterPageFile="~/MasterPage.Master" AutoEventWireup="false" CodeBehind="VerificaVerbaliNewGest.aspx.vb" Inherits="SAWeb.ElementoVerificaVerbaliNewGest" MaintainScrollPositionOnPostback="true" %>
<asp:Content runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        a.Comando       {background-color:Transparent; cursor:pointer; background-repeat:no-repeat; background-position:left; padding-left:18px;}
        a.ImgRimuovi    {background-image:url('../images/simboli/remove1_16x16.png')}
        a.ImgAggiungi   {background-image: url('..//images/simboli/add1_16x16.png');}
        a.ImgSalva      {background-image: url('..//images/simboli/Save16x16.png');}

        table.Tipo1     {}
        table.Tipo1 td  {padding:2px 6px}
        table.Tipo1 th  {padding:2px 6px;text-align:right;white-space:nowrap}

        table.Tipo2                             {}
        table.Tipo2 tr.Bordo                    {}
        table.Tipo2 tr.Bordo th                 {border:1px solid #C0C0C0;background-color:#9CA5B5 !important;color:#FFF}
        table.Tipo2 tr.Bordo td                 {border:1px solid #C0C0C0}
        table.Tipo2 tr.Bordo:nth-child(odd)		{ background-color:#eee; }
        table.Tipo2 tr.Bordo:nth-child(even)	{ background-color:#fff; }

        table.Tipo2 td          {padding:2px 6px}
        table.Tipo2 th          {text-align:left}
        table.Tipo2 th.BordoSx  {text-align:left;padding:2px 6px 2px 6px;border-left:1px solid #C0C0C0}


        ul.Immagini                 {}
        ul.Immagini li              {border-width:1px;border-style:solid;text-align:center;margin-left:2px;display:inline;height:100px;padding-top:2px}
        ul.Immagini li a            {}
        ul.Immagini li img          {z-index: 1;}
        ul.Immagini li input        {}
        ul.Immagini li div.Pic      {height:60px;width:60px;line-height:60px;margin-bottom:2px}
        ul.Immagini li div.Pic a    {padding:2px}
        div.FascicoloJquery         {}
        

        #preview            {position:absolute;border:1px solid #ccc;background:#333;padding:5px;display:none;color:#fff;z-index:2}
        div.FascicoloJquery input.checkPopup        {}

    </style>
    <link href="../App_Themes/jquery-ui-1.10.3.custom.min.css" rel="stylesheet" />
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery-1.9.1.min.js'></script>
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery-ui-1.10.3.custom.min.js'></script>
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery.pyotty.autocomplete.js'></script>
    <script type="text/javascript" src='<%=ResolveUrl("~")%>js/jquery.pyotty.preview.js'></script>
    <script type="text/javascript" src="<%=ResolveUrl("~")%>js/jcarousellite_1.0.1.min.js"></script>
    <script type="text/javascript" src="<%=ResolveUrl("~")%>js/jquery.imagetick.js"></script>


    <script type="text/javascript">
        function SetNow(obj) {
            var d = new Date();
            var s = function (a, b) { return (1e15 + a + "").slice(-b) };
            var Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))) = s(d.getDate(), 2) + '/' + s(d.getMonth() + 1, 2) + '/' + d.getFullYear() + ' ' + s(d.getHours(), 2) + ':' + s(d.getMinutes(), 2) + ':' + s(d.getSeconds(), 2)
            $("input[id$="+ obj +"]").val(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))));
        }
       
        //perchè in un updatepanel nel pageload
        function pageLoad(sender, args) {
            //if (args.get_isPartialLoad()) {
            //}
            $(function () {
                $("#<%=txt_ComuneChiamante.ClientID%>").Autocompletante({
                    urlServizio: '<%=ResolveUrl("~/Servizi/AutoCompleterJSON.asmx/GetComuni")%>',
                    ClientIdValore: '<%=hf_ComuneChiamante.ClientID%>',
                    selected: function () {
                        __doPostBack("<%=txt_ComuneChiamante.UniqueID%>", "");
                    }
                })
                $("#<%=txt_ComuneCorpoPresenzaSulPosto.ClientID%>").Autocompletante({
                    urlServizio: '<%=ResolveUrl("~/Servizi/AutoCompleterJSON.asmx/GetComuni")%>',
                     ClientIdValore: '<%=hf_ComuneCorpoPresenzaSulPosto.ClientID%>',
                     selected: function () {
                         __doPostBack("<%=txt_ComuneCorpoPresenzaSulPosto.UniqueID%>", "");
                    }
                 })
                $("#<%=txt_ComuneCorpoVerbaleIntegrale.ClientID%>").Autocompletante({
                    urlServizio: '<%=ResolveUrl("~/Servizi/AutoCompleterJSON.asmx/GetComuni")%>',
                    ClientIdValore: '<%=hf_ComuneCorpoVerbaleIntegrale.ClientID%>',
                    selected: function () {
                        __doPostBack("<%=txt_ComuneCorpoVerbaleIntegrale.UniqueID%>", "");
                    }
                })
                //$('#dialog').dialog({
                //    title: 'Esito salvataggio',
                //    autoOpen: false,
                //    width: 400,
                //    modal: true,
                //    buttons: {
                //        "Ok": function () {
                //            $(this).dialog("close");
                //        }
                //    }
                //});
            });
        }

        $(document).ready(function () {
            $("a.previewPopup").Preview({});
            $("a.previewPopup").click(function () {
                this.href = this.href.replace('&Vis=0&L=400&A=400', '');
            });

            $("div.FascicoloJquery").jCarouselLite({
                btnNext: "a.nextPreviewPopup",
                btnPrev: "a.prevPreviewPopup",
                circular: false,
                visible: 5
            });

            $('div.FascicoloJquery :checkbox[id$="chk_IDRisorsaEvidenza"]').imageTick({
                no_tick_image_path: '../images/simboli/StellaNo.png',
                tick_image_path: '../images/simboli/StellaSi.png'
            });
            $('div.FascicoloJquery :checkbox[id$="chk_IDRisorsaCancellare"]').imageTick({
                no_tick_image_path: '../images/simboli/trash.png',
                tick_image_path: '../images/simboli/trash_yellow.png'
            });
        });

        //function showDialog(message) {
        //   $("#dialog").empty();
        //   $("#dialog").append(message);
        //   $("#dialog").dialog('open');
        //}

    </script>
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="CPH_Centrale">

    <table>
        <tr>
            <td style="vertical-align:top;border-right:1px dotted #C0C0C0">
                <Gec:GeSezione runat="server" ID="GeSezioneFascicoloImmagini" Descrizione="Fascicolo Immagini">
                    <table style="margin: 0 auto">
                        <tr>
                            <td style="white-space:nowrap"><a class="prevPreviewPopup" href="#"><< Indietro</a></td>
                            <td>
                                <div class="FascicoloJquery">
                                    <asp:Repeater ID="rp_Fascicoli" runat="server">
                                        <HeaderTemplate><ul class="Immagini"></HeaderTemplate>
                                        <ItemTemplate>
                                            <li style='border-color:<%#If(Eval("Valore").ToString.EndsWith("|1"), "#EF0810", "")%>'> 
                                                <asp:CheckBox runat="server" ID="chk_IDRisorsaEvidenza" Checked='<%#Eval("Evidenza")%>' />
                                                <div class="Pic">
                                                    <asp:HyperLink id="hl_IdRisorsaImmagine" runat="server" CssClass="previewPopup" Target="_blank" Text="&nbsp;"
                                                        ImageUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}&Vis=1", SAApplication.Utility.Crypt.EncryptQueryString(Eval("Valore").ToString.Split("|")(0)))%>'
                                                        NavigateUrl='<%#String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}&Vis=0&L=400&A=400", SAApplication.Utility.Crypt.EncryptQueryString(Eval("Valore").ToString.Split("|")(0)))%>' />
                                                </div>
                                                <asp:CheckBox runat="server" ID="chk_IDRisorsaCancellare" Visible='<%#Eval("Valore").ToString.EndsWith("|1")%>' />
                                            </li>
                                        </ItemTemplate>
                                        <FooterTemplate></ul></FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </td>
                            <td style="white-space:nowrap"><a class="nextPreviewPopup" href="#">Avanti >></a></td>
                        </tr>
                    </table>
                </Gec:GeSezione>
            </td>
            <td style="vertical-align:top">
                 <asp:UpdatePanel ID="up_FascicoloNote" runat="server">
                    <ContentTemplate>
                        <Gec:GeSezione runat="server" ID="GeSezioneFascicoloNote" Descrizione="Fascicolo Note" UpdatePanelID="up_FascicoloNote">
                            <asp:Repeater ID="rp_Note" runat="server">
                                <HeaderTemplate>
                                    <table class="Tipo2">
                                        <tr class="Bordo">
                                            <th></th>
                                            <th>Nota</th>
                                            <th>Inserimento</th>
                                        </tr>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr class="Bordo">
                                        <td>
                                            <asp:LinkButton ID="cmd_RimuoviNota" runat="server" 
                                                CausesValidation="false" ToolTip="Rimuovi questa Nota" Text="Rimuovi" CssClass="Comando ImgRimuovi" 
                                                OnClientClick="return(confirm('Eliminare questa nota?'));"
                                                CommandArgument='<%#Eval("IDCollegamentoDocumenti")%>' CommandName="Elimina" Visible='<%#Eval("isPratica") %>' />
                                        </td>
                                        <td><%#Eval("Descrizione")%></td>
                                        <td style="white-space:nowrap"><%#Eval("DataInserimento")%></td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                        <tr class="Bordo">
                                            <td>
                                                <asp:LinkButton ID="cmd_AggiungiNota" runat="server" 
                                                    ToolTip="Aggiungi Nota" Text="Aggiungi" CssClass="Comando ImgAggiungi" 
                                                    ValidationGroup="NuovaNota"
                                                    CommandName="Aggiungi" />
                                            </td>
                                            <td colspan="2">
                                                <asp:TextBox ID="txt_NuovaNota" runat="server" TextMode="MultiLine" Rows="2" Columns="40"  Text="Testo nuova nota"/>
                                                <asp:RequiredFieldValidator ID="req_NUovaNota" runat="server" ControlToValidate="txt_NuovaNota" ValidationGroup="NuovaNota"
                                                    ForeColor="Red" SetFocusOnError="true" ErrorMessage="Testo Obbligatorio" InitialValue="Testo nuova nota" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                         </Gec:GeSezione>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    
    <table>
        <tr>
            <td style="vertical-align:top">
                <Gec:GeSezione runat="server" ID="GeSezioneDatiGenerali" Descrizione="Dati generali">
                    <table class="Tipo1">
                        <tr>
                            <th>Pratica n°</th>
                            <td colspan="3">
                                <asp:HyperLink ID="hl_NumeroPratica" runat="server" Target="_blank" />
                                <b>Anno</b> <asp:Literal id="ltr_AnnoPratica" runat="server" />
                                <b>Stato</b> <asp:Literal id="ltr_StatoPratica" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <th>Trasparenza n°</th>
                            <td colspan="3"><asp:HyperLink ID="hl_NumeroTrasparenza" runat="server" Target="_blank" /></td>
                        </tr>
                        <tr>
                            <th>Data sinistro</th>
                            <td><asp:Literal ID="ltr_DataApertura" runat="server" /></td>
                            <th>Inserito da</th>
                            <td><asp:literal ID="ltr_UtenteInserimento" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Ultima modifica</th>
                            <td><asp:Literal ID="ltr_DataOperazione" runat="server" /></td>
                            <th>Modificato da</th>
                            <td><asp:literal ID="ltr_UtenteOperatore" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Chiusura Sinistro</th>
                            <td><asp:literal ID="ltr_DataChiusura" runat="server" /></td>
                            <th>Chiuso da</th>
                            <td><asp:literal ID="ltr_UtenteChiusura" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Tipo Incidente</th>
                            <td colspan="3">
                                <Gec:GeRadioButtonList runat="server" id="rbl_TipoIncidente" RepeatDirection="Horizontal" Enabled="false" DataValueField="IDTipoTariffario" DataTextField="TipoTariffario" RepeatLayout="Flow" />
                                <asp:RequiredFieldValidator ID="req_TipoIncidente" runat="server" ControlToValidate="rbl_TipoIncidente" SetFocusOnError="true" ErrorMessage="Selezione obbligatoria" ForeColor="Red" />
                            </td>
                        </tr>
                        <%--            
                        <tr runat="server" id="tr_Trasparenza" visible="false">
                            <td>Pratica Trasparenza Collegata</td>
                            <td colspan="3"><Gec:GeHyperLink runat="server" ID="lnk_Tra" target="_blank"/></td>
                        </tr>
                        --%>
                    </table>

                </Gec:GeSezione>
            </td>
            <td style="vertical-align:top;padding-left:50px">
                <Gec:GeSezione runat="server" ID="GeSezioneCostoPratica" Descrizione="Costo della pratica">
                        <table class="Tipo1">
                            <tr><td>Costo CLO</td><th style="white-space:nowrap"><asp:literal ID="ltr_Costo" runat="server" /></th></tr>
                            <tr><td>Costo Fornitori Esterni</td><th style="white-space:nowrap"><asp:literal ID="ltr_CostoFE" runat="server" /></th></tr>
                            <tr><td>Totale proforma</td><th style="white-space:nowrap"><asp:literal ID="ltr_ImportoProforma" runat="server" /></th></tr>
                            <tr><td>Totale liquidato</td><th style="white-space:nowrap"><asp:literal ID="ltr_ImportoProformaLiquidato" runat="server" /></th></tr>
                        </table>
                </Gec:GeSezione>
            </td>
        </tr>
    </table>

    <Gec:GeSezione runat="server" ID="Sez_localizzazione" Descrizione="Localizzazione">
        <asp:CheckBox ID="chk_Autostradale" Text="Autostradale" runat="server" Enabled="false" />
        <asp:Panel ID="pnl_AutostradaleNo" runat="server">
            <table class="Tipo2">
                <tr>
                    <th>Regione</th>
                    <td>
                        <asp:Literal ID="ltr_Regione" runat="server" />
                        <asp:HiddenField ID="hf_IdRegione" runat="server" />
                    </td>
                    <th>Provincia</th>
                    <td><asp:Literal ID="ltr_Provincia" runat="server" /></td>
                </tr>
                <tr>
                    <th>Comune</th>
                    <td><asp:Literal ID="ltr_Comune" runat="server" /></td>
                    <th>Circoscrizione</th>
                    <td><asp:Literal ID="ltr_Circoscrizione" runat="server" /></td>
                </tr>
                <tr>
                    <th>Tipo Strada</th>
                    <td><asp:Literal ID="ltr_TipoStrada" runat="server" /></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <th>Indirizzo</th>
                    <td colspan="3">
                        <asp:Literal ID="ltr_Indirizzo" runat="server" />
                        <Gec:GeHyperLink id="hl_Mappa" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank" Visible="false" />
                    </td>
                </tr>
            </table>
        </asp:Panel>

        <asp:Panel ID="pnl_AutostradaleSi" runat="server">
            <table class="Tipo2">
                <tr>
                    <th>Numero strada</th>
                    <td><asp:Literal ID="ltr_NumeroStrada" runat="server" /></td>
                    <th>Chilometro</th>
                    <td><asp:Literal ID="ltr_Chilometro" runat="server" /></td>
                </tr>
                <tr>
                    <th>Direzione</th>
                    <td><asp:Literal ID="ltr_Direzione" runat="server" /></td>
                </tr>
            </table>
        </asp:Panel>

        <asp:Repeater ID="rp_Fornitori" runat="server">
            <HeaderTemplate>
                <table class="Tipo2">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%#Eval("TipoFornitore")%></td>
                    <td>
                        <b><%#Eval("Denominazione")%></b>
                        <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contattiFornitore" />
                        <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                                    TargetControlID="img_contattiFornitore"
                                    PopupControlID="pnl_Popup"
                                    PopupPosition="Right"
                                    DynamicContextKey='<%#Eval("IDUtente")%>'
                                    DynamicServiceMethod="getContattiFornitori" 
                                    DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                    DynamicControlID="pnl_Popup"
                                    OffsetX="0"
                                    OffsetY="0"
                                    PopDelay="50">
                        </AjaxTool:HoverMenuExtender>

                        <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativa" Visible='<%#Not String.IsNullOrEmpty(Eval("NoteSalaOperativa"))%>' />
                        <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                    TargetControlID="img_NoteSalaOperativa"
                                    PopupControlID="Pnl_NoteSalaOperativa"
                                    PopupPosition="Right"
                                    OffsetX="0"
                                    OffsetY="0"
                                    PopDelay="50">
                        </AjaxTool:HoverMenuExtender>
                        <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                            <%# "<b>Note sala operativa</b><hr />" & eval("NoteSalaOperativa")%>
                        </asp:Panel>
                    </td>
                    <td>
                        <%#If(Eval("CodiceTipoFornitore") = "Enti", If(IsDBNull(Eval("DataScadConvenzione")), "La data di scadenza della convenzione non è valorizzata", Eval("DataScadConvenzione", "Scadenza convenzione: <b>{0:dd/MM/yyyy}</b>")), String.Empty)%>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </Gec:GeSezione>

    <asp:UpdatePanel ID="Up_Chiamante" runat="server">
         <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_Chiamante" Descrizione="Chiamante" UpdatePanelID="Up_Chiamante">
                <b>Tipo Chiamante</b>&nbsp;
                <asp:DropDownList ID="ddl_TipoChiamante" runat="server" AutoPostBack="true" DataTextField="TipoChiamante" DataValueField="IdTipoChiamante" />
                <asp:RequiredFieldValidator ID="req_TipoChiamante" runat="server" ControlToValidate="ddl_TipoChiamante" ForeColor="Red" ErrorMessage="Tipo chiamante obbligatorio" SetFocusOnError="true" />

                <asp:Panel ID="pnl_CorpoChiamante" runat="server">
                    <table class="Tipo2">
                        <tr>
                            <th>Comune</th>
                            <th>Tipo Corpo</th>
                            <th>Corpo</th>
                            <th></th>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txt_ComuneChiamante" runat="server" AutoPostBack="true" />
                                <asp:HiddenField ID="hf_ComuneChiamante" runat="server" />
                            </td>
                            <td>
                                <asp:DropDownList ID="ddl_TipoCorpoChiamante" AutoPostBack="true" runat="server" DataTextField="TipoFornitore" DataValueField="IdTipoFornitore" />
                            </td>
                            <td>
                                <asp:DropDownList ID="ddl_CorpoChiamante" runat="server" DataValueField="IdFornitore" DataTextField="Denominazione" AutoPostBack="true" />
                            </td>
                            <td>    
                                <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contattiChiamante" />
                                <AjaxTool:HoverMenuExtender ID="hm_contattiChiamante" runat="server"
                                            TargetControlID="img_contattiChiamante"
                                            PopupControlID="pnl_Popup"
                                            PopupPosition="Right"
                                            DynamicContextKey='<%# Eval("IDUtente")%>'
                                            DynamicServiceMethod="getContattiFornitori" 
                                            DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                            DynamicControlID="pnl_Popup"
                                            OffsetX="0"
                                            OffsetY="0"
                                            PopDelay="50" />

                                <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativaChiamante" Visible="false" />
                                <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                            TargetControlID="img_NoteSalaOperativaChiamante"
                                            PopupControlID="Pnl_NoteSalaOperativaChiamante"
                                            PopupPosition="Right"
                                            OffsetX="0"
                                            OffsetY="0"
                                            PopDelay="50" />
                                <asp:Panel ID="Pnl_NoteSalaOperativaChiamante" runat="server" CssClass="popupHover">
                                    <asp:Literal runat="server" ID="ltr_NoteSalaOperativaChiamante" />
                                </asp:Panel>
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="pnl_AssicurazioneChiamante" runat="server">
                   <b>Assicurazione</b>&nbsp;<asp:DropDownList ID="ddl_AssicurazioneChiamante" runat="server" DataTextField="Nominativo" DataValueField="IdAssicurazione"/>
                </asp:Panel>
                <asp:Panel ID="pnl_CittadinoChiamante" runat="server">
                     <table class="Tipo2">
                        <tr>
                            <th>Nominativo</th>
                            <td><asp:TextBox ID="txt_Cognome" runat="server" /></td>
                            <th>Telefono</th>
                            <td><asp:TextBox ID="txt_telefono" runat="server" /></td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel id="pnl_ScatolaChiamante" runat="server">
                    <table class="Tipo2">
                        <tr>
                            <th>Fornitore scatola nera</th>
                            <td><asp:DropDownList ID="ddl_scatolanera" runat="server" DataTextField="Nominativo" DataValueField="idFornitore" /></td>
                            <th>Numero scatola nera</th>
                            <td><asp:TextBox ID="txt_ScatolaNera" runat="server" /></td>
                        </tr>
                    </table>
                </asp:Panel>
            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="Up_CorpiInterv" runat="server">
         <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_CorpiInterv" Descrizione="Corpi Intervenuti" UpdatePanelID="Up_CorpiInterv">
                <asp:CheckBox ID="chk_SinistroNonRilevato" runat="server" Text="Incidente non rilevato" Font-Bold="true" />
                <table class="Tipo2">
                    <tr>
                        <th>Corpo presenza sul posto</th>
                        <th>Corpo Verbale integrale</th>
                    </tr>
                    <tr>
                        <td><asp:Literal ID="ltr_CorpoPresenzaSulPosto" runat="server" /></td>
                        <td><asp:literal ID="ltr_CorpoVerbaleIntegrale" runat="server" /></td>
                    </tr>
               </table>
                <table class="Tipo2">
                    <tr>
                        <th>Tipologia</th>
                        <th>Comune</th>
                        <th>Tipo Corpo</th>
                        <th>Corpo</th>
                        <td></td>
                    </tr>
                    <tr>
                        <td>Presenza sul posto</td>
                        <td>
                            <asp:HiddenField ID="hf_IDCollegamentoPraticaFornitoreCorpoPresenzaSulPosto" runat="server" />
                            <asp:TextBox ID="txt_ComuneCorpoPresenzaSulPosto" runat="server" AutoPostBack="true" />
                            <asp:HiddenField ID="hf_ComuneCorpoPresenzaSulPosto" runat="server" />
                        </td>
                        <td><asp:DropDownList ID="ddl_TipoCorpoPresenzaSulPosto" runat="server" DataValueField="IDTipoFornitore" DataTextField="TipoFornitore" AutoPostBack="true" /></td>
                        <td>
                            <asp:DropDownList ID="ddl_CorpoPresenzaSulPosto" runat="server" DataValueField="idFornitore" DataTextField="Denominazione" AutoPostBack="true" />
                            <asp:RequiredFieldValidator ID="req_CorpoPresenzaSulPosto" runat="server" ForeColor="Red" SetFocusOnError="true" ControlToValidate="ddl_CorpoPresenzaSulPosto" ErrorMessage="Dato obbligatorio" />
                        </td>
                        <td>
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_CorpoPresenzaSulPosto" />
                                <AjaxTool:HoverMenuExtender ID="hme_ContattiCorpoPresenzaSulPosto" runat="server"
                                            TargetControlID="img_CorpoPresenzaSulPosto"
                                            PopupControlID="pnl_Popup"
                                            PopupPosition="Right"
                                            DynamicContextKey='<%# Eval("IDUtente")%>'
                                            DynamicServiceMethod="getContattiFornitori" 
                                            DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                            DynamicControlID="pnl_Popup"
                                            OffsetX="0"
                                            OffsetY="0"
                                            PopDelay="50" />

                                <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativaCorpoPresenzaSulPosto" Visible="false" />
                                <AjaxTool:HoverMenuExtender ID="hme_NoteSalaOperativaCorpoPresenzaSulPosto" runat="server"
                                            TargetControlID="img_NoteSalaOperativaCorpoPresenzaSulPosto"
                                            PopupControlID="Pnl_NoteSalaOperativaCorpoPresenzaSulPosto"
                                            PopupPosition="Right"
                                            OffsetX="0"
                                            OffsetY="0"
                                            PopDelay="50" />
                                <asp:Panel ID="Pnl_NoteSalaOperativaCorpoPresenzaSulPosto" runat="server" CssClass="popupHover">
                                    <asp:Literal runat="server" ID="ltr_NoteSalaOperativaCorpoPresenzaSulPosto" />
                                </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>Verbale integrale</td>
                        <td>
                            <asp:HiddenField ID="hf_IDCollegamentoPraticaFornitoreCorpoVerbaleIntegrale" runat="server" />
                            <asp:TextBox ID="txt_ComuneCorpoVerbaleIntegrale" runat="server" AutoPostBack="true" />
                            <asp:HiddenField ID="hf_ComuneCorpoVerbaleIntegrale" runat="server" />
                        </td>
                        <td><asp:DropDownList ID="ddl_TipoCorpoVerbaleIntegrale" runat="server" DataValueField="IDTipoFornitore" DataTextField="TipoFornitore" AutoPostBack="true" /></td>
                        <td>
                            <asp:DropDownList ID="ddl_CorpoVerbaleIntegrale" runat="server" DataValueField="idFornitore" DataTextField="Denominazione" AutoPostBack="true" />
                            <asp:RequiredFieldValidator ID="req_CorpoVerbaleIntegrale" runat="server" ForeColor="Red" SetFocusOnError="true" ControlToValidate="ddl_CorpoVerbaleIntegrale" ErrorMessage="Dato obbligatorio" />
                        </td>
                        <td>
                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_CorpoVerbaleIntegrale" />
                                <AjaxTool:HoverMenuExtender ID="hme_ContattiCorpoVerbaleIntegrale" runat="server"
                                            TargetControlID="img_CorpoVerbaleIntegrale"
                                            PopupControlID="pnl_Popup"
                                            PopupPosition="Right"
                                            DynamicContextKey='<%# Eval("IDUtente")%>'
                                            DynamicServiceMethod="getContattiFornitori" 
                                            DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                            DynamicControlID="pnl_Popup"
                                            OffsetX="0"
                                            OffsetY="0"
                                            PopDelay="50" />

                                <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativaCorpoVerbaleIntegrale" Visible="false" />
                                <AjaxTool:HoverMenuExtender ID="hme_NoteSalaOperativaCorpoVerbaleIntegrale" runat="server"
                                            TargetControlID="img_NoteSalaOperativaCorpoVerbaleIntegrale"
                                            PopupControlID="Pnl_NoteSalaOperativaCorpoVerbaleIntegrale"
                                            PopupPosition="Right"
                                            OffsetX="0"
                                            OffsetY="0"
                                            PopDelay="50" />
                                <asp:Panel ID="Pnl_NoteSalaOperativaCorpoVerbaleIntegrale" runat="server" CssClass="popupHover">
                                    <asp:Literal runat="server" ID="ltr_NoteSalaOperativaCorpoVerbaleIntegrale" />
                                </asp:Panel>
                        </td>

                    </tr>
                </table>
                <b>Ente Convenzionato</b>
                <asp:DropDownList ID="ddl_EnteConvenzionato" runat="server" DataTextField="Denominazione" DataValueField="IDFornitore" AppendDataBoundItems="true">
                    <asp:ListItem Selected="True" Text="" Value="" />
                </asp:DropDownList>

            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="Up_CLO" runat="server">
         <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_Clo" Descrizione="Centri Logistici Operativi" UpdatePanelID="Up_CLO">
                <asp:Repeater ID="rp_CLO" runat="server">
                    <HeaderTemplate><table class="Tipo2"></HeaderTemplate>
        
                    <SeparatorTemplate>
                        <tr><td colspan="3"><hr /></td></tr>
                    </SeparatorTemplate>
        
                    <ItemTemplate>
                        <tr>
                            <td style="vertical-align:top">
                                <asp:CheckBox ID="ck_Principale" runat="server" Text="Principale" Checked='<%#Eval("Principale")%>' Enabled="false" />
                                <asp:HiddenField ID="hf_IDCollegamentoPraticaFornitore" runat="server" Value='<%#Eval("IDCollegamentoPraticaFornitore")%>' />
                            </td>
                            <td style="vertical-align:top;">
                                <table class="Tipo2" style="width:100%;">
                                    <tr>
                                        <th class="BordoSx">Regione</th><td><%#Eval("Regione")%></td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">Provincia</th><td><%#Eval("Provincia")%></td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">Dotazioni</th><td><%#Eval("Dotazione")%></td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">CLO</th>
                                        <td>
                                            <%#Eval("Nominativo")%>
                                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" />
                                            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                                                    TargetControlID="img_contatti"
                                                    PopupControlID="pnl_Popup"
                                                    PopupPosition="Right"
                                                    DynamicContextKey='<%# Eval("IdUtente")%>'
                                                    DynamicServiceMethod="getContattiFornitori" 
                                                    DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                                    DynamicControlID="pnl_Popup"
                                                    OffsetX="0"
                                                    OffsetY="0"
                                                    PopDelay="50">
                                            </AjaxTool:HoverMenuExtender>

                                            <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativa" />
                                            <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                                        TargetControlID="img_NoteSalaOperativa"
                                                        PopupControlID="Pnl_NoteSalaOperativa"
                                                        PopupPosition="Right"
                                                        OffsetX="0"
                                                        OffsetY="0"
                                                        PopDelay="50">
                                            </AjaxTool:HoverMenuExtender>
                                            <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                                                <%# "<b>Note sala operativa</b><hr />" & Eval("NoteSalaOperativa")%>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx"><span title="Mezzo intervenuto">Mezzo</span></th>
                                        <td><asp:DropDownList ID="ddl_Mezzo" runat="server" DataTextField="Mezzo" DataValueField="IdVeicolo" AutoPostBack="true" OnTextChanged="AggiornaCLO" /></td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">Compilatore modulo</th><td><%#Eval("CompilatoreModulo")%></td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">Chiamata</th>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataChiamata" runat="server" TipoCampo="DataEstesa" Text='<%#Eval("DataChiamata", "{0:dd/MM/yyyy HH:mm:ss}")%>' AutoPostBack="true" OnTextChanged="AggiornaCLO" />
                                        </td>
                                    <tr>
                                        <th class="BordoSx">Arrivo</th>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataArrivo" runat="server" TipoCampo="DataEstesa" Text='<%#Eval("DataArrivo", "{0:dd/MM/yyyy HH:mm:ss}")%>' AutoPostBack="true" OnTextChanged="AggiornaCLO" />
                                            - <span title="Coordinate"><%#If(IsDBNull(Eval("CoordinataX")), "nd", Eval("CoordinataX")) & "-" & If(IsDBNull(Eval("CoordinataY")), "nd", Eval("CoordinataY"))%></span>
                                            &nbsp;<Gec:GeHyperLink id="hl_arrivo" runat="server" 
                                                ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank"
                                                visible='<%#Not IsDBNull(Eval("CoordinataX")) AndAlso Not IsDBNull(Eval("CoordinataY"))%>'
                                                NavigateUrl='<%#String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", Eval("CoordinataX"), Eval("CoordinataY"))%>' />
                                        </td>
                                    </tr>
                                        <th class="BordoSx">Termine</th>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataTermine" runat="server" TipoCampo="DataEstesa" Text='<%#Eval("DataTermineLavori", "{0:dd/MM/yyyy HH:mm:ss}")%>' AutoPostBack="true" OnTextChanged="AggiornaCLO" />
                                            - <span title="Coordinate"><%#If(IsDBNull(Eval("LatitudineTermine")), "nd", Eval("LatitudineTermine")) & "-" & If(IsDBNull(Eval("LongitudineTermine")), "nd", Eval("LongitudineTermine"))%></span>
                                            &nbsp;<Gec:GeHyperLink id="hl_Termine" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank"
                                                visible='<%#Not IsDBNull(Eval("LatitudineTermine")) AndAlso Not IsDBNull(Eval("LongitudineTermine"))%>'
                                                NavigateUrl='<%#String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", Eval("LatitudineTermine"), Eval("LongitudineTermine"))%>' />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                
                            <td style="vertical-align:top;width:40%">
                                <asp:repeater runat="server" id="rp_AccessoriCLO">
                                    <HeaderTemplate>
                                        <table class="Tipo2">
                                            <tr>
                                                <th class="BordoSx">Accessori</th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <th class="BordoSx"><%#Eval("TipoTariffario")%></th>
                                            <td>
                                                <asp:HiddenField ID="hf_IDCollegamentoPraticaDettaglioFornitore" runat="server" Value='<%#Eval("IDCollegamentoPraticaDettaglioFornitore")%>' />
                                                <gec:getextbox id="txt_ValoreCLO" runat="server" Text='<%#Eval("Valore")%>' TipoCampo="Numerico" AutoPostBack="true" OnTextChanged="AggiornaAccessoriCLO" />
                                            </td>
                                        </tr>
                                        </ItemTemplate>
                                    <FooterTemplate></table></FooterTemplate>
                                </asp:repeater>

                                <hr />
                                <table class="Tipo2">
                                    <tr>
                                        <th class="BordoSx" colspan="2">Orari Operatori Aggiuntivi</th>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">Arrivo</th>
                                        <td>
                                            <%#If(IsDBNull(Eval("DataArrivoOperatoriAggiuntivi")),"nd",eval("DataArrivoOperatoriAggiuntivi","{dd/MM/yyyy HH:mm:ss}"))%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="BordoSx">Termine</th>
                                        <td>
                                            <%#If(IsDBNull(Eval("DataTermineLavoriOperatoriAggiuntivi")), "nd", Eval("DataTermineLavoriOperatoriAggiuntivi", "{dd/MM/yyyy HH:mm:ss}"))%>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </ItemTemplate>
        
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
            </Gec:GeSezione>
    </ContentTemplate>
</asp:UpdatePanel>

    <asp:UpdatePanel ID="Up_Fe" runat="server">
         <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_Fe" Descrizione="Fornitori Esterni" UpdatePanelID="Up_Fe">
                <asp:Repeater ID="rp_Fe" runat="server">
                    <HeaderTemplate><table class="Tipo2"></HeaderTemplate>
        
                    <SeparatorTemplate>
                        <tr><td colspan="3" style="border-bottom-style:dotted;border-bottom-width:1px"></td></tr>
                    </SeparatorTemplate>
        
                    <ItemTemplate>
                        <tr>
                            <td style="vertical-align:top;border-right-style:dotted;border-right-width:1px;white-space:nowrap">
                                <asp:CheckBox ID="ck_Principale" runat="server" Text="Principale" Checked='<%#Eval("Principale")%>' Enabled="false" />
                                <asp:HiddenField ID="hf_IDCollegamentoPraticaFornitore" runat="server" Value='<%#Eval("IDCollegamentoPraticaFornitore")%>' />
                            </td>
                            <td style="vertical-align:top;">
                                <table class="Tipo2" style="width:100%;">
                                    <tr>
                                        <th>Regione</th><td><%#Eval("Regione")%></td>
                                    </tr>
                                    <tr>
                                        <th>Provincia</th><td><%#Eval("Provincia")%></td>
                                    </tr>
                                    <tr>
                                        <th>Dotazioni</th><td><%#Eval("Dotazione")%></td>
                                    </tr>
                                    <tr>
                                        <th>CLO</th>
                                        <td>
                                            <%#Eval("Nominativo")%>
                                            <asp:Image ImageUrl="~/images/Contatti/Rubrica.png" runat="server" ID="img_contatti" />
                                            <AjaxTool:HoverMenuExtender ID="hm_contatti" runat="server"
                                                    TargetControlID="img_contatti"
                                                    PopupControlID="pnl_Popup"
                                                    PopupPosition="Right"
                                                    DynamicContextKey='<%# Eval("IdUtente")%>'
                                                    DynamicServiceMethod="getContattiFornitori" 
                                                    DynamicServicePath="~/Servizi/ServiziWeb.asmx"
                                                    DynamicControlID="pnl_Popup"
                                                    OffsetX="0"
                                                    OffsetY="0"
                                                    PopDelay="50">
                                            </AjaxTool:HoverMenuExtender>

                                            <asp:Image ImageUrl="~/images/simboli/attenzione1_16x16.png" runat="server" ID="img_NoteSalaOperativa" />
                                            <AjaxTool:HoverMenuExtender ID="hm_NoteSalaOperativa" runat="server"
                                                        TargetControlID="img_NoteSalaOperativa"
                                                        PopupControlID="Pnl_NoteSalaOperativa"
                                                        PopupPosition="Right"
                                                        OffsetX="0"
                                                        OffsetY="0"
                                                        PopDelay="50">
                                            </AjaxTool:HoverMenuExtender>
                                            <asp:Panel ID="Pnl_NoteSalaOperativa" runat="server" CssClass="popupHover">
                                                <%# "<b>Note sala operativa</b><hr />" & Eval("NoteSalaOperativa")%>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th><span title="Mezzo intervenuto">Mezzo</span></th>
                                        <td><asp:DropDownList ID="ddl_Mezzo" runat="server" DataTextField="Mezzo" DataValueField="IdVeicolo" AutoPostBack="true" OnTextChanged="AggiornaFe" /></td>
                                    </tr>
                                    <tr>
                                        <th>Compilatore modulo</th><td><%#Eval("CompilatoreModulo")%></td>
                                    </tr>
                                    <tr>
                                        <th>Chiamata</th>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataChiamata" runat="server" TipoCampo="DataEstesa" Text='<%#Eval("DataChiamata", "{0:dd/MM/yyyy HH:mm:ss}")%>' AutoPostBack="true" OnTextChanged="AggiornaFE" />
                                        </td>
                                    <tr>
                                        <th>Arrivo</th>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataArrivo" runat="server" TipoCampo="DataEstesa" Text='<%#Eval("DataArrivo", "{0:dd/MM/yyyy HH:mm:ss}")%>' AutoPostBack="true" OnTextChanged="AggiornaFE" />
                                            - <span title="Coordinate"><%#If(IsDBNull(Eval("CoordinataX")), "nd", Eval("CoordinataX")) & "-" & If(IsDBNull(Eval("CoordinataY")), "nd", Eval("CoordinataY"))%></span>
                                            &nbsp;<Gec:GeHyperLink id="hl_arrivo" runat="server" 
                                                ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank"
                                                visible='<%#Not IsDBNull(Eval("CoordinataX")) AndAlso Not IsDBNull(Eval("CoordinataY"))%>'
                                                NavigateUrl='<%#String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", Eval("CoordinataX"), Eval("CoordinataY"))%>' />
                                        </td>
                                    </tr>
                                        <th>Termine</th>
                                        <td>
                                            <Gec:GeTextBox ID="txt_DataTermine" runat="server" TipoCampo="DataEstesa" Text='<%#Eval("DataTermineLavori", "{0:dd/MM/yyyy HH:mm:ss}")%>' AutoPostBack="true" OnTextChanged="AggiornaFE" />
                                            - <span title="Coordinate"><%#If(IsDBNull(Eval("LatitudineTermine")), "nd", Eval("LatitudineTermine")) & "-" & If(IsDBNull(Eval("LongitudineTermine")), "nd", Eval("LongitudineTermine"))%></span>
                                            &nbsp;<Gec:GeHyperLink id="hl_Termine" runat="server" ImageUrl="~/images/simboli/mappa.png" Text="Apri mappa" Target="_blank"
                                                visible='<%#Not IsDBNull(Eval("LatitudineTermine")) AndAlso Not IsDBNull(Eval("LongitudineTermine"))%>'
                                                NavigateUrl='<%#String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", Eval("LatitudineTermine"), Eval("LongitudineTermine"))%>' />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                
                            <td style="vertical-align:top;border-left-style:dotted;border-left-width:1px;width:40%">
                                <b>Accessori</b><br />
                                <asp:repeater runat="server" id="rp_AccessoriFe">
                                    <HeaderTemplate><table class="Tipo2"></HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <th><%#Eval("TipoTariffario")%></th>
                                            <td>
                                                <asp:HiddenField ID="hf_IDCollegamentoPraticaDettaglioFornitore" runat="server" Value='<%#Eval("IDCollegamentoPraticaDettaglioFornitore")%>' />
                                                <gec:getextbox id="txt_ValoreFe" runat="server" Text='<%#Eval("Valore")%>' TipoCampo="Numerico" AutoPostBack="true" OnTextChanged="AggiornaAccessoriFe" />
                                            </td>
                                        </tr>
                                        </ItemTemplate>
                                    <FooterTemplate></table></FooterTemplate>
                                </asp:repeater>

                                <hr style="border-bottom-style:dotted;border-bottom-width:1px;height:0" />
                                <table class="Tipo2">
                                    <tr>
                                        <th colspan="2">Orari Operatori Aggiuntivi</th>
                                    </tr>
                                    <tr>
                                        <th>Arrivo</th>
                                        <td>
                                            <%#If(IsDBNull(Eval("DataArrivoOperatoriAggiuntivi")),"nd",eval("DataArrivoOperatoriAggiuntivi","{dd/MM/yyyy HH:mm:ss}"))%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th>Termine</th>
                                        <td>
                                            <%#If(IsDBNull(Eval("DataTermineLavoriOperatoriAggiuntivi")), "nd", Eval("DataTermineLavoriOperatoriAggiuntivi", "{dd/MM/yyyy HH:mm:ss}"))%>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>
                    </ItemTemplate>
        
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="Up_Veicoli" runat="server">
         <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_Veicoli" Descrizione="Veicoli coinvolti" UpdatePanelID="Up_Veicoli">
                <div style="padding-bottom:10px">
                    <asp:CheckBox runat="server" ID="chk_VeicoliIgnoti" Text="Veicolo Ignoto" />
                    <asp:CheckBox runat="server" ID="chk_VeicoliDaRichiedereFFOO" Text="Veicoli non presenti richiedere FF. OO." Font-Bold="true" />
                </div>
                <asp:Repeater ID="rp_Veicoli" runat="server">
                    <HeaderTemplate><table class="Tipo2"></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td style="vertical-align:top">
                                <asp:LinkButton ID="cmd_RimuoviVeicolo" runat="server" 
                                    CausesValidation="false" ToolTip="Rimuovi questo veicolo" Text="Rimuovi" CssClass="Comando ImgRimuovi" 
                                    OnClientClick="return(confirm('Eliminare questo veicolo?'));"
                                    CommandArgument='<%#Eval("IDCollegamentoPraticaVeicolo")%>' CommandName="Elimina" />
                            </td>
                            <th class="BordoSx">Tipo mezzo</th>
                            <td colspan="3">
                                <asp:RadioButtonList id="rbl_TipoVeicolo" runat="server" RepeatDirection="Horizontal" 
                                    DataTextField="TipoVeicolo" DataValueField="IdTipoVeicolo" 
                                    AutoPostBack="true" OnSelectedIndexChanged="AggiornaVeicolo" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx">Marca</th>
                            <td>
                                <asp:DropDownList ID="ddl_Marca" runat="server" 
                                    DataTextField="Marca" DataValueField="IdMarcaVeicolo" 
                                    AutoPostBack="true" OnSelectedIndexChanged="AggiornaVeicolo" />
                                <asp:RequiredFieldValidator ID="req_Marca" runat="server" ForeColor="Red" SetFocusOnError="true" ControlToValidate="ddl_Marca" ErrorMessage="Dato obbligatorio" />
                            </td>
                            <th class="BordoSx">Modello</th>
                            <td>
                                <asp:DropDownList ID="ddl_Modello" runat="server" 
                                    DataTextField="Modello" DataValueField="IDModelloVeicolo" 
                                    AutoPostBack="true" OnSelectedIndexChanged="AggiornaVeicolo" />
                                <asp:RequiredFieldValidator ID="req_Modello" runat="server" ForeColor="Red" SetFocusOnError="true" ControlToValidate="ddl_Modello" ErrorMessage="Dato obbligatorio" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx">Targa</th>
                            <td>
                                <asp:TextBox ID="txt_targa" runat="server" Text='<%#Eval("Targa")%>' AutoPostBack="true" OnTextChanged="AggiornaVeicolo" />
                                <asp:RequiredFieldValidator ID="req_targa" runat="server" ForeColor="Red" SetFocusOnError="true" ControlToValidate="txt_Targa" ErrorMessage="Dato obbligatorio" />
                            </td>
                            <th class="BordoSx">Telaio</th>
                            <td><asp:TextBox ID="txt_telaio" runat="server" Text='<%#Eval("Telaio")%>' AutoPostBack="true" OnTextChanged="AggiornaVeicolo" /></td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx">Assicurazione</th>
                            <td>
                                <asp:DropDownList ID="ddl_Assicurazione" runat="server" 
                                    DataTextField="Nominativo" DataValueField="IdAssicurazione" 
                                    AutoPostBack="true" OnSelectedIndexChanged="AggiornaVeicolo" />
                                <br />
                                <asp:Literal ID="ltr_NominativoGruppo" runat="server" Text='<%#Eval("NominativoGruppo")%>' />
                            </td>
                            <th class="BordoSx">N° polizza</th>
                            <td><asp:TextBox ID="txt_NumeroPolizza" runat="server" Text='<%#Eval("NumeroPolizza")%>' AutoPostBack="true" OnTextChanged="AggiornaVeicolo" /></td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx">N° sinistro</th>
                            <td><asp:TextBox ID="txt_NumeroSinistro" runat="server" Text='<%#Eval("NumeroSinistro")%>' AutoPostBack="true" OnTextChanged="AggiornaVeicolo" /></td>
                            <th class="BordoSx"></th>
                            <td></td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx"></th>
                            <td></td>
                            <th class="BordoSx">In sosta</th>
                            <td>
                                <asp:CheckBox ID="chk_InSosta" runat="server" Checked='<%# If(IsDBNull(Eval("InParcheggio")), False, Convert.ToBoolean(Eval("InParcheggio")))%>'
                                    AutoPostBack="true" OnCheckedChanged="AggiornaVeicolo" Font-Bold="false" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx"></th>
                            <td></td>
                            <th class="BordoSx">SIC</th>
                            <td>
                                <asp:CheckBox ID="chk_Sic" runat="server" Checked='<%# If(IsDBNull(Eval("SIC")), False, Convert.ToBoolean(Eval("SIC")))%>'
                                    AutoPostBack="true" OnCheckedChanged="AggiornaVeicolo" Font-Bold="true" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <th class="BordoSx"></th>
                            <td></td>
                            <th class="BordoSx">CONSAP</th>
                            <td>
                                <asp:CheckBox ID="chk_CONSAP" runat="server" Checked='<%#If(IsDBNull(Eval("CONSAP")), False, Convert.ToBoolean(Eval("CONSAP")))%>'
                                    AutoPostBack="true" OnCheckedChanged="AggiornaVeicolo" />
                            </td>
                        </tr>
                    </ItemTemplate>
                    <SeparatorTemplate>
                        <tr><td colspan="5"><hr /></td></tr>
                    </SeparatorTemplate>
                    <FooterTemplate>
                        </table>
                        <asp:LinkButton ID="cmd_AggiungiVeicolo" runat="server" Text="Aggiungi un veicolo" CausesValidation="false" ToolTip="Aggiungi un veicolo" CssClass="Comando ImgAggiungi" CommandName="Aggiungi" />
                    </FooterTemplate>
                </asp:Repeater>
                
            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel>
    
    <asp:UpdatePanel ID="up_InformazioniAggiuntive" runat="server">
        <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_InformazioniAggiuntive" Descrizione="Informazioni Aggiuntive sullo Sversamento" UpdatePanelID="up_InformazioniAggiuntive">
                <asp:Repeater Id="rp_InformazioniAggiuntive" runat="server">
                    <HeaderTemplate><table class="Tipo2"></HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <th><%#Eval("TipoTariffario")%></th>
                                <td>
                                    <asp:HiddenField ID="hf_IDDettaglioPratica" runat="server" Value='<%#Eval("IDDettaglioPratica")%>' />
                                    <Gec:GeTextBox ID="txt_InformazioniAggiuntive_Valore" runat="server" TipoCampo="Numerico" Text='<%#Eval("Valore")%>' AutoPostBack="true" OnTextChanged="AggiornaInformazioniAggiuntive" />
                                </td>
                            </tr>
                        </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
                <b>Descrizione Incidente</b><br />
                <asp:TextBox Columns="120" ID="txt_InformazioniAggiuntive_Descrizione" runat="server" TextMode="MultiLine" Rows="4" />
                <br />
                <br />
                <b>Note recapiti</b><br />
                <asp:TextBox TextMode="MultiLine" Rows="4" Columns="120" ID="txt_InformazioniAggiuntive_Note" runat="server" />
                <br />
                <br />
                <b>Note Gestore</b><br />
                <asp:TextBox TextMode="MultiLine" Rows="4" Columns="120" ID="txt_InformazioniAggiuntive_NoteGestore" runat="server" />
                <br />
                <b>Oggetto Trasparenza collegata</b><br />
                <asp:Literal runat="server" ID="ltr_OggettoTrasparenzaCollegata" />
            </Gec:GeSezione> 
        </ContentTemplate>
    </asp:UpdatePanel> 

    <asp:UpdatePanel ID="UP_Verbale" runat="server">
        <ContentTemplate>
            <Gec:GeSezione runat="server" ID="Sez_Verbale" Descrizione="Verbale" UpdatePanelID="UP_Verbale">               
                <table class="Tipo2">
                    <tr>
                        <th>Verifica Pratica</th>
                        <td>
                            <Gec:GeTextBox ID="txt_DataRichiestaVerbale" runat="server" TipoCampo="DataEstesa" />
                            <asp:HyperLink ID="hl_DataRichiestaVerbale" runat="server" NavigateUrl="javascript:SetNow('txt_DataRichiestaVerbale');" ImageUrl="~/images/simboli/Clock.png" />
                        </td>
                        <th>Data Acquisizione Modulo</th>
                        <td>
                            <Gec:GeTextBox ID="txt_DataAcquisizioneVerbale" runat="server" TipoCampo="DataEstesa" />
                        </td>
                    </tr>
                    <tr>
                        <th>Data Acquisizione Foto</th>
                        <td>
                            <Gec:GeTextBox ID="txt_DataAcquisizioneFoto" runat="server" TipoCampo="DataEstesa" />
                        </td>
                        <td  colspan="2"><asp:CheckBox ID="chk_FotoNonPermesse" runat="server" Text="Foto non permesse" /></td>
                    </tr>
                    <tr>
                        <th>Richiesta ricostruzione dei fatti</th>
                        <td>
                            <Gec:GeTextBox ID="txt_DataRichiestaVerbaleIntegrale" runat="server" TipoCampo="DataEstesa" />
                        </td>
                        <th>Acquisizione ricostruzione dei fatti</th>
                        <td>
                            <Gec:GeTextBox ID="txt_DataAcquisizioneVerbaleIntegrale" runat="server" TipoCampo="DataEstesa" />
                            <asp:CheckBox ID="chk_VerbaleIntegraleLetto" runat="server" Text="Verbale già letto" />
                        </td>
                    </tr>
                    <tr>
                        <th>Stato Amministrativo</th>
                        <td>
                            <asp:DropDownList ID="ddl_StatoAmministrativo" runat="server" DataTextField="StatoAmministrativo" DataValueField="IDStatoAmministrativo" />
                        </td>
                        <th>Dettaglio stato amministrativo</th>
                        <td>
                            <asp:DropDownList ID="ddl_DettaglioStatoAmministrativo" runat="server" DataTextField="DettaglioStatoAmministrativo" DataValueField="IDDettaglioStatoAmministrativo" />
                        </td>
                    </tr>
                </table>
            </Gec:GeSezione>
        </ContentTemplate>
    </asp:UpdatePanel> 
    <br />
    <hr />
    <hr />

    <asp:UpdatePanel id="up_Comandi" runat="server">
        <ContentTemplate>
             <Gec:GeSezione runat="server" ID="Sez_Comandi" Descrizione="Comandi" UpdatePanelID="up_Comandi">     
                <asp:LinkButton ID="cmd_salva" runat="server" Text="Salva" CssClass="Comando ImgSalva" />
                <asp:LinkButton ID="cmd_Invia" runat="server" Text="Invia" Visible="false" />
                
            </Gec:GeSezione>
            
        </ContentTemplate>
    </asp:UpdatePanel>   

    

    
</asp:Content>
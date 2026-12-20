<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="AttivazioneEnte.ascx.vb" Inherits="SAWeb.AttivazioneEnte" %>

<%@ Register Src="~/ComponentiTemplate/GePersona.ascx" TagName="GePersona" TagPrefix="uc1" %>

<Gec:GeSezione runat="server" ID="GeSezionePersona" Descrizione="Dati Anagrafici" CodiceSezione="Anag">
    <uc1:GePersona ID="GePersona1" runat="server" />
</Gec:GeSezione>

<Gec:GeSezione runat="server" ID="GeSezioneConvenzione" Descrizione="Dettagli convenzione" CodiceSezione="Conv">
    <table class="Modello">
        <tr>
            <td colspan="2"><Gec:GeRadioButtonList ID="rbl_TipoConvenzione" runat="server" CampoDB="TipoConvenzione.id" OnSelectedIndexChanged="ValueChanged" RepeatDirection="Horizontal" /></td>
            <td colspan="2"><Gec:GeCheckBox ID="chk_CreditoServizio"  OnCheckedChanged="ValueChanged" CampoDB="CreditoDiServizio" runat="server" Text="Credito di servizio" /></td>
        </tr>
        <tr>
            <td>Data 1ª sottoscrizione</td>
            <td><Gec:GeTextBox ID="txt_DataConvenzione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DataConvenzione" runat="server" TipoCampo="DataBreve" /></td>
            <td>Durata convenzione (anni)</td>
            <td><Gec:GeTextBox ID="txt_DurataConvenzione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DurataConvenzione" runat="server" TipoCampo="Intero" Columns="12" /></td>
        </tr>
        <tr>
            <td>Data scadenza convenzione</td>
            <td><Gec:GeTextBox ID="txt_ScadenzaConvenzione" AutoPostBack="true" OnTextChanged="ValueChanged" CampoDB="DataScadConvenzione" runat="server" TipoCampo="DataBreve" /></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>Firmata da</td>
            <td><Gec:GeTextBox ID="txt_FirmatarioConvenzione"  OnTextChanged="ValueChanged" CampoDB="FirmatarioConvenzione" runat="server" /></td>
            <td>Ruolo</td>
            <td><Gec:GeTextBox ID="txt_RuoloFirmatarioConvenzione"  OnTextChanged="ValueChanged" CampoDB="RuoloFirmatarioConvenzione" runat="server" /></td>
        </tr>
        <tr>
            <td colspan="2"><Gec:GeCheckBox ID="chk_Rinnovo" runat="server" CampoDB="Rinnovo" Etichetta="" OnCheckedChanged="ValueChanged" Text="Rinnovo" /></td>
            <td>Data Rinnovo</td>
            <td><Gec:GeTextBox ID="txt_DataRinnovo" runat="server" CampoDB="DataRinnovo" OnTextChanged="ValueChanged" TipoCampo="DataBreve" /></td>
        </tr>
        <tr>
            <td colspan="2" valign="top">
                <b>Servizi e atti aggiuntivi<br />
                (Spunta in caso di sottoscrizione)</b>
                <br />
                <asp:Repeater ID="lv_servizi" runat="server">
                    <HeaderTemplate>
                        <table>
                            <tr>
                                <td>Doc.</td>
                                <td>Servizio</td>
                            </tr>
                    </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td style="margin:0;padding:0"><Gec:GeCheckBox ID="chk_DocumentazioneServizio" runat="server" Checked='<%#Bind("Documentazione")%>' Text='' OnCheckedChanged="ValueChangedServizi" CampoDB="Documentazione" /></td>
                                <td style="margin:0;padding:0"><Gec:GeCheckBox ID="chk_servizio" runat="server" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("Servizio.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedServizi" CampoDB="Attivo" /><br /></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                </asp:Repeater>
            </td>
            <td colspan="2" valign="top">
                <b>Deleghe all’incasso<br />(Spunta SOLO se firmate e datate)</b>
                <br />
                <asp:Repeater ID="lv_deleghe" runat="server">
                    <HeaderTemplate>
                        <table>
                            <tr>
                                <td>Doc.</td>
                                <td>Delega</td>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td style="margin:0;padding:0"><Gec:GeCheckBox ID="chk_DocumentazioneDelega" runat="server" CausesValidation="false" Checked='<%#Bind("Documentazione")%>' Text='' OnCheckedChanged="ValueChangedDeleghe" CampoDB="Documentazione" /></td>
                            <td style="margin:0;padding:0"><Gec:GeCheckBox ID="chk_servizio" runat="server" CausesValidation="false" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("Delega.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedDeleghe"  CampoDB="Attivo" /></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>                            
            </td>
        </tr>
        <tr>
            <td colspan="2" valign="top">
                <b>Altra documentazione</b>
                <br />
                <asp:Repeater ID="lv_DocumentazioniAggiuntive" runat="server">
                    <HeaderTemplate>
                        <table>
                            <tr>
                                <td>Doc.</td>
                                <td>Tipologia</td>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td style="margin:0;padding:0"><Gec:GeCheckBox ID="chk_DocumentazioneDocumentazioneAggiuntiva" runat="server" CausesValidation="false" Checked='<%#Bind("Documentazione")%>' Text='' OnCheckedChanged="ValueChangedDocumentazioneAggiuntiva" CampoDB="Documentazione" /></td>
                            <td style="margin:0;padding:0"><Gec:GeCheckBox ID="chk_DocumentazioneAggiuntiva" runat="server" Checked='<%#Bind("Attivo")%>' Text='<%#Bind("DocumentazioneAggiuntiva.DescrizioneTipo")%>' OnCheckedChanged="ValueChangedDocumentazioneAggiuntiva" CampoDB="Attivo" /><br /></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </td>
            <td colspan="2" valign="top"></td>
        </tr>
    </table>
</Gec:GeSezione>

<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi">
    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
            <ul id="ul1" class="Bottoni">
                <li><Gec:GeLinkButton ID="cmd_Salva" runat="server" Text="Salva modulo" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul1" /></li>
                <li><Gec:GeLinkButton ID="Cmd_Invia" runat="server" Text="Invia modulo" ImageUrl="~/images/master/bottoni/Check.png" SingoloClickContainer="ul1" /></li>
            </ul>
        </ContentTemplate>
    </asp:UpdatePanel>                                     
</Gec:GeSezione>
        
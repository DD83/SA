<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Infrazione.ascx.vb" Inherits="SAWeb.Infrazione" %>

<Gec:GeSezione runat="server" ID="sz_DatiInfrazione" Descrizione="Centro Logistico operativo" CodiceSezione="CLO">
    <div runat="server" id="Div_fornitore">
        <b><Gec:GeLabel runat="server" id="lbl_fornitore" CampoDB="fornitore.persona.Denominazione" /></b>
                    <br />
                    <br />
                    Note generali&nbsp;
                    <br />
                    <Gec:GeTextBox ID="txt_nota" runat="server" TextMode="MultiLine"  CampoDB="Nota" Rows="4" Columns="100"  />
    </div>
</Gec:GeSezione>

<Gec:GeSezione runat="server" ID="sz_DettaglioInfrazioni" Descrizione="Infrazioni riscontrate" CodiceSezione="Infrazioni">
<asp:UpdatePanel runat="server" id="up_infrazioni" >
<ContentTemplate>
   
<table class="ModelloInModello">
   <asp:Repeater ID="rp_infrazioni" runat="server">
   <%-- <HeaderTemplate>
        
    </HeaderTemplate>--%>
        
    <SeparatorTemplate>
        <tr><td colspan="6" style="border-bottom-style:dotted;border-bottom-width:1px"></td></tr>
    </SeparatorTemplate>
        
    <ItemTemplate>
        <tr>
            <td>
                Pratica numero
            </td>
            <th>
                          <Gec:GeHyperLink Target="_blank" ImageUrl="~/images/simboli/link.png" runat="server" ID="lnk_Turing" NavigateUrl='<%#"~/Workflow/Turing.aspx?CodFun=Turing&IDDatiDoc=" & Eval("Pratica.id")%>' Text='<%#Eval("Pratica.Numero")%>' />  
            </th>
            <td>                Data sinistro
            </td>
            <th>
                <%# Eval("Pratica.dataCreazione", "{0:d}")%>
            </th>
             <td>
                Infrazione
            </td>
            <th>
                <%# Eval("TipoTariffario.Nome")%>
            </th>
        </tr>
        <tr>

            <td>
                Numero richiamo
            </td>
            <th>
                <%# Eval("NumeroRichiamo")%>
            </th>
            <td>
                Sanzione
            </td>
            <th>
                <%# Eval("ImportoSanzione", "{0:c}")%>
            </th>
            <td>
                Scadenza
            </td>
            <th>
                <%# Eval("DataScadenza", "{0:d}")%>
            </th>
        </tr>
        <tr>
            <td valign="top">
                Data richiamo
            </td>
            <td valign="top">
                <Gec:GeTextBox runat="server" ID="txt_DataRichiamo" TipoCampo="DataBreve" OnTextChanged="ValueChanged"  CampoDB="DataRichiamo" Text='<%# Eval("DataRichiamo", "{0:d}")%>' />
            </td>
            <td  valign="top">
                Nota richiamo
            </td>
            <td colspan="3"  valign="top">
                <Gec:GeTextBox runat="server" ID="txt_NotaRichiamo" TextMode="MultiLine" OnTextChanged="ValueChanged"  CampoDB="NotaRichiamo" Rows="2" Columns="70" Text='<%# Eval("NotaRichiamo")%>' />
            </td>
   
        </tr>
        <tr>
            <td  valign="top">
                Data giustificazione
            </td>
            <td  valign="top">
                <Gec:GeTextBox runat="server" ID="txt_DataGiustificazione" TipoCampo="DataBreve" OnTextChanged="ValueChanged"  CampoDB="DataGiustificazione" Text='<%# Eval("DataGiustificazione", "{0:d}")%>' />
            </td>
            <td valign="top">
                Giustificazione
            </td>
            <td colspan="3"  valign="top">
                <Gec:GeTextBox runat="server" ID="txt_NotaGiustificazione" TextMode="MultiLine" OnTextChanged="ValueChanged" CampoDB="NotaGiustificazione" Rows="2" Columns="70" Text='<%# Eval("NotaGiustificazione")%>' />
            </td>
   
        </tr>
        <tr>
            <td colspan="6" valign="top">
                
                <Gec:GeCheckBox runat="server" ID="chk_Accettazione"  Text="Accettazione giustificazione" OnCheckedChanged="ValueChanged"  CampoDB="AccettazioneGiustificazione" Checked='<%# Eval("AccettazioneGiustificazione")%>' />
            </td>
    
        </tr>
    </ItemTemplate>
        
   <%--<FooterTemplate>
        </table>
    </FooterTemplate>--%>
       
</asp:Repeater>
  </table>

   </ContentTemplate>
</asp:UpdatePanel>
  
</Gec:GeSezione>

<Gec:GeSezione runat="server" ID="GeSezioneComandi" Descrizione="Comandi"> 
    <asp:UpdatePanel ID="UPdatep" runat="server">
        <ContentTemplate>
        <asp:Label runat="server" ID="lbl_errore" Visible="false" ForeColor="Red" />
            <ul id="ul_Bottoni" class="Bottoni">
                <li><Gec:GeLinkButton  id="cmd_SavaInBozza" runat="server" Text="Salva" ImageUrl="~/images/master/bottoni/SalvaPiccolo.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton ID="cmd_ConfermaInfrazione" runat="server" Text="Invia ai legali" ImageUrl="~/images/master/bottoni/check.png"  SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_stampa" runat="server" Text="Genera richiamo" ImageUrl="~/images/master/bottoni/Stampa.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li><Gec:GeLinkButton id="cmd_Inviastampa" runat="server" Text="Genera e invia richiamo via email" ImageUrl="~/images/master/email.png" SingoloClickContainer="ul_Bottoni" /></li>
                <li></li>
                <li><Gec:GeLinkButton ID="cmd_EliminaInfrazione" runat="server" Text="Elimina Infrazione" ImageUrl="~/images/master/bottoni/Elimina.png" SingoloClickContainer="ul_Bottoni" OnClientClick="confirm('Confermi di voler eliminare la pratica di infrazione?')" /></li>
            </ul>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmd_stampa" />
        </Triggers>
    </asp:UpdatePanel>                                     
</Gec:GeSezione>
    

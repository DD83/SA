<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="Disclaimer.aspx.vb" Inherits="SAWeb.Disclaimer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">

<Gec:GePannello runat="server" ID="pnl_Ricerca" Titolo="DISCLAIMER" StileCentrale="true">

    <asp:UpdatePanel runat="server" ID="upd1">
        <ContentTemplate>
            <br />
            <br />
            <div style="font-size:14px;font-weight:bold">
            Termini e condizioni di utilizzo del sito
                </div>
            <br />

    <Gec:GeTextBox runat="server" ID="txt_Disclaimer" ReadOnly="true" TextMode="MultiLine" Columns="180" Rows="28" >L'accesso, la consultazione e l'utilizzo delle pagine del presente sito web (di seguito il "Sito") di Sicurezza e Ambiente S.p.A (di seguito "S.A.") comportano l'accettazione, da parte dell'utente (di seguito l'"Utente"), del contenuto del presente Disclaimer.
 
I contenuti del presente Sito - comprensivi di dati, notizie, informazioni, immagini, grafici, disegni, marchi e nomi a dominio - sono di proprietà di S.A., se non diversamente indicato, coperti da copyright e dalla normativa in materia di proprietà industriale.
 
All'Utente non è concessa alcuna licenza né diritto d'uso e pertanto non è consentito registrare tali contenuti - in tutto o in parte - su alcun tipo di supporto, riprodurli, copiarli, pubblicarli e utilizzarli a scopo commerciale senza preventiva autorizzazione scritta di S.A., salva la possibilità di farne copia per uso esclusivamente personale.
 
Le informazioni contenute nel Sito sono prodotte da fonti interne al Gruppo S.A., se non diversamente indicato. S.A. ha la facoltà di modificare, in qualsiasi momento, e a propria discrezione i contenuti e le modalità funzionali ed operative del Sito, senza alcun preavviso.
 
S.A. cura che le informazioni contenute nel Sito rispondano a requisiti di attendibilità, correttezza, accuratezza, completezza e attualità. In ogni caso, S.A. non assume e pertanto declina ogni e qualsiasi responsabilità per eventuali errori, inesattezze, mancanze ed omissioni rinvenibili nei contenuti pubblicati, derivino esse da errori materiali o refusi di stampa, imputazione dati, formattazione o scansionamento. Le medesime considerazioni valgono anche per i contenuti, accolti nel sito, prodotti da società terze cui S.A. si affida.
 
S.A. non è in alcun modo responsabile del contenuto di qualsiasi altro sito web tramite il quale - attraverso un hyperlink - l'Utente abbia raggiunto il Sito e di quello dei siti web accessibili - via hyperlink - dal Sito medesimo, né per eventuali perdite o danni subiti dall'Utente per qualsiasi ragione in conseguenza dell'accesso da parte del medesimo a siti web cui il Sito sia collegato tramite hyperlink.
 
S.A. non è inoltre responsabile della mancata fruizione del Sito, del ritardo nell'aggiornamento delle relative informazioni, nè per i danni derivanti da eventuali interruzioni, sospensioni, ritardi o anomalie nel collegamento al Sito dipendenti dalla fornitura di energia elettrica o dal servizio telefonico o da cattivo funzionamento della rete Internet oppure da ogni altra causa non dipendente da S.A..
 
S.A. e le Strutture Tecniche dallo stesso delegate, proteggono il Sistema Informatico della società contro il rischio di intrusione e dell'azione di programmi diretti a danneggiare o ad interromperne il funzionamento, mediante l'adozione di idonei strumenti elettronici e sistemi antivirus. E' comunque esclusiva responsabilità dell'Utente dotare i propri strumenti elettronici utilizzati per la navigazione nella rete Internet, di programmi e sistemi finalizzati a garantirne una navigazione sicura nelle reti telematiche ed un'adeguata protezione da virus e da altri programmi dannosi.</Gec:GeTextBox>
            <br />
            <br />
            <span style="text-align:left">
            <Gec:GeLinkButton Font-Size="14px" Font-Underline="true" Font-Bold="true" SolaLettura="true"  runat="server" ID="cmd_Prosegui" Text="" ImageUrl="~/images/Soft/lock.png" />
                <Gec:GeCheckBox runat="server" ID="chk_Accetto" Text="Accetto i termini e le condizioni di utilizzo" AutoPostback="true" />
                </span>
        </ContentTemplate>
       </asp:UpdatePanel>

    </Gec:GePannello>

</asp:Content>

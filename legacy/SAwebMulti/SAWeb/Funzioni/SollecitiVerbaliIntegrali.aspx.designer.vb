'------------------------------------------------------------------------------
' <generato automaticamente>
'     Codice generato da uno strumento.
'
'     Le modifiche a questo file possono causare un comportamento non corretto e verranno perse se
'     il codice viene rigenerato. 
' </generato automaticamente>
'------------------------------------------------------------------------------

Option Strict On
Option Explicit On


Partial Public Class SollecitiVerbaliIntegrali

    '''<summary>
    '''Controllo pnl_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents pnl_Ricerca As Global.SAControl.Componenti.GePannello

    '''<summary>
    '''Controllo sez_criteri.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents sez_criteri As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo getxt_DataSinistroDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_DataSinistroDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_DataSinistroAL.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_DataSinistroAL As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_Regione.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_Regione As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_Provincia.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_Provincia As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_Comune.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_Comune As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo ddl_StatoProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_StatoProforma As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo chk_NonFatturate.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents chk_NonFatturate As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo ddl_TipoFornitore.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_TipoFornitore As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo getxt_Verbalizzante.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_Verbalizzante As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo Chk_RespCivile.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Chk_RespCivile As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo Chk_NoRespCivile.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Chk_NoRespCivile As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo Chk_Infragruppo.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Chk_Infragruppo As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo up_Comandi.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents up_Comandi As Global.System.Web.UI.UpdatePanel

    '''<summary>
    '''Controllo GeSezioneComandi.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents GeSezioneComandi As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo cmd_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents cmd_Ricerca As Global.SAControl.Controlli.GeLinkButton

    '''<summary>
    '''Controllo cmd_stampa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents cmd_stampa As Global.SAControl.Controlli.GeLinkButton

    '''<summary>
    '''Controllo Sez_Lista.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Sez_Lista As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo Up_Pnl.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Up_Pnl As Global.System.Web.UI.UpdatePanel

    '''<summary>
    '''Controllo lbl_messaggio.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_messaggio As Global.System.Web.UI.WebControls.Label

    '''<summary>
    '''Controllo Accordion_RichiestaVerbali.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Accordion_RichiestaVerbali As Global.AjaxControlToolkit.Accordion
End Class

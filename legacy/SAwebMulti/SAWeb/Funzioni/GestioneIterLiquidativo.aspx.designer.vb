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


Partial Public Class GestioneIterLiquidativo

    '''<summary>
    '''Controllo pnl_DatiProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents pnl_DatiProforma As Global.SAControl.Componenti.GePannello

    '''<summary>
    '''Controllo up_generale.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents up_generale As Global.System.Web.UI.UpdatePanel

    '''<summary>
    '''Controllo GeSezione3.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents GeSezione3 As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo lbl_NumeroPratica.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_NumeroPratica As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_DataSinistro.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_DataSinistro As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_costoPratica.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_costoPratica As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_DataAcquisizioneVerbale.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_DataAcquisizioneVerbale As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_NumeroProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_NumeroProforma As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_DataProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_DataProforma As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_importoProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_importoProforma As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_StatoProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_StatoProforma As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_Totale.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_Totale As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo Rp_Liquidazioni.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Rp_Liquidazioni As Global.System.Web.UI.WebControls.Repeater

    '''<summary>
    '''Controllo lbl_comune.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_comune As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo lbl_Indirizzo.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_Indirizzo As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo TR_iter.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents TR_iter As Global.System.Web.UI.HtmlControls.HtmlTableRow

    '''<summary>
    '''Controllo GeSezione1.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents GeSezione1 As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo rp_Veicoli.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents rp_Veicoli As Global.System.Web.UI.WebControls.Repeater

    '''<summary>
    '''Controllo FascicoloAllegati.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents FascicoloAllegati As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo gv_ListaAllegati.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents gv_ListaAllegati As Global.SAControl.Controlli.GeGridView

    '''<summary>
    '''Controllo pnl_Popup.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents pnl_Popup As Global.System.Web.UI.WebControls.Panel
End Class

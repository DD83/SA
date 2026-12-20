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


Partial Public Class RicercaPraticheEnteGestore

    '''<summary>
    '''Controllo pnl_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents pnl_Ricerca As Global.SAControl.Componenti.GePannello

    '''<summary>
    '''Controllo RepeaterContainer.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents RepeaterContainer As Global.System.Web.UI.UpdatePanel

    '''<summary>
    '''Controllo Sez_Pulsanti.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Sez_Pulsanti As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo geaddl_StatoPratica.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents geaddl_StatoPratica As Global.SAControl.Controlli.GeDropDownList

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
    '''Controllo getxt_DataChiusuraDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_DataChiusuraDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_DataChiusuraAl.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_DataChiusuraAl As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_regione.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_regione As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_provincia.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_provincia As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_comune.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_comune As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_circoscrizione.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_circoscrizione As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_gestore.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_gestore As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo hf_IDEnte.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents hf_IDEnte As Global.SAControl.Controlli.GeHidden

    '''<summary>
    '''Controllo chk_ConVeicoli.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents chk_ConVeicoli As Global.SAControl.Controlli.GeSiNoForse

    '''<summary>
    '''Controllo txt_targa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_targa As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_telaio.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_telaio As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo chk_SIC.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents chk_SIC As Global.SAControl.Controlli.GeSiNoForse

    '''<summary>
    '''Controllo geabtn_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents geabtn_Ricerca As Global.SAControl.Controlli.GeLinkButton

    '''<summary>
    '''Controllo btn_fake.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents btn_fake As Global.System.Web.UI.WebControls.Button

    '''<summary>
    '''Controllo GeSezione1.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents GeSezione1 As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo tbl_testa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents tbl_testa As Global.System.Web.UI.HtmlControls.HtmlTable

    '''<summary>
    '''Controllo lbl_msg.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_msg As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo link_export.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents link_export As Global.SAControl.Controlli.GeHyperLink

    '''<summary>
    '''Controllo rp_Pratica.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents rp_Pratica As Global.System.Web.UI.WebControls.Repeater
End Class

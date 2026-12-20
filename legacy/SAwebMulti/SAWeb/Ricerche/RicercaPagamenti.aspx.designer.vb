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


Partial Public Class RicercaPagamenti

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
    '''Controllo Sez_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Sez_Ricerca As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo rbl_TipoFornitore.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents rbl_TipoFornitore As Global.SAControl.Controlli.GeRadioButtonList

    '''<summary>
    '''Controllo txt_numeroPagamento.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_numeroPagamento As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo ddl_StatoPagamento.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_StatoPagamento As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo txt_DallaData.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DallaData As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_AllaData.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_AllaData As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_RiferimentoDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_RiferimentoDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_RiferimentoAl.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_RiferimentoAl As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo getxt_Nominativo.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents getxt_Nominativo As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_NumeroPratica.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_NumeroPratica As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataSinistroDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataSinistroDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataSinistroAL.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataSinistroAL As Global.SAControl.Controlli.GeTextBox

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
    '''Controllo rp_Pagamenti.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents rp_Pagamenti As Global.System.Web.UI.WebControls.Repeater
End Class

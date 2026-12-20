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


Partial Public Class ListeProforme

    '''<summary>
    '''Controllo pnl_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents pnl_Ricerca As Global.SAControl.Componenti.GePannello

    '''<summary>
    '''Controllo Sez_criteri.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Sez_criteri As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo up_ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents up_ricerca As Global.System.Web.UI.UpdatePanel

    '''<summary>
    '''Controllo txt_NumeroProforma.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_NumeroProforma As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataProformaDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataProformaDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataProformaAl.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataProformaAl As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_targa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_targa As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataSinistroDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataSinistroDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataSinistroAl.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataSinistroAl As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_Sinistro.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_Sinistro As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo AUT_Regione.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents AUT_Regione As Global.SAWeb.Componenti.GeAutoCompleter

    '''<summary>
    '''Controllo AUT_Comune.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents AUT_Comune As Global.SAWeb.Componenti.GeAutoCompleter

    '''<summary>
    '''Controllo ddl_CodiciAnia.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_CodiciAnia As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo ddl_assicurazione.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_assicurazione As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo chk_sinistriAperti.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents chk_sinistriAperti As Global.SAControl.Controlli.GeSiNoForse

    '''<summary>
    '''Controllo ddl_DettagliCausali.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_DettagliCausali As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo chk_sinistriLavorati.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents chk_sinistriLavorati As Global.SAControl.Controlli.GeSiNoForse

    '''<summary>
    '''Controllo Chk_SoloPari.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Chk_SoloPari As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo Chk_SoloDispari.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Chk_SoloDispari As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo Chk_SoloChiusi.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Chk_SoloChiusi As Global.SAControl.Controlli.GeCheckBox

    '''<summary>
    '''Controllo cmd_Ricerca.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents cmd_Ricerca As Global.SAControl.Controlli.GeLinkButton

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
    '''Controllo Accordion_Liste.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents Accordion_Liste As Global.AjaxControlToolkit.Accordion

    '''<summary>
    '''Controllo cmd_exportSuExcel.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents cmd_exportSuExcel As Global.SAControl.Controlli.GeLinkButton

    '''<summary>
    '''Controllo grm_file.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents grm_file As Global.SAWeb.Componenti.GeRisorsaManager
End Class

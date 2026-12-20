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


Partial Public Class MonitorSpedizioni

    '''<summary>
    '''Controllo pnl_Spedizioni.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents pnl_Spedizioni As Global.SAControl.Componenti.GePannello

    '''<summary>
    '''Controllo sez_Filtri.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents sez_Filtri As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo ddl_TipoInvio.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents ddl_TipoInvio As Global.SAControl.Controlli.GeDropDownList

    '''<summary>
    '''Controllo chk_Spedito.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents chk_Spedito As Global.SAControl.Controlli.GeSiNoForse

    '''<summary>
    '''Controllo txt_Oggetto.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_Oggetto As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_destinatario.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_destinatario As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_dataCreazioneDal.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_dataCreazioneDal As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_dataCreazioneAl.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_dataCreazioneAl As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataInvioCityDa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataInvioCityDa As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataInvioCityA.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataInvioCityA As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataElabCityDa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataElabCityDa As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataElabCityA.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataElabCityA As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataPostCityDa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataPostCityDa As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataPostCityA.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataPostCityA As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataConsCityDa.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataConsCityDa As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo txt_DataConsCityA.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents txt_DataConsCityA As Global.SAControl.Controlli.GeTextBox

    '''<summary>
    '''Controllo up_Spedizioni.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents up_Spedizioni As Global.System.Web.UI.UpdatePanel

    '''<summary>
    '''Controllo cmd_mostra.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents cmd_mostra As Global.SAControl.Controlli.GeLinkButton

    '''<summary>
    '''Controllo link_export.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents link_export As Global.SAControl.Controlli.GeHyperLink

    '''<summary>
    '''Controllo sez_GridView.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents sez_GridView As Global.SAControl.Componenti.GeSezione

    '''<summary>
    '''Controllo lbl_Msg.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents lbl_Msg As Global.SAControl.Controlli.GeLabel

    '''<summary>
    '''Controllo gv_Spedizioni.
    '''</summary>
    '''<remarks>
    '''Campo generato automaticamente.
    '''Per la modifica, spostare la dichiarazione di campo dal file di progettazione al file code-behind.
    '''</remarks>
    Protected WithEvents gv_Spedizioni As Global.SAControl.Controlli.GeGridView
End Class

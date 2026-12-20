Imports System.Web.UI
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Imports Microsoft.Reporting.WinForms

Namespace Controller.Supporto
    Public Class LoggerController
#Region "Interfaccia IOggetto"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Logger As Logger) As Logger
            Dim _StrSql As StringBuilder
            If _Logger.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM LogConsultazioni where IDLog =" & _Logger.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Logger.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Logger = LoggerController.Inserisci(DM, _Logger)
            End If
            Return _Logger
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Logger As Logger) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Logger As Logger) As Logger
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM LogConsultazioni where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Logger.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Logger.ID = Integer.Parse(DM.ExScalarSql("select @@identity"))
            End If
            Return _Logger
        End Function
#End Region
    End Class
End Namespace

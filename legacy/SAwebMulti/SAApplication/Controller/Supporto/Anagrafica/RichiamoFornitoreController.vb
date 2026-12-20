Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports System.Configuration

Namespace Controller.Supporto.Anagrafica

    Public Class RichiamoFornitoreController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RichiamoFornitore As RichiamoFornitore) As RichiamoFornitore
            Dim _StrSql As StringBuilder
            If _RichiamoFornitore.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriRichiami Where IDCollegamentoFornitoreRichiamo=" & _RichiamoFornitore.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _RichiamoFornitore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _RichiamoFornitore = Inserisci(DM, _RichiamoFornitore)
            End If
            Return _RichiamoFornitore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _RichiamoFornitore As RichiamoFornitore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _RichiamoFornitore As RichiamoFornitore) As RichiamoFornitore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _RichiamoFornitore.IdUtenteCreazione.HasValue Then _RichiamoFornitore.IdUtenteCreazione = _RichiamoFornitore.IDUtente
                If Not _RichiamoFornitore.DataCreazione.HasValue Then _RichiamoFornitore.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriRichiami Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _RichiamoFornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _RichiamoFornitore.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _RichiamoFornitore
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetRichiamiFornitore(ByVal IDFornitore As Integer?) As List(Of RichiamoFornitore)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("select * from CollegamentiFornitoriRichiami fr")
            _StrSql.Append(" Inner JOIN TipiRichiami  tr ON fr.IDTipoRichiamo=tr.IDTipoRichiamo")
            If IDFornitore.HasValue Then _StrSql.Append(" and fr.IdFornitore=" & IDFornitore.ToString)


            Return RichiamoFornitoreController.GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of RichiamoFornitore)
            Dim _RichiamiFornitore As New List(Of RichiamoFornitore)
            Dim _RichiamoFornitore As RichiamoFornitore
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _RichiamoFornitore = New RichiamoFornitore
                    _RichiamoFornitore.GetOggetto(DR)
                    _RichiamoFornitore.TipoRichiamo.GetOggetto(DR)
                    _RichiamiFornitore.Add(_RichiamoFornitore)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _RichiamiFornitore
        End Function


#End Region

    End Class
End Namespace

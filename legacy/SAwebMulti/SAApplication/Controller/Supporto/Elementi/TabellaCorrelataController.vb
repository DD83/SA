Imports System.Text
Imports SAApplication.Oggetti.Supporto.Elementi
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Elementi
    Public Class TabellaCorrelataController
#Region "GetOggetto"
        Public Shared Function GetOggetto(ByVal IdUtente As Integer?, ByVal IDTabellaCorrelata As Integer?) As TabellaCorrelata
            Dim DM As New DataManager
            Dim _TabellaCorrelata As TabellaCorrelata = Nothing
            Try
                _TabellaCorrelata = TabellaCorrelataController.GetOggetto(DM, IdUtente, IDTabellaCorrelata)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TabellaCorrelata
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDTabellaCorrelata As Integer?) As TabellaCorrelata
            Dim _StrSql As StringBuilder
            Dim _TabellaCorrelata As TabellaCorrelata = Nothing
            Try
                _TabellaCorrelata = New TabellaCorrelata
                _TabellaCorrelata.IdUtente = IdUtente
                _TabellaCorrelata.ID = IDTabellaCorrelata
                _StrSql = New StringBuilder
                _StrSql.Append(" select *")
                _StrSql.Append(" from")
                _StrSql.Append(" TabelleCorrelate")
                _StrSql.Append(" Where IDTabellaCorrelata=" & IDTabellaCorrelata.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _TabellaCorrelata.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("TabellaCorrelata non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _TabellaCorrelata
        End Function
#End Region

#Region "Interfaccia IOggetto"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _TabellaCorrelata As TabellaCorrelata) As TabellaCorrelata

            Dim _StrSql As New StringBuilder
            If Not GestioneOgetti.NothingOrMinValue(_TabellaCorrelata.ID) AndAlso _TabellaCorrelata.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM TabelleCorrelate WHERE IDTabellaCorrelata=" & _TabellaCorrelata.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _TabellaCorrelata.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)

                    End If
                End If
            Else
                _TabellaCorrelata = TabellaCorrelataController.Inserisci(DM, _TabellaCorrelata)
            End If

            Return _TabellaCorrelata

        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _TabellaCorrelata As TabellaCorrelata) As Boolean
            _TabellaCorrelata.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _TabellaCorrelata = TabellaCorrelataController.Aggiorna(DM, _TabellaCorrelata)
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _TabellaCorrelata As TabellaCorrelata) As TabellaCorrelata
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _TabellaCorrelata.IdUtenteCreazione.HasValue Then _TabellaCorrelata.IdUtenteCreazione = _TabellaCorrelata.IdUtente
                If Not _TabellaCorrelata.DataCreazione.HasValue Then _TabellaCorrelata.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM TabelleCorrelate WHERE 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _TabellaCorrelata.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _TabellaCorrelata.ID = CInt(DM.ExScalarSql("select @@identity"))


            End If
            Return _TabellaCorrelata
        End Function
#End Region
#Region "Liste"
        Public Shared Function getListaTabelleCorrelate(ByVal IDCommittente As Integer, ByVal Codice As String) As List(Of TabellaCorrelata)
            Dim DM As New DataManager
            Dim listaDatiCatastali As List(Of TabellaCorrelata) = Nothing
            Try
                listaDatiCatastali = getListaTabelleCorrelate(DM, IDCommittente, Codice)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return listaDatiCatastali
        End Function
        Public Shared Function getListaTabelleCorrelate(ByVal DM As DataManager, ByVal IDCommittente As Integer, ByVal Codice As String) As List(Of TabellaCorrelata)
            Dim listaDatiCatastali As List(Of TabellaCorrelata) = Nothing
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT * FROM TabelleCorrelate Where CodiceTabellaCorrelata='" & Codice & "' AND (IDCommittente is null or IDCommittente=" & IDCommittente & ")")
            listaDatiCatastali = GetLista(DM, _StrSql.ToString)
            Return listaDatiCatastali
        End Function
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of TabellaCorrelata)
            Dim listaDatiCatastali As New List(Of TabellaCorrelata)
            Dim _TabellaCorrelata As TabellaCorrelata

            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                _TabellaCorrelata = New TabellaCorrelata
                _TabellaCorrelata.GetOggetto(DR)
                listaDatiCatastali.Add(_TabellaCorrelata)
            Next

            Return listaDatiCatastali
        End Function
#End Region
    End Class
End Namespace

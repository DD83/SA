Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto.Anagrafica.BonificoFornitore
Imports System.Data.SqlClient

Namespace Controller.Supporto.Anagrafica

    Public Class BonificoFornitoreController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _BonificoFornitore As BonificoFornitore) As BonificoFornitore
            Dim _StrSql As StringBuilder
            If _BonificoFornitore.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM BonificiFornitori Where IDBonificoFornitore=" & _BonificoFornitore.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _BonificoFornitore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _BonificoFornitore = Inserisci(DM, _BonificoFornitore)
            End If
            Return _BonificoFornitore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _BonificoFornitore As BonificoFornitore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _BonificoFornitore As BonificoFornitore) As BonificoFornitore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _BonificoFornitore.IdUtenteCreazione.HasValue Then _BonificoFornitore.IdUtenteCreazione = _BonificoFornitore.IDUtente
                If Not _BonificoFornitore.DataCreazione.HasValue Then _BonificoFornitore.DataCreazione = Now

                _StrSql = New StringBuilder("SELECT * FROM BonificiFornitori Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _BonificoFornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _BonificoFornitore.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _BonificoFornitore
        End Function

        Public Shared Function getOggetto(ByVal _IDBonificoFornitore As Integer?) As BonificoFornitore
            Dim DM As New DataManager
            Dim _BonificoFornitore As BonificoFornitore = Nothing
            Try
                _BonificoFornitore = getOggetto(DM, _IDBonificoFornitore)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _BonificoFornitore
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDBonificoFornitore As Integer?) As BonificoFornitore
            Dim _StrSql As StringBuilder
            Dim _BonificoFornitore As BonificoFornitore
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM BonificiFornitori  with(nolock) Where IDBonificoFornitore=" & _IDBonificoFornitore)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _BonificoFornitore = New BonificoFornitore
                    _BonificoFornitore.GetOggetto(DT.Rows(0))
                    _BonificoFornitore.Fornitore = FornitoreController.getOggetto(_BonificoFornitore.Fornitore.ID)
                Else
                    Throw New GretaEasyEccezione("Oggetto non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _BonificoFornitore
        End Function
#End Region
#Region "Shared"
        Public Shared Function GetBonificiFornitore(ByVal DallaData As Date, AllaData As Date, Contabilizzati As Boolean) As List(Of BonificoFornitore)
            Dim _RichiamiFornitore As New List(Of BonificoFornitore)
            Dim DM As New DataManager()
            Try
                Dim par As New List(Of SqlParameter)
                par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))
                par.Add(New SqlClient.SqlParameter("@Contabilizzati", Contabilizzati.ToBit))

                Dim dt As DataTable = DM.GetDataTableByProcedure("up_GetBonificiFornitori", par, 300)
                _RichiamiFornitore = GetLista(DM, dt)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _RichiamiFornitore
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of BonificoFornitore)
            Dim _RichiamiFornitore As New List(Of BonificoFornitore)

            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                _RichiamiFornitore = GetLista(DM, DT)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _RichiamiFornitore
        End Function
        Private Shared Function GetLista(dm As DataManager, ByVal dt As DataTable) As List(Of BonificoFornitore)
            Dim _RichiamiFornitore As New List(Of BonificoFornitore)
            Dim _BonificoFornitore As BonificoFornitore
            For Each DR As DataRow In dt.Rows
                _BonificoFornitore = New BonificoFornitore
                _BonificoFornitore.GetOggetto(DR)
                _BonificoFornitore.Fornitore = FornitoreController.getOggetto(_BonificoFornitore.Fornitore.ID)
                _RichiamiFornitore.Add(_BonificoFornitore)
            Next
            Return _RichiamiFornitore
        End Function


#End Region

    End Class
End Namespace

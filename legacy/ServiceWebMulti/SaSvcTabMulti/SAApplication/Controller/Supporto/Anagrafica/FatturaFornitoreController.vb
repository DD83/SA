Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica

Namespace Controller.Supporto.Anagrafica

    Public Class FatturaFornitoreController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDFatturaFornitore As Integer?) As FatturaFornitore
            Dim _FatturaFornitore As FatturaFornitore = Nothing
            Dim Dm As New DataManager
            Try
                _FatturaFornitore = getOggetto(Dm, IDFatturaFornitore)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _FatturaFornitore
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDFatturaFornitore As Integer?) As FatturaFornitore
            Dim _StrSql As StringBuilder
            Dim _FatturaFornitore As FatturaFornitore = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.* ")
                _StrSql.Append(" from FattureFornitori m")
                _StrSql.Append(" Where IDFatturaFornitore=" & IDFatturaFornitore.ToString)

                _FatturaFornitore = New FatturaFornitore
                _FatturaFornitore.ID = IDFatturaFornitore
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _FatturaFornitore.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("FatturaFornitore non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _FatturaFornitore
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _FatturaFornitore As FatturaFornitore) As FatturaFornitore
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _FatturaFornitore.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM FattureFornitori Where IDFatturaFornitore=" & _FatturaFornitore.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _FatturaFornitore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _FatturaFornitore = Inserisci(DM, _FatturaFornitore)
                End If
            End If
            Return _FatturaFornitore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _FatturaFornitore As FatturaFornitore) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _FatturaFornitore As FatturaFornitore) As FatturaFornitore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _FatturaFornitore.IdUtenteCreazione.HasValue Then _FatturaFornitore.IdUtenteCreazione = _FatturaFornitore.IdUtente
                If Not _FatturaFornitore.DataCreazione.HasValue Then _FatturaFornitore.DataCreazione = Now

                _StrSql = New StringBuilder("SELECT * FROM FattureFornitori Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _FatturaFornitore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _FatturaFornitore.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _FatturaFornitore
        End Function

#End Region


    End Class
End Namespace
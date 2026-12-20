Imports SAApplication.Eccezioni
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Controller.Supporto
    Public Class SezioneController


#Region "Metodi Ereditati"
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Sezione As Sezione) As Boolean
            Return False
        End Function

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Sezione As Sezione) As Sezione
            Dim _StrSql As StringBuilder
            If _Sezione.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM SezioniDocumenti Where IDSezioneDocumento=" & _Sezione.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Sezione.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Sezione = Inserisci(DM, _Sezione)
            End If
            Return _Sezione
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Sezione As Sezione) As Sezione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM SezioniDocumenti Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Sezione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Sezione.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Sezione
        End Function
#End Region

#Region "Metodi Shared"
        Public Shared Function GetSezioniDocumento(ByVal IDDocumento As Integer?) As List(Of Sezione)
            Dim DM As New DataManager
            Dim _ListSezioni As New List(Of Sezione)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder
                _StrSql.Append("SELECT * FROM SezioniDocumenti Where IDDocumento = " & IDDocumento & " AND DataCancellazione is null")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Sezione As New Sezione
                    _Sezione.GetOggetto(DR)
                    _ListSezioni.Add(_Sezione)
                Next
            Catch
            Finally
                DM.Dispose()
            End Try
            Return _ListSezioni
        End Function

        Public Shared Function GetSezioniDocumento(ByVal IDDocumento As Integer?, ByVal IDPasso As Integer?) As List(Of Sezione)

            Dim DM As New DataManager
            Dim _ListSezioni As New List(Of Sezione)
            Dim _StrSql As StringBuilder

            Try
                _StrSql = New StringBuilder

                _StrSql.Append(" SELECT SD.IDSezioneDocumento ")
                _StrSql.Append(" ,IDDocumento ")
                _StrSql.Append(" ,CodSezione ")
                _StrSql.Append(" ,Descrizione ")
                _StrSql.Append(" ,DataCancellazione ")
                _StrSql.Append(" ,isnull(Visualizza,0) as Visualizza ")
                _StrSql.Append(" ,isnull(Modifica,0) as Modifica ")
                _StrSql.Append(" ,isnull(Obbligatorio,0) as Obbligatorio  ")
                _StrSql.Append(" FROM SezioniDocumenti SD  ")
                _StrSql.Append(" left outer JOIN AutorizzazioniSezioniDocumentiStep ASD  	ON SD.IDSezioneDocumento=ASD.IDSezioneDocumento AND ASD.IDStep=" & IDPasso.ToString)
                _StrSql.Append(" Where IDDocumento =" & IDDocumento.ToString & " AND SD.DataCancellazione is null")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Sezione As New Sezione
                    _Sezione.GetOggetto(DR)
                    Dim _Sicurezza As New Sicurezza
                    _Sicurezza.GetOggetto(DR)
                    _Sezione.Sicurezza = _Sicurezza
                    _ListSezioni.Add(_Sezione)
                Next
            Catch
            Finally
                DM.Dispose()
            End Try
            Return _ListSezioni
        End Function
        Public Shared Function GetSezioniAutorizzazioniDocumento(ByVal IDDocumento As Integer?, ByVal IDUtente As Integer?) As List(Of Sezione)
            Dim DM As New DataManager
            Dim _ListSezioni As New List(Of Sezione)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder

                _StrSql.Append(" SELECT ")
                _StrSql.Append(" SD.IDSezioneDocumento,")
                _StrSql.Append(" IDDocumento,")
                _StrSql.Append(" CodSezione,")
                _StrSql.Append(" Descrizione,")
                _StrSql.Append(" convert(bit,max(convert(integer,ASD.Visualizza))) as Visualizza,")
                _StrSql.Append(" convert(bit,max(convert(integer,ASD.Modifica))) as Modifica,")
                _StrSql.Append(" convert(bit,max(convert(integer,ASD.Obbligatorio))) as Obbligatorio")
                _StrSql.Append(" FROM SezioniDocumenti SD ")
                _StrSql.Append(" LEFT OUTER JOIN(Select ASD.* from AutorizzazioniSezioniDocumenti ASD 	")
                _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti AD 	ON ASD.IDAutorizzazioneDocumento=AD.IDAutorizzazioneDocumento ")
                _StrSql.Append(" inner JOIN ")
                _StrSql.Append(" (")
                _StrSql.Append(" select IDRuoloOrganizzativo")
                _StrSql.Append(" from ")
                _StrSql.Append(" RuoliOrganizzativi_Utenti ROU ")
                _StrSql.Append(" where idutente=" & IDUtente.ToString)
                _StrSql.Append(" union ")
                _StrSql.Append(" Select IDRuoloOrganizzativo ")
                _StrSql.Append(" from RuoliOrganizzativi_Ruoli ROR  ")
                _StrSql.Append(" inner JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & IDUtente.ToString)
                _StrSql.Append(" ) RO on AD.IDRuoloOrganizzativo=RO.IDRuoloOrganizzativo")
                _StrSql.Append(" ) ASD ON SD.IDSezioneDocumento=ASD.IDSezioneDocumento ")
                _StrSql.Append(" Where IDDocumento =" & IDDocumento.ToString & " AND SD.DataCancellazione is null")
                _StrSql.Append(" group by")
                _StrSql.Append(" SD.IDSezioneDocumento,")
                _StrSql.Append(" IDDocumento,")
                _StrSql.Append(" CodSezione,")
                _StrSql.Append(" Descrizione")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Sezione As New Sezione
                    _Sezione.GetOggetto(DR)
                    Dim _Sicurezza As New Sicurezza
                    _Sicurezza.GetOggetto(DR)
                    _Sezione.Sicurezza = _Sicurezza
                    _ListSezioni.Add(_Sezione)
                Next
            Catch
            Finally
                DM.Dispose()
            End Try
            Return _ListSezioni
        End Function
        Public Shared Function GetSezioniRuoloOrganizzativoAutorizzazioniDocumento(ByVal IDDocumento As Integer?, ByVal IDRuoloOrganizzativo As Integer?) As List(Of Sezione)
            Dim DM As New DataManager
            Dim _ListSezioni As New List(Of Sezione)
            Dim _StrSql As StringBuilder
            Try
                _StrSql = New StringBuilder
                _StrSql.Append("  SELECT  SD.IDSezioneDocumento, IDDocumento, CodSezione, Descrizione, ")
                _StrSql.Append(" ASD.Visualizza, ASD.Modifica, ASD.Obbligatorio ")
                _StrSql.Append(" FROM SezioniDocumenti SD  ")
                _StrSql.Append(" LEFT OUTER JOIN ")
                _StrSql.Append(" (select ASD.* from ")
                _StrSql.Append(" AutorizzazioniSezioniDocumenti ASD  ")
                _StrSql.Append(" INNER JOIN  AutorizzazioniDocumenti AD 	ON ")
                _StrSql.Append(" ASD.IDAutorizzazioneDocumento=AD.IDAutorizzazioneDocumento AND AD.IDRuoloOrganizzativo=" & IDRuoloOrganizzativo & " ) ASD	ON ")
                _StrSql.Append(" SD.IDSezioneDocumento=ASD.IDSezioneDocumento ")
                _StrSql.Append(" Where IDDocumento =" & IDDocumento & "  AND SD.DataCancellazione is null order by CodSezione")
                
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    Dim _Sezione As New Sezione
                    _Sezione.GetOggetto(DR)
                    Dim _Sicurezza As New Sicurezza
                    _Sicurezza.GetOggetto(DR)
                    _Sezione.Sicurezza = _Sicurezza
                    _ListSezioni.Add(_Sezione)
                Next
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _ListSezioni
        End Function


#End Region

    End Class
End Namespace

Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti

Namespace Controller.Supporto.Anagrafica
    Public Class ChiamanteController
        Public Shared Function getOggetto(ByVal IdChiamante As Integer?) As Chiamante
            Dim Dm As New DataManager
            Dim _Chiamante As Chiamante = Nothing
            Try
                _Chiamante = getOggetto(Dm, IdChiamante)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try

            Return _Chiamante

        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDChiamante As Integer?) As Chiamante
            Dim _StrSql As StringBuilder
            Dim _Chiamante As Chiamante = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select ccd.*,tc.*,Nome,Cognome")
                _StrSql.Append(" from CollegamentiChiamantiDocumenti ccd")
                _StrSql.Append(" inner join TipiChiamanti tc on ccd.idTipoChiamante=tc.idTipoChiamante")
                _StrSql.Append(" inner join Utenti u on f.idutente=u.idutente")

                _StrSql.Append(" Where IDChiamante=" & IDChiamante.ToString)
                _StrSql.Append(" and ccd.DataCancellazione is null ")


                _Chiamante = New Chiamante
                _Chiamante.ID = IDChiamante
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Chiamante.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("Chiamante non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Chiamante
        End Function

        Public Shared Function getChiamanteDocumento(ByVal IdDatiDocumento As Integer?) As Chiamante
            Dim Dm As New DataManager
            Dim _Chiamante As Chiamante = Nothing
            Try
                _Chiamante = getOggetto(Dm, IdDatiDocumento)
            Catch ex As Exception
                Throw ex
            Finally
                Dm.Dispose()
            End Try

            Return _Chiamante

        End Function

        Public Shared Function getChiamanteDocumento(ByVal DM As DataManager, ByVal IdDatiDocumento As Integer?) As Chiamante
            Dim _StrSql As StringBuilder
            Dim _Chiamante As Chiamante = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select ccd.*,tc.*,ccd.Cognome,c.Comune as ComuneChiamante, c.IDComune as IDComuneChiamante")
                _StrSql.Append(" from CollegamentiChiamantiDocumenti ccd")
                _StrSql.Append(" inner join TipiChiamanti tc on ccd.idTipoChiamante=tc.idTipoChiamante")
                _StrSql.Append(" left outer join Comuni c on ccd.idcomune=c.idcomune")
                '_StrSql.Append(" left outer join TipiFornitori tf on ccd.idcomune=c.idcomune")

                _StrSql.Append(" Where IDDatiDocumento=" & IdDatiDocumento.ToString)
                _StrSql.Append(" and ccd.DataCancellazione is null ")


                _Chiamante = New Chiamante
                _Chiamante.IDDatiDocumento = IdDatiDocumento
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Chiamante.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("Chiamante non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Chiamante
        End Function


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Chiamante As Chiamante) As Chiamante
            Dim _StrSql As StringBuilder
            If _Chiamante.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiChiamantiDocumenti Where IDChiamante=" & _Chiamante.ID)


                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Chiamante.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)

                    End If

                End If
            Else
                _Chiamante = Inserisci(DM, _Chiamante)

            End If
            Return _Chiamante
        End Function


        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Chiamante As Chiamante) As Boolean
            Return True
        End Function
        Public Shared Function EliminaDaDocumento(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer, ByVal IDUtente As Integer) As Boolean
            DM.ExSql("UPDATE CollegamentiChiamantiDocumenti set DataCancellazione=dbo.PT_getdate(), IDUtenteCancellazione=" & IDUtente &
                     " Where IDDatiDocumento=" & IDDatiDocumento)
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Chiamante As Chiamante) As Chiamante


            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Chiamante.IdUtenteCreazione.HasValue Then _Chiamante.IdUtenteCreazione = _Chiamante.IDUtente
                If Not _Chiamante.DataCreazione.HasValue Then _Chiamante.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM CollegamentiChiamantiDocumenti  Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Chiamante.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Chiamante.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Chiamante
        End Function

    End Class
End Namespace

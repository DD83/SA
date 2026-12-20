Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text

Namespace Controller.Supporto
    Public Class StampaController
#Region "Interfaccia IOggetto"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Stampa As Stampa) As Stampa
            Dim _StrSql As StringBuilder
            If _Stampa.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    
                    _StrSql = New StringBuilder("SELECT * FROM StampeDocumenti  with(nolock) Where IDStampa=" & _Stampa.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Stampa.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
            _Stampa = Inserisci(DM, _Stampa)
            End If
            Return _Stampa
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Stampa As Stampa) As Boolean
            Return False
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Stampa As Stampa) As Stampa
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Stampa.IdUtenteCreazione.HasValue Then _Stampa.IdUtenteCreazione = _Stampa.IDUtente
                If Not _Stampa.DataCreazione.HasValue Then _Stampa.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM StampeDocumenti Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Stampa.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Stampa.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Stampa
        End Function


#End Region

        Public Shared Function getOggetto(ByVal _IDStampa As Integer?) As Stampa
            Dim DM As New DataManager()
            Dim _Stampa As Stampa = Nothing
            Try
                _Stampa = getOggetto(DM, _IDStampa)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Stampa
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDStampa As Integer?) As Stampa
            Dim _StrSql As StringBuilder
            Dim _Stampa As Stampa = Nothing
            If DM Is Nothing Then
                Throw New Eccezioni.GretaEasyEccezione("DataManager non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _Stampa = New Stampa
                _StrSql.Append("Select * from StampeDocumenti Where IDStampa=" & _IDStampa.ToString)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Stampa.GetOggetto(DR)
                Else
                    Throw New Eccezioni.GretaEasyEccezione("Stampa non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Stampa
        End Function

        Public Shared Function GetStampeDocumento(ByVal _IDDocumento As Integer) As List(Of Stampa)
            Dim DM As New DataManager()
            Dim _Stampe As List(Of Stampa) = Nothing
            Try
                _Stampe = GetStampeDocumento(_IDDocumento, DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Stampe
        End Function
        Public Shared Function GetStampeGenerateDocumento(ByVal _IDDatiDocumento As Integer) As List(Of Stampa)
            Dim DM As New DataManager()
            Dim _Stampe As List(Of Stampa) = Nothing
            Try
                _Stampe = GetStampeGenerateDocumento(_IDDatiDocumento, DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Stampe
        End Function
        Public Shared Function GetStampePasso(ByVal _IDPAsso As Integer) As List(Of Stampa)
            Dim DM As New DataManager()
            Dim _Stampe As List(Of Stampa) = Nothing
            Try
                _Stampe = GetStampePasso(_IDPAsso, DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Stampe
        End Function
        Public Shared Function GetStampeTraccia(ByVal _IDTraccia As Integer) As List(Of Stampa)
            Dim DM As New DataManager()
            Dim _Stampe As List(Of Stampa) = Nothing
            Try
                _Stampe = GetStampeTraccia(_IDTraccia, DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Stampe
        End Function
        Public Shared Function GetStampeGenerateTraccia(ByVal DM As DataManager, ByVal _IDTraccia As Integer) As List(Of Stampa)

            Dim _Stampe As List(Of Stampa) = Nothing
            _Stampe = GetStampeGenerateTraccia(_IDTraccia, DM)
            Return _Stampe
        End Function

        Public Shared Function GetStampeDocumento(ByVal _IDDocumento As Integer, ByVal DM As DataManager) As List(Of Stampa)
            Dim _StrSql As String = "SELECT * FROM StampeDocumenti  with(nolock) where IDDocumento=" & _IDDocumento & " order by idstampa"
            Return GetStampeDocumento(DM, _StrSql.ToString)
        End Function
        Public Shared Function GetStampeGenerateDocumento(ByVal _IDDatiDocumento As Integer, ByVal DM As DataManager) As List(Of Stampa)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select *")
            _StrSql.Append(" from")
            _StrSql.Append(" StampeDocumenti SD with(nolock) ")
            _StrSql.Append(" INNER JOIN Documenti D  with(nolock) ON SD.IDDocumento=D.IDDocumento")
            _StrSql.Append(" INNER JOIN DatiDocumenti DD  with(nolock) ON D.IDDocumento=DD.IDDocumento")
            _StrSql.Append(" INNER JOIN VistaRisorseImmagini RI on convert(varchar(50),SD.IDStampa)=RI.Chiave3 AND  D.IDCommittente=RI.Chiave1")
            _StrSql.Append("  AND RI.Chiave2=CAST(DD.IDDatiDocumento as Varchar(20)) AND RI.Chiave4='pdf'")
            _StrSql.Append(" where")
            _StrSql.Append(" DD.IDDatiDocumento=" & _IDDatiDocumento)

            Return GetStampeDocumento(DM, _StrSql.ToString)
        End Function
        Public Shared Function GetStampePasso(ByVal _IDPasso As Integer, ByVal DM As DataManager) As List(Of Stampa)
            Dim _StrSql As String = "SELECT *  FROM StampeSteps SS with(nolock) " & _
            " INNER JOIN StampeDocumenti SD  with(nolock) ON SS.IDStampa=SD.IDStampa where IDStep=" & _IDPasso
            Return GetStampeDocumento(DM, _StrSql.ToString)
        End Function
        Public Shared Function GetStampeTraccia(ByVal _IDTraccia As Integer, ByVal DM As DataManager) As List(Of Stampa)
            Dim _StrSql As String = "SELECT *,D.IDCommittente,'pdf' as Chiave4 FROM StampeSteps SS with(nolock) " & _
            " INNER JOIN StampeDocumenti SD  with(nolock) ON SS.IDStampa=SD.IDStampa" & _
            " INNER JOIN Nastro N  with(nolock) ON SS.IDStep=N.IDStep " & _
            " INNER JOIN Documenti D  with(nolock) ON SD.IDDocumento=D.IDDocumento where N.IDNastro=" & _IDTraccia
            Return GetStampeDocumento(DM, _StrSql.ToString)
        End Function

        Public Shared Function GetStampeGenerateTraccia(ByVal _IDTraccia As Integer, ByVal DM As DataManager) As List(Of Stampa)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select *")
            _StrSql.Append(" from")
            _StrSql.Append(" StampeDocumenti SD with(nolock) ")
            _StrSql.Append(" INNER JOIN StampeSteps SS  with(nolock) ON SD.IDStampa=SS.IDStampa")
            _StrSql.Append(" INNER JOIN Nastro N  with(nolock) ON SS.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN Documenti D  with(nolock) ON SD.IDDocumento=D.IDDocumento")
            _StrSql.Append(" INNER JOIN VistaRisorseImmagini RI on SD.IDStampa=RI.Chiave3 AND D.IDCommittente=RI.Chiave1")
            _StrSql.Append(" 												 AND RI.Chiave2=CAST(N.IDDatiDocumento as Varchar(20)) AND RI.Chiave4='pdf'")
            _StrSql.Append(" where")
            _StrSql.Append(" (SS.Visualizza=1 OR SS.GenerazioneManuale=1 OR SS.GenerazioneAutomatica=1)")
            _StrSql.Append(" AND N.IDNastro=" & _IDTraccia)
            Return GetStampeDocumento(DM, _StrSql.ToString)
        End Function

        Public Shared Function GetStampeGenerateStep(ByVal _IDStep As Integer, ByVal _IDDatiDocumento As Integer, ByVal DM As DataManager) As List(Of Stampa)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select *")
            _StrSql.Append(" from")
            _StrSql.Append(" StampeDocumenti SD with(nolock) ")
            _StrSql.Append(" INNER JOIN StampeSteps SS  with(nolock) ON SD.IDStampa=SS.IDStampa")
            '_StrSql.Append(" INNER JOIN Nastro N ON SS.IDStep=N.IDStep")
            _StrSql.Append(" INNER JOIN Documenti D  with(nolock) ON SD.IDDocumento=D.IDDocumento")
            _StrSql.Append(" INNER JOIN VistaRisorseImmagini RI on SD.IDStampa=RI.Chiave3 AND D.IDCommittente=RI.Chiave1")
            _StrSql.Append(" 												 AND RI.Chiave2='" & _IDDatiDocumento & "' AND RI.Chiave4='pdf'")
            _StrSql.Append(" where")
            _StrSql.Append(" (SS.Visualizza=1 OR SS.GenerazioneManuale=1 OR SS.GenerazioneAutomatica=1)")
            _StrSql.Append(" AND ss.IDStep=" & _IDStep)
            Return GetStampeDocumento(DM, _StrSql.ToString)
        End Function


        Private Shared Function GetStampeDocumento(ByVal dm As DataManager, ByVal _strSql As String) As List(Of Stampa)
            Dim DT As New DataTable
            Dim _Stampe As New List(Of Stampa)
            DT = dm.GetDataTable(_strSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _Stampa As New Stampa
                _Stampa.GetOggetto(DR)
                _Stampe.Add(_Stampa)
            Next
            Return _Stampe
        End Function
    End Class
End Namespace

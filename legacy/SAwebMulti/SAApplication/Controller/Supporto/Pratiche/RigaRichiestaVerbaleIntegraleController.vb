Imports System.Configuration
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche

Namespace Controller.Supporto.Pratica
    Public Class RigaRichiestaVerbaleIntegraleController


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RigaRichiestaVerbaleIntegrale As RigaRichiestaVerbaleIntegrale) As RigaRichiestaVerbaleIntegrale
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _RigaRichiestaVerbaleIntegrale.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM RigheRichiesteInviate Where IDRigaRichiestaVerbaleIntegrale=" & _RigaRichiestaVerbaleIntegrale.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _RigaRichiestaVerbaleIntegrale.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _RigaRichiestaVerbaleIntegrale = Inserisci(DM, _RigaRichiestaVerbaleIntegrale)
                End If
            End If
            Return _RigaRichiestaVerbaleIntegrale
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _RigaRichiestaVerbaleIntegrale As RigaRichiestaVerbaleIntegrale) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _RigaRichiestaVerbaleIntegrale As RigaRichiestaVerbaleIntegrale) As RigaRichiestaVerbaleIntegrale
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _RigaRichiestaVerbaleIntegrale.IdUtenteCreazione.HasValue Then _RigaRichiestaVerbaleIntegrale.IdUtenteCreazione = _RigaRichiestaVerbaleIntegrale.IDUtente
                If Not _RigaRichiestaVerbaleIntegrale.DataCreazione.HasValue Then _RigaRichiestaVerbaleIntegrale.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM RigheRichiesteInviate Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _RigaRichiestaVerbaleIntegrale.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _RigaRichiestaVerbaleIntegrale.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _RigaRichiestaVerbaleIntegrale
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetRigheRichiestaVerbale(ByVal _IDRichiesta As Integer?) As List(Of RigaRichiestaVerbaleIntegrale)
            Dim Dm As New DataManager
            Dim _List As List(Of RigaRichiestaVerbaleIntegrale) = Nothing
            Try
                _List = RigaRichiestaVerbaleIntegraleController.GetLista(Dm, _IDRichiesta)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function



        Private Shared Function GetLista(ByVal Dm As DataManager, ByVal _IDRichiesta As Integer?) As List(Of RigaRichiestaVerbaleIntegrale)
            Dim _Righe As New List(Of RigaRichiestaVerbaleIntegrale)
            Dim _RigaRichiestaVerbaleIntegrale As RigaRichiestaVerbaleIntegrale
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select RR.*,VP.Numero,VV.Targa,VV.Nominativo as Assicurazione,vp.dataCreazione,vp.Numero,vp.IndirizzoIncidente")
            _StrSql.Append("  from RigheRichiesteInviate RR")
            _StrSql.Append(" INNER JOIN VistaPratiche VP ON RR.IDDatiDocPratica=VP.IDDatiDocumento")
            _StrSql.Append(" INNER JOIN VistaVeicoliPratiche VV ON RR.IDVeicoloPratica=VV.IDVeicolo")
            _StrSql.Append(" Where RR.IDRichiestaInviata=" & _IDRichiesta)
            Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In dt.Rows
                _RigaRichiestaVerbaleIntegrale = New RigaRichiestaVerbaleIntegrale
                _RigaRichiestaVerbaleIntegrale.GetOggetto(DR)
                _RigaRichiestaVerbaleIntegrale.Veicolo.GetOggetto(DR)
                _RigaRichiestaVerbaleIntegrale.Pratica.GetOggetto(DR)
                _Righe.Add(_RigaRichiestaVerbaleIntegrale)
            Next

            Return _Righe
        End Function

#End Region
    End Class
End Namespace

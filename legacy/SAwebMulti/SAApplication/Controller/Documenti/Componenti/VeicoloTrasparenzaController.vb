
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Namespace Controller.Documenti.Componenti

    Public Class VeicoloTrasparenzaController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _VeicoloTrasparenza As VeicoloTrasparenza) As VeicoloTrasparenza
            Dim _StrSql As StringBuilder
            If _VeicoloTrasparenza.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM VeicoliTrasparenza Where IDVeicoloTrasparenza=" & _VeicoloTrasparenza.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        _VeicoloTrasparenza.Veicolo = VeicoloController.Aggiorna(DM, _VeicoloTrasparenza.Veicolo)
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _VeicoloTrasparenza.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        For Each _Elemento As ElementoDanneggiato In _VeicoloTrasparenza.ElementiDanneggiati
                            _Elemento.IDVeicoloTrasparenza = _VeicoloTrasparenza.ID
                            _Elemento.IdUtente = _VeicoloTrasparenza.IdUtente
                            ElementoDanneggiatoController.Aggiorna(DM, _Elemento)
                        Next
                        Dim DTAppo As DataTable = DM.GetDataTable("select * from ElementiDanneggiati where IDVeicoloTrasparenza=" & _VeicoloTrasparenza.ID)
                        For Each DRAppo As DataRow In DTAppo.Rows
                            Dim _ID As Integer = DRAppo("IDElementoDanneggiato")
                            If _VeicoloTrasparenza.ElementiDanneggiati.FindIndex(Function(Ele) Ele.ID.HasValue AndAlso Ele.ID = _ID) = -1 Then
                                DR("IDUtenteCancellazione") = _VeicoloTrasparenza.IdUtente
                                DR("DataCancellazione") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                            End If
                        Next
                        DM.UpdateDataTable(DTAppo, "select * from VeicoliTrasparenza where IDVeicoloTrasparenza=" & _VeicoloTrasparenza.ID)

                    End If
                End If
            Else
                _VeicoloTrasparenza = Inserisci(DM, _VeicoloTrasparenza)
            End If
            Return _VeicoloTrasparenza
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _VeicoloTrasparenza As VeicoloTrasparenza) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _VeicoloTrasparenza As VeicoloTrasparenza) As VeicoloTrasparenza
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _VeicoloTrasparenza.IdUtenteCreazione.HasValue Then _VeicoloTrasparenza.IdUtenteCreazione = _VeicoloTrasparenza.IdUtente
                If Not _VeicoloTrasparenza.DataCreazione.HasValue Then _VeicoloTrasparenza.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _VeicoloTrasparenza.Veicolo = VeicoloController.Aggiorna(DM, _VeicoloTrasparenza.Veicolo)
                _StrSql = New StringBuilder("SELECT * FROM VeicoliTrasparenza Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _VeicoloTrasparenza.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _VeicoloTrasparenza.ID = CInt(DM.ExScalarSql("select @@identity"))
                For Each _Elemento As ElementoDanneggiato In _VeicoloTrasparenza.ElementiDanneggiati
                    _Elemento.IDVeicoloTrasparenza = _VeicoloTrasparenza.ID
                    _Elemento.IdUtente = _VeicoloTrasparenza.IdUtente
                    ElementoDanneggiatoController.Aggiorna(DM, _Elemento)
                Next
            End If
            Return _VeicoloTrasparenza
        End Function

#End Region
#Region "Liste"

        Public Shared Function GetVeicoliTrasparenza(ByVal DM As DataManager, ByVal IDTrasparenza As Integer?) As List(Of VeicoloTrasparenza)
            Dim _VeicoliTrasparenza As New List(Of VeicoloTrasparenza)

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If IDTrasparenza.HasValue Then
                    Dim _StrSql As New StringBuilder
                    _StrSql.Append(" select *")
                    _StrSql.Append(" from")
                    _StrSql.Append(" Vista_VeicoliTrasparenza VT")
                    _StrSql.Append(" where vt.DataCancellazione is null and IDDatiDocTrasparenza=" & IDTrasparenza.ToString)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    Dim _VeicoloTrasparenza As VeicoloTrasparenza
                    For Each DR As DataRow In DT.Rows
                        _VeicoloTrasparenza = New VeicoloTrasparenza
                        _VeicoloTrasparenza.GetOggetto(DR)
                        _VeicoloTrasparenza.Veicolo.GetOggetto(DR)
                        _VeicoloTrasparenza.Veicolo.Assicurazione.GetOggetto(DR)
                        _VeicoloTrasparenza.ElementiDanneggiati = ElementoDanneggiatoController.GetElementiDanneggiati(DM, _VeicoloTrasparenza.ID)
                        _VeicoliTrasparenza.Add(_VeicoloTrasparenza)
                    Next
                End If
            End If
            Return _VeicoliTrasparenza
        End Function

        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of VeicoloTrasparenza)
            Dim _Veicoli As New List(Of VeicoloTrasparenza)
            Dim _VeicoloTrasparenza As VeicoloTrasparenza
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _VeicoloTrasparenza = New VeicoloTrasparenza
                    _VeicoloTrasparenza.GetOggetto(DR)
                    _Veicoli.Add(_VeicoloTrasparenza)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Veicoli
        End Function

        Public Shared Function GetVeicoloTrasparenza(ByVal Targa As String) As VeicoloTrasparenza
            Dim dm As New DataManager
            Dim _VeicoloTrasparenza As VeicoloTrasparenza = GetVeicoloTrasparenza(dm, Targa)
            dm.Dispose()
            Return _VeicoloTrasparenza
        End Function
        Public Shared Function GetVeicoloTrasparenza(ByVal DM As DataManager, ByVal Targa As String) As VeicoloTrasparenza
            Dim _VeicoloTrasparenza As New VeicoloTrasparenza
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" Select * from")
                _StrSql.Append(" Vista_VeicoliTrasparenza v")
                _StrSql.Append(" where 1=1")
                If Not String.IsNullOrEmpty(Targa) Then _StrSql.Append(" AND targa ='" & Targa & "'")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then _VeicoloTrasparenza.GetOggetto(DT.Rows(0))

            End If

            Return _VeicoloTrasparenza
        End Function
#End Region

    End Class
End Namespace
Imports System.Text
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Namespace Controller.Supporto.Anagrafica
    Public Class ContattoController

#Region "Interfaccia IOggetto"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Contatto As Contatto) As Contatto
            Dim _StrSql As StringBuilder
            If _Contatto.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM Contatti Where IDContatto=" & _Contatto.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        If _Contatto.Cancellato Then
                            DR.Delete()
                            DM.ExSql("Delete CollegamentiContattiUtenti where IDContatto=" & _Contatto.ID)
                        Else
                            DR = _Contatto.PutOggetto(DR)
                        End If

                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _Contatto = Inserisci(DM, _Contatto)
            End If
            Return _Contatto
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Contatto As Contatto) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Contatto As Contatto) As Contatto
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Contatto.IdUtenteCreazione.HasValue Then _Contatto.IdUtenteCreazione = _Contatto.IDUtente
                If Not _Contatto.DataCreazione.HasValue Then _Contatto.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM Contatti Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Contatto.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Contatto.ID = CInt(DM.ExScalarSql("select @@identity"))

                If _Contatto.IDPersona.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiContattiUtenti Where 1=2")
                Else
                    Throw New GretaEasyEccezione("Tipo di Contatto non specificato", GretaEasyEccezione.TipiErrore.TARGET)
                End If

                DT = DM.GetDataTable(_StrSql.ToString)
                DR = DT.NewRow
                DR = _Contatto.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
            End If
            Return _Contatto
        End Function


#End Region


#Region "Shared"
        Public Shared Function GetListaContatti(ByVal IDPersona As Integer?) As List(Of Contatto)
            Dim _StrSql As New StringBuilder
            Dim _Contatti As New List(Of Contatto)
            Dim _Contatto As Contatto
            Dim _TipoGenerico As TipoGenerico
            If IDPersona.HasValue Then
                _StrSql.Append("Select C.*,TC.* from Contatti C")
                _StrSql.Append(" INNER JOIN TipiContatti TC ON TC.IDTipoContatto=C.IDTipoContatto")
                _StrSql.Append(" INNER JOIN CollegamentiContattiUtenti CCU on CCU.IDContatto=C.IDContatto")
                _StrSql.Append(" Where CCU.IDUtente=" & IDPersona)
                _StrSql.Append(" Order by TC.Ordine")

                Dim DM As New DataManager()
                Try
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    For Each DR As DataRow In DT.Rows
                        _Contatto = New Contatto
                        _Contatto.GetOggetto(DR)
                        _TipoGenerico = New TipoGenerico(TipoGenerico.TipiGenerici.Contatto)
                        _TipoGenerico.GetOggetto(DR)
                        _Contatto.TipoContatto = _TipoGenerico
                        _Contatti.Add(_Contatto)
                    Next
                Catch ex As Exception
                Finally
                    DM.Dispose()
                End Try
            End If
            _
            Return _Contatti
        End Function

#End Region
    End Class
End Namespace

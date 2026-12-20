
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Controller.Documenti

Namespace Controller.Supporto.Pratica

    Public Class IncassatoAgenziaController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDIncassoCartaServizi As Integer?) As IncassatoAgenzia
            Dim _IncassatoAgenzia As IncassatoAgenzia = Nothing
            Dim Dm As New DataManager
            Try
                _IncassatoAgenzia = getOggetto(Dm, IDIncassoCartaServizi)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _IncassatoAgenzia
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDIncassoCartaServizi As Integer?) As IncassatoAgenzia
            Dim _StrSql As StringBuilder
            Dim _IncassatoAgenzia As IncassatoAgenzia = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.* ")
                _StrSql.Append(" from agIncassiCarteServizi m")
                _StrSql.Append(" Where IDIncassoCartaServizi=" & IDIncassoCartaServizi.ToString)

                _IncassatoAgenzia = New IncassatoAgenzia
                _IncassatoAgenzia.ID = IDIncassoCartaServizi
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _IncassatoAgenzia.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("IncassatoAgenzia non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _IncassatoAgenzia
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _IncassatoAgenzia As IncassatoAgenzia) As IncassatoAgenzia
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _IncassatoAgenzia.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM agIncassiCarteServizi Where IDIncassoCartaServizi=" & _IncassatoAgenzia.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _IncassatoAgenzia.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _IncassatoAgenzia = Inserisci(DM, _IncassatoAgenzia)
                End If
            End If
            Return _IncassatoAgenzia
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _IncassatoAgenzia As IncassatoAgenzia) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _IncassatoAgenzia As IncassatoAgenzia) As IncassatoAgenzia
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _IncassatoAgenzia.IdUtenteCreazione.HasValue Then _IncassatoAgenzia.IdUtenteCreazione = _IncassatoAgenzia.IdUtente
                If Not _IncassatoAgenzia.DataCreazione.HasValue Then _IncassatoAgenzia.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM agIncassiCarteServizi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _IncassatoAgenzia.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _IncassatoAgenzia.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _IncassatoAgenzia
        End Function

#End Region


    End Class
End Namespace
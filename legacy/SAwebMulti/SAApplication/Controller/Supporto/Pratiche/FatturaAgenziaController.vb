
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
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class FatturaAgenziaController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IDFatturaCartaServizi As Integer?) As FatturaAgenzia
            Dim _FatturaAgenzia As FatturaAgenzia = Nothing
            Dim Dm As New DataManager
            Try
                _FatturaAgenzia = getOggetto(Dm, IDFatturaCartaServizi)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _FatturaAgenzia
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDFatturaCartaServizi As Integer?) As FatturaAgenzia
            Dim _StrSql As StringBuilder
            Dim _FatturaAgenzia As FatturaAgenzia = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select m.* ")
                _StrSql.Append(" from agFattureCarteServizi m")
                _StrSql.Append(" Where IDFatturaCartaServizi=" & IDFatturaCartaServizi.ToString)

                _FatturaAgenzia = New FatturaAgenzia
                _FatturaAgenzia.ID = IDFatturaCartaServizi
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _FatturaAgenzia.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("FatturaAgenzia non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _FatturaAgenzia
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _FatturaAgenzia As FatturaAgenzia) As FatturaAgenzia
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _FatturaAgenzia.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM agFattureCarteServizi Where IDFatturaCartaServizi=" & _FatturaAgenzia.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _FatturaAgenzia.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _FatturaAgenzia = Inserisci(DM, _FatturaAgenzia)
                End If
            End If
            Return _FatturaAgenzia
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _FatturaAgenzia As FatturaAgenzia) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _FatturaAgenzia As FatturaAgenzia) As FatturaAgenzia
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _FatturaAgenzia.IdUtenteCreazione.HasValue Then _FatturaAgenzia.IdUtenteCreazione = _FatturaAgenzia.IdUtente
                If Not _FatturaAgenzia.DataCreazione.HasValue Then _FatturaAgenzia.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM agFattureCarteServizi Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _FatturaAgenzia.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _FatturaAgenzia.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _FatturaAgenzia
        End Function

#End Region


    End Class
End Namespace
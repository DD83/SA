Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Controller.Documenti.Componenti

    Public Class AnticipoFatturaController
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AnticipoFattura As AnticipoFattura) As AnticipoFattura
            Dim _StrSql As StringBuilder
            If _AnticipoFattura.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM DettagliAnticipiFatture Where IDAnticipoFattura=" & _AnticipoFattura.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _AnticipoFattura.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                     
                    End If
                End If
            Else
                _AnticipoFattura = Inserisci(DM, _AnticipoFattura)
            End If
            Return _AnticipoFattura
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _AnticipoFattura As AnticipoFattura) As AnticipoFattura
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _AnticipoFattura.IdUtenteCreazione.HasValue Then _AnticipoFattura.IdUtenteCreazione = _AnticipoFattura.IdUtente
                If Not _AnticipoFattura.DataCreazione.HasValue Then _AnticipoFattura.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM DettagliAnticipiFatture Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AnticipoFattura.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _AnticipoFattura.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _AnticipoFattura
        End Function


    End Class
End Namespace

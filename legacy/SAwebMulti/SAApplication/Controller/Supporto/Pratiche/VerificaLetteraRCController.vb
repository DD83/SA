
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.VerificaLetteraRC
Imports SAApplication.Controller.Documenti
Imports System.Configuration

Namespace Controller.Supporto.Pratica

    Public Class VerificaLetteraRCController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdVerificaLetteraRC As Integer?, ByVal IDUtente As Integer?) As VerificaLetteraRC
            Dim _VerificaLetteraRC As VerificaLetteraRC = Nothing
            Dim Dm As New DataManager
            Try
                _VerificaLetteraRC = getOggetto(Dm, IdVerificaLetteraRC, IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _VerificaLetteraRC
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdVerificaLetteraRC As Integer?, ByVal IDUtente As Integer?) As VerificaLetteraRC
            Dim _StrSql As StringBuilder
            Dim _VerificaLetteraRC As VerificaLetteraRC = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select * ")
                _StrSql.Append(" from VerificheLettereRC a")
                _StrSql.Append(" Where IDVerificaLetteraRC=" & IdVerificaLetteraRC.ToString)

                _VerificaLetteraRC = New VerificaLetteraRC
                _VerificaLetteraRC.ID = IdVerificaLetteraRC
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _VerificaLetteraRC.GetOggetto(DR)
                    _VerificaLetteraRC.Proforma = ProFormaController.GetOggetto(DM, IDUtente, _VerificaLetteraRC.Proforma.ID)
                Else
                    Throw New GretaEasyEccezione("VerificaLetteraRC non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _VerificaLetteraRC
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _VerificaLetteraRC As VerificaLetteraRC) As VerificaLetteraRC
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _VerificaLetteraRC.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM VerificheLettereRC Where IDVerificaLetteraRC=" & _VerificaLetteraRC.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _VerificaLetteraRC.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _VerificaLetteraRC = Inserisci(DM, _VerificaLetteraRC)
                End If
            End If
            Return _VerificaLetteraRC
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _VerificaLetteraRC As VerificaLetteraRC) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _VerificaLetteraRC As VerificaLetteraRC) As VerificaLetteraRC
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _VerificaLetteraRC.IdUtenteCreazione.HasValue Then _VerificaLetteraRC.IdUtenteCreazione = _VerificaLetteraRC.IDUtente
                If Not _VerificaLetteraRC.DataCreazione.HasValue Then _VerificaLetteraRC.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM VerificheLettereRC Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _VerificaLetteraRC.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _VerificaLetteraRC.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _VerificaLetteraRC
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetVerificheLettereRC(ByVal _IDUtente As Integer?) As List(Of VerificaLetteraRC)
            Dim Dm As New DataManager
            Dim _List As List(Of VerificaLetteraRC) = Nothing
            Try
                _List = VerificaLetteraRCController.GetVerificheLettereRC(Dm, _IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetVerificheLettereRC(ByVal Dm As DataManager, ByVal _IDUtente As Integer?) As List(Of VerificaLetteraRC)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@IDUtente", _IDUtente))
            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetLettereRCDaVerificare", ht)

            Return VerificaLetteraRCController.GetLista(Dm, dt, _IDUtente, True)
        End Function

        Public Shared Function GetSollecitiLettereRC(ByVal _IDUtente As Integer?) As List(Of VerificaLetteraRC)
            Dim Dm As New DataManager
            Dim _List As List(Of VerificaLetteraRC) = Nothing
            Try
                _List = VerificaLetteraRCController.GetSollecitiLettereRC(Dm, _IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetSollecitiLettereRC(ByVal Dm As DataManager, ByVal _IDUtente As Integer?) As List(Of VerificaLetteraRC)

            Dim ht As New List(Of SqlClient.SqlParameter)
            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetLettereRCDaSollecitare", ht)

            Return VerificaLetteraRCController.GetLista(Dm, dt, _IDUtente, False)
        End Function

        Private Shared Function GetLista(ByVal Dm As DataManager, ByVal dt As DataTable, ByVal _IDUtente As Integer?, ByVal CaricaVeicoli As Boolean) As List(Of VerificaLetteraRC)
            Dim _VerificheLettereRC As New List(Of VerificaLetteraRC)
            Dim _VerificaLetteraRC As VerificaLetteraRC
            For Each DR As DataRow In dt.Rows
                _VerificaLetteraRC = New VerificaLetteraRC
                _VerificaLetteraRC.GetOggetto(DR)
                _VerificaLetteraRC.Proforma = ProFormaController.GetOggetto(Dm, _IDUtente, _VerificaLetteraRC.Proforma.ID)
                If CaricaVeicoli Then
                    _VerificaLetteraRC.Proforma.Pratica.Veicoli = VeicoloController.GetVeicoliPratica(Dm, _VerificaLetteraRC.Proforma.Pratica.ID)
                Else
                    Dim v As New Veicolo
                    v.GetOggetto(DR)
                    v.Assicurazione.GetOggetto(DR)
                    _VerificaLetteraRC.Proforma.Pratica.Veicoli.Add(v)
                End If
                _VerificheLettereRC.Add(_VerificaLetteraRC)
            Next

            Return _VerificheLettereRC
        End Function

#End Region

        'Public GetConve As IEnumerable(Of VerificaLetteraRC) = From conv In GetVerificheLettereRC()



        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _VerificaLetteraRC As VerificaLetteraRC, ByVal _Veicolo As Veicolo, ByVal _Stampa As Stampa) As Byte()

            Dim _DS As DataSet = Nothing
            Dim _par As List(Of SqlClient.SqlParameter)
            Dim d As DocumentoController

            d = New DocumentoController
            _par = New List(Of SqlClient.SqlParameter)

            _par.Add(New SqlClient.SqlParameter("@IDCollegamentoPraticaVeicolo", _Veicolo.IDCollegamentoPraticaVeicolo))
            '            _par.Add(New SqlClient.SqlParameter("@IDVerificaLetteraRC", _VerificaLetteraRC.ID))


            _DS = DM.GetDataSetByProcedure("up_StampaLetteraRC", _par)

            _DS.Tables(0).TableName = "LetteraRC"

            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, False)

            Dim ef As New ElementoFascicolo
            With ef
                .Risorsa = _Stampa.Risorsa
                .IDDatiDocumento = _VerificaLetteraRC.Proforma.ID
                .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                .Descrizione = _Stampa.Risorsa.NomeFile
                .TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                .Chiave = _Stampa.Risorsa.NomeFile
            End With
            ElementoFascicoloController.Aggiorna(DM, ef)


            Return ef.Risorsa.ByteData


        End Function
    End Class
End Namespace
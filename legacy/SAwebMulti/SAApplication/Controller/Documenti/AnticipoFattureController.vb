Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports System.Configuration

Namespace Controller.Documenti

    Public Class AnticipoFattureController


#Region "Costruttori"

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As AnticipoFatture
            Dim _AnticipoFatture As New AnticipoFatture
            _AnticipoFatture.ModelloDocumento.Codice = "AntFat"
            _AnticipoFatture = DocumentoController.getOggetto(IDUtente, IDCommittente, _AnticipoFatture)
            Return _AnticipoFatture
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As AnticipoFatture
            Dim _AnticipoFatture As New AnticipoFatture
            _AnticipoFatture.ModelloDocumento.Codice = Codice
            _AnticipoFatture = DocumentoController.getOggetto(IDUtente, IDCommittente, _AnticipoFatture)
            Return _AnticipoFatture
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As AnticipoFatture
            Dim _StrSql As StringBuilder
            Dim _AnticipoFatture As New AnticipoFatture
            _AnticipoFatture.ID = IDDatiDocumento
            _AnticipoFatture = DocumentoController.getOggetto(DM, _AnticipoFatture, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" AnticipiFatture ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _AnticipoFatture.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _AnticipoFatture
        End Function
#End Region

#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _AnticipoFatture As AnticipoFatture) As AnticipoFatture
            Dim _StrSql As StringBuilder
            Try
                _AnticipoFatture = DocumentoController.Inserisci(DM, _AnticipoFatture)
                _AnticipoFatture.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from AnticipiFatture where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AnticipoFatture.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                For Each _Fattura As AnticipoFattura In _AnticipoFatture.Fatture
                    _Fattura.IDDatiDocumento = _AnticipoFatture.ID
                    _Fattura.IdUtenteCreazione = _AnticipoFatture.IDUtente
                    _Fattura.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Fattura.IdUtente = _AnticipoFatture.IDUtente
                    _Fattura.DataOperazione = _AnticipoFatture.DataOperazione
                    AnticipoFatturaController.Aggiorna(DM, _Fattura)
                Next

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _AnticipoFatture
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AnticipoFatture As AnticipoFatture, ByVal _SalvaInBozza As Boolean) As AnticipoFatture
            Dim _StrSql As StringBuilder
            If _AnticipoFatture.ID > 0 Then
                _AnticipoFatture = DocumentoController.Aggiorna(DM, _AnticipoFatture)
                _AnticipoFatture.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from AnticipiFatture where IDDatiDocumento=" & _AnticipoFatture.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _AnticipoFatture.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                    For Each _Fattura As AnticipoFattura In _AnticipoFatture.Fatture
                        _Fattura.IDDatiDocumento = _AnticipoFatture.ID
                        _Fattura.IdUtenteCreazione = _AnticipoFatture.IDUtente
                        _Fattura.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Fattura.IdUtente = _AnticipoFatture.IDUtente
                        _Fattura.DataOperazione = _AnticipoFatture.DataOperazione
                        AnticipoFatturaController.Aggiorna(DM, _Fattura)
                    Next

                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _AnticipoFatture = Inserisci(DM, _AnticipoFatture)
            End If
            Return _AnticipoFatture


        End Function


        Public Shared Function Ricerca(ByVal _AnticipoFatture As AnticipoFatture) As System.Collections.Generic.List(Of AnticipoFatture)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of AnticipoFatture)
            Try
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" select distinct  DS.Stato,D.*,A.*")
                _StrSql.Append(" from")
                _StrSql.Append(" DatiDocumenti D")
                _StrSql.Append(" INNER JOIN AnticipiFatture A On D.IDDatiDocumento=A.IDDatiDocumento")
                _StrSql.Append(" INNER JOIN DocumentiStati DS ON DS.IDStatoDocumento=D.IDStatoDocumento")
                _StrSql.Append("  INNER JOIN SicurezzaDocumenti SD ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append("  INNER JOIN AutorizzazioniDocumenti ASD ON SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1")
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and ROU.idutente=" & _AnticipoFatture.IDUtente)
                _StrSql.Append("  LEFT OUTER JOIN RuoliOrganizzativi_Ruoli ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
                _StrSql.Append("  LEFT OUTER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & _AnticipoFatture.IDUtente)
                _StrSql.Append("  Where 1=1")
                If Not String.IsNullOrEmpty(_AnticipoFatture.Stato) Then
                    _StrSql.Append("  AND DS.Stato='" & _AnticipoFatture.Stato & "'")
                End If
                _StrSql.Append(" order by D.IDDocumento")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New AnticipoFatture
                    _Doc.GetOggetto(Dr)
                    Dim _ModDoc As New ModelloDocumento
                    _ModDoc.GetOggetto(Dr)
                    _Doc.ModelloDocumento = _ModDoc
                    _Doc.Fatture = AnticipoFattureController.GetFatture(DM, _Doc.ID)
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function


#Region "Liste"

        Public Shared Function GetFatture(ByVal IDContoCorrente As Integer?) As List(Of AnticipoFattura)
            Dim l As New List(Of AnticipoFattura)
            Dim dm As New DataManager
            Try
                l = GetFatture(dm, Nothing, IDContoCorrente)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return l
        End Function
        Public Shared Function GetFatture(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer?) As List(Of AnticipoFattura)
            Return GetFatture(DM, IDDatiDocumento, Nothing)
        End Function
        Public Shared Function GetFatture(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer?, ByVal IDContoCorrente As Integer?) As List(Of AnticipoFattura)
            Dim _Fatture As New List(Of AnticipoFattura)

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _StrSql As New StringBuilder
                Dim DT As New DataTable
                If IDDatiDocumento.HasValue Then
                    _StrSql.Append(" Select * from")
                    _StrSql.Append(" VistaAnticipoFatture ")
                    _StrSql.Append(" where IDDatiDocAnticipo=" & IDDatiDocumento)
                    _StrSql.Append(" order by progressivo")
                    DT = DM.GetDataTable(_StrSql.ToString)
                End If

                If IDContoCorrente.HasValue Then
                    _StrSql.Append(" Select * from")
                    _StrSql.Append(" VistaFattureDaAnticipare ")
                    _StrSql.Append(" where idcontocorrente=" & IDContoCorrente)
                    _StrSql.Append(" order by dataproforma,nominativo")
                    DT = DM.GetDataTable(_StrSql.ToString)

                End If

                If DT.Rows.Count > 0 Then
                    Dim _AnticipoFattura As AnticipoFattura

                    For Each DR As DataRow In DT.Rows
                        _AnticipoFattura = New AnticipoFattura
                        _AnticipoFattura.GetOggetto(DR)
                        _AnticipoFattura.Proforma.GetOggetto(DR)
                        _AnticipoFattura.Assicurazione.GetOggetto(DR)
                        _AnticipoFattura.Assicurazione.Persona.GetOggetto(DR)
                        _Fatture.Add(_AnticipoFattura)
                    Next
                End If
            End If

            Return _Fatture
        End Function
#End Region

        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _AnticipoFatture As AnticipoFatture, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa) '(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer, ByVal NomeReport As String) As Byte()

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _AnticipoFatture.ID)
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaAnticipoFatture", _par)
            _DS.Tables(0).TableName = "AnticipoFatture"

            For Each _Stampa As Stampa In _Stampe
                Dim d As New DocumentoController
                _Stampa.Risorsa.Chiave1 = _AnticipoFatture.ModelloDocumento.Committente.ID.ToString
                _Stampa.Risorsa.Chiave2 = _AnticipoFatture.ID.ToString
                _Stampa.Risorsa.Chiave3 = _Stampa.FileStampa
                _Stampa.Risorsa.Chiave4 = "pdf"
                _Stampa.Risorsa.Versione = 999
                _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, _Stampa.FileStampa, _DS, True)
            Next

            Return _Stampe

        End Function

#End Region


#Region "MetodiRicerca"
        Public Shared Function GetStati(ByVal IDUtente As Integer, ByVal IDCommittente As Integer) As DataTable
            Dim _AnticipoFatture As AnticipoFatture = AnticipoFattureController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_AnticipoFatture.ModelloDocumento.ID)
        End Function
#End Region

    End Class
End Namespace
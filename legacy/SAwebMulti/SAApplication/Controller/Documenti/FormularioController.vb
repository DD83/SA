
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

Namespace Controller.Documenti

    Public Class FormularioController



#Region "Costruttori"
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As Formulario
            Dim _Formulario As New Formulario
            _Formulario.ModelloDocumento.Codice = Codice
            _Formulario = DocumentoController.getOggetto(IDUtente, IDCommittente, _Formulario)
            Return _Formulario
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As Formulario
            Dim _Formulario As New Formulario
            _Formulario.ModelloDocumento.Codice = "Formu"
            _Formulario = DocumentoController.getOggetto(IDUtente, IDCommittente, _Formulario)
            Return _Formulario
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Formulario
            Dim _StrSql As StringBuilder
            Dim _Formulario As New Formulario
            _Formulario.ID = IDDatiDocumento
            _Formulario = DocumentoController.getOggetto(DM, _Formulario, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from ")
                _StrSql.Append(" VistaFormulari ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Formulario.GetOggetto(DT.Rows(0))
                    _Formulario.CLO.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _Formulario
        End Function
#End Region

#Region "Ereditati"


        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Formulario As Formulario) As Formulario
            Dim _StrSql As StringBuilder
            Try
                _Formulario = DocumentoController.Inserisci(DM, _Formulario)
                _Formulario.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Formulari where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Formulario.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                _Formulario.Fascicolo.IDDatiDocumento = _Formulario.ID
                _Formulario.Fascicolo.IDUtente = _Formulario.IDUtente
                _Formulario.Fascicolo = FascicoloController.Aggiorna(DM, _Formulario.Fascicolo)

            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _Formulario
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Formulario As Formulario, ByVal _SalvaInBozza As Boolean) As Formulario
            Dim _StrSql As StringBuilder
            If _Formulario.ID > 0 Then
                _Formulario = DocumentoController.Aggiorna(DM, _Formulario)
                _Formulario.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("Select * from Formulari where IDDatiDocumento=" & _Formulario.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _Formulario.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                    _Formulario.Fascicolo.IDDatiDocumento = _Formulario.ID
                    _Formulario.Fascicolo.IDUtente = _Formulario.IDUtente
                    _Formulario.Fascicolo = FascicoloController.Aggiorna(DM, _Formulario.Fascicolo)

                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _Formulario = Inserisci(DM, _Formulario)
            End If
            Return _Formulario


        End Function



        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Formulario As Formulario, ByVal _Stampe As List(Of Stampa)) As List(Of Stampa)

            Dim _par As New SqlClient.SqlParameter("@IDDatiDocumento", _Formulario.ID)
            Dim _DS As DataSet = DM.GetDataSetByProcedure("up_StampaFormulari", _par)
            _DS.Tables(0).TableName = "Formulario_Formulario"

            For Each _Stampa As Stampa In _Stampe
                Dim d As New DocumentoController
                _Stampa.Risorsa.Chiave1 = _Formulario.ModelloDocumento.Committente.ID.ToString
                _Stampa.Risorsa.Chiave2 = _Formulario.ID.ToString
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
            Dim _Formulario As Formulario = FormularioController.GetOggetto(IDUtente, IDCommittente)
            Return ModelloDocumentoController.getStati(_Formulario.ModelloDocumento.ID)
        End Function
#End Region

    End Class
End Namespace

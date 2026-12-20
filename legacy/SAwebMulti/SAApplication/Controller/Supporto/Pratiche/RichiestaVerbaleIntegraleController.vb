Imports SAApplication.Oggetti.Supporto.Pratiche
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports System.Configuration

Namespace Controller.Supporto.Pratica
    Public Class RichiestaVerbaleIntegraleController
#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdRichiestaVerbaleIntegrale As Integer?) As RichiestaVerbaleIntegrale
            Dim _RichiestaVerbaleIntegrale As RichiestaVerbaleIntegrale = Nothing
            Dim Dm As New DataManager
            Try
                _RichiestaVerbaleIntegrale = getOggetto(Dm, IdRichiestaVerbaleIntegrale)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _RichiestaVerbaleIntegrale
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdRichiestaVerbaleIntegrale As Integer?) As RichiestaVerbaleIntegrale
            Dim _StrSql As StringBuilder
            Dim _RichiestaVerbaleIntegrale As RichiestaVerbaleIntegrale = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select * ")
                _StrSql.Append(" from RichiesteVerbaliIntegrali a")
                _StrSql.Append(" Where IDRichietaInviata=" & IdRichiestaVerbaleIntegrale.ToString)

                _RichiestaVerbaleIntegrale = New RichiestaVerbaleIntegrale
                _RichiestaVerbaleIntegrale.ID = IdRichiestaVerbaleIntegrale
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _RichiestaVerbaleIntegrale.GetOggetto(DR)
                    _RichiestaVerbaleIntegrale.Risorsa = RisorsaController.GetOggetto(_RichiestaVerbaleIntegrale.Risorsa.ID)
                    _RichiestaVerbaleIntegrale.Ente = FornitoreController.getOggetto(DM, _RichiestaVerbaleIntegrale.Ente.ID)
                    _RichiestaVerbaleIntegrale.ListaRighe = RigaRichiestaVerbaleIntegraleController.GetRigheRichiestaVerbale(_RichiestaVerbaleIntegrale.ID)
                Else
                    Throw New GretaEasyEccezione("RichiestaVerbaleIntegrale non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _RichiestaVerbaleIntegrale
        End Function
#End Region


#Region "Ereditati"


        Private Shared Sub SetChiavi(_Risorsa As Risorsa, ID As Integer)
            _Risorsa.Chiave1 = "Richiesta Verbale Integrale"
            _Risorsa.Chiave2 = ID
            _Risorsa.Chiave3 = "Ric"
        End Sub

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _RichiestaVerbaleIntegrale As RichiestaVerbaleIntegrale) As RichiestaVerbaleIntegrale
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _RichiestaVerbaleIntegrale.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM RichiesteVerbaliIntegrali Where IDRichietaInviata=" & _RichiestaVerbaleIntegrale.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _RichiestaVerbaleIntegrale.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        For Each _Riga As RigaRichiestaVerbaleIntegrale In _RichiestaVerbaleIntegrale.ListaRighe
                            _Riga.IDRichiestaVerbaleIntegrale = _RichiestaVerbaleIntegrale.ID
                            RigaRichiestaVerbaleIntegraleController.Aggiorna(DM, _Riga)
                        Next
                        SetChiavi(_RichiestaVerbaleIntegrale.Risorsa, _RichiestaVerbaleIntegrale.ID)
                        _RichiestaVerbaleIntegrale.Risorsa = RisorsaController.Aggiorna(_RichiestaVerbaleIntegrale.Risorsa, False)
                    End If
                Else
                    _RichiestaVerbaleIntegrale = Inserisci(DM, _RichiestaVerbaleIntegrale)
                End If
            End If
            Return _RichiestaVerbaleIntegrale
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _RichiestaVerbaleIntegrale As RichiestaVerbaleIntegrale) As Boolean
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim DT As DataTable = DM.GetDataTable("Select * FROM RigheRichiesteInviate WHERE IDRichiestaInviata=" & _RichiestaVerbaleIntegrale.ID)
                Dim _Appo As Integer = -1
                For Each DR As DataRow In DT.Rows
                    Dim _ID As Integer = DR("IDDatiDocPratica")
                    If _ID <> _Appo Then
                        _Appo = _ID
                        DM.ExSql("UPDATE Pratiche Set DataRichiestaVerbaleIntegrale=null WHERE  IDDatiDocumento=" & _ID)
                    End If
                    DR.Delete()
                Next
                DM.UpdateDataTable(DT, "Select * FROM RigheRichiesteInviate WHERE IDRichiestaInviata=" & _RichiestaVerbaleIntegrale.ID)
                DM.ExSql("DELETE FROM RichiesteVerbaliIntegrali WHERE IDRichietaInviata=" & _RichiestaVerbaleIntegrale.ID)
                RisorsaController.Elimina(_RichiestaVerbaleIntegrale.Risorsa.ID)
            End If
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _RichiestaVerbaleIntegrale As RichiestaVerbaleIntegrale) As RichiestaVerbaleIntegrale
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _RichiestaVerbaleIntegrale.IdUtenteCreazione.HasValue Then _RichiestaVerbaleIntegrale.IdUtenteCreazione = _RichiestaVerbaleIntegrale.IDUtente
                If Not _RichiestaVerbaleIntegrale.DataCreazione.HasValue Then _RichiestaVerbaleIntegrale.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM RichiesteVerbaliIntegrali Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _RichiestaVerbaleIntegrale.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _RichiestaVerbaleIntegrale.ID = CInt(DM.ExScalarSql("select @@identity"))
                For Each _Riga As RigaRichiestaVerbaleIntegrale In _RichiestaVerbaleIntegrale.ListaRighe
                    _Riga.IDRichiestaVerbaleIntegrale = _RichiestaVerbaleIntegrale.ID
                    RigaRichiestaVerbaleIntegraleController.Aggiorna(DM, _Riga)
                Next
                SetChiavi(_RichiestaVerbaleIntegrale.Risorsa, _RichiestaVerbaleIntegrale.ID)
                _RichiestaVerbaleIntegrale.Risorsa = RisorsaController.Aggiorna(_RichiestaVerbaleIntegrale.Risorsa, False)
            End If
            Return _RichiestaVerbaleIntegrale
        End Function

#End Region
        Public Shared Function GetRichiestaVerbale(ByVal DataDal As String, _
                                         ByVal DataAl As String, _
                                         ByVal Regione As String, _
                                         ByVal Provincia As String, _
                                         ByVal Comune As String, _
                                         ByVal TipoFornitore As String, _
                                         ByVal Verbalizzante As String, Automatico As Boolean) As List(Of RichiestaVerbaleIntegrale)
            Dim Dm As New DataManager
            Dim _List As List(Of RichiestaVerbaleIntegrale) = Nothing
            Try
                _List = RichiestaVerbaleIntegraleController.GetLista(Dm, DataDal, DataAl, Regione, Provincia, Comune, TipoFornitore, Verbalizzante, Automatico)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function



        Private Shared Function GetLista(ByVal Dm As DataManager, _
                                         ByVal DataDal As String, _
                                         ByVal DataAl As String, _
                                         ByVal Regione As String, _
                                         ByVal Provincia As String, _
                                         ByVal Comune As String, _
                                         ByVal TipoFornitore As String, _
                                         ByVal Verbalizzante As String, Automatico As Boolean
                                         ) As List(Of RichiestaVerbaleIntegrale)
            Dim _Lista As New List(Of RichiestaVerbaleIntegrale)
            Dim _RichiestaVerbaleIntegrale As RichiestaVerbaleIntegrale
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select RV.*,VF.Nominativo as Ente,Vi.Regione,Vi.Provincia,Vi.Comune")
            If Automatico Then _
                _StrSql.Append(" ,S.DataSpedizione,S.Errore,S.IDMessaggio ")
            _StrSql.Append(" from RichiesteVerbaliIntegrali RV")
            _StrSql.Append(" INNER JOIN VistaFornitori VF ON RV.IDFornitore=VF.IDFornitore")
            If Automatico Then
                _StrSql.Append(" LEFT OUTER JOIN Messaggi M ON RV.IDRichietaInviata=M.IDOggettoInviante AND M.IDTipoOggettoInviante=12")
                _StrSql.Append(" LEFT OUTER JOIN Spedizioni S ON M.IDMessaggio=S.IDMessaggio")
            End If
            _StrSql.Append(" left outer JOIN VistaIndirizzi Vi ON VF.IDIndirizzoResidenza=Vi.IDIndirizzo")
            _StrSql.Append(" Where 1=1")

            If Not String.IsNullOrEmpty(DataDal) Then _StrSql.Append(" and CAST(FLOOR(CAST(RV.DataInserimento AS FLOAT)) AS DATETIME)>='" & DataDal & " 00:00:00'")
            If Not String.IsNullOrEmpty(DataAl) Then _StrSql.Append(" and CAST(FLOOR(CAST(RV.DataInserimento AS FLOAT)) AS DATETIME)<='" & DataAl & "  23:59:59'")
            If Not String.IsNullOrEmpty(Verbalizzante) Then _StrSql.Append(" and VF.Nominativo like '%" & Verbalizzante & "%'")
            If Not String.IsNullOrEmpty(TipoFornitore) Then _StrSql.Append(" and VF.TipoFornitore like '%" & TipoFornitore & "%'")
            If Not String.IsNullOrEmpty(Regione) Then _StrSql.Append(" AND Vi.Regione like '" & Regione & "%'")
            If Not String.IsNullOrEmpty(Provincia) Then _StrSql.Append(" AND Vi.Provincia like '" & Provincia & "%'")
            If Not String.IsNullOrEmpty(Comune) Then _StrSql.Append(" and Vi.Comune like '" & Comune & "%'")
            _StrSql.Append(" and RV.Automatico =" & Automatico.ToBit & "")



            Dim dt As DataTable = Dm.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In dt.Rows
                _RichiestaVerbaleIntegrale = New RichiestaVerbaleIntegrale
                _RichiestaVerbaleIntegrale.GetOggetto(DR)
                If Automatico Then
                    _RichiestaVerbaleIntegrale.StatoInvio = If(DR("DataSpedizione") IsNot DBNull.Value, "Spedita", If(DR("Errore") IsNot DBNull.Value, "In Errore", "In Spedizione"))
                End If

                _RichiestaVerbaleIntegrale.Ente.Persona.IndirizzoResidenza.GetOggetto(DR)
                _RichiestaVerbaleIntegrale.ListaRighe = RigaRichiestaVerbaleIntegraleController.GetRigheRichiestaVerbale(_RichiestaVerbaleIntegrale.ID)
                _Lista.Add(_RichiestaVerbaleIntegrale)
            Next

            Return _Lista
        End Function

#Region "Lista"
        Public Shared Function RichiestaVerbaleIntegrale(ByVal Report As String, _
                                         ByVal DataSinistroDal As String, _
                                         ByVal DataSinistroAL As String, _
                                         ByVal Regione As String, _
                                         ByVal Provincia As String, _
                                         ByVal Comune As String, _
                                         ByVal TipoFornitore As String, _
                                         ByVal IDStatoProforma As String, _
                                         ByVal Verbalizzante As String, _
                                         ByVal RespCivile As Boolean, _
                                         ByVal NoRespCivile As Boolean, _
                                         ByVal InfraGruppo As Boolean, _
                                         ByVal NonFatturate As Boolean
                                         ) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                If IsDate(DataSinistroDal) Then
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", CDate(DataSinistroDal)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", DBNull.Value))
                End If
                If IsDate(DataSinistroAL) Then
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroAl", CDate(DataSinistroAL)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroAl", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@Verbalizzante", IIf(String.IsNullOrEmpty(Verbalizzante), DBNull.Value, Verbalizzante)))
                _par.Add(New SqlClient.SqlParameter("@Regione", IIf(String.IsNullOrEmpty(Regione), DBNull.Value, Regione)))
                _par.Add(New SqlClient.SqlParameter("@Provincia", IIf(String.IsNullOrEmpty(Provincia), DBNull.Value, Provincia)))
                _par.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(Comune), DBNull.Value, Comune)))
                _par.Add(New SqlClient.SqlParameter("@TipoFornitore", IIf(String.IsNullOrEmpty(TipoFornitore), DBNull.Value, TipoFornitore)))

                _par.Add(New SqlClient.SqlParameter("@IDStatoProforma", IIf(String.IsNullOrEmpty(IDStatoProforma), DBNull.Value, IDStatoProforma)))

                _par.Add(New SqlClient.SqlParameter("@ResponsabileCivile", IIf(Not RespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@NoResponsabileCivile", IIf(Not NoRespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@Infragruppo", IIf(Not InfraGruppo, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@NonFatturate", IIf(Not NonFatturate, DBNull.Value, 1)))


                _DS = DM.GetDataSetByProcedure("up_RichiestaVerbaleIntegrale", _par)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function

        Public Shared Function GetSollecitiVerbaleIntegrale(ByVal Report As String, _
                                         ByVal DataSinistroDal As String, _
                                         ByVal DataSinistroAL As String, _
                                         ByVal Regione As String, _
                                         ByVal Provincia As String, _
                                         ByVal Comune As String, _
                                         ByVal TipoFornitore As String, _
                                         ByVal IDStatoProforma As String, _
                                         ByVal Verbalizzante As String, _
                                         ByVal RespCivile As Boolean, _
                                         ByVal NoRespCivile As Boolean, _
                                         ByVal InfraGruppo As Boolean, _
                                         ByVal NonFatturate As Boolean
                                         ) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                If IsDate(DataSinistroDal) Then
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", CDate(DataSinistroDal)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", DBNull.Value))
                End If
                If IsDate(DataSinistroAL) Then
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroAl", CDate(DataSinistroAL)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataSinistroAl", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@Verbalizzante", IIf(String.IsNullOrEmpty(Verbalizzante), DBNull.Value, Verbalizzante)))
                _par.Add(New SqlClient.SqlParameter("@Regione", IIf(String.IsNullOrEmpty(Regione), DBNull.Value, Regione)))
                _par.Add(New SqlClient.SqlParameter("@Provincia", IIf(String.IsNullOrEmpty(Provincia), DBNull.Value, Provincia)))
                _par.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(Comune), DBNull.Value, Comune)))
                _par.Add(New SqlClient.SqlParameter("@TipoFornitore", IIf(String.IsNullOrEmpty(TipoFornitore), DBNull.Value, TipoFornitore)))
                _par.Add(New SqlClient.SqlParameter("@IDStatoProforma", IIf(String.IsNullOrEmpty(IDStatoProforma), DBNull.Value, IDStatoProforma)))
                _par.Add(New SqlClient.SqlParameter("@ResponsabileCivile", IIf(Not RespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@NoResponsabileCivile", IIf(Not NoRespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@Infragruppo", IIf(Not InfraGruppo, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@NonFatturate", IIf(Not NonFatturate, DBNull.Value, 1)))


                _DS = DM.GetDataSetByProcedure("up_GetSollecitiVerbaleIntegrale", _par)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function

#End Region
        Public Enum CausaleRichiestaVerbale
            VerbaleInviato = 1
            SinistroNonRilevato = 2
            CorpoErrato = 3
            Penale = 4
        End Enum

    End Class
End Namespace

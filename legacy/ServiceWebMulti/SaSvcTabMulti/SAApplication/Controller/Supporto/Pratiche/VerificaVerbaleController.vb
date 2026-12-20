
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Pratiche.VerificaVerbale

Namespace Controller.Supporto.Pratica

    Public Class VerificaVerbaleController


#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdVerificaVerbale As Integer?) As VerificaVerbale
            Dim _VerificaVerbale As VerificaVerbale = Nothing
            Dim Dm As New DataManager
            Try
                _VerificaVerbale = getOggetto(Dm, IdVerificaVerbale)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _VerificaVerbale
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdVerificaVerbale As Integer?) As VerificaVerbale
            Dim _StrSql As StringBuilder
            Dim _VerificaVerbale As VerificaVerbale = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select * ")
                _StrSql.Append(" from VerificheVerbali a")
                _StrSql.Append(" Where IdVerificaVerbale=" & IdVerificaVerbale.ToString)

                _VerificaVerbale = New VerificaVerbale
                _VerificaVerbale.ID = IdVerificaVerbale
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _VerificaVerbale.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("VerificaVerbale non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _VerificaVerbale
        End Function
#End Region


#Region "Ereditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _VerificaVerbale As VerificaVerbale) As VerificaVerbale
            Dim _StrSql As StringBuilder

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If _VerificaVerbale.ID.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM VerificheVerbali Where IDVerificaVerbale=" & _VerificaVerbale.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _VerificaVerbale.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                Else
                    _VerificaVerbale = Inserisci(DM, _VerificaVerbale)
                End If
            End If
            Return _VerificaVerbale
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _VerificaVerbale As VerificaVerbale) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _VerificaVerbale As VerificaVerbale) As VerificaVerbale
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _VerificaVerbale.IdUtenteCreazione.HasValue Then _VerificaVerbale.IdUtenteCreazione = _VerificaVerbale.IDUtente
                If Not _VerificaVerbale.DataCreazione.HasValue Then _VerificaVerbale.DataCreazione = Now

                _StrSql = New StringBuilder("SELECT * FROM VerificheVerbali Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _VerificaVerbale.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _VerificaVerbale.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _VerificaVerbale
        End Function

#End Region


#Region "Lista"
        Public Shared Function GetVerbali(ByVal _IDUtente As Integer?, ByVal _Statoverifica As StatoVerbale) As List(Of VerificaVerbale)
            Dim Dm As New DataManager
            Dim _List As List(Of VerificaVerbale) = Nothing
            Try
                _List = VerificaVerbaleController.GetVerificheVerbali(Dm, _IDUtente, _Statoverifica)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetVerificheVerbali(ByVal Dm As DataManager, ByVal _IDUtente As Integer?, ByVal _Statoverifica As StatoVerbale) As List(Of VerificaVerbale)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@IDUtente", _IDUtente))
            ht.Add(New SqlClient.SqlParameter("@StatoVerifica", _Statoverifica))
            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetVerbaliDaVerificare", ht)

            Return VerificaVerbaleController.GetLista(dt)
        End Function

        'ae ----
        Public Shared Function GetVerbaliInCarico(ByVal _IDUtente As Integer?, ByVal _Statoverifica As StatoVerbale) As List(Of VerificaVerbale)
            Dim Dm As New DataManager
            Dim _List As List(Of VerificaVerbale) = Nothing
            Try
                _List = VerificaVerbaleController.GetVVPresiInCarico(Dm, _IDUtente, _Statoverifica)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetVVPresiInCarico(ByVal Dm As DataManager, ByVal _IDUtente As Integer?, ByVal _Statoverifica As StatoVerbale) As List(Of VerificaVerbale)

            Dim ht As New List(Of SqlClient.SqlParameter)
            ht.Add(New SqlClient.SqlParameter("@IDUtente", _IDUtente))
            ht.Add(New SqlClient.SqlParameter("@StatoVerifica", _Statoverifica))
            Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetVVPresiInCarico", ht)

            Return VerificaVerbaleController.GetLista(dt)
        End Function
        '---------

        Private Shared Function GetLista(ByVal dt As DataTable) As List(Of VerificaVerbale)
            Dim _VerificheVerbali As New List(Of VerificaVerbale)
            Dim _VerificaVerbale As VerificaVerbale

            For Each DR As DataRow In dt.Rows
                _VerificaVerbale = New VerificaVerbale
                _VerificaVerbale.GetOggetto(DR)
                _VerificaVerbale.Pratica.GetOggetto(DR)
                _VerificaVerbale.Verbale.GetOggetto(DR)
                _VerificheVerbali.Add(_VerificaVerbale)
            Next

            Return _VerificheVerbali
        End Function

#End Region

        'Public GetConve As IEnumerable(Of VerificaVerbale) = From conv In GetVerificheVerbali()

        Public Shared Function RicercaVerificheVerbali(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of VerificaVerbale)
            Dim _StrSql As New StringBuilder
            '_StrSql.Append("select ")
            'If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe.Value)
            '_StrSql.Append(" * from VerificheVerbali ")
            '_StrSql.Append(" where 1=1 ")
            'For Each Prop As String In _HashTable.Keys
            '    Select Case Prop.ToLower
            '        Case "NumeroVerificaVerbale".ToLower
            '            _StrSql.Append(" AND NumeroVerificaVerbale like '%" & _HashTable(Prop).ToString & "%'")
            '        Case "DescrizioneVerificaVerbale".ToLower
            '            _StrSql.Append(" AND DescrizioneVerificaVerbale like '%" & _HashTable(Prop).ToString & "%'")
            '        Case "DataScadenzaDal".ToLower
            '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaDal AS FLOAT)) AS DATETIME) >= '" & _HashTable(Prop).ToString & "'")
            '        Case "DataScadenzaAl".ToLower
            '            _StrSql.Append(" AND CAST(FLOOR(CAST(DataScadenzaAl AS FLOAT)) AS DATETIME) <= '" & _HashTable(Prop).ToString & "'")
            '    End Select
            'Next
            '_StrSql.Append(" Order by NumeroVerificaVerbale")
            Dim dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            Return VerificaVerbaleController.GetLista(dt)

        End Function
        Public Shared Function GetTotaleVerbaliDaVerificare(ByVal _Statoverifica As StatoVerbale) As Integer
            Dim DM As New DataManager
            Dim Risultato As Integer = 0
            Try
                Risultato = GetTotaleVerbaliDaVerificare(DM, _Statoverifica)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return Risultato
        End Function


        Public Shared Function GetTotaleVerbaliDaVerificare(ByVal DM As DataManager, ByVal _Statoverifica As StatoVerbale) As Integer
            Dim _StrSql As New StringBuilder

            Select Case _Statoverifica
                Case StatoVerbale.Prima
                    '_StrSql.Append(" select count(*) ")
                    '_StrSql.Append(" from VistaPratiche p ")
                    '_StrSql.Append(" inner join CollegamentiDocumenti cd on p.IDDatiDocumento=cd.IDDatiDocumento and cd.Cancellato=0 ")
                    '_StrSql.Append(" inner JOIN VistaRisorseImmagini Vri ON Chiave1='-1' and chiave2='CollegamentiDocumenti' and Chiave3='Allegato' and Chiave4=CONVERT(varchar(50),cd.IDCollegamentoDocumenti) ")
                    '_StrSql.Append(" LEFT OUTER JOIN ( ")
                    '_StrSql.Append(" select pv.iddatidocpratica ")
                    '_StrSql.Append(" ,COUNT(*) as conteggio ")
                    '_StrSql.Append(" ,Case when COUNT(*)=0 then 1 else 0 end as SenzaVeicoli   ")
                    '_StrSql.Append(" from ")
                    '_StrSql.Append(" CollegamentiPraticheVeicoli pv  ")
                    '_StrSql.Append(" where cancellato=0  ")
                    '_StrSql.Append(" Group by ")
                    '_StrSql.Append(" pv.iddatidocpratica ")
                    '_StrSql.Append(" ) pv on p.iddatidocumento=pv.iddatidocpratica ")
                    '_StrSql.Append(" ")
                    '_StrSql.Append(" where cd.Chiave='verbale' ")
                    '_StrSql.Append(" and p.Stato<>'Annullata' ")
                    '_StrSql.Append(" and p.IDDatiDocProforma is null ")
                    '_StrSql.Append(" and p.codicetipotariffario in ('Nor','Ril') ")
                    '_StrSql.Append(" and p.DataAcquisizioneVerbale is not null ")
                    '_StrSql.Append(" and p.IDDatiDocumento not in  ")
                    '_StrSql.Append(" ( ")
                    '_StrSql.Append(" select  ")
                    '_StrSql.Append(" IDDatiDocPratica ")
                    '_StrSql.Append(" from  ")
                    '_StrSql.Append(" dbo.VerificheVerbali ")
                    '_StrSql.Append(" where Cancellato=0 ")
                    '_StrSql.Append(" and DataVerifica is not null ")
                    '_StrSql.Append(" and StatoVerifica=" & _Statoverifica)
                    '_StrSql.Append(" ) ")

                    _StrSql.Append(" select IVerifica from vCountPraticheIVerifica")
                Case StatoVerbale.Seconda

                    '_StrSql.Append(" select  COUNT(*) ")
                    '_StrSql.Append(" from  ")
                    '_StrSql.Append(" VerificheVerbali v ")
                    '_StrSql.Append(" inner join CollegamentiDocumenti cd on v.IDDatiDocPratica=cd.IDDatiDocumento and cd.Cancellato=0 and cd.Chiave='verbale' ")
                    '_StrSql.Append(" inner JOIN VistaRisorseImmagini Vri ON Chiave1='-1' and chiave2='CollegamentiDocumenti' and Chiave3='Allegato' and Chiave4=CONVERT(varchar(50),cd.IDCollegamentoDocumenti) ")
                    '_StrSql.Append(" LEFT OUTER JOIN ( ")
                    '_StrSql.Append(" select pv.iddatidocpratica ")
                    '_StrSql.Append(" 	,COUNT(*) as conteggio ")
                    '_StrSql.Append(" 	,Case when COUNT(*)=0 then 1 else 0 end as SenzaVeicoli   ")
                    '_StrSql.Append(" 	from ")
                    '_StrSql.Append(" 	CollegamentiPraticheVeicoli pv  ")
                    '_StrSql.Append(" 	where cancellato=0  ")
                    '_StrSql.Append(" 	Group by ")
                    '_StrSql.Append(" 	pv.iddatidocpratica ")
                    '_StrSql.Append(" ) pv on v.IDDatiDocPratica=pv.iddatidocpratica ")
                    '_StrSql.Append(" left outer join  ")
                    '_StrSql.Append(" ( ")
                    '_StrSql.Append(" SELECT vv.IDDatiDocPratica sic ")
                    '_StrSql.Append(" from CollegamentiPraticheVeicoli vv  ")
                    '_StrSql.Append(" where vv.DataCancellazione is null and vv.sic=1 ")
                    '_StrSql.Append(" group by vv.IDDatiDocPratica ")
                    '_StrSql.Append(" ) si on v.IDDatiDocPratica=si.sic ")
                    '_StrSql.Append(" where v.StatoVerifica=1 ")
                    '_StrSql.Append(" and isnull(pv.SenzaVeicoli,1)=0 ")
                    '_StrSql.Append(" and v.DataVerifica is not null ")
                    '_StrSql.Append(" and v.Cancellato=0 ")
                    '_StrSql.Append(" and v.IDDatiDocpratica not in  ")
                    '_StrSql.Append(" ( ")
                    '_StrSql.Append(" select  ")
                    '_StrSql.Append(" IDDatiDocPratica ")
                    '_StrSql.Append(" from  ")
                    '_StrSql.Append(" dbo.VerificheVerbali  ")
                    '_StrSql.Append(" where Cancellato=0 ")
                    '_StrSql.Append(" and StatoVerifica=" & _Statoverifica)
                    '_StrSql.Append(" ) ")
                    '_StrSql.Append(" and si.sic is null ")
                    _StrSql.Append(" select  IIVerifica from vCountPraticheIIVerifica")
            End Select


            Dim Risultato As Integer = DM.ExScalarSql(_StrSql.ToString)
            Return Risultato

        End Function

    End Class
End Namespace
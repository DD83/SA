Imports System.IO
Imports System
Imports System.Data.SqlClient
Imports System.Web
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Namespace Utility
    Public Class Statistiche

        'Public Shared Function ResocontoChiamate(ByVal IdRegione As Integer?, ByVal IDProvincia As Integer?, ByVal IDComune As Integer?, ByVal DallaData As Date, ByVal AllaData As Date, ByVal IDTipoFornitore As Integer?) As Array

        '    Dim _StrSql As New StringBuilder
        '    Dim _StrSql1 As New StringBuilder
        '    Dim _StrSql2 As New StringBuilder
        '    Dim _Array(2) As Object
        '    _StrSql1.Append(" select Luogo")
        '    _StrSql1.Append(" 	,sum(conveicoli) as ConVeicoli")
        '    _StrSql1.Append(" 	,sum(senzaveicoli) as SenzaVeicoli")
        '    _StrSql1.Append(" 	,sum(VeicoliDainserire) as VeicoliDaInserire")
        '    _StrSql1.Append(" 	,sum(Aperta) as PraticheAperte")
        '    _StrSql1.Append(" 	,sum(Annullata) as PraticheAnnullate")
        '    _StrSql1.Append(" 	,sum(conveicoli)+sum(senzaveicoli)+sum(VeicoliDainserire)+sum(Aperta)+sum(Annullata) as Totale")
        '    _StrSql1.Append(" 	,isnull(EnteGestore,0) as EnteGestore")
        '    _StrSql1.Append(" 	from")
        '    _StrSql1.Append(" 	(")
        '    _StrSql.Append(" Select distinct")
        '    _StrSql.Append(" IdDatiDocumento")
        '    If IDComune.HasValue Then
        '        _StrSql.Append(" ,IDCircoscizione as IDLuogo")
        '        _StrSql.Append(" ,CASE When Enti.IDFornitore IS not null then Circoscizione+'*' else Circoscizione end as Luogo")
        '    ElseIf IDProvincia.HasValue Then
        '        _StrSql.Append(" ,IDComune as IDLuogo")
        '        _StrSql.Append(" ,CASE When Enti.IDFornitore IS not null then Comune+'*' else Comune end as Luogo")
        '    ElseIf IdRegione.HasValue Then
        '        _StrSql.Append(" ,IDProvincia as IDLuogo")
        '        _StrSql.Append(" ,CASE When Enti.IDFornitore IS not null then Provincia+'*' else Provincia end as Luogo")
        '    Else
        '        _StrSql.Append(" ,IDRegione as IDLuogo")
        '        _StrSql.Append(" ,CASE When Enti.IDFornitore IS not null then Regione+'*' else Regione end as Luogo")
        '    End If
        '    _StrSql.Append(" ,Case when isnull(QtaVeicoli,0) >0 then 1 else 0 end as ConVeicoli")
        '    _StrSql.Append(" ,Case when isnull(QtaVeicoli,0) =0 and VeicolidaInserire=0 then 1 else 0 end as SenzaVeicoli")
        '    _StrSql.Append(" ,Case when VeicolidaInserire=1 and p.stato='Chiusa' then 1 else 0 end as VeicolidaInserire")
        '    _StrSql.Append(" ,Case when p.stato='Aperta' then 1 else 0 end as Aperta")
        '    _StrSql.Append(" ,Case when p.stato='Annullata' then 1 else 0 end as Annullata")
        '    _StrSql.Append(" ,CASE When Enti.IDFornitore IS not null then 1 else 0 end  as EnteGestore")
        '    _StrSql.Append(" from VistaPratiche p")
        '    If IDTipoFornitore.HasValue Then
        '        _StrSql.Append(" INNER JOIN (")
        '        _StrSql.Append(" select IDDatiDocPratica")
        '        _StrSql.Append(" from CollegamentiPraticheFornitori pc")
        '        _StrSql.Append(" inner join Fornitori c on pc.IDFornitore=c.IDFornitore")
        '        _StrSql.Append(" inner join TipiInterventi t on pc.IDTipoIntervento=t.IDTipoIntervento")
        '        _StrSql.Append(" where IDTipoFornitore=" & IDTipoFornitore)
        '        _StrSql.Append(" and t.codice='Chia'")
        '        _StrSql.Append(" ) Chia ON p.IDDatiDocumento=Chia.IDDatiDocPratica")
        '    End If
        '    _StrSql.Append(" LEFT OUTER JOIN (Select f.IDFornitore,Cognome")
        '    _StrSql.Append(" from")
        '    _StrSql.Append(" Fornitori f")
        '    _StrSql.Append(" inner join utenti  u on f.idutente=u.idutente")
        '    _StrSql.Append(" INNER JOIN TipiFornitori tf on f.IDTipoFornitore=tf.IDTipoFornitore")
        '    _StrSql.Append(" where ")
        '    _StrSql.Append(" f.cancellato=0")
        '    _StrSql.Append(" and tf.codice='Enti'")
        '    _StrSql.Append(" ) Enti on ")
        '    If IDComune.HasValue Then
        '        _StrSql.Append(" Circoscrizione")
        '    ElseIf IDProvincia.HasValue Then
        '        _StrSql.Append(" Comune")
        '    ElseIf IdRegione.HasValue Then
        '        _StrSql.Append(" Provincia")
        '    Else
        '        _StrSql.Append(" Regione")
        '    End If

        '    _StrSql.Append(" =replace (replace (cognome,'provincia di ',''),'comune di ','')")
        '    _StrSql.Append(" LEFT OUTER JOIN (")
        '    _StrSql.Append(" Select cpv.idDatiDocPratica,count(*) QtaVeicoli ")
        '    _StrSql.Append(" from CollegamentiPraticheVeicoli cpv")
        '    _StrSql.Append(" where")
        '    _StrSql.Append("  cpv.cancellato=0")
        '    _StrSql.Append("  group by cpv.IDDatiDocPratica")
        '    _StrSql.Append(" ) cpv ON cpv.idDatiDocPratica=p.IDDatiDocumento and p.Stato='Chiusa'")
        '    _StrSql.Append(" where ")
        '    _StrSql.Append("  CAST(FLOOR(CAST(datacreazione AS FLOAT)) AS DATETIME) between @DallaData and @AllaData")
        '    If IdRegione.HasValue Then _StrSql.Append(" and  p.idregione=" & IdRegione.ToString)
        '    If IDProvincia.HasValue Then _StrSql.Append(" and p.IdProvincia=" & IDProvincia.ToString)
        '    If IDComune.HasValue Then _StrSql.Append(" and p.IdComune=" & IDComune.ToString)
        '    _StrSql.Append(" and tipoTariffario<>'Infrastruttura'")
        '    _StrSql2.Append(" UNION ")
        '    _StrSql2.Append(" SELECT ")
        '    _StrSql2.Append(" -1")
        '    If IDComune.HasValue Then
        '        _StrSql2.Append(" ,c.IDCircoscrizione")
        '        _StrSql2.Append(" ,Circoscrizione ")
        '    ElseIf IDProvincia.HasValue Then
        '        _StrSql2.Append(" ,c.IDComune")
        '        _StrSql2.Append(" ,Comune ")
        '    ElseIf IdRegione.HasValue Then

        '        _StrSql2.Append(" ,c.IDProvincia")
        '        _StrSql2.Append(" ,Provincia ")
        '    Else
        '        _StrSql2.Append(" ,c.IDRegione")
        '        _StrSql2.Append(" ,Regione ")
        '    End If
        '    _StrSql2.Append(" ,0")
        '    _StrSql2.Append(" ,0")
        '    _StrSql2.Append(" ,0")
        '    _StrSql2.Append(" ,0")
        '    _StrSql2.Append(" ,0")
        '    _StrSql2.Append(" ,null")
        '    _StrSql2.Append(" from")
        '    If IDComune.HasValue Then
        '        _StrSql2.Append("  Circoscrizioni c")
        '    ElseIf IDProvincia.HasValue Then
        '        _StrSql2.Append("  Comuni c")
        '    ElseIf IdRegione.HasValue Then
        '        _StrSql2.Append("  Province c")
        '    Else
        '        _StrSql2.Append("  Regioni c")
        '    End If
        '    _StrSql2.Append(" INNER JOIN (")
        '    If IDComune.HasValue Then
        '        _StrSql2.Append(" select IDCircoscrizione from")
        '        _StrSql2.Append(" Circoscrizioni")
        '        _StrSql2.Append(" where")
        '        _StrSql2.Append(" IDComune=" & IDComune)
        '        _StrSql2.Append(" Except")
        '        _StrSql2.Append(" select IDCircoscrizione")
        '    ElseIf IDProvincia.HasValue Then
        '        _StrSql2.Append(" select IDComune from")
        '        _StrSql2.Append(" Comuni")
        '        _StrSql2.Append(" where")
        '        _StrSql2.Append(" IDProvincia=" & IDProvincia)
        '        _StrSql2.Append(" Except")
        '        _StrSql2.Append(" select IDComune")
        '    ElseIf IdRegione.HasValue Then
        '        _StrSql2.Append(" select IDProvincia from")
        '        _StrSql2.Append(" Province")
        '        _StrSql2.Append(" where")
        '        _StrSql2.Append(" IDRegione=" & IdRegione)
        '        _StrSql2.Append(" Except")
        '        _StrSql2.Append(" select IDProvincia")
        '    Else
        '        _StrSql2.Append(" select IDRegione from")
        '        _StrSql2.Append(" Regioni")
        '        _StrSql2.Append(" Except")
        '        _StrSql2.Append(" select IDRegione")
        '    End If
        '    _StrSql2.Append(" from")
        '    _StrSql2.Append(" VistaPratiche p")
        '    If IDTipoFornitore.HasValue Then
        '        _StrSql2.Append(" INNER JOIN (")
        '        _StrSql2.Append(" select IDDatiDocPratica")
        '        _StrSql2.Append(" from CollegamentiPraticheFornitori pc")
        '        _StrSql2.Append(" inner join Fornitori c on pc.IDFornitore=c.IDFornitore")
        '        _StrSql2.Append(" inner join TipiInterventi t on pc.IDTipoIntervento=t.IDTipoIntervento")
        '        _StrSql2.Append(" where IDTipoFornitore=" & IDTipoFornitore)
        '        _StrSql2.Append(" and t.codice='Chia'")
        '        _StrSql2.Append(" ) Chia ON p.IDDatiDocumento=Chia.IDDatiDocPratica")
        '    End If
        '    _StrSql2.Append(" where ")
        '    _StrSql2.Append("  CAST(FLOOR(CAST(datacreazione AS FLOAT)) AS DATETIME) between @DallaData and @AllaData")
        '    If IdRegione.HasValue Then _StrSql2.Append(" and  p.idregione=" & IdRegione.ToString)
        '    If IDProvincia.HasValue Then _StrSql2.Append(" and p.IdProvincia=" & IDProvincia.ToString)
        '    If IDComune.HasValue Then _StrSql2.Append(" and p.IdComune=" & IDComune.ToString)
        '    _StrSql2.Append(" and tipoTariffario<>'Infrastruttura') CC ON ")
        '    If IDComune.HasValue Then
        '        _StrSql2.Append(" C.IDCircoscrizione=CC.IDCircoscrizione")
        '    ElseIf IDProvincia.HasValue Then
        '        _StrSql2.Append(" C.IDComune=CC.IDComune")
        '    ElseIf IdRegione.HasValue Then
        '        _StrSql2.Append(" C.IDProvincia=CC.IDProvincia")
        '    Else
        '        _StrSql2.Append(" C.IDRegione=CC.IDRegione")
        '    End If
        '    _StrSql2.Append(" ) A")
        '    _StrSql2.Append(" group by Luogo,EnteGestore")
        '    _StrSql2.Append(" order bY Luogo")




        '    Dim _DS As DataSet = Nothing


        '    Dim Titolo As String = ""
        '    Dim Month As Boolean = False
        '    Dim differenzadate As Integer = DateDiff(DateInterval.Day, DallaData, AllaData)
        '    If differenzadate = 0 Then
        '        Titolo = "Statistiche chiamate del @DallaData"
        '    Else
        '        Titolo = "Statistiche chiamate dal @DallaData al @AllaData"
        '        If differenzadate > 27 Then
        '            differenzadate = DateDiff(DateInterval.Month, DallaData, DateAdd(DateInterval.Day, 1, AllaData))
        '            Month = True
        '        End If

        '    End If

        '    _DS = New DataSet
        '    Dim _QueryDett As String = _StrSql1.ToString & _StrSql.ToString & _StrSql2.ToString

        '    Dim _QueryGraf As String = "select Sum(ConVeicoli) as ConVeicoli,'Chiuse con veicoli' as CatConVei" & _
        '                                ",Sum(SenzaVeicoli) as SenzaVeicoli,'Chiuse senza veicoli' as CatSenzaVei " & _
        '                                ",Sum(VeicolidaInserire) as VeicolidaInserire,'Chiuse con veicoli da inserire' as CatVeiDaIns" & _
        '                                ",Sum(Aperta) as Aperte, 'Pratiche aperte' as CatAperte" & _
        '                                ",Sum(Annullata) as Annullate,'Pratiche annullate' as CatAnnu from (" & _
        '                               _StrSql.ToString & ") A"



        '    _Array(0) = _QueryDett.Replace("@DallaData", DallaData.ToString).Replace("@AllaData", DateAdd(DateInterval.Second, -1, DateAdd(DateInterval.Day, 1, AllaData)).ToString)
        '    Dim _DS2 As List(Of DataTable) = ExecuteQueryResoContoChiamate(Titolo, _QueryDett, _QueryGraf, DallaData, AllaData)
        '    _DS.Tables.Add(_DS2(0))
        '    _DS.Tables(0).TableName = "ResocontoChiamate_TitoloAttuale"
        '    _DS.Tables.Add(_DS2(1))
        '    _DS.Tables(1).TableName = "ResocontoChiamate_Attuale"
        '    _DS.Tables.Add(_DS2(2))
        '    _DS.Tables(2).TableName = "ResocontoChiamate_GraficoAttuale"
        '    AllaData = DateAdd(DateInterval.Day, -1, DallaData)
        '    If Month Then
        '        DallaData = DateAdd(DateInterval.Month, -(differenzadate + 1), DallaData)
        '    Else
        '        DallaData = DateAdd(DateInterval.Day, -(differenzadate + 1), DallaData)
        '    End If

        '    _DS2 = ExecuteQueryResoContoChiamate(Titolo, _QueryDett, _QueryGraf, DallaData, AllaData)
        '    _DS.Tables.Add(_DS2(0))
        '    _DS.Tables(3).TableName = "ResocontoChiamate_TitoloPrecedente"
        '    _DS.Tables.Add(_DS2(1))
        '    _DS.Tables(4).TableName = "ResocontoChiamate_Precedente"
        '    _DS.Tables.Add(_DS2(2))
        '    _DS.Tables(5).TableName = "ResocontoChiamate_GraficoPrecedente"
        '    _DS2 = Nothing
        '    _Array(1) = _DS

        '    Return _Array


        'End Function

        'Private Shared Function ExecuteQueryResoContoChiamate(ByVal Titolo As String, ByVal _StrQueryDett As String, ByVal _StrQueryGraff As String, ByVal DallaData As Date, ByVal AllaData As Date) As List(Of DataTable)
        '    Dim _DS As New List(Of DataTable)
        '    Dim DM As New DataManager
        '    Try
        '        Dim DT As DataTable = DM.GetDataTable("select '' as Titolo from VistaPratiche Where 1=2")
        '        Dim DR As DataRow = DT.NewRow
        '        DR("Titolo") = Titolo.Replace("@DallaData", DallaData.ToShortDateString).Replace("@AllaData", AllaData.ToShortDateString)
        '        DT.Rows.Add(DR)
        '        _DS.Add(DT)
        '        AllaData = DateAdd(DateInterval.Second, -1, DateAdd(DateInterval.Day, 1, AllaData))
        '        Dim _Params As New Hashtable()
        '        Dim _param As New SqlParameter("@DallaData", SqlDbType.DateTime)
        '        _param.Value = DallaData
        '        _Params.Add("@DallaData", _param)
        '        _param = New SqlParameter("@AllaData", SqlDbType.DateTime)
        '        _param.Value = DallaData
        '        _Params.Add("@AllaData", _param)

        '        DT = DM.GetDataTableByPreparedStatement(_StrQueryDett, _Params)
        '        _DS.Add(DT)
        '        DT = DM.GetDataTableByPreparedStatement(_StrQueryGraff, _Params)
        '        Dim DT2 As DataTable = DM.GetDataTable("Select 0 as Conteggio, '' as Categoria from VistaPratiche where 1=2")

        '        Dim int As Integer = 1
        '        For Each _Obj As Object In DT.Rows(0).ItemArray
        '            If int = 1 Then
        '                DR = DT2.NewRow
        '                DR("Conteggio") = _Obj
        '                int += 1
        '            Else
        '                DR("Categoria") = _Obj
        '                DT2.Rows.Add(DR)
        '                int = 1
        '            End If
        '        Next
        '        _DS.Add(DT2)
        '    Catch ex As Exception
        '        Throw ex
        '    Finally
        '        DM.Dispose()
        '    End Try
        '    Return _DS
        'End Function

        Public Shared Function ResocontoChiamate(ByVal IdRegione As Integer?, ByVal IDProvincia As Integer?, ByVal IDComune As Integer?, ByVal DallaData As Date, ByVal AllaData As Date, ByVal IDTipoFornitore As Integer?) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                If IdRegione.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", IdRegione.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", DBNull.Value))
                End If
                If IDProvincia.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", IDProvincia.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
                End If
                If IDComune.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDComune", IDComune.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                _par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))
                If IDTipoFornitore.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDTipoFornitore", IDTipoFornitore.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDTipoFornitore", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@PeriodoAttuale", 1))

                _DS = DM.GetDataSetByProcedure("up_GetResocontoChiamate", _par)
                _DS.Tables(0).TableName = "ResocontoChiamate_TitoloAttuale"
                _DS.Tables(1).TableName = "ResocontoChiamate_Attuale"
                _DS.Tables(2).TableName = "ResocontoChiamate_GraficoAttuale"
                _DS.Tables(3).TableName = "ResocontoChiamate_TitoloPrecedente"
                _DS.Tables(4).TableName = "ResocontoChiamate_Precedente"
                _DS.Tables(5).TableName = "ResocontoChiamate_GraficoPrecedente"

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _DS


        End Function
        Public Shared Function ResocontoPerProvincia(ByVal IdRegione As Integer?, ByVal IDProvincia As Integer?, ByVal DallaData As Date, ByVal AllaData As Date) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                If IdRegione.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", IdRegione.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", DBNull.Value))
                End If
                If IDProvincia.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", IDProvincia.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                _par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))


                _DS = DM.GetDataSetByProcedure("up_GetResocontoPerProvincia", _par)
                _DS.Tables(0).TableName = "ResocontoChiamate_TitoloAttuale"
                _DS.Tables(1).TableName = "ResocontoChiamate_Attuale"
                _DS.Tables(2).TableName = "ResocontoChiamate_GraficoAttuale"

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _DS

        End Function
        Public Shared Function ResocontoCompensiCLO(ByVal DallaData As Date, ByVal AllaData As Date, ByVal IDRegione As Integer?, ByVal IdProvincia As Integer?, ByVal IDComune As Integer?) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                If IDRegione.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", IDRegione.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", DBNull.Value))
                End If
                If IdProvincia.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", IdProvincia.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
                End If
                If IDComune.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDComune", IDComune.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                _par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))

                _DS = DM.GetDataSetByProcedure("up_GetResocontoCompensiCLO", _par)
                _DS.Tables(0).TableName = "ResocontoCompensiCLO_Titolo"
                _DS.Tables(1).TableName = "ResocontoCompensiCLO_ResocontoCompensiCLO"
                _DS.Tables(2).TableName = "ResocontoCompensiCLO_Grafico"


            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS



        End Function
        Public Shared Function ResocontoCompensiACI(ByVal DallaData As Date, ByVal AllaData As Date) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                _par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))

                _DS = DM.GetDataSetByProcedure("up_GetResocontoCompensiACI", _par)
                _DS.Tables(0).TableName = "Titolo"
                _DS.Tables(1).TableName = "ResocontoCompensiACI"
                _DS.Tables(2).TableName = "Grafico"

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function

        Public Shared Function ResocontoCommerciali(ByVal DallaData As DateTime, ByVal AllaData As DateTime, ByVal IDRegione As Integer?, ByVal Commerciale As String, ByVal IdProvincia As Integer?, ByVal IDFornitore As Integer?, ByVal IdUtenteCommerciale As Integer?, Optional ByVal isClo? As Boolean = False) As DataSet

            Dim dm As New DataManager
            Dim ds As DataSet = Nothing
            Dim par As New List(Of SqlClient.SqlParameter)
            Try

                par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))

                If IDRegione.HasValue Then
                    par.Add(New SqlClient.SqlParameter("@IdRegione", IDRegione))
                Else
                    par.Add(New SqlClient.SqlParameter("@IdRegione", DBNull.Value))
                End If


                If isClo.HasValue Then
                    par.Add(New SqlClient.SqlParameter("@IsCLO", isClo))
                Else
                    par.Add(New SqlClient.SqlParameter("@IsCLO", DBNull.Value))
                End If

                If IdProvincia.HasValue Then
                    par.Add(New SqlClient.SqlParameter("@IdProvincia", IdProvincia))
                Else
                    par.Add(New SqlClient.SqlParameter("@IdProvincia", DBNull.Value))
                End If

                If IDFornitore.HasValue Then
                    par.Add(New SqlClient.SqlParameter("@IDFornitore", IDFornitore))
                Else
                    par.Add(New SqlClient.SqlParameter("@IDFornitore", DBNull.Value))
                End If

                If Not String.IsNullOrEmpty(Commerciale) Then
                    par.Add(New SqlClient.SqlParameter("@Commerciale", Commerciale))
                Else
                    par.Add(New SqlClient.SqlParameter("@Commerciale", DBNull.Value))
                End If

                If IdUtenteCommerciale.HasValue Then
                    par.Add(New SqlClient.SqlParameter("@IdUtenteCommerciale", IdUtenteCommerciale))
                Else
                    par.Add(New SqlClient.SqlParameter("@IdUtenteCommerciale", DBNull.Value))
                End If

                'ds = dm.GetDataSetByProcedure("up_GetResocontoChiamateCommerciali", par)
                ds = dm.GetDataSetByProcedure("up_GetResocontoChiamateCommercialiClo", par)

                If IdProvincia.HasValue And IDFornitore.HasValue Then
                    ds.Tables(1).TableName = "ResocontoCommerciale_Pratiche"
                    ds.Tables(2).TableName = "ResocontoCommerciale_Fornitori"
                    ds.Tables(3).TableName = "ResocontoCommerciale_Titolo"
                ElseIf IDFornitore.HasValue Then
                    ds.Tables(0).TableName = "ResocontoCommerciale_Riepilogo"
                    ds.Tables(1).TableName = "ResocontoCommerciale_Conteggio"
                    ds.Tables(2).TableName = "ResocontoCommerciale_Titolo"
                Else
                    ds.Tables(0).TableName = "ResocontoCommerciale_Pratiche"
                    ds.Tables(1).TableName = "ResocontoCommerciale_Titolo"
                    ds.Tables(2).TableName = "ResocontoCommerciale_Fornitori"
                End If

            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try

            Return ds

        End Function

        Public Shared Function StatistichePratiche(ByVal Report As String, _
                                                 ByVal Circoscrizione As String, _
                                                 ByVal Operatore As String, _
                                                 ByVal CLO As String, _
                                                 ByVal FornitoreEsterno As String, _
                                                 ByVal Commerciale As String, _
                                                 ByVal Referente As String, _
                                                 ByVal Superpartes As String, _
                                                 ByVal EnteConvenzionato As String, _
                                                 ByVal Gestore As String, _
                                                 ByVal regione As String, _
                                                 ByVal provincia As String, _
                                                 ByVal comune As String, _
                                                 ByVal NumeroPratica As String, _
                                                 ByVal DataSinistroDal As String, _
                                                 ByVal DataSinistroAL As String, _
                                                 ByVal DataChiusuraDal As String, _
                                                 ByVal DataChiusuraAl As String, _
                                                 ByVal Chiamante As String, _
                                                 ByVal ModuloSA As String, _
                                                 ByVal Verbalizzante As String, _
                                                 ByVal StatoPratica As String, _
                                                 ByVal DataRichiestaVerbaleDal As String, _
                                                 ByVal DataRichiestaVerbaleAl As String, _
                                                 ByVal DataRichiestaVerbaleVuota As Boolean, _
                                                 ByVal DataAcquisizioneVerbaleDal As String, _
                                                 ByVal DataAcquisizioneVerbaleAl As String, _
                                                 ByVal DataAcquisizioneVerbaleVuota As Boolean, _
                                                 ByVal DataAcquisizioneFotoDal As String, _
                                                 ByVal DataAcquisizioneFotoAl As String, _
                                                 ByVal DataAcquisizioneFotoVuota As Boolean, _
                                                 ByVal ModuloFirmatoSulPosto As Boolean?, _
                                                 ByVal ConVeicoli As Boolean?, _
                                                 ByVal targa As String, _
                                                 ByVal telaio As String, _
                                                 ByVal DM460 As Boolean, _
                                                 ByVal TipoIncidente As String, _
                                                 ByVal CodStampa As String) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try

                _par.Add(New SqlClient.SqlParameter("@Circoscrizione", IIf(String.IsNullOrEmpty(Circoscrizione), DBNull.Value, Circoscrizione)))
                _par.Add(New SqlClient.SqlParameter("@Operatore", IIf(String.IsNullOrEmpty(Operatore), DBNull.Value, Operatore)))
                _par.Add(New SqlClient.SqlParameter("@CLO", IIf(String.IsNullOrEmpty(CLO), DBNull.Value, CLO)))
                _par.Add(New SqlClient.SqlParameter("@FornitoreEsterno", IIf(String.IsNullOrEmpty(FornitoreEsterno), DBNull.Value, FornitoreEsterno)))
                _par.Add(New SqlClient.SqlParameter("@Commerciale", IIf(String.IsNullOrEmpty(Commerciale), DBNull.Value, Commerciale)))
                _par.Add(New SqlClient.SqlParameter("@Referente", IIf(String.IsNullOrEmpty(Referente), DBNull.Value, Referente)))
                _par.Add(New SqlClient.SqlParameter("@Superpartes", IIf(String.IsNullOrEmpty(Superpartes), DBNull.Value, Superpartes)))
                _par.Add(New SqlClient.SqlParameter("@EnteConvenzionato", IIf(String.IsNullOrEmpty(EnteConvenzionato), DBNull.Value, EnteConvenzionato)))
                _par.Add(New SqlClient.SqlParameter("@Gestore", IIf(String.IsNullOrEmpty(Gestore), DBNull.Value, Gestore)))
                _par.Add(New SqlClient.SqlParameter("@Regione", IIf(String.IsNullOrEmpty(regione), DBNull.Value, regione)))
                _par.Add(New SqlClient.SqlParameter("@Provincia", IIf(String.IsNullOrEmpty(provincia), DBNull.Value, provincia)))
                _par.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(comune), DBNull.Value, comune)))
                _par.Add(New SqlClient.SqlParameter("@NumeroPratica", IIf(String.IsNullOrEmpty(NumeroPratica), DBNull.Value, NumeroPratica)))
                _par.Add(New SqlClient.SqlParameter("@DataSinistroDal", If(IsDate(DataSinistroDal), DirectCast(CDate(DataSinistroDal), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataSinistroAL", If(IsDate(DataSinistroAL), DirectCast(CDate(DataSinistroAL), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataChiusuraDal", If(IsDate(DataChiusuraDal), DirectCast(CDate(DataChiusuraDal), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataChiusuraAl", If(IsDate(DataChiusuraAl), DirectCast(CDate(DataChiusuraAl), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@Chiamante", IIf(String.IsNullOrEmpty(Chiamante), DBNull.Value, Chiamante)))
                _par.Add(New SqlClient.SqlParameter("@ModuloSA", IIf(String.IsNullOrEmpty(ModuloSA), DBNull.Value, ModuloSA)))
                _par.Add(New SqlClient.SqlParameter("@Verbalizzante", IIf(String.IsNullOrEmpty(Verbalizzante), DBNull.Value, Verbalizzante)))
                _par.Add(New SqlClient.SqlParameter("@IdStatoDocumento", IIf(String.IsNullOrEmpty(StatoPratica), DBNull.Value, StatoPratica)))

                _par.Add(New SqlClient.SqlParameter("@DataRichiestaVerbaleDal", If(IsDate(DataRichiestaVerbaleDal), DirectCast(CDate(DataRichiestaVerbaleDal), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataRichiestaVerbaleAl", If(IsDate(DataRichiestaVerbaleAl), DirectCast(CDate(DataRichiestaVerbaleAl), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataRichiestaVerbaleVuota", IIf(Not DataRichiestaVerbaleVuota, DBNull.Value, 1)))

                _par.Add(New SqlClient.SqlParameter("@DataAcquisizioneVerbaleDal", If(IsDate(DataAcquisizioneVerbaleDal), DirectCast(CDate(DataAcquisizioneVerbaleDal), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataAcquisizioneVerbaleAl", If(IsDate(DataAcquisizioneVerbaleAl), DirectCast(CDate(DataAcquisizioneVerbaleAl), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataAcquisizioneVerbaleVuota", IIf(Not DataAcquisizioneVerbaleVuota, DBNull.Value, 1)))

                _par.Add(New SqlClient.SqlParameter("@DataAcquisizioneFotoDal", If(IsDate(DataAcquisizioneFotoDal), DirectCast(CDate(DataAcquisizioneFotoDal), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataAcquisizioneFotoAl", If(IsDate(DataAcquisizioneFotoAl), DirectCast(CDate(DataAcquisizioneFotoAl), Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@DataAcquisizioneFotoVuota", IIf(Not DataAcquisizioneFotoVuota, DBNull.Value, 1)))

                _par.Add(New SqlClient.SqlParameter("@ModuloFirmatoSulPosto", If(ModuloFirmatoSulPosto.HasValue, DirectCast(ModuloFirmatoSulPosto.Value, Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@ConVeicoli", If(ConVeicoli.HasValue, DirectCast(ConVeicoli.Value, Object), DBNull.Value)))
                _par.Add(New SqlClient.SqlParameter("@TargaVeicolo", IIf(String.IsNullOrEmpty(targa), DBNull.Value, targa)))
                _par.Add(New SqlClient.SqlParameter("@TelaioVeicolo", IIf(String.IsNullOrEmpty(telaio), DBNull.Value, telaio)))
                _par.Add(New SqlClient.SqlParameter("@DM460", IIf(Not DM460, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffarioTipoIncidente", IIf(String.IsNullOrEmpty(TipoIncidente), DBNull.Value, TipoIncidente)))
                _par.Add(New SqlClient.SqlParameter("@CodStampa", CodStampa))


                _DS = DM.GetDataSetByProcedure("up_StatistichePratiche", _par)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function


        Public Shared Function StatisticheACI(ByVal Report As String, _
                                 ByVal DataDal As String, _
                                 ByVal DataAL As String, _
                                 ByVal CodRuolo As String
                                 ) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try

                Select Case Report

                    ''###########################################################################################
                    ''Pratiche del giorno
                    ''###########################################################################################

                    Case "PraticheDelGiorno"

                        With _par
                            .Add(New SqlClient.SqlParameter("@DataDal", CDate(DataDal)))
                            .Add(New SqlClient.SqlParameter("@DataAl", CDate(DataAL)))
                            '.Add(New SqlClient.SqlParameter("@ResocontoGiornaliero", 1))
                            '.Add(New SqlClient.SqlParameter("@Andamento", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoPerProvincia", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoPerOperatore", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoTipiChiamanti", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoFotoPratiche", 0))
                            If CodRuolo = "ACI" Then
                                .Add(New SqlClient.SqlParameter("@Filtro", "ACI"))
                            Else
                                .Add(New SqlClient.SqlParameter("@Filtro", DBNull.Value))
                            End If

                        End With

                        _DS = DM.GetDataSetByProcedure("up_CruscottoStatistichePratiche_Giornaliero", _par)

                        '    '###########################################################################################
                        '    'Statistiche Tipi Chiamanti
                        '    '###########################################################################################
                        'Case "ResocontoPerOperatore"

                        '    With _par
                        '        .Add(New SqlClient.SqlParameter("@DataDal", CDate(DataDal)))
                        '        .Add(New SqlClient.SqlParameter("@DataAl", CDate(DataAL)))
                        '        .Add(New SqlClient.SqlParameter("@ResocontoGiornaliero", 0))
                        '        .Add(New SqlClient.SqlParameter("@Andamento", 0))
                        '        .Add(New SqlClient.SqlParameter("@ResocontoPerProvincia", 0))
                        '        .Add(New SqlClient.SqlParameter("@ResocontoPerOperatore", 0))
                        '        .Add(New SqlClient.SqlParameter("@ResocontoTipiChiamanti", 1))
                        '        .Add(New SqlClient.SqlParameter("@ResocontoFotoPratiche", 0))
                        '        .Add(New SqlClient.SqlParameter("@Filtro", DBNull.Value))
                        '    End With

                        '    _DS = DM.GetDataSetByProcedure("up_CruscottoStatistichePratiche_Operatore", _par)

                        '###########################################################################################
                        'Statistiche Foto pratiche
                        '###########################################################################################
                    Case "ResocontoFotoPratiche"

                        With _par
                            .Add(New SqlClient.SqlParameter("@DataDal", CDate(DataDal)))
                            .Add(New SqlClient.SqlParameter("@DataAl", CDate(DataAL)))
                            '.Add(New SqlClient.SqlParameter("@ResocontoGiornaliero", 0))
                            '.Add(New SqlClient.SqlParameter("@Andamento", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoPerProvincia", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoPerOperatore", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoTipiChiamanti", 0))
                            '.Add(New SqlClient.SqlParameter("@ResocontoFotoPratiche", 1))
                            If CodRuolo = "ACI" Then
                                .Add(New SqlClient.SqlParameter("@Filtro", "ACI"))
                            Else
                                .Add(New SqlClient.SqlParameter("@Filtro", DBNull.Value))
                            End If
                        End With

                        _DS = DM.GetDataSetByProcedure("up_CruscottoStatistichePratiche_FotoPratiche", _par)
                End Select



            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function

        Public Shared Function StatisticheCorpi(ByVal Report As String, _
                                       ByVal DataSinistroDal As String, _
                                       ByVal DataSinistroAL As String, _
                                       ByVal Corpo As String, _
                                       ByVal NascondiCorpiSenzaInterventi As Boolean _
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
                _par.Add(New SqlClient.SqlParameter("@Corpo", IIf(String.IsNullOrEmpty(Corpo), DBNull.Value, Corpo)))
                _par.Add(New SqlClient.SqlParameter("@NascondiCorpiSenzaInterventi", NascondiCorpiSenzaInterventi.ToBit))


                _DS = DM.GetDataSetByProcedure("up_StatisticheCorpi", _par)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function


        Public Shared Function StatisticheRichiestaVerbale(ByVal Report As String, _
                                         ByVal DataSinistroDal As String, _
                                         ByVal DataSinistroAL As String, _
                                         ByVal Comune As String, _
                                         ByVal TipoFornitore As String, _
                                         ByVal IDStatoProforma As String, _
                                         ByVal Verbalizzante As String, _
                                         ByVal RespCivile As Boolean, _
                                         ByVal NoRespCivile As Boolean, _
                                         ByVal InfraGruppo As Boolean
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
                _par.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(Comune), DBNull.Value, Comune)))
                _par.Add(New SqlClient.SqlParameter("@TipoFornitore", IIf(String.IsNullOrEmpty(TipoFornitore), DBNull.Value, TipoFornitore)))
                _par.Add(New SqlClient.SqlParameter("@IDStatoProforma", IIf(String.IsNullOrEmpty(IDStatoProforma), DBNull.Value, IDStatoProforma)))
                _par.Add(New SqlClient.SqlParameter("@ResponsabileCivile", IIf(Not RespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@NoResponsabileCivile", IIf(Not NoRespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@Infragruppo", IIf(Not InfraGruppo, DBNull.Value, 1)))


                _DS = DM.GetDataSetByProcedure("up_StatisticheRichiestaVerbale", _par)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function



        Public Shared Function StatisticheProforme(ByVal Report As String, _
                                                 ByVal NumeroPratica As String, _
                                                 ByVal DataSinistroDal As String, _
                                                 ByVal DataSinistroAL As String, _
                                                 ByVal CLO As String, _
                                                 ByVal regione As String, _
                                                 ByVal provincia As String, _
                                                 ByVal comune As String, _
                                                 ByVal assicurazione As String, _
                                                 ByVal tipologia As String, _
                                                 ByVal numeroproforma As String, _
                                                 ByVal dataproformaDal As String, _
                                                 ByVal dataproformaAl As String, _
                                                 ByVal importoDa As String, _
                                                 ByVal importoA As String, _
                                                 ByVal StatoProforma As String, _
                                                 ByVal numerofattura As String, _
                                                 ByVal datafattura As String, _
                                                 ByVal assicurazioneliquidato As String, _
                                                 ByVal targa As String, _
                                                 ByVal telaio As String, _
                                                 ByVal RespCivile As Boolean, _
                                                 ByVal NoRespCivile As Boolean, _
                                                 ByVal GruppoAssicurativo As String, _
                                                 ByVal InfraGruppo As Boolean, _
                                                 ByVal Gestore As String, _
                                                 ByVal Chiamante As String) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try

                _par.Add(New SqlClient.SqlParameter("@NumeroPratica", IIf(String.IsNullOrEmpty(NumeroPratica), DBNull.Value, NumeroPratica)))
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
                _par.Add(New SqlClient.SqlParameter("@CLO", IIf(String.IsNullOrEmpty(CLO), DBNull.Value, CLO)))
                _par.Add(New SqlClient.SqlParameter("@Regione", IIf(String.IsNullOrEmpty(regione), DBNull.Value, regione)))
                _par.Add(New SqlClient.SqlParameter("@Provincia", IIf(String.IsNullOrEmpty(provincia), DBNull.Value, provincia)))
                _par.Add(New SqlClient.SqlParameter("@Comune", IIf(String.IsNullOrEmpty(comune), DBNull.Value, comune)))
                _par.Add(New SqlClient.SqlParameter("@Assicurazione", IIf(String.IsNullOrEmpty(assicurazione), DBNull.Value, assicurazione)))
                _par.Add(New SqlClient.SqlParameter("@IDTipologia", IIf(String.IsNullOrEmpty(tipologia), DBNull.Value, tipologia)))
                _par.Add(New SqlClient.SqlParameter("@NumeroProforma", IIf(String.IsNullOrEmpty(numeroproforma), DBNull.Value, numeroproforma)))
                If IsDate(dataproformaDal) Then
                    _par.Add(New SqlClient.SqlParameter("@DataProformaDal", CDate(dataproformaDal)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataProformaDal", DBNull.Value))
                End If
                If IsDate(dataproformaAl) Then
                    _par.Add(New SqlClient.SqlParameter("@DataProformaAl", CDate(dataproformaAl)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataProformaAl", DBNull.Value))
                End If
                If IsNumeric(importoDa) Then
                    _par.Add(New SqlClient.SqlParameter("@ImportoProformaDa", CDec(importoDa)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@ImportoProformaDa", DBNull.Value))
                End If
                If IsNumeric(importoA) Then
                    _par.Add(New SqlClient.SqlParameter("@ImportoProformaA", CDec(importoA)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@ImportoProformaA", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@IDStato", IIf(String.IsNullOrEmpty(StatoProforma), DBNull.Value, StatoProforma)))
                _par.Add(New SqlClient.SqlParameter("@NumeroFattura", IIf(String.IsNullOrEmpty(numerofattura), DBNull.Value, numerofattura)))
                If IsDate(datafattura) Then
                    _par.Add(New SqlClient.SqlParameter("@DataFattura", CDate(datafattura)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DataFattura", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@AssicurazioneLiquidatrice", IIf(String.IsNullOrEmpty(assicurazioneliquidato), DBNull.Value, assicurazioneliquidato)))
                _par.Add(New SqlClient.SqlParameter("@TargaVeicolo", IIf(String.IsNullOrEmpty(targa), DBNull.Value, targa)))
                _par.Add(New SqlClient.SqlParameter("@TelaioVeicolo", IIf(String.IsNullOrEmpty(telaio), DBNull.Value, telaio)))
                _par.Add(New SqlClient.SqlParameter("@ResponsabileCivile", IIf(Not RespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@NoResponsabileCivile", IIf(Not NoRespCivile, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@GruppoAssicurativo", IIf(String.IsNullOrEmpty(GruppoAssicurativo), DBNull.Value, GruppoAssicurativo)))
                _par.Add(New SqlClient.SqlParameter("@Infragruppo", IIf(Not InfraGruppo, DBNull.Value, 1)))

                _par.Add(New SqlClient.SqlParameter("@Gestore", IIf(String.IsNullOrEmpty(Gestore), DBNull.Value, Gestore)))
                _par.Add(New SqlClient.SqlParameter("@Chiamante", IIf(String.IsNullOrEmpty(Chiamante), DBNull.Value, Chiamante)))

                _DS = DM.GetDataSetByProcedure("up_StatisticheProforme", _par)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function

        Public Shared Function EntiNonConvenzionati(ByVal IdRegione As Integer?, ByVal IDProvincia As Integer?, ByVal Nominativo As String) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)

            Try
                If IdRegione.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", IdRegione.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", DBNull.Value))
                End If
                If IDProvincia.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", IDProvincia.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
                End If
                If Not String.IsNullOrEmpty(Nominativo) Then
                    _par.Add(New SqlClient.SqlParameter("@Nominativo", Nominativo))
                Else
                    _par.Add(New SqlClient.SqlParameter("@Nominativo", DBNull.Value))
                End If
                _DS = DM.GetDataSetByProcedure("up_GetEntiNonConvenzionati", _par)
                _DS.Tables(0).TableName = "EntiNonConvenzionati_Enti"


            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS


        End Function

        Public Shared Function StatisticheEntiGestori(ByVal Gestore As String, _
                                                         ByVal DataSinistroDal As String, _
                                                         ByVal DataSinistroAL As String, _
                                                         ByVal StatoPratica As String, _
                                                         ByVal StatoProforma As String, _
                                                         ByVal ConVeicoli As Boolean, _
                                                         ByVal SenzaVeicoli As Boolean) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try

                _par.Add(New SqlClient.SqlParameter("@Gestore", IIf(String.IsNullOrEmpty(Gestore), DBNull.Value, Gestore)))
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
                _par.Add(New SqlClient.SqlParameter("@IdStatoPratica", IIf(String.IsNullOrEmpty(StatoPratica), DBNull.Value, StatoPratica)))
                _par.Add(New SqlClient.SqlParameter("@IdStatoProforma", IIf(String.IsNullOrEmpty(StatoProforma), DBNull.Value, StatoProforma)))
                _par.Add(New SqlClient.SqlParameter("@ConVeicoli", IIf(Not ConVeicoli, DBNull.Value, 1)))
                _par.Add(New SqlClient.SqlParameter("@SenzaVeicoli", IIf(Not SenzaVeicoli, DBNull.Value, 1)))

                _DS = DM.GetDataSetByProcedure("up_StatisticheEntiGestori", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function
        Public Shared Function StatisticheGruppiAssicurativi(ByVal IDGruppo As String, _
                                                 ByVal IDAssicurazione As String, _
                                                 ByVal DallaData As String, _
                                                 ByVal AllaData As String, _
                                                 ByVal MostraImporti As Boolean, _
                                                 ByVal UsaTariffarioStandard As Boolean) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@IdGruppo", IIf(String.IsNullOrEmpty(IDGruppo), DBNull.Value, IDGruppo)))
                _par.Add(New SqlClient.SqlParameter("@IdAssicurazione", IIf(String.IsNullOrEmpty(IDAssicurazione), DBNull.Value, IDAssicurazione)))

                If IsDate(DallaData) Then
                    _par.Add(New SqlClient.SqlParameter("@DallaData", CDate(DallaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
                End If
                If IsDate(AllaData) Then
                    _par.Add(New SqlClient.SqlParameter("@AllaData", CDate(AllaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@MostraImporti", MostraImporti.ToBit))
                _par.Add(New SqlClient.SqlParameter("@UsaTariffarioStandard", UsaTariffarioStandard.ToBit))

                _DS = DM.GetDataSetByProcedure("up_StatisticheGruppiAssicurativi", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function

        Public Shared Function StatisticheGruppiAssicurativiPerCompetenza(ByVal IDGruppo As String, _
                                                        ByVal IDAssicurazione As String, _
                                                        ByVal DallaData As String, _
                                                        ByVal AllaData As String, _
                                                        ByVal MostraImporti As Boolean, _
                                                 ByVal UsaTariffarioStandard As Boolean) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@IdGruppo", IIf(String.IsNullOrEmpty(IDGruppo), DBNull.Value, IDGruppo)))
                _par.Add(New SqlClient.SqlParameter("@IdAssicurazione", IIf(String.IsNullOrEmpty(IDAssicurazione), DBNull.Value, IDAssicurazione)))

                If IsDate(DallaData) Then
                    _par.Add(New SqlClient.SqlParameter("@DallaData", CDate(DallaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
                End If
                If IsDate(AllaData) Then
                    _par.Add(New SqlClient.SqlParameter("@AllaData", CDate(AllaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@MostraImporti", MostraImporti.ToBit))
                _par.Add(New SqlClient.SqlParameter("@UsaTariffarioStandard", UsaTariffarioStandard.ToBit))

                _DS = DM.GetDataSetByProcedure("up_StatisticheGruppiAssicurativiPerCompetenza", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function
        Public Shared Function StatisticheCompagnieAssicurative(ByVal IDGruppo As String, _
                                                 ByVal IDAssicurazione As String, _
                                                 ByVal DallaData As String, _
                                                 ByVal AllaData As String, _
                                                 ByVal MostraImporti As Boolean, _
                                                 ByVal UsaTariffarioStandard As Boolean) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@IdGruppo", IIf(String.IsNullOrEmpty(IDGruppo), DBNull.Value, IDGruppo)))
                _par.Add(New SqlClient.SqlParameter("@IdAssicurazione", IIf(String.IsNullOrEmpty(IDAssicurazione), DBNull.Value, IDAssicurazione)))

                If IsDate(DallaData) Then
                    _par.Add(New SqlClient.SqlParameter("@DallaData", CDate(DallaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
                End If
                If IsDate(AllaData) Then
                    _par.Add(New SqlClient.SqlParameter("@AllaData", CDate(AllaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@MostraImporti", MostraImporti.ToBit))
                _par.Add(New SqlClient.SqlParameter("@UsaTariffarioStandard", UsaTariffarioStandard.ToBit))

                _DS = DM.GetDataSetByProcedure("up_StatisticheCompagnieAssicurative", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function
        Public Shared Function StatisticheRiepilogoCompagnie(ByVal IDGruppo As String, _
                                                 ByVal IDAssicurazione As String, _
                                                 ByVal DallaData As String, _
                                                 ByVal AllaData As String) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@IdGruppo", IIf(String.IsNullOrEmpty(IDGruppo), DBNull.Value, IDGruppo)))
                _par.Add(New SqlClient.SqlParameter("@IdAssicurazione", IIf(String.IsNullOrEmpty(IDAssicurazione), DBNull.Value, IDAssicurazione)))

                If IsDate(DallaData) Then
                    _par.Add(New SqlClient.SqlParameter("@DallaData", CDate(DallaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
                End If
                If IsDate(AllaData) Then
                    _par.Add(New SqlClient.SqlParameter("@AllaData", CDate(AllaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
                End If

                _DS = DM.GetDataSetByProcedure("up_StatisticheRiepilogoCompagnie", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS

        End Function
      
        Public Shared Function StatisticheControlloTerritorio(ByVal IDRegione As String, _
                                                 ByVal DallaData As String, _
                                                 ByVal AllaData As String, _
                                                 ByVal MostraImporti As Boolean) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@IDRegione", IIf(String.IsNullOrEmpty(IDRegione), DBNull.Value, IDRegione)))
              
                If IsDate(DallaData) Then
                    _par.Add(New SqlClient.SqlParameter("@DallaData", CDate(DallaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
                End If
                If IsDate(AllaData) Then
                    _par.Add(New SqlClient.SqlParameter("@AllaData", CDate(AllaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@MostraImporti", MostraImporti.ToBit))
          
                _DS = DM.GetDataSetByProcedure("up_StatisticheControlloTerritorio", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS


        End Function

        Public Shared Function StatisticheConvenzioniScadute(ByVal IDRegione As String, _
                                                    ByVal DallaData As String, _
                                                    ByVal AllaData As String) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                _par.Add(New SqlClient.SqlParameter("@IDRegione", IIf(String.IsNullOrEmpty(IDRegione), DBNull.Value, IDRegione)))

                If IsDate(DallaData) Then
                    _par.Add(New SqlClient.SqlParameter("@DallaData", CDate(DallaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@DallaData", DBNull.Value))
                End If
                If IsDate(AllaData) Then
                    _par.Add(New SqlClient.SqlParameter("@AllaData", CDate(AllaData)))
                Else
                    _par.Add(New SqlClient.SqlParameter("@AllaData", DBNull.Value))
                End If

                _DS = DM.GetDataSetByProcedure("up_StatisticheConvenzioniScadute", _par, 300)

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try

            Return _DS


        End Function

        Public Shared Function StatisticheVerbaliRichiesti(ByVal IdRegione As Integer?, ByVal IDProvincia As Integer?, ByVal IDComune As Integer?, ByVal DallaData As Date, ByVal AllaData As Date, ByVal IDTipoFornitore As Integer?) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try
                If IdRegione.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", IdRegione.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IdRegione", DBNull.Value))
                End If
                If IDProvincia.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", IDProvincia.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDProvincia", DBNull.Value))
                End If
                If IDComune.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDComune", IDComune.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDComune", DBNull.Value))
                End If
                _par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                _par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))
                'If IDTipoFornitore.HasValue Then
                '    _par.Add(New SqlClient.SqlParameter("@IDTipoFornitore", IDTipoFornitore.Value))
                'Else
                '    _par.Add(New SqlClient.SqlParameter("@IDTipoFornitore", DBNull.Value))
                'End If


                _DS = DM.GetDataSetByProcedure("up_GetVerbaliRichiesti", _par)
                _DS.Tables(0).TableName = "Titolo"
                _DS.Tables(1).TableName = "Dettaglio"
                _DS.Tables(2).TableName = "GraficoAcquisizioni"
                _DS.Tables(3).TableName = "GraficoLiquidazioni"

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _DS


        End Function

        Public Shared Function StatisticheRifiuti(ByVal DallaData As Date, ByVal AllaData As Date, ByVal IDFornitore As Integer?, ByVal IDGestore As Integer?) As DataSet

            Dim DM As New DataManager
            Dim _DS As DataSet = Nothing
            Dim _par As New List(Of SqlClient.SqlParameter)
            Try

                _par.Add(New SqlClient.SqlParameter("@DallaData", DallaData))
                _par.Add(New SqlClient.SqlParameter("@AllaData", AllaData))

                If IDFornitore.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDFornitore", IDFornitore.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDFornitore", DBNull.Value))
                End If
                If IDGestore.HasValue Then
                    _par.Add(New SqlClient.SqlParameter("@IDGestore", IDGestore.Value))
                Else
                    _par.Add(New SqlClient.SqlParameter("@IDGestore", DBNull.Value))
                End If

                _DS = DM.GetDataSetByProcedure("up_StatisticheRifiuti", _par)
                _DS.Tables(0).TableName = "Titolo"
                _DS.Tables(1).TableName = "ListaFornitori"
                _DS.Tables(2).TableName = "DettagioPratiche"
                _DS.Tables(3).TableName = "DettaglioReport"

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _DS


        End Function
    End Class
End Namespace

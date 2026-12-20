Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Imports System.Configuration

Namespace Controller.Documenti.Componenti

    Public Class AccontoController
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Acconto As Acconto) As Acconto
            Dim _StrSql As StringBuilder
            If _Acconto.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM AccontiFornitori Where IDAccontoFornitore=" & _Acconto.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Acconto.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Acconto = Inserisci(DM, _Acconto)
            End If
            Return _Acconto
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Acconto As Acconto) As Acconto
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Acconto.IdUtenteCreazione.HasValue Then _Acconto.IdUtenteCreazione = _Acconto.IdUtente
                If Not _Acconto.DataCreazione.HasValue Then _Acconto.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM AccontiFornitori Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Acconto.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Acconto.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Acconto
        End Function

        Public Shared Function GetAccontiFornitoriPagamento(ByVal IDFornitore As Integer, ByVal IDPagamento As Integer?) As List(Of Acconto)
            Dim _AccontiFornitori As New List(Of Acconto)
            Dim _StrSql As StringBuilder = Nothing


            _StrSql = New StringBuilder

            _StrSql.Append(" Select AF.*,VF.Cognome,case when iddatidocgenerante is null then 'Acconto' else (select 'Residuo pagamento N. '+numero+'/'+convert(varchar(50),anno)+' (periodo dal '+convert(varchar(50),CompetenzaDal,105)+' al '+convert(varchar(50),CompetenzaAl,105)+')' from VistaPagamenti where iddatidocumento=iddatidocgenerante) end as Oggetto ")
            _StrSql.Append(" from  ")
            _StrSql.Append(" AccontiFornitori AF ")
            _StrSql.Append(" INNER JOIN VistaFornitori VF ON AF.IDFornitore=VF.IDFornitore")
            _StrSql.Append(" where  ")
            _StrSql.Append(" AF.IDFornitore=" & IDFornitore.ToString)
            If IDPagamento.HasValue Then
                _StrSql.Append(" and AF.IDDatiDocPagamento=" & IDPagamento.ToString)
            Else
                _StrSql.Append(" and AF.IDDatiDocPagamento is null")
            End If
            _StrSql.Append(" and AF.cancellato=0")
            _StrSql.Append(" order by AF.dataAcconto")

            If _StrSql IsNot Nothing Then
                Dim dm As New DataManager
                Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
                Dim _Acconto As Acconto
                For Each DR As DataRow In DT.Rows
                    _Acconto = New Acconto
                    _Acconto.GetOggetto(DR)
                    _Acconto.Fornitore.GetOggetto(DR) ' = Controller.Supporto.Anagrafica.FornitoreController.getOggetto(_Acconto.Fornitore.ID)
                    _Acconto.Fornitore.Persona.GetOggetto(DR)
                    _AccontiFornitori.Add(_Acconto)
                Next
                dm.Dispose()

            End If

            Return _AccontiFornitori
        End Function


        Public Shared Function GetAccontoResiduo(ByVal dm As DataManager, ByVal IDPagamento As Integer?) As Acconto
            Dim _StrSql As StringBuilder = Nothing
            Dim _Acconto As Acconto = Nothing

            _StrSql = New StringBuilder

            _StrSql.Append(" Select * ")
            _StrSql.Append(" from  ")
            _StrSql.Append(" AccontiFornitori ")
            _StrSql.Append(" where  ")
            _StrSql.Append(" IDDatiDocGenerante=" & IDPagamento.ToString)
            _StrSql.Append(" and cancellato=0")

            If _StrSql IsNot Nothing Then
                Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    _Acconto = New Acconto
                    _Acconto.GetOggetto(DR)
                    _Acconto.Fornitore = Controller.Supporto.Anagrafica.FornitoreController.getOggetto(_Acconto.Fornitore.ID)
                Next
            End If

            Return _Acconto
        End Function

    End Class
End Namespace

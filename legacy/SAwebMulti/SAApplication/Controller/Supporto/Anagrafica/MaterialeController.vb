Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Namespace Controller.Supporto.Anagrafica

    Public Class MaterialeController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Materiale As Materiale) As Materiale
            Dim _StrSql As StringBuilder
            If (_Materiale.ID > 0 AndAlso Not _Materiale.IDPratica.HasValue AndAlso Not _Materiale.IDFornitore.HasValue) OrElse _Materiale.IDScaricoMateriale.HasValue OrElse _Materiale.IDCaricoMateriale.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    If Not _Materiale.IDPratica.HasValue Then
                        If _Materiale.IDFornitore.HasValue Then
                            _StrSql = New StringBuilder("SELECT * FROM CaricoMateriali Where IDCaricoMateriale=" & _Materiale.IDCaricoMateriale)
                        Else
                            _StrSql = New StringBuilder("SELECT * FROM TipiMateriali Where IDTipoMateriale=" & _Materiale.ID)
                        End If

                    Else
                        _StrSql = New StringBuilder("SELECT * FROM ScaricoMateriali Where IDScaricoMateriale=" & _Materiale.IDScaricoMateriale)
                    End If

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Materiale.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _Materiale = Inserisci(DM, _Materiale)
            End If
            Return _Materiale
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Materiale As Materiale) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Materiale As Materiale) As Materiale
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Materiale.IdUtenteCreazione.HasValue Then _Materiale.IdUtenteCreazione = _Materiale.IDUtente
                If Not _Materiale.DataCreazione.HasValue Then _Materiale.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                If Not _Materiale.IDPratica.HasValue Then
                    If _Materiale.IDFornitore.HasValue Then
                        _StrSql = New StringBuilder("SELECT * FROM CaricoMateriali Where 1=2")
                    Else
                        _StrSql = New StringBuilder("SELECT * FROM Materiali Where 1=2")
                    End If

                Else
                    _StrSql = New StringBuilder("SELECT * FROM ScaricoMateriali where 1=2")
                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Materiale.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                If Not _Materiale.IDPratica.HasValue Then
                    If _Materiale.IDFornitore.HasValue Then
                        _Materiale.IDCaricoMateriale = CInt(DM.ExScalarSql("select @@identity"))
                    Else
                        _Materiale.ID = CInt(DM.ExScalarSql("select @@identity"))
                    End If

                Else
                    _Materiale.IDScaricoMateriale = CInt(DM.ExScalarSql("select @@identity"))
                End If

            End If
            Return _Materiale
        End Function

#End Region
#Region "Shared"
        Public Shared Function GetMateriali(ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal IdPratica As Integer?, ByVal IDFornitore As Integer?) As List(Of Materiale)
            Dim _StrSql As New StringBuilder
            Dim _Lista As New List(Of Materiale)
            Dim DM As New DataManager()
            Try
                _Lista = MaterialeController.GetMateriali(DM, IDCollegamentoPraticaFornitore, IdPratica, IDFornitore)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Lista
        End Function


        Public Shared Function GetMateriali(ByVal DM As DataManager, ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal IdPratica As Integer?, ByVal IDFornitore As Integer?) As List(Of Materiale)
            Dim _StrSql As New StringBuilder
            Dim _Lista As New List(Of Materiale)
         
                _StrSql.Append("select *")

                If IdPratica.HasValue Then


                    _StrSql.Append(" ,isnull((select sum(Valore)")
                    _StrSql.Append(" from")
                    _StrSql.Append(" (")
                    _StrSql.Append(" select IDTipoMateriale,IDFornitore, sum(Valore) as Valore")
                    _StrSql.Append(" from  CaricoMateriali c")
                    _StrSql.Append(" group by IDTipoMateriale,IDFornitore")
                    _StrSql.Append(" union all")
                    _StrSql.Append(" select IDTipoMateriale,IDFornitore, -sum(ValoreScaricato)")
                    _StrSql.Append(" from ScaricoMateriali s")
                    _StrSql.Append(" where s.IDDatiDocPratica<>sm.IDDatiDocPratica")
                    If IDCollegamentoPraticaFornitore.HasValue Then _StrSql.Append(" and s.IDDatiDocPratica<>" & IDCollegamentoPraticaFornitore.Value)
                    _StrSql.Append(" and s.cancellato=0")
                    _StrSql.Append(" group by IDTipoMateriale,IDFornitore")
                    _StrSql.Append(" ) residui")
                    _StrSql.Append(" where sm.IDTipoMateriale=residui.IDTipoMateriale and sm.IDFornitore=residui.IDFornitore")
                    _StrSql.Append(" group by IDTipoMateriale,IDFornitore")
                    _StrSql.Append(" ),0) as ValoreResiduo ")
                End If

                _StrSql.Append("from TipiMateriali m")
                If IdPratica.HasValue Then
                    _StrSql.Append(" left outer JOIN ScaricoMateriali sm ON m.IDTipoMateriale=sm.IDTipoMateriale AND sm.cancellato=0")
                    If IDFornitore.HasValue Then _StrSql.Append(" and sm.IdFornitore=" & IDFornitore.ToString)
                    _StrSql.Append(" AND sm.IDDatiDocPratica=" & IdPratica)
                    If IDCollegamentoPraticaFornitore.HasValue Then
                        _StrSql.Append(" AND sm.IDCollegamentoPraticaFornitore=" & IDCollegamentoPraticaFornitore)
                    Else
                        _StrSql.Append(" AND sm.IDCollegamentoPraticaFornitore=-1")
                    End If
            End If
            _StrSql.Append(" order by TipoMateriale")
            _Lista = MaterialeController.GetLista(DM, _StrSql.ToString)
            Return _Lista
        End Function

        Public Shared Function GetMateriali(ByVal IDFornitore As Integer) As List(Of Materiale)
            Dim _StrSql As New StringBuilder
            Dim _Lista As New List(Of Materiale)
            Dim DM As New DataManager()
            Try
                _StrSql.Append("select " & IDFornitore & " ,TM.IDTipoMateriale,TipoMateriale,isnull(Carico,0)-isnull(S.Scarico,0) as ValoreResiduo")
                _StrSql.Append(" from")
                _StrSql.Append(" TipiMateriali TM")
                _StrSql.Append(" LEFT OUTER JOIN ")
                _StrSql.Append(" 	(")
                _StrSql.Append(" 		select IDFornitore ,IDTipoMateriale,isnull(Sum(Valore),0) Carico")
                _StrSql.Append(" 		from")
                _StrSql.Append(" 		CaricoMateriali  ")
                _StrSql.Append(" 		where")
                _StrSql.Append(" 		 IDFornitore=" & IDFornitore)
                _StrSql.Append(" 		group by IDFornitore,IDTipoMateriale")
                _StrSql.Append(" 	) CM on TM.IDTipoMateriale=CM.IDTipoMateriale ")
                _StrSql.Append(" LEFT OUTER JOIN ")
                _StrSql.Append(" 	(")
                _StrSql.Append(" 		select IDFornitore ,IDTipoMateriale,isnull(Sum(ValoreScaricato),0) Scarico")
                _StrSql.Append(" 		 from")
                _StrSql.Append(" 		ScaricoMateriali")
                _StrSql.Append(" 		where ")
                _StrSql.Append(" 		IDFornitore=" & IDFornitore)
                _StrSql.Append(" 		group by IDFornitore,IDTipoMateriale")
                _StrSql.Append(" 	) S ON TM.IDTipoMateriale=S.IDTipoMateriale ")
                _Lista = MaterialeController.GetLista(DM, _StrSql.ToString)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Lista
        End Function



        Public Shared Function GetMateriali() As List(Of Materiale)
            Dim _StrSql As New StringBuilder
            Dim _Lista As New List(Of Materiale)
            Dim DM As New DataManager()
            Try
                _StrSql.Append("select * from TipiMateriali")
                _StrSql.Append(" Order by TipoMateriale")
                _Lista = MaterialeController.GetLista(DM, _StrSql.ToString)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Lista
        End Function


        Private Shared Function GetLista(ByVal Dm As DataManager, ByVal _StrSql As String) As List(Of Materiale)
            Dim _Materiali As New List(Of Materiale)
            Dim _Materiale As Materiale
          
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _Materiale = New Materiale
                    _Materiale.GetOggetto(DR)
                    _Materiali.Add(_Materiale)
                Next
           
            Return _Materiali
        End Function




#End Region

        Public GetMate As IEnumerable(Of Materiale) = From mat In GetMateriali()

    End Class
End Namespace

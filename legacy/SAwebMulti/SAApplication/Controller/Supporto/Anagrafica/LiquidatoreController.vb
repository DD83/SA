Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica

    Public Class LiquidatoreController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Liquidatore As Liquidatore) As Liquidatore
            Dim _StrSql As StringBuilder
            If _Liquidatore.ID.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else

                    _StrSql = New StringBuilder("SELECT * FROM Liquidatori Where IDLiquidatore=" & _Liquidatore.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Liquidatore.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _Liquidatore = Inserisci(DM, _Liquidatore)
            End If
            Return _Liquidatore
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Liquidatore As Liquidatore) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Liquidatore As Liquidatore) As Liquidatore
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Liquidatore.IdUtenteCreazione.HasValue Then _Liquidatore.IdUtenteCreazione = _Liquidatore.IDUtente
                If Not _Liquidatore.DataCreazione.HasValue Then _Liquidatore.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))

                _StrSql = New StringBuilder("SELECT * FROM Liquidatori Where 1=2")

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Liquidatore.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Liquidatore.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _Liquidatore
        End Function

        Public Shared Function getOggetto(ByVal _IDLiquidatore As Integer?) As Liquidatore
            Dim DM As New DataManager
            Dim _Liquidatore As Liquidatore = Nothing
            Try
                _Liquidatore = getOggetto(DM, _IDLiquidatore)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Liquidatore
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IDLiquidatore As Integer?) As Liquidatore
            Dim _StrSql As StringBuilder
            Dim _Liquidatore As Liquidatore
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder("SELECT * FROM Liquidatori  with(nolock) Where IDLiquidatore=" & _IDLiquidatore)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Liquidatore = New Liquidatore
                    _Liquidatore.GetOggetto(DT.Rows(0))
                    _Liquidatore.Fornitore = FornitoreController.getOggetto(_Liquidatore.Fornitore.ID)
                Else
                    Throw New GretaEasyEccezione("Oggetto non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Liquidatore
        End Function
#End Region
#Region "Shared"

        Public Shared Function GetLiquidatori(ByVal _Denominazione As String, ByVal _top As Integer?) As List(Of Liquidatore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" l.*, Denominazione=l.Cognome+isnull(' ' + l.nome,'')+' - '+ f.Nominativo ")
            _StrSql.Append(" from Liquidatori l ")
            _StrSql.Append(" inner join VistaFornitori f on l.idcentroliquidazione=f.idfornitore ")
            _StrSql.Append(" where 1=1 ")
            If _Denominazione IsNot Nothing AndAlso _Denominazione.Trim.Length > 0 Then _StrSql.Append(" AND l.Cognome+isnull(' ' + l.nome,'')+' - '+ f.Nominativo like '%" & _Denominazione.Replace("'", "''") & "%'")
            _StrSql.Append(" Order by l.Cognome,l.nome,f.Nominativo ")

            Return LiquidatoreController.GetLista(_StrSql.ToString)
        End Function


        Public Shared Function GetLiquidatoriCentro(ByVal IDCentroLiquidazione As Integer?) As List(Of Liquidatore)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from Liquidatori rf where 1=1")
            If IDCentroLiquidazione.HasValue Then _StrSql.Append(" and rf.IDCentroLiquidazione=" & IDCentroLiquidazione.ToString)

            Return LiquidatoreController.GetLista(_StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of Liquidatore)
            Dim Liquidatori As New List(Of Liquidatore)
            Dim _Liquidatore As Liquidatore
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _Liquidatore = New Liquidatore
                    _Liquidatore.GetOggetto(DR)
                    _Liquidatore.Fornitore = FornitoreController.getOggetto(_Liquidatore.Fornitore.ID)
                    Liquidatori.Add(_Liquidatore)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return Liquidatori
        End Function


#End Region

    End Class
End Namespace

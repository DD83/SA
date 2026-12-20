Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Controller.Supporto.Anagrafica
Namespace Controller.Supporto.Anagrafica
    Public Class RifiutoController
#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Rifiuto As Rifiuto) As Rifiuto
            Dim _StrSql As StringBuilder
            If _Rifiuto.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    If _Rifiuto.IDCollegamentoPraticaFornitore.HasValue Then
                        _StrSql = New StringBuilder("SELECT * FROM CaricoRifiuti Where IDCaricoRifiuto=" & _Rifiuto.ID)
                    Else
                        _StrSql = New StringBuilder("SELECT * FROM ScaricoRifiuti Where IDScaricoRifiuto=" & _Rifiuto.ID)
                    End If

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Rifiuto.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                End If
            Else
                _Rifiuto = Inserisci(DM, _Rifiuto)
            End If
            Return _Rifiuto
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Rifiuto As Rifiuto) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Rifiuto As Rifiuto) As Rifiuto
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Rifiuto.IdUtenteCreazione.HasValue Then _Rifiuto.IdUtenteCreazione = _Rifiuto.IDUtente
                If Not _Rifiuto.DataCreazione.HasValue Then _Rifiuto.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                If _Rifiuto.IDPratica.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM CaricoRifiuti Where 1=2")
                Else
                    _StrSql = New StringBuilder("SELECT * FROM ScaricoRifiuti where 1=2")
                End If

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Rifiuto.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)

                _Rifiuto.ID = CInt(DM.ExScalarSql("select @@identity"))

            End If
            Return _Rifiuto
        End Function

#End Region
#Region "Shared"

        Public Shared Function GetRifiuti(ByVal IDFornitore As Integer, ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal Pericolose As Boolean?) As List(Of Rifiuto)
            Dim _StrSql As New StringBuilder
            Dim _Rifiuti As New List(Of Rifiuto)
            Dim DM As New DataManager
            Try

                _Rifiuti = GetRifiuti(DM, IDFornitore, IDCollegamentoPraticaFornitore, Pericolose)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Rifiuti
        End Function

        Public Shared Function GetRifiuti(ByVal Dm As DataManager, ByVal IDFornitore As Integer, ByVal IDCollegamentoPraticaFornitore As Integer?, ByVal Pericolose As Boolean?) As List(Of Rifiuto)
            Dim _StrSql As New StringBuilder
            Dim _Rifiuti As New List(Of Rifiuto)

            Dim _Forn As Fornitore = FornitoreController.getOggetto(Dm, IDFornitore)
            _StrSql.Append("select TR.*,IDCollegamentoPraticaFornitore,IDCaricoRifiuto,IDDatiDocPratica," & IDFornitore & " as IDFornitore,KgCaricoRifiuto from")
            _StrSql.Append(" TipiRifiuti TR")
            If _Forn.TipoFornitore.Codice = "CLO" Then
                _StrSql.Append(" LEFT OUTER JOIN")
            Else
                _StrSql.Append(" INNER JOIN")
            End If
            _StrSql.Append(" CaricoRifiuti  CR ON TR.IDTipoRifiuto=CR.IDTipoRifiuto")
            _StrSql.Append(" AND CR.IDFornitore=" & IDFornitore)
            _StrSql.Append("  AND CR.IDCollegamentoPraticaFornitore=" & If(IDCollegamentoPraticaFornitore.HasValue, IDCollegamentoPraticaFornitore.ToString, "-1"))
            _StrSql.Append(" where (CR.Cancellato=0 OR CR. Cancellato is null)")
            If Pericolose.HasValue Then _StrSql.Append(" AND Pericoloso=" & Pericolose.ToBit)
            If _Forn.TipoFornitore.Codice = "CLO" Then _StrSql.Append(" AND VisibileDaCLO=1")
            _StrSql.Append(" Order by Ordine")
            _Rifiuti = RifiutoController.GetLista(Dm, _StrSql.ToString)
            Return _Rifiuti
        End Function

        Public Shared Function GetRifiuti() As List(Of Rifiuto)
            Dim _StrSql As New StringBuilder
            Dim _Rifiuti As New List(Of Rifiuto)
            Dim DM As New DataManager
            Try
                _StrSql.Append("select * from")
                _StrSql.Append(" TipiRifiuti TR")
                _StrSql.Append(" INNER  JOIN CaricoRifiuti  CR ON TR.IDTipoRifiuto=CR.IDTipoRifiuto")
                _StrSql.Append(" INNER  JOIN Fornitori  F ON CR.IDFornitore=F.IDFornitore")
                _StrSql.Append(" INNER  JOIN Utenti  U ON F.IDUtente=U.IDUtente")
                _StrSql.Append(" where (CR.Cancellato=0 OR CR. Cancellato is null)")
                _StrSql.Append(" Order by CR.DataInserimento")
                _Rifiuti = RifiutoController.GetLista(DM, _StrSql.ToString)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Rifiuti
        End Function
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of Rifiuto)

            Dim _Rifiuto As Rifiuto
            Dim _Rifiuti As New List(Of Rifiuto)
          
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    _Rifiuto = New Rifiuto
                    _Rifiuto.GetOggetto(DR)
                    _Rifiuto.TipoRifiuto.GetOggetto(DR)
                    _Rifiuto.Fornitore.GetOggetto(DR)
                    _Rifiuti.Add(_Rifiuto)
                Next
           
            Return _Rifiuti
        End Function
        Public GetListaRifiuti As IEnumerable(Of Rifiuto) = From mat In GetRifiuti()
#End Region



    End Class
End Namespace

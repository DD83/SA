Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Utility
Imports System.Text
Imports System.Reflection
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports CarlosAg.ExcelXmlWriter
Namespace Controller
    Public Class RicercaController

#Region "Costruttori"
        Public Shared Function getOggettoPerDefinizione(ByVal _IDRicerca As Integer?) As Ricerca
            Dim dm As New DataManager
            Dim _Ricerca As New Ricerca
            Dim _StrSql As New StringBuilder("SELECT * From Ricerche R with(nolock) ")
            _StrSql.Append(" Where R.IDRicerca = " & _IDRicerca)
            Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count() > 0 Then
                Dim dr As DataRow = DT.Rows(0)
                With _Ricerca
                    .ID = dr("IDRicerca")
                    .Codice = dr("CodiceRicerca")
                    .Descrizione = dr("Nome").ToString
                    If Not String.IsNullOrEmpty(dr("DataCancellazione").ToString) Then .DataCancellazione = dr("DataCancellazione")
                    .OggettoRicercaNome = dr("Oggetto")
                    .TipoRicercaControllerNome = dr("Controller")
                    .MetodoRicerca = dr("Metodo")
                End With
            Else
                Throw New GretaEasyEccezione("Ricerca non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Ricerca
        End Function

        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IdUtente As Integer?, ByVal _IDRicerca As Integer?) As Ricerca
            Dim _Ricerca As New Ricerca
            _Ricerca.IDUtente = _IdUtente
            Dim _StrSql As New StringBuilder("SELECT * From Ricerche R with(nolock) ")
            '_StrSql.Append(" INNER JOIN VistaDestinatariRicerche VDR ON VDR.IDRicerca=R.IDRicerca")
            _StrSql.Append(" Where R.IDRicerca=" & _IDRicerca)
            '_StrSql.Append(" AND VDR.IDDestinatario=" & _IdUtente)
            _Ricerca = getRicerca(_Ricerca, DM, _StrSql)
            Return _Ricerca
        End Function
        Public Shared Function getOggetto(ByVal _IdUtente As Integer?, ByVal _IDCommittente As Integer?, ByVal _CodiceRicerca As String) As Ricerca
            Dim DM As New DataManager
            Dim _Ricerca As Ricerca = Nothing
            Try
                _Ricerca = getOggetto(DM, _IdUtente, _IDCommittente, _CodiceRicerca)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Ricerca
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal _IdUtente As Integer?, ByVal _IDCommittente As Integer?, ByVal _CodiceRicerca As String) As Ricerca
            Dim _Ricerca As New Ricerca
            _Ricerca.Codice = _CodiceRicerca
            _Ricerca.IDUtente = _IdUtente
            Dim _StrSql As New StringBuilder("SELECT * From Ricerche R with(nolock) ")
            '_StrSql.Append(" INNER JOIN VistaDestinatariRicerche VDR ON VDR.IDRicerca=R.IDRicerca")
            _StrSql.Append(" Where R.CodiceRicerca='" & _CodiceRicerca.Replace("'", "''") & "'")
            _StrSql.Append(" AND (R.IDCommittente=" & _IDCommittente.ToString & " OR R.IDCommittente is null) ")
            '_StrSql.Append(" AND VDR.IDDestinatario=" & _IdUtente.ToString())
            _Ricerca = getRicerca(_Ricerca, DM, _StrSql)
            Return _Ricerca
        End Function

        Private Shared Function getRicerca(ByVal _Ricerca As Ricerca, ByVal _dm As DataManager, ByVal _StrSql As StringBuilder) As Ricerca
            If _dm Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NULL)
            Dim DT As DataTable = _dm.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count() > 0 Then
                _Ricerca.GetOggetto(DT.Rows(0))
                _Ricerca.CampiRicerca = CaricaCampi(_dm, _Ricerca, "R")
                _Ricerca.CampiVisualizzati = CaricaCampi(_dm, _Ricerca, "V")
                _Ricerca.CampiVisualizzatiExcel = CaricaCampi(_dm, _Ricerca, "E")
                _Ricerca.OggettoRicerca = CaricaOggetto(_Ricerca)
                _Ricerca.TipoRicercaController = CaricaTipoController(_Ricerca)
            Else
                Throw New GretaEasyEccezione("Ricerca non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Ricerca
        End Function
#End Region
#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Ricerca As Ricerca) As Ricerca
            Dim _StrSql As StringBuilder
            If _Ricerca.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM Ricerche  with(nolock) Where IDRicerca=" & _Ricerca.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Ricerca.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _Ricerca = Inserisci(DM, _Ricerca)
            End If
            Return _Ricerca
        End Function

        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Ricerca As Ricerca) As Boolean
            Return False
        End Function

        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _Ricerca As Ricerca) As Ricerca
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            If Not _Ricerca.DataCreazione.HasValue Then _Ricerca.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Dim _StrSql As New StringBuilder("SELECT * FROM Ricerche  with(nolock) where 1=2")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _Ricerca.PutOggetto(DR)
            DT.Rows.Add(DR)
            DM.UpdateDataTable(DT, _StrSql.ToString)
            _Ricerca.ID = CInt(DM.ExScalarSql("select @@identity"))

            Return _Ricerca
        End Function

        Public Shared Function Stampa(ByVal DM As DataManager, ByVal _Ricerca As Ricerca) As Byte()

            Return Nothing
        End Function

        Public Shared Function Ricerca(ByVal DM As DataManager, ByVal _Ricerca As Ricerca) As System.Collections.Generic.List(Of IOggetto)
            Return Nothing
        End Function

#End Region
#Region "Metodi"
        Private Shared Function CaricaCampi(ByVal DM As DataManager, ByVal _Ricerca As Ricerca, ByVal Tipo As String) As List(Of Campo)
            Dim _StrSql As New StringBuilder
            Dim _ListaCampi As New List(Of Campo)
            _StrSql.Append("SELECT Campo,TipoCampo,Filler,DefaultValue,TipoControllo,Label,Ordine,Colonne FROM RicercheCampi  with(nolock) Where IDRicerca=" & _Ricerca.ID)
            Select Case Tipo.ToUpper
                Case "R".ToUpper
                    _StrSql.Append(" AND DaRicercare=1")
                Case "V".ToUpper
                    _StrSql.Append(" AND DaVisualizzare=1")
                Case "E".ToUpper
                    _StrSql.Append(" AND DaVisualizzareExcel=1")
            End Select
            _StrSql.Append(" Order By Ordine")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _campo As New Campo
                _campo.Nome = DR("Campo").ToString
                _campo.Filler = DR("Filler").ToString
                _campo.DefaultValue = DR("DefaultValue").ToString
                _campo.Controllo = DR("TipoControllo").ToString
                _campo.TipoCampo = DR("TipoCampo").ToString
                _campo.Label = DR("Label").ToString
                If DR("Colonne") IsNot DBNull.Value Then _campo.Colonne = DR("Colonne")
                _ListaCampi.Add(_campo)
            Next
            Return _ListaCampi
        End Function
        Private Shared Function CaricaOggetto(ByVal _Ricerca As Ricerca) As IDinamica
            Dim _OggettoGreta As IOggetto
            Dim _TipoOggetto As Type = Type.GetType(_Ricerca.OggettoRicercaNome)
            Dim _ctr As ConstructorInfo = _TipoOggetto.GetConstructor(Type.EmptyTypes)
            _OggettoGreta = DirectCast(_ctr.Invoke(New Object() {}), IDinamica)
            Return _OggettoGreta
        End Function
        Private Shared Function CaricaTipoController(ByVal _Ricerca As Ricerca) As Type
            Return Type.GetType(_Ricerca.TipoRicercaControllerNome.Trim)
        End Function
        Public Shared Function GetCampiRicerca(ByVal DM As DataManager, ByVal _Ricerca As Ricerca, ByVal Tipo As String) As List(Of Campo)

            Dim _Campi As List(Of Campo)

            'Dim _ListaCampi As List(Of String) = Nothing
            Dim _PropertyInfo As PropertyInfo
            Select Case Tipo.ToUpper
                Case "R".ToUpper
                    _Campi = _Ricerca.CampiRicerca

                Case "V".ToUpper
                    _Campi = _Ricerca.CampiVisualizzati
                Case Else
                    _Campi = _Ricerca.CampiVisualizzatiExcel

            End Select


            For Each _Campo As Campo In _Campi
                _PropertyInfo = GetProperty(_Ricerca.OggettoRicerca, _Campo.Nome)
                '_PropertyInfo = Utility.GestioneOgetti.getProprieta(_Ricerca.OggettoRicerca, _Campo.Nome)
                If _PropertyInfo IsNot Nothing Then
                    For Each att As Attribute In MetadataTypeAttribute.GetCustomAttributes(_PropertyInfo)
                        Select Case True
                            Case att.GetType Is GetType(UIHintAttribute)
                                If String.IsNullOrEmpty(_Campo.Controllo) Then _Campo.Controllo = TryCast(att, UIHintAttribute).UIHint
                            Case att.GetType Is GetType(DisplayNameAttribute)
                                If String.IsNullOrEmpty(_Campo.Label) Then _Campo.Label = TryCast(att, DisplayNameAttribute).DisplayName
                            Case att.GetType Is GetType(DefaultValueAttribute)
                                If String.IsNullOrEmpty(_Campo.DefaultValue) Then _Campo.DefaultValue = TryCast(att, DefaultValueAttribute).Value
                            Case att.GetType Is GetType(RequiredAttribute)
                                _Campo.Obbligatorio = True
                            Case att.GetType Is GetType(CategoryAttribute)
                                _Campo.TipoCampo = TryCast(att, CategoryAttribute).Category
                                'Case att.GetType Is GetType(Utility.BinderAttribute)
                                '    _Campo.Filler = TryCast(att, Utility.BinderAttribute).Binder
                        End Select
                    Next
                    '_Campi.Add(_Campo)
                End If
            Next
            Return _Campi
        End Function
        Private Shared Function GetProperty(ByVal _Oggetto As Object, ByVal _Proprieta As String) As PropertyInfo
            Dim _TipoOggetto As Type = _Oggetto.GetType()
            Dim _Campo As String = ""
            Dim _ObjAppo As Object = Nothing
            Dim _PropertyInfo As PropertyInfo = Nothing

            If _Proprieta.Contains(".") Then
                _Campo = _Proprieta.Substring(0, _Proprieta.IndexOf("."))
                _Proprieta = _Proprieta.Substring(_Proprieta.IndexOf(".") + 1)
                'propinfo2=nothing
                Dim _PropInfo2 As PropertyInfo = _TipoOggetto.GetProperty(_Campo, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
                If _PropInfo2 Is Nothing Then Return Nothing
                _ObjAppo = _PropInfo2.GetValue(_Oggetto, Nothing)
                If _ObjAppo Is Nothing Then _ObjAppo = Activator.CreateInstance(_PropInfo2.PropertyType)
                If Not GetType(IList).IsAssignableFrom(_ObjAppo.GetType) Then _PropertyInfo = GetProperty(_ObjAppo, _Proprieta)
            Else
                _Campo = _Proprieta
                _PropertyInfo = _TipoOggetto.GetProperty(_Campo, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
            End If

            Return _PropertyInfo

        End Function
        Public Shared Sub EsportaRicercaInExcel(Of T)(ByVal Lista As List(Of T), ByVal Campi As List(Of Campo), ByVal io As System.IO.Stream)

            Dim book As New Workbook()
            Dim sheet As Worksheet = book.Worksheets.Add("Export")
            Dim row As WorksheetRow = sheet.Table.Rows.Add()

            Dim style As WorksheetStyle = book.Styles.Add("MyHeader")
            style.Font.Bold = True
            style.Font.FontName = "Verdana"
            style.Font.Color = "#808080"
            style.Interior.Color = "#91AEFB"
            style.Interior.Pattern = StyleInteriorPattern.Solid
            SetExcelBorder(style.Borders)
            style = book.Styles.Add("Data")
            style.Font.Bold = False
            style.Font.FontName = "Verdana"
            style.Interior.Pattern = StyleInteriorPattern.Solid
            SetExcelBorder(style.Borders)
            For Each _Campo As Campo In Campi
                row.Cells.Add(New WorksheetCell(_Campo.Label, "MyHeader"))
            Next
            For Each _Elem As T In Lista
                row = sheet.Table.Rows.Add()
                For Each _Campo As Campo In Campi
                    Dim Props() As String = _Campo.Nome.Split(".")
                    Dim isList As Boolean = False
                    Dim obj As Object = _Elem
                    For Each Prop As String In Props
                        obj = GestioneOgetti.LeggiProprieta(obj, Prop)
                        If obj Is Nothing Then
                            obj = ""
                            Exit For
                        Else
                            'ae:oscuramento Password 08mag2013
                            If Prop = "Password" Then
                                obj = "*******"
                            End If
                            '-----------------------

                            isList = GetType(IList).IsAssignableFrom(obj.GetType)
                            If isList Then
                                Dim l As List(Of Object) = obj
                                'Dim o As Object = GestioneOgetti.ListToString(l, _Campo.Nome.Substring(_Campo.Nome.IndexOf(Prop) + Prop.Length + 1))
                                obj = GestioneOgetti.ListToString(l, _Campo.Nome.Substring(_Campo.Nome.IndexOf(Prop) + Prop.Length + 1))
                                Exit For
                            End If
                        End If
                    Next
                    Dim cell As WorksheetCell = row.Cells.Add()
                    cell.StyleID = "Data"
                    cell.Data.Text = obj.ToString
                Next
            Next
            book.Save(io)

        End Sub
        Private Shared Sub SetExcelBorder(ByVal Borders As WorksheetStyleBorderCollection)
            Dim BorderStyle As WorksheetStyleBorder = Borders.Add()
            BorderStyle.Position = StylePosition.Bottom
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Top
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Left
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Right
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1

        End Sub
#End Region

#Region "Liste"
        Public Shared Function RicercaRicerche(ByVal DM As DataManager, ByVal _IDUtente As Integer?, ByVal _IDCommittente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Ricerca)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim l As New List(Of Ricerca)
            Dim _Ricerca As Ricerca
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select ")
            _StrSql.Append(" IDRicerca,")
            _StrSql.Append(" CodiceRicerca ,")
            _StrSql.Append(" Nome ")
            _StrSql.Append(" from Ricerche with(nolock) ")
            _StrSql.Append(" where 1 =1 ")
            '_StrSql.Append(" and IDCommittente = " & _IDCommittente.Value.ToString)

            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Codice".ToLower
                        _StrSql.Append(" AND CodiceRicerca='" & _HashTable(Prop).ToString & "'")
                End Select
            Next

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each dr As DataRow In DT.Rows
                _Ricerca = New Ricerca
                _Ricerca.GetOggetto(dr)
                l.Add(_Ricerca)
            Next
            Return l
        End Function

        Public Shared Function ListaRicercheCampi(ByVal DM As DataManager, ByVal IDRicerca As Integer?) As List(Of Campo)
            Dim l As New List(Of Campo)
            Dim _RicercaCampo As Campo
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select *")
            _StrSql.Append(" from RicercheCampi with(nolock) ")
            _StrSql.Append(" where 1=1")
            _StrSql.Append(" and IDRicerca = " & IDRicerca)
            Dim dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each dr As DataRow In dt.Rows
                _RicercaCampo = New Campo
                With _RicercaCampo
                    .ID = dr("IDRicercaCampo")
                    .Nome = dr("Campo").ToString
                    If Not IsDBNull(dr("TipoCampo")) Then .TipoCampo = dr("TipoCampo")
                    .DaRicercare = dr("DaRicercare")
                    .DaVisualizzare = dr("DaVisualizzare")
                    If Not IsDBNull(dr("TipoControllo")) Then .TipoControllo = dr("TipoControllo")
                    If Not IsDBNull(dr("DefaultValue")) Then .DefaultValue = dr("DefaultValue")
                    If Not IsDBNull(dr("Label")) Then .Label = dr("Label")
                    If Not IsDBNull(dr("Filler")) Then .Filler = dr("Filler")
                    If Not IsDBNull(dr("Ordine")) Then .Ordine = dr("Ordine")
                    If Not IsDBNull(dr("Colonne")) Then .Colonne = dr("Colonne")
                End With
                l.Add(_RicercaCampo)
            Next
            Return l
        End Function
#End Region
    End Class
End Namespace

Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.Reflection
Imports SAControl
Imports System.ComponentModel
Imports SAApplication.Utility
Imports SAApplication.Oggetti
Imports SAControl.Controlli
Imports SAControl.Componenti
Public Class StrumentiControllo

    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal hash As Hashtable, ByVal vuoto As Boolean) As ListItemCollection
        Return RiempiListe(list, hash, vuoto, False)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal hash As Hashtable, ByVal vuoto As Boolean, ByVal svuota As Boolean) As ListItemCollection
        If svuota Then list.Clear()

        If vuoto Then list.Add(New ListItem("", ""))
        For Each chiave As String In hash.Keys
            list.Add(New ListItem(hash(chiave), chiave))
        Next
        Return list
    End Function

    Public Shared Function RiempiListe(ByVal ddl As DropDownList, ByVal DT As DataTable, ByVal vuoto As Boolean) As ListItemCollection
        Return RiempiListe(ddl.Items, DT, vuoto, True)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal DT As DataTable, ByVal vuoto As Boolean) As ListItemCollection
        Return RiempiListe(list, DT, vuoto, True)
    End Function
    Public Shared Function RiempiListe(ByVal ddl As DropDownList, ByVal DT As DataTable, ByVal vuoto As Boolean, ByVal svuota As Boolean) As ListItemCollection
        Return RiempiListe(ddl.Items, DT, vuoto, svuota)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal DT As DataTable, ByVal vuoto As Boolean, ByVal svuota As Boolean) As ListItemCollection
        If svuota Then list.Clear()
        If vuoto Then list.Add(New ListItem("", ""))

        For Each DR As DataRow In DT.Rows
            list.Add(New ListItem(DR(1).ToString, DR(0).ToString))
        Next
        Return list
    End Function

    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As Array, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean) As ListItemCollection
        Return RiempiListe(list, _Oggetti, ID, Valore, vuoto, False)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As Array, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean, ByVal svuota As Boolean) As ListItemCollection
        Return RiempiListe(list, _Oggetti, ID, Valore, vuoto, svuota, "")
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As Array, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean, ByVal svuota As Boolean, ByVal CampoToolTip As String) As ListItemCollection
        Return RiempiListe(list, _Oggetti, ID, Valore, vuoto, svuota, CampoToolTip, Nothing)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As Array, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean, ByVal svuota As Boolean, ByVal CampoToolTip As String, ByVal MaxLunghezzaDescrizione As Integer?) As ListItemCollection
        Return RiempiListe(list, ArrayList.Adapter(_Oggetti), ID, Valore, vuoto, svuota, CampoToolTip, MaxLunghezzaDescrizione)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As ArrayList, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean) As ListItemCollection
        Return RiempiListe(list, _Oggetti, ID, Valore, vuoto, False)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As ArrayList, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean, ByVal svuota As Boolean) As ListItemCollection
        Return RiempiListe(list, _Oggetti, ID, Valore, vuoto, svuota, False)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As ArrayList, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean, ByVal svuota As Boolean, ByVal CampoToolTip As String) As ListItemCollection
        Return RiempiListe(list, _Oggetti, ID, Valore, vuoto, svuota, CampoToolTip, Nothing)
    End Function
    Public Shared Function RiempiListe(ByVal list As ListItemCollection, ByVal _Oggetti As ArrayList, ByVal ID As String, ByVal Valore As String, ByVal vuoto As Boolean, ByVal svuota As Boolean, ByVal CampoToolTip As String, ByVal MaxLunghezzaDescrizione As Integer?) As ListItemCollection
        If svuota Then list.Clear()
        If vuoto Then list.Add(New ListItem("", ""))

        Dim _Item As ListItem
        For Each _Oggetto As IOggetto In _Oggetti
            Dim _TipoOggetto As Type = _Oggetto.GetType()

            _Item = New ListItem
            _Item.Value = GestioneOgetti.LeggiProprieta(_Oggetto, ID).ToString

            Dim Testo As String = GestioneOgetti.LeggiProprieta(_Oggetto, Valore).ToString
            If MaxLunghezzaDescrizione.HasValue AndAlso Testo.Length > MaxLunghezzaDescrizione Then
                _Item.Text = Testo.Substring(0, MaxLunghezzaDescrizione)
            Else
                _Item.Text = Testo
            End If

            If Not String.IsNullOrEmpty(CampoToolTip) Then
                Dim TestoToolTip As String
                Try
                    If CampoToolTip <> Valore Then
                        TestoToolTip = GestioneOgetti.LeggiProprieta(_Oggetto, CampoToolTip).ToString
                    Else
                        TestoToolTip = Testo
                    End If
                    _Item.Attributes("title") = TestoToolTip
                Catch
                End Try
            End If

            list.Add(_Item)
        Next
        Return list
    End Function

   

    Public Shared Function RiempiAutoCompleter(ByVal list As ControlCollection, ByVal _Oggetti As ArrayList, ByVal ID As String, ByVal Valore As String) As ControlCollection
        Dim lit As LiteralControl
        Dim IDValore As String
        Dim Value As String
        For Each _Oggetto As IOggetto In _Oggetti
            Dim _TipoOggetto As Type = _Oggetto.GetType()
            lit = New LiteralControl
            IDValore = GestioneOgetti.LeggiProprieta(_Oggetto, ID).ToString
            Value = GestioneOgetti.LeggiProprieta(_Oggetto, Valore).ToString
            lit.ID = IDValore & "|" & Value
            lit.Text = "<div>" & Value & "</div>"
            list.Add(lit)
        Next
        Return list
    End Function
    Public Shared Function RiempiAutoCompleter(ByVal list As ControlCollection, ByVal _Oggetti As Array, ByVal ID As String, ByVal Valore As String) As ControlCollection

        Return StrumentiControllo.RiempiAutoCompleter(list, ArrayList.Adapter(_Oggetti), ID, Valore)
    End Function

    Public Shared Function RiempiOggetto(ByVal _ControlFather As Control, ByVal _obj As Object) As Object
        Dim TipoOggetto As Type = _obj.GetType
        'Dim Val As Object
        For Each _Control As Control In _ControlFather.Controls
            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                Dim _GeControl As IGeControllo = DirectCast(_Control, IGeControllo)
                If (Not IsNothing(_GeControl.CampoDB) AndAlso _GeControl.CampoDB <> "") Then
                    GestioneOgetti.ScriviProprieta(_obj, _GeControl.CampoDB, _GeControl.ValoreDB)
                    'Dim PropEntity As System.Reflection.PropertyInfo = TipoOggetto.GetProperty(_GeControl.CampoDB)
                    'Val = StrumentiControllo.ChangeType(_GeControl.ValoreDB, PropEntity.PropertyType)
                    'PropEntity.SetValue(_obj, Val, Nothing)
                End If
            ElseIf _Control.Controls.Count > 0 Then
                _obj = StrumentiControllo.RiempiOggetto(_Control, _obj)
            End If
        Next
        Return _obj
    End Function

    Public Shared Sub Bindatore(ByVal DT As DataTable, ByVal Container As Control)
        If DT.Rows.Count = 0 Then Throw New SAApplication.Eccezioni.GretaEasyEccezione("DataTable Vuoto", SAApplication.Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
        Bindatore(DT.Rows(0), Container)
    End Sub

    Public Shared Sub Bindatore(ByVal DR As DataRow, ByVal Container As Control)
        For Each _Control As Control In Container.Controls
            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                Dim _GeControl As IGeControllo = DirectCast(_Control, IGeControllo)
                If (Not IsNothing(_GeControl.CampoDB) AndAlso _GeControl.CampoDB <> "") AndAlso SAApplication.DataUtility.EsisteCampoDB(DR, _GeControl.CampoDB) Then
                    If DR(_GeControl.CampoDB) IsNot DBNull.Value Then
                        If DR.Table.Columns(_GeControl.CampoDB).DataType Is GetType(Boolean) Then
                            _GeControl.ValoreDB = Convert.ToByte(DR(_GeControl.CampoDB))
                        Else
                            _GeControl.ValoreDB = DR(_GeControl.CampoDB)
                        End If

                    End If

                End If
            End If
            If _Control.Controls.Count > 0 Then
                StrumentiControllo.Bindatore(DR, _Control)
            End If
        Next
    End Sub

    Public Shared Sub Bindatore(ByVal _Oggetto As IOggetto, ByVal Container As Control)
        For Each _Control As Control In Container.Controls
            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                Dim _GeControl As IGeControllo = DirectCast(_Control, IGeControllo)
                If (Not IsNothing(_GeControl.CampoDB) AndAlso _GeControl.CampoDB <> "") Then
                    If Not GestioneOgetti.NothingOrMinValue(GestioneOgetti.LeggiProprieta(_Oggetto, _GeControl.CampoDB)) Then
                        _GeControl.ValoreDB = GestioneOgetti.LeggiProprieta(_Oggetto, _GeControl.CampoDB)
                    Else
                        _GeControl.ValoreDB = Nothing
                    End If
                End If
            End If
            If _Control.Controls.Count > 0 Then
                StrumentiControllo.Bindatore(_Oggetto, _Control)
            End If
        Next
    End Sub

    Public Shared Sub Bindatore(ByVal _Oggetto As Hashtable, ByVal Container As Control)
        For Each _Control As Control In Container.Controls
            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                Dim _GeControl As IGeControllo = DirectCast(_Control, IGeControllo)
                If (Not IsNothing(_GeControl.CampoDB) AndAlso _GeControl.CampoDB <> "") Then
                    If Not GestioneOgetti.NothingOrMinValue(_Oggetto(_GeControl.CampoDB)) Then
                        _GeControl.ValoreDB = _Oggetto(_GeControl.CampoDB)
                    Else
                        _GeControl.ValoreDB = Nothing
                    End If
                End If
            End If
            If _Control.Controls.Count > 0 Then
                StrumentiControllo.Bindatore(_Oggetto, _Control)
            End If
        Next
    End Sub
    Public Shared Sub PulisciCampi(ByVal Container As Control)
        For Each _Control As Control In Container.Controls
            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                Dim _GeControl As IGeControllo = DirectCast(_Control, IGeControllo)
                If (Not IsNothing(_GeControl.CampoDB) AndAlso _GeControl.CampoDB <> "") Then
                    _GeControl.ValoreDB = Nothing
                End If
            End If
            If _Control.Controls.Count > 0 Then
                StrumentiControllo.PulisciCampi(_Control)
            End If
        Next
    End Sub


    Public Shared Function UpdateDataRow(ByVal DR As DataRow, ByVal Container As Control) As DataRow
        'If DT.Rows.Count = 0 Then Throw New SAApplication.Eccezioni.GretaEasyEccezione("DataTable Vuoto", SAApplication.Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
        For Each _Control As Control In Container.Controls
            If TryCast(_Control, IGeControllo) IsNot Nothing Then
                Dim _GeControl As IGeControllo = DirectCast(_Control, IGeControllo)
                If (Not IsNothing(_GeControl.CampoDB) AndAlso _GeControl.CampoDB <> "") AndAlso SAApplication.DataUtility.EsisteCampoDB(DR, _GeControl.CampoDB) Then
                    If IsNothing(_GeControl.ValoreDB) OrElse String.IsNullOrEmpty(_GeControl.ValoreDB.ToString) Then
                        DR(_GeControl.CampoDB) = DBNull.Value
                    Else
                        If DR.Table.Columns(_GeControl.CampoDB).DataType Is GetType(Boolean) Then
                            DR(_GeControl.CampoDB) = CBool(_GeControl.ValoreDB)
                        Else
                            DR(_GeControl.CampoDB) = _GeControl.ValoreDB
                        End If
                    End If
                End If
            End If
            If _Control.Controls.Count > 0 Then
                DR = StrumentiControllo.UpdateDataRow(DR, _Control)
            End If
        Next
        Return DR
    End Function

    Public Shared Function ChangeType(ByVal value As Object, ByVal conversionType As Type) As Object
        If conversionType Is Nothing Then Throw New ArgumentNullException("conversionType")

        Try
            If conversionType.IsGenericType AndAlso conversionType.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                If value Is Nothing Then Return Nothing

                Dim nullableConverter As New NullableConverter(conversionType)
                conversionType = nullableConverter.UnderlyingType

                'ElseIf conversionType.IsGenericType AndAlso conversionType.GetGenericTypeDefinition().Equals(GetType(List(Of ))) Then
                '    Return DirectCast(value, List(Of GretaEntity))
            End If

            Return Convert.ChangeType(value, conversionType)

        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    Public Shared Function RaccogliParametriWhere(ByVal _Control As Control, ByVal _Parametri As Hashtable) As Hashtable
        For Each _ControlFig In _Control.Controls
            Dim _IGeContr As IGeControllo = TryCast(_ControlFig, IGeControllo)
            If _IGeContr IsNot Nothing _
                AndAlso Not String.IsNullOrEmpty(_IGeContr.CampoDB) _
                AndAlso Not String.IsNullOrEmpty(_IGeContr.ValoreDB) Then
                If TypeOf _IGeContr Is GeTextBox Then
                    Select Case DirectCast(_IGeContr, GeTextBox).TipoCampo
                        Case Enumeratori.TipiCampi.Numerico, Enumeratori.TipiCampi.Valuta
                            _Parametri.Add(_IGeContr.CampoDB, Decimal.Parse(_IGeContr.ValoreDB).ToString.Replace(",", "."))
                        Case Enumeratori.TipiCampi.DataBreve
                            _Parametri.Add(_IGeContr.CampoDB, Date.Parse(_IGeContr.ValoreDB).Date.ToShortDateString)
                        Case Else
                            _Parametri.Add(_IGeContr.CampoDB, _IGeContr.ValoreDB.ToString)
                    End Select
                Else
                    _Parametri.Add(_IGeContr.CampoDB, _IGeContr.ValoreDB.ToString)
                End If
            ElseIf _ControlFig.Controls.Count > 0 Then
                _Parametri = RaccogliParametriWhere(_ControlFig, _Parametri)
            End If
        Next
        Return _Parametri
    End Function

    Public Shared Function GetEnum(ByVal _valore As String) As Integer
        Dim enumType As Type = Type.GetType("SAControl.Enumeratori.TipiCampi,SAControl, Version=1.0.0.0")
        Dim enumItem As FieldInfo = enumType.GetField(_valore)
        Return CInt(enumItem.GetValue(enumType))
    End Function

    Public Shared Sub SicurezzaSezioni(ByVal _Control As Control, ByVal SolaLettura As Boolean)
        For Each _Son As Control In _Control.Controls
            If TryCast(_Son, GeSezione) IsNot Nothing Then
                DirectCast(_Son, GeSezione).SolaLettura = SolaLettura
            Else
                SicurezzaSezioni(_Son, SolaLettura)
            End If
        Next
    End Sub

    Public Shared Function RiempiDataRow(ByVal DR As DataRow, ByVal _Control As Control) As DataRow
        For Each _ControlFig As Control In _Control.Controls
            If TryCast(_ControlFig, SAControl.IGeControllo) IsNot Nothing Then
                If Not String.IsNullOrEmpty(DirectCast(_ControlFig, SAControl.IGeControllo).CampoDB) AndAlso Not String.IsNullOrEmpty(DirectCast(_ControlFig, SAControl.IGeControllo).ValoreDB) Then
                    DR(DirectCast(_ControlFig, SAControl.IGeControllo).CampoDB) = DirectCast(_ControlFig, SAControl.IGeControllo).ValoreDB
                ElseIf Not String.IsNullOrEmpty(DirectCast(_ControlFig, SAControl.IGeControllo).CampoDB) Then
                    DR(DirectCast(_ControlFig, SAControl.IGeControllo).CampoDB) = DBNull.Value
                End If

            Else
                If _ControlFig.Controls.Count > 0 Then
                    DR = RiempiDataRow(DR, _ControlFig)
                End If
            End If
        Next
        Return DR
    End Function

    Public Shared Function GetParent(ByVal control As Control, ByVal TipoParent As Type) As Control
        Dim Parente As Control

        If control.Parent IsNot Nothing Then
            If TipoParent.IsAssignableFrom(control.Parent.GetType) Then
                Parente = control.Parent
            Else
                Parente = GetParent(control.Parent, TipoParent)
            End If
            Return Parente
        Else
            Return Nothing
        End If

    End Function

    Public Class GetObjectDaGrid(Of T)
        Dim _Type As Type
        Public Sub New(ByVal _Type As Type)
            Me._Type = _Type
        End Sub
        Public Function GetFigliDaGrid(ByVal GV As GeGridView) As List(Of T)
            Dim _Items As New List(Of T)
            For Each Row As GridViewRow In GV.Rows
                If Row.RowType = DataControlRowType.DataRow Then
                    Dim _Item As T = Activator.CreateInstance(_Type)
                    _Item = StrumentiControllo.RiempiOggetto(Row, _Item)
                    _Items.Add(_Item)
                End If
            Next
            Return _Items
        End Function
    End Class
End Class

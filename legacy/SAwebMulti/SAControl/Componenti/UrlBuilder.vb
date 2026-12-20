Imports System
Imports System.Web
Imports System.Collections.Specialized
Public Class UrlBuilder
    Inherits UriBuilder

    Private _queryString As StringDictionary = Nothing

#Region "Proprietà"
    Public ReadOnly Property QueryString() As StringDictionary
        Get
            If _queryString Is Nothing Then
                _queryString = New StringDictionary()
            End If
            Return _queryString
        End Get
    End Property
    Public Property Pagina() As String
        Get
            Dim path As String = MyBase.Path
            Return path.Substring(path.LastIndexOf("/") + 1)
        End Get
        Set(ByVal value As String)
            Dim path As String = MyBase.Path
            path = path.Substring(0, path.LastIndexOf("/"))
            MyBase.Path = String.Concat(path, "/", value)
        End Set
    End Property

#End Region

#Region "Costruttori"
    Public Sub New()
        MyBase.New()
    End Sub
    Public Sub New(ByVal uri As String)
        MyBase.New(uri)
        PopolaQueryString()
    End Sub
    Public Sub New(ByVal uri As Uri)
        MyBase.New(uri)
        PopolaQueryString()
    End Sub
    'Public Sub New(ByVal schemeName As String, ByVal hostName As String)
    '    MyBase.New(schemeName, hostName)
    'End Sub
    'Public Sub New(ByVal scheme As String, ByVal host As String, ByVal portNumber As Integer)
    '    MyBase.New(scheme, host, portNumber)
    'End Sub
    'Public Sub New(ByVal scheme As String, ByVal host As String, ByVal port As Integer, ByVal pathValue As String)
    '    MyBase.New(scheme, host, port, pathValue)
    'End Sub
    'Public Sub New(ByVal scheme As String, ByVal host As String, ByVal port As Integer, ByVal path As String, ByVal extraValue As String)
    '    MyBase.New(scheme, host, port, path, extraValue)
    'End Sub
    'Public Sub New(ByVal page As UI.Page)
    '    MyBase.New(page.Request.Url.AbsoluteUri)
    '    PopolaQueryString()
    'End Sub



#End Region

#Region "metodi pubblici"
    Public Shadows Function ToString() As String
        GetQueryString()
        Return MyBase.Uri.AbsoluteUri
    End Function

    Public Sub Navigate()
        _Navigate(True)
    End Sub

    Public Sub Navigate(ByVal endResponse As Boolean)
        _Navigate(endResponse)
    End Sub

    Private Sub _Navigate(ByVal endResponse As Boolean)
        Dim uri As String = Me.ToString()
        HttpContext.Current.Response.Redirect(uri, endResponse)
    End Sub

#End Region

#Region "metodi privati"
    Private Sub PopolaQueryString()
        Dim query As String = MyBase.Query
        If query = String.Empty OrElse query Is Nothing Then Exit Sub

        If _queryString Is Nothing Then _queryString = New StringDictionary
        _queryString.Clear()
        query = query.Substring(1) 'rimuove il ?
        Dim coppia() As String = query.Split("&"c)
        For Each s As String In coppia
            Dim paio As String() = s.Split("="c)
            _queryString(paio(0)) = If((paio.Length > 1), paio(1), String.Empty)
        Next

    End Sub

    Private Sub GetQueryString()
        If _queryString Is Nothing Then Return
        Dim conteggio As Integer = _queryString.Count

        If conteggio = 0 Then
            MyBase.Query = String.Empty
            Exit Sub
        End If

        Dim chiavi As String() = New String(conteggio - 1) {}
        Dim valori As String() = New String(conteggio - 1) {}
        Dim coppie As String() = New String(conteggio - 1) {}

        _queryString.Keys.CopyTo(chiavi, 0)
        _queryString.Values.CopyTo(valori, 0)

        For i As Integer = 0 To conteggio - 1
            coppie(i) = String.Concat(chiavi(i), "=", valori(i))
        Next

        MyBase.Query = String.Join("&", coppie)
    End Sub
#End Region


End Class

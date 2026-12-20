#Region "Using directives."
' ---------------------------------------------------------------------- 

Imports System
Imports System.Web
Imports System.Collections.Specialized

' ---------------------------------------------------------------------- 
#End Region


Public Class QueryString
    Implements ICloneable
#Region "Construction."
    ' ------------------------------------------------------------------ 

    ''' <summary> 
    ''' Constructor. 
    ''' </summary> 
    Public Sub New()
        If HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Handler IsNot Nothing AndAlso TypeOf HttpContext.Current.Handler Is System.Web.UI.Page Then
            InternalCurrentPage = TryCast(HttpContext.Current.Handler, System.Web.UI.Page)
            FromUrl(InternalCurrentPage)
        End If
    End Sub

    ''' <summary> 
    ''' Constructor. 
    ''' </summary> 
    Public Sub New(ByVal currentPage As System.Web.UI.Page)
        FromUrl(currentPage)
    End Sub

    ''' <summary> 
    ''' Constructor. 
    ''' </summary> 
    Public Sub New(ByVal url As String)
        FromUrl(url)
    End Sub

    ''' <summary> 
    ''' Constructor. 
    ''' </summary> 
    Public Sub New(ByVal uri As Uri)
        FromUrl(uri.AbsoluteUri)
    End Sub

    ' ------------------------------------------------------------------ 
#End Region

#Region "Public properties."
    ' ------------------------------------------------------------------ 

    ''' <summary> 
    ''' Access an parameter value by the parameter name. 
    ''' </summary> 
    Default Public Property Item(ByVal index As String) As String
        Get
            Return InternalQS(index)
        End Get
        Set(ByVal value As String)
            InternalQS(index) = value
        End Set
    End Property

    ''' <summary> 
    ''' Get the complete string including the BeforeUrl and 
    ''' all current parameters. 
    ''' </summary> 
    Public Property All() As String
        Get
            Return BeforeUrl + Make()
        End Get
        Set(ByVal value As String)
            FromUrl(value)
        End Set
    End Property

    ''' <summary> 
    ''' The URL that comes before the actual name-value pair parameters. 
    ''' </summary> 
    Public Property BeforeUrl() As String
        Get
            Return InternalBeforeUrl
        End Get
        Set(ByVal value As String)
            InternalBeforeUrl = value
        End Set
    End Property

    ' ------------------------------------------------------------------ 
#End Region

#Region "Public operations."

    ''' <summary>
    ''' Appends a query string onto an existing URL. Takes care 
    ''' of worrying about whether to add ecommerciale or interrogativo...
    ''' </summary>
    ''' <param name="url">The URL to be extended.</param>
    ''' <param name="qs">The query string to add.</param>
    ''' <returns>Returns the complete URL.</returns>
    ''' <remarks></remarks>
    Public Shared Function AppendQueryString(ByVal url As String, ByVal qs As String) As String
        Dim result As String = url.TrimEnd("?"c, "&"c)

        If result.IndexOf("?") >= 0 Then
            Return (url & "&") + qs
        Else
            Return (url & "?") + qs
        End If
    End Function

    ''' <summary> 
    ''' Check whether an parameter with a given name exists. 
    ''' </summary> 
    ''' <param name="parameterName">The name of the parameter 
    ''' to check for.</param> 
    ''' <returns>Returns TRUE if the parameter is present and 
    ''' has a non-empty value, returns FALSE otherwise.</returns> 
    Public Function HasParameter(ByVal parameterName As String) As Boolean
        If parameterName Is Nothing OrElse parameterName.Trim().Length <= 0 Then
            Return False
        Else
            parameterName = parameterName.Trim()
            Dim v As String = Me(parameterName)

            If v Is Nothing OrElse v.Trim().Length <= 0 Then
                Return False
            Else
                Return True
            End If
        End If
    End Function

    ''' <summary> 
    ''' Set or replace a single parameter. 
    ''' </summary> 
    ''' <param name="name">The name of the parameter to set.</param> 
    ''' <param name="val">The value of the parameter to set.</param> 
    Public Sub SetParameter(ByVal name As String, ByVal val As String)
        InternalQS(name) = val
    End Sub

    ''' <summary> 
    ''' Removes an parameter (if exists) with the given name. 
    ''' </summary> 
    ''' <param name="name">The name of the parameter to remove.</param> 
    Public Sub RemoveParameter(ByVal name As String)
        InternalQS.Remove(name)
    End Sub

    ''' <summary> 
    ''' Removes all parameters. 
    ''' </summary> 
    Public Sub RemoveAllParameters()
        InternalQS.Clear()
    End Sub

    ''' <summary> 
    ''' Get an parameter value by a given name. 
    ''' </summary> 
    ''' <param name="name">The name of the parameter value to retrieve.</param> 
    ''' <returns>Returns an empty string (NOT null) if the parameter 
    ''' is not found.</returns> 
    Public Function GetParameter(ByVal name As String) As String
        Dim result As String = InternalQS(name)

        If result Is Nothing OrElse result.Length = 0 Then
            If InternalCurrentPage IsNot Nothing AndAlso InternalCurrentPage.Request IsNot Nothing AndAlso InternalCurrentPage.Request.Form IsNot Nothing Then
                result = InternalCurrentPage.Request.Form(name)
            End If

            ' try session, also. 
            If result Is Nothing OrElse result.Length = 0 Then
                If InternalCurrentPage IsNot Nothing AndAlso InternalCurrentPage.Session IsNot Nothing Then
                    Dim o As Object = InternalCurrentPage.Session(name)
                    If o IsNot Nothing Then
                        result = o.ToString()
                    End If
                End If
            End If

            ' Try cookies, also. 
            If result Is Nothing OrElse result.Length = 0 Then
                If InternalCurrentPage IsNot Nothing AndAlso InternalCurrentPage.Request IsNot Nothing AndAlso InternalCurrentPage.Request.Cookies IsNot Nothing Then
                    Dim c As HttpCookie = InternalCurrentPage.Request.Cookies(name)
                    If c IsNot Nothing Then
                        result = c.Value
                    End If
                End If
            End If
        End If

        If result Is Nothing Then
            result = String.Empty
        End If

        Return result
    End Function

    ' ------------------------------------------------------------------ 
#End Region

#Region "Reading from an URL."
    ' ------------------------------------------------------------------ 

    ''' <summary> 
    ''' Parse a query string and insert the found parameters 
    ''' into the collection of this class. 
    ''' </summary> 
    Public Sub FromUrl(ByVal page As System.Web.UI.Page)
        If page IsNot Nothing Then
            InternalCurrentPage = page
            FromUrl(InternalCurrentPage.Request.RawUrl)
        End If
    End Sub

    ''' <summary> 
    ''' Parse a query string and insert the found parameters 
    ''' into the collection of this class. 
    ''' </summary> 
    Public Sub FromUrl(ByVal uri As Uri)
        If uri IsNot Nothing Then
            FromUrl(uri.AbsoluteUri)
        End If
    End Sub

    ''' <summary> 
    ''' Parse a query string and insert the found parameters 
    ''' into the collection of this class. 
    ''' </summary> 
    Public Sub FromUrl(ByVal url As String)
        If url IsNot Nothing Then
            InternalQS.Clear()

            ' store the part before, too. 
            Dim qPos As Integer = url.IndexOf("?")
            If qPos >= 0 Then
                BeforeUrl = url.Substring(0, qPos - 0)
                url = url.Substring(qPos + 1)
            Else
                BeforeUrl = url
            End If

            If url.Length > 0 AndAlso url.Substring(0, 1) = "?" Then
                url = url.Substring(1)
            End If

            ' break the values. 
            Dim pairs As String() = url.Split("&"c)
            For Each pair As String In pairs
                Dim a As String = String.Empty
                Dim b As String = String.Empty

                Dim singular As String() = pair.Split("="c)

                Dim j As Integer = 0
                For Each one As String In singular
                    If j = 0 Then
                        a = one
                    Else
                        b = one
                    End If

                    j += 1
                Next

                ' store. 
                SetParameter(a, HttpUtility.UrlDecode(b))
            Next
        End If
    End Sub

    ' ------------------------------------------------------------------ 
#End Region

#Region "Making a string from the parameters."
    ' ------------------------------------------------------------------ 

    ''' <summary> 
    ''' Build a single string from the current name-value pairs inside 
    ''' this class. 
    ''' </summary> 
    ''' <returns>Returns the complete string.</returns> 
    Public Function Make() As String
        Dim result As String = "?"

        For Each name As String In InternalQS
            Dim val As String = InternalQS(name)

            If val IsNot Nothing AndAlso val.Length > 0 Then
                result += (name & "=") + HttpUtility.UrlEncode(val) & "&"
            End If
        Next

        'return result; 
        Return result.TrimEnd("?"c, "&"c)
    End Function

    ''' <summary> 
    ''' Build a single string from the current name-value pairs inside 
    ''' this class. Replace/add the name-value pairs passed as 
    ''' parameters to this function. 
    ''' </summary> 
    ''' <returns>Returns the complete string.</returns> 
    Public Function Make(ByVal name1 As String, ByVal value1 As String) As String
        Return Make(name1, value1, String.Empty, String.Empty, String.Empty, String.Empty, _
        String.Empty, String.Empty, String.Empty, String.Empty)
    End Function

    ''' <summary> 
    ''' Build a single string from the current name-value pairs inside 
    ''' this class. Replace/add the name-value pair(s) passed as 
    ''' parameters to this function. 
    ''' </summary> 
    ''' <returns>Returns the complete string.</returns> 
    Public Function Make(ByVal name1 As String, ByVal value1 As String, ByVal name2 As String, ByVal value2 As String) As String
        Return Make(name1, value1, name2, value2, String.Empty, String.Empty, _
        String.Empty, String.Empty, String.Empty, String.Empty)
    End Function

    ''' <summary> 
    ''' Build a single string from the current name-value pairs inside 
    ''' this class. Replace/add the name-value pair(s) passed as 
    ''' parameters to this function. 
    ''' </summary> 
    ''' <returns>Returns the complete string.</returns> 
    Public Function Make(ByVal name1 As String, ByVal value1 As String, ByVal name2 As String, ByVal value2 As String, ByVal name3 As String, ByVal value3 As String) As String
        Return Make(name1, value1, name2, value2, name3, value3, _
        String.Empty, String.Empty, String.Empty, String.Empty)
    End Function

    ''' <summary> 
    ''' Build a single string from the current name-value pairs inside 
    ''' this class. Replace/add the name-value pair(s) passed as 
    ''' parameters to this function. 
    ''' </summary> 
    ''' <returns>Returns the complete string.</returns> 
    Public Function Make(ByVal name1 As String, ByVal value1 As String, ByVal name2 As String, ByVal value2 As String, ByVal name3 As String, ByVal value3 As String, _
    ByVal name4 As String, ByVal value4 As String) As String
        Return Make(name1, value1, name2, value2, name3, value3, _
        name4, value4, String.Empty, String.Empty)
    End Function

    ''' <summary> 
    ''' Build a single string from the current name-value pairs inside 
    ''' this class. Replace/add the name-value pair(s) passed as 
    ''' parameters to this function. 
    ''' </summary> 
    ''' <returns>Returns the complete string.</returns> 
    Public Function Make(ByVal name1 As String, ByVal value1 As String, ByVal name2 As String, ByVal value2 As String, ByVal name3 As String, ByVal value3 As String, _
    ByVal name4 As String, ByVal value4 As String, ByVal name5 As String, ByVal value5 As String) As String
        Dim old5 As String = GetParameter(name5)
        Dim old4 As String = GetParameter(name4)
        Dim old3 As String = GetParameter(name3)
        Dim old2 As String = GetParameter(name2)
        Dim old1 As String = GetParameter(name1)

        SetParameter(name5, value5)
        SetParameter(name4, value4)
        SetParameter(name3, value3)
        SetParameter(name2, value2)
        SetParameter(name1, value1)

        Dim result As String = Make()

        SetParameter(name5, old5)
        SetParameter(name4, old4)
        SetParameter(name3, old3)
        SetParameter(name2, old2)
        SetParameter(name1, old1)

        Return result
    End Function

    ' ------------------------------------------------------------------ 
#End Region

#Region "ICloneable member."
    ' ------------------------------------------------------------------ 

    ''' <summary> 
    ''' Makes a deep copy. 
    ''' </summary> 
    Public Function Clone() As Object Implements ICloneable.Clone
        Dim dst As New QueryString()

        dst.InternalCurrentPage = Me.InternalCurrentPage
        dst.BeforeUrl = Me.BeforeUrl

        ' Clone. 
        For Each key As String In Me.InternalQS.Keys
            dst.InternalQS(key) = Me.InternalQS(key)
        Next

        Return dst
    End Function

    ' ------------------------------------------------------------------ 
#End Region

#Region "Private helper."
    ' ------------------------------------------------------------------ 

    ''' <summary> 
    ''' The URL that comes before the actual name-value pair parameters. 
    ''' </summary> 
    Private InternalBeforeUrl As String = String.Empty

    ''' <summary> 
    ''' The page that is currently loaded. 
    ''' </summary> 
    Private InternalCurrentPage As System.Web.UI.Page = Nothing

    ''' <summary> 
    ''' The collection to store the name-value pairs. 
    ''' </summary> 
    Private InternalQS As New NameValueCollection()

    ' ------------------------------------------------------------------ 
#End Region
End Class
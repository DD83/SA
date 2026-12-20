Imports System.Reflection
Namespace Utility
    Public Class GenericPredicate(Of T)
        ''' <summary>
        ''' The method that will compare the item (Of T) based on the criteria
        ''' </summary>
        ''' <remarks>Should always return a boolean value</remarks>
        Public PredicateMethod As Predicate(Of T)

        ''' <summary>
        ''' Property to house the string value of the search string or type to be looked for.
        ''' </summary>
        ''' <remarks>StringOrTypeToFind is always searched first for type references if only one parameter is needed for the current search</remarks>
        Public Property StringOrTypeToFind() As String
            Get
                Return _stringOrTypeToFind
            End Get
            Set(ByVal value As String)
                _stringOrTypeToFind = value
            End Set
        End Property
        Private _stringOrTypeToFind As String
        ''' <summary>
        ''' Property to house the string value of the search string or type to be looked for.
        ''' </summary>
        ''' <remarks>StringOrTypeToFind is always searched first for type references if only one parameter is needed for the current search</remarks>
        Public Property TypeOrValueToFind() As String
            Get
                Return _typeOrValueToFind
            End Get
            Set(ByVal value As String)
                _typeOrValueToFind = value
            End Set
        End Property
        Private _typeOrValueToFind As String
        Public Enum TypeOfSearch As Integer
            ''' <summary>
            ''' Checks for a property with a name that matches the StringOrTypeToFind property
            ''' </summary>
            ComparaNomeProprieta = 0
            ''' <summary>
            ''' Checks for a property with a name that matches the StringOrTypeToFind property and has a value that matches the TypeOrValueToFind property
            ''' </summary>
            ComparaValoreProprieta = 1
            ''' <summary>
            ''' Checks for a property with a name that matches the StringOrTypeToFind property and has a value that contains the TypeOrValueToFind property
            ''' </summary>
            ContieneNomeProprieta = 2
            ''' <summary>
            ''' Checks all the objects properties for a value that matches the StringOrTypeToFind property
            ''' </summary>c
            ContengonoProprieta = 3
            ''' <summary>
            ''' Checks for a property with value that contains the StringOrTypeToFind property
            ''' </summary>
            ContieneProprieta = 4
            ''' <summary>
            ''' Checks the object for a property of the type specified in the StringOrTypeToFind property. If no type is specified there checks it against the TypeOrValueToFind property
            ''' </summary>
            ProprietaDiTipo = 5
            ''' <summary>
            ''' Checks for a property with a name that matches the StringOrTypeToFind property and is of a Type that matches the TypeOrValueToFindProperty
            ''' </summary>
            ProprietaNomeDiTipo = 6
            ObjectHasText = 7
            ''' <summary>
            ''' Compares ToString of Object with StringOrTypeToFind
            ''' </summary>
            ToStringEquals = 8
        End Enum

        ''' <summary>
        ''' Creates an instance of the Predicate Wrapper class GenericPredicate for searching objects and lists of objects
        ''' </summary>
        ''' <param name="SearchType">The integer equivalent of the TypeOfSearch to be performed. If Nothing a ToStringEquals search is performed</param>
        ''' <param name="StringOrTypeToFind">The String value to be searched for, or the type to find if no other parameters are required</param>
        ''' <param name="TypeOrValueToFind">The secondary String value to be used for specific searches that require a secondary parameter</param>
        Public Sub New(ByVal SearchType As TypeOfSearch, ByVal StringOrTypeToFind As String, Optional ByVal TypeOrValueToFind As String = "System.String")
            If Not StringOrTypeToFind Is Nothing Then
                Me.StringOrTypeToFind = StringOrTypeToFind
            Else
                Me.StringOrTypeToFind = String.Empty
            End If
            If Not TypeOrValueToFind Is Nothing Then
                Me.TypeOrValueToFind = TypeOrValueToFind
            Else
                Me.TypeOrValueToFind = "System.String"
            End If

            SetMatch(SearchType)
        End Sub
        Public Sub New(ByVal StringOrTypeToFind As String, Optional ByVal TypeOrValueToFind As String = "System.String")
            If Not StringOrTypeToFind Is Nothing Then
                Me.StringOrTypeToFind = StringOrTypeToFind
            Else
                Me.StringOrTypeToFind = String.Empty
            End If
            If Not TypeOrValueToFind Is Nothing Then
                Me.TypeOrValueToFind = TypeOrValueToFind
            Else
                Me.TypeOrValueToFind = "System.String"
            End If
        End Sub

        ''' <summary>
        ''' Sets the PredicateMethod property to the appropriate method specified by the TypeOfSearch parameter of the constructor
        ''' </summary>
        ''' <remarks>Throws an IndexOutOfRangeException if match is less than 0 or greater than number of searches. If SearchType is Nothing a ToStringEquals the default is ToStringEquals</remarks>    
        Private Sub SetMatch(ByVal SearchType As TypeOfSearch)
            Select Case SearchType
                Case TypeOfSearch.ComparaNomeProprieta
                    PredicateMethod = AddressOf MatchPropertyName
                Case TypeOfSearch.ComparaValoreProprieta
                    PredicateMethod = AddressOf MatchPropertyNameAndValue
                Case TypeOfSearch.ContieneNomeProprieta
                    PredicateMethod = AddressOf MatchPropertyNamedWithLikeValue
                Case TypeOfSearch.ContengonoProprieta
                    PredicateMethod = AddressOf MatchPropertyValue
                Case TypeOfSearch.ContieneProprieta
                    PredicateMethod = AddressOf MatchPropertyWithLikeValue
                Case TypeOfSearch.ProprietaDiTipo
                    PredicateMethod = AddressOf MatchPropertyType
                Case TypeOfSearch.ProprietaNomeDiTipo
                    PredicateMethod = AddressOf MatchPropertyNameAndType

                Case TypeOfSearch.ObjectHasText
                    PredicateMethod = AddressOf MatchObjectHasText
                Case TypeOfSearch.ToStringEquals
                    PredicateMethod = AddressOf MatchToString
                Case Nothing
                    PredicateMethod = AddressOf MatchToString
                Case Else
                    Throw New Exception(SearchType & " is out of the bounds of the current search types.")
            End Select
        End Sub

#Region "Match Methods"

        ''' <summary>
        ''' Checks for a property with a name that matches the StringOrTypeToFind property(case sensitive)
        ''' </summary>
        ''' <param name="itemType">Object of Type to be Compared</param>
        ''' <returns>Boolean: Whether Condition Is Met</returns>
        Function MatchPropertyName(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False
            Dim pI As PropertyInfo = objType.GetProperty(Me.StringOrTypeToFind)

            If Not (pI Is Nothing) Then
                returnbool = True
            End If

            pI = Nothing
            objType = Nothing : Return returnbool
        End Function

        ''' <summary>
        ''' Checks for a property with a name that matches the StringOrTypeToFind property(case sensitive) and has a value that matches the TypeOrValueToFind property(not case sensitive)
        ''' </summary>
        ''' <param name="itemType">Object of Type to be Compared</param>
        ''' <returns>Boolean: Whether Condition Is Met</returns>
        Function MatchPropertyNameAndValue(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False
            Dim pI As PropertyInfo = objType.GetProperty(Me.StringOrTypeToFind)

            If Not (pI Is Nothing) Then
                Dim tstObj As Object = pI.GetValue(itemType, Nothing)
                Dim str As String = Nothing
                If Not (tstObj Is Nothing) Then : str = tstObj.ToString : End If
                If str Is Nothing Then : str = String.Empty : End If
                If str.ToLower() = Me.TypeOrValueToFind.ToLower() Then
                    returnbool = True
                End If
            End If

            pI = Nothing

            objType = Nothing : Return returnbool
        End Function
        Function ContainsPropertyNameAndValue(ByVal itemType As T) As Boolean

            Return GenericLogicalConditional.Contiene(itemType, TypeOrValueToFind, StringOrTypeToFind)
        End Function


        Function MatchPropertyWithLikeValue(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False

            For Each pI As PropertyInfo In objType.GetProperties(BindingFlags.DeclaredOnly Or BindingFlags.Instance Or BindingFlags.[Public])
                Dim t As Type = pI.PropertyType
                If t Is GetType(System.String) Or t Is GetType(System.Boolean) Then
                    Dim val As String = CStr(pI.GetValue(itemType, Nothing))
                    If Not val Is Nothing Then
                        If InStr(val.ToLower(), Me.StringOrTypeToFind.ToLower()) Then
                            returnbool = True : Exit For
                        End If
                    End If
                End If
            Next

            objType = Nothing : Return returnbool
        End Function


        Function MatchPropertyNamedWithLikeValue(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False
            Dim pI As PropertyInfo = objType.GetProperty(Me.StringOrTypeToFind)

            If Not (pI Is Nothing) Then
                Dim tstObj As Object = pI.GetValue(itemType, Nothing)
                Dim str As String = Nothing
                If Not (tstObj Is Nothing) Then : str = tstObj.ToString : Else : str = String.Empty : End If
                If str Is Nothing Then : str = String.Empty : End If
                If InStr(str.ToLower(), Me.TypeOrValueToFind.ToLower()) Then
                    returnbool = True
                End If
            End If

            pI = Nothing

            objType = Nothing : Return returnbool
        End Function


        Function MatchPropertyValue(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False

            For Each pI As PropertyInfo In objType.GetProperties(BindingFlags.DeclaredOnly Or BindingFlags.Instance Or BindingFlags.[Public])
                Dim tstObj As Object = pI.GetValue(itemType, Nothing)
                Dim str As String = Nothing
                If Not (tstObj Is Nothing) Then : str = tstObj.ToString : End If
                If str Is Nothing Then : str = String.Empty : End If
                If str.ToLower() = Me.StringOrTypeToFind.ToLower() Then
                    returnbool = True : Exit For
                End If
            Next

            objType = Nothing : Return returnbool
        End Function


        Function MatchPropertyType(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False
            Dim testType As Type = Type.GetType(Me.StringOrTypeToFind, False, True)

            Dim finalType As String = String.Empty
            If testType Is Nothing Then
                finalType = Me.TypeOrValueToFind
            Else
                finalType = testType.ToString
            End If
            For Each pI As PropertyInfo In objType.GetProperties(BindingFlags.DeclaredOnly Or BindingFlags.Instance Or BindingFlags.[Public])
                If pI.PropertyType.ToString.ToLower() = finalType.ToLower() Then
                    returnbool = True : Exit For
                End If
            Next
            Return returnbool
        End Function


        Function MatchPropertyNameAndType(ByVal itemType As T) As Boolean

            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False
            Dim pI As PropertyInfo = objType.GetProperty(Me.StringOrTypeToFind)

            If Not (pI Is Nothing) Then
                If pI.PropertyType.ToString.ToLower() = Me.TypeOrValueToFind.ToLower() Then
                    returnbool = True
                End If
            End If

            objType = Nothing : Return returnbool
        End Function


        Function MatchObjectHasText(ByVal itemType As T) As Boolean
            'determine the type we're dealing with and setup return value
            Dim objType As Type = itemType.GetType : Dim returnbool As Boolean = False
            Dim pI As PropertyInfo = objType.GetProperty("Text")
            If Not (pI Is Nothing) Then
                Dim tstObj As Object = pI.GetValue(itemType, Nothing)
                Dim str As String = Nothing
                If Not (tstObj Is Nothing) Then : str = tstObj.ToString : Else : str = String.Empty : End If
                If str.Length > 0 Then
                    returnbool = True
                End If
            End If

            pI = Nothing
            objType = Nothing : Return returnbool
        End Function


        Function MatchToString(ByVal itemType As T) As Boolean
            'determine the type we're dealing with and setup return value
            Dim returnbool As Boolean = False
            If itemType.ToString.ToLower() = Me.StringOrTypeToFind.ToLower() Then
                returnbool = True
            End If
            Return returnbool
        End Function

#End Region

    End Class
End Namespace


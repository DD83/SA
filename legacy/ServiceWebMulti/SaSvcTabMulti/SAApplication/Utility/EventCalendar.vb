Public Class EventCalendar

    Public Property IDEvent As Integer
    Public Property title As String
    Public Property start As String
    Public Property [end] As String
    Public Property color As String
    Public Property dossier As String
    Public Property tipoDossier As String
    Public Property idDossier As Integer?
    Public Property activity As String
    Public Property correspondence As String
    Public Property timeFrom As String
    Public Property timeTo As String
    Public Property idCategory As String
    Public Property isDocumentationRequested As Boolean
    Public Property state As String
    Public Property report As String
    Public Property IDLuogo As Integer
    Public Property TipoLuogo As String
    Public Property Luogo As String
    Public Property Referenti As List(Of Referente)



    Public Sub New()
        Me.Referenti = New List(Of Referente)
    End Sub

    Public Sub New(ByVal IDEvent As Integer _
                  , ByVal title As String _
                   , ByVal start As Date _
                   , ByVal [end] As Date _
                   , Optional ByVal idDossier As Integer? = Nothing _
                   , Optional ByVal dossier As String = "" _
                    , Optional ByVal tipoDossier As String = "" _
                   , Optional ByVal activity As String = "" _
                   , Optional ByVal correspondence As String = "" _
                   , Optional ByVal timeFrom As String = "08:00" _
                   , Optional ByVal timeTo As String = "08:00" _
                   , Optional ByVal idCategory As String = "1" _
                   , Optional ByVal isDocumentationRequested As Boolean = False _
                   , Optional ByVal state As String = "Pendente" _
                   , Optional ByVal report As String = "" _
                   , Optional ByVal IDLuogo As Integer = 1 _
                   , Optional ByVal TipoLuogo As String = "C" _
                    , Optional ByVal Luogo As String = ""
                    )
        Me.Referenti = New List(Of Referente)
        Me.IDEvent = IDEvent
        Me.state = IIf((start < Date.Now.AddDays(-7) And state = "Pendente"), "Scaduto", state)
        Me.title = IIf(correspondence = "", title + "(" + timeFrom + ")" + " [" + Left(Me.state, 1) + "]", title + " [" + Left(state, 1) + "]")
        'Me.start = CDate(start).ToString("MM-dd-yyyy")
        'Me.[end] = CDate([end]).ToString("MM-dd-yyyy")
        Me.start = CDate(start).ToString("yyyy/MM/dd")
        Me.[end] = CDate([end]).ToString("yyyy/MM/dd")
        Me.color = GetColorFromIdCategoria(idCategory, state, start)
        Me.dossier = dossier
        Me.idDossier = idDossier
        Me.tipoDossier = tipoDossier
        Me.activity = activity
        Me.correspondence = correspondence
        Me.timeFrom = timeFrom
        Me.timeTo = timeTo
        Me.idCategory = idCategory
        Me.isDocumentationRequested = isDocumentationRequested

        Me.report = report
        Me.IDLuogo = IDLuogo
        Me.TipoLuogo = TipoLuogo

        Me.Luogo = Luogo
    End Sub



    Public Shared Function GetColorFromIdCategoria(ByVal idCategoria As Integer, ByVal state As String, ByVal start As Date) As String
        Dim color As String = ""
        'If state = "Carteggio" Then
        '    color = "grey"
        'Else
        'If start < Date.Now Then 'Evento Passato
        If start < Date.Now.AddDays(-7) And state = "Pendente" Then
            color = "red"
        Else
            Select Case idCategoria
                Case 1 'CLO
                    color = "orange"
                Case 2 'Enti
                    color = "violet"
                Case 10 'Forze di polizia
                    color = "blue"
            End Select
        End If
        'Else 'Pendente
        'Select Case idCategoria
        '    Case 1 'CLO
        '        color = "orange"
        '    Case 2 'Enti
        '        color = "violet"
        '    Case 10 'Forze di polizia
        '        color = "blue"
        'End Select
        'End If
        'End If
        Return color
    End Function

End Class
Public Class Referente
    Public Sub New()

    End Sub
    Public Sub New(Nominativo As String, IdUtente As Integer?)
        Me.Value = IdUtente
        Me.Label = Nominativo
    End Sub
    Public Property Label As String
    Public Property Value As Integer?

End Class
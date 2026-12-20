Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.ComponentModel
Namespace Controlli

    Public Class GeDateBetween
        Inherits Control
        Implements IGeControllo
        Private _DataDa As GeTextBox
        Private _DataA As GeTextBox

        ' Private _Range As String
        'Public Property Range() As String
        '    Get
        '        Return _Range
        '    End Get
        '    Set(ByVal Value As String)
        '        _Range = Value
        '    End Set
        'End Property

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e)
            Dim _Table As New Table
            Dim _tr As New TableRow
            Dim _td As New TableCell
            _td.Controls.Add(New LiteralControl(" dal "))
            _tr.Cells.Add(_td)
            _DataDa = New GeTextBox
            _DataA = New GeTextBox
            _DataDa.ID = "txt1"
            _DataA.ID = "txt2"
            _DataDa.TipoCampo = Enumeratori.TipiCampi.DataBreve
            _DataA.TipoCampo = Enumeratori.TipiCampi.DataBreve
            '_DataDa.CssClass = "Gretax"
            '_DataA.CssClass = "Gretax"
            _td = New TableCell
            _td.Controls.Add(_DataDa)
            _tr.Cells.Add(_td)
            _td = New TableCell
            _td.Controls.Add(New LiteralControl(" al "))
            _tr.Cells.Add(_td)
            _td = New TableCell
            _td.Controls.Add(_DataA)
            _tr.Cells.Add(_td)
            _Table.Rows.Add(_tr)
            Me.Controls.Add(_Table)
        End Sub



#Region "Proprietà Interfaccia IGeControllo"
        Dim _CampoDB As String = Nothing
        Dim _ValoreDB As Object = Nothing

        Public Property CampoDB() As String Implements IGeControllo.CampoDB
            Get
                Return Me._CampoDB
            End Get
            Set(ByVal value As String)
                Me._CampoDB = value
            End Set
        End Property

        Public Property Obbligatorio() As Boolean Implements IGeControllo.Obbligatorio
            Get
                Return ViewState("_Obbligatorio")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_Obbligatorio") = value
            End Set
        End Property


        Public Property SolaLettura() As Boolean Implements IGeControllo.SolaLettura
            Get
                Return ViewState("_SolaLettura")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_SolaLettura") = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get
                Return Nothing 'Me.Text
            End Get
            Set(ByVal value As Object)
                'Me.Text = value
            End Set
        End Property

#End Region

      

    End Class
End Namespace

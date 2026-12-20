Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli

    <ToolboxData("<{0}:GeLiteral runat=server></{0}:GeLiteral>"), _
    ToolboxBitmap(GetType(Literal))> _
    Public Class GeLiteral
        Inherits Literal
        Implements IGeControllo, IGeText


#Region "Proprietà Interfaccia IGeControllo"
        Private _CampoDB As String = Nothing
        Private _ValoreDB As Object = Nothing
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
                Return True
            End Get
            Set(ByVal value As Boolean)
                'ViewState("_SolaLettura") = value
            End Set
        End Property

        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get
                Return Me.Text
            End Get
            Set(ByVal value As Object)
                Me.Text = value
            End Set
        End Property
#End Region
#Region "Proprietà Interfaccia IGetext"


        Private _TipoCampo As Enumeratori.TipiCampi
        Private _Decimali As Integer = 2

        <Description("TipoCampo"), DefaultValue(Enumeratori.TipiCampi.Testuale), Category("Appearance")> _
        Public Property TipoCampo() As Enumeratori.TipiCampi Implements IGeText.TipoCampo
            Get
                Return Me._TipoCampo
            End Get
            Set(ByVal value As Enumeratori.TipiCampi)
                Me._TipoCampo = value
            End Set
        End Property
        <Description("Decimali"), DefaultValue(2), Category("Appearance")> _
        Public Property Decimali() As Integer Implements IGeText.Decimali
            Get
                Return _Decimali
            End Get
            Set(ByVal value As Integer)
                Me._Decimali = value
            End Set
        End Property
        Public Property Testo() As String Implements IGeText.Testo
            Get
                Return Me.Text
            End Get
            Set(ByVal value As String)
                Me.Text = value
            End Set
        End Property
#End Region


        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)

            Me.Text = GeFormattazioni.getTestoFormattato(Me)

            Select Case Me.TipoCampo
                Case Enumeratori.TipiCampi.Intero, Enumeratori.TipiCampi.Numerico, Enumeratori.TipiCampi.Valuta
                    writer.Write("<span style='white-space:nowrap'>")
                    MyBase.Render(writer)
                    writer.Write("</span>")

                    'Case Enumeratori.TipiCampi.DataBreve : risultato = FormatDateTime(ctrl.Testo, DateFormat.ShortDate)
                    'Case Enumeratori.TipiCampi.DataEstesa : risultato = FormatDateTime(ctrl.Testo, DateFormat.LongDate)
                    'Case Enumeratori.TipiCampi.OraEstesa : risultato = FormatDateTime(ctrl.Testo, DateFormat.LongTime)
                Case Else
                    MyBase.Render(writer)
            End Select

        End Sub


    End Class

   
End Namespace

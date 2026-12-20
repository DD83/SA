Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing

Namespace Controlli

    <ToolboxData("<{0}:GeLabel runat=server></{0}:GeLabel>"), _
    ToolboxBitmap(GetType(Label))> _
    Public Class GeLabel
        Inherits Label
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
                Dim risultato As Object = Me.Text
                If Not String.IsNullOrEmpty(risultato) Then
                    Select Case Me.TipoCampo
                        Case Enumeratori.TipiCampi.Valuta
                            risultato = CDec(risultato)
                        Case Enumeratori.TipiCampi.Numerico
                            risultato = CDbl(risultato)
                    End Select
                End If
                Return risultato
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

        Private _ImageUrl As String = String.Empty
        Private _ImageToolTip As String = String.Empty


        Public Property ImageUrl() As String
            Get
                Return _ImageUrl
            End Get
            Set(ByVal value As String)
                _ImageUrl = value
            End Set
        End Property
        Public Property ImageToolTip() As String
            Get
                Return _ImageToolTip
            End Get
            Set(ByVal value As String)
                _ImageToolTip = value
            End Set
        End Property

       

        Private Sub GeLabel_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Select Case Me.TipoCampo
                Case Enumeratori.TipiCampi.Intero
                    Me.Style.Add(HtmlTextWriterStyle.TextAlign, "right")
                    Me.Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap")
                Case Enumeratori.TipiCampi.Numerico
                    Me.Style.Add(HtmlTextWriterStyle.TextAlign, "right")
                    Me.Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap")
                Case Enumeratori.TipiCampi.Valuta
                    Me.Style.Add(HtmlTextWriterStyle.TextAlign, "right")
                    Me.Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap")

                    'Case Enumeratori.TipiCampi.DataBreve : risultato = FormatDateTime(ctrl.Testo, DateFormat.ShortDate)
                    'Case Enumeratori.TipiCampi.DataEstesa : risultato = FormatDateTime(ctrl.Testo, DateFormat.LongDate)
                    'Case Enumeratori.TipiCampi.OraEstesa : risultato = FormatDateTime(ctrl.Testo, DateFormat.LongTime)
            End Select

           
        End Sub
        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
            Me.Text = GeFormattazioni.getTestoFormattato(Me)

            If Me.ImageUrl <> String.Empty Then
                Dim Img As New WebControls.Image
                Img.Style.Clear()
                Img.Style("display") = Me.Style("display")
                Img.Style.Add("padding-right", "4px")
                Img.ImageUrl = Me.ImageUrl
                Img.ToolTip = Me.ImageToolTip
                Img.ID = Me.ClientID & "_Img"
                Img.RenderControl(writer)
                Img.Dispose()
            End If
            MyBase.Render(writer)

        End Sub


    End Class

End Namespace

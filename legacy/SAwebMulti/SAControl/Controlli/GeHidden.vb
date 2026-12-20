Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.ComponentModel
Namespace Controlli

    Public Class GeHidden
        Inherits HiddenField
        Implements IGeControllo, IGeText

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
                Return False
            End Get
            Set(ByVal value As Boolean)
                'ViewState("_Obbligatorio") = value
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
                Return Me.Value
            End Get
            Set(ByVal value As Object)
                Me.Value = value
            End Set
        End Property

       

        'Public Sub RegistraScript() Implements IGeControllo.RegistraScript
        '    Dim _type As Type = Me.GetType()
        '    Dim resource As String = "SAControl.JavaScript.JScriptTextBox.js"
        '    Dim filePath As String = Page.ClientScript.GetWebResourceUrl(_type, resource)
        '    If (Not Page.ClientScript.IsClientScriptIncludeRegistered(_type, resource)) Then
        '        Page.ClientScript.RegisterClientScriptInclude(_type, resource, Page.ResolveUrl(filePath))
        '    End If
        'End Sub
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

        'Public Property Text() As String
        '    Get
        '        Return Me.Value
        '    End Get
        '    Set(ByVal value As String)
        '        Me.Value = value
        '    End Set
        'End Property
        Public Property Testo() As String Implements IGeText.Testo
            Get
                Return Me.Value
            End Get
            Set(ByVal value As String)
                Me.Value = value
            End Set
        End Property
#End Region
        
    End Class

End Namespace

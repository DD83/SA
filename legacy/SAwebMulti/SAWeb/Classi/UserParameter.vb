Imports System.Data
Imports System.ComponentModel
Imports System.Web.UI.WebControls
Imports System.Web
Imports System.Web.UI
Imports SAApplication.Oggetti.Supporto

Namespace Componenti



    Public Class UserParameter
        Inherits Parameter

#Region " Costruttori "

        Public Sub New()
            MyBase.New()
        End Sub

        Protected Sub New(ByVal original As UserParameter)
            MyBase.New(original)
            Me.PropertyName = original.PropertyName
        End Sub

        Public Sub New(ByVal name As String, ByVal propertyName As String)
            MyBase.New(name)
            Me.PropertyName = propertyName
        End Sub

        Public Sub New(ByVal name As String, ByVal dbType As DbType, ByVal propertyName As String)
            MyBase.New(name, dbType)
            Me.PropertyName = propertyName
        End Sub

        Public Sub New(ByVal name As String, ByVal type As TypeCode, ByVal propertyName As String)
            MyBase.New(name, type)
            Me.PropertyName = propertyName
        End Sub

#End Region

        <DefaultValue("UserName")> _
        Public Property PropertyName() As String
            Get
                Return ViewState.GetValue("PropertyName", "ID")
            End Get
            Set(ByVal value As String)
                ViewState.SetValue("PropertyName", value)
            End Set
        End Property


        Protected Overrides Function Clone() As Parameter
            Return New UserParameter(Me)
        End Function

        Protected Overrides Function Evaluate(ByVal context As HttpContext, ByVal control As Control) As Object
            Return DataBinder.Eval(SicurezzaUtente.IdentitaCorrente, PropertyName)
        End Function


    End Class

End Namespace
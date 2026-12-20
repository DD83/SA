Imports SAApplication.Eccezioni
Imports System.Text
Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class CiccioMiccio
        Inherits Documento
        Public Sub New()
            Me.Persona = New Persona
        End Sub
        Dim _StrSql As StringBuilder
        Private _Prova As String
        Private _Persona As Persona
        Public Property Persona() As Persona
        	Get
        		Return _Persona
        	End Get
        	Set(ByVal Value As Persona)
        		_Persona = Value
        	End Set
        End Property

        Public Property Prova() As String
            Get
                Return (Me._Prova)
            End Get
            Set(ByVal Value As String)
                Me._Prova = Value
            End Set
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Prova", "Prova")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDPersona", "ID")

        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Prova", "Prova")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDPersona", "ID")
            Return _dr
        End Function
    End Class
End Namespace

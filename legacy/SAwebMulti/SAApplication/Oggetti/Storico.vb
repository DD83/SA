Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti
    <Serializable()> _
Public Class Storico
        Inherits OggettoPadre
        Public Sub New(ByVal _Oggetto As OggettiStorico)
            Me.Oggetto = _Oggetto
            Me.Utente = New Persona
        End Sub
        Public Sub New()
            Me.Utente = New Persona
        End Sub

        Public Enum OggettiStorico
            Albero
            Documento
            Committente
        End Enum

#Region "Proprietà"
        Private _Oggetto As OggettiStorico        Private _IDOggetto As Integer?        Private _Utente As Persona
        Public Property Utente() As Persona
            Get
                Return _Utente
            End Get
            Set(ByVal Value As Persona)
                _Utente = Value
            End Set
        End Property

        Public Property IDOggetto() As Integer?
        	Get
        		Return _IDOggetto
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDOggetto = Value
        	End Set
        End Property

        Public Property Oggetto() As OggettiStorico
            Get
                Return _Oggetto
            End Get
            Set(ByVal Value As OggettiStorico)
                _Oggetto = Value
            End Set
        End Property


#End Region
#Region "Ereditati"
        Public Overrides Function Clone() As Object
            Dim t As Type = Me.[GetType]()

            Dim newObject As Object = Activator.CreateInstance(t)
            'DirectCast(newObject, Documento).ModelloDocumento = Me.ModelloDocumento
            'DirectCast(newObject, Documento).Descrizione = Me.Descrizione
            Return newObject
        End Function

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDOggetto", "IDOggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Movimento", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Data", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me.Utente, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me.Utente, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Utente, _dr, "Cognome", "Cognome")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow

            
            Return _dr
        End Function
#End Region
    End Class
End Namespace

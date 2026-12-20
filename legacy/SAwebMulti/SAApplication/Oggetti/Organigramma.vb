Imports SAApplication.Oggetti.Supporto
Namespace Oggetti
    <Serializable()> _
Public Class Organigramma
        Inherits OggettoPadre

#Region "Proprietà"
        Private _Codice As String        Private _Nome As String        Private _IDCommittente As Integer?        Private _RuoliOrganizzativi As List(Of RuoloOrganizzativo)
        Public Property RuoliOrganizzativi() As List(Of RuoloOrganizzativo)
            Get
                Return _RuoliOrganizzativi
            End Get
            Set(ByVal Value As List(Of RuoloOrganizzativo))
                _RuoliOrganizzativi = Value
            End Set
        End Property

        Public Property IDCommittente() As Integer?
            Get
                Return _IDCommittente
            End Get
            Set(ByVal Value As Integer?)
                _IDCommittente = Value
            End Set
        End Property

        Public Property Nome() As String
            Get
                Return _Nome
            End Get
            Set(ByVal Value As String)
                _Nome = Value
            End Set
        End Property

        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDOrganigramma", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDOrganigramma", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            Return _dr
        End Function
#End Region

    End Class
End Namespace

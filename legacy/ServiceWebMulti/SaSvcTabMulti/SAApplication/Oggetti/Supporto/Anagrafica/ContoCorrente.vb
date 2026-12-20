Imports System.Text
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class ContoCorrente
        Inherits OggettoAnagrafica

#Region "Proprietà"
        Private _Committente As Committente
        Private _ContoCorrente As String
        Private _Cin As String
        Private _IBAN As String
        Private _Banca As Banca
        Private _Predefinito As Boolean?
        Private _Chiuso As Boolean?
        Private _Sollecito As Boolean?
        Private _Intestatario As String
        Private _MAV As Boolean?
        Private _Rid As Boolean?
        Private _Bonifici As Boolean?

        Public Property Committente() As Committente
            Get
                Return _Committente
            End Get
            Set(ByVal value As Committente)
                _Committente = value
            End Set
        End Property
        Public Property ContoCorrente() As String
            Get
                Return _ContoCorrente
            End Get
            Set(ByVal value As String)
                _ContoCorrente = value
            End Set
        End Property
        Public Property Cin() As String
            Get
                Return _Cin
            End Get
            Set(ByVal value As String)
                _Cin = value
            End Set
        End Property
        Public Property IBAN() As String
            Get
                Return _IBAN
            End Get
            Set(ByVal Value As String)
                _IBAN = Value
            End Set
        End Property
        Public Property Banca() As Banca
            Get
                Return _Banca
            End Get
            Set(ByVal value As Banca)
                _Banca = value
            End Set
        End Property
        Public Property Predefinito() As Boolean?
            Get
                Return _Predefinito
            End Get
            Set(ByVal value As Boolean?)
                _Predefinito = value
            End Set
        End Property
        Public Property Chiuso() As Boolean?
            Get
                Return _Chiuso
            End Get
            Set(ByVal value As Boolean?)
                _Chiuso = value
            End Set
        End Property
        Public Property Sollecito() As Boolean?
            Get
                Return _Sollecito
            End Get
            Set(ByVal value As Boolean?)
                _Sollecito = value
            End Set
        End Property
        Public Property Intestatario() As String
            Get
                Return _Intestatario
            End Get
            Set(ByVal value As String)
                _Intestatario = value
            End Set
        End Property
        Public Property MAV() As Boolean?
            Get
                Return _MAV
            End Get
            Set(ByVal value As Boolean?)
                _MAV = value
            End Set
        End Property
        Public Property Rid() As Boolean?
            Get
                Return _Rid
            End Get
            Set(ByVal value As Boolean?)
                _Rid = value
            End Set
        End Property
        Public Property Bonifici() As Boolean?
            Get
                Return _Bonifici
            End Get
            Set(ByVal value As Boolean?)
                _Bonifici = value
            End Set
        End Property
#End Region
        Public Sub New()
            Me.Banca = New Banca
        End Sub
        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDContoCorrente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ContoCorrente", "ContoCorrente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CIN", "Cin")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IBAN", "IBAN")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Predefinito", "Predefinito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chiuso", "Chiuso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneSolleciti", "Sollecito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Intestatario", "Intestatario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneMav", "MAV")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneRid", "Rid")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneBonifici", "Bonifici")
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDContoCorrente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Committente, _dr, "IDCommittente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ContoCorrente", "ContoCorrente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CIN", "Cin")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IBAN", "IBAN")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Predefinito", "Predefinito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chiuso", "Chiuso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneSolleciti", "Sollecito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Intestatario", "Intestatario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneMav", "MAV")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneRid", "Rid")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneBonifici", "Bonifici")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Banca, _dr, "IDBanca", "ID")
            Return _dr
        End Function
    End Class
End Namespace

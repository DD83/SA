Imports System.Text
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Banca
        Inherits OggettoAnagrafica
#Region "Proprietà"
        Private _Abi As String
        Private _Cab As String
        Private _Banca As String
        Private _Agenzia As String
        Private _Indirizzo As String
        Private _Comune As String
        Private _Cap As String
        Private _Provincia As String

        Public Property Abi() As String
            Get
                Return _Abi
            End Get
            Set(ByVal value As String)
                _Abi = value
            End Set
        End Property
        Public Property Cab() As String
            Get
                Return _Cab
            End Get
            Set(ByVal value As String)
                _Cab = value
            End Set
        End Property
        Public Property Banca() As String
            Get
                Return _Banca
            End Get
            Set(ByVal value As String)
                _Banca = value
            End Set
        End Property
        Public Property Agenzia() As String
            Get
                Return _Agenzia
            End Get
            Set(ByVal value As String)
                _Agenzia = value
            End Set
        End Property
        Public Property Indirizzo() As String
            Get
                Return _Indirizzo
            End Get
            Set(ByVal value As String)
                _Indirizzo = value
            End Set
        End Property
        Public Property Comune() As String
            Get
                Return _Comune
            End Get
            Set(ByVal value As String)
                _Comune = value
            End Set
        End Property
        Public Property Cap() As String
            Get
                Return _Cap
            End Get
            Set(ByVal value As String)
                _Cap = value
            End Set
        End Property
        Public Property Provincia() As String
            Get
                Return _Provincia
            End Get
            Set(ByVal value As String)
                _Provincia = value
            End Set
        End Property
#End Region
#Region "Ereditati"
        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDBanca", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ABI", "Abi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CAB", "Cab")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Banca", "Banca")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Agenzia", "Agenzia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Indirizzo", "Indirizzo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cap", "Cap")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Provincia", "Provincia")
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDBanca", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ABI", "Abi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CAB", "Cab")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Banca", "Banca")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Agenzia", "Agenzia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Indirizzo", "Indirizzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Comune", "Comune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cap", "Cap")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Provincia", "Provincia")
            Return _dr
        End Function
#End Region
    End Class
End Namespace

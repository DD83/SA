Imports System.ComponentModel
Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto
    <Serializable()> _
Public Class Comune
        Implements IOggetto
#Region "Interfaccia IOggetto"

        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
        Private _IDUtente As Integer?
        Private _IdUtenteCreazione As Integer?
        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return (Me._IDUtente)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDUtente = Value
            End Set
        End Property
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return Me._IdUtenteCreazione
            End Get
            Set(ByVal value As Integer?)
                Me._IdUtenteCreazione = value
            End Set
        End Property
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return (Me._Sicurezza)
            End Get
            Set(ByVal Value As Sicurezza)
                Me._Sicurezza = Value
            End Set
        End Property

        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return _DataCancellazione
            End Get
            Set(ByVal value As Date?)
                _DataCancellazione = value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return _DataCreazione
            End Get
            Set(ByVal value As Date?)
                _DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return _Descrizione
            End Get
            Set(ByVal value As String)
                _Descrizione = value
            End Set
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return _ID
            End Get
            Set(ByVal value As Integer?)
                _ID = value
            End Set
        End Property
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property

        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDComune", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cap", "Cap")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceBelfiore", "CodiceBelfiore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AliquotaICI", "AliquotaICI")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AltaTensioneAbitativa", "AltaTensioneAbitativa")
        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDComune", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Comune", "Comune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cap", "Cap")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceBelfiore", "CodiceBelfiore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AliquotaICI", "AliquotaICI")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AltaTensioneAbitativa", "AltaTensioneAbitativa")
            Return _dr
        End Function
#End Region


        Private _Comune As String
        Private _Provincia As Provincia
        Private _Cap As String
        Private _CodiceBelfiore As String
        Private _AliquotaICI As Decimal
        Private _AltaTensioneAbitativa As Boolean?

        Public Property AltaTensioneAbitativa() As Boolean
            Get
                Return _AltaTensioneAbitativa
            End Get
            Set(ByVal Value As Boolean)
                _AltaTensioneAbitativa = Value
            End Set
        End Property
        Public Property AliquotaICI() As Decimal
            Get
                Return _AliquotaICI
            End Get
            Set(ByVal Value As Decimal)
                _AliquotaICI = Value
            End Set
        End Property
       
        Public Property CodiceBelfiore() As String
            Get
                Return _CodiceBelfiore
            End Get
            Set(ByVal Value As String)
                _CodiceBelfiore = Value
            End Set
        End Property
        Public Property Cap() As String
            Get
                Return _Cap
            End Get
            Set(ByVal Value As String)
                _Cap = Value
            End Set
        End Property
        Public Property Provincia() As Provincia
            Get
                Return _Provincia
            End Get
            Set(ByVal Value As Provincia)
                _Provincia = Value
            End Set
        End Property
        Public Property Comune() As String
            Get
                Return _Comune
            End Get
            Set(ByVal Value As String)
                _Comune = Value
            End Set
        End Property


    

    End Class
End Namespace
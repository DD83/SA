Imports System.Security.Cryptography
Imports System.Web.Security
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
Imports System.Security.Principal
Imports System.Web.Security.FormsIdentity
Imports System.Web.UI
Imports System.Drawing
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica


Namespace Oggetti

    ''' <summary>
    ''' Questa classe fa da modello per tutti i datu di autenticazione
    ''' </summary>
    ''' <remarks></remarks>
    <Serializable()> _
    Public Class Utente
        Implements IPrincipal, IOggetto, IDinamica





#Region "Required to implement the IPrincipal interface"
        ' Required to implement the IPrincipal interface.
        Protected _Identity As IIdentity
#End Region

        Private _userRole As Integer = 0
        Private _userName As String = Nothing
        Private _IdCommittente As Integer = 0
        Private _CodCommittente As String = String.Empty
        Private _IDUtenteCommittente As Integer = 0
        Private _IDDominio As Integer = 0
        Private _CodRuolo As String = String.Empty
        Private _Ruolo As String = String.Empty
        Private _Persona As Persona
        Private _Ruoli As List(Of Ruolo)
        Private _Password As String = String.Empty
        Private _Interno As Boolean?
        
        Public Property Interno() As Boolean?
        	Get
        		Return _Interno
        	End Get
        	Set(ByVal Value As Boolean?)
        		_Interno = Value
        	End Set
        End Property


        Public Property Ruoli() As List(Of Ruolo)
            Get
                Return _Ruoli
            End Get
            Set(ByVal Value As List(Of Ruolo))
                _Ruoli = Value
            End Set
        End Property

        Public Property Persona() As Persona
            Get
                Return _Persona
            End Get
            Set(ByVal Value As Persona)
                _Persona = Value
            End Set
        End Property


        Public Sub New()
            _Persona = New Persona
            Ruoli = New List(Of Ruolo)

        End Sub 'New

        Public Sub New(ByVal identity As IIdentity, ByVal IdUtente As Integer, ByVal userRole As Integer, ByVal name As String)
            _Identity = identity
            _IDUtente = IdUtente
            _userRole = userRole
            _Persona = New Persona
        End Sub 'New

        ' IIdentity property used to retrieve the Identity object attached to
        ' this principal.
        Public ReadOnly Property Identity() As IIdentity Implements IPrincipal.Identity
            Get
                Return _Identity
            End Get
        End Property

#Region "Property"

        ' The user's ID, created when the user was inserted into the database

        Public Property UserName() As String
            Get
                Return _userName
            End Get
            Set(ByVal Value As String)
                _userName = Value
            End Set
        End Property
        Public Property Password() As String
            Get
                Return _Password
            End Get
            Set(ByVal Value As String)
                _Password = Value
            End Set
        End Property


        Public Property IdCommittente() As Integer
            Get
                Return _IdCommittente
            End Get
            Set(ByVal Value As Integer)
                _IdCommittente = Value
            End Set
        End Property
        Public Property CodCommittente() As String
            Get
                Return _CodCommittente
            End Get
            Set(ByVal Value As String)
                _CodCommittente = Value
            End Set
        End Property
        Public Property IDUtenteCommittente() As Integer
            Get
                Return _IDUtenteCommittente
            End Get
            Set(ByVal Value As Integer)
                _IDUtenteCommittente = Value
            End Set
        End Property
        ' The user's role, as defined in TTUser.
        Public Property UserRole() As Integer
            Get
                Return _userRole
            End Get
            Set(ByVal Value As Integer)
                _userRole = Value
            End Set
        End Property

        Public Property Ruolo() As String
            Get
                Return _Ruolo
            End Get
            Set(ByVal Value As String)
                _Ruolo = Value
            End Set
        End Property
        Public Property CodRuolo() As String
            Get
                Return _CodRuolo
            End Get
            Set(ByVal Value As String)
                _CodRuolo = Value
            End Set
        End Property

    
        Public Property IDDominio() As Integer
            Get
                Return _IDDominio
            End Get
            Set(ByVal Value As Integer)
                _IDDominio = Value
            End Set
        End Property

       

        'Public ReadOnly Property Fotografia() As Image
        '    Get
        '        Return Utility.Immagini.ConverteArrayDiByteInImmagine(Me.Persona.ByteFoto)
        '    End Get

        'End Property
#End Region

        '*********************************************************************
        ' Checks to see if the current user is a member of AT LEAST ONE of
        ' the roles in the role string.  Returns true if found, otherwise false.
        ' role is a comma-delimited list of role IDs.
        '*********************************************************************
        Public Function IsInRole(ByVal role As String) As Boolean Implements IPrincipal.IsInRole
            If _userRole.ToString() = role Then
                Return True
            Else
                Return False
            End If
        End Function



#Region "Ereditati"


        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
        Private _DM As DataManager
        Private _IDUtente As Integer?
        Private _IdUtenteCreazione As Integer?
        Private _DataOperazione As Date?

        Public Property DataOperazione() As Date?
            Get
                Return _DataOperazione
            End Get
            Set(ByVal Value As Date?)
                _DataOperazione = Value
            End Set
        End Property

        Public Property IDUtenteOperatore() As Integer? Implements IOggetto.IdUtente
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
        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "UserID", "UserName")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizio", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFine", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Password", "Password")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Interno", "Interno")
        End Sub
        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "UserID", "UserName")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizio", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFine", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Password", "Password")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Interno", "Interno")
            Return _dr
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return Me._DataCancellazione
            End Get
            Set(ByVal value As Date?)
                Me._DataCancellazione = value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return Me._DataCreazione
            End Get
            Set(ByVal value As Date?)
                Me._DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return Me._Descrizione
            End Get
            Set(ByVal value As String)
                Me._Descrizione = value
            End Set
        End Property


        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return Me._ID
            End Get
            Set(ByVal value As Integer?)
                Me._ID = value
            End Set
        End Property
        Public Property IDStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Me._IDStato
            End Get
            Set(ByVal value As Integer?)
                Me._IDStato = value
            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return Me._IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                Me._IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return Nothing
            End Get
            Set(ByVal value As Sicurezza)

            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Me._Stato
            End Get
            Set(ByVal value As String)
                Me._Stato = value
            End Set
        End Property

#End Region

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property
    End Class

End Namespace




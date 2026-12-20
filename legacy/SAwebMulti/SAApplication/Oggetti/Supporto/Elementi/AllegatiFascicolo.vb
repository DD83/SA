Imports System.Configuration
Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Supporto.Elementi
    <Serializable()>
    Public Class AllegatiFascicolo
        Implements IOggetto

        Public Sub New()
            Me.Categoria = New TipoGenerico(TipoGenerico.TipiGenerici.CategoriaDocumentoFascicolo)
            Me.File = New Risorsa
        End Sub

#Region "Ereditati"
        Private _DataCancellazione As Date?
        Private _DataCreazione As Date?
        Private _Descrizione As String
        Private _ID As Integer?
        Private _IdUtente As Integer?
        Private _IdUtenteCancellazione As Integer?
        Private _IdUtenteCreazione As Integer?
        Private _Sicurezza As Sicurezza
        Private _Categoria As TipoGenerico
        Private _IDFoglia As Integer?
        Private _CodiceDocumento As String
        Private _DataDocumento As Date?
        Private _DataScadenza As Date?
        Private _MesiPreavviso As Integer?
        Private _File As Risorsa
        Private _IDCommittente As Integer?
        Public ReadOnly Property Scaduto() As Boolean
            Get
                If Not Me.DataScadenza.HasValue Then
                    Return False
                Else
                    Return (DateDiff(DateInterval.Day, DataScadenza.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) > 0)
                End If
            End Get
        End Property


        Public Property IDCommittente() As Integer?
            Get
                Return _IDCommittente
            End Get
            Set(ByVal Value As Integer?)
                _IDCommittente = Value
            End Set
        End Property


        Public Property File() As Risorsa
            Get
                Return _File
            End Get
            Set(ByVal Value As Risorsa)
                _File = Value
            End Set
        End Property

        Public Property MesiPreavviso() As Integer?
            Get
                Return _MesiPreavviso
            End Get
            Set(ByVal Value As Integer?)
                _MesiPreavviso = Value
            End Set
        End Property

        Public Property DataScadenza() As Date?
            Get
                Return _DataScadenza
            End Get
            Set(ByVal Value As Date?)
                _DataScadenza = Value
            End Set
        End Property

        Public Property DataDocumento() As Date?
            Get
                Return _DataDocumento
            End Get
            Set(ByVal Value As Date?)
                _DataDocumento = Value
            End Set
        End Property


        Public Property CodiceDocumento() As String
            Get
                Return _CodiceDocumento
            End Get
            Set(ByVal Value As String)
                _CodiceDocumento = Value
            End Set
        End Property

        Public Property IDFoglia() As Integer?
            Get
                Return _IDFoglia
            End Get
            Set(ByVal Value As Integer?)
                _IDFoglia = Value
            End Set
        End Property

        Public Property Categoria() As TipoGenerico
            Get
                Return _Categoria
            End Get
            Set(ByVal Value As TipoGenerico)
                _Categoria = Value
            End Set
        End Property


        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return DataCancellazione.HasValue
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

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDElemDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataDocumento", "DataDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MesiAvviso", "MesiPreavviso")
            DataUtility.PutCampoDBInProprieta(Me.File, _dr, "NomeFile", "NomeFile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceDocumento", "CodiceDocumento")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "IDElementiCatDoc", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFoglia", "IDFoglia")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "Categoria", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "CodiceCategoria", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "IDCategoriaPadre", "IDPadre")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "DescrizionePadre", "DescrizionePadre")
            DataUtility.PutCampoDBInProprieta(Me.Categoria, _dr, "CodiceCategoriaPadre", "CodicePadre")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCommittente", "IDCommittente")

        End Sub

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

        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return _IdUtente
            End Get
            Set(ByVal value As Integer?)
                _IdUtente = value
            End Set
        End Property

        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IdUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IdUtenteCancellazione = value
            End Set
        End Property

        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return _IdUtenteCreazione
            End Get
            Set(ByVal value As Integer?)
                _IdUtenteCreazione = value
            End Set
        End Property

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDElemDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataDocumento", "DataDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MesiAvviso", "MesiPreavviso")
            _dr = DataUtility.PutProprietaInCampoDB(Me.File, _dr, "NomeFile", "NomeFile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceDocumento", "CodiceDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Categoria, _dr, "IDElementiCatDoc", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFoglia", "IDFoglia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCommittente", "IDCommittente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")


            Return _dr
        End Function

        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return _Sicurezza
            End Get
            Set(ByVal value As Sicurezza)
                _Sicurezza = value
            End Set
        End Property

        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property
#End Region
    End Class
End Namespace

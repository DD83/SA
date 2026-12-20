Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.Linq
Imports SAApplication.Oggetti.Documenti.Componenti

Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Assicurazione
        Inherits OggettoAnagrafica

        Private _ListaTipologiaCampi As New List(Of Campo)



        Public Sub New()
            Me.Persona = New Persona
            Me.TipoAssicurazione = New TipoGenerico(TipoGenerico.TipiGenerici.Assicurazione)
            Me.CentriLiquidazioni = New List(Of Fornitore)
            Me.Liquidatori = New List(Of Fornitore)
            Me.ZoneConsap = New List(Of ZonaConsap)
            Me.UtentiSoft = New List(Of UtenteSoft)
            Me.Allegati = New List(Of Risorsa)
            Me.SediAssicurazioni = New List(Of SedeAssicurazione)

            'Me.Tariffari = New List(Of Tariffario)
        End Sub

#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("Utente", "IDUtente", "Intero", "GretaEasyControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Note", "Note", "Nessuno", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InvioMailTrasparenza", "InvioMailTrasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EmailTrasparenza", "EmailTrasparenza")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "Assicurazione", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me.TipoAssicurazione, _dr, "IDTipoAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoAssicurazione, _dr, "TipoAssicurazione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.TipoAssicurazione, _dr, "codice", "codice")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Email", "Email")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telefono", "Telefono")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fax", "Fax")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cellulare", "Cellulare")
            DataUtility.PutCampoDBInProprieta(Me.GruppoAssicurativo, _dr, "IDAssicurazionePadre", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTariffario", "IDTariffario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EmailResocontiTrasparenza", "EmailResocontiTrasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneSoft", "GestioneSoft")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceAnia", "CodiceAnia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizioSoft", "DataInizioSoft")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneSoftInTest", "GestioneSoftInTest")



        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InvioMailTrasparenza", "InvioMailTrasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EmailTrasparenza", "EmailTrasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAssicurazione, _dr, "IDTipoAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.GruppoAssicurativo, _dr, "IDAssicurazionePadre", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Email", "Email")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telefono", "Telefono")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fax", "Fax")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cellulare", "Cellulare")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTariffario", "IDTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EmailResocontiTrasparenza", "EmailResocontiTrasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneSoft", "GestioneSoft")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceAnia", "CodiceAnia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizioSoft", "DataInizioSoft")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneSoftInTest", "GestioneSoftInTest")

            Return _dr
        End Function
#End Region

#Region "Property"

        Private _Persona As Persona
        Private _Note As String
        Private _Telefono As String
        Private _Email As String
        Private _Fax As String
        Private _Cellulare As String
        Private _TipoAssicurazione As TipoGenerico
        Private _GruppoAssicurativo As Assicurazione
        Private _CentriLiquidazioni As List(Of Fornitore)
        Private _Liquidatori As List(Of Fornitore)
        Private _ZoneConsap As List(Of ZonaConsap)
        Private _Allegati As List(Of Risorsa)
        Public Property InvioMailTrasparenza As Boolean?
        Public Property EmailTrasparenza As String
        Public Property EmailResocontiTrasparenza As String
        Public Property IDTariffario As Integer?
        Public Property Tariffari As New List(Of Tariffario)
        Public Property SediAssicurazioni As New List(Of SedeAssicurazione)
        Public Property CodiceAnia As Integer?
        Public Property DataInizioSoft As Date?
        Public Property GestioneSoftInTest As Boolean?


        Public Property Allegati() As List(Of Risorsa)
            Get
                Return _Allegati
            End Get
            Set(ByVal Value As List(Of Risorsa))
                _Allegati = Value
            End Set
        End Property

        Public Property Liquidatori() As List(Of Fornitore)
            Get
                Return _Liquidatori
            End Get
            Set(ByVal Value As List(Of Fornitore))
                _Liquidatori = Value
            End Set
        End Property


        Public Property ZoneConsap() As List(Of ZonaConsap)
            Get
                Return _ZoneConsap
            End Get
            Set(ByVal Value As List(Of ZonaConsap))
                _ZoneConsap = Value
            End Set
        End Property


        Public Property GestioneSoft() As Boolean?

        Public Property UtentiSoft() As List(Of UtenteSoft)


        Public Property CentriLiquidazioni() As List(Of Fornitore)
            Get
                Return _CentriLiquidazioni
            End Get
            Set(ByVal Value As List(Of Fornitore))
                _CentriLiquidazioni = Value
            End Set
        End Property

        Public Property GruppoAssicurativo() As Assicurazione
            Get
                Return _GruppoAssicurativo
            End Get
            Set(ByVal Value As Assicurazione)
                _GruppoAssicurativo = Value
            End Set
        End Property


        Public Property TipoAssicurazione() As TipoGenerico
            Get
                Return _TipoAssicurazione
            End Get
            Set(ByVal Value As TipoGenerico)
                _TipoAssicurazione = Value
            End Set
        End Property


        Public Property Email() As String
            Get
                Return _Email
            End Get
            Set(ByVal Value As String)
                _Email = Value
            End Set
        End Property

        Public Property Telefono() As String
            Get
                Return _Telefono
            End Get
            Set(ByVal Value As String)
                _Telefono = Value
            End Set
        End Property

        Public Property Fax() As String
            Get
                Return _Fax
            End Get
            Set(ByVal Value As String)
                _Fax = Value
            End Set
        End Property

        Public Property Cellulare() As String
            Get
                Return _Cellulare
            End Get
            Set(ByVal Value As String)
                _Cellulare = Value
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

        Public Property Note() As String
            Get
                Return _Note
            End Get
            Set(ByVal Value As String)
                _Note = Value
            End Set
        End Property

#End Region


    End Class
End Namespace

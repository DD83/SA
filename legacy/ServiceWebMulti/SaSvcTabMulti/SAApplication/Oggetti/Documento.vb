Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports System.Text
Namespace Oggetti
    <Serializable()> _
    Public Class Documento
        Inherits OggettoPadre


        Dim _StrSql As StringBuilder

#Region "Costruttori"
        Public Sub New()
            Me.Sicurezza = New Sicurezza
            Me.ModelloDocumento = New ModelloDocumento
            Me.Committente = New Committente
            Me.Fascicolo = New Fascicolo
        End Sub
#End Region
#Region "Proprietà"
        Private _Numero As String
        Private _Anno As Int16?
        Private _DataDocumento As Date?
        Private _IDModelloDocumento As Integer?
        Private _ModelloDocumento As ModelloDocumento
        Private _CodiceStatoDocumento As String
        Private _Inserito As Boolean?
        Private _Committente As Committente
        Public Property CompilataDaModulo As Boolean?
        Public Property Versione As String
        Public Property DataOperazione As Date?
        Public Property IDUtenteOperazione As Integer?
        Public Property Committente() As Committente
            Get
                Return _Committente
            End Get
            Set(ByVal Value As Committente)
                _Committente = Value
            End Set
        End Property



        Public Property Inserito() As Boolean?
            Get
                Return _Inserito
            End Get
            Set(ByVal Value As Boolean?)
                _Inserito = Value
            End Set
        End Property

        Public Property CodiceStatoDocumento() As String
            Get
                Return _CodiceStatoDocumento
            End Get
            Set(ByVal Value As String)
                _CodiceStatoDocumento = Value
            End Set
        End Property


        Public Property DataDocumento() As Date?
            Get
                Return Me._DataDocumento
            End Get
            Set(ByVal value As Date?)
                Me._DataDocumento = value
            End Set
        End Property

        Public Property IDModelloDocumento() As Integer?
            Get
                Return (Me._IDModelloDocumento)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDModelloDocumento = Value
            End Set
        End Property

        Public Property ModelloDocumento() As ModelloDocumento
            Get
                Return (Me._ModelloDocumento)
            End Get
            Set(ByVal Value As ModelloDocumento)
                Me._ModelloDocumento = Value

                If Not Me._ModelloDocumento Is Nothing Then Me._IDModelloDocumento = Me._ModelloDocumento.ID
            End Set
        End Property

        Public Property Anno() As Int16?
            Get
                Return (Me._Anno)
            End Get
            Set(ByVal Value As Int16?)
                Me._Anno = Value
            End Set
        End Property

        Public Property Numero() As String
            Get
                Return (Me._Numero)
            End Get
            Set(ByVal Value As String)
                Me._Numero = Value
            End Set
        End Property


#End Region
#Region "Ereditati"
        Public Overrides Function Clone() As Object
            Dim t As Type = Me.[GetType]()
            Dim newObject As Object = Activator.CreateInstance(t)
            DirectCast(newObject, Documento).ModelloDocumento = Me.ModelloDocumento
            DirectCast(newObject, Documento).Descrizione = Me.Descrizione
            Return newObject
        End Function
        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDocumento", "IDModelloDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoDocumento", "IDStato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Stato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneStato", "Stato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceStatoDocumento", "CodiceStatoDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceStato", "CodiceStatoDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCreazione", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataDocumento", "DataDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Oggetto", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Numero", "Numero")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Anno", "Anno")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Inserito", "Inserito")
            DataUtility.PutCampoDBInProprieta(Me.ModelloDocumento, _dr, "ID", "ID")
            DataUtility.PutCampoDBInProprieta(Me.ModelloDocumento, _dr, "NomeDocumento", "Nome")
            DataUtility.PutCampoDBInProprieta(Me.ModelloDocumento, _dr, "DescrizioneDocumento", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperazione", "IDUtenteOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompilataDaModulo", "CompilataDaModulo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "versione", "Versione")

        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocumento", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDocumento", "IDModelloDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoDocumento", "IDStato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Stato", "Stato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCreazione", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataDocumento", "DataDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Oggetto", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Numero", "Numero")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Anno", "Anno")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Inserito", "Inserito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperazione", "IDUtenteOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompilataDaModulo", "CompilataDaModulo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "versione", "Versione")
            Return _dr
        End Function
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "GretaEasyControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Creazione", "DataCreazione", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Cancellazione", "DataCancellazione", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Oggetto", "Descrizione", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Return Me._ListaTipologiaCampi
            End Get
        End Property
#End Region

#Region "Metodi"

#End Region


    End Class
End Namespace

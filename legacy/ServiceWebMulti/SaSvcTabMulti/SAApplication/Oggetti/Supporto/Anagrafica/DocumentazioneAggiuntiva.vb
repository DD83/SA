Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class DocumentazioneAggiuntiva
        Inherits OggettoAnagrafica

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("DocumentazioneAggiuntiva", "DocumentazioneAggiuntiva", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoDocumentazioneAggiuntiva", "ID")
            DataUtility.PutCampoDBInProprieta(Me.DocumentazioneAggiuntiva, _dr, "IDDocumentazioneAggiuntiva", "ID")
            DataUtility.PutCampoDBInProprieta(Me.DocumentazioneAggiuntiva, _dr, "DocumentazioneAggiuntiva", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Attivo", "Attivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocRichiesta", "IDRichiesta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Documentazione", "Documentazione")


        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoDocumentazioneAggiuntiva", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.DocumentazioneAggiuntiva, _dr, "IDDocumentazioneAggiuntiva", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Attivo", "Attivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocRichiesta", "IDRichiesta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Documentazione", "Documentazione")


            Return _dr
        End Function
#End Region

#Region "Property"

        Private _DocumentazioneAggiuntiva As TipoGenerico
        Private _Fornitore As Fornitore        Private _IDRichiesta As Integer?        Private _Attivo As Boolean?        Private _Documentazione As Boolean?
        Public Property Documentazione() As Boolean?
            Get
                Return _Documentazione
            End Get
            Set(ByVal Value As Boolean?)
                _Documentazione = Value
            End Set
        End Property

        Public Property Attivo() As Boolean?
            Get
                Return _Attivo
            End Get
            Set(ByVal Value As Boolean?)
                _Attivo = Value
            End Set
        End Property

        Public Property Fornitore() As Fornitore
            Get
                Return _Fornitore
            End Get
            Set(ByVal Value As Fornitore)
                _Fornitore = Value
            End Set
        End Property


        Public Property IDRichiesta() As Integer?
            Get
                Return _IDRichiesta
            End Get
            Set(ByVal Value As Integer?)
                _IDRichiesta = Value
            End Set
        End Property


        Public Property DocumentazioneAggiuntiva() As TipoGenerico
            Get
                Return _DocumentazioneAggiuntiva
            End Get
            Set(ByVal Value As TipoGenerico)
                _DocumentazioneAggiuntiva = Value
            End Set
        End Property

#End Region

        Public Sub New()
            Me.DocumentazioneAggiuntiva = New TipoGenerico
        End Sub
    End Class
End Namespace

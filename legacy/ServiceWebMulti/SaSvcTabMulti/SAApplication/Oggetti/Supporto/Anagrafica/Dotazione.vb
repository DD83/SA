Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Dotazione
        Inherits OggettoAnagrafica

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("Dotazione", "Dotazione", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("TipoTariffario", "IDTipoTariffario", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Codice", "Codice", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDotazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Dotazione", "Dotazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoTariffario", "IDTipoTariffario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoTariffario", "TipoTariffario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaDotazioneFornitore", "IDCollegamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoFornitoreDotazione", "IDCollegamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDotazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Dotazione", "Dotazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoTariffario", "IDTipoTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoTariffario", "TipoTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")

            Return _dr
        End Function
#End Region

#Region "Property"

        Private _Dotazione As String
        ' Private _TipoTariffario As TipoTariffario        Private _Codice As String        Private _IDFornitore As Integer?        Private _IDCollegamento As Integer?        Private _IDPratica As Integer?        Private _IDCollegamentoPraticaFornitore As Integer?        Public Property IDCollegamentoPraticaFornitore() As Integer?
            Get
                Return _IDCollegamentoPraticaFornitore
            End Get
            Set(ByVal Value As Integer?)
                _IDCollegamentoPraticaFornitore = Value
            End Set
        End Property
        Public Property IDPratica() As Integer?
            Get
                Return _IDPratica
            End Get
            Set(ByVal Value As Integer?)
                _IDPratica = Value
            End Set
        End Property


        Public Property IDCollegamento() As Integer?
            Get
                Return _IDCollegamento
            End Get
            Set(ByVal Value As Integer?)
                _IDCollegamento = Value
            End Set
        End Property

        Public Property IDFornitore() As Integer?
            Get
                Return _IDFornitore
            End Get
            Set(ByVal Value As Integer?)
                _IDFornitore = Value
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
        'Public Property TipoTariffario() As TipoTariffario
        '    Get
        '        Return _TipoTariffario
        '    End Get
        '    Set(ByVal Value As TipoTariffario)
        '        _TipoTariffario = Value
        '    End Set
        'End Property

        Public Property Dotazione() As String
            Get
                Return _Dotazione
            End Get
            Set(ByVal Value As String)
                _Dotazione = Value
            End Set
        End Property

#End Region

    End Class
End Namespace

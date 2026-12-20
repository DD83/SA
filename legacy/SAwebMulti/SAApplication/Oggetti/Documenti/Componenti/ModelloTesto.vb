Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Elementi
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Configuration

Namespace Oggetti.Documenti.Componenti
    <Serializable()>
    Public Class ModelloTesto
        Implements IOggetto

#Region "Proprietà"

        Public Property TestoIntestazioneCompilato() As String
        Public Property TestoOggettoCompilato() As String
        Public Property TestoCorpoCompilato() As String
        Public Property TestoPièDiPaginaCompilato() As String
        Public Property CodFunModifica() As String
        Public Property NomeModello() As String
        Public Property TipoModello() As TipoGenerico
        Public Property IDDatiDocumento() As Integer?
        Public Property Intestazione() As String
        Public Property Oggetto() As String
        Public Property Corpo() As String
        Public Property PièDiPagina() As String
        Public Property VariabiliModello() As List(Of VariabileModello)
        Public ReadOnly Property DataOperazione() As Date?
            Get
                Return DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            End Get
        End Property

#End Region

#Region "Ereditati"

        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IDStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato

#End Region

#Region "Metodi Ereditati"


        Public Overridable Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTestoCompilato", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDModello", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "IDTipoModello", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me.TipoModello, _dr, "TipoModello", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeModello", "NomeModello")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodFunModifica", "CodFunModifica")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoIntestazione", "Intestazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoOggetto", "Oggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoCorpo", "Corpo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoPièDiPagina", "PièDiPagina")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoIntestazioneCompilato", "TestoIntestazioneCompilato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoOggettoCompilato", "TestoOggettoCompilato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoCorpoCompilato", "TestoCorpoCompilato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoPièDiPaginaCompilato", "TestoPièDiPaginaCompilato")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperazione", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

        End Sub

        Public Overridable Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTestoCompilato", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDModello", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoModello, _dr, "IDTipoModello", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeModello", "NomeModello")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodFunModifica", "CodFunModifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoIntestazione", "Intestazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoOggetto", "Oggetto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoCorpo", "Corpo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoPièDiPagina", "PièDiPagina")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoIntestazioneCompilato", "TestoIntestazioneCompilato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoOggettoCompilato", "TestoOggettoCompilato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoCorpoCompilato", "TestoCorpoCompilato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoPièDiPaginaCompilato", "TestoPièDiPaginaCompilato")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperazione", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

            Return _dr

        End Function

#End Region

        Public Sub New()
            Me.TipoModello = New TipoGenerico
        End Sub


    End Class

End Namespace

Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class UtenteSoft
        Inherits OggettoAnagrafica

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoAssicurazioneUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizio", "DataInizio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFine", "DataFine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoIterPredefinito", "IDStatoIterPredefinito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StatoIter", "StatoIter")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompetenzaDal", "CompetenzaDal")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompetenzaAl", "CompetenzaAl")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "BloccoAperturaPratica", "BloccoAperturaPratica")
            DataUtility.PutCampoDBInProprieta(Me.Utente, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Utente.Persona, _dr, "Nominativo", "Denominazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRegioneCompetenza", "IDRegioneCompetenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RegioneCompetenza", "RegioneCompetenza")
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoAssicurazioneUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Regione", "Regione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizio", "DataInizio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFine", "DataFine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoIterPredefinito", "IDStatoIterPredefinito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompetenzaDal", "CompetenzaDal")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompetenzaAl", "CompetenzaAl")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "BloccoAperturaPratica", "BloccoAperturaPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Utente, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRegioneCompetenza", "IDRegioneCompetenza")
            Return _dr
        End Function
#End Region

#Region "Property"

        Public Property IDAssicurazione() As Integer?
        Public Property Utente() As Utente
        Public Property DataInizio() As Date?
        Public Property DataFine() As Date?
        Public Property IDStatoIterPredefinito As Integer?
        Public Property StatoIter As String
        Public Property CompetenzaDal As Date?
        Public Property CompetenzaAl As Date?
        Public Property BloccoAperturaPratica As Boolean?
        Public Property IDRegioneCompetenza As Integer?
        Public Property RegioneCompetenza As String


#End Region

        Public Sub New()
            Me.Utente = New Utente
        End Sub
    End Class
End Namespace

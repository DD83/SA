Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class RichiamoFornitore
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoFornitoreRichiamo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me.TipoRichiamo, _dr, "IDTipoRichiamo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoRichiamo, _dr, "TipoRichiamo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRichiamo", "DataRichiamo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteRichiamo", "NoteRichiamo")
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
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoFornitoreRichiamo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoRichiamo, _dr, "IDTipoRichiamo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoRichiamo, _dr, "TipoRichiamo", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRichiamo", "DataRichiamo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteRichiamo", "NoteRichiamo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")

            Return _dr
        End Function
#End Region

#Region "Property"

        Public Property IDFornitore() As Integer?
        Public Property DataRichiamo() As Date?
        Public Property TipoRichiamo() As TipoGenerico
        Public Property NoteRichiamo As String

#End Region


        Public Sub New()
            TipoRichiamo = New TipoGenerico
        End Sub
    End Class
End Namespace

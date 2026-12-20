Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class BonificoFornitore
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

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDBonificoFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPagamento", "IDDatiDocPagamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ImportoBonifico", "ImportoBonifico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataBonifico", "DataBonifico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Entrata", "Entrata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IntestazioneCC", "IntestazioneCC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IBAN", "IBAN")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "Maturato", "Maturato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Attrezzature", "Attrezzature")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Acconti", "Acconti")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDBonificoFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDFornitore", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPagamento", "IDDatiDocPagamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ImportoBonifico", "ImportoBonifico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataBonifico", "DataBonifico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Entrata", "Entrata")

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

        Public Property Fornitore() As Fornitore
        Public Property IDDatiDocPagamento() As Integer?
        Public Property Maturato() As Decimal?
        Public Property Attrezzature() As Decimal?
        Public Property Acconti() As Decimal?
        Public Property ImportoBonifico() As Decimal?
        Public Property DataBonifico() As Date?
        Public Property Entrata As Boolean?
        Public Property IBAN As String
        Public Property IntestazioneCC As String
#End Region


        Public Sub New()
            Me.Fornitore = New Fornitore
        End Sub


    End Class
End Namespace

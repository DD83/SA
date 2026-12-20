Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class Infrazione
        Inherits Documento

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.DettagliInfrazione = New List(Of DettaglioInfrazione)
            Me.Fornitore = New Fornitore
        End Sub
#End Region
#Region "Proprietà"

        Public Property Fornitore() As Fornitore
        Public Property DettagliInfrazione() As List(Of DettaglioInfrazione)
        Public Property Nota As String

#End Region
#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = New List(Of Campo)
                Me._ListaTipologiaCampi.Add(New Campo("Stato", "IDStato", "Intero", "SAControl.Controlli.GeDropDownList", "GetStati", True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Inserimento", "DataCreazione", "Data", "SAControl.AjaxComponenti.GeAjaxDateBetween", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nota", "Nota")

        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nota", "Nota")

            Return _dr
        End Function
#End Region

    End Class
End Namespace

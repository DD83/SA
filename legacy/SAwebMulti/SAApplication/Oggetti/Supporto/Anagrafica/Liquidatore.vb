Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Liquidatore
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
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDLiquidatore", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDCentroLiquidazione", "ID")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cognome", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodLiquidatore", "CodLiquidatore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Pec", "Pec")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Email", "Email")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cellulare", "Cellulare")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telefono", "Telefono")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fax", "Fax")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")


            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdUtenteCancellazione", "IdUtenteCancellazione")


        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDLiquidatore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDCentroLiquidazione", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cognome", "Cognome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodLiquidatore", "CodLiquidatore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Pec", "Pec")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Email", "Email")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cellulare", "Cellulare")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telefono", "Telefono")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fax", "Fax")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")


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
        Public Property Cognome() As String
        Public Property Nome() As String
        Public Property Pec() As String
        Public Property Email As String
        Public Property Cellulare As String
        Public Property Telefono As String
        Public Property Fax As String
        Public Property Note As String
        Public Property CodLiquidatore As String
        Public ReadOnly Property Denominazione As String

            Get

                Return If(String.IsNullOrEmpty(Cognome), "", Cognome) & If(String.IsNullOrEmpty(Nome), "", " " & Nome) & If(String.IsNullOrEmpty(Nome), "", " - " & Fornitore.Persona.Denominazione)
            End Get
        End Property



#End Region


        Public Sub New()
            Me.Fornitore = New Fornitore
        End Sub
    End Class
End Namespace

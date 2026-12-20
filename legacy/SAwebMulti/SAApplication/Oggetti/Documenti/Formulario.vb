Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti.Componenti
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Namespace Oggetti.Documenti
    <Serializable()> _
    Public Class Formulario
        Inherits Documento

#Region "Costruttori"
        Public Sub New()
            MyBase.New()
            Me.CLO = New Fornitore(SAApplication.Controller.Supporto.Anagrafica.TipoGenericoController.GetOggetto("CLO", TipoGenerico.TipiGenerici.Fornitore))
            Me.Zona = New Zona
            Me.Fascicolo = New Fascicolo
            ' Me.Risorsa = New Risorsa
        End Sub

#End Region
#Region "Proprietà"
      
        Private _Risorsa As ElementoFascicolo
        Public ReadOnly Property Risorsa() As ElementoFascicolo
            Get
                Dim _ef As New ElementoFascicolo
                _ef.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                Dim alle As List(Of ElementoFascicolo) = Me.Fascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
                If alle.Count > 0 Then
                    _ef = alle.Last
                End If
                Return _ef
            End Get
        End Property

        Public Property Zona() As Zona
        Public Property CLO() As Fornitore
        Public Property DataSvuotamento() As Date?
      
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
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDRegione", "IDRegione")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "Regione", "Regione")
            DataUtility.PutCampoDBInProprieta(Me.CLO, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataSvuotamento", "DataSvuotamento")


        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDRegione", "IDRegione")
            _dr = DataUtility.PutProprietaInCampoDB(Me.CLO, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataSvuotamento", "DataSvuotamento")

            Return _dr
        End Function
#End Region

    End Class
End Namespace

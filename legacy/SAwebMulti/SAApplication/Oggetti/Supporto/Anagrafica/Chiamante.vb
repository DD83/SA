Imports System.Text
Imports SAApplication.Eccezioni
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports SAApplication.Oggetti.Documenti.Componenti
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Chiamante
        Inherits OggettoAnagrafica
        Implements ICloneable

        Public Sub New()
            Me.Persona = New Persona()
            Me.TipoChiamante = New TipoGenerico(TipoGenerico.TipiGenerici.TipoChiamante)
            Me.TipoChiamante.Codice = ""
            Me.Zona = New Zona
        End Sub
#Region "Property"
        Public Property Persona As Persona
        Public Property TipoChiamante As TipoGenerico
        Public Property IDDatiDocumento As Integer?
        Public Property Zona As Zona
        Public Property Telefono As String
        Public Property TesseraACIChiamante As String
#End Region
        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDChiamante", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoChiamante, _dr, "IDTipoChiamante", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoChiamante, _dr, "TipoChiamante", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDPersona", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDPersonaChiamante", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "Cognome", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "Chiamante", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telefono", "Telefono")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TesseraACIChiamante", "TesseraACIChiamante")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDComuneChiamante", "IDComune")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "ComuneChiamante", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDChiamante", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoChiamante, _dr, "IDTipoChiamante", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDPersona", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "Cognome", "Cognome")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDComune", "IDComune")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telefono", "Telefono")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TesseraACIChiamante", "TesseraACIChiamante")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocumento", "IDDatiDocumento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            Return _dr
        End Function

        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Object = Activator.CreateInstance(t)
            DirectCast(newObject, Chiamante).TipoChiamante = Me.TipoChiamante
            DirectCast(newObject, Chiamante).Zona = Me.Zona
            DirectCast(newObject, Chiamante).Persona = Me.Persona
            DirectCast(newObject, Chiamante).Telefono = Me.Telefono
            Return newObject
        End Function
    End Class
End Namespace

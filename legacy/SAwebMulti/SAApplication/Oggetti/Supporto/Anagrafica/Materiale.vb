Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Materiale
        Inherits OggettoAnagrafica

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Sub New()
            Me.TipoMateriale = New TipoGenerico
        End Sub

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("Tipo Materiale", "IDTipoMateriale", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Codice", "Codice", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property
        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me.TipoMateriale, _dr, "IDTipoMateriale", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoMateriale, _dr, "TipoMateriale", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.TipoMateriale, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDScaricoMateriale", "IDScaricoMateriale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCaricoMateriale", "IDCaricoMateriale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ValoreScaricato", "ValoreScaricato")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Valore", "Valore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ValoreResiduo", "ValoreResiduo")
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
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoMateriale, _dr, "IDTipoMateriale", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoMateriale, _dr, "TipoMateriale", "DescrizioneTipo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoMateriale, _dr, "Codice", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDScaricoMateriale", "IDScaricoMateriale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ValoreScaricato", "ValoreScaricato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Valore", "Valore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCarico", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaFornitore", "IDCollegamentoPraticaFornitore")
            Return _dr
        End Function

#End Region

#Region "Property"
        Private _TipoMateriale As TipoGenerico
        Private _IDFornitore As Integer?        Private _IDScaricoMateriale As Integer?        Private _IDPratica As Integer?
        Private _Codice As String
        Private _ValoreScaricato As Decimal?        Private _ValoreResiduo As Decimal?        Private _Valore As Decimal?        Private _IDCaricoMateriale As Integer?        Private _IDCollegamentoPraticaFornitore As Integer?        Public Property IDCollegamentoPraticaFornitore() As Integer?
            Get
                Return _IDCollegamentoPraticaFornitore
            End Get
            Set(ByVal Value As Integer?)
                _IDCollegamentoPraticaFornitore = Value
            End Set
        End Property

        Public Property IDCaricoMateriale() As Integer?
            Get
                Return _IDCaricoMateriale
            End Get
            Set(ByVal Value As Integer?)
                _IDCaricoMateriale = Value
            End Set
        End Property

        Public Property Valore() As Decimal?
            Get
                Return _Valore
            End Get
            Set(ByVal Value As Decimal?)
                _Valore = Value
            End Set
        End Property

        Public Property ValoreResiduo() As Decimal?
            Get
                Return _ValoreResiduo
            End Get
            Set(ByVal Value As Decimal?)
                _ValoreResiduo = Value
            End Set
        End Property

        Public Property ValoreScaricato() As Decimal?
            Get
                Return _ValoreScaricato
            End Get
            Set(ByVal Value As Decimal?)
                _ValoreScaricato = Value
            End Set
        End Property



        Public Property TipoMateriale() As TipoGenerico
            Get
                Return _TipoMateriale
            End Get
            Set(ByVal Value As TipoGenerico)
                _TipoMateriale = Value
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

        Public Property IDScaricoMateriale() As Integer?
            Get
                Return _IDScaricoMateriale
            End Get
            Set(ByVal Value As Integer?)
                _IDScaricoMateriale = Value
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

        <UIHint("SAControl.AjaxControlli.GeAjaxTextBox")> _
   <DisplayName("Codice")> _
    <DefaultValue("")> _
    <Category("Nessuno")> _
        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
            End Set
        End Property


#End Region




    End Class
End Namespace

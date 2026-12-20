Imports System.Text
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Contatto
        Inherits OggettoAnagrafica
        Public Sub New()
            Me.TipoContatto = New TipoGenerico(TipoGenerico.TipiGenerici.Contatto)
        End Sub
#Region "Proprietà"
        Private _TipoContatto As TipoGenerico
        Private _Valore As String
        Private _Referente As String
        Private _Predefinito As Boolean
        Private _IDPersona As Integer?
        Private _IDCorpo As Integer?

        Public Property IDPersona() As Integer?
            Get
                Return _IDPersona
            End Get
            Set(ByVal Value As Integer?)
                _IDPersona = Value
            End Set
        End Property

        Public Property Predefinito() As Boolean
            Get
                Return _Predefinito
            End Get
            Set(ByVal Value As Boolean)
                _Predefinito = Value
            End Set
        End Property
        Public Property Referente() As String
            Get
                Return _Referente
            End Get
            Set(ByVal Value As String)
                _Referente = Value
            End Set
        End Property
        Public Property Valore() As String
            Get
                Return _Valore
            End Get
            Set(ByVal Value As String)
                _Valore = Value
            End Set
        End Property
        Public Property TipoContatto() As TipoGenerico
            Get
                Return _TipoContatto
            End Get
            Set(ByVal Value As TipoGenerico)
                _TipoContatto = Value
            End Set
        End Property

#End Region


#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, True, False))
                Me._ListaTipologiaCampi.Add(New Campo("Valore", "Valore", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Referente", "Referente", "Stringa", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("TipoContatto", "TipoContatto", "Intero", "SAControl.Controlli.GeDropDownList", "GetTipoContatto", True, True))
                Return MyBase.ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDContatto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Valore", "Valore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Contatto", "Valore")
            DataUtility.PutCampoDBInProprieta(Me.TipoContatto, _dr, "ContattoCodice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Referente", "Referente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Predefinito", "Predefinito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ContattoPredefinito", "Predefinito")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "IDPersona")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoContatto", "IDTipoContatto")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoContatto", "TipoContatto")
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDContatto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Valore", "Valore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "IDPersona")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Referente", "Referente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Predefinito", "Predefinito")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoContatto, _dr, "IDTipoContatto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoContatto", "TipoContatto")
            Return _dr
        End Function

#End Region

#Region "Shared"

#End Region

    End Class
End Namespace


Namespace Oggetti.EntitaWorkFlow.Passi
    <Serializable()> _
    Public Class Conferma
        Inherits Azione
#Region "Costruttori"
        Public Sub New()
            MyBase.New()
        End Sub
#End Region
#Region "Metodi Ereditati"

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IniziaNumerazioneNo", "IniziaNumerazioneNo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IniziaProtocollazioneNo", "IniziaProtocollazioneNo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoDocumentoNo", "IDStatoDocumentoNo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoBottoneSi", "TestoBottoneSi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoBottoneNo", "TestoBottoneNo")

        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IniziaNumerazioneNo", "IniziaNumerazioneNo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IniziaProtocollazioneNo", "IniziaProtocollazioneNo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoDocumentoNo", "IDStatoDocumentoNo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoBottoneSi", "TestoBottoneSi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoBottoneNo", "TestoBottoneNo")

            Return _dr
        End Function
#End Region
#Region "Proprietà"

        Private _IniziaNumerazioneNo As Boolean?
        Private _IniziaProtocollazioneNo As Boolean?
        Private _IDStatoDocumentoNo As Integer
        Private _TestoBottoneSi As String
        Private _TestoBottoneNo As String

        Public Property IniziaNumerazioneNo() As Boolean?
            Get
                Return (Me._IniziaNumerazioneNo)
            End Get
            Set(ByVal Value As Boolean?)
                Me._IniziaNumerazioneNo = Value
            End Set
        End Property

        Public Property IniziaProtocollazioneNo() As Boolean?
            Get
                Return (Me._IniziaProtocollazioneNo)
            End Get
            Set(ByVal Value As Boolean?)
                Me._IniziaProtocollazioneNo = Value
            End Set
        End Property

        Public Property IDStatoDocumentoNo() As Integer?
            Get
                Return (Me._IDStatoDocumentoNo)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDStatoDocumentoNo = Value
            End Set
        End Property

        Public Property TestoBottoneSi() As String
            Get
                Return (Me._TestoBottoneSi)
            End Get
            Set(ByVal Value As String)
                Me._TestoBottoneSi = Value
            End Set
        End Property

        Public Property TestoBottoneNo() As String
            Get
                Return (Me._TestoBottoneNo)
            End Get
            Set(ByVal Value As String)
                Me._TestoBottoneNo = Value
            End Set
        End Property

        Public Overrides ReadOnly Property IdTipoStep() As Passo.TipiPasso
            Get
                Return TipiPasso.Conferma
            End Get
        End Property
#End Region
    End Class
End Namespace

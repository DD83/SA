Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Reflection
Imports SAApplication.Controller
Imports SAControl
Imports System.ComponentModel
Imports SAApplication.DataUtility.Serializzazione
Partial Public Class RicercaDocumentiTuring
    Inherits ControlloDocumentoBase
    Dim _LinkModifica As String = "~/OggettiAnagrafica/InserimentoDinamico.aspx"
    Public Property Ricerca() As SAApplication.Oggetti.Ricerca
        Get
            Return LeggiDatiTemporanei(ViewState("Ricerca"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.Ricerca)
            ViewState("Ricerca") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim DM As New SAApplication.DataManager
        _LinkModifica = "~/Workflow/turing.aspx?CodFun=turing&IDWF=" & Me.Page.Request.Params("IDWF")
        Try
            Dim CodRic As String = "RicDoc"
            Dim _ModelloDocumento As ModelloDocumento = Me.Documento.ModelloDocumento
            If Not String.IsNullOrEmpty(_ModelloDocumento.CodiceRicerca) Then
                CodRic = _ModelloDocumento.CodiceRicerca
            End If
            Dim _Ricerca As SAApplication.Oggetti.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, CodRic)
            RicercaOggetto.Ricerca = _Ricerca
            RicercaOggetto.LinkModifica = _LinkModifica
            If Not IsPostBack Then
                RicercaOggetto.Parametro1 = _ModelloDocumento.ID
                RicercaOggetto.Parametro2 = Me.IDPasso
            End If

            RicercaOggetto.LinkModificaParametro = "IDDatiDoc"
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try
    End Sub

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return Me.Documento.ModelloDocumento.Controller & ",SAApplication, Version=1.0.0.0"
        End Get
    End Property
End Class
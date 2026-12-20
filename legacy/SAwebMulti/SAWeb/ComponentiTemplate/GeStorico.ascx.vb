Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.ComponentModel
Imports System.Drawing
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Partial Public Class GeStorico
    Inherits System.Web.UI.UserControl

    <Description("OggettoStorico"), DefaultValue(Storico.OggettiStorico.Albero), Category("Appearance")> _
    Public Property OggettoStorico() As Storico.OggettiStorico
        Get
            Return ViewState("OggettoStorico")
        End Get
        Set(ByVal value As Storico.OggettiStorico)
            ViewState("OggettoStorico") = value
        End Set
    End Property
    <Description("IDOggetto"), DefaultValue(-1), Category("Appearance")> _
      Public Property IDOggetto() As Integer?
        Get
            Return ViewState("IDOggetto")
        End Get
        Set(ByVal value As Integer?)
            Me.ViewState("IDOggetto") = value
        End Set
    End Property
    Public ReadOnly Property IdentitaCorrente() As Utente
        Get
            Return CType(Me.Page, PaginaBase).IdentitaCorrente
        End Get
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.DataBind()
    End Sub

    Public Overrides Sub DataBind()
        MyBase.DataBind()
        Dim DM As New SAApplication.DataManager

        Try
            If Me.Visible = True Then
                Dim _Ricerca As SAApplication.Oggetti.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, "RicStor")
                RicStorico.Ricerca = _Ricerca
                RicStorico.Parametro1 = Me.OggettoStorico
                RicStorico.Parametro2 = Me.IDOggetto
                RicStorico.CaricaRicerca()
                RicStorico.EseguiRicerca()
            End If

        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try
    End Sub
End Class
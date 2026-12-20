Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
'Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
'Imports SAApplication.Controller.Documenti
'Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports System.Web.UI
Imports System.Reflection
Partial Public Class RicercaDocumento
    Inherits PaginaBase

    Dim _LinkModifica As String = "~/WorkFlow/Turing.aspx"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim DM As New SAApplication.DataManager
        Dim CodiceRicerca As String = Request.Params("CodRic")
        _LinkModifica = _LinkModifica & "&CodRic=" & CodiceRicerca
        Try
            Dim _Ricerca As SAApplication.Oggetti.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, CodiceRicerca)
            OggettoRicerca.Ricerca = _Ricerca
            'If Me.Funzione.FunzioniFiglie.Count > 0 Then
            OggettoRicerca.LinkModifica = _LinkModifica & "&IDDatiDoc={0}"
            'End If
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try
        Me.MostraAzioniDisponibili = False
    End Sub
    Protected Overrides Sub OnLoadComplete(ByVal e As System.EventArgs)
        MyBase.OnLoadComplete(e)
        OggettoRicerca.EseguiRicerca()
    End Sub
    Public Overrides Sub Inserisci()
        MyBase.Inserisci()
        Response.Redirect(_LinkModifica)
    End Sub
End Class
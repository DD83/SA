Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Reflection
Imports SAApplication.Controller
Imports SAControl
Imports System.ComponentModel

Partial Public Class ListeDinamiche
    Inherits PaginaBase
    Dim _LinkModifica As String = "~/OggettiAnagrafica/InserimentoDinamico.aspx"
    Dim _Parametro As String = "ID"

    Private Sub ListeDinamiche_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
    End Sub

    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MostraAzioniDisponibili = False
        Dim DM As New SAApplication.DataManager
        'If Me.MasterPageFile = "MasterPage.master" Then
        If Me.Request.Params("RicDoc") Is Nothing OrElse Me.Request.Params("RicDoc") = "0" Then
            Funzione.FunzioniFiglie = FunzioneController.CaricaFunzioniFiglieAutorizzate(Funzione.ID, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
            _LinkModifica = "~/" & Funzione.FunzioniFiglie(0).LinkUrl & "?CodFun=" & Funzione.FunzioniFiglie(0).Codice
            If Me.Funzione.FunzioniFiglie.Count > 0 Then
                RicOgg.LinkModificaParametro = "ID"
                RicOgg.LinkModifica = _LinkModifica
            End If
        Else
            RicOgg.LinkModifica = "~/workflow/Turing.aspx?CodFun=Turing"
            RicOgg.LinkModificaParametro = "IdDatiDoc"
        End If

        '~/OggettiAnagrafica/InserimentoDinamico.aspx

        'End If
        Try

            Dim _Ricerca As SAApplication.Oggetti.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, Me.Funzione.Codice)
            RicOgg.Ricerca = _Ricerca
            GePannello1.Titolo = _Ricerca.Descrizione
            If Me.Sicurezza.Inserisci Then cmd_Aggiungi.Visible = True
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try
    End Sub
    Protected Overrides Sub OnLoadComplete(ByVal e As System.EventArgs)
        MyBase.OnLoadComplete(e)
        If Not IsPostBack Then
            RicOgg.EseguiRicerca()
        End If
    End Sub
    Public Overrides Sub Inserisci()
        MyBase.Inserisci()
        Response.Redirect(_LinkModifica)
    End Sub
    Protected Sub CreaNuovo(ByVal sender As Object, ByVal e As EventArgs)
        Inserisci()
    End Sub
    Protected Sub Esporta(ByVal sender As Object, ByVal e As EventArgs)
        RicOgg.Esporta()
        'If RicOgg.IDRicercaEsportata IsNot Nothing Then
        '    cmd_exporttoExcel.PostBackUrl = "~/Handler/ExportRicercaSuExcel.ashx?Id=" & RicOgg.IDRicercaEsportata

        'End If
    End Sub
End Class
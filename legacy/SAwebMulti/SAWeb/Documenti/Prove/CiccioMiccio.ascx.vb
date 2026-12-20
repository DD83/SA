Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports DocGreta = SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Partial Public Class CiccioMiccio
    Inherits ControlloDocumentoBase

    Protected Friend Overrides ReadOnly Property Controller() As String
        Get
            Return "SAApplication.Controller.Documenti.CiccioMiccioController,SAApplication, Version=1.0.0.0"
        End Get

    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim DM As New DataManager
        Try
            If Me.IDDatiDocumento.HasValue Then
                txt_Prova.ValoreDB = DirectCast(Me.Documento, DocGreta.CiccioMiccio).Prova
                'GePersona1.Persona = DirectCast(Me.Documento, DocGreta.CiccioMiccio).Persona
            Else
                'GePersona1.Persona = New Persona
            End If
        Catch gex As GretaEasyEccezione
            Throw gex
        Catch ex As Exception
            Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
        End Try
    End Sub

    Public Overrides Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)
        'Me.ManagerErrori.Errori.Push(New Errore(stringone))
        'Me.ManagerErrori.Errori.Push(New Errore(stringone))
        'Return

        Dim _CiccioMiccio As DocGreta.CiccioMiccio = Me.Documento
        _CiccioMiccio.ID = Me.IDDatiDocumento
        MyBase.Salva(DM, _SalvaInBozza)
        _CiccioMiccio.IDUtente = Me.IdentitaCorrente.ID
        GestioneOgetti.ScriviProprieta(_CiccioMiccio, "Prova", txt_Prova.ValoreDB)
        'GestioneOgetti.ScriviProprieta(_CiccioMiccio, "Persona", GePersona1.ValoreDB)
        _CiccioMiccio = CiccioMiccioController.Aggiorna(DM, _CiccioMiccio)
        Me.Documento = _CiccioMiccio
    End Sub

    Private Sub txt_Prova_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Prova.TextChanged
        If txt_Prova.Text = "Ciao" Then
            Me.TestoConfermaSuProsegui = "Stocazzo"
        Else
            Me.TestoConfermaSuProsegui = Nothing
        End If

    End Sub
End Class
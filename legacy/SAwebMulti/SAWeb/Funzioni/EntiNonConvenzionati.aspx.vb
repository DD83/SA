Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports System.Text
Imports SAApplication
Partial Public Class EntiNonConvenzionati
    Inherits PaginaBase
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni(Nothing).ToArray, "IDRegione", "Regione", True, True)
            StrumentiControllo.RiempiListe(ddl_Provincia.Items, ZonaController.GetProvince(Nothing, Nothing, Nothing).ToArray, "IDProvincia", "Provincia", True, True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim IDRegione As Integer?
        Dim IDProvincia As Integer?

        If IsNumeric(ddl_Regione.SelectedValue) Then IDRegione = ddl_Regione.SelectedValue
        If IsNumeric(ddl_Provincia.SelectedValue) Then IDProvincia = ddl_Provincia.SelectedValue

        Dim _ds As DataSet = Statistiche.EntiNonConvenzionati(IDRegione, IDProvincia, txt_commerciale.Text)
        Dim _Stampa As New Stampa
        _Stampa.Risorsa.NomeFile = "EntiNonConvenzionati_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
        _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
        _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
        _Stampa.Risorsa.Chiave3 = "EntiNonConv"
        _Stampa.Risorsa.Chiave4 = "pdf"
        _Stampa.Risorsa.Versione = 999
        Dim d As New Controller.DocumentoController
        _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, "EntiNonConvenzionati.rdlc", _DS, True)

        Dim Script As New StringBuilder
        Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

        ScriptManager.RegisterClientScriptBlock(UPdatepan, Me.GetType(), "SCRIPT", Script.ToString, True)

    End Sub


    Private Sub ddl_Regione_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Regione.SelectedIndexChanged
        If IsNumeric(ddl_Regione.SelectedValue) Then
            StrumentiControllo.RiempiListe(ddl_Provincia.Items, ZonaController.GetProvince(CInt(ddl_Regione.SelectedValue), Nothing, Nothing).ToArray, "IDProvincia", "Provincia", True, True)
        End If
    End Sub
End Class
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports System.Text
Imports SAApplication
Imports System.IO
Imports SAApplication.Controller.Supporto

Partial Public Class StatisticheRiepilogoCompagnie
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

            StrumentiControllo.RiempiListe(ddl_Gruppi.Items, AssicurazioneController.GetAssicurazioni("GrupAss").ToArray, "ID", "Persona.Denominazione", True)
            StrumentiControllo.RiempiListe(ddl_Assicurazioni.Items, AssicurazioneController.GetAssicurazioni("Ass").ToArray, "ID", "Persona.Denominazione", True)
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click

        Dim Report As String
        Report = "StatisticheRiepilogoCompagnie"
        Dim _DS As DataSet = CaricaDS()
        If _DS IsNot Nothing Then


            Dim _Stampa As New Stampa
            _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
            _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
            _Stampa.Risorsa.Chiave3 = Report
            _Stampa.Risorsa.Chiave4 = "pdf"
            Dim d As New Controller.DocumentoController
            _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

            Dim Script As New StringBuilder
            Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

            System.Web.UI.ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)
        End If
    End Sub

    Private Sub cmd_exportSuExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_exportSuExcel.Click
              Dim _MS As New MemoryStream
            Dim _DS As DataSet = CaricaDS()
            If _DS IsNot Nothing Then

                Dim Report As String
                Report = "StatisticheRiepilogoCompagnie"

                SAApplication.Utility.Excel.EsportaInExcel("Riepilogo compagnie", _DS, _MS)
                _MS.Close()

                DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

                Dim _Stampa As New Stampa
                _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".xls"
                _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _Stampa.Risorsa.Chiave3 = Report
                _Stampa.Risorsa.Chiave4 = "xls"
                _Stampa.Risorsa.Versione = 999
                _Stampa.Risorsa.ByteData = _MS.ToArray

                RisorsaController.Aggiorna(_Stampa.Risorsa, False)


                Dim Script As New StringBuilder
                Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

                ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)
            End If

    End Sub

    Private Function CaricaDS() As DataSet
        Dim _DS As DataSet = Nothing
        Try
            Dim Report As String
            Report = "StatisticheRiepilogoCompagnie"
            _DS = Statistiche.StatisticheRiepilogoCompagnie(ddl_Gruppi.ValoreDB, _
                                                               ddl_Assicurazioni.ValoreDB, _
                                                               txt_DallaData.Text, _
                                                               txt_AllaData.Text)
            With _DS
                .Tables(0).TableName = "Statistiche"
                .Tables(1).TableName = "ResponsabilitàCivile"
                .Tables(2).TableName = "ResponsabilitàConcorsuale"
                .Tables(3).TableName = "ResponsabilitàDaDefinire"
            End With
        Catch ex As Exception

        End Try


        Return _DS
    End Function

End Class
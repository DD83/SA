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

Partial Public Class StatisticheACI
    Inherits PaginaBase
    Public Property Report As String
        Get
            Return ViewState("Report")
        End Get
        Set(ByVal Value As String)
            ViewState("Report") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack AndAlso Not String.IsNullOrEmpty(Request.QueryString("CodStampa")) Then
            Select Case Request.QueryString("CodStampa")
                Case "1"
                    txt_DataSinistroDal.Text = Today
                    txt_DataSinistroAL.Text = Today
                    Report = "PraticheDelGiorno"
                    'Case "2"
                    '    txt_DataSinistroDal.Text = DateAdd(DateInterval.Month, -1, Today)
                    '    txt_DataSinistroAL.Text = Today
                    '    Report = "ResocontoPerOperatore"
                Case "3"
                    txt_DataSinistroDal.Text = DateAdd(DateInterval.Month, -1, Today)
                    txt_DataSinistroAL.Text = Today
                    Report = "ResocontoFotoPratiche"
            End Select
        End If
    End Sub

    Private Sub Cmd_stampa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_stampa.Click


        If Not String.IsNullOrEmpty(Request.QueryString("CodStampa")) Then

            Dim _DS As DataSet = CaricaDS()
            If _DS IsNot Nothing Then

                Dim _Stampa As New Stampa
                _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
                _Stampa.Risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _Stampa.Risorsa.Chiave3 = Report
                _Stampa.Risorsa.Chiave4 = "pdf"
                _Stampa.Risorsa.Versione = 999
                Dim d As New Controller.DocumentoController
                _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

                Dim Script As New StringBuilder
                Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

                ScriptManager.RegisterClientScriptBlock(up_Comandi, Me.GetType(), "SCRIPT", Script.ToString, True)
            End If

        End If
    End Sub

    Private Sub cmd_exportSuExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_exportSuExcel.Click
        If Not String.IsNullOrEmpty(Request.QueryString("CodStampa")) Then
            Dim _MS As New MemoryStream
            Dim _DS As DataSet = CaricaDS()
            If _DS IsNot Nothing Then


                SAApplication.Utility.Excel.EsportaInExcel(_DS.Tables("Titolo").Rows(0)(0), _DS.Tables("Grafico"), _MS)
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
        End If
    End Sub

    Private Function CaricaDS() As DataSet
        Dim _DS As DataSet = Nothing
            Try
            ltr_messaggio.Text = ""
            _DS = Statistiche.StatisticheACI(Report, _
                                                                txt_DataSinistroDal.Text, _
                                                                txt_DataSinistroAL.Text, _
                                                                SicurezzaUtente.IdentitaCorrente.CodRuolo)
            With _DS
                .Tables(0).TableName = "Grafico"
                .Tables(1).TableName = "Dettaglio"
                .Tables(2).TableName = "Titolo"
            End With
            Catch ex As Exception
                ltr_messaggio.Text = "le date indicate non sono valide."
        End Try


            Return _DS
    End Function

End Class
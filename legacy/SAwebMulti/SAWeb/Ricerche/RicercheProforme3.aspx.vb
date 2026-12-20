Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Oggetti
Imports DocGreta = SAApplication.Oggetti.Documenti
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
Partial Public Class RicercheProforme3
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


    End Sub

    Protected Sub RicercaProforme(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Dm As New SAApplication.DataManager()
        gv_Proforme.Visible = True
        tbl_testa.Visible = True
        Dim ht As New Hashtable
        StrumentiControllo.RaccogliParametriWhere(Sez_Ricerca, ht)

        Dim dt As DataTable = ProFormaController.RicercaImpagate(Dm, ht)

        Dim ConteggioPratiche As Integer = dt.Rows.Count

        If ConteggioPratiche = 1 Then
            lbl_msg.Text = "Trovata 1 proforma"
        Else
            lbl_msg.Text = "Trovate <b>" & ConteggioPratiche & "</b> proforme"
            If ConteggioPratiche > dt.Rows.Count Then
                lbl_msg.Text += "<br />Mostrate <b>" & dt.Rows.Count & "</b>"
            End If
        End If

        gv_Proforme.DataSource = dt
        gv_Proforme.DataBind()

        Dm.Dispose()

    End Sub

End Class
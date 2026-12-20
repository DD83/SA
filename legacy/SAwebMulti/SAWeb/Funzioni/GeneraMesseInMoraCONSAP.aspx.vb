Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.DataUtility.Serializzazione
Imports SAControl.Controlli


Partial Public Class GeneraMesseInMoraCONSAP
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try

                Dim ht As New List(Of SqlClient.SqlParameter)
                ht.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))

                Dim dt As DataTable = Dm.GetDataTableByProcedure("up_GetMesseInMoraConsap", ht)
                dt.PrimaryKey = New DataColumn() {dt.Columns("IDMessaInMoraCONSAP")}

                DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

                dg_Pratiche.DataSource = dt
                dg_Pratiche.DataBind()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub

    Private Sub cmd_RilasciaMesseInMora_Click(sender As Object, e As System.EventArgs) Handles cmd_RilasciaMesseInMora.Click
        Dim Dm As New SAApplication.DataManager()
        Try

            Dm.ExScalarSql("delete MesseInMoraConsap where idutenteinserimento=" & IdentitaCorrente.ID & " and DaElaborare =1")

            dg_Pratiche.DataSource = Nothing
            dg_Pratiche.DataBind()
        Catch ex As Exception
        Finally
            Dm.Dispose()
        End Try
    End Sub


End Class
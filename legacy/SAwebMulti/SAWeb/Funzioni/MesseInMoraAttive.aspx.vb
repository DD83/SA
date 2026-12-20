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


Partial Public Class MesseInMoraAttive
    Inherits PaginaBase


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try

                Dim ht As New List(Of SqlClient.SqlParameter)
                Dim Ds As DataSet = Dm.GetDataSetByProcedure("up_GetMesseInMoraAttive", ht)
                Dim dt As DataTable = Ds.Tables(0)
                dt.PrimaryKey = New DataColumn() {dt.Columns("IDMessaInMora")}

                Dim dtC As DataTable = Ds.Tables(1)
                dtC.PrimaryKey = New DataColumn() {dtC.Columns("IDMessaInMoraConsap")}

                DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager).AsyncPostBackTimeout = 300

                dg_Pratiche.DataSource = dt
                dg_Pratiche.DataBind()

                dg_PraticheCONSAP.DataSource = dtC
                dg_PraticheCONSAP.DataBind()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub




End Class
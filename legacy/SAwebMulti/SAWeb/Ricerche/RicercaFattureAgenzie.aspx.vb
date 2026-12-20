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
Imports System.Data.SqlClient

Public Class RicercaFattureAgenzie
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dt As DataTable

            Using dm As New SAApplication.DataManager
                'dt = dm.GetDataTable("SELECT IDUtente,Nominativo from VistaFornitori where IDTipoFornitore=36 order by Nominativo")
                Dim ht As New List(Of SqlClient.SqlParameter)
                ht.Add(New SqlClient.SqlParameter("@IDUtente", SicurezzaUtente.IdentitaCorrente.ID))
                dt = dm.GetDataTableByProcedure("dbo.pGetListAgenzie", ht)
            End Using
            ddl_Agenzia.DataSource = dt
            ddl_Agenzia.DataTextField = "Nominativo"
            ddl_Agenzia.DataValueField = "IDUtente"
            ddl_Agenzia.DataBind()
        End If

        rp_AgCliVeic.Visible = False
        tbl_testa.Visible = False
    End Sub

    Private Sub geabtn_Ricerca_Click(sender As Object, e As EventArgs) Handles geabtn_Ricerca.Click
        Using Dm As New SAApplication.DataManager()

            'ricerca fatturati
            rp_AgCliVeic.Visible = True
            tbl_testa.Visible = True
            Dim ht As New List(Of SqlClient.SqlParameter)

            ht.Add(New SqlClient.SqlParameter("@DataRegistrazioneDal", IIf(String.IsNullOrEmpty(getxt_DataRegistrazioneDal.Text), DBNull.Value, getxt_DataRegistrazioneDal.Text)))
            ht.Add(New SqlClient.SqlParameter("@DataRegistrazioneAl", IIf(String.IsNullOrEmpty(getxt_DataRegistrazioneAL.Text), DBNull.Value, getxt_DataRegistrazioneAL.Text)))
            ht.Add(New SqlClient.SqlParameter("@IdUtenteAgente", IIf(Not ddl_Agenzia.SelectedValue = "-1", ddl_Agenzia.SelectedValue, DBNull.Value)))
            ht.Add(New SqlClient.SqlParameter("@Targa", IIf(Not String.IsNullOrEmpty(getxt_Targa.ValoreDB), getxt_Targa.ValoreDB, DBNull.Value)))
            ht.Add(New SqlClient.SqlParameter("@Cognome", IIf(Not String.IsNullOrEmpty(getxt_Cognome.ValoreDB), getxt_Cognome.ValoreDB, DBNull.Value)))
            ht.Add(New SqlClient.SqlParameter("@IDUtente", SicurezzaUtente.IdentitaCorrente.ID))
            ht.Add(New SqlClient.SqlParameter("@NumeroFattura", IIf(Not String.IsNullOrEmpty(txt_NumeroFattura.ValoreDB), txt_NumeroFattura.ValoreDB, DBNull.Value)))

            Dim DS As DataSet = Dm.GetDataSetByProcedure("pAgRicercaCliVeic", ht)
            Dim Conteggio As Integer = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
            Dim dtCliVeic As DataTable = DS.Tables(1) 'ClientiVeicoli
            Dim DtExport As DataTable = DS.Tables(2) 'Export
            Dim IdViewState As Integer = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(DtExport)

            If Conteggio = 1 Then
                lbl_msg.Text = "Trovato 1 cliente"
            Else
                lbl_msg.Text = "Trovati <b>" & Conteggio & "</b> clienti"
                If Conteggio > dtCliVeic.Rows.Count Then
                    lbl_msg.Text += "<br />Mostrat <b>" & dtCliVeic.Rows.Count & "</b>"
                End If
            End If

            link_export.NavigateUrl = "~/Handler/ExportExcel.ashx?Id=" & IdViewState


            rp_AgCliVeic.DataSource = dtCliVeic
            rp_AgCliVeic.DataBind()

        End Using

       

    End Sub
End Class
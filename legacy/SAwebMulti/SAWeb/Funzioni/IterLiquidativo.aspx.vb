Imports SAApplication.Utility
Imports SAControl.Componenti
Imports System.Drawing
Imports SAControl.Controlli
Imports SAApplication
Imports AjaxControlToolkit
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Documenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Documenti.Componenti

Public Class IterLiquidativo
    Inherits PaginaBase

#Region "Proprietà"

    Private Property DtListe As DataTable
        Get
            Return ViewState("IDLista")
        End Get
        Set(value As DataTable)
            ViewState("IDLista") = value
        End Set
    End Property

    Private Property DtIterAperti As DataTable
        Get
            Return ViewState("DtIterAperti")
        End Get
        Set(value As DataTable)
            ViewState("DtIterAperti") = value
        End Set
    End Property

    Private Property Chiave As String
        Get
            Return ViewState("Chiave")
        End Get
        Set(value As String)
            ViewState("Chiave") = value
        End Set
    End Property

#End Region

    Private Sub IterLiquidativo_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            Dim s As ScriptManager = DirectCast(Me.Master.FindControl("ScriptManager1"), ScriptManager)
            s.AsyncPostBackTimeout = 300
            s.EnablePartialRendering = True
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(DDL_Assicurazione.Items, AssicurazioneController.GetAssicurazioni("Ass").ToArray, "ID", "Persona.Denominazione", True, True)
            StrumentiControllo.RiempiListe(rbl_TipoIncidente.Items, TariffarioController.GetTariffari(Tariffario.Tipologie.TipoIncidente).ToArray, "IDTipoTariffario", "TipoTariffario.Nome", False, True)
            binda()
        End If
    End Sub
    Private Sub cmd_Ricerca_Click(sender As Object, e As System.EventArgs) Handles cmd_Ricerca.Click
        binda()
    End Sub
    Private Sub binda()
        Dim dm As New DataManager
        Try

            Dim _par As New List(Of SqlClient.SqlParameter)


            If String.IsNullOrEmpty(txt_NumeroPratica.Text) Then
                _par.Add(New SqlClient.SqlParameter("@NumeroPratica", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@NumeroPratica", txt_NumeroPratica.Text))
            End If
            If String.IsNullOrEmpty(txt_NumeroProforma.Text) Then
                _par.Add(New SqlClient.SqlParameter("@NumeroProforma", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@NumeroProforma", txt_NumeroProforma.Text))
            End If

            If String.IsNullOrEmpty(DDL_Assicurazione.SelectedValue) Then
                _par.Add(New SqlClient.SqlParameter("@IDAssicurazione", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDAssicurazione", DDL_Assicurazione.SelectedValue))
            End If

            If String.IsNullOrEmpty(rbl_TipoIncidente.SelectedValue) Then
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffarioTipoIncidente", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDTipoTariffarioTipoIncidente", rbl_TipoIncidente.SelectedValue))
            End If

            If String.IsNullOrEmpty(txt_DataProformaDal.Text) Then
                _par.Add(New SqlClient.SqlParameter("@DataProformaDal", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@DataProformaDal", txt_DataProformaDal.Text))
            End If
            If String.IsNullOrEmpty(txt_DataProformaAl.Text) Then
                _par.Add(New SqlClient.SqlParameter("@DataProformaAl", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@DataProformaAl", txt_DataProformaAl.Text))
            End If
            If String.IsNullOrEmpty(txt_targa.Text) Then
                _par.Add(New SqlClient.SqlParameter("@Targa", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@Targa", txt_targa.Text))
            End If

            If String.IsNullOrEmpty(chk_Consap.ValoreDB) Then
                _par.Add(New SqlClient.SqlParameter("@Consap", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@Consap", chk_Consap.ValoreDB))
            End If

            If String.IsNullOrEmpty(txt_IDIterLiquidativo.Text) Then
                _par.Add(New SqlClient.SqlParameter("@IDIterLiquidativo", DBNull.Value))
            Else
                _par.Add(New SqlClient.SqlParameter("@IDIterLiquidativo", txt_IDIterLiquidativo.Text))
            End If

            _par.Add(New SqlClient.SqlParameter("@Chiave", If(Me.Chiave, "")))


            Dim ds As DataSet = dm.GetDataSetByProcedure("up_GetListeIterLiquidativo", _par, 300)
            DtListe = ds.Tables(0)
            DtIterAperti = ds.Tables(1)

            BindaAccordion()

        Catch ex As Exception
            Throw ex
        Finally
            dm.Dispose()
        End Try
    End Sub

    Private Sub BindaAccordion()
        Accordion_Liste.DataSource = DtListe.DefaultView
        Accordion_Liste.DataBind()
    End Sub

    Private Sub Accordion_Liste_ItemCommand(sender As Object, e As System.Web.UI.WebControls.CommandEventArgs) Handles Accordion_Liste.ItemCommand

        Dim Gv_Iter As GeGridView = DirectCast(sender, Accordion).FindControl("Gv_Iter")
        Dim Gv_MesseInMora As GeGridView = DirectCast(sender, Accordion).FindControl("Gv_MesseInMora")
        Gv_Iter.Visible = False
        Gv_MesseInMora.Visible = False

        Me.Chiave = e.CommandArgument

        binda()



    End Sub

    Protected Sub Gv_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Select Case Me.Chiave
            Case "CONSAP"
                Dim IDMessaInMora As Integer
                Dim dm As New DataManager
                Try
                    dm.BeginTrans()
                    Dim id As String = e.CommandArgument
                    Dim ht As New List(Of SqlClient.SqlParameter)
                    ht.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))
                    ht.Add(New SqlClient.SqlParameter("@IDDatiDocPratica", id))
                    'ht.Add(New SqlClient.SqlParameter("@IDAzioneIterLiquidativo", DBNull.Value))
                    IDMessaInMora = dm.ExScalarByProcedure("up_GeneraMessaInMoraCONSAP", ht)
                    dm.CommitTrans()

                Catch ex As Exception
                    dm.RollbackTrans()
                    Throw ex
                Finally
                    dm.Dispose()
                End Try
                Response.Redirect("~/Funzioni/MessaInMoraConsap.aspx?CodFun=MoraCONSAP&ID=" & IDMessaInMora.ToString)

            Case "Ril", "Infr"
                Dim IDMessaInMora As Integer
                Dim dm As New DataManager
                Try
                    dm.BeginTrans()
                    Dim id As String = e.CommandArgument
                    Dim ht As New List(Of SqlClient.SqlParameter)
                    ht.Add(New SqlClient.SqlParameter("@IDUtente", IdentitaCorrente.ID))
                    ht.Add(New SqlClient.SqlParameter("@IDDatiDocPratica", id))
                    ht.Add(New SqlClient.SqlParameter("@IDAzioneIterLiquidativo", DBNull.Value))
                    IDMessaInMora = dm.ExScalarByProcedure("up_GeneraMessaInMora", ht)
                    dm.CommitTrans()

                Catch ex As Exception
                    dm.RollbackTrans()
                    Throw ex
                Finally
                    dm.Dispose()
                End Try
                Response.Redirect("~/Funzioni/MessaInMora.aspx?CodFun=MessaInMora&ID=" & IDMessaInMora.ToString)
        End Select


    End Sub

    Private Sub Accordion_Liste_ItemDataBound(sender As Object, e As AjaxControlToolkit.AccordionItemEventArgs) Handles Accordion_Liste.ItemDataBound
        Select Case e.ItemType
            Case AjaxControlToolkit.AccordionItemType.Content
                Dim HF As HiddenField = DirectCast(e.AccordionItem.FindControl("HF_Codice"), HiddenField)
                If HF.Value = Me.Chiave Then
                    Dim Gv As GeGridView = Nothing
                    Dim Gv_Iter As GeGridView = e.AccordionItem.FindControl("Gv_Iter")
                    Dim Gv_MesseInMora As GeGridView = e.AccordionItem.FindControl("Gv_MesseInMora")

                    Select Case HF.Value
                        Case "IterAtt", "Scad", "S001", "S002", "S003", "S004", "S005", "E002", "notifica", "E003", "MOD7"
                            Gv = Gv_Iter
                        Case "Ril", "Infr", "CONSAP"
                            Gv = Gv_MesseInMora
                    End Select


                    Gv.DataSource = DtIterAperti
                    Gv.DataBind()
                    Gv.Visible = True
                End If
        End Select
    End Sub

    Protected Sub GV_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)

        Dim gv As GridView = DirectCast(sender, GridView)
        sender.PageIndex = e.NewPageIndex
        gv.DataSource = DtIterAperti
        gv.DataBind()
    End Sub

    Protected Sub GV_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Select Case sender.id
            Case "Gv_Iter"
                Select Case e.Row.RowType
                    Case DataControlRowType.DataRow
                        Dim lbl_DataScadenza As GeLabel = DirectCast(e.Row.FindControl("lbl_DataScadenza"), GeLabel)
                        If IsDate(lbl_DataScadenza.Text) AndAlso CDate(lbl_DataScadenza.Text) < Today Then
                            e.Row.Font.Bold = True
                            e.Row.ForeColor = Color.Red
                        End If

                End Select
        End Select
    End Sub

    Private Sub Accordion_Liste_Load(sender As Object, e As EventArgs) Handles Accordion_Liste.Load
        If Not IsPostBack Then Accordion_Liste.SelectedIndex = -1
    End Sub

End Class
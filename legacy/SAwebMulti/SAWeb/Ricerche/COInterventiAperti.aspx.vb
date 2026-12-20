Imports System.Data.SqlClient
Imports SAApplication.Oggetti.Supporto

'Imports SAControl.Controlli
'Imports SAControl
'Imports SAControl.Componenti
'Imports SAApplication.Oggetti
'Imports DocGreta = SAApplication.Oggetti.Documenti
'Imports SAApplication.Oggetti.Documenti.Componenti
'Imports SAApplication.Controller
'Imports SAApplication.Controller.Documenti
'Imports SAApplication.Controller.Documenti.Componenti
'Imports SAApplication.Controller.Supporto.Anagrafica
'Imports SAApplication.Oggetti.Supporto.Anagrafica
'Imports SAApplication.Utility
'Imports SAApplication.Eccezioni
'Imports SAApplication.Oggetti.Supporto
'Imports System.Text

Public Class COInteventiAperti
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            RicercaInterventi(sender, e)
        End If
    End Sub

    Protected Sub RicercaInterventi(ByVal sender As Object, ByVal e As System.EventArgs)
        Using Dm As New SAApplication.DataManager()


            Dim ht As New List(Of SqlClient.SqlParameter)
            Dim DS As DataSet = Dm.GetDataSetByProcedure("pRicercaCOAperti", ht)
            'Dim Conteggio As Integer = 0
            'Try
            '    Conteggio = Integer.Parse(DS.Tables(0).Rows(0)(0)) 'Conteggio
            'Catch ex As Exception

            'End Try


            Dim dtTRA As DataTable = DS.Tables(0)
            Dim dtSVE As DataTable = DS.Tables(1)

            ltr_msgSversamenti.Text = If(dtSVE.Rows.Count = 1, Resources.Common.ltl_Trovata & " <b>1</b> " & Resources.Common.ltl_InterventoAperto, Resources.Common.ltl_Trovate & " <b>" & dtSVE.Rows.Count & "</b> " & Resources.Common.ltl_InterventiAperti)
            ltr_msgTrasparenze.Text = If(dtTRA.Rows.Count = 1, "Trovata <b>1</b> pratica TRASPARENZA", "Trovate <b>" & dtTRA.Rows.Count & "</b> pratiche TRASPARENZA")
            ltr_msgTrasparenze.Visible = False

            rp_Sversamenti.DataSource = dtSVE
            rp_Sversamenti.DataBind()

            rp_Trasparenze.DataSource = dtTRA
            rp_Trasparenze.DataBind()
            rp_Trasparenze.Visible = False

        End Using
        'BindaCAI()
    End Sub

    Private Sub rp_Sversamenti_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Sversamenti.ItemDataBound

        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim rp As Repeater = e.Item.FindControl("rp_CLO")
                Dim lbID As Label = e.Item.FindControl("lbidDatiDoc")

                'STO qui
                Using Dm As New SAApplication.DataManager()
                    Dim ht As New List(Of SqlClient.SqlParameter)
                    ht.Add(New SqlClient.SqlParameter("@idDatiDoc", lbID.Text))
                    Dim DS As DataSet = Dm.GetDataSetByProcedure("pGetCLO_x_Pratica", ht)
                    Dim dtCLO As DataTable = DS.Tables(0)
                    rp.DataSource = dtCLO
                    rp.DataBind()
                End Using

        End Select
    End Sub
    Protected Sub rp_CLO_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs)
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item

                Dim dr As DataRowView = DirectCast(e.Item.DataItem, DataRowView)
                If Not IsDBNull(dr("DataChiamata")) AndAlso IsDBNull(dr("DataArrivo")) Then
                    If DateDiff(DateInterval.Minute, dr("DataChiamata"), Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) >= 30 Then
                        DirectCast(e.Item.FindControl("lbl_CLO2"), System.Web.UI.WebControls.Label).ForeColor = Drawing.Color.Red
                        DirectCast(e.Item.FindControl("lbl_DataChiamata2"), System.Web.UI.WebControls.Label).ForeColor = Drawing.Color.Red
                    End If
                End If

        End Select

    End Sub


    Private Sub timer_Autoricerca_Tick(sender As Object, e As EventArgs) Handles timer_Autoricerca.Tick
        If chk_AutoRicerca.Checked Then
            RicercaInterventi(sender, e)
        End If
    End Sub

    Private Sub BindaCAI()
        Dim dtCAI As DataTable
        'Using dm As New SAApplication.DataManager(ConfigurationManager.ConnectionStrings("SaServiceBox").ConnectionString)
        'dtCAI = dm.GetDataTable("SELECT" & _
        '                        " IdCAI,Nominativo,Cellulare,DataInserimento,p1,NoteCentrale" & _
        '                        ",ConteggioCai=COUNT(Cellulare) OVER (PARTITION BY Cellulare)" & _
        '                        " FROM CAI" & _
        '                        " WHERE DataInserimento >= DateAdd(hh, -24, dbo.PT_getdate()) ORDER BY DataInserimento DESC")
        'ae
        Try
            Dim codnazione As String = ConfigurationManager.AppSettings("idCodNazione")
            Using Dm As New SAApplication.DataManager(ConfigurationManager.ConnectionStrings("SaServiceBox").ConnectionString)
                dtCAI = Dm.GetDataTable("SELECT * from vAlertCAI where idcodicenazione=" & codnazione & " ORDER BY DataInserimento DESC")
            End Using

            rp_CAI.DataSource = dtCAI
            rp_CAI.DataBind()
        Catch ex As Exception

        End Try


    End Sub


    Private Sub rp_CAI_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rp_CAI.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim dr As DataRowView = e.Item.DataItem
                If String.IsNullOrWhiteSpace(dr("NoteCentrale")) Then
                    Dim tr As HtmlTableRow = e.Item.FindControl("tr_CAI")
                    tr.Attributes.Add("class", "Evidente")
                End If

        End Select
    End Sub

    Private Sub rp_CAI_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rp_CAI.ItemCommand
        Select Case e.CommandName
            Case "Salva"
                Dim idCai As Long = Convert.ToInt64(e.CommandArgument)
                Dim txt_NoteSalaOperativa As TextBox = e.Item.FindControl("txt_NoteSalaOperativa")
                Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("SaServiceBox").ConnectionString)
                    conn.Open()
                    Using cmd As New SqlCommand With {.Connection = conn}
                        cmd.CommandText = "UPDATE CAI" &
                            " SET NoteCentrale=@NoteCentrale" &
                            " ,IdUtenteNoteCentrale=@IdUtenteNoteCentrale" &
                            " ,DataNoteCentrale=dbo.PT_getdate()" &
                            " WHERE IdCai=@Idcai"
                        cmd.Parameters.AddWithValue("@NoteCentrale", txt_NoteSalaOperativa.Text)
                        cmd.Parameters.AddWithValue("@IdUtenteNoteCentrale", SicurezzaUtente.IdentitaCorrente.ID)
                        cmd.Parameters.AddWithValue("@IdCai", idCai)
                        Try
                            cmd.ExecuteNonQuery()
                        Catch ex As Exception
                            Throw
                        End Try
                    End Using

                End Using
                'BindaCAI()
        End Select
    End Sub
End Class
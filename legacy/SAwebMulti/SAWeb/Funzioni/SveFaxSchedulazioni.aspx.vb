Imports SAApplication
Imports SAApplication.Eccezioni
Imports System.Text



Partial Class SveFaxSchedulazioni
    Inherits PaginaBase

    Dim _ManagerErrori As New ManagerErrori
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not IsPostBack Then
            'FillcmbAnagraficaxFax("ConPR")
            FillcmbAnagraficaxFax("")
            'Aprire per gestire il reload da ok confirm
            'If Request.QueryString("IdAnag") <> "" Then
            '    cmbAnagraficaxFax.SelectedValue = Request.QueryString("IdAnag")
            '    caricaSchedulazioni()
            'End If
        End If

    End Sub


    Protected Sub SalvaSchedulazione(ByVal sender As Object, ByVal e As EventArgs)
        If cmbAnagraficaxFax.SelectedValue = "" Then
            Me.ManagerErrori.Errori.Push(New Errore("Errore", "Nessun dato selezionato!", Nothing, Me.IdentitaCorrente, Errore.Severity.Info))
               MostraErrore(Nothing, Nothing)
            Exit Sub
        End If

        Dim str_SveWeekSched As String
        Dim str_SveMonthSched As String

        Try
            str_SveWeekSched = CheckListValuetoBitString(SveFaxWeekSchedule)
        Catch
            str_SveWeekSched = "0000000"
        End Try

        Try
            str_SveMonthSched = CheckListValuetoBitString(SveFaxMonthSchedule)
        Catch
            str_SveMonthSched = "0000000000000000000000000000000"
        End Try


        Dim param As New List(Of SqlClient.SqlParameter)
        param.Add(New SqlClient.SqlParameter("@idanag", cmbAnagraficaxFax.SelectedValue))
        param.Add(New SqlClient.SqlParameter("@disabilitato", SveFaxAbilitaSchedulazione.Checked.ToBit))
        param.Add(New SqlClient.SqlParameter("@schedule_week", str_SveWeekSched))
        param.Add(New SqlClient.SqlParameter("@schedule_month", str_SveMonthSched))
        Dim dm As New SAApplication.DataManager

        Try
            dm.ExNonQueryByProcedure("SveSalvaSchedulazionexAnag", param)
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "Schedulazione Fax per"
            Me.PopUp.Messaggio += "<br /><b>" + cmbAnagraficaxFax.SelectedItem.Text + "</b>"
            Me.PopUp.Messaggio += "<br />salvata correttamente."
            Me.PopUp.Mostra()
        Catch ex As Exception
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", cmbAnagraficaxFax.SelectedValue, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.Mostra()
        Finally
            dm.Dispose()
        End Try



    End Sub
    'Protected Sub Ok_Click(ByVal sender As Object, ByVal e As EventArgs)
    '    OKConfirmWindow.Visible = False
    '    'Response.Redirect("~/Funzioni/SveFaxSchedulazioni.aspx?IdAnag=" & cmbAnagraficaxFax.SelectedValue)
    'End Sub

    Private Sub SvuotaSchedulazioni()
        For Each li As ListItem In SveFaxWeekSchedule.Items
            li.Selected = False
        Next

        For Each li As ListItem In SveFaxMonthSchedule.Items
            li.Selected = False
        Next

        SveFaxAbilitaSchedulazione.Checked = False
    End Sub
    Private Sub caricaSchedulazioni()
        SvuotaSchedulazioni()

        Dim IdAnag As Integer = -1
        If cmbAnagraficaxFax.Items.Count = 0 OrElse cmbAnagraficaxFax.SelectedValue = "" Then Exit Sub

        IdAnag = Convert.ToInt32(cmbAnagraficaxFax.SelectedItem.Value)

        Dim tWeekSched As String = ""
        Dim tMonthSched As String = ""

        Dim dm As New DataManager
        Dim sqlstr As String = "select * from SveFaxSchedulazioni where idanag=" & IdAnag
        Dim dt As DataTable = dm.GetDataTable(sqlstr)
        If dt.Rows.Count > 0 Then
            SveFaxAbilitaSchedulazione.Checked = Convert.ToBoolean(dt.Rows(0)(("disabilitato")))
            tWeekSched = dt.Rows(0)(("schedule_week")).ToString
            tMonthSched = dt.Rows(0)(("schedule_month")).ToString
        End If
        dm.Dispose()

        If tWeekSched = "" Then tWeekSched = "0000000"
        If tMonthSched = "" Then tMonthSched = "0000000000000000000000000000000"

        If tWeekSched.Contains("1") Then
            For i As Integer = 0 To SveFaxWeekSchedule.Items.Count - 1
                SveFaxWeekSchedule.Items(i).Selected() = (tWeekSched.Substring(i, 1) = 1)
            Next
        End If

        If tMonthSched.Contains("1") Then
            For i As Integer = 0 To SveFaxMonthSchedule.Items.Count - 1
                SveFaxMonthSchedule.Items(i).Selected = (tMonthSched.Substring(i, 1) = 1)
            Next
        End If


    End Sub

    Protected Sub CaricaAnagrafica(ByVal sender As Object, ByVal e As System.EventArgs)
        caricaSchedulazioni()
    End Sub

    Protected Sub chkGestoriSenzaFax_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkGestoriSenzaFax.CheckedChanged
        FillcmbAnagraficaxFax(IIf(chkGestoriSenzaFax.Checked, "NOFAX", ""))
        caricaSchedulazioni()
    End Sub



    Public Sub FillcmbAnagraficaxFax(ByVal tParam As String)
        Dim dm As New SAApplication.DataManager
        Dim sqlstr As New StringBuilder
        sqlstr.Append("select IdAnag,denominazione from SveAnagxFax")

        Select Case tParam
            Case "NOFAX"
                sqlstr.Append(" where")
                sqlstr.Append(" idanag not in (")
                sqlstr.Append("     select idanag")
                sqlstr.Append("     from SveFaxSchedulazioni")
                sqlstr.Append("     where (schedule_week like '%1%' or schedule_month like '%1%'))")
            Case "ConPR"
                'sqlstr = "select IdAnag,denominazione+' ('+sigla+')' from SveAnagxFax where denominazione like'%" & Mid(tParam, 14) & "%' order by denominazione"
                'sqlstr.Append("select *,den=denominazione from SveAnagxFax order by denominazione")
            Case Else
                'sqlstr.Append("select *,den=denominazione from SveAnagxFax order by denominazione")
                'case "InizialeNome:"
                'sqlstr = "select IdAnag,denominazione from vAnagrafichexFax where denominazione like'%" & Mid(tParam, 14) & "%' order by denominazione"
        End Select
        sqlstr.Append(" order by denominazione")

        Try
            StrumentiControllo.RiempiListe(cmbAnagraficaxFax.Items, dm.GetDataTable(sqlstr.ToString), True, True)
        Catch ex As Exception
        Finally
            dm.Dispose()
        End Try



    End Sub

    Public Function CheckListValuetoBitString(ByVal tchklist As CheckBoxList) As String
        Dim tmpStr As New System.Text.StringBuilder

        For Each li As ListItem In tchklist.Items
            tmpStr.Append(IIf(li.Selected, "1", "0"))
        Next

        Return tmpStr.ToString

    End Function


    Private Sub MostraErrore(ByVal sender As Object, ByVal e As EventArgs)
        Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
        Me.PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
        Me.PopUp.Mostra()
    End Sub


End Class

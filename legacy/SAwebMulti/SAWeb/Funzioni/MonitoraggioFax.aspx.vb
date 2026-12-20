Imports SAApplication
Imports System.Data.SqlClient

Public Class MonitoraggioFax
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim oggi As Date = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            Dim _7ggPrev As Date = DateAdd(DateInterval.Day, -7, oggi)
            txtDataAl.ValoreDB = oggi
            txtDataDal.ValoreDB = _7ggPrev
        End If
    End Sub

    Private Sub btn_Ricerca_Click(sender As Object, e As EventArgs) Handles btn_Ricerca.Click
        Dim _StrSql As New StringBuilder("")

        _StrSql.Append(" SELECT *")
        _StrSql.Append(" ")
        _StrSql.Append(" FROM FaxOutLog where 0=0 ")

        Dim _Hash As New Hashtable
        If Not String.IsNullOrEmpty(txtDataAl.ValoreDB) Then
            _StrSql.Append(" and DataInvio <= @DataAl")
            Dim _Param As New SqlParameter
            _Param.DbType = DbType.DateTime
            _Param.ParameterName = "DataAl"
            _Param.Value = CDate(txtDataAl.ValoreDB)
            _Hash.Add("DataAl", _Param)
        End If

        If Not String.IsNullOrEmpty(txtDataDal.ValoreDB) Then
            _StrSql.Append(" and DataInvio >= @DataDal")
            Dim _Param2 As New SqlParameter
            _Param2.DbType = DbType.DateTime
            _Param2.ParameterName = "DataDal"
            _Param2.Value = CDate(txtDataDal.ValoreDB)
            _Hash.Add("DataDal", _Param2)
        End If


        Dim DM As New DataManager
        Try
            Dim DT As DataTable = DM.GetDataTableByPreparedStatement(_StrSql.ToString, _Hash)
            dg_Moni.DataSource = DT
            dg_Moni.DataBind()
        Catch ex As Exception
            Throw ex
        Finally
            DM.Dispose()
            DM = Nothing
        End Try


    End Sub
End Class
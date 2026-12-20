Imports SAApplication
Public Class EsportaExcel
    Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If String.IsNullOrEmpty(context.Request.QueryString("Id")) Then Return
        If Not IsNumeric(context.Request.QueryString("Id")) Then Return
        Dim Dt As DataTable = Nothing
        Dim DM As New DataManager
        Try
            Dim _Str As String = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(context.Request.QueryString("Id"))
            Dt = DM.GetDataTable(_Str, 600)
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try

        context.Response.Clear()
        For Each colonna As DataColumn In Dt.Columns
            context.Response.Write(colonna.ColumnName & ";")
        Next

        context.Response.Write(Environment.NewLine)
        context.Response.ContentEncoding = Encoding.Unicode

        For Each riga As DataRow In Dt.Rows
            For i As Integer = 0 To Dt.Columns.Count - 1
                context.Response.Write(riga(i).ToString.Replace(";", String.Empty) & ";")
            Next
            context.Response.Write(Environment.NewLine)
        Next

        context.Response.ContentType = "text/csv"
        context.Response.AppendHeader("Content-Disposition", "attachment; filename=Export.csv")
        context.Response.End()

    End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class
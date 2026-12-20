<%@ WebHandler Language="VB" Class="RiceviSMS" %>
Imports System.Web
Imports System.Web.Services
Imports System.Globalization

Public Class RiceviSMS
    Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        Dim dm As New SAApplication.DataManager
        'sms_num As String 'numero di telefono del mittente dell'SMS
        'sms_date As String 'data di trasmissione dell'SMS nel formato AAAA-MM-GG HH:MM:SS +GMT:00
        'sms_text As String 'testo del messaggio
        'sms_code As String 'password di accesso allo script Web (se specificata nella configurazione)
        Try
            Dim dt As System.Data.DataTable = dm.GetDataTable("SELECT * FROM SMSRicezioni WHERE 1=2")
            Dim dr As System.Data.DataRow = dt.NewRow
            
           
            dr("SMSNumTelDest") = context.Request.Form("sms_num").ToString
            dr("SMSTesto160") = context.Request.Form("sms_text").ToString
            dr("SMSDate") = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))() ' Data 'Date.ParseExact("2012-10-31 13:45:15", Format, provider)
            dr("SMSCode") = String.Empty
            dt.Rows.Add(dr)
            dm.UpdateDataTable(dt, "SELECT * FROM SMSRicezioni WHERE 1=2")
            
        Catch ex As Exception
            My.Computer.FileSystem.WriteAllText("c:\temp\ErroreRicezioneSMS.txt", _
                                                "******************" & vbCrLf & _
                                                ex.Message & _
                                                "******************" & vbCrLf, _
                                                True)
        Finally
            dm.Dispose()
        End Try
        
    End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class
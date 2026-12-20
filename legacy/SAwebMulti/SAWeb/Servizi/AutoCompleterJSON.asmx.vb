Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel


' Per consentire la chiamata di questo servizio Web dallo script utilizzando ASP.NET AJAX, rimuovere il commento dalla riga seguente.
<System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")> _
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class AutoCompleterJSON
    Inherits System.Web.Services.WebService

    Private StringaDiConnessione As String = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString

    <WebMethod()> _
    <Script.Services.ScriptMethod(ResponseFormat:=Script.Services.ResponseFormat.Json)> _
    Public Function GetComuni(ByVal prefix As String) As String()
        Dim Comuni As New List(Of String)()
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "Select IdComune,Comune from Comuni WHERE Comune like @Prefisso +'%'"
                cmd.Parameters.AddWithValue("@Prefisso", prefix)
                Using sdr As SqlClient.SqlDataReader = cmd.ExecuteReader()
                    While sdr.Read()
                        Comuni.Add(String.Format("{0};{1}", sdr("Comune"), sdr("IdComune")))
                    End While
                End Using
            End Using
        End Using
        Return Comuni.ToArray
    End Function

End Class


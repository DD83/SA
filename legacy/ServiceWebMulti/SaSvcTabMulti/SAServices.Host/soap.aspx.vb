Public Class soap
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        TestMethod1()
    End Sub



    Public Sub TestMethod1()
        'Dim url As String = "http://2.228.12.74:82/svc/Pratica.svc"
        Dim url As String = "http://localhost/SAServices/svc/Pratica.svc"
        'If Me.Credenziali IsNot Nothing Then HTTPReq.Credentials = Me.Credenziali

        Dim StreamInvio As System.IO.StreamWriter = Nothing
        Dim Messaggio As New StringBuilder

        Messaggio.AppendLine("<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" " & _
                                                "xmlns:tem=""http://tempuri.org/"" " & _
                                                "xmlns:sas=""http://schemas.datacontract.org/2004/07/SAServices.ServiceEntity.Base"" " & _
                                                "xmlns:sas1=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Base"" " & _
                                                "xmlns:sas2=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Security"" " & _
                                                "xmlns:sas3=""http://schemas.datacontract.org/2004/07/SAServices.ServiceEntity.Request.Documenti.Pratica"" " & _
                                                "xmlns:sas4=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Documenti"" " & _
                                                "xmlns:sas5=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Anagrafica"">")
        Messaggio.AppendLine("   <soapenv:Header/>")
        Messaggio.AppendLine("   <soapenv:Body>")
        Messaggio.AppendLine("      <tem:PraticaInsert>")
        Messaggio.AppendLine("         <tem:_praticaInsertRequest>")
        Messaggio.AppendLine("            <sas3:Pratica>")
        Messaggio.AppendLine("               <sas4:IdComune>1</sas4:IdComune>")
        Messaggio.AppendLine("               <sas4:IdCorpoChiamante>1</sas4:IdCorpoChiamante>")
        Messaggio.AppendLine("               <sas4:IdTipoStrada>1</sas4:IdTipoStrada>")
        Messaggio.AppendLine("               <sas4:Indirizzo>Via di Prova</sas4:Indirizzo>")
        Messaggio.AppendLine("               <sas4:ListaCLO>")
        Messaggio.AppendLine("                  <sas5:CentroLogisticoOperativo>")
        Messaggio.AppendLine("                     <sas5:DataChiamata>2011-11-09</sas5:DataChiamata>")
        Messaggio.AppendLine("                     <sas5:IdClo>1</sas5:IdClo>")
        Messaggio.AppendLine("                     <sas5:Principale>1</sas5:Principale>")
        Messaggio.AppendLine("                  </sas5:CentroLogisticoOperativo>")
        Messaggio.AppendLine("               </sas4:ListaCLO>")
        Messaggio.AppendLine("               <sas4:ListaVeicoli>")
        Messaggio.AppendLine("                  <sas5:Veicolo>")
        Messaggio.AppendLine("                     <sas5:IdAssicurazione>2</sas5:IdAssicurazione>")
        Messaggio.AppendLine("                     <sas5:IdModello>1</sas5:IdModello>")
        Messaggio.AppendLine("                     <sas5:Targa>AB123CD</sas5:Targa>")
        Messaggio.AppendLine("                  </sas5:Veicolo>")
        Messaggio.AppendLine("               </sas4:ListaVeicoli>")
        Messaggio.AppendLine("            </sas3:Pratica>")
        Messaggio.AppendLine("         </tem:_praticaInsertRequest>")
        Messaggio.AppendLine("      </tem:PraticaInsert>")
        Messaggio.AppendLine("   </soapenv:Body>")
        Messaggio.AppendLine("</soapenv:Envelope>")

        Try
            Dim HTTPReq As System.Net.HttpWebRequest
            HTTPReq = CType(System.Net.WebRequest.CreateDefault(New System.Uri(url)), Net.HttpWebRequest)
            HTTPReq.ContentType = "text/xml; charset=""utf-8"""
            HTTPReq.Method = "POST"
            StreamInvio = New System.IO.StreamWriter(HTTPReq.GetRequestStream(), Encoding.UTF8)
            StreamInvio.Write(Messaggio.ToString)

            Dim Risultato As String = GetResponseString(HTTPReq)


        Catch ex As Exception
        Finally
            StreamInvio.Close()
            StreamInvio = Nothing
        End Try

    End Sub


    Public Shared Function GetResponseXML(HTTPReq As Net.HttpWebRequest) As System.Xml.XmlDocument

        Dim RispostaXML As New System.Xml.XmlDocument()

        Try
            Dim HTTPRes As Net.HttpWebResponse = HTTPReq.GetResponse()
            RispostaXML.Load(HTTPRes.GetResponseStream())
        Catch e As Net.WebException
            'HTTPRes = e.Response
            'objXML.Load(HTTPRes.GetResponseStream())
            'GetResponse = objXML.OuterXml.ToString
        Catch ex As Exception
        End Try

        Return RispostaXML

    End Function

    Public Shared Function GetResponseString(HTTPReq As Net.HttpWebRequest) As String
        Return GetResponseXML(HTTPReq).DocumentElement.FirstChild.InnerXml.ToString
    End Function
End Class
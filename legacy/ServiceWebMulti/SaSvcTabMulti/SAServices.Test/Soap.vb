Imports System.Text

<TestClass()>
Public Class Soap

    <TestMethod()>
    Public Sub TestMethod1()
        'Dim url As String = "http://2.228.12.74:82/svc/Pratica.svc"
        Dim url As String = "http://localhost/SAServices/svc/Pratica.svc"
        'If Me.Credenziali IsNot Nothing Then HTTPReq.Credentials = Me.Credenziali

        Dim StreamInvio As System.IO.StreamWriter = Nothing
        Dim Messaggio As New StringBuilder

        Messaggio.AppendLine("<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:tem='http://tempuri.org/' xmlns:sas='http://schemas.datacontract.org/2004/07/SAServices.ServiceEntity.Base' xmlns:sas1='http://schemas.datacontract.org/2004/07/SAServices.Entity.Base' xmlns:sas2='http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Security' xmlns:sas3='http://schemas.datacontract.org/2004/07/SAServices.ServiceEntity.Request.Documenti.Pratica' xmlns:sas4='http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Documenti' xmlns:sas5='http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Anagrafica'> ")
        Messaggio.AppendLine("<soapenv:Header/>")
        Messaggio.AppendLine("<soapenv:Body> ")
        Messaggio.AppendLine("<tem:PraticaInsert> ")
        Messaggio.AppendLine("<!--Optional:--> ")
        Messaggio.AppendLine("<tem:_praticaInsertRequest> ")
        Messaggio.AppendLine("<!--Optional:--> ")
        Messaggio.AppendLine("<sas:AuthorizationToken> ")
        Messaggio.AppendLine("<sas2:SecurityToken>q7A+37pzKew1SC9HGZPSLX88MR2uVV8Xz4xa4LjSIwyGykECzK+BF6h5M5FVHlv4</sas2:SecurityToken> ")
        Messaggio.AppendLine("</sas:AuthorizationToken> ")
        Messaggio.AppendLine("<!--Optional:--> ")
        Messaggio.AppendLine("<sas3:Pratica> ")
        Messaggio.AppendLine("<sas1:DataInserimento>2012-03-19T15:57:40</sas1:DataInserimento> ")
        Messaggio.AppendLine("<sas1:DataOperazione>2012-03-19T15:57:40</sas1:DataOperazione> ")
        Messaggio.AppendLine("<sas4:DenominazioneChiamante></sas4:DenominazioneChiamante> ")
        Messaggio.AppendLine("<sas4:DescrizioneIncidente></sas4:DescrizioneIncidente> ")
        Messaggio.AppendLine("<sas4:Dm460>3.2</sas4:Dm460> ")
        Messaggio.AppendLine("<sas4:IDTipoChiamante>3</sas4:IDTipoChiamante> ")
        Messaggio.AppendLine("<sas4:IdCircoscrizione>0</sas4:IdCircoscrizione> ")
        Messaggio.AppendLine("<sas4:IdComune>5924</sas4:IdComune> ")
        Messaggio.AppendLine("<sas4:IdCorpoChiamante>0</sas4:IdCorpoChiamante> ")
        Messaggio.AppendLine("<sas4:IdTipoStrada>3</sas4:IdTipoStrada> ")
        Messaggio.AppendLine("<sas4:IncidenteConFeriti>false</sas4:IncidenteConFeriti> ")
        Messaggio.AppendLine("<sas4:IncidenteMortale>false</sas4:IncidenteMortale> ")
        Messaggio.AppendLine("<sas4:Indirizzo>VIA CASILINA</sas4:Indirizzo> ")
        Messaggio.AppendLine("<sas4:ListaCLO> ")
        Messaggio.AppendLine("<sas5:CentroLogisticoOperativo> ")
        Messaggio.AppendLine("<sas5:DataChiamata>2012-03-19T15:57:40</sas5:DataChiamata> ")
        Messaggio.AppendLine("<sas5:IDCLOSA>1784</sas5:IDCLOSA> ")
        Messaggio.AppendLine("<sas5:Principale>true</sas5:Principale> ")
        Messaggio.AppendLine("</sas5:CentroLogisticoOperativo> ")
        Messaggio.AppendLine("</sas4:ListaCLO> ")
        Messaggio.AppendLine("<sas4:ListaVeicoli> ")
        Messaggio.AppendLine("<!--Zero or more repetitions:--> ")
        Messaggio.AppendLine("<sas5:Veicolo> ")
        Messaggio.AppendLine("<sas5:Assicurazione></sas5:Assicurazione> ")
        Messaggio.AppendLine("<sas5:IdAssicurazione>211</sas5:IdAssicurazione> ")
        Messaggio.AppendLine("<sas5:IdModello>560</sas5:IdModello> ")
        Messaggio.AppendLine("<sas5:Marca></sas5:Marca> ")
        Messaggio.AppendLine("<sas5:Modello></sas5:Modello> ")
        Messaggio.AppendLine("<sas5:Targa>AB123CD</sas5:Targa> ")
        Messaggio.AppendLine("</sas5:Veicolo> ")
        Messaggio.AppendLine("</sas4:ListaVeicoli> ")
        Messaggio.AppendLine("<sas4:MlStriscia>0</sas4:MlStriscia> ")
        Messaggio.AppendLine("<sas4:MqChiazza>0</sas4:MqChiazza> ")
        Messaggio.AppendLine("<sas4:MqDetriti>0</sas4:MqDetriti> ")
        Messaggio.AppendLine("<sas4:NotaChiamante>NOTE</sas4:NotaChiamante> ")
        Messaggio.AppendLine("<sas4:NumeroPraticaACI>2012000358</sas4:NumeroPraticaACI> ")
        Messaggio.AppendLine("<sas4:TelefonoChiamante>111111111</sas4:TelefonoChiamante> ")
        Messaggio.AppendLine("<sas4:TesseraACIChiamante>0</sas4:TesseraACIChiamante> ")
        Messaggio.AppendLine("<sas4:TipoStrada>CC</sas4:TipoStrada> ")
        Messaggio.AppendLine("</sas3:Pratica> ")
        Messaggio.AppendLine("</tem:_praticaInsertRequest> ")
        Messaggio.AppendLine("</tem:PraticaInsert> ")
        Messaggio.AppendLine("</soapenv:Body> ")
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





        'Messaggio = New StringBuilder("")
        'Messaggio.AppendLine("<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" " & _
        '                     "xmlns:tem=""http://tempuri.org/""" & _
        '                     "xmlns:sas=""http://schemas.datacontract.org/2004/07/SAServices.ServiceEntity.Base"" " & _
        '                     "xmlns:sas1=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Base"" " & _
        '                     "xmlns:sas2=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Security"" " & _
        '                     "xmlns:sas3=""http://schemas.datacontract.org/2004/07/SAServices.ServiceEntity.Request.Documenti.Trasparenza"" " & _
        '                     "xmlns:sas4=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Documenti"" " & _
        '                     "xmlns:sas5=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.ComponentiDocumenti"" " & _
        '                     "xmlns:sas6=""http://schemas.datacontract.org/2004/07/SAServices.Entity.Model.Anagrafica"">")
        'Messaggio.AppendLine("   <soapenv:Header/>")
        'Messaggio.AppendLine("   <soapenv:Body>")
        'Messaggio.AppendLine("      <tem:TrasparenzaUpdate>")
        'Messaggio.AppendLine("         <!--Optional:-->")
        'Messaggio.AppendLine("         <tem:_praticaUpdateRequets>")
        'Messaggio.AppendLine("            <!--Optional:-->")
        'Messaggio.AppendLine("            <sas:AuthorizationToken>")
        'Messaggio.AppendLine("			<!-- Questa è la stringa che viene consegnata nel servizio di Login è un Proprietà obbligatoria -->")
        'Messaggio.AppendLine("               <sas2:SecurityToken></sas2:SecurityToken>")
        'Messaggio.AppendLine("            </sas:AuthorizationToken>")
        'Messaggio.AppendLine("            <sas3:Trasparenza>")
        'Messaggio.AppendLine("			 <!--Obbligatorio-->")
        'Messaggio.AppendLine("			   <!--Questo è il numero del protocollo di SA-->")
        'Messaggio.AppendLine("               <sas4:Protocollo>392136</sas4:Protocollo>")
        'Messaggio.AppendLine("               <sas4:ListaVeicoliTrasparenza>")
        'Messaggio.AppendLine("                  <sas5:VeicoloTrasparenza>")
        'Messaggio.AppendLine("                     <sas5:AirBagEsplosi>true</sas5:AirBagEsplosi>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:Ciclomotore>false</sas5:Ciclomotore>")
        'Messaggio.AppendLine("					  <!--Obbligatorio-->")
        'Messaggio.AppendLine("                     <sas5:Veicolo>")
        'Messaggio.AppendLine("						<!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Assicurazione>AXA</sas6:Assicurazione>")
        'Messaggio.AppendLine("						<!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Marca>Fiat</sas6:Marca>")
        'Messaggio.AppendLine("                        <!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Modello>500</sas6:Modello>")
        'Messaggio.AppendLine("                        <!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Targa>EC320Z</sas6:Targa>")
        'Messaggio.AppendLine("                     </sas5:Veicolo>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:ListaElementiDanneggiati>")
        'Messaggio.AppendLine("                        <sas5:ElementoDanneggiato>")
        'Messaggio.AppendLine("							<!--Obbligatorio-->")
        'Messaggio.AppendLine("                           <sas5:CodiceElemento>12</sas5:CodiceElemento>")
        'Messaggio.AppendLine("                           <!--Obbligatorio-->")
        'Messaggio.AppendLine("                           <sas5:GradoDanno>Grave</sas5:GradoDanno>")
        'Messaggio.AppendLine("                        </sas5:ElementoDanneggiato>")
        'Messaggio.AppendLine("                     </sas5:ListaElementiDanneggiati>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroOccupanti>3</sas5:NumeroOccupanti>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroOccupantiRichiesto>false</sas5:NumeroOccupantiRichiesto>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroOccupantiVerificato>true</sas5:NumeroOccupantiVerificato>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroTestimoni>5</sas5:NumeroTestimoni>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroTestimoniRichiesto>false</sas5:NumeroTestimoniRichiesto>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroTestimoniVerificato>true</sas5:NumeroTestimoniVerificato>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:TrasportoCarroattrezzi>true</sas5:TrasportoCarroattrezzi>")
        'Messaggio.AppendLine("                  </sas5:VeicoloTrasparenza>")
        'Messaggio.AppendLine("				   <sas5:VeicoloTrasparenza>")
        'Messaggio.AppendLine("                     <sas5:AirBagEsplosi>false</sas5:AirBagEsplosi>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:Ciclomotore>true</sas5:Ciclomotore>")
        'Messaggio.AppendLine("					  <!--Obbligatorio-->")
        'Messaggio.AppendLine("                     <sas5:Veicolo>")
        'Messaggio.AppendLine("						<!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Assicurazione>Direct Line</sas6:Assicurazione>")
        'Messaggio.AppendLine("						<!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Marca>Ducati</sas6:Marca>")
        'Messaggio.AppendLine("                        <!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Modello>Monster</sas6:Modello>")
        'Messaggio.AppendLine("                        <!--Obbligatorio-->")
        'Messaggio.AppendLine("                        <sas6:Targa>AC125Z</sas6:Targa>")
        'Messaggio.AppendLine("                     </sas5:Veicolo>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:ListaElementiDanneggiati>")
        'Messaggio.AppendLine("                        <sas5:ElementoDanneggiato>")
        'Messaggio.AppendLine("							<!--Obbligatorio-->")
        'Messaggio.AppendLine("                           <sas5:CodiceElemento>40</sas5:CodiceElemento>")
        'Messaggio.AppendLine("                           <!--Obbligatorio-->")
        'Messaggio.AppendLine("                           <sas5:GradoDanno>Lieve</sas5:GradoDanno>")
        'Messaggio.AppendLine("                        </sas5:ElementoDanneggiato>")
        'Messaggio.AppendLine("                     </sas5:ListaElementiDanneggiati>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroOccupanti>1</sas5:NumeroOccupanti>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroOccupantiRichiesto>false</sas5:NumeroOccupantiRichiesto>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroOccupantiVerificato>true</sas5:NumeroOccupantiVerificato>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroTestimoni>6</sas5:NumeroTestimoni>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroTestimoniRichiesto>false</sas5:NumeroTestimoniRichiesto>")
        'Messaggio.AppendLine("                     <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:NumeroTestimoniVerificato>true</sas5:NumeroTestimoniVerificato>")
        'Messaggio.AppendLine("					 <!--Opzionale-->")
        'Messaggio.AppendLine("                     <sas5:TrasportoCarroattrezzi>true</sas5:TrasportoCarroattrezzi>")
        'Messaggio.AppendLine("                  </sas5:VeicoloTrasparenza>")
        'Messaggio.AppendLine("               </sas4:ListaVeicoliTrasparenza>")
        'Messaggio.AppendLine("               <!--Opzionale-->")
        'Messaggio.AppendLine("               <sas4:Note>Note descrittive</sas4:Note>")
        'Messaggio.AppendLine("               <!--Opzionale-->")
        'Messaggio.AppendLine("               <sas4:PertinenzeDanneggiate>true</sas4:PertinenzeDanneggiate>")
        'Messaggio.AppendLine("               <!--Opzionale-->")
        'Messaggio.AppendLine("               <sas4:PertinenzeDanneggiateNote>Note Pertinenze</sas4:PertinenzeDanneggiateNote>")
        'Messaggio.AppendLine("              ")
        'Messaggio.AppendLine("            </sas3:Trasparenza>")
        'Messaggio.AppendLine("         </tem:_praticaUpdateRequets>")
        'Messaggio.AppendLine("      </tem:TrasparenzaUpdate>")
        'Messaggio.AppendLine("   </soapenv:Body>")
        'Messaggio.AppendLine("</soapenv:Envelope>")


        'Try
        '    Dim HTTPReq As System.Net.HttpWebRequest
        '    HTTPReq = CType(System.Net.WebRequest.CreateDefault(New System.Uri(url)), Net.HttpWebRequest)
        '    HTTPReq.ContentType = "text/xml; charset=""utf-8"""
        '    HTTPReq.Method = "POST"
        '    StreamInvio = New System.IO.StreamWriter(HTTPReq.GetRequestStream(), Encoding.UTF8)
        '    StreamInvio.Write(Messaggio.ToString)

        '    Dim Risultato As String = GetResponseString(HTTPReq)


        'Catch ex As Exception
        'Finally
        '    StreamInvio.Close()
        '    StreamInvio = Nothing
        'End Try

    End Sub


    Public Shared Function GetResponseXML(HTTPReq As Net.HttpWebRequest) As Xml.XmlDocument

        Dim RispostaXML As New Xml.XmlDocument()

        Try
            Dim HTTPRes As Net.HttpWebResponse = HTTPReq.GetResponse()
            RispostaXML.Load(HTTPRes.GetResponseStream())
            'GetResponse = objXML.DocumentElement.FirstChild.InnerXml.ToString
        Catch e As Net.WebException
            'HTTPRes = e.Response
            'objXML.Load(HTTPRes.GetResponseStream())
            'GetResponse = objXML.OuterXml.ToString
        End Try

        Return RispostaXML

    End Function

    Public Shared Function GetResponseString(HTTPReq As Net.HttpWebRequest) As String
        Return GetResponseXML(HTTPReq).DocumentElement.FirstChild.InnerXml.ToString
    End Function
End Class
